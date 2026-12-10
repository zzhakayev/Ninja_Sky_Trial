using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One scene-local results canvas. The level modal owns the gameplay pause until
// the next scene is requested; ads keep their existing cooldown and callbacks.
public sealed class SkyResultsScreen : MonoBehaviour
{
    static readonly Color Navy = new Color32(12, 22, 43, 255);
    static readonly Color Cyan = new Color32(52, 226, 233, 255);
    static readonly Color White = new Color32(237, 245, 255, 255);
    static readonly Color Muted = new Color32(158, 181, 211, 255);
    static readonly Color Tile = new Color32(27, 43, 69, 255);
    static readonly Color Gold = new Color32(255, 205, 108, 255);
    private static SkyResultsScreen active;
    public static bool IsOpen => active != null;
    private bool ownsPause, busy;
    private RectTransform safe, card;
    private Button nextButton, menuButton;
    private Sprite rounded;
    private float lastScale = -1f;

    public static void OpenLevel(int stage, int seconds, int coins, int hp, Action proceed)
    {
        if (active != null) return;
        var view = Create(false);
        active = view;
        view.ownsPause = true;
        JuicePass.SetPaused(true);
        Time.timeScale = 0f;
        view.LevelContent(stage, seconds, coins, hp, proceed);
    }

    public static void OpenVictory()
    {
        if (active != null) return;
        JuicePass.SetPaused(false);
        Time.timeScale = 1f;
        var view = Create(true);
        active = view;
        view.VictoryContent();
    }

    private static SkyResultsScreen Create(bool victory)
    {
        // Win may not have active UI in older scene revisions.
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var events = new GameObject("Results EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }
        var root = new GameObject(victory ? "Victory Results Canvas" : "Level Results Canvas",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(720, 1280);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = Screen.width <= Screen.height ? 0f : 1f;
        var view = root.AddComponent<SkyResultsScreen>();
        var tex = Resources.Load<Texture2D>("NinjaReleaseMenu/RoundedPanel");
        if (tex != null)
        {
            float border = Mathf.Min(20, Mathf.Min(tex.width, tex.height) * .25f);
            view.rounded = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }
        var shade = view.Block(root.transform, "Backdrop", Vector2.zero, Vector2.zero,
            victory ? new Color32(7, 14, 29, 255) : new Color32(4, 9, 20, 233), false);
        Stretch(shade.rectTransform);
        shade.raycastTarget = true;
        var area = new GameObject("Results Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
        area.transform.SetParent(root.transform, false);
        view.safe = area.GetComponent<RectTransform>();
        Stretch(view.safe);
        view.card = view.Block(view.safe, "Results Card", Vector2.zero, new Vector2(650, 800), Navy).rectTransform;
        view.Block(view.card, "Top accent", new Vector2(0, 387), new Vector2(590, 5), Cyan);
        Canvas.ForceUpdateCanvases();
        view.Fit();
        return view;
    }

    private void LevelContent(int stage, int seconds, int coins, int hp, Action proceed)
    {
        Label(card, "NINJA SKY TRIAL", 337, 32, 24, Cyan);
        Label(card, SkyLocalization.T("LEVEL COMPLETED!"), 271, 90, 50, Cyan);
        Label(card, SkyLocalization.F("LEVEL {0}", stage) + " / " + StageName(stage), 197, 44, 30, White);
        Metric(112, "PLAY TIME", FormatTime(seconds), White);
        Metric(14, "COINS COLLECTED", coins.ToString(), Gold);
        Metric(-84, "HEALTH LEFT", hp.ToString(), White);
        nextButton = MakeButton("NEXT LEVEL", -206, Cyan, Navy, () => Next(proceed));
        menuButton = MakeButton("MAIN MENU", -306, Tile, White, GoMenu);
    }

    private void VictoryContent()
    {
        SaveData data = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
        Label(card, "NINJA SKY TRIAL", 337, 32, 24, Cyan);
        Label(card, SkyLocalization.T("VICTORY!"), 274, 90, 60, Cyan);
        Label(card, SkyLocalization.T("GUARDIAN DEFEATED"), 198, 50, 30, White);
        Label(card, SkyLocalization.T("LAST COMPLETED RUNS"), 138, 38, 26, Muted);
        for (int i = 1; i <= 3; i++)
        {
            LevelResult result = data != null ? data.GetLevelResult(i) : null;
            string value = result == null ? SkyLocalization.T("NO RESULT RECORDED") :
                FormatTime(result.seconds) + "   /   " + result.coins + " " + SkyLocalization.T("COINS");
            ResultRow(i, 75 - (i - 1) * 90, value, result != null);
        }
        Metric(-202, "TOTAL SAVED COINS", data != null ? data.totalCoins.ToString() : "—", Gold);
        menuButton = MakeButton("BACK TO MAIN MENU", -314, Cyan, Navy, GoMenu);
    }

    private void ResultRow(int stage, float y, string value, bool recorded)
    {
        var tile = Block(card, "Level " + stage, new Vector2(0, y), new Vector2(570, 78), Tile).rectTransform;
        Text(tile, SkyLocalization.F("LEVEL {0}", stage) + " / " + StageName(stage), new Vector2(-4, 18), new Vector2(530, 28), 23, White, TextAlignmentOptions.MidlineLeft);
        Text(tile, value, new Vector2(-4, -17), new Vector2(530, 28), 24, recorded ? Cyan : Muted, TextAlignmentOptions.MidlineLeft);
    }

    private void Metric(float y, string key, string value, Color color)
    {
        var tile = Block(card, key, new Vector2(0, y), new Vector2(570, 82), Tile).rectTransform;
        Text(tile, SkyLocalization.T(key), new Vector2(-100, 0), new Vector2(330, 68), 25, Muted, TextAlignmentOptions.MidlineLeft);
        Text(tile, value, new Vector2(168, 0), new Vector2(190, 68), 35, color, TextAlignmentOptions.MidlineRight);
    }

    private static string StageName(int stage) => SkyLocalization.T(stage == 1 ? "FORGOTTEN TEMPLE" : stage == 2 ? "SKY ISLANDS" : "SHADOW FORTRESS");
    private static string FormatTime(int seconds) => (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");

    private void Next(Action proceed)
    {
        if (busy || active != this) return;
        busy = true;
        nextButton.interactable = false;
        menuButton.interactable = false;
        nextButton.GetComponentInChildren<TMP_Text>().text = SkyLocalization.T("LOADING...");
        GameAudio.Play("Click", .65f);
        SkyAds.BetweenLevels(() =>
        {
            if (this == null || active != this) return;
            Close();
            proceed?.Invoke();
        });
    }

    private void GoMenu()
    {
        if (busy || active != this) return;
        busy = true;
        Close();
        GameAudio.Play("Click", .65f);
        SceneManager.LoadScene("Main menu");
    }

    private void ReleasePause()
    {
        if (!ownsPause) return;
        ownsPause = false;
        JuicePass.SetPaused(false);
        Time.timeScale = 1f;
        GameAudio.Pause(false);
    }

    private void Close()
    {
        if (active == this) active = null;
        ReleasePause();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (active == this) { active = null; ReleasePause(); }
        if (rounded != null) Destroy(rounded);
    }

    private void LateUpdate() { Fit(); }
    private void Fit()
    {
        if (safe == null || card == null) return;
        var rect = safe.rect;
        float scale = Mathf.Clamp(Mathf.Min((rect.width - 20f) / 650f, (rect.height - 20f) / 800f), .1f, 1f);
        if (Mathf.Abs(scale - lastScale) > .001f)
        {
            lastScale = scale;
            card.localScale = Vector3.one * scale;
        }
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
    }

    private Image Block(Transform parent, string name, Vector2 pos, Vector2 size, Color color, bool round = true)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        var image = obj.GetComponent<Image>();
        Place(image.rectTransform, pos, size);
        image.color = color; image.raycastTarget = false;
        if (round && rounded != null) { image.sprite = rounded; image.type = Image.Type.Sliced; }
        return image;
    }

    private static TMP_Text Text(Transform parent, string text, Vector2 pos, Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment)
    {
        var obj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        var label = obj.GetComponent<TextMeshProUGUI>();
        Place(label.rectTransform, pos, size);
        SkyLocalization.Style(label, fontSize);
        label.fontSize = fontSize; label.text = text;
        label.color = color; label.fontStyle = FontStyles.Bold;
        label.alignment = alignment; label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    private void Label(Transform parent, string text, float y, float height, float fontSize, Color color)
    {
        Text(parent, text, new Vector2(0, y), new Vector2(590, height), fontSize, color, TextAlignmentOptions.Center);
    }

    private Button MakeButton(string key, float y, Color fill, Color foreground, Action click)
    {
        var image = Block(card, key, new Vector2(0, y), new Vector2(570, 84), fill);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var nav = button.navigation; nav.mode = Navigation.Mode.None; button.navigation = nav;
        button.onClick.AddListener(() => click());
        Text(image.rectTransform, SkyLocalization.T(key), Vector2.zero, new Vector2(540, 70), 32, foreground, TextAlignmentOptions.Center);
        return button;
    }
}
