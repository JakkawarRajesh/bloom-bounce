#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
namespace BloomBounce.Editor
{
    public static class IosTimeOfDayIcons
    {
        [PostProcessBuild(110)]
        public static void Configure(BuildTarget target, string output)
        {
            if (target != BuildTarget.iOS) return;
            // iOS alternate icons remain an explicit in-app choice; no background inactivity switch.
            foreach (string theme in new[] { "Morning", "Afternoon", "Night" })
            {
                string source = "Tools/AppIcon/iOS/Bloom" + theme + ".appiconset";
                string destination = Path.Combine(output, "Unity-iPhone/Images.xcassets/Bloom" + theme + ".appiconset");
                Directory.CreateDirectory(destination);
                foreach (string file in Directory.GetFiles(source)) File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
            }
            string path = PBXProject.GetPBXProjectPath(output);
            var project = new PBXProject(); project.ReadFromFile(path);
            string app = project.GetUnityMainTargetGuid();
            // Let Xcode generate CFBundleIcons from the catalogs; do not hand-edit its plist keys.
            project.SetBuildProperty(app, "ASSETCATALOG_COMPILER_APPICON_NAME", "BloomMorning");
            project.SetBuildProperty(app, "ASSETCATALOG_COMPILER_ALTERNATE_APPICON_NAMES", "BloomAfternoon BloomNight");
            project.WriteToFile(path);
        }
    }
}
#endif
