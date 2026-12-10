using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Visual-only environment. Gameplay colliders, platform motion and spawn points
// remain in MidtermLevel. Each color batch is one lightweight flat-shaded mesh.
public sealed class SkyStageArt : MonoBehaviour
{
    private int stage;
    private Color stone, shade, trim, accent, glow, distant, sky;
    private readonly Color portalClosed = Hex(0xB54E77);
    private readonly Color portalOpen = Hex(0x4EEAD9);
    private readonly Color coinGold = Hex(0xFFBC47);
    private readonly Color coinLight = Hex(0xFFF0A0);
    private readonly Color scarfRed = Hex(0xF34D53);
    private readonly Color scarfShade = Hex(0xA82138);
    private readonly Dictionary<Color32, Material> materials = new Dictionary<Color32, Material>();
    private readonly List<Mesh> meshes = new List<Mesh>();

    public void Initialize(int level)
    {
        stage = level;
        if (level == 1)
        {
            stone = Hex(0x718C83); shade = Hex(0x314B45); trim = Hex(0xD1C6A4);
            accent = Hex(0xC38952); glow = Hex(0x77F0DD); distant = Hex(0x385B69);
            sky = Hex(0x3A6867);
        }
        else if (level == 2)
        {
            stone = Hex(0x6260A5); shade = Hex(0x302D58); trim = Hex(0xA6A5DE);
            accent = Hex(0xB58CE8); glow = Hex(0x65E8FF); distant = Hex(0x4A497D);
            sky = Hex(0x45416F);
        }
        else
        {
            stone = Hex(0x57405C); shade = Hex(0x291C36); trim = Hex(0xAE879D);
            accent = Hex(0xC45B82); glow = Hex(0xFF8DAF); distant = Hex(0x49304E);
            sky = Hex(0x2C203E);
        }

        Camera cam = Camera.main;
        if (cam != null) cam.backgroundColor = sky;
        RenderSettings.ambientLight = Hex(0xA7B3CC);
        // Scene-local distance fog blends distant scenery into the sky.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = sky;
        RenderSettings.fogStartDistance = 24f;
        RenderSettings.fogEndDistance = 75f;

        Batch backdrop = new Batch();
        // Side scenery frames the route; every object is outside the playable corridor.
        for (int i = 0; i < (stage == 3 ? 8 : stage == 2 ? 11 : 10); i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float x = side * (stage == 3 ? 10.3f + (i % 3) : 6.6f + (i % 3) * 1.4f);
            float z = -16f + i * 5.0f;
            Vector3 p = new Vector3(x, -2.8f - (i % 3) * .65f, z);
            float w = 3.2f + (i % 3) * .7f;
            backdrop.Prism(p + Vector3.down * 1.4f, new Vector3(w, 3.0f, w * .85f),
                6, 1f, .2f, distant, i * 17f);
            backdrop.Prism(p + Vector3.up * .35f, new Vector3(w * .97f, .55f, w * .85f),
                6, .92f, 1f, shade, i * 17f);

            if (stage == 1)
            {
                if (i % 3 == 0)
                    Gate(backdrop, p + Vector3.up * .65f, 1.9f, 2.8f);
                else
                    Tree(backdrop, p + Vector3.up * .65f, 1.3f + (i % 3) * .25f);
            }
            else if (stage == 2)
            {
                Beacon(backdrop, p + Vector3.up * .65f, 1.7f + (i % 3) * .35f);
                // Broken fragments suspended below the outer islands.
                backdrop.Prism(p + new Vector3(side * 1.7f, -4f, .6f),
                    new Vector3(1f, 1.4f, .85f), 5, .8f, .22f, distant, 30f);
            }
            else
                Pillar(backdrop, p + Vector3.up * .65f, 2.8f + (i % 3) * .5f);
        }

        // A distant skyline behind the exit, not an additional playable route.
        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * 4.2f;
            Vector3 p = new Vector3(x, -5.4f, (stage == 1 ? 34f : stage == 2 ? 39f : 23f) + (i % 2) * 3f);
            backdrop.Prism(p, new Vector3(3.2f, 5.2f + (i % 3), 3.0f), 5,
                .8f, .38f, distant, i * 19f);
        }
        if (stage == 1)
            Gate(backdrop, new Vector3(0f, -1f, 29f), 5.5f, 5.0f);
        else if (stage == 3)
        {
            Pillar(backdrop, new Vector3(-5.5f, -1f, 20f), 6f);
            Pillar(backdrop, new Vector3(5.5f, -1f, 20f), 6f);
            backdrop.Box(new Vector3(0f, 4.9f, 20f), new Vector3(11.8f, .65f, 1f), shade);
        }
        // A few low-poly cloud banks below the route, batched by color.
        // No particles, transparent overdraw, lights or colliders are added.
        Color cloud = Color.Lerp(sky, Hex(0xB6CCEA), stage == 3 ? .15f : .33f);
        for (int i = 0; i < 7; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            Vector3 p = new Vector3(side * (9.5f + i % 3 * 2f), -6.8f - i % 2, -15f + i * 7f);
            backdrop.Prism(p, new Vector3(5.6f, 1.1f, 3.5f), 8, .64f, .70f, cloud, i * 23f);
            backdrop.Prism(p + new Vector3(side * 2f, -.12f, .35f), new Vector3(3.5f, .8f, 2.6f), 7, .58f, .70f, cloud, i * 13f);
        }
        Draw(backdrop, transform, "Distant islands and cloud banks");
    }

    // Platform body is kept; this changes its visible surface palette.
    public Color Surface(Color previous, bool moving)
    {
        if (moving) return Color.Lerp(stone, glow, .38f);
        return Color.Lerp(stone, previous, .10f);
    }

    public Color EdgeColor { get { return glow; } }

    public void DecoratePlatform(Transform platform, float width, float length, bool moving)
    {
        // Coordinates in meters relative to the walkable top. SetParent(true)
        // compensates for the existing nonuniform cube scale; children move with it.
        GameObject root = new GameObject("Stage art - platform");
        root.transform.position = platform.position + Vector3.up * .55f;
        root.transform.SetParent(platform, true);
        Batch b = new Batch();

        // A layered hanging island/stone foundation, below the original collider.
        b.Prism(new Vector3(0, -1.39f, 0), new Vector3(width * .98f, .62f, length * .97f),
            4, 1f, .86f, shade);
        b.Prism(new Vector3(0, -2.0f, 0), new Vector3(width * .85f, .75f, length * .84f),
            4, 1f, .64f, stone);
        b.Prism(new Vector3(0, -2.69f, 0), new Vector3(width * .62f, .75f, length * .63f),
            4, 1f, .30f, shade);

        for (int side = -1; side <= 1; side += 2)
        {
            // Decorative side bands sit below the walking surface.
            b.Box(new Vector3(side * width * .502f, -.38f, 0),
                new Vector3(.07f, .14f, length * .89f), trim);
            b.Box(new Vector3(0, -.38f, side * length * .502f),
                new Vector3(width * .89f, .14f, .07f), trim);

            for (int i = -1; i <= 1; i++)
            {
                float z = i * length * .29f;
                b.Box(new Vector3(side * width * .505f, -.75f, z),
                    new Vector3(.12f, .47f, .28f), accent);
                b.Box(new Vector3(side * width * .36f, .091f, z),
                    new Vector3(.13f, .014f, .42f), glow);
            }

            // Subtle edge inlays on top, no obstacles or added collision.
            b.Box(new Vector3(0, .091f, side * length * .38f),
                new Vector3(width * .30f, .015f, .06f), trim);
            for (int k = -1; k <= 1; k += 2)
            {
                b.Box(new Vector3(side * width * .36f, .092f, k * length * .38f),
                    new Vector3(.36f, .016f, .06f), accent);
            }
        }
        // Thin floor inlays indicate the route. Keep the actual walking surface clear.
        if (stage != 3 || width < 10f)
        {
            float front = length * .31f;
            float bar = .44f;
            b.Box(new Vector3(-.14f, .112f, front), new Vector3(.08f, .012f, bar), glow, 40f);
            b.Box(new Vector3(.14f, .112f, front), new Vector3(.08f, .012f, bar), glow, -40f);
        }
        if (stage == 1)
        {
            // Temple stone bands, outside the walkable top.
            for (int side = -1; side <= 1; side += 2)
                b.Box(new Vector3(0, -.72f, side * length * .503f), new Vector3(width * .56f, .17f, .07f), accent);
        }
        if (moving)
        {
            // Arrow inlays distinguish the moving platform without changing its motion.
            for (int side = -1; side <= 1; side += 2)
            {
                b.Box(new Vector3(side * width * .23f, .093f, .18f),
                    new Vector3(.42f, .018f, .07f), glow, side * 45f);
                b.Box(new Vector3(side * width * .23f, .093f, -.18f),
                    new Vector3(.42f, .018f, .07f), glow, -side * 45f);
            }
        }
        if (stage == 3 && width > 10f)
        {
            // Arena floor emblem. Thin decoration, not a raised obstacle.
            b.Prism(new Vector3(0, .092f, 0), new Vector3(2.8f, .018f, 2.8f),
                8, 1f, 1f, accent, 22.5f);
            b.Prism(new Vector3(0, .105f, 0), new Vector3(2.35f, .018f, 2.35f),
                8, 1f, 1f, shade, 22.5f);
            b.Box(new Vector3(0, .12f, 0), new Vector3(.08f, .01f, 1.45f), glow, 45f);
            b.Box(new Vector3(0, .12f, 0), new Vector3(.08f, .01f, 1.45f), glow, -45f);
        }
        Draw(b, root.transform, "Combined platform details");
    }

    // Draw purely visual accessories in world-meter coordinates; parent with
    // worldPositionStays so the original nonuniform scales remain unchanged.
    public void DecorateCoin(Transform coin)
    {
        var root = new GameObject("Coin gold relief");
        root.transform.position = coin.position;
        root.transform.rotation = Quaternion.identity;
        root.transform.SetParent(coin, true);
        Batch b = new Batch();
        // The original disc is in the XY plane (radius .23m, half thickness .065m).
        b.RingXY(Vector3.zero, .245f, .177f, .072f, 16, coinGold);
        b.RingXY(Vector3.zero, .166f, .139f, .080f, 12, coinLight);
        for (int face = -1; face <= 1; face += 2)
            b.Box(new Vector3(0, 0, face * .079f), new Vector3(.095f, .16f, .018f), coinLight);
        Draw(b, root.transform, "Coin relief");
    }

    public void DecoratePortal(float z, float elevation)
    {
        Batch b = new Batch();
        Vector3 p = new Vector3(0, elevation, z);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 1.15f;
            b.Box(p + new Vector3(x, .24f, 0), new Vector3(.55f, .34f, .60f), shade);
            b.Box(p + new Vector3(x, 1.25f, -.255f), new Vector3(.10f, 1.55f, .045f), glow);
            b.Box(p + new Vector3(x, 2.18f, 0), new Vector3(.48f, .15f, .56f), trim);
        }
        b.Box(p + new Vector3(0, 2.66f, 0), new Vector3(2.85f, .12f, .54f), shade);
        b.Prism(p + new Vector3(0, 2.91f, 0), new Vector3(.36f, .39f, .36f), 4, .12f, 1f, glow, 45f);
        Draw(b, transform, "Portal frame details");
    }

    public void SetPortalReady(GameObject portal, bool ready)
    {
        if (portal == null) return;
        var surface = portal.GetComponent<Renderer>();
        if (surface != null) surface.sharedMaterial = MaterialFor((Color32)(ready ? portalOpen : portalClosed));
    }

    public void DecorateNinja(Transform model)
    {
        // Preserve the imported skinned mesh, avatar, animation and collider.
        Animator animator = model.GetComponent<Animator>();
        Transform neck = null;
        if (animator != null && animator.avatar != null && animator.avatar.isValid && animator.isHuman)
            neck = animator.GetBoneTransform(HumanBodyBones.Neck);
        Vector3 p;
        if (neck != null) p = neck.position;
        else
        {
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            if (bounds.size.y < .2f || bounds.size.y > 5f) return;
            p = bounds.center + Vector3.up * bounds.extents.y * .65f;
        }
        var root = new GameObject("Ninja red scarf");
        root.transform.position = p;
        root.transform.rotation = model.rotation;
        root.transform.SetParent(neck != null ? neck : model, true);
        Batch b = new Batch();
        b.Prism(new Vector3(0, -.035f, 0), new Vector3(.30f, .13f, .30f), 10, 1f, .9f, scarfRed);
        b.Prism(new Vector3(.09f, -.055f, -.16f), new Vector3(.17f, .15f, .15f), 6, .8f, 1f, scarfShade);
        // Two short fabric tails behind the neck, double-sided and collider-free.
        b.Ribbon(new Vector3(.04f, -.02f, -.19f), new Vector3(.19f, -.07f, -.38f), new Vector3(.32f, -.17f, -.62f), .13f, scarfRed);
        b.Ribbon(new Vector3(.01f, -.07f, -.16f), new Vector3(-.10f, -.15f, -.32f), new Vector3(-.17f, -.28f, -.48f), .105f, scarfShade);
        Draw(b, root.transform, "Scarf fabric");
        root.transform.localScale *= .76f;
        // The new compact suit has a red forehead band attached to the animated head.
        if (animator != null && animator.avatar != null && animator.avatar.isValid && animator.isHuman)
        {
            Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
            if (head != null)
            {
                var band = new GameObject("Ninja headband");
                band.transform.position = head.position + Vector3.up * .10f;
                band.transform.rotation = model.rotation;
                band.transform.SetParent(head, true);
                Batch detail = new Batch();
                detail.Prism(Vector3.zero, new Vector3(.23f, .045f, .235f), 10, 1f, 1f, scarfRed);
                Draw(detail, band.transform, "Headband fabric");
            }
        }
    }

    void Gate(Batch b, Vector3 p, float width, float height)
    {
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 x = Vector3.right * s * width * .38f;
            b.Box(p + x + Vector3.up * height * .45f,
                new Vector3(.29f, height * .90f, .34f), accent);
            b.Box(p + x + Vector3.up * .12f, new Vector3(.48f, .24f, .48f), shade);
        }
        b.Box(p + Vector3.up * height * .84f, new Vector3(width, .16f, .42f), accent);
        b.Prism(p + Vector3.up * height, new Vector3(width * 1.14f, .28f, .62f),
            4, .74f, 1f, shade);
        b.Box(p + Vector3.up * height * 1.05f, new Vector3(width * .63f, .08f, .29f), trim);
    }

    void Tree(Batch b, Vector3 p, float height)
    {
        b.Prism(p + Vector3.up * height * .40f, new Vector3(.22f, height * .80f, .22f),
            5, .65f, 1f, accent);
        Color leaves = Hex(0x547E77);
        b.Prism(p + Vector3.up * height * .86f, new Vector3(1.25f, .65f, 1.25f),
            7, .3f, 1f, leaves, 12f);
        b.Prism(p + new Vector3(.25f, height * 1.12f, 0),
            new Vector3(.90f, .52f, .85f), 6, .18f, 1f, Hex(0x80A59B), 25f);
    }

    void Beacon(Batch b, Vector3 p, float height)
    {
        b.Prism(p + Vector3.up * .15f, new Vector3(.9f, .3f, .9f),
            6, .8f, 1f, shade);
        b.Prism(p + Vector3.up * height * .45f, new Vector3(.42f, height * .75f, .42f),
            4, .7f, 1f, trim, 45f);
        b.Prism(p + Vector3.up * height * .92f, new Vector3(.62f, .55f, .62f),
            4, .12f, 1f, glow, 45f);
        b.Prism(p + Vector3.up * height * .72f, new Vector3(.62f, .3f, .62f),
            4, 1f, .12f, glow, 45f);
    }

    void Pillar(Batch b, Vector3 p, float height)
    {
        b.Box(p + Vector3.up * .2f, new Vector3(1.25f, .4f, 1.25f), shade);
        b.Prism(p + Vector3.up * height * .48f, new Vector3(.82f, height * .90f, .82f),
            4, .82f, 1f, stone);
        b.Box(p + Vector3.up * height * .62f, new Vector3(.87f, .10f, .87f), accent);
        b.Box(p + Vector3.up * height * .93f, new Vector3(1.1f, .23f, 1.1f), shade);
        b.Prism(p + Vector3.up * height * 1.08f, new Vector3(.52f, .55f, .52f),
            4, .12f, 1f, glow, 45f);
    }

    void Draw(Batch batch, Transform parent, string label)
    {
        foreach (KeyValuePair<Color32, Geometry> pair in batch.parts)
        {
            Geometry g = pair.Value;
            if (g.vertices.Count == 0) continue;
            Mesh mesh = new Mesh { name = label };
            mesh.SetVertices(g.vertices);
            mesh.SetTriangles(g.indices, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            meshes.Add(mesh);
            GameObject go = new GameObject(label);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = MaterialFor(pair.Key);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }

    Material MaterialFor(Color32 key)
    {
        Material material;
        if (materials.TryGetValue(key, out material)) return material;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        material = new Material(shader) { name = "Sky Art shared color", color = key };
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", .12f);
        // Selected shared materials emit visually; no new realtime lights.
        if ((key.Equals((Color32)glow) || key.Equals((Color32)portalOpen) || key.Equals((Color32)coinLight)) && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            Color emission = key;
            material.SetColor("_EmissionColor", emission * (key.Equals((Color32)portalOpen) ? 1.4f : .85f));
        }
        materials.Add(key, material);
        return material;
    }

    static Color Hex(int rgb)
    {
        return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    }

    void OnDestroy()
    {
        foreach (Mesh mesh in meshes) if (mesh != null) Destroy(mesh);
        foreach (Material mat in materials.Values) if (mat != null) Destroy(mat);
    }

    private sealed class Geometry
    {
        public readonly List<Vector3> vertices = new List<Vector3>();
        public readonly List<int> indices = new List<int>();

        public void Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            int first = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            indices.Add(first); indices.Add(first + 1); indices.Add(first + 2);
        }
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Triangle(a, b, c); Triangle(a, c, d);
        }
    }

    private sealed class Batch
    {
        public readonly Dictionary<Color32, Geometry> parts = new Dictionary<Color32, Geometry>();
        public void Box(Vector3 center, Vector3 size, Color color, float yaw = 0f)
        {
            Prism(center, size, 4, 1f, 1f, color, yaw);
        }

        Geometry For(Color color)
        {
            Color32 key = color;
            Geometry g;
            if (!parts.TryGetValue(key, out g)) { g = new Geometry(); parts.Add(key, g); }
            return g;
        }

        public void RingXY(Vector3 p, float outer, float inner, float depth, int sides, Color color)
        {
            Geometry g = For(color);
            for (int face = -1; face <= 1; face += 2)
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides, b = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 u = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0), v = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0);
                Vector3 o = p + Vector3.forward * depth * face;
                if (face > 0) g.Quad(o + u * inner, o + u * outer, o + v * outer, o + v * inner);
                else g.Quad(o + v * inner, o + v * outer, o + u * outer, o + u * inner);
            }
        }

        public void Ribbon(Vector3 a, Vector3 b, Vector3 c, float width, Color color)
        {
            Geometry g = For(color);
            Vector3 x = Vector3.right * width * .5f;
            Vector3 tip = x * .32f;
            g.Quad(a-x, a+x, b+x, b-x);
            g.Quad(b-x, b+x, a+x, a-x);
            g.Quad(b-x, b+x, c+tip, c-tip);
            g.Quad(c-tip, c+tip, b+x, b-x);
        }

        public void Prism(Vector3 center, Vector3 size, int sides, float top,
            float bottom, Color color, float yaw = 0f)
        {
            Color32 key = color;
            Geometry g;
            if (!parts.TryGetValue(key, out g)) { g = new Geometry(); parts.Add(key, g); }
            Vector3[] hi = new Vector3[sides], lo = new Vector3[sides];
            float radiusScale = sides == 4 ? 1.41421356f : 1f;
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            for (int i = 0; i < sides; i++)
            {
                float a = (i * 360f / sides + (sides == 4 ? 45f : 0f)) * Mathf.Deg2Rad;
                Vector3 v = new Vector3(Mathf.Cos(a) * size.x * .5f * radiusScale, 0,
                    Mathf.Sin(a) * size.z * .5f * radiusScale);
                hi[i] = center + rotation * (v * top) + Vector3.up * size.y * .5f;
                lo[i] = center + rotation * (v * bottom) - Vector3.up * size.y * .5f;
            }
            Vector3 h = center + Vector3.up * size.y * .5f;
            Vector3 l = center - Vector3.up * size.y * .5f;
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                g.Quad(lo[i], hi[i], hi[j], lo[j]);
                g.Triangle(h, hi[j], hi[i]);
                g.Triangle(l, lo[i], lo[j]);
            }
        }
    }
}
