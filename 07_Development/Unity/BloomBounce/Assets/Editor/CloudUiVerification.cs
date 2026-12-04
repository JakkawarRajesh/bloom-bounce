using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace BloomBounce.Editor
{
    [InitializeOnLoad]
    public static class CloudUiVerification
    {
        static CloudUiVerification()
        {
            EditorApplication.playModeStateChanged += state => {
                if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool("BloomBounce.CloudUiExit",false)) return;
                SessionState.EraseBool("BloomBounce.CloudUiExit");
                string path="Logs/RuntimeSmoke/runtime-report.json";
                bool passed=File.Exists(path)&&File.ReadAllText(path).Contains("\"passed\": true");
                EditorApplication.delayCall += () => EditorApplication.Exit(passed?0:1);
            };
        }
        public static void RunAndExit()
        {
            CloudVerification.RunAll();
            Directory.CreateDirectory("Logs/RuntimeSmoke");
            File.WriteAllText("Logs/RuntimeSmoke/runtime-report.json", "{\"passed\":false,\"status\":\"starting account UI checks\"}");
            EditorSceneManager.OpenScene("Assets/Scenes/BloomGarden.unity");
            SessionState.SetBool("BloomBounce.RunRuntimeChecks",true);
            SessionState.SetBool("BloomBounce.CloudUiExit",true);
            EditorApplication.isPlaying=true;
        }
    }
}
