#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Editor-only generator. Uses the same graph creation/serialization APIs as URP 17.3's
// CreateLitShaderGraph command; reflection keeps internal package types out of compile-time references.
public static class Week13ShaderGraphSetup
{
    const string Folder = "Assets/Resources/Week13";
    const string GraphPath = Folder + "/HitFlashGraph.shadergraph";
    const string MaterialPath = Folder + "/HitFlash.mat";
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    [MenuItem("Tools/Ninja Week 13/Create Hit Flash Shader Graph")]
    public static void Create()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("Exit Play Mode first."); return; }
        try
        {
            Directory.CreateDirectory(Folder);
            if (!File.Exists(GraphPath)) Generate();
            AssetDatabase.ImportAsset(GraphPath, ImportAssetOptions.ForceSynchronousImport);
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(GraphPath);
            if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Graph failed to import/compile. See Console.");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            bool create = mat == null;
            if (create) mat = new Material(shader);
            else mat.shader = shader;
            if (!mat.HasProperty("_BaseColor") || !mat.HasProperty("_FlashAmount"))
            {
                if (create) UnityEngine.Object.DestroyImmediate(mat);
                throw new InvalidOperationException("Graph must expose _BaseColor and _FlashAmount.");
            }
            mat.SetColor("_BaseColor", new Color(.92f,.26f,.60f));
            mat.SetFloat("_FlashAmount", 0f);
            if (mat.HasProperty("_FlashColor")) mat.SetColor("_FlashColor", Color.white);
            if (create) AssetDatabase.CreateAsset(mat, MaterialPath);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
            Selection.activeObject = shader;
            EditorGUIUtility.PingObject(shader);
            Debug.Log("Week13 Hit Flash Shader Graph + material created and imported. Open the graph and verify the Lerp connections; test the Guardian in Level3.");
        }
        catch (Exception e)
        {
            Debug.LogError("Week13 graph setup did not complete: " + e.GetBaseException().Message + "\nUse WEEK13_SETUP.md manual graph steps. Do not build until the actual Shader Graph imports and the HitFlash material exists.");
        }
    }

    static Type Find(string name)
    {
        var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name, false)).FirstOrDefault(t => t != null);
        if (type == null) throw new TypeLoadException(name);
        return type;
    }
    static object New(string name) => Activator.CreateInstance(Find(name), true);
    static PropertyInfo MemberProperty(Type type, string name)
    {
        for (var t=type; t!=null; t=t.BaseType)
        {
            var p=t.GetProperty(name,Flags | BindingFlags.DeclaredOnly);
            if (p!=null) return p;
        }
        return null;
    }
    static object Get(object o, string name)
    {
        var p = MemberProperty(o.GetType(),name);
        if (p != null) return p.GetValue(o);
        return (o.GetType().GetField(name, Flags) ?? throw new MissingMemberException(o.GetType().FullName, name)).GetValue(o);
    }
    static void Set(object o, string name, object value)
    {
        var p = MemberProperty(o.GetType(),name);
        if (p != null) { p.SetValue(o, value); return; }
        (o.GetType().GetField(name, Flags) ?? throw new MissingMemberException(o.GetType().FullName, name)).SetValue(o, value);
    }
    static object Call(object o, string name, params object[] args)
    {
        var type = o is Type t ? t : o.GetType();
        var m = type.GetMethods(Flags).FirstOrDefault(x => x.Name == name && !x.IsGenericMethodDefinition && x.GetParameters().Length == args.Length && x.GetParameters().Select((p,i) => args[i] == null || p.ParameterType.IsInstanceOfType(args[i])).All(v => v));
        if (m == null) throw new MissingMethodException(type.FullName, name);
        return m.Invoke(o is Type ? null : o, args);
    }
    static void Move(object node, float x, float y)
    {
        object state = Get(node, "drawState");
        Set(state, "position", new Rect(x,y,180,120));
        Set(node, "drawState", state);
    }
    static object Input(object graph, object category, string type, string name, string reference, object value, float x, float y)
    {
        object p = New("UnityEditor.ShaderGraph.Internal." + type);
        Set(p,"displayName",name);
        Set(p,"overrideReferenceName",reference);
        Set(p,"generatePropertyBlock",true);
        Set(p,"value",value);
        if (type == "Vector1ShaderProperty")
        {
            Set(p,"floatType",Enum.Parse(Find("UnityEditor.ShaderGraph.Internal.FloatType"),"Slider"));
            Set(p,"rangeValues",new Vector2(0,1));
        }
        Call(graph,"AddGraphInput",p,-1);
        Call(category,"InsertItemIntoCategory",p,-1);
        object node = New("UnityEditor.ShaderGraph.PropertyNode");
        Set(node,"property",p);
        Move(node,x,y);
        Call(graph,"AddNode",node,true);
        return node;
    }
    static void Wire(object graph, object from, int output, object to, int input)
    {
        if (Call(graph,"Connect",Call(from,"GetSlotReference",output),Call(to,"GetSlotReference",input)) == null)
            throw new InvalidOperationException("Shader Graph connection failed.");
    }
    static void Generate()
    {
        const string sg = "UnityEditor.ShaderGraph.";
        const string urp = "UnityEditor.Rendering.Universal.ShaderGraph.";
        object graph = New(sg+"GraphData");
        object target = New(urp+"UniversalTarget");
        if (!(bool)Call(target,"TrySetActiveSubTarget",Find(urp+"UniversalLitSubTarget")))
            throw new InvalidOperationException("Could not activate URP Lit target.");
        Call(graph,"AddContexts");
        var init = graph.GetType().GetMethod("InitializeOutputs",Flags);
        var targetArray = Array.CreateInstance(init.GetParameters()[0].ParameterType.GetElementType(),1);
        targetArray.SetValue(target,0);
        // Resolve the exact BlockFields type from the installed package, not a hand-written JSON format.
        var blockFields = Find(sg+"BlockFields");
        var vertex = blockFields.GetNestedType("VertexDescription",Flags);
        var surface = blockFields.GetNestedType("SurfaceDescription",Flags);
        var descriptors = new[] { vertex.GetField("Position",Flags).GetValue(null), vertex.GetField("Normal",Flags).GetValue(null), vertex.GetField("Tangent",Flags).GetValue(null), surface.GetField("BaseColor",Flags).GetValue(null), surface.GetField("NormalTS",Flags).GetValue(null), surface.GetField("Metallic",Flags).GetValue(null), surface.GetField("Smoothness",Flags).GetValue(null), surface.GetField("Emission",Flags).GetValue(null), surface.GetField("Occlusion",Flags).GetValue(null) };
        var blockArray = Array.CreateInstance(init.GetParameters()[1].ParameterType.GetElementType(),descriptors.Length);
        for (int i=0;i<descriptors.Length;i++) blockArray.SetValue(descriptors[i],i);
        init.Invoke(graph,new object[]{targetArray,blockArray});
        var category = Call(Find(sg+"CategoryData"),"DefaultCategory",(object)null);
        Call(graph,"AddCategory",category);
        Set(graph,"path","Shader Graphs");
        object baseColor = Input(graph,category,"ColorShaderProperty","Base Color","_BaseColor",new Color(.92f,.26f,.60f),-620,20);
        object white = Input(graph,category,"ColorShaderProperty","Flash Color","_FlashColor",Color.white,-620,160);
        object amount = Input(graph,category,"Vector1ShaderProperty","Flash Amount","_FlashAmount",0f,-620,300);
        object lerp = New(sg+"LerpNode");
        Move(lerp,-310,100);
        Call(graph,"AddNode",lerp,true);
        var getNodes = graph.GetType().GetMethods(Flags).First(m => m.Name == "GetNodes" && m.IsGenericMethodDefinition && m.GetParameters().Length == 0);
        var nodes = (IEnumerable)getNodes.MakeGenericMethod(Find(sg+"BlockNode")).Invoke(graph,null);
        object output = nodes.Cast<object>().First(n => (string)Get(n,"name") == "SurfaceDescription.BaseColor");
        Wire(graph,baseColor,0,lerp,0);
        Wire(graph,white,0,lerp,1);
        Wire(graph,amount,0,lerp,2);
        Wire(graph,lerp,3,output,0);
        Call(graph,"ValidateGraph");
        var result = Call(Find(sg+"FileUtilities"),"WriteShaderGraphToDisk",GraphPath,graph);
        if (result == null) throw new IOException("Failed to write Shader Graph.");
    }
}

public sealed class Week13BuildCheck : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;
    public void OnPreprocessBuild(BuildReport report)
    {
        var graph = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Week13/HitFlashGraph.shadergraph");
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Week13/HitFlash.mat");
        if (graph == null || ShaderUtil.ShaderHasError(graph) || material == null || material.shader != graph ||
            !material.HasProperty("_FlashAmount") || !material.HasProperty("_BaseColor"))
            throw new BuildFailedException("Week 13: create and verify the real Hit Flash Shader Graph via Tools > Ninja Week 13 > Create Hit Flash Shader Graph before building.");
    }
}
#endif
