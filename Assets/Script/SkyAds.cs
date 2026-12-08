using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// Persistent, test-only advertising service. Gameplay does not depend on ad availability.
public sealed class SkyAds : MonoBehaviour
{
    private const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
    private const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    private const string BannerId = "ca-app-pub-3940256099942544/6300978111";
    public const string PrivacyUrl = "https://zzhakayev.github.io/Ninja_Sky_Trial/privacy.html";
    private const float InterstitialInterval = 180f;
    private static SkyAds instance;
    private readonly ConcurrentQueue<Action> callbacks = new ConcurrentQueue<Action>();
    private RewardedAd rewarded;
    private InterstitialAd interstitial;
    private BannerView banner;
    private bool initializing, initialized, requestingReward, requestingInterstitial;
    private bool fullScreen, privacyBusy, homeVisible;
    private bool consentAllowed, privacyRequired;
    private float nextRewardLoad, nextInterstitialLoad, nextBannerLoad;
    private float lastInterstitial = -InterstitialInterval;
    private int bannerGeneration;
    private bool CanRequest => initialized && consentAllowed;
    public static bool IsShowingFullScreen => instance != null && instance.fullScreen;
    public static bool PrivacyRequired => instance != null && instance.privacyRequired;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { instance = null; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (instance != null) return;
        var go = new GameObject("Sky Ads Service");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SkyAds>();
    }

    private void Start()
    {
        GameOverScreen.RewardedReady = IsRewardReady;
        GameOverScreen.ShowRewarded = ShowRewarded;
        SceneManager.activeSceneChanged += SceneChanged;
        // Refresh consent every app launch. If it fails, never bypass CanRequestAds.
        ConsentInformation.Update(new ConsentRequestParameters(), error => Post(() =>
        {
            if (error != null) { Debug.LogWarning("UMP update: " + error.Message); InitializeIfAllowed(); return; }
            ConsentForm.LoadAndShowConsentFormIfRequired(formError => Post(() =>
            {
                if (formError != null) Debug.LogWarning("UMP form: " + formError.Message);
                InitializeIfAllowed();
            }));
        }));
    }

    // SDK callbacks may originate on another thread. Drain on Unity's Update,
    // including during Game Over when Time.timeScale is zero.
    private void Post(Action action) { callbacks.Enqueue(action); }
    private void InitializeIfAllowed()
    {
        // UMP state is refreshed at completion of consent operations, not every frame.
        consentAllowed = ConsentInformation.CanRequestAds();
        privacyRequired = ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        if (initializing || initialized || !consentAllowed) return;
        initializing = true;
        MobileAds.Initialize(_ => Post(() =>
        {
            initializing = false; initialized = true;
            Debug.Log("AdMob test SDK initialized");
        }));
    }

    private void Update()
    {
        while (callbacks.TryDequeue(out var action))
        {
            try { action(); } catch (Exception e) { Debug.LogException(e); }
        }
        if (!CanRequest || privacyBusy || fullScreen) return;
        float now = Time.realtimeSinceStartup;
        if (!requestingReward && (rewarded == null || !rewarded.CanShowAd()) && now >= nextRewardLoad) LoadRewarded();
        if (!requestingInterstitial && (interstitial == null || !interstitial.CanShowAd()) && now >= nextInterstitialLoad) LoadInterstitial();
        if (homeVisible && SceneManager.GetActiveScene().name == "Main menu" && banner == null && now >= nextBannerLoad) LoadBanner();
    }

    private void LoadRewarded()
    {
        requestingReward = true;
        rewarded?.Destroy(); rewarded = null;
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) => Post(() =>
        {
            requestingReward = false;
            if (error != null || ad == null || !CanRequest)
            {
                ad?.Destroy(); nextRewardLoad = Time.realtimeSinceStartup + 15f;
                if (error != null) Debug.LogWarning("Rewarded load: " + error);
                return;
            }
            rewarded = ad;
            Debug.Log("Test rewarded ready");
        }));
    }

    private bool IsRewardReady() => CanRequest && !privacyBusy && !fullScreen && rewarded != null && rewarded.CanShowAd();

    private void ShowRewarded(Action<bool> completed)
    {
        if (!IsRewardReady()) { completed(false); return; }
        var ad = rewarded;
        rewarded = null;
        fullScreen = true;
        bool earned = false, finished = false;
        void Finish(bool success)
        {
            if (finished) return;
            finished = true; fullScreen = false;
            ad.Destroy(); nextRewardLoad = Time.realtimeSinceStartup + 1f;
            completed(success);
        }
        ad.OnAdFullScreenContentClosed += () => Post(() => Finish(earned));
        ad.OnAdFullScreenContentFailed += error => Post(() => { Debug.LogWarning("Rewarded show: " + error); Finish(false); });
        try
        {
            ad.Show(reward => Post(() =>
            {
                if (finished) return;
                earned = true; // The only place that grants eligibility for a revive.
                Debug.Log("Test reward earned: " + reward.Amount);
            }));
        }
        catch (Exception e) { Debug.LogWarning(e.Message); Finish(false); }
    }

    private void LoadInterstitial()
    {
        requestingInterstitial = true;
        interstitial?.Destroy(); interstitial = null;
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) => Post(() =>
        {
            requestingInterstitial = false;
            if (error != null || ad == null || !CanRequest)
            {
                ad?.Destroy(); nextInterstitialLoad = Time.realtimeSinceStartup + 15f;
                if (error != null) Debug.LogWarning("Interstitial load: " + error);
                return;
            }
            interstitial = ad;
            Debug.Log("Test interstitial ready");
        }));
    }

    // Called only from a successful Level1->Level2 or Level2->Level3 exit.
    public static void BetweenLevels(Action next)
    {
        if (instance == null) { next(); return; }
        instance.ShowInterstitial(next);
    }
    private void ShowInterstitial(Action next)
    {
        if (!CanRequest || privacyBusy || fullScreen || interstitial == null || !interstitial.CanShowAd() ||
            Time.realtimeSinceStartup - lastInterstitial < InterstitialInterval) { next(); return; }
        var ad = interstitial; interstitial = null;
        fullScreen = true;
        lastInterstitial = Time.realtimeSinceStartup;
        JuicePass.SetPaused(true);
        Time.timeScale = 0f;
        GameAudio.Pause(true);
        bool finished = false;
        void Finish()
        {
            if (finished) return;
            finished = true; fullScreen = false;
            ad.Destroy(); nextInterstitialLoad = Time.realtimeSinceStartup + 1f;
            lastInterstitial = Time.realtimeSinceStartup; // 180s from dismissal, conservative.
            JuicePass.SetPaused(false); Time.timeScale = 1f; GameAudio.Pause(false);
            next();
        }
        ad.OnAdFullScreenContentClosed += () => Post(Finish);
        ad.OnAdFullScreenContentFailed += error => Post(() => { Debug.LogWarning("Interstitial show: " + error); Finish(); });
        try { ad.Show(); }
        catch (Exception e) { Debug.LogWarning(e.Message); Finish(); }
    }

    // Show only on the main menu home panel. Destroy before any gameplay scene.
    public static void SetHomeVisible(bool visible)
    {
        if (instance == null) return;
        instance.homeVisible = visible;
        if (!visible) instance.DestroyBanner();
    }
    private void SceneChanged(Scene oldScene, Scene newScene)
    {
        if (newScene.name != "Main menu") { homeVisible = false; DestroyBanner(); }
    }
    private void LoadBanner()
    {
        int token = ++bannerGeneration;
        var ad = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner = ad;
        // Created only while Home is visible. LoadAd displays the banner by default.
        // Do not hide before loading or call Show again for each refresh callback.
        bool reported = false;
        ad.OnBannerAdLoaded += () => Post(() =>
        {
            if (token != bannerGeneration) return;
            if (!homeVisible || !CanRequest || privacyBusy || SceneManager.GetActiveScene().name != "Main menu")
            {
                DestroyBanner();
                return;
            }
#if UNITY_EDITOR
            FixEditorBannerOrder();
#endif
            if (!reported)
            {
                reported = true;
                Debug.Log("Test menu banner loaded");
            }
        });
        ad.OnBannerAdLoadFailed += error => Post(() =>
        {
            if (token != bannerGeneration) return;
            Debug.LogWarning("Banner load: " + error);
            DestroyBanner(); nextBannerLoad = Time.realtimeSinceStartup + 15f;
        });
        ad.LoadAd(new AdRequest());
    }
#if UNITY_EDITOR
    // The SDK's Editor placeholder is a real Canvas instantiated from its own prefab.
    // Set order on the instantiated Canvas, not the prefab asset, above our menu.
    // Android uses the native SDK banner; this code is excluded from phone builds.
    private static void FixEditorBannerOrder()
    {
        var prefab = Resources.Load<GameObject>("PlaceholderAds/Banners/BANNER");
        if (prefab == null) return;
        string cloneName = prefab.name + "(Clone)";
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name != cloneName) continue;
            var canvas = root.GetComponent<Canvas>();
            if (canvas != null) canvas.sortingOrder = 32767;
        }
    }
#endif
    private void DestroyBanner()
    {
        bannerGeneration++;
        banner?.Destroy(); banner = null;
    }

    public static void OpenPrivacyPolicy() => Application.OpenURL(PrivacyUrl);
    public static void OpenPrivacyOptions()
    {
        var self = instance;
        if (self == null || self.privacyBusy || self.fullScreen || !PrivacyRequired) return;
        self.privacyBusy = true;
        self.DestroyBanner();
        ConsentForm.ShowPrivacyOptionsForm(error => self.Post(() =>
        {
            self.privacyBusy = false;
            if (error != null) Debug.LogWarning("Privacy options: " + error.Message);
            self.rewarded?.Destroy(); self.rewarded = null;
            self.interstitial?.Destroy(); self.interstitial = null;
            self.InitializeIfAllowed();
        }));
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= SceneChanged;
        DestroyBanner();
        rewarded?.Destroy();
        // In the Unity Editor, SDK 11.7.0's DestroyInterstitial accesses the
        // lazy BaseAdClient.AdBehaviour property. During Play Mode teardown
        // that object may already be destroyed, so this would create a new
        // GameObject while Unity is unloading the scene. The Editor owns and
        // removes the remaining placeholder objects at the end of Play Mode.
        // Keep normal native Android/iOS ad disposal unchanged.
#if !UNITY_EDITOR
        interstitial?.Destroy();
#endif
        rewarded = null;
        interstitial = null;
        if (instance == this)
        {
            GameOverScreen.RewardedReady = null; GameOverScreen.ShowRewarded = null;
            instance = null;
        }
    }
}
