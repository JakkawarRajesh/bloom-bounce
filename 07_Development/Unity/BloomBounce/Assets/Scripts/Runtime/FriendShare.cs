using System;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace BloomBounce
{
    public static class FriendShare
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void BloomShareText(string text);
#endif
        public static string Share(string text)
        {
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.SEND"))
                using (var intentClass = new AndroidJavaClass("android.content.Intent"))
                {
                    intent.Call<AndroidJavaObject>("setType", "text/plain").Dispose();
                    intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text).Dispose();
                    using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Challenge a friend"))
                        activity.Call("startActivity", chooser);
                }
                return "Choose a friend in your sharing app. You decide when to send.";
#elif UNITY_IOS && !UNITY_EDITOR
                BloomShareText(text);
                return "Choose a friend in your sharing app. You decide when to send.";
#else
                GUIUtility.systemCopyBuffer = text;
                return "Invitation copied. Paste it into a message to your friend.";
#endif
            }
            catch (Exception)
            {
                return "Sharing could not open. Use Copy invitation and paste it into a message.";
            }
        }
    }
}
