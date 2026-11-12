using UnityEngine;

namespace BloomBounce
{
    public static class LauncherIcons
    {
        public static void Refresh()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var icons = new AndroidJavaClass("com.bloombounce.icons.LauncherIcon"))
                    icons.CallStatic("refresh", activity);
            }
            catch (System.Exception e) { Debug.LogWarning("Launcher icon will retry on resume: " + e.Message); }
#endif
        }
#if UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void BloomSetIcon(string theme, string receiver);
#endif
        public static void Choose(string theme, string receiver)
        {
            if (theme != "Morning" && theme != "Afternoon" && theme != "Night") return;
#if UNITY_IOS && !UNITY_EDITOR
            BloomSetIcon(theme, receiver);
#endif
        }
    }
}
