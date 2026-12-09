using UnityEngine;

// Respect the existing saved vibration switch on supported physical devices.
public static class SkyHaptics
{
    public static void Pulse()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        var data = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
        if (data != null && data.vibrationEnabled)
            Handheld.Vibrate();
#endif
    }
}
