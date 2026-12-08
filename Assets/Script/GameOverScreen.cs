using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Scene-local defeat UI. The ad service supplies real reward results later.
public sealed class GameOverScreen : MonoBehaviour
{
    // Adapter contract: call completed(true) ONLY if Google reports the earned reward,
    // after full-screen content has closed. Call false for failure or early close.
    // Completion must run on Unity's main thread, exactly once per request.
    public static Func<bool> RewardedReady;
    public static Action<Action<bool>> ShowRewarded;
    private static GameOverScreen active;
    public static bool IsOpen => active != null;

    private GameObject overlay;
    private Health health;
    private Button reviveButton, restartButton, menuButton;
    private TextMeshProUGUI status;
    private bool pending, usedRevive;
    private bool? lastReady;
    private int requestId;
    private static readonly Color Navy = new Color32(10, 20, 40, 255);
    private static readonly Color Cyan = new Color32(62, 228, 244, 255);
    private static readonly Color White = new Color32(235, 245, 255, 255);
    private static readonly Color Pink = new Color32(255, 103, 162, 255);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        active = null;
        RewardedReady = null;
        ShowRewarded = null;
    }

    public void Open(Health owner, bool fell)
    {
        if (IsOpen || JuicePass.Transitioning || owner == null || !owner.IsDead) return;
        active = this;
        health = owner;
        // Cancel a possible hit-stop before taking ownership of the pause.
        JuicePass.SetPaused(true);
        Time.timeScale = 0f;
        GameAudio.Pause(true);
        Build(fell);
        lastReady = null;
        RefreshAvailability();
    }

    private bool CanRevive()
    {
        if (usedRevive || pending || health == null || !health.IsDead ||
            ShowRewarded == null || RewardedReady == null) return false;
        try { return RewardedReady(); }
        catch (Exception e) { Debug.LogWarning("Rewarded readiness: " + e.Message); return false; }
    }

    private void Update()
    {
        if (active == this && !pending) RefreshAvailability();
    }

    private void RefreshAvailability()
    {
        if (reviveButton == null) return;
        bool ready = CanRevive();
        if (lastReady == ready) return;
        lastReady = ready;
        reviveButton.interactable = ready;
        status.text = SkyLocalization.T(usedRevive ? "REVIVE ALREADY USED" : ready ? "ONE REVIVE AVAILABLE" : "REWARDED AD NOT AVAILABLE");
    }

    private void RequestRevive()
    {
        if (active != this || !CanRevive()) return;
        pending = true;
        reviveButton.interactable = restartButton.interactable = menuButton.interactable = false;
        status.text = SkyLocalization.T("OPENING REWARDED AD...");
        int id = ++requestId;
        try { ShowRewarded(earned => OnRewardCompleted(id, earned)); }
        catch (Exception e)
        {
            Debug.LogWarning("Rewarded ad: " + e.Message);
            OnRewardCompleted(id, false);
        }
    }

    private void OnRewardCompleted(int id, bool earned)
    {
        if (this == null || active != this || !pending || id != requestId) return;
        pending = false;
        if (earned && !usedRevive && health != null && health.IsDead)
        {
            usedRevive = true;
            health.RestoreAfterReward();
            Close();
            GameAudio.Play("Pickup", .8f);
            return;
        }
        restartButton.interactable = menuButton.interactable = true;
        lastReady = null;
        RefreshAvailability();
        status.text = SkyLocalization.T("NO REWARD EARNED");
    }

    private void Restart()
    {
        if (active != this || pending) return;
        string scene = SceneManager.GetActiveScene().name;
        Close();
        GameAudio.Play("Click", .65f);
        SceneManager.LoadScene(scene);
    }

    private void MainMenu()
    {
        if (active != this || pending) return;
        Close();
        GameAudio.Play("Click", .65f);
        SceneManager.LoadScene("Main menu");
    }

    private void Close()
    {
        if (active != this) return;
        active = null;
        pending = false;
        requestId++;
        if (overlay != null) { overlay.SetActive(false); Destroy(overlay); }
        overlay = null;
        JuicePass.SetPaused(false);
        Time.timeScale = 1f;
        GameAudio.Pause(false);
    }

    private void OnDestroy() { if (active == this) Close(); }

    private void Build(bool fell)
    {
        overlay = new GameObject("Game Over Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = overlay.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(720, 1280);
        scaler.matchWidthOrHeight = Screen.width <= Screen.height ? 0 : 1;
        var shade = new GameObject("Modal backdrop", typeof(RectTransform), typeof(Image));
        shade.transform.SetParent(overlay.transform, false);
        Stretch(shade.GetComponent<RectTransform>());
        shade.GetComponent<Image>().color = new Color32(4, 9, 20, 238);
        shade.GetComponent<Image>().raycastTarget = true;
        var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
        safe.transform.SetParent(overlay.transform, false);
        Stretch(safe.GetComponent<RectTransform>());
        var card = Block(safe.transform, "Defeat panel", Vector2.zero, new Vector2(630, 680), Navy);
        Block(card.rectTransform, "Top accent", new Vector2(0, 336), new Vector2(630, 8), Pink);
        Label(card.rectTransform, "Eyebrow", "NINJA SKY TRIAL", new Vector2(0, 270), new Vector2(590, 42), 24, Cyan);
        Label(card.rectTransform, "Title", "GAME OVER", new Vector2(0, 202), new Vector2(590, 84), 60, Pink);
        Label(card.rectTransform, "Reason", fell ? "You fell into the abyss." : "You ran out of health.", new Vector2(0, 125), new Vector2(560, 68), 29, White);
        reviveButton = MakeButton(card.rectTransform, "WATCH AD / REVIVE", 40, Cyan, Navy, RequestRevive);
        status = Label(card.rectTransform, "Ad status", "", new Vector2(0, -27), new Vector2(560, 45), 22, White);
        restartButton = MakeButton(card.rectTransform, "RESTART LEVEL", -108, new Color32(37, 58, 91, 255), White, Restart);
        menuButton = MakeButton(card.rectTransform, "MAIN MENU", -211, new Color32(37, 58, 91, 255), White, MainMenu);
    }

    private static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    private static Image Block(Transform parent, string name, Vector2 pos, Vector2 size, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        var rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = pos; rect.sizeDelta = size;
        var image = obj.GetComponent<Image>(); image.color = color; image.raycastTarget = false;
        return image;
    }

    private static TextMeshProUGUI Label(Transform parent, string name, string text, Vector2 pos, Vector2 size, float fontSize, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        var rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = pos; rect.sizeDelta = size;
        var label = obj.GetComponent<TextMeshProUGUI>();
        label.text = SkyLocalization.T(text); label.fontSize = fontSize;
        SkyLocalization.Style(label, fontSize); label.color = color;
        label.fontStyle = FontStyles.Bold; label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.Normal; label.raycastTarget = false;
        return label;
    }

    private static Button MakeButton(Transform parent, string text, float y, Color fill, Color foreground, Action click)
    {
        var image = Block(parent, text, new Vector2(0, y), new Vector2(548, 84), fill);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>(); button.targetGraphic = image;
        var nav = button.navigation; nav.mode = Navigation.Mode.None; button.navigation = nav;
        var colors = button.colors; colors.disabledColor = new Color(.46f,.49f,.57f,.75f); button.colors = colors;
        button.onClick.AddListener(() => click());
        Label(image.rectTransform, "Text", text, Vector2.zero, new Vector2(520, 78), 31, foreground);
        return button;
    }
}
