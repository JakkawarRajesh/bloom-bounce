using Unity.Notifications;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BloomBounce.Editor
{
    // Reapply before every build, including builds started outside the project menu.
    public sealed class MobileEngagementSettings : IPreprocessBuildWithReport
    {
        public int callbackOrder => -100;
        [InitializeOnLoadMethod] static void OnLoad() { EditorApplication.delayCall += Apply; }
        public void OnPreprocessBuild(BuildReport report) { Apply(); }
        public static void Apply()
        {
            NotificationSettings.AndroidSettings.ExactSchedulingOption = (AndroidExactSchedulingOption)0;
            NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart = true;
            NotificationSettings.iOSSettings.RequestAuthorizationOnAppLaunch = false;
            NotificationSettings.iOSSettings.AddRemoteNotificationCapability = false;
            NotificationSettings.iOSSettings.UseLocationNotificationTrigger = false;
            NotificationSettings.iOSSettings.NotificationRequestAuthorizationForRemoteNotificationsOnAppLaunch = false;
            const string iconPath = "Assets/Branding/BloomBounce-monochrome.png";
            var importer = AssetImporter.GetAtPath(iconPath) as TextureImporter;
            if (importer != null && !importer.isReadable) {
                importer.isReadable = true;
                importer.SaveAndReimport();
            }
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            if (icon != null) {
                NotificationSettings.AndroidSettings.RemoveDrawableResource("bloom_reminder");
                NotificationSettings.AndroidSettings.AddDrawableResource("bloom_reminder", icon, NotificationIconType.Small);
            }
        }
    }
}
