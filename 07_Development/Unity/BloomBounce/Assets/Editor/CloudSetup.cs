using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Facebook.Unity.Settings;
using UnityEditor;
using UnityEngine;
namespace BloomBounce.Editor
{
    [InitializeOnLoad] public static class CloudSetup
    {
        [Serializable] class Client { public string appId, clientToken; }
        static CloudSetup() { EditorApplication.delayCall += Configure; }
        public static void Configure()
        {
            if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            var config = Resources.Load<TextAsset>("FacebookClient");
            if (config == null) return;
            var client = JsonUtility.FromJson<Client>(config.text);
            string path = "Assets/FacebookSDK/SDK/Resources/FacebookSettings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<FacebookSettings>(path);
            if (settings == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                settings = ScriptableObject.CreateInstance<FacebookSettings>(); AssetDatabase.CreateAsset(settings, path);
            }
            var serialized = new SerializedObject(settings);
            SetList(serialized, "appIds", client.appId); SetList(serialized, "clientTokens", client.clientToken); SetList(serialized, "appLabels", "Bloom Bounce");
            foreach (var field in new[] { "logging", "autoLogAppEventsEnabled", "autoLogProductImprovementEnabled", "autoLogMetaDataEnabled", "advertiserIDCollectionEnabled" })
            { var property = serialized.FindProperty(field); if (property != null) property.boolValue = false; }
            if (serialized.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssets();
        }
        static void SetList(SerializedObject obj, string field, string value)
        { var p = obj.FindProperty(field); p.arraySize = 1; p.GetArrayElementAtIndex(0).stringValue = value; }
        public static void PrepareAndroidLibraries()
        {
            // EDM can remove its generated repository before failing to recreate nested
            // directories on Windows. Stage the installed SDK's own Maven artifacts.
            foreach (string module in new[] { "app", "auth", "firestore" })
            {
                var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.google.firebase." + module);
                if (package == null) throw new InvalidOperationException("Firebase package is missing: " + module);
                string repository = Path.Combine(package.resolvedPath, "Firebase", "m2repository");
                var files = Directory.GetFiles(repository, "*", SearchOption.AllDirectories)
                    .Where(file => file.EndsWith(".srcaar", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".pom", StringComparison.OrdinalIgnoreCase)).ToArray();
                if (!files.Any(file => file.EndsWith(".srcaar", StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("Firebase Android library is missing: " + module);
                foreach (string file in files)
                {
                    string relative = file.Substring(repository.Length + 1);
                    if (relative.EndsWith(".srcaar", StringComparison.OrdinalIgnoreCase)) relative = Path.ChangeExtension(relative, ".aar");
                    string destination = Path.Combine("Assets/GeneratedLocalRepo/Firebase/m2repository", relative);
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.Copy(file, destination, true);
                    if (destination.EndsWith(".aar", StringComparison.OrdinalIgnoreCase))
                    {
                        string assetPath = destination.Replace('\\', '/');
                        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                        var importer = AssetImporter.GetAtPath(assetPath) as PluginImporter;
                        if (importer == null) throw new InvalidOperationException("Firebase AAR importer is missing: " + assetPath);
                        // Gradle consumes this through Maven; Unity must not also add
                        // the same AAR as a loose Android plugin.
                        importer.SetCompatibleWithAnyPlatform(false);
                        importer.SetCompatibleWithEditor(false);
                        importer.SetCompatibleWithPlatform(BuildTarget.Android, false);
                        importer.SaveAndReimport();
                    }
                }
            }
        }
        public static void ConfigureAndroid(string unityLibraryPath)
        {
            // EDM emits raw file URIs. Gradle 9 rejects them when the Unity path
            // contains spaces; encode the generated URI after dependency resolution.
            string settingsPath = Path.GetFullPath(Path.Combine(unityLibraryPath, "../settings.gradle"));
            string settings = File.ReadAllText(settingsPath);
            settings = Regex.Replace(settings, @"(?m)^(\s*def unityProjectPath\s*=\s*\$/)(file:///[^\r\n]*?)(/\$.*)$",
                match => match.Groups[1].Value + new Uri(match.Groups[2].Value).AbsoluteUri + match.Groups[3].Value);
            File.WriteAllText(settingsPath, settings);
            // Firebase Auth pulls in native Analytics transitively. Account builds must not
            // start analytics/ad collection simply because that Android dependency is present.
            string path = Path.Combine(unityLibraryPath, "src/main/AndroidManifest.xml");
            var manifest = XDocument.Load(path);
            XNamespace android = "http://schemas.android.com/apk/res/android";
            XNamespace tools = "http://schemas.android.com/tools";
            manifest.Root.SetAttributeValue(XNamespace.Xmlns + "tools", tools);
            var application = manifest.Root.Element("application");
            application.SetAttributeValue(android + "debuggable", EditorUserBuildSettings.development ? "true" : "false");
            foreach (var name in new[] { "firebase_analytics_collection_deactivated", "google_analytics_adid_collection_enabled", "com.facebook.sdk.AutoLogAppEventsEnabled", "com.facebook.sdk.AdvertiserIDCollectionEnabled" })
            {
                var item = application.Elements("meta-data").FirstOrDefault(e => (string)e.Attribute(android + "name") == name);
                if (item == null) { item = new XElement("meta-data", new XAttribute(android + "name", name)); application.Add(item); }
                item.SetAttributeValue(android + "value", name == "firebase_analytics_collection_deactivated" ? "true" : "false");
                item.SetAttributeValue(tools + "replace", "android:value");
            }
            foreach (var permission in new[] { "com.google.android.gms.permission.AD_ID", "android.permission.ACCESS_ADSERVICES_AD_ID", "android.permission.ACCESS_ADSERVICES_ATTRIBUTION", "android.permission.ACCESS_ADSERVICES_TOPICS", "android.permission.ACCESS_ADSERVICES_CUSTOM_AUDIENCE", "android.permission.ACCESS_ADSERVICES_PROTECTED_SIGNALS" })
            {
                var item = manifest.Root.Elements("uses-permission").FirstOrDefault(e => (string)e.Attribute(android + "name") == permission);
                if (item == null) { item = new XElement("uses-permission", new XAttribute(android + "name", permission)); manifest.Root.Add(item); }
                item.SetAttributeValue(tools + "node", "remove");
            }
            manifest.Save(path);
        }
    }
}
