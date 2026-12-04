using System;
using MCPForUnity.Editor.Services;
using UnityEditor;
using UnityEngine;

namespace BloomBounce.Editor
{
    // Editor-only: reconnect this project to the existing local MCP server.
    // Never starts a server, opens a port, or ships in a mobile player.
    [InitializeOnLoad]
    public static class LocalMcpConnection
    {
        const string Attempted = "BloomBounce.LocalMcpConnection.Attempted";
        static bool connecting;

        static LocalMcpConnection()
        {
            EditorApplication.delayCall += ConnectOnce;
        }

        static void ConnectOnce()
        {
            if (Application.isBatchMode || SessionState.GetBool(Attempted, false) ||
                Array.Exists(Environment.GetCommandLineArgs(), arg => arg.StartsWith("BloomBounce.Editor.FeatureAuditVerification."))) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += ConnectOnce;
                return;
            }
            SessionState.SetBool(Attempted, true);
            Connect();
        }

        [MenuItem("Bloom Bounce/Connect local Unity MCP")]
        public static async void Connect()
        {
            if (connecting) return;
            connecting = true;
            try
            {
                var config = EditorConfigurationCache.Instance;
                config.SetUseHttpTransport(true);
                config.SetHttpTransportScope("local");
                config.SetHttpBaseUrl("http://127.0.0.1:8080");
                if (MCPServiceLocator.Bridge.IsRunning || await MCPServiceLocator.Bridge.StartAsync())
                    Debug.Log("Bloom Bounce: local Unity MCP connected at http://127.0.0.1:8080/mcp.");
                else
                    Debug.LogWarning("Bloom Bounce: start the local MCP server, then choose Bloom Bounce > Connect local Unity MCP.");
            }
            catch (Exception error)
            {
                Debug.LogWarning("Bloom Bounce MCP connection: " + error.Message);
            }
            finally { connecting = false; }
        }
    }
}
