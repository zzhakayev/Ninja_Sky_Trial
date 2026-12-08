using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    private GUIStyle title, subtitle, button;
    private Texture2D background, accent, sky, muted, action;
    private void OnGUI()
    {
        if (title == null)
        {
            Font font = SkyLocalization.SourceFont;
            title = new GUIStyle(GUI.skin.label) { font = font, fontSize = 54, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            title.normal.textColor = new Color(.25f,.95f,.9f);
            subtitle = new GUIStyle(title) { fontSize = 26, wordWrap = true };
            subtitle.normal.textColor = Color.white;
            button = new GUIStyle(GUI.skin.button) { font = font, fontSize = 26, fontStyle = FontStyle.Bold, wordWrap = true };
            background = Solid(new Color32(10,20,40,255)); accent = Solid(new Color32(62,228,244,255));
            muted = Solid(new Color32(39,58,92,255));
            action = Solid(new Color32(33,175,192,255));
            sky = GradientBackground();
            button.normal.background = accent;
            button.normal.textColor = new Color32(10,20,40,255);
            button.hover.background = action;
            button.hover.textColor = button.normal.textColor;
            button.active.background = action;
            button.active.textColor = button.normal.textColor;
            button.focused.background = accent;
            button.focused.textColor = button.normal.textColor;
        }
        Matrix4x4 old = GUI.matrix;
        GUI.matrix = Matrix4x4.identity;
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),sky);
        float scale = Mathf.Min(Screen.width / 720f, Screen.height / 840f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-720*scale)/2f,(Screen.height-840*scale)/2f,0),Quaternion.identity,new Vector3(scale,scale,1));
        // Quiet architectural accents, independent of the scene camera and resolution.
        GUI.DrawTexture(new Rect(38,115,644,2),muted);
        GUI.DrawTexture(new Rect(58,105,104,4),accent);
        GUI.DrawTexture(new Rect(558,105,104,4),accent);
        GUI.DrawTexture(new Rect(38,150,644,535),background);
        GUI.DrawTexture(new Rect(38,150,644,7),accent);
        GUI.Label(new Rect(60,192,600,48),"NINJA SKY TRIAL",subtitle);
        GUI.Label(new Rect(60,257,600,92),SkyLocalization.T("VICTORY!"),title);
        GUI.DrawTexture(new Rect(238,347,244,3),muted);
        GUI.Label(new Rect(70,365,580,110),SkyLocalization.T("ALL 3 LEVELS COMPLETED\nTHE GUARDIAN IS DEFEATED"),subtitle);
        // Three lit segments echo the completed three-level campaign.
        for (int i = 0; i < 3; i++)
            GUI.DrawTexture(new Rect(281+i*56,493,46,6),accent);
        bool back = GUI.Button(new Rect(100,540,520,80),SkyLocalization.T("BACK TO MAIN MENU"),button);
        GUI.matrix = old;
        if (back) { GameAudio.Play("Click",.65f); SceneManager.LoadScene("Main menu"); }
    }
    private static Texture2D Solid(Color color)
    {
        var t = new Texture2D(1,1); t.SetPixel(0,0,color); t.Apply(); return t;
    }
    private static Texture2D GradientBackground()
    {
        var texture = new Texture2D(1, 128, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        Color bottom = new Color32(8, 12, 28, 255);
        Color top = new Color32(31, 49, 79, 255);
        for (int y = 0; y < 128; y++) texture.SetPixel(0, y, Color.Lerp(bottom, top, y / 127f));
        texture.Apply();
        return texture;
    }
    private void OnDestroy()
    {
        if (background != null) Destroy(background);
        if (accent != null) Destroy(accent);
        if (sky != null) Destroy(sky);
        if (muted != null) Destroy(muted);
        if (action != null) Destroy(action);
    }
}
