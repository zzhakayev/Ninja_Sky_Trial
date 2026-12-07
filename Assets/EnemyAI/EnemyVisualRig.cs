using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Builds lightweight, readable enemy silhouettes from Unity primitive meshes.
/// The original colliders and AI components remain on their existing objects.
/// </summary>
[DisallowMultipleComponent]
public sealed class EnemyVisualRig : MonoBehaviour
{
    public enum Kind
    {
        Patroller,
        Shooter,
        Charger,
        Guardian
    }

    private const string VisualRootName = "Generated Enemy Visuals";

    private static Material bodyMaterial;
    private static Material armorMaterial;
    private static Material darkMaterial;
    private static Material cyanMaterial;
    private static Material warmMaterial;
    private static Material magentaMaterial;

    private Transform visualRoot;
    private Renderer primaryRenderer;
    private MaterialPropertyBlock stateBlock;
    private Color primaryBaseColor = Color.white;
    private bool initialized;

    public Renderer PrimaryRenderer => primaryRenderer;

    public void Initialize(Kind kind)
    {
        if (initialized)
            return;

        initialized = true;
        EnsureMaterials();
        stateBlock = new MaterialPropertyBlock();

        // Hide only the old visual meshes. Their colliders stay enabled so the
        // existing AI, projectiles and boss-hit detection keep working.
        Renderer[] oldRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer oldRenderer in oldRenderers)
            oldRenderer.enabled = false;

        Transform oldRoot = transform.Find(VisualRootName);
        if (oldRoot != null)
            Destroy(oldRoot.gameObject);

        GameObject root = new GameObject(VisualRootName);
        visualRoot = root.transform;
        visualRoot.SetParent(transform, false);
        visualRoot.localPosition = Vector3.zero;
        visualRoot.localRotation = Quaternion.identity;
        visualRoot.localScale = Vector3.one;

        switch (kind)
        {
            case Kind.Patroller:
                BuildPatroller();
                break;
            case Kind.Shooter:
                BuildShooter();
                break;
            case Kind.Charger:
                BuildCharger();
                break;
            case Kind.Guardian:
                BuildGuardian();
                break;
        }
    }

    /// <summary>Applies a readable state tint without replacing shared materials.</summary>
    public void SetStateTint(Color stateColor)
    {
        if (primaryRenderer == null)
            return;

        Color tint = Color.Lerp(primaryBaseColor, stateColor, 0.52f);
        primaryRenderer.GetPropertyBlock(stateBlock);
        stateBlock.SetColor("_BaseColor", tint);
        stateBlock.SetColor("_Color", tint);
        primaryRenderer.SetPropertyBlock(stateBlock);
    }

    private void BuildPatroller()
    {
        // Hovering sentinel: a central armored core, side fins and a clear visor.
        Part("Patroller Hover Ring", PrimitiveType.Cylinder,
            new Vector3(0f, 0.68f, 0f), new Vector3(1.25f, 0.055f, 1.25f), cyanMaterial);

        primaryRenderer = Part("Patroller Core", PrimitiveType.Sphere,
            new Vector3(0f, 1.03f, 0f), new Vector3(0.88f, 0.76f, 0.82f), bodyMaterial);
        primaryBaseColor = new Color(0.12f, 0.18f, 0.31f);

        Part("Patroller Front Armor", PrimitiveType.Cube,
            new Vector3(0f, 1.02f, 0.36f), new Vector3(0.74f, 0.34f, 0.2f), armorMaterial);
        Part("Patroller Visor", PrimitiveType.Cube,
            new Vector3(0f, 1.18f, 0.49f), new Vector3(0.58f, 0.15f, 0.055f), cyanMaterial);
        Part("Patroller Left Eye", PrimitiveType.Sphere,
            new Vector3(-0.17f, 1.18f, 0.54f), Vector3.one * 0.105f, warmMaterial);
        Part("Patroller Right Eye", PrimitiveType.Sphere,
            new Vector3(0.17f, 1.18f, 0.54f), Vector3.one * 0.105f, warmMaterial);

        Part("Patroller Left Fin", PrimitiveType.Cube,
            new Vector3(-0.64f, 1.02f, -0.02f), new Vector3(0.46f, 0.16f, 0.72f), armorMaterial,
            new Vector3(0f, 0f, -17f));
        Part("Patroller Right Fin", PrimitiveType.Cube,
            new Vector3(0.64f, 1.02f, -0.02f), new Vector3(0.46f, 0.16f, 0.72f), armorMaterial,
            new Vector3(0f, 0f, 17f));
        Part("Patroller Top Antenna", PrimitiveType.Cylinder,
            new Vector3(0f, 1.52f, -0.02f), new Vector3(0.07f, 0.18f, 0.07f), darkMaterial);
        Part("Patroller Antenna Light", PrimitiveType.Sphere,
            new Vector3(0f, 1.72f, -0.02f), Vector3.one * 0.13f, warmMaterial);
    }

    private void BuildShooter()
    {
        // Ranged unit: stable base, armored head and two forward-facing launchers.
        Part("Shooter Base", PrimitiveType.Cylinder,
            new Vector3(0f, 0.31f, 0f), new Vector3(0.9f, 0.13f, 0.9f), darkMaterial);
        Part("Shooter Left Foot", PrimitiveType.Cube,
            new Vector3(-0.28f, 0.16f, 0.08f), new Vector3(0.38f, 0.2f, 0.5f), armorMaterial);
        Part("Shooter Right Foot", PrimitiveType.Cube,
            new Vector3(0.28f, 0.16f, 0.08f), new Vector3(0.38f, 0.2f, 0.5f), armorMaterial);

        primaryRenderer = Part("Shooter Reactor Body", PrimitiveType.Sphere,
            new Vector3(0f, 1.02f, 0f), new Vector3(0.82f, 0.78f, 0.7f), bodyMaterial);
        primaryBaseColor = new Color(0.13f, 0.17f, 0.34f);

        Part("Shooter Chest Plate", PrimitiveType.Cube,
            new Vector3(0f, 1.02f, 0.35f), new Vector3(0.65f, 0.48f, 0.16f), armorMaterial);
        Part("Shooter Reactor", PrimitiveType.Sphere,
            new Vector3(0f, 1.04f, 0.46f), new Vector3(0.23f, 0.23f, 0.09f), warmMaterial);
        Part("Shooter Head", PrimitiveType.Cube,
            new Vector3(0f, 1.62f, 0.03f), new Vector3(0.68f, 0.38f, 0.58f), darkMaterial);
        Part("Shooter Visor", PrimitiveType.Cube,
            new Vector3(0f, 1.66f, 0.34f), new Vector3(0.48f, 0.13f, 0.07f), cyanMaterial);

        Part("Shooter Left Shoulder", PrimitiveType.Sphere,
            new Vector3(-0.58f, 1.26f, 0f), new Vector3(0.4f, 0.4f, 0.48f), armorMaterial);
        Part("Shooter Right Shoulder", PrimitiveType.Sphere,
            new Vector3(0.58f, 1.26f, 0f), new Vector3(0.4f, 0.4f, 0.48f), armorMaterial);
        Part("Shooter Left Launcher", PrimitiveType.Cylinder,
            new Vector3(-0.57f, 1.18f, 0.38f), new Vector3(0.17f, 0.34f, 0.17f), darkMaterial,
            new Vector3(90f, 0f, 0f));
        Part("Shooter Right Launcher", PrimitiveType.Cylinder,
            new Vector3(0.57f, 1.18f, 0.38f), new Vector3(0.17f, 0.34f, 0.17f), darkMaterial,
            new Vector3(90f, 0f, 0f));
        Part("Shooter Left Muzzle", PrimitiveType.Cylinder,
            new Vector3(-0.57f, 1.18f, 0.73f), new Vector3(0.2f, 0.055f, 0.2f), warmMaterial,
            new Vector3(90f, 0f, 0f));
        Part("Shooter Right Muzzle", PrimitiveType.Cylinder,
            new Vector3(0.57f, 1.18f, 0.73f), new Vector3(0.2f, 0.055f, 0.2f), warmMaterial,
            new Vector3(90f, 0f, 0f));
    }

    private void BuildCharger()
    {
        // Heavy close-range unit: broad shoulders, reinforced limbs and a warning core.
        Part("Charger Left Leg", PrimitiveType.Cylinder,
            new Vector3(-0.27f, 0.34f, 0f), new Vector3(0.24f, 0.34f, 0.25f), darkMaterial);
        Part("Charger Right Leg", PrimitiveType.Cylinder,
            new Vector3(0.27f, 0.34f, 0f), new Vector3(0.24f, 0.34f, 0.25f), darkMaterial);
        Part("Charger Left Boot", PrimitiveType.Cube,
            new Vector3(-0.28f, 0.12f, 0.12f), new Vector3(0.4f, 0.18f, 0.48f), armorMaterial);
        Part("Charger Right Boot", PrimitiveType.Cube,
            new Vector3(0.28f, 0.12f, 0.12f), new Vector3(0.4f, 0.18f, 0.48f), armorMaterial);

        primaryRenderer = Part("Charger Armored Torso", PrimitiveType.Cube,
            new Vector3(0f, 1.05f, 0f), new Vector3(0.88f, 0.95f, 0.7f), bodyMaterial);
        primaryBaseColor = new Color(0.16f, 0.19f, 0.34f);

        Part("Charger Chest Armor", PrimitiveType.Cube,
            new Vector3(0f, 1.08f, 0.39f), new Vector3(0.66f, 0.57f, 0.16f), armorMaterial);
        Part("Charger Warning Core", PrimitiveType.Sphere,
            new Vector3(0f, 1.12f, 0.5f), new Vector3(0.25f, 0.25f, 0.1f), warmMaterial);
        Part("Charger Head", PrimitiveType.Sphere,
            new Vector3(0f, 1.76f, 0.04f), new Vector3(0.53f, 0.46f, 0.5f), darkMaterial);
        Part("Charger Visor", PrimitiveType.Cube,
            new Vector3(0f, 1.77f, 0.43f), new Vector3(0.48f, 0.14f, 0.07f), cyanMaterial);

        Part("Charger Left Shoulder", PrimitiveType.Cube,
            new Vector3(-0.64f, 1.36f, 0f), new Vector3(0.48f, 0.55f, 0.78f), armorMaterial,
            new Vector3(0f, 0f, -8f));
        Part("Charger Right Shoulder", PrimitiveType.Cube,
            new Vector3(0.64f, 1.36f, 0f), new Vector3(0.48f, 0.55f, 0.78f), armorMaterial,
            new Vector3(0f, 0f, 8f));
        Part("Charger Left Fist", PrimitiveType.Sphere,
            new Vector3(-0.77f, 0.78f, 0.12f), new Vector3(0.38f, 0.38f, 0.4f), darkMaterial);
        Part("Charger Right Fist", PrimitiveType.Sphere,
            new Vector3(0.77f, 0.78f, 0.12f), new Vector3(0.38f, 0.38f, 0.4f), darkMaterial);
        Part("Charger Left Horn", PrimitiveType.Cylinder,
            new Vector3(-0.3f, 2.12f, 0.05f), new Vector3(0.1f, 0.24f, 0.1f), warmMaterial,
            new Vector3(0f, 0f, -22f));
        Part("Charger Right Horn", PrimitiveType.Cylinder,
            new Vector3(0.3f, 2.12f, 0.05f), new Vector3(0.1f, 0.24f, 0.1f), warmMaterial,
            new Vector3(0f, 0f, 22f));
    }

    private void BuildGuardian()
    {
        // Guardian is centered on its root pivot. The original boss collider
        // remains on the root, while this child rig supplies the visible model.
        primaryRenderer = Part("Guardian Chest", PrimitiveType.Cube,
            new Vector3(0f, 0.05f, 0f), new Vector3(0.95f, 1.0f, 0.68f), bodyMaterial);
        primaryBaseColor = new Color(0.2f, 0.1f, 0.3f);

        Part("Guardian Waist", PrimitiveType.Cylinder,
            new Vector3(0f, -0.58f, 0f), new Vector3(0.62f, 0.18f, 0.58f), darkMaterial);
        Part("Guardian Left Leg", PrimitiveType.Cube,
            new Vector3(-0.28f, -0.98f, 0f), new Vector3(0.32f, 0.68f, 0.42f), armorMaterial);
        Part("Guardian Right Leg", PrimitiveType.Cube,
            new Vector3(0.28f, -0.98f, 0f), new Vector3(0.32f, 0.68f, 0.42f), armorMaterial);
        Part("Guardian Left Boot", PrimitiveType.Cube,
            new Vector3(-0.3f, -1.34f, 0.12f), new Vector3(0.46f, 0.2f, 0.58f), darkMaterial);
        Part("Guardian Right Boot", PrimitiveType.Cube,
            new Vector3(0.3f, -1.34f, 0.12f), new Vector3(0.46f, 0.2f, 0.58f), darkMaterial);

        Part("Guardian Left Shoulder", PrimitiveType.Sphere,
            new Vector3(-0.72f, 0.43f, 0f), new Vector3(0.58f, 0.58f, 0.66f), armorMaterial);
        Part("Guardian Right Shoulder", PrimitiveType.Sphere,
            new Vector3(0.72f, 0.43f, 0f), new Vector3(0.58f, 0.58f, 0.66f), armorMaterial);
        Part("Guardian Left Arm", PrimitiveType.Cylinder,
            new Vector3(-0.88f, -0.1f, 0f), new Vector3(0.23f, 0.62f, 0.25f), darkMaterial,
            new Vector3(0f, 0f, -10f));
        Part("Guardian Right Arm", PrimitiveType.Cylinder,
            new Vector3(0.88f, -0.1f, 0f), new Vector3(0.23f, 0.62f, 0.25f), darkMaterial,
            new Vector3(0f, 0f, 10f));
        Part("Guardian Left Gauntlet", PrimitiveType.Cube,
            new Vector3(-0.97f, -0.48f, 0.1f), new Vector3(0.38f, 0.42f, 0.42f), armorMaterial);
        Part("Guardian Right Gauntlet", PrimitiveType.Cube,
            new Vector3(0.97f, -0.48f, 0.1f), new Vector3(0.38f, 0.42f, 0.42f), armorMaterial);

        Part("Guardian Head", PrimitiveType.Sphere,
            new Vector3(0f, 0.91f, 0.02f), new Vector3(0.62f, 0.56f, 0.58f), darkMaterial);
        Part("Guardian Helmet Crest", PrimitiveType.Cube,
            new Vector3(0f, 1.25f, 0.02f), new Vector3(0.78f, 0.16f, 0.62f), magentaMaterial);
        Part("Guardian Visor", PrimitiveType.Cube,
            new Vector3(0f, 0.96f, 0.51f), new Vector3(0.52f, 0.16f, 0.08f), cyanMaterial);
        Part("Guardian Left Horn", PrimitiveType.Cylinder,
            new Vector3(-0.53f, 1.29f, 0.02f), new Vector3(0.11f, 0.42f, 0.11f), warmMaterial,
            new Vector3(0f, 0f, -28f));
        Part("Guardian Right Horn", PrimitiveType.Cylinder,
            new Vector3(0.53f, 1.29f, 0.02f), new Vector3(0.11f, 0.42f, 0.11f), warmMaterial,
            new Vector3(0f, 0f, 28f));
        Part("Guardian Chest Plate", PrimitiveType.Cube,
            new Vector3(0f, 0.15f, 0.39f), new Vector3(0.68f, 0.52f, 0.12f), armorMaterial);
        Part("Guardian Core", PrimitiveType.Sphere,
            new Vector3(0f, 0.18f, 0.48f), new Vector3(0.25f, 0.25f, 0.1f), magentaMaterial);
        Part("Guardian Shoulder Lights Left", PrimitiveType.Sphere,
            new Vector3(-0.75f, 0.48f, 0.34f), Vector3.one * 0.13f, cyanMaterial);
        Part("Guardian Shoulder Lights Right", PrimitiveType.Sphere,
            new Vector3(0.75f, 0.48f, 0.34f), Vector3.one * 0.13f, cyanMaterial);
    }

    private Renderer Part(
        string partName,
        PrimitiveType shape,
        Vector3 localPosition,
        Vector3 localScale,
        Material material,
        Vector3 localEuler = default)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = partName;
        part.transform.SetParent(visualRoot, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.Euler(localEuler);
        part.transform.localScale = localScale;

        Collider partCollider = part.GetComponent<Collider>();
        if (partCollider != null)
        {
            partCollider.enabled = false;
            Destroy(partCollider);
        }

        Renderer partRenderer = part.GetComponent<Renderer>();
        if (partRenderer != null)
        {
            partRenderer.sharedMaterial = material;
            partRenderer.shadowCastingMode = ShadowCastingMode.Off;
            partRenderer.receiveShadows = false;
        }

        return partRenderer;
    }

    private static void EnsureMaterials()
    {
        if (bodyMaterial != null)
            return;

        bodyMaterial = CreateMaterial(new Color(0.12f, 0.18f, 0.31f), 0.18f, 0.62f);
        armorMaterial = CreateMaterial(new Color(0.12f, 0.28f, 0.52f), 0.28f, 0.58f);
        darkMaterial = CreateMaterial(new Color(0.035f, 0.055f, 0.12f), 0.32f, 0.72f);
        cyanMaterial = CreateMaterial(new Color(0.04f, 0.78f, 0.95f), 0.1f, 0.5f, true);
        warmMaterial = CreateMaterial(new Color(1f, 0.48f, 0.12f), 0.05f, 0.45f, true);
        magentaMaterial = CreateMaterial(new Color(0.78f, 0.16f, 0.62f), 0.1f, 0.5f, true);
    }

    private static Material CreateMaterial(Color color, float metallic, float smoothness, bool emission = false)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Simple Lit");
        if (shader == null)
            shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("EnemyVisualRig: no compatible Lit shader was found.");
            return null;
        }

        Material material = new Material(shader);
        material.name = "Runtime Enemy " + color;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);

        if (emission && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.7f);
        }

        return material;
    }
}
