using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

// One scene-local VFX service. No changes to audio or save services.
public sealed class JuicePass : MonoBehaviour
{
    public enum Event { Hit, Hurt, Pickup, Death, Jump, Landing, Win }
    public static JuicePass Instance { get; private set; }
    private const string EffectsPref = "Ninja.VisualEffects";
    public static bool EffectsOn { get; private set; } = true;
    public static bool Transitioning { get; private set; }
    private static bool paused;
    private bool ownsFreeze;
    private Coroutine freezeRoutine;
    private float shakeLeft, shakeStrength;
    private Volume volume;
    private VolumeProfile profile;
    private UniversalAdditionalCameraData cameraData;
    private Material particleMaterial;
    private ParticleSystem[] pool;
    private int poolIndex;
    private float fpsTimer;
    private int frames;
    private string fpsText = "Measuring FPS...";
    private GameObject hudRoot;
    private TextMeshProUGUI fpsLabel, switchLabel;
    private Button switchButton;
    private bool previousVolumeEnabled;
    private VolumeProfile previousProfile;
    private bool previousPost;
    private LayerMask previousMask;
    private bool createdVolume;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Instance = null; EffectsOn = true; Transitioning = false; paused = false; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadEffectsPreference() { EffectsOn = PlayerPrefs.GetInt(EffectsPref, 1) != 0; }

    public static void SetEffectsEnabled(bool enabled)
    {
        EffectsOn = enabled;
        PlayerPrefs.SetInt(EffectsPref, enabled ? 1 : 0);
        PlayerPrefs.Save();
        if (Instance != null) Instance.ApplySwitch();
    }

    public static void Install(Camera cam)
    {
        if (Instance != null || cam == null) return;
        var service = new GameObject("Week13 Juice Pass").AddComponent<JuicePass>();
        service.Setup(cam);
    }

    void Awake()
    {
        Instance = this;
        paused = false;
        Transitioning = false;
        Application.targetFrameRate = 60;
    }

    void Setup(Camera cam)
    {
        cameraData = cam.GetUniversalAdditionalCameraData();
        previousPost = cameraData.renderPostProcessing;
        previousMask = cameraData.volumeLayerMask;
        var existing = GameObject.Find("Global Volume");
        volume = existing != null ? existing.GetComponent<Volume>() : null;
        if (volume == null)
        {
            volume = new GameObject("Week13 Global Volume").AddComponent<Volume>();
            createdVolume = true;
        }
        previousProfile = volume.sharedProfile;
        previousVolumeEnabled = volume.enabled;
        volume.isGlobal = true;
        cameraData.volumeLayerMask = previousMask | (1 << volume.gameObject.layer);
        profile = ScriptableObject.CreateInstance<VolumeProfile>();
        profile.name = "Week13 Mobile Profile";
        var bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(0.9f);
        bloom.intensity.Override(0.45f);
        bloom.scatter.Override(0.5f);
        bloom.highQualityFiltering.Override(false);
        bloom.downscale.Override(BloomDownscaleMode.Quarter);
        bloom.maxIterations.Override(4);
        var color = profile.Add<ColorAdjustments>(true);
        color.contrast.Override(10f);
        color.saturation.Override(5f);
        var vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.2f);
        vignette.smoothness.Override(0.4f);
        volume.sharedProfile = profile;
        CreateHud();
        ApplySwitch();

        var shader = Resources.Load<Shader>("Week13/ParticleBurst");
        if (shader == null) { Debug.LogError("Week13 particle shader missing."); return; }
        particleMaterial = new Material(shader) { name = "Week13 shared particle material" };
        pool = new ParticleSystem[8];
        for (int i = 0; i < pool.Length; i++) pool[i] = CreateEmitter(i);
    }

    ParticleSystem CreateEmitter(int i)
    {
        var go = new GameObject("Week13 Burst " + i);
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.5f;
        main.maxParticles = 50;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.None; // bounded pool, no leaked objects
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.48f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.15f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 4f);
        var emission = ps.emission;
        emission.enabled = false; // explicit Emit call per event
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.15f;
        var life = ps.colorOverLifetime;
        life.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0.9f, 0.3f), new GradientAlphaKey(0, 1) });
        life.color = new ParticleSystem.MinMaxGradient(gradient);
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0));
        var rend = ps.GetComponent<ParticleSystemRenderer>();
        rend.sharedMaterial = particleMaterial;
        rend.renderMode = ParticleSystemRenderMode.Billboard;
        rend.SetActiveVertexStreams(new System.Collections.Generic.List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV });
        rend.shadowCastingMode = ShadowCastingMode.Off;
        rend.receiveShadows = false;
        return ps;
    }

    public static void Burst(Event kind, Vector3 position)
    {
        var self = Instance;
        if (!EffectsOn || self == null || self.pool == null || paused) return;
        int count; Color col; float speed; float size; float gravity;
        switch (kind)
        {
            case Event.Hit: count = 22; col = new Color(1, .55f, .12f); speed = 5f; size = .13f; gravity = .7f; break;
            case Event.Hurt: count = 16; col = new Color(1, .15f, .22f); speed = 3.5f; size = .12f; gravity = .3f; break;
            case Event.Pickup: count = 14; col = new Color(1, .8f, .2f); speed = 2.4f; size = .12f; gravity = -.2f; break;
            case Event.Death: count = 28; col = new Color(.75f, .25f, 1); speed = 4.5f; size = .19f; gravity = .3f; break;
            case Event.Jump: count = 12; col = new Color(.4f,.85f,1); speed = 2f; size = .12f; gravity = .2f; break;
            case Event.Landing: count = 12; col = new Color(.68f, .75f, .85f); speed = 1.5f; size = .12f; gravity = .15f; break;
            default: count = 30; col = new Color(.25f, 1, .85f); speed = 4.5f; size = .18f; gravity = -.2f; break;
        }
        var ps = self.pool[self.poolIndex++ % self.pool.Length];
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.transform.position = position;
        var main = ps.main;
        main.startColor = col;
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * .45f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * .55f, size);
        main.gravityModifier = gravity;
        ps.Play();
        ps.Emit(count);
    }

    public static void StrongHit(Vector3 pos, Renderer target = null)
    {
        if (!EffectsOn || Instance == null || paused || Transitioning) return;
        Burst(Event.Hit, pos);
        if (target != null)
        {
            var flash = target.GetComponent<JuiceHitFlash>();
            if (flash == null) flash = target.gameObject.AddComponent<JuiceHitFlash>();
            flash.Flash();
        }
        Impact();
    }

    public static void Impact()
    {
        if (!EffectsOn || Instance == null || paused || Transitioning) return;
        Instance.shakeLeft = .2f;
        Instance.shakeStrength = .12f;
        if (!Instance.ownsFreeze && Time.timeScale > 0f)
            Instance.freezeRoutine = Instance.StartCoroutine(Instance.Freeze());
    }

    IEnumerator Freeze()
    {
        ownsFreeze = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(.05f);
        ownsFreeze = false;
        freezeRoutine = null;
        if (!paused) Time.timeScale = 1f;
    }

    void CancelFreeze()
    {
        if (freezeRoutine != null) StopCoroutine(freezeRoutine);
        freezeRoutine = null;
        if (ownsFreeze && !paused) Time.timeScale = 1f;
        ownsFreeze = false;
    }

    // PauseMenu owns the pause state. Cancelling a hit stop must not unpause it.
    public static void SetPaused(bool value)
    {
        paused = value;
        if (Instance != null)
        {
            Instance.CancelFreeze();
            Instance.shakeLeft = 0f;
        }
    }

    public static Vector3 CameraOffset(Transform cameraTransform)
    {
        var self = Instance;
        if (self == null || !EffectsOn || paused || self.shakeLeft <= 0f) return Vector3.zero;
        float k = self.shakeLeft / .2f;
        // Deterministic offsets avoid changing Unity's gameplay random sequence.
        float t = Time.time * 95f;
        return (cameraTransform.right * Mathf.Sin(t) + cameraTransform.up * Mathf.Cos(t * 1.33f)) * (self.shakeStrength * k * k);
    }

    public static void ChangeScene(string sceneName, Event kind, Vector3 position)
    {
        if (Transitioning) return;
        if (Instance == null) { SceneManager.LoadScene(sceneName); return; }
        Transitioning = true;
        Burst(kind, position);
        Instance.StartCoroutine(Instance.FinishScene(sceneName));
    }

    IEnumerator FinishScene(string sceneName)
    {
        // Same short delay with effects ON and OFF, so comparison remains fair.
        yield return new WaitForSeconds(.45f);
        Transitioning = false;
        SceneManager.LoadScene(sceneName);
    }

    void ApplySwitch()
    {
        if (volume != null) volume.enabled = EffectsOn;
        if (cameraData != null) cameraData.renderPostProcessing = EffectsOn;
        if (switchLabel != null) switchLabel.text = SkyLocalization.T(EffectsOn ? "FX ON" : "FX OFF");
        if (!EffectsOn)
        {
            CancelFreeze();
            shakeLeft = 0;
            if (pool != null) foreach (var ps in pool) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach (var flash in FindObjectsByType<JuiceHitFlash>(FindObjectsSortMode.None)) flash.Clear();
        }
    }

    void Update()
    {
        shakeLeft = Mathf.Max(0, shakeLeft - Time.deltaTime);
        fpsTimer += Time.unscaledDeltaTime;
        frames++;
        if (fpsTimer >= .5f)
        {
            fpsText = Mathf.RoundToInt(frames / fpsTimer) + " FPS";
            if (fpsLabel != null) fpsLabel.text = fpsText;
            fpsTimer = 0;
            frames = 0;
        }
        if (hudRoot != null && hudRoot.activeSelf == paused) hudRoot.SetActive(!paused);
        if (switchButton != null) switchButton.interactable = !Transitioning;
        if (!paused && !Transitioning && Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame) Toggle();
    }
    void Toggle() { if (paused || Transitioning) return; SetEffectsEnabled(!EffectsOn); }

    // Touch-friendly Canvas buttons use the project's existing Input System EventSystem.
    void CreateHud()
    {
        hudRoot = new GameObject("Week13 FPS and FX Toggle", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        hudRoot.transform.SetParent(transform, false);
        var canvas = hudRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 15;
        var scaler = hudRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(720, 1280);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0;
        var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
        safe.transform.SetParent(hudRoot.transform, false);
        var sr = safe.GetComponent<RectTransform>();
        sr.anchorMin = Vector2.zero; sr.anchorMax = Vector2.one;
        sr.offsetMin = Vector2.zero; sr.offsetMax = Vector2.zero;
        var fpsPanel = Panel("FPS", safe.transform, 190, 40, false);
        fpsLabel = Label(fpsPanel.transform, fpsText);
        var toggle = Panel("FX comparison button", safe.transform, 236, 50, true);
        switchButton = toggle.gameObject.AddComponent<Button>();
        switchButton.targetGraphic = toggle;
        var nav = switchButton.navigation; nav.mode = Navigation.Mode.None; switchButton.navigation = nav;
        switchButton.onClick.AddListener(Toggle);
        switchLabel = Label(toggle.transform, EffectsOn ? "FX ON" : "FX OFF");
    }
    static Image Panel(string name, Transform parent, float y, float height, bool touch)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1,1);
        rt.anchoredPosition = new Vector2(-14,-y);
        rt.sizeDelta = new Vector2(146,height);
        var image = go.GetComponent<Image>();
        image.color = new Color(.035f,.07f,.15f,.88f);
        image.raycastTarget = touch;
        return image;
    }
    static TextMeshProUGUI Label(Transform parent, string value)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent,false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        var label = go.GetComponent<TextMeshProUGUI>();
        label.text = SkyLocalization.T(value); label.fontSize = 23; SkyLocalization.Style(label, 23); label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center; label.color = Color.white;
        rt.offsetMin = new Vector2(6f, 2f); rt.offsetMax = new Vector2(-6f, -2f);
        label.fontSizeMin = 12f;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Truncate;
        label.raycastTarget = false;
        return label;
    }

    void OnDisable()
    {
        CancelFreeze();
        if (Instance == this) { Instance = null; Transitioning = false; paused = false; }
    }
    void OnDestroy()
    {
        if (cameraData != null) { cameraData.renderPostProcessing = previousPost; cameraData.volumeLayerMask = previousMask; }
        if (volume != null)
        {
            if (createdVolume) Destroy(volume.gameObject);
            else { volume.sharedProfile = previousProfile; volume.enabled = previousVolumeEnabled; }
        }
        if (profile != null)
        {
            foreach (var component in profile.components) Destroy(component);
            Destroy(profile);
        }
        if (particleMaterial != null) Destroy(particleMaterial);
    }
}
