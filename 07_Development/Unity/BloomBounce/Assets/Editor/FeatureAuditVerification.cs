using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BloomBounce.Editor
{
    // Runs each existing feature fixture from its own fresh scene and isolated save.
    [InitializeOnLoad]
    public static class FeatureAuditVerification
    {
        const string Active = "BloomBounce.FeatureAudit";
        const string Index = "BloomBounce.FeatureAuditIndex";
        public const string StageKey = "BloomBounce.AuditStage";
        const string Folder = "Logs/FeatureAuditDecember04";
        static readonly string[] Stages = { "runtime", "mastery", "portrait", "typography", "inspection", "polish", "honey", "mallow", "expansion", "accounts" };
        static FeatureAuditVerification()
        {
            EditorApplication.playModeStateChanged += state => {
                if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(Active, false)) return;
                int index = SessionState.GetInt(Index, 0);
                string stage = Stages[index];
                string report = Path.Combine(Folder, stage, "runtime-report.json");
                if (!File.Exists(report) || !File.ReadAllText(report).Contains("\"passed\": true"))
                { Finish(false, "Failed: " + stage + ". See its runtime-report.json."); return; }
                File.AppendAllText(Path.Combine(Folder, "summary.txt"), "PASS: " + stage + "\n");
                SessionState.SetInt(Index, index + 1);
                EditorApplication.delayCall += StartNext;
            };
        }
        public static void RunAndExit()
        {
            string path = Application.dataPath.Replace('\\', '/');
            if (!path.Contains("/Logs/ChapterTwoValidation/") && !path.Contains("/Logs/AndroidBuild/"))
                throw new InvalidOperationException("Run the full audit only in the isolated validation project.");
            Directory.CreateDirectory(Folder);
            var args = Environment.GetCommandLineArgs();
            int resumeArg = Array.IndexOf(args, "--bloom-audit-from");
            if (resumeArg >= 0 && resumeArg + 1 < args.Length)
            {
                int resume = Array.IndexOf(Stages, args[resumeArg + 1]);
                if (resume < 0 || !File.Exists(Path.Combine(Folder, "summary.txt")))
                    throw new InvalidOperationException("No existing audit or invalid resume stage.");
                File.AppendAllText(Path.Combine(Folder, "summary.txt"), "RESUME: " + Stages[resume] + " " + DateTime.UtcNow.ToString("o") + "\n");
                SessionState.SetBool(Active, true); SessionState.SetInt(Index, resume); StartNext(); return;
            }
            File.WriteAllText(Path.Combine(Folder, "summary.txt"), "Feature audit " + DateTime.UtcNow.ToString("o") + "\n");
            try
            {
                NativeVerification.RunAll();
                ExpansionVerification.RunAll();
                ProgressionVerification.RunAll();
                SocialVerification.RunAll();
                CloudVerification.RunAll();
                LauncherIconVerification.RunAll();
                File.AppendAllText(Path.Combine(Folder, "summary.txt"), "PASS: native parity, chapter two, progression/IQ, social, cloud merge, launcher packaging\n");
                SessionState.SetBool(Active, true); SessionState.SetInt(Index, 0); StartNext();
            }
            catch (Exception ex) { Debug.LogException(ex); Finish(false, ex.ToString()); }
        }
        static void StartNext()
        {
            int index = SessionState.GetInt(Index, 0);
            if (index >= Stages.Length) { Finish(true, "All core and runtime feature suites passed."); return; }
            string stage = Stages[index];
            SessionState.SetString(StageKey, stage);
            string destination = Path.Combine(Folder, stage); Directory.CreateDirectory(destination);
            File.WriteAllText(Path.Combine(destination, "runtime-report.json"), "{\"passed\":false,\"status\":\"running\"}");
            SessionState.SetBool("BloomBounce.RunRuntimeChecks", true);
            EditorSceneManager.OpenScene("Assets/Scenes/BloomGarden.unity");
            Debug.Log("BLOOM FEATURE AUDIT START " + stage);
            EditorApplication.isPlaying = true;
        }
        static void Finish(bool passed, string message)
        {
            SessionState.EraseBool(Active); SessionState.EraseString(StageKey);
            File.AppendAllText(Path.Combine(Folder, "summary.txt"), (passed ? "PASSED: " : "FAILED: ") + message + "\n");
            EditorApplication.delayCall += () => EditorApplication.Exit(passed ? 0 : 1);
        }
        // Platform compilation and actual SDK transactions, still without packaging a player.
        public static void PlatformAndCloud()
        {
            try
            {
                ProgressionVerification.RunAll();
                CloudVerification.RunAll();
                LauncherIconVerification.CompileAndroid();
                // Match MobileBuild's Firebase Maven staging before verifying a cached Gradle export.
                CloudSetup.PrepareAndroidLibraries();
                string cached = "Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary";
                if (Directory.Exists(cached)) TimeOfDayIcons.ConfigureAndroid(cached);
                CloudIntegrationVerification.RunAndExit();
            }
            catch (Exception ex) { Debug.LogException(ex); EditorApplication.Exit(1); }
        }
        public static void HoldOnly()
        {
            CloudUiVerification.RunAndExit();
        }
    }
}
