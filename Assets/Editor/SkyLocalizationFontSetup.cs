using UnityEditor;
using UnityEngine;
using System.IO;

[InitializeOnLoad]
public static class SkyLocalizationFontSetup
{
    private const string Source = "Assets/TextMesh Pro/Fonts/LiberationSans.ttf";
    private const string Folder = "Assets/Resources/NinjaLocalization";
    private const string Destination = Folder + "/LiberationSans.ttf";
    static SkyLocalizationFontSetup() { EditorApplication.delayCall += Ensure; }
    private static void Ensure()
    {
        if (AssetDatabase.LoadAssetAtPath<Font>(Destination) != null) return;
        if (AssetDatabase.LoadAssetAtPath<Font>(Source) == null) { Debug.LogError("Localization source font missing: " + Source); return; }
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Resources", "NinjaLocalization");
        if (!AssetDatabase.CopyAsset(Source, Destination)) { Debug.LogError("Localization font could not be copied."); return; }
        string license = "Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt";
        if (File.Exists(license)) AssetDatabase.CopyAsset(license, Folder + "/LiberationSans - OFL.txt");
        AssetDatabase.SaveAssets();
    }
}
