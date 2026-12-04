using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BloomBounce.Editor
{
    public static class MobileBuild
    {
        const string Scene = "Assets/Scenes/BloomGarden.unity";
        [MenuItem("Bloom Bounce/1. Prepare mobile project")]
        public static void Prepare()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop Play mode before preparing or building Bloom Bounce.");
            PlayerSettings.companyName = "Bloom Bounce"; PlayerSettings.productName = "Bloom Bounce";
            PlayerSettings.bundleVersion = "0.1.10";
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.backgroundColor = new Color(1f, 249f / 255f, 237f / 255f);
            MobileIcons.Apply();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.bloombounce.garden");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.bloombounce.garden");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false; PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.statusBarHidden = true; PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.bundleVersionCode = 11;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.iOS, ManagedStrippingLevel.Low);
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.defaultScreenWidth = 390; PlayerSettings.defaultScreenHeight = 844;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = false;
            QualitySettings.vSyncCount = 0;
            if (!File.Exists(Scene))
            {
                Directory.CreateDirectory("Assets/Scenes");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var camera = new GameObject("Garden Camera").AddComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(1, .976f, .929f); camera.orthographic = true; camera.transform.position = new Vector3(0, 0, -10);
                camera.gameObject.AddComponent<AudioListener>();
                new GameObject("Bloom Bounce").AddComponent<BloomGame>();
                EditorSceneManager.SaveScene(scene, Scene);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
            AssetDatabase.SaveAssets(); Debug.Log("Bloom Bounce mobile project prepared.");
        }
        static void Build(BuildTarget target, string output)
        {
            Prepare(); NativeVerification.RunAll(); ExpansionVerification.RunAll(); SocialVerification.RunAll(); ProgressionVerification.RunAll();
            if (target == BuildTarget.Android) CloudSetup.PrepareAndroidLibraries();
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = output, target = target, options = target == BuildTarget.Android ? BuildOptions.None : BuildOptions.Development });
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/build-" + target + ".txt", report.summary.result + "\n" + report.summary.totalErrors + " errors\n" + report.summary.totalSize + " bytes\n" + output);
            if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("Build failed: " + report.summary.result);
            Debug.Log("BLOOM BUILD SUCCEEDED: " + output);
        }
        [MenuItem("Bloom Bounce/3. Build Android playtest APK")]
        public static void Android()
        {
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.allowDebugging = false;
            EditorUserBuildSettings.connectProfiler = false;
            Build(BuildTarget.Android, "Builds/Android/BloomBounce.apk");
            File.Copy("Builds/Android/BloomBounce.apk", "Builds/Android/BloomBounce-" + PlayerSettings.bundleVersion + ".apk", true);
        }
        public static void AndroidAndExit()
        {
            try { CloudSetup.Configure(); Android(); EditorApplication.Exit(0); }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        [MenuItem("Bloom Bounce/4. Export iOS Xcode project")]
        public static void IOS()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS)) throw new InvalidOperationException("Install iOS Build Support for this Unity version first. Compile/sign the exported project using Xcode on macOS.");
            Build(BuildTarget.iOS, "Builds/iOS");
        }
        [MenuItem("Bloom Bounce/5. Build desktop verification player")]
        public static void DesktopVerification()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            Build(BuildTarget.StandaloneWindows64, "Builds/Verification/BloomBounce.exe");
        }

        [MenuItem("Bloom Bounce/6. Run isolated runtime checks")]
        public static void RuntimeChecks() => StartRuntimeChecks(false);

        [MenuItem("Bloom Bounce/7. Verify mobile UI and level locks")]
        public static void MobileUiChecks()
        {
            ProgressionVerification.RunAll();
            StartRuntimeChecks(true);
        }
        [MenuItem("Bloom Bounce/8. Verify hold explanations")]
        public static void InspectionChecks() => StartRuntimeChecks(false, true);

        [MenuItem("Bloom Bounce/9. Verify honey pots")]
        public static void HoneyChecks() => StartRuntimeChecks(false, false, true);

        static void StartRuntimeChecks(bool polish, bool inspection = false, bool honey = false)
        {
            Prepare();
            EditorSceneManager.OpenScene(Scene);
            Directory.CreateDirectory("Logs/RuntimeSmoke");
            File.WriteAllText("Logs/RuntimeSmoke/" + (honey ? "honey-report.json" : inspection ? "inspection-report.json" : polish ? "ui-polish-report.json" : "runtime-report.json"), "{\"passed\":false,\"status\":\"starting\"}");
            SessionState.SetBool("BloomBounce.FocusHoney", honey);
            SessionState.SetBool("BloomBounce.FocusPolish", polish);
            SessionState.SetBool("BloomBounce.FocusInspection", inspection);
            SessionState.SetBool("BloomBounce.FocusIntro", false);
            SessionState.SetBool("BloomBounce.FocusExpansionUI", false);
            SessionState.SetBool("BloomBounce.RunRuntimeChecks", true);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Bloom Bounce/1. Prepare mobile project", true)]
        [MenuItem("Bloom Bounce/3. Build Android playtest APK", true)]
        [MenuItem("Bloom Bounce/4. Export iOS Xcode project", true)]
        [MenuItem("Bloom Bounce/5. Build desktop verification player", true)]
        [MenuItem("Bloom Bounce/6. Run isolated runtime checks", true)]
        [MenuItem("Bloom Bounce/7. Verify mobile UI and level locks", true)]
        [MenuItem("Bloom Bounce/8. Verify hold explanations", true)]
        [MenuItem("Bloom Bounce/9. Verify honey pots", true)]
        static bool CanPrepareOrBuild()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
        }
    }
}
