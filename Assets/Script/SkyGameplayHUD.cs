using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Scene-local UI. Reads gameplay state; never changes input or physics.
public sealed class SkyGameplayHUD : MonoBehaviour
{
    static readonly Color Navy = new Color32(10, 20, 40, 235);
    static readonly Color Cyan = new Color32(62, 228, 244, 255);
    static readonly Color Pink = new Color32(255, 103, 162, 255);
    static readonly Color Gold = new Color32(255, 208, 106, 255);
    static readonly Color Muted = new Color32(54, 69, 101, 255);
    static readonly Color White = new Color32(235, 245, 255, 255);
    private TextMeshProUGUI hpLabel, goalLabel, bossLabel, hintLabel;
    private Image[] healthSegments;
    private Image bossFill;
    private GameObject hintPanel, bossPanel;
    private int stage, lastHP = -1, lastMax = -1, lastCoins = -1, lastGoal = -1, lastBoss = -1, lastBossMax = -1;
    private bool lastDefeated;
    private string lastHint;
    private static Sprite roundedSprite;

    static void Round(Image image)
    {
        if (roundedSprite == null)
        {
            var texture = Resources.Load<Texture2D>("NinjaReleaseMenu/RoundedPanel");
            if (texture != null)
                roundedSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                    new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(20, 20, 20, 20));
        }
        if (roundedSprite == null) return;
        image.sprite = roundedSprite;
        image.type = Image.Type.Sliced;
    }

    public void Build(int level)
    {
        stage = level;
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 8;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(720, 1280);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = Screen.width <= Screen.height ? 0f : 1f;
        var safe = new GameObject("HUD Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
        safe.transform.SetParent(transform, false);
        var sr = safe.GetComponent<RectTransform>();
        sr.anchorMin = Vector2.zero; sr.anchorMax = Vector2.one;
        sr.offsetMin = sr.offsetMax = Vector2.zero;
        Vector2 tl = new Vector2(0, 1);
        var panel = Block(sr, "Mission", tl, tl, new Vector2(18, -18), new Vector2(480, 142), Navy);
        Round(panel);
        Block(panel.rectTransform, "Accent", tl, tl, new Vector2(8, -12), new Vector2(5, 118), Cyan);
        string title = level == 1 ? "FORGOTTEN TEMPLE" : level == 2 ? "SKY ISLANDS" : "SHADOW FORTRESS";
        Label(panel.rectTransform, "Stage", SkyLocalization.F("LEVEL 0{0} / {1}", level, SkyLocalization.T(title)), new Vector2(18, -8), new Vector2(450, 35), 30, Cyan);
        hpLabel = Label(panel.rectTransform, "Health", "", new Vector2(18, -46), new Vector2(136, 35), 34, White);
        healthSegments = new Image[3];
        for (int i = 0; i < healthSegments.Length; i++)
        {
            healthSegments[i] = Block(panel.rectTransform, "Life " + (i + 1), tl, tl, new Vector2(158 + i * 55, -52), new Vector2(48, 26), Pink);
            Round(healthSegments[i]);
        }
        goalLabel = Label(panel.rectTransform, "Objective", "", new Vector2(18, -89), new Vector2(444, 42), 36, Gold);

        if (stage == 3)
        {
            var b = Block(sr, "Guardian Status", tl, tl, new Vector2(18, -174), new Vector2(480, 91), Navy);
            Round(b);
            bossPanel = b.gameObject;
            bossLabel = Label(b.rectTransform, "Guardian", "GUARDIAN", new Vector2(16, -7), new Vector2(448, 42), 27, White);
            var track = Block(b.rectTransform, "Boss HP Track", tl, tl, new Vector2(16, -57), new Vector2(448, 21), Muted);
            bossFill = Block(track.rectTransform, "Boss HP Fill", tl, tl, Vector2.zero, new Vector2(448, 21), Pink);
        }
        var hint = Block(sr, "Mission Hint", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 225), new Vector2(650, 84), Navy);
        Round(hint);
        hintPanel = hint.gameObject;
        hintLabel = Label(hint.rectTransform, "Hint", "", new Vector2(14, -4), new Vector2(622, 76), 30, White);
        hintLabel.alignment = TextAlignmentOptions.Center;
        hintLabel.textWrappingMode = TextWrappingModes.Normal;
        hintPanel.SetActive(false);
    }

    public void Refresh(int hp, int maxHP, int coins, int goal, int guardianHP, int guardianMax, bool defeated, string hint)
    {
        if (hp != lastHP || maxHP != lastMax)
        {
            lastHP = hp; lastMax = maxHP;
            hpLabel.text = SkyLocalization.T("HP") + " " + hp + "/" + maxHP;
            for (int i = 0; i < healthSegments.Length; i++)
                healthSegments[i].color = i < hp ? Pink : Muted;
        }
        if (coins != lastCoins || goal != lastGoal || defeated != lastDefeated)
        {
            lastCoins = coins; lastGoal = goal;
            goalLabel.text = stage == 3 ? SkyLocalization.T(defeated ? "PORTAL OPEN" : "DEFEAT THE GUARDIAN") :
                (coins >= goal ? SkyLocalization.F("PORTAL OPEN / {0} / {1}", coins, goal) : SkyLocalization.F("COINS {0} / {1}", coins, goal));
            goalLabel.color = (stage == 3 ? defeated : coins >= goal) ? Cyan : Gold;
        }
        if (bossPanel != null && (guardianHP != lastBoss || guardianMax != lastBossMax || defeated != lastDefeated))
        {
            lastBoss = guardianHP; lastBossMax = guardianMax;
            bossLabel.text = defeated ? SkyLocalization.T("GUARDIAN DEFEATED") : SkyLocalization.F("GUARDIAN {0} / {1}", guardianHP, guardianMax);
            float fraction = guardianMax > 0 ? Mathf.Clamp01((float)guardianHP / guardianMax) : 0f;
            bossFill.rectTransform.sizeDelta = new Vector2(448 * fraction, 21);
            bossFill.color = defeated ? Cyan : Pink;
        }
        lastDefeated = defeated;
        if (hint != lastHint)
        {
            lastHint = hint;
            hintLabel.text = hint ?? "";
            hintPanel.SetActive(!string.IsNullOrEmpty(hint));
        }
    }

    static Image Block(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.color = color; image.raycastTarget = false;
        return image;
    }

    static TextMeshProUGUI Label(Transform parent, string name, string text, Vector2 pos, Vector2 size, float fontSize, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var label = go.GetComponent<TextMeshProUGUI>();
        label.text = SkyLocalization.T(text); label.fontSize = fontSize;
        SkyLocalization.Style(label, fontSize);
        label.fontStyle = FontStyles.Bold; label.color = color;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.textWrappingMode = TextWrappingModes.NoWrap; label.raycastTarget = false;
        return label;
    }

    static void LayoutControl(RectTransform rt, Transform parent, Vector2 anchor, Vector2 position, float size)
    {
        if (rt.parent != parent) rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(.5f, .5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(size, size);
    }

    // Keep original Input System components and button listeners intact.
    public void StyleExistingControls()
    {
        var mobile = GameObject.Find("MobileCanvas");
        if (mobile != null)
        {
            // Scale consistently by width on portrait devices (height in landscape).
            var mobileScaler = mobile.GetComponent<CanvasScaler>();
            if (mobileScaler != null)
            {
                mobileScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                mobileScaler.referenceResolution = new Vector2(1080, 1920);
                mobileScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                mobileScaler.matchWidthOrHeight = Screen.width <= Screen.height ? 0f : 1f;
            }
            // Keep the existing Input System objects and put them inside the safe area.
            var safeRoot = mobile.transform.Find("Mobile Controls Safe Area");
            if (safeRoot == null)
            {
                var safeObject = new GameObject("Mobile Controls Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
                safeObject.transform.SetParent(mobile.transform, false);
                var safeRect = safeObject.GetComponent<RectTransform>();
                safeRect.anchorMin = Vector2.zero;
                safeRect.anchorMax = Vector2.one;
                safeRect.offsetMin = safeRect.offsetMax = Vector2.zero;
                safeRoot = safeRect;
            }
            foreach (var image in mobile.GetComponentsInChildren<Image>(true))
            {
                switch (image.gameObject.name)
                {
                    case "StickBG":
                        LayoutControl(image.rectTransform, safeRoot, new Vector2(0, 0), new Vector2(154, 154), 252f);
                        image.color = new Color32(30, 58, 88, 245);
                        break;
                    case "Knob":
                        image.rectTransform.sizeDelta = new Vector2(112, 112);
                        image.color = Cyan;
                        break;
                    case "JUMP":
                        LayoutControl(image.rectTransform, safeRoot, new Vector2(1, 0), new Vector2(-372, 154), 216f);
                        image.color = new Color32(13, 107, 137, 255);
                        break;
                    case "FIRE":
                        LayoutControl(image.rectTransform, safeRoot, new Vector2(1, 0), new Vector2(-132, 154), 216f);
                        image.color = new Color32(109, 44, 139, 255);
                        break;
                }
            }
            foreach (var text in mobile.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (text.name == "JumpText" || text.name == "FireText")
                {
                    text.color = White; text.fontStyle = FontStyles.Bold;
                    // Fit translated labels inside the larger touch targets.
                    RectTransform rt = text.rectTransform;
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.pivot = new Vector2(.5f, .5f);
                    rt.offsetMin = new Vector2(10f, 10f);
                    rt.offsetMax = new Vector2(-10f, -10f);
                    text.margin = Vector4.zero;
                    text.alignment = TextAlignmentOptions.Center;
                    SkyLocalization.Style(text, 52f);
                    text.fontSizeMin = 24f;
                    text.fontSizeMax = 52f;
                    text.textWrappingMode = TextWrappingModes.NoWrap;
                    text.overflowMode = TextOverflowModes.Truncate;
                    text.text = SkyLocalization.T(text.name == "JumpText" ? "JUMP" : "FIRE");
                    text.raycastTarget = false;
                }
            }
        }
        var pause = GameObject.Find("PauseCanvas");
        if (pause == null) return;
        var canvas = pause.GetComponent<Canvas>();
        if (canvas != null) canvas.sortingOrder = 30;
        foreach (var image in pause.GetComponentsInChildren<Image>(true))
        {
            string n = image.name;
            if (n == "PausePanel") image.color = new Color32(5, 12, 25, 245);
            else if (n == "PauseButton" || n == "ResumeButton" || n == "RestartButton" || n == "MainMenuButton")
            {
                Color color = n == "ResumeButton" ? Cyan : n == "MainMenuButton" ? new Color32(103, 43, 76, 255) : new Color32(29, 51, 82, 255);
                image.color = color;
                Round(image);
                var button = image.GetComponent<Button>();
                if (button != null)
                {
                    var c = button.colors;
                    c.normalColor = Color.white; c.highlightedColor = new Color(.9f, .95f, 1f); c.selectedColor = Color.white; c.pressedColor = new Color(.7f, .8f, .9f);
                    button.colors = c;
                }
                foreach (var text in image.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    text.color = n == "ResumeButton" ? Navy : White;
                    text.fontStyle = FontStyles.Bold; text.raycastTarget = false;
                }
            }
        }
        foreach (var text in pause.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                SkyLocalization.Style(text, text.fontSize);
                text.text = SkyLocalization.T(text.text.Trim());
                if (text.name == "PauseTitle") { text.color = Cyan; text.fontStyle = FontStyles.Bold; }
            }
    }
}
