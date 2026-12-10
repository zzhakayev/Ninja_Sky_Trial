using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class MidtermLevel : MonoBehaviour
{
    public GameObject ninjaPrefab;
    public RuntimeAnimatorController ninjaController;

    private int stage;
    private bool exitPending;
    public bool ExitPending => exitPending;
    private int coinCount;
    private float activePlaySeconds;
    private bool applicationPaused;
    private int coinGoal;
    private LevelData levelData;
    private bool bossDefeated;
    private float messageUntil;
    private bool beginnerHintPending;
    private const string BeginnerHintPref = "Ninja.FirstLevelHintSeen";
    private string message = "";
    private BossEnemy boss;
    private GameObject portal;
    private Health health;
    private SkyGameplayHUD gameplayHUD;
    private SkyStageArt stageArt;
    private static readonly Color cyan = new Color(0.15f, 0.9f, 0.96f);
    private static readonly Color purple = new Color(0.37f, 0.29f, 0.83f);
    private static readonly Color magenta = new Color(0.92f, 0.26f, 0.60f);
    private static readonly Color orange = new Color(1f, 0.65f, 0.27f);
    private static readonly Color dark = new Color(0.10f, 0.16f, 0.27f);

    void Awake()
    {
        string name = SceneManager.GetActiveScene().name;
        stage = name == "Level1" ? 1 : name == "Level2" ? 2 : name == "Level3" ? 3 : 0;
        if (stage == 0) { enabled = false; return; }


        levelData = Resources.Load<LevelData>(
            "Levels/Level_" + stage.ToString("00")
        );

        if (levelData == null)
        {
            Debug.LogWarning(
                "LevelData not found for Level " + stage
            );
        }
        else
        {
            Debug.Log(
                "Loaded LevelData: " + levelData.name
            );
        }


        DisableLegacyArena();
        Rigidbody rigidbody = GetComponent<Rigidbody>();
        if (rigidbody != null)
        {
            rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            rigidbody.linearDamping = 3.1f;
            rigidbody.angularDamping = 1f;
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        }
        Movement movement = GetComponent<Movement>();
        if (movement != null) { movement.force = 15f; movement.jumpForce = 7.2f; }
        health = GetComponent<Health>();
        if (health != null) health.maxHP = 3;
        AddNinja();
        PrepareCamera();
        JuicePass.Install(Camera.main);
        CreateEnvironment();
        Transform ninjaModel = transform.Find("Ninja Character");
        if (ninjaModel != null) stageArt.DecorateNinja(ninjaModel);
        CreateCanvasHUD();
        if (stage == 1) BuildLevelOne();
        if (stage == 2) BuildLevelTwo();
        if (stage == 3) BuildBossLevel();

        if (levelData != null)
        {
            if (stage <= 2 &&
                levelData.goal == LevelGoal.CollectCoins &&
                levelData.goalAmount > 0)
            {
                coinGoal = levelData.goalAmount;
            }

            Debug.Log(
                "Level " + stage +
                " configured from data. Goal amount: " +
                levelData.goalAmount
            );
        }

        Vector3 defaultSpawn = stage == 3
            ? new Vector3(0f, 0.7f, -9f)
            : new Vector3(0f, 0.7f, -11f);

        // A freshly created LevelData asset defaults to (0, 0, 0).
        // Keep the old safe spawn until a real point is configured.
        transform.position = levelData != null && levelData.playerSpawnPoint != Vector3.zero
            ? levelData.playerSpawnPoint
            : defaultSpawn;

        UpdatePortalArt();
        Physics.SyncTransforms();
        string intro = stage == 1
            ? SkyLocalization.F("Reach the portal. Collect {0} coins!", coinGoal)
            : stage == 2
                ? SkyLocalization.F("Moving platforms ahead. Collect {0} coins!", coinGoal)
                : SkyLocalization.T("Reach the arena. Defeat the Guardian!");
        beginnerHintPending = stage == 1 && PlayerPrefs.GetInt(BeginnerHintPref, 0) == 0;
        ShowMessage(beginnerHintPending ? SkyLocalization.T(Application.isMobilePlatform || Screen.height > Screen.width ? "Move with the joystick. Tap JUMP to cross gaps." : "WASD to move. SPACE to jump across gaps.") : intro, 6f);
    }

    // Wait until all Awake methods (including the runtime NavMesh setup) have run.
    private void Start()
    {
        if (gameplayHUD != null) gameplayHUD.StyleExistingControls();
        if (HasConfiguredWaves())
            StartCoroutine(SpawnConfiguredWaves());
    }

    // A usable wave replaces the old procedural Patrol Drones, but the three
    // manually placed enemy AI objects in Level1 remain untouched.
    private bool HasConfiguredWaves()
    {
        if (levelData == null || levelData.waves == null)
            return false;

        foreach (EnemyWaveData wave in levelData.waves)
        {
            if (wave != null && wave.count > 0 &&
                wave.spawnPoints != null && wave.spawnPoints.Length > 0)
                return true;
        }
        return false;
    }

    private IEnumerator SpawnConfiguredWaves()
    {
        // Level1's floating-platform NavMesh is constructed during Awake.
        yield return null;

        foreach (EnemyWaveData wave in levelData.waves)
        {
            if (wave == null || wave.count <= 0 ||
                wave.spawnPoints == null || wave.spawnPoints.Length == 0)
                continue;

            if (wave.delay > 0f)
                yield return new WaitForSeconds(wave.delay);

            for (int i = 0; i < wave.count; i++)
            {
                Vector3 spawn = wave.spawnPoints[i % wave.spawnPoints.Length];

                if (wave.enemyPrefab != null)
                {
                    // Use a properly configured prefab if supplied in the data asset.
                    Instantiate(wave.enemyPrefab, spawn, Quaternion.identity);
                }
                else
                {
                    // No prefab? Retain the original procedural Patrol Drone.
                    Enemy(spawn, 1.4f);
                }
            }
            Debug.Log("Spawned wave from " + levelData.name +
                ": " + wave.count + " enemies");
        }
    }

    void DisableLegacyArena()
    {
        string[] names = { "Plane", "Wall_Left", "Wall_Right", "Wall_Back", "Wall_Front", "Obstacle", "Ramp", "Enemy", "Gate", "Exit", "MovingPlatform", "GameManager", "Spawner" };
        foreach (string name in names)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null) existing.SetActive(false);
        }
        foreach (GameObject coin in GameObject.FindGameObjectsWithTag("Coin")) coin.SetActive(false);
    }

    void PrepareCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 start = stage == 3 ? new Vector3(0f, 0.7f, -9f) : new Vector3(0f, 0.7f, -11f);
        cam.transform.position = start + new Vector3(0, 8.1f, -11.5f);
        cam.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.09f, 0.19f);
        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow != null) { follow.target = transform; follow.arenaCenter = null; follow.portraitZoomStrength = 0.055f; }
        cam.fieldOfView = 62f;
    }

    void AddNinja()
    {
        Renderer original = GetComponent<Renderer>();
        Transform existing = transform.Find("Ninja Character");
        GameObject model = existing != null ? existing.gameObject : null;
        if (model == null && ninjaPrefab != null)
        {
            model = Instantiate(ninjaPrefab, transform);
            model.name = "Ninja Character";
        }
        if (model == null)
        {
            if (original != null) original.material.color = purple;
            Debug.LogWarning("Ninja model missing. Use Tools > Ninja Midterm > Fix All 3 Levels.");
            return;
        }
        model.transform.localPosition = new Vector3(0f, -0.40f, 0f);
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one * 1.16f; // Visual only: retain the proven player collider.
        foreach (Collider col in model.GetComponentsInChildren<Collider>()) col.enabled = false;
        Animator animator = model.GetComponent<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        if (ninjaController != null) animator.runtimeAnimatorController = ninjaController;
        animator.applyRootMotion = false;
        Movement movement = GetComponent<Movement>();
        if (movement != null) movement.ConnectAnimator(animator, model.transform);
        if (original != null) original.enabled = false;
        Color[] fabric = { new Color(0.13f, 0.19f, 0.29f), new Color(0.27f, 0.36f, 0.48f), new Color(0.11f, 0.15f, 0.22f), new Color(0.38f, 0.83f, 0.88f) };
        foreach (Renderer part in model.GetComponentsInChildren<Renderer>())
        {
            Material[] originals = part.sharedMaterials;
            if (originals.Length == 0) continue;
            Material[] replacements = new Material[originals.Length];
            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] != null && originals[i].mainTexture != null)
                {
                    replacements[i] = new Material(originals[i]);
                    if (replacements[i].HasProperty("_BaseColor")) replacements[i].SetColor("_BaseColor", fabric[i % fabric.Length]);
                    else if (replacements[i].HasProperty("_Color")) replacements[i].SetColor("_Color", fabric[i % fabric.Length]);
                }
                else replacements[i] = NewMaterial(fabric[i % fabric.Length]);
            }
            part.materials = replacements;
        }
    }

    Material NewMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    GameObject Primitive(string name, PrimitiveType shape, Vector3 position, Vector3 scale, Color color, bool collider = true)
    {
        GameObject go = GameObject.CreatePrimitive(shape);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        Renderer render = go.GetComponent<Renderer>();
        if (render != null) render.material = NewMaterial(color);
        if (!collider)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null) { c.enabled = false; Destroy(c); }
        }
        return go;
    }

    void Platform(float x, float z, float width, float length, Color color, bool moving = false, float elevation = 0f, float travel = 1.5f, float cycle = 4f, bool moveForward = false)
    {
        GameObject platform = Primitive(moving ? "Moving Platform" : "Floating Platform", PrimitiveType.Cube,
            new Vector3(x, -0.55f + elevation, z), new Vector3(width, 1.1f, length), stageArt != null ? stageArt.Surface(color, moving) : color);
        Primitive("Platform Glow Trim", PrimitiveType.Cube, new Vector3(x, 0.035f + elevation, z),
            new Vector3(width + 0.12f, 0.08f, length + 0.12f), new Color(color.r * 0.65f, color.g * 0.75f, color.b * 0.8f), false)
            .transform.SetParent(platform.transform, true);
        for (int side = -1; side <= 1; side += 2)
        {
            Primitive("Rune Edge", PrimitiveType.Cube,
                new Vector3(x + side * (width * 0.42f), 0.105f + elevation, z),
                new Vector3(0.09f, 0.025f, length * 0.68f), stageArt != null ? stageArt.EdgeColor : cyan, false)
                .transform.SetParent(platform.transform, true);
        }
        if (stageArt != null) stageArt.DecoratePlatform(platform.transform, width, length, moving);
        if (moving)
        {
            Rigidbody rb = platform.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            PlatformClipMotion motion = platform.AddComponent<PlatformClipMotion>();
            motion.distance = travel;
            motion.duration = cycle;
            motion.useRelativeClip = true;
            motion.moveForward = moveForward;
        }
    }

    void Medkit(Vector3 position)
    {
        GameObject item = Primitive("Healing Crystal", PrimitiveType.Sphere, position,
            new Vector3(0.55f, 0.55f, 0.55f), new Color(0.22f, 1f, 0.62f));
        item.GetComponent<Collider>().isTrigger = true;
        item.AddComponent<HealingPickup>();
        item.AddComponent<SpinPickup>();
        Primitive("Healing Cross Vertical", PrimitiveType.Cube,
            position + new Vector3(0f, 0.02f, -0.29f), new Vector3(0.10f, 0.32f, 0.07f), Color.white, false)
            .transform.SetParent(item.transform, true);
        Primitive("Healing Cross Horizontal", PrimitiveType.Cube,
            position + new Vector3(0f, 0.02f, -0.30f), new Vector3(0.30f, 0.10f, 0.07f), Color.white, false)
            .transform.SetParent(item.transform, true);
    }

    void Coin(Vector3 position)
    {
        GameObject coin = Primitive("Energy Coin", PrimitiveType.Cylinder, position, new Vector3(0.46f, 0.065f, 0.46f), orange);
        coin.tag = "Coin";
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        coin.GetComponent<Collider>().isTrigger = true;
        coin.AddComponent<SpinPickup>();
        if (stageArt != null) stageArt.DecorateCoin(coin.transform);
    }

    void Hazard(Vector3 position, float size = 0.8f)
    {
        GameObject hazard = Primitive("Danger Spike", PrimitiveType.Cylinder, position,
            new Vector3(size, 0.18f, size), magenta);
        hazard.GetComponent<Collider>().isTrigger = true;
        hazard.AddComponent<DamageZone>();
        Primitive("Spike Tip", PrimitiveType.Capsule, position + Vector3.up * 0.36f,
            new Vector3(0.32f, 0.47f, 0.32f), orange, false).transform.SetParent(hazard.transform, true);
    }

    void Enemy(Vector3 position, float distance)
    {
        GameObject enemy = Primitive("Patrol Drone", PrimitiveType.Capsule, position,
            new Vector3(0.7f, 0.7f, 0.7f), magenta);
        enemy.GetComponent<Collider>().isTrigger = true;
        EnemyVisualRig visualRig = enemy.AddComponent<EnemyVisualRig>();
        visualRig.Initialize(EnemyVisualRig.Kind.Patroller);

        Rigidbody rb = enemy.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        PatrolEnemy patrol = enemy.AddComponent<PatrolEnemy>();
        patrol.offset = new Vector3(distance, 0f, 0f);
    }

    void CreatePortal(float z, bool locked, float elevation = 0f)
    {
        Primitive("Portal Left", PrimitiveType.Cube, new Vector3(-1.15f, 1.2f + elevation, z),
            new Vector3(0.36f, 2.4f, 0.48f), cyan);
        Primitive("Portal Right", PrimitiveType.Cube, new Vector3(1.15f, 1.2f + elevation, z),
            new Vector3(0.36f, 2.4f, 0.48f), cyan);
        Primitive("Portal Crown", PrimitiveType.Cube, new Vector3(0f, 2.48f + elevation, z),
            new Vector3(2.65f, 0.36f, 0.48f), orange);
        portal = Primitive("Exit Portal", PrimitiveType.Cube, new Vector3(0f, 1.28f + elevation, z),
            new Vector3(1.95f, 2.05f, 0.20f), locked ? magenta : cyan);
        portal.tag = "Exit";
        portal.GetComponent<Collider>().isTrigger = true;
        if (stageArt != null)
        {
            stageArt.DecoratePortal(z, elevation);
            Renderer surface = portal.GetComponent<Renderer>();
            Material original = surface != null ? surface.sharedMaterial : null;
            UpdatePortalArt();
            if (original != null && surface.sharedMaterial != original) Destroy(original);
        }
        if (locked) portal.SetActive(false);
    }

    void UpdatePortalArt()
    {
        if (stageArt == null || portal == null) return;
        stageArt.SetPortalReady(portal, stage == 3 ? bossDefeated : coinCount >= coinGoal);
    }

    void CreateEnvironment()
    {
        stageArt = new GameObject("Sky Stage Art").AddComponent<SkyStageArt>();
        stageArt.Initialize(stage);
    }

    void BuildLevelOne()
    {
        // Keep the first three AI platforms at their original heights and centres.
        // The second half becomes a branching temple route with optional side coins.
        coinGoal = 4;
        Color blue = new Color(.22f, .37f, .68f);
        Platform(0f, -11f, 5.7f, 4.85f, blue);
        Platform(0f, -5f, 5.7f, 4.85f, purple, false, .25f);
        Platform(0f, 1f, 5.7f, 4.85f, blue, false, .55f);
        Platform(0f, 7f, 5.7f, 4.85f, purple, false, .35f);
        Platform(1.5f, 13f, 4.6f, 4.6f, blue, false, .65f);
        // Two alternative landing pads with a clear gap between them.
        Platform(-2.05f, 18.5f, 3.0f, 4.3f, purple, false, .45f);
        Platform(2.05f, 18.5f, 3.0f, 4.3f, blue, false, .45f);
        Platform(0f, 24f, 5.8f, 4.9f, blue, false, .7f);
        Coin(new Vector3(0f, 1f, -5f));
        Coin(new Vector3(-1.4f, 1.3f, 1f));
        Coin(new Vector3(1.5f, 1.1f, 7f));
        Coin(new Vector3(1.5f, 1.4f, 13f));
        Coin(new Vector3(-2.05f, 1.2f, 18.5f));
        Coin(new Vector3(2.05f, 1.2f, 18.5f));
        Coin(new Vector3(0f, 1.45f, 23f));
        Hazard(new Vector3(1.8f, .43f, -3.9f));
        Hazard(new Vector3(-1.8f, .53f, 6f));
        Hazard(new Vector3(2.7f, .83f, 14f));
        Hazard(new Vector3(2.8f, .63f, 19.5f));
        if (!HasConfiguredWaves()) Enemy(new Vector3(0f, 1.4f, 1f), 1.4f);
        Enemy(new Vector3(0f, 1.5f, 23f), 1.25f);
        Medkit(new Vector3(1.1f, 1.28f, 7.9f));
        Medkit(new Vector3(-1.1f, 1.2f, 18.5f));
        CreatePortal(24.8f, false, .7f);
    }

    void BuildLevelTwo()
    {
        // A timing-focused route: lateral ferry, staggered islands, a second ferry.
        coinGoal = 5;
        Color slate = new Color(.20f, .42f, .53f);
        Platform(0f, -11f, 5.8f, 4.8f, purple);
        Platform(0f, -5f, 4.9f, 4.7f, slate, false, .35f);
        Platform(-.8f, 1f, 4.3f, 4.5f, cyan, true, .45f, 1.5f, 5.5f);
        Platform(0f, 7f, 5.2f, 4.8f, purple, false, .8f);
        Platform(1.6f, 13f, 4.3f, 4.6f, slate, false, .45f);
        Platform(.3f, 18.8f, 4.2f, 4.5f, cyan, true, .45f, 1.0f, 5.2f, true);
        Platform(-1.45f, 24.6f, 4.4f, 4.7f, purple, false, .65f);
        Platform(0f, 30.4f, 5.8f, 4.8f, slate, false, .45f);
        // Coins remain on stable platforms; no floating coin can be stranded by ferry motion.
        Coin(new Vector3(0f, 1.08f, -5f));
        Coin(new Vector3(-1.2f, 1.55f, 7f));
        Coin(new Vector3(1.2f, 1.55f, 7f));
        Coin(new Vector3(.6f, 1.2f, 12.8f));
        Coin(new Vector3(2.55f, 1.2f, 13.6f));
        Coin(new Vector3(-2.3f, 1.4f, 24.4f));
        Coin(new Vector3(-.45f, 1.4f, 25.3f));
        Coin(new Vector3(0f, 1.2f, 29.5f));
        Hazard(new Vector3(-1.5f, .53f, -4f));
        Hazard(new Vector3(1.6f, .53f, -5f));
        Hazard(new Vector3(0f, .98f, 8f));
        Hazard(new Vector3(1.6f, .63f, 14.3f));
        Hazard(new Vector3(-1.45f, .83f, 23.3f));
        Hazard(new Vector3(1.65f, .63f, 29.4f));
        if (!HasConfiguredWaves())
        {
            Enemy(new Vector3(0f, 1.2f, -4f), 1.35f);
            Enemy(new Vector3(0f, 1.65f, 7f), 1.9f);
        }
        Enemy(new Vector3(-1.45f, 1.5f, 24.6f), 1.1f);
        Medkit(new Vector3(1.5f, 1.55f, 6.5f));
        Medkit(new Vector3(-1.3f, 1.2f, 30.2f));
        CreatePortal(31.1f, false, .45f);
    }

    void BuildBossLevel()
    {
        coinGoal = 0;
        Platform(0, -9f, 5.6f, 5f, purple);
        Platform(.8f, -3.6f, 3.8f, 3.6f, purple);
        Platform(0, 9f, 12.8f, 17.6f, new Color(.35f, .18f, .46f));
        for (int i = -2; i <= 2; i++)
            Primitive("Boss Arena Marker", PrimitiveType.Cube,
                new Vector3(i * 2.3f, .08f, 4.5f), new Vector3(1.1f, .12f, .35f), cyan, false);
        Hazard(new Vector3(-4.8f, .2f, 5.5f), 1.1f);
        Hazard(new Vector3(4.8f, .2f, 5.5f), 1.1f);
        Hazard(new Vector3(-3.1f, .2f, 12f), 1.0f);
        Hazard(new Vector3(3.1f, .2f, 12f), 1.0f);
        Medkit(new Vector3(-4.7f, .85f, 8.5f));
        GameObject guardian = Primitive("Guardian Boss", PrimitiveType.Capsule,
            new Vector3(0f, 1.7f, 10f), Vector3.one * 1.55f, magenta);
        EnemyVisualRig guardianVisual = guardian.AddComponent<EnemyVisualRig>();
        guardianVisual.Initialize(EnemyVisualRig.Kind.Guardian);
        boss = guardian.AddComponent<BossEnemy>();
        boss.maxHP = 12;
        boss.target = transform;
        boss.level = this;
        boss.arenaEntryZ = .2f;
        CreatePortal(16f, true);
    }

    void CreateCanvasHUD()
    {
        GameObject root = new GameObject("Ninja HUD Canvas", typeof(RectTransform));
        gameplayHUD = root.AddComponent<SkyGameplayHUD>();
        gameplayHUD.Build(stage);
    }

    public void CollectCoin()
    {
        coinCount++;
        UpdatePortalArt();
        if (beginnerHintPending) FinishBeginnerHint();
        ShowMessage(coinCount >= coinGoal ? SkyLocalization.T("Portal unlocked!") : SkyLocalization.F("Coins collected: {0}/{1}", coinCount, coinGoal), 2.2f);
    }

    public void TryExit()
    {
        if (JuicePass.Transitioning || exitPending || GameOverScreen.IsOpen || (health != null && health.IsDead)) return;
        if (stage == 3 && !bossDefeated)
        {
            ShowMessage(SkyLocalization.T("Defeat the boss first!"), 2.4f);
            return;
        }
        if (coinCount < coinGoal)
        {
            ShowMessage(SkyLocalization.F("Collect {0} more coins!", coinGoal - coinCount), 2.3f);
            return;
        }

        exitPending = true;
        var movement = GetComponent<Movement>();
        if (movement != null) movement.ClearMotion();
        int elapsed = Mathf.Max(0, Mathf.FloorToInt(activePlaySeconds));
        int hp = health != null ? health.CurrentHP : 3;
        GameAudio.Play("Win");
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.CompleteLevel(
                stage,
                0,
                coinCount,
                elapsed,
                hp
            );
        }
        else
        {
            Debug.LogWarning("SaveManager was not found!");
        }
        string nextScene = stage == 1 ? "Level2" : stage == 2 ? "Level3" : "Win";
        void ContinueToNext()
        {
            if (this != null) JuicePass.ChangeScene(nextScene, JuicePass.Event.Win, transform.position + Vector3.up * .25f);
        }
        if (stage < 3)
            SkyResultsScreen.OpenLevel(stage, elapsed, coinCount, hp, ContinueToNext);
        else ContinueToNext();

    }

    public void ShowBossPhase(int phase)
    {
        ShowMessage(SkyLocalization.F("GUARDIAN PHASE {0} / 3", phase), 3f);
    }

    public void OnBossDefeated()
    {
        bossDefeated = true;
        if (portal != null) portal.SetActive(true);
        UpdatePortalArt();
        ShowMessage(SkyLocalization.T("GUARDIAN DEFEATED! Enter the portal!"), 8f);
    }

    void ShowMessage(string text, float duration)
    {
        message = text;
        messageUntil = Time.time + duration;
    }

    private void FinishBeginnerHint()
    {
        beginnerHintPending = false;
        PlayerPrefs.SetInt(BeginnerHintPref, 1);
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool paused) { applicationPaused = paused; }

    void Update()
    {
        // Scaled gameplay time: excludes pauses, ads, death modal and hit-stop.
        if (!applicationPaused && !exitPending && !JuicePass.Transitioning &&
            !GameOverScreen.IsOpen && (health == null || !health.IsDead))
            activePlaySeconds += Time.deltaTime;
        if (gameplayHUD == null) return;
        if (beginnerHintPending && !exitPending && !GameOverScreen.IsOpen && Time.timeScale > 0f && Time.time >= messageUntil && (health == null || !health.IsDead))
        {
            ShowMessage(SkyLocalization.F("Reach the portal. Collect {0} coins!", coinGoal), 5f);
            FinishBeginnerHint();
        }
        int hp = health != null ? health.CurrentHP : 3;
        int maxHP = health != null ? health.maxHP : 3;
        int guardianHP = boss != null ? boss.CurrentHP : 0;
        int guardianMax = boss != null ? boss.maxHP : 12;
        gameplayHUD.Refresh(hp, maxHP, coinCount, coinGoal, guardianHP, guardianMax,
            bossDefeated, Time.time < messageUntil ? message : null);
    }
}
