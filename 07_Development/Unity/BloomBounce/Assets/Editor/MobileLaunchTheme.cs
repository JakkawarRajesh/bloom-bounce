using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace BloomBounce.Editor
{
    public static class MobileLaunchTheme
    {
        const string Cream = "#FFF9ED";
        const string Theme = "BloomBounceLaunchTheme";
        static readonly XNamespace Android = "http://schemas.android.com/apk/res/android";

        public static void Configure(string unityLibraryPath)
        {
            var manifestPath = Path.Combine(unityLibraryPath, "src/main/AndroidManifest.xml");
            var manifest = XDocument.Load(manifestPath);
            if (!manifest.Root.Elements("uses-permission").Any(e => (string)e.Attribute(Android + "name") == "android.permission.VIBRATE"))
                manifest.Root.AddFirst(new XElement("uses-permission", new XAttribute(Android + "name", "android.permission.VIBRATE")));
            var application = manifest.Root.Element("application");
            var activity = application.Elements("activity").FirstOrDefault(a =>
                a.Elements("intent-filter").Elements("action").Any(i => (string)i.Attribute(Android + "name") == "android.intent.action.MAIN"));
            // Incremental builds may retain the time-of-day launcher aliases. Follow
            // their target instead of requiring MAIN on the original Unity activity.
            if (activity == null)
            {
                var alias = application.Elements("activity-alias").FirstOrDefault(a =>
                    a.Elements("intent-filter").Elements("action").Any(i => (string)i.Attribute(Android + "name") == "android.intent.action.MAIN"));
                if (alias != null) activity = application.Elements("activity").FirstOrDefault(a =>
                    (string)a.Attribute(Android + "name") == (string)alias.Attribute(Android + "targetActivity"));
            }
            if (activity == null) throw new InvalidOperationException("Bloom Bounce launch activity was not found.");
            string parent = (string)activity.Attribute(Android + "theme");
            if (string.IsNullOrEmpty(parent)) throw new InvalidOperationException("The Unity activity has no base theme.");
            if (parent == "@style/" + Theme) parent = "@style/BaseUnityGameActivityTheme";
            activity.SetAttributeValue(Android + "theme", "@style/" + Theme);
            manifest.Save(manifestPath);

            var res = Path.Combine(unityLibraryPath, "src/main/res");
            Directory.CreateDirectory(Path.Combine(res, "drawable-nodpi"));
            File.Copy("Assets/Branding/BloomBounce-foreground.png", Path.Combine(res, "drawable-nodpi/bloombounce_startup.png"), true);
            Save(res, "drawable/bloombounce_launch.xml", new XElement("layer-list", new XAttribute(XNamespace.Xmlns + "android", Android),
                new XElement("item", new XElement("shape", new XElement("solid", new XAttribute(Android + "color", Cream)))),
                new XElement("item", new XAttribute(Android + "width", "240dp"), new XAttribute(Android + "height", "240dp"),
                    new XAttribute(Android + "gravity", "center"), new XAttribute(Android + "drawable", "@drawable/bloombounce_startup"))));
            SaveStyle(res, "values", parent, false);
            SaveStyle(res, "values-v31", parent, true);
        }

        static void SaveStyle(string res, string qualifier, string parent, bool modern)
        {
            var style = new XElement("style", new XAttribute("name", Theme), new XAttribute("parent", parent),
                Item("android:windowBackground", "@drawable/bloombounce_launch"),
                Item("android:statusBarColor", Cream), Item("android:navigationBarColor", Cream),
                Item("android:windowLightStatusBar", "true"), Item("android:windowLightNavigationBar", "true"));
            if (modern)
                style.Add(Item("android:windowSplashScreenBackground", Cream),
                    Item("android:windowSplashScreenAnimatedIcon", "@mipmap/app_icon"),
                    Item("android:windowSplashScreenIconBackgroundColor", Cream),
                    Item("android:windowSplashScreenAnimationDuration", "0"));
            Save(res, qualifier + "/bloombounce_launch.xml", new XElement("resources", style));
        }
        static XElement Item(string name, string value) => new XElement("item", new XAttribute("name", name), value);
        static void Save(string folder, string name, XElement root)
        {
            var path = Path.Combine(folder, name); Directory.CreateDirectory(Path.GetDirectoryName(path));
            new XDocument(new XDeclaration("1.0", "utf-8", null), root).Save(path);
        }
    }
}
