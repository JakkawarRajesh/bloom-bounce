using System;
using System.Threading.Tasks;
using Facebook.Unity;
using Firebase.Auth;
using UnityEngine;

namespace BloomBounce
{
    public static class GardenFacebook
    {
        public static bool Supported => Application.platform == RuntimePlatform.Android;
        public static void SignOut()
        {
            if (!Supported || !FB.IsInitialized) return;
            try { FB.LogOut(); }
            catch (Exception) { Debug.LogWarning("Facebook session cleanup could not finish. The game account is signed out."); }
        }
        public static async Task<Credential> Credential()
        {
            if (!Supported) throw new InvalidOperationException("Facebook sign-in is available in the Android app. You can play as guest here.");
            if (string.IsNullOrEmpty(Facebook.Unity.Settings.FacebookSettings.ClientToken))
                throw new InvalidOperationException("Facebook isn't ready in this build. Try Google or play as guest.");
            if (!FB.IsInitialized)
            {
                var ready = new TaskCompletionSource<bool>();
                FB.Init(() => ready.TrySetResult(FB.IsInitialized));
                if (await Task.WhenAny(ready.Task, Task.Delay(20000)) != ready.Task || !await ready.Task)
                    throw new InvalidOperationException("Facebook could not start. Check your connection and try again.");
            }
            var login = new TaskCompletionSource<ILoginResult>();
            // Ask for a fresh provider session when changing or linking accounts.
            // Firebase sign-out alone does not clear the Facebook SDK's access token.
            FB.LogOut();
            FB.LogInWithReadPermissions(new[] { "public_profile" }, result => login.TrySetResult(result));
            if (await Task.WhenAny(login.Task, Task.Delay(180000)) != login.Task) throw new OperationCanceledException();
            var response = await login.Task;
            if (response.Cancelled) throw new OperationCanceledException();
            if (!string.IsNullOrEmpty(response.Error) || AccessToken.CurrentAccessToken == null)
                throw new InvalidOperationException("Facebook sign-in did not finish. Try again or play as guest.");
            return FacebookAuthProvider.GetCredential(AccessToken.CurrentAccessToken.TokenString);
        }
    }
}
