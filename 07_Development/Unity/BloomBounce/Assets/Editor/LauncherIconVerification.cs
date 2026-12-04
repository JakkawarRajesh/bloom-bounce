using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEngine;
namespace BloomBounce.Editor
{
    public static class LauncherIconVerification
    {
        [MenuItem("Bloom Bounce/Verify launcher icon packaging")]
        public static void RunAll()
        {
            string folder = Path.GetFullPath("Logs/LauncherIconValidation/unityLibrary");
            Directory.CreateDirectory(Path.Combine(folder, "src/main"));
            string launcher = Path.GetFullPath(Path.Combine(folder, "../launcher/src/main/AndroidManifest.xml"));
            Directory.CreateDirectory(Path.GetDirectoryName(launcher));
            File.WriteAllText(launcher, "<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\"><application android:roundIcon=\"@mipmap/fixed_round_icon\"/></manifest>");
            const string target = "com.unity3d.player.UnityPlayerGameActivity";
            File.WriteAllText(Path.Combine(folder, "src/main/AndroidManifest.xml"),
                "<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\"><application><activity android:name=\"" + target + "\" android:exported=\"true\" android:theme=\"@style/BaseUnityGameActivityTheme\"><intent-filter><action android:name=\"android.intent.action.MAIN\"/><category android:name=\"android.intent.category.LAUNCHER\"/></intent-filter><intent-filter><action android:name=\"android.intent.action.VIEW\"/><data android:scheme=\"bloom\"/></intent-filter></activity></application></manifest>");
            MobileLaunchTheme.Configure(folder);
            TimeOfDayIcons.ConfigureAndroid(folder); TimeOfDayIcons.ConfigureAndroid(folder);
            var doc = XDocument.Load(Path.Combine(folder, "src/main/AndroidManifest.xml"));
            XNamespace a = "http://schemas.android.com/apk/res/android";
            var app = doc.Root.Element("application"); var activity = app.Element("activity");
            Check((string)activity.Attribute(a + "name") == target && (string)activity.Attribute(a + "enabled") != "false", "Real Unity activity remains enabled.");
            Check(!activity.Elements("intent-filter").Elements("category").Any(e => (string)e.Attribute(a + "name") == "android.intent.category.LAUNCHER"), "Real activity is not a duplicate launcher.");
            Check(activity.Descendants("data").Any(e => (string)e.Attribute(a + "scheme") == "bloom"), "Deep-link filter survives.");
            var aliases = app.Elements("activity-alias").ToArray();
            Check(aliases.Length == 4 && aliases.Count(e => (string)e.Attribute(a + "enabled") == "true") == 1, "Exactly four looks, one default launcher.");
            Check(XDocument.Load(launcher).Root.Element("application").Attribute(a + "roundIcon") == null, "No fixed round icon overrides the changing alias.");
            Check(aliases.All(e => (string)e.Attribute(a + "targetActivity") == target && (string)e.Attribute(a + "exported") == "true"), "All aliases point to real Unity activity.");
            Check(app.Elements("receiver").Count(e => (string)e.Attribute(a + "name") == "com.bloombounce.icons.IconReceiver") == 1, "Exactly one schedule receiver after repeated setup.");
            Check(doc.Root.Elements("uses-permission").All(e => !((string)e.Attribute(a + "name")).Contains("EXACT_ALARM")), "No exact-alarm permission.");
            foreach (string theme in TimeOfDayIcons.Themes)
            {
                string key = theme.ToLowerInvariant();
                foreach (string layer in new[] { "icon", "background", "foreground", "monochrome" })
                {
                    byte[] bytes = File.ReadAllBytes("Assets/Branding/TimeOfDay/" + key + "/" + layer + ".png");
                    var texture = new Texture2D(2, 2);
                    Check(texture.LoadImage(bytes) && texture.width == 1024 && texture.height == 1024, "1024px " + theme + " " + layer);
                    UnityEngine.Object.DestroyImmediate(texture);
                }
                foreach (int version in new[] { 26, 33 })
                {
                    var icon = XDocument.Load(Path.Combine(folder, "src/main/res/mipmap-anydpi-v" + version + "/bloom_" + key + ".xml"));
                    Check((icon.Root.Element("monochrome") != null) == (version == 33), "Themed layer uses API 33 qualifier.");
                    foreach (var layer in icon.Root.Elements())
                        Check(File.Exists(Path.Combine(folder, "src/main/res/drawable-nodpi/" + ((string)layer.Attribute(a + "drawable")).Substring("@drawable/".Length) + ".png")), "Every adaptive layer exists.");
                }
            }
            File.WriteAllText("Logs/LauncherIconValidation/report.txt", "PASS: all four 1024px scenes, adaptive/themed resources, single launcher, no fixed round override, target activity, preserved deep link, receiver, no exact alarms, idempotent setup. " + DateTime.UtcNow.ToString("o"));
            Debug.Log("BLOOM LAUNCHER ICON PACKAGING PASSED");
        }
        // Compiles platform-only C# paths without building a player or APK.
        public static void CompileAndroid()
        {
            string output = "Logs/LauncherIconValidation/PlayerScripts-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            Directory.CreateDirectory(output);
            var settings = new UnityEditor.Build.Player.ScriptCompilationSettings { target = BuildTarget.Android, group = BuildTargetGroup.Android };
            var result = UnityEditor.Build.Player.PlayerBuildInterface.CompilePlayerScripts(settings, output);
            Check(result.assemblies != null && result.assemblies.Any(), "Android player assemblies compile.");
            File.WriteAllText("Logs/LauncherIconValidation/android-csharp.txt", "PASS: Android non-development C# assemblies compiled without creating a player. " + DateTime.UtcNow.ToString("o"));
        }
        static void Check(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    }
}
