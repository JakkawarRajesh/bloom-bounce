using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Firebase.Auth;
using UnityEngine;
using UnityEngine.Scripting;

namespace BloomBounce
{
    // Credential Manager shows Google's own account picker. Only Firebase persists credentials.
    [Preserve] public sealed class GardenGoogle : MonoBehaviour
    {
        [Serializable] sealed class Client { public string webClientId; }
        [Serializable] sealed class Response { public string requestId, token, error; }
        [Serializable] sealed class Claims { public string nonce; }
        static GardenGoogle instance;
        TaskCompletionSource<string> pending;
        string requestId, nonce;
        public static bool Supported => Application.platform == RuntimePlatform.Android;

        public static async Task<Credential> Credential()
        {
            if (!Supported) throw new InvalidOperationException("Google sign-in is available in the Android app. You can play as guest here.");
            var asset = Resources.Load<TextAsset>("GoogleClient");
            var config = asset == null ? null : JsonUtility.FromJson<Client>(asset.text);
            if (string.IsNullOrEmpty(config?.webClientId)) throw new InvalidOperationException("Google isn't ready in this build. Try Facebook or play as guest.");
            if (instance == null)
            {
                instance = new GameObject("BloomGoogleSignIn").AddComponent<GardenGoogle>();
                DontDestroyOnLoad(instance.gameObject);
            }
            if (instance.pending != null) throw new InvalidOperationException("Finish the open Google sign-in first.");
            var receiver = instance;
            receiver.pending = new TaskCompletionSource<string>();
            receiver.requestId = Guid.NewGuid().ToString("N");
            var bytes = new byte[32]; using (var random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            receiver.nonce = Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var bridge = new AndroidJavaClass("com.bloombounce.auth.BloomGoogleSignIn"))
                    bridge.CallStatic("signIn", activity, config.webClientId, receiver.gameObject.name, receiver.requestId, receiver.nonce);
#endif
                var operation = receiver.pending.Task;
                if (await Task.WhenAny(operation, Task.Delay(180000)) != operation) throw new OperationCanceledException();
                string token = await operation;
                return GoogleAuthProvider.GetCredential(token, null);
            }
            finally
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                try { using (var bridge = new AndroidJavaClass("com.bloombounce.auth.BloomGoogleSignIn")) bridge.CallStatic("cancel"); } catch (Exception) { }
#endif
                receiver.pending = null; receiver.requestId = null; receiver.nonce = null;
            }
        }
        [Preserve] public void OnGoogleResult(string json)
        {
            if (pending == null) return;
            try
            {
                var response = JsonUtility.FromJson<Response>(json);
                if (response.requestId != requestId) return; // Ignore delayed replies from an earlier picker.
                if (response.error == "cancelled") { pending.TrySetCanceled(); return; }
                if (!string.IsNullOrEmpty(response.error)) throw new InvalidOperationException("Google sign-in couldn't finish. Check your connection and try again.");
                var parts = (response.token ?? "").Split('.');
                if (parts.Length != 3) throw new FormatException();
                string payload = parts[1].Replace('-', '+').Replace('_', '/');
                payload = payload.PadRight((payload.Length + 3) / 4 * 4, '=');
                var claims = JsonUtility.FromJson<Claims>(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
                if (claims.nonce != nonce) throw new FormatException();
                // Firebase verifies issuer, signature, audience and expiry; this binds the response to our request.
                pending.TrySetResult(response.token);
            }
            catch (Exception) { pending.TrySetException(new InvalidOperationException("Google sign-in couldn't be confirmed. Please try again.")); }
        }
        public static void SignOut()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var bridge = new AndroidJavaClass("com.bloombounce.auth.BloomGoogleSignIn")) bridge.CallStatic("signOut", activity);
            }
            catch (Exception) { Debug.LogWarning("Google picker cleanup could not finish. Your game account is signed out."); }
#endif
        }
        void OnDestroy() { pending?.TrySetCanceled(); if (instance == this) instance = null; }
    }
}
