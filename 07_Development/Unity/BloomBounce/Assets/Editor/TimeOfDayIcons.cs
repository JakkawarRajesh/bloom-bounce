using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Build;

namespace BloomBounce.Editor
{
    // Called after Unity's standard icon and launch-theme setup. Safe to run twice.
    public static class TimeOfDayIcons
    {
        public static readonly string[] Themes = { "Morning", "Afternoon", "Night", "Missing" };
        static readonly XNamespace A = "http://schemas.android.com/apk/res/android";
        public static void ConfigureAndroid(string unityLibraryPath)
        {
            var manifestPath = Path.Combine(unityLibraryPath, "src/main/AndroidManifest.xml");
            var manifest = XDocument.Load(manifestPath);
            var app = manifest.Root.Element("application");
            // A fixed application roundIcon can override an alias on round-icon launchers.
            // Each alias already supplies a maskable adaptive icon for every launcher shape.
            app.Attribute(A + "roundIcon")?.Remove();
            string launcherManifest = Path.GetFullPath(Path.Combine(unityLibraryPath, "../launcher/src/main/AndroidManifest.xml"));
            if (File.Exists(launcherManifest))
            {
                var launcher = XDocument.Load(launcherManifest);
                launcher.Root.Element("application")?.Attribute(A + "roundIcon")?.Remove();
                launcher.Save(launcherManifest);
            }
            var existing = app.Elements("activity-alias").FirstOrDefault(e => ((string)e.Attribute(A + "name"))?.EndsWith(".launcher.Morning") == true);
            var activity = existing == null ? app.Elements("activity").FirstOrDefault(e => e.Elements("intent-filter").Elements("category").Any(c => (string)c.Attribute(A + "name") == "android.intent.category.LAUNCHER")) : app.Elements("activity").FirstOrDefault(e => (string)e.Attribute(A + "name") == (string)existing.Attribute(A + "targetActivity"));
            if (activity == null) throw new InvalidOperationException("No Unity launcher activity for icon aliases.");
            string target = (string)activity.Attribute(A + "name");
            string package = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
            foreach (var filter in activity.Elements("intent-filter").Where(e => e.Elements("category").Any(c => (string)c.Attribute(A + "name") == "android.intent.category.LAUNCHER")).ToList()) filter.Remove();
            // The real activity remains enabled, preserving Unity, notifications and explicit intents.
            foreach (var theme in Themes)
            {
                string alias = package + ".launcher." + theme;
                app.Elements("activity-alias").Where(e => (string)e.Attribute(A + "name") == alias).Remove();
                app.Add(new XElement("activity-alias", new XAttribute(A + "name", alias), new XAttribute(A + "targetActivity", target),
                    new XAttribute(A + "enabled", theme == "Morning" ? "true" : "false"), new XAttribute(A + "exported", "true"),
                    new XAttribute(A + "label", "@string/app_name"), new XAttribute(A + "icon", "@mipmap/bloom_" + theme.ToLowerInvariant()),
                    new XElement("intent-filter", new XElement("action", new XAttribute(A + "name", "android.intent.action.MAIN")),
                        new XElement("category", new XAttribute(A + "name", "android.intent.category.LAUNCHER")))));
            }
            const string receiver = "com.bloombounce.icons.IconReceiver";
            app.Elements("receiver").Where(e => (string)e.Attribute(A + "name") == receiver).Remove();
            app.Add(new XElement("receiver", new XAttribute(A + "name", receiver), new XAttribute(A + "exported", "false"),
                new XElement("intent-filter", new[] { "BOOT_COMPLETED", "TIME_SET", "TIMEZONE_CHANGED", "MY_PACKAGE_REPLACED" }.Select(action => new XElement("action", new XAttribute(A + "name", "android.intent.action." + action))))));
            if (!manifest.Root.Elements("uses-permission").Any(e => (string)e.Attribute(A + "name") == "android.permission.RECEIVE_BOOT_COMPLETED"))
                manifest.Root.AddFirst(new XElement("uses-permission", new XAttribute(A + "name", "android.permission.RECEIVE_BOOT_COMPLETED")));
            manifest.Save(manifestPath);
            string res = Path.Combine(unityLibraryPath, "src/main/res");
            foreach (var theme in Themes)
            {
                string name = theme.ToLowerInvariant();
                foreach (var layer in new[] { "background", "foreground", "monochrome" })
                    Copy("Assets/Branding/TimeOfDay/" + name + "/" + layer + ".png", Path.Combine(res, "drawable-nodpi/bloom_" + name + "_" + layer + ".png"));
                Copy("Assets/Branding/TimeOfDay/" + name + "/icon.png", Path.Combine(res, "mipmap-nodpi/bloom_" + name + ".png"));
                foreach (var version in new[] { 26, 33 })
                {
                    var icon = new XElement("adaptive-icon", new XAttribute(XNamespace.Xmlns + "android", A),
                        new XElement("background", new XAttribute(A + "drawable", "@drawable/bloom_" + name + "_background")),
                        new XElement("foreground", new XAttribute(A + "drawable", "@drawable/bloom_" + name + "_foreground")));
                    if (version >= 33) icon.Add(new XElement("monochrome", new XAttribute(A + "drawable", "@drawable/bloom_" + name + "_monochrome")));
                    string file = Path.Combine(res, "mipmap-anydpi-v" + version + "/bloom_" + name + ".xml");
                    Directory.CreateDirectory(Path.GetDirectoryName(file)); new XDocument(icon).Save(file);
                }
            }
            foreach (var file in Directory.GetFiles("Tools/AndroidIcons", "*.java"))
                Copy(file, Path.Combine(unityLibraryPath, "src/main/java/com/bloombounce/icons", Path.GetFileName(file)));
            string rules = Path.Combine(unityLibraryPath, "proguard-unity.txt");
            const string keep = "-keep class com.bloombounce.icons.** { *; }";
            if (!File.Exists(rules) || !File.ReadAllText(rules).Contains(keep)) File.AppendAllText(rules, "\n" + keep + "\n");
        }
        static void Copy(string from, string to) { Directory.CreateDirectory(Path.GetDirectoryName(to)); File.Copy(from, to, true); }
    }
}
