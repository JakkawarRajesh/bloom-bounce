#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class RuntimeSmoke
    {
        const BindingFlags AccountFlags = BindingFlags.Instance | BindingFlags.NonPublic;
        void AccountFixture(string field, object value) => typeof(BloomGame).GetField(field, AccountFlags).SetValue(game, value);
        Button AccountButton(string text) => game.Root.Query<Button>().ToList().Single(b => b.text == text);
        IEnumerator AccountWait(Task task)
        {
            float deadline = Time.realtimeSinceStartup + 30;
            while (!task.IsCompleted && Time.realtimeSinceStartup < deadline) yield return null;
            Require(task.IsCompleted, "Account request completed within 30 seconds.");
            task.GetAwaiter().GetResult();
        }
        IEnumerator AccountIdle()
        {
            float deadline = Time.realtimeSinceStartup + 30;
            while ((bool)typeof(BloomGame).GetField("cloudBusy", AccountFlags).GetValue(game) && Time.realtimeSinceStartup < deadline) yield return null;
            Require(!(bool)typeof(BloomGame).GetField("cloudBusy", AccountFlags).GetValue(game), "Account dialog became interactive again.");
            yield return Settle();
        }
        static string EmulatorGoogleToken(string subject)
        {
            // Auth emulator only; production rejects unsigned tokens.
            string Encode(string value) => Convert.ToBase64String(Encoding.UTF8.GetBytes(value)).TrimEnd('=').Replace('+','-').Replace('/','_');
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return Encode("{\"alg\":\"none\",\"typ\":\"JWT\"}") + "." + Encode("{\"iss\":\"https://accounts.google.com\",\"aud\":\"demo-client\",\"sub\":\"" + subject + "\",\"email\":\"" + subject + "@example.test\",\"email_verified\":true,\"iat\":" + now + ",\"exp\":" + (now+3600) + "}") + ".";
        }
        IEnumerator RunAccountUi()
        {
            float deadline = Time.realtimeSinceStartup + 12;
            while (!game.Ready && Time.realtimeSinceStartup < deadline) { game.Intro?.FinishForBackground(); yield return null; }
            Require(game.Ready && game.Intro == null, "Intro finishes before the account choice.");
            Require(game.Root.Q("sign-in-dialog") != null, "The real launch coroutine opens the account choices after the intro.");
            yield return AccountWait(FirebaseApp.CheckAndFixDependenciesAsync());
            var app = FirebaseApp.Create(new AppOptions { ProjectId = "demo-bloom-bounce", ApiKey = "demo-key", AppId = "1:123456789:android:demo" }, "account-ui-" + Guid.NewGuid().ToString("N"));
            var service = new GardenCloud(); service.InitializeForVerification(app); AccountFixture("cloud", service);
            AccountFixture("launchAccountShown", false);
            typeof(BloomGame).GetMethod("ShowLaunchAccount", AccountFlags).Invoke(game, null);
            Require(game.Root.Q("sign-in-dialog") != null, "Signed-out launch presents the account choice.");
            foreach (var size in new[] { new Vector2Int(320,568), new Vector2Int(360,640), new Vector2Int(390,844), new Vector2Int(430,932) })
            {
                PreviewSize(size.x,size.y); yield return Settle(); game.LayoutWithinSafeArea(new Rect(5,30,size.x-12,size.y-88));
                game.ShowAccount(); yield return Settle(); CheckDialogBounds();
                Require(game.Root.Query<TextField>().ToList().Count==0,"No email or password fields.");
                var view=game.Root.Q<ScrollView>(className:"dialog-scroll");
                Require(view.horizontalScroller.highValue<=1,"Sign-in has no horizontal scroll.");
                foreach(string label in new[]{"Continue with Google","Continue with Facebook","Play as guest"})
                {
                    var button=AccountButton(label);
                    Require(button.worldBound.yMin>=view.contentViewport.worldBound.yMin-1 && button.worldBound.yMax<=view.contentViewport.worldBound.yMax+1,"All three choices visible without scrolling: "+label);
                    Require(button.resolvedStyle.height>=48,"Provider buttons have comfortable touch targets.");
                }
                yield return Capture("account-choice-"+size.x);
                Submit(AccountButton("Play as guest")); yield return Settle();
                Require(game.Root.Q("sign-in-dialog")==null && service.User==null,"Guest enters gameplay without authentication.");
                checks.Add("Three password-free choices fit " + size.x + "x" + size.y);
            }
            PreviewSize(390,844); yield return Settle();
            game.Campaign.data.earned.Add(game.Campaign.levels[0].id); game.Campaign.data.cards.Add("Pip");
            service.SetGoogleCredentialForVerification(()=>Task.FromException<Credential>(new OperationCanceledException()));
            game.ShowAccount(); Submit(AccountButton("Continue with Google")); yield return AccountIdle();
            Require(game.Root.Q<Label>("sign-in-feedback").text.Contains("cancelled"),"Cancellation stays in the account choice with feedback.");
            Require(AccountButton("Play as guest").enabledInHierarchy,"Guest remains available after cancellation.");
            Require(game.Campaign.data.cards.Contains("Pip"),"Cancelled login preserves guest progress.");
            string subject="google-"+Guid.NewGuid().ToString("N");
            service.SetGoogleCredentialForVerification(()=>Task.FromResult(GoogleAuthProvider.GetCredential(EmulatorGoogleToken(subject),null)));
            Submit(AccountButton("Continue with Google")); yield return AccountIdle();
            Require(service.Verified && service.User.ProviderData.Any(p=>p.ProviderId=="google.com"),"Firebase emulator accepts the Google fixture.");
            Require(!game.Root.Q<Toggle>(className:"account-import").value,"Guest import is explicit after provider sign-in.");
            game.Root.Q<Toggle>(className:"account-import").value=true;
            Submit(AccountButton("Open my cloud garden")); yield return AccountIdle();
            Require(game.Root.Q("account-dialog")==null,"Connected garden returns directly to gameplay.");
            Require(game.Campaign.data.earned.Contains(game.Campaign.levels[0].id) && game.Campaign.data.cards.Contains("Pip"),"Guest levels and cards survive account connection.");
            string uid=service.PlayerId;
            AccountFixture("launchAccountShown",false); typeof(BloomGame).GetMethod("ShowLaunchAccount",AccountFlags).Invoke(game,null);
            Require(game.Root.Q("sign-in-dialog")==null && game.Root.Q("account-dialog")==null,"Returning signed-in owner skips the sign-in modal.");
            foreach(var size in new[] { new Vector2Int(320,568), new Vector2Int(360,640), new Vector2Int(390,844), new Vector2Int(430,932) })
            {
                PreviewSize(size.x,size.y); yield return Settle(); game.ShowAccount(); yield return Settle(); CheckDialogBounds();
                Require(game.Root.Q<Label>("account-player-id").text.Replace("\n","")==service.PlayerCode,"Complete player ID is visible.");
                yield return Capture("account-connected-"+size.x);
            }
            PreviewSize(390,844); yield return Settle();
            Submit(AccountButton("Friend challenges")); yield return Settle();
            Submit(AccountButton("Open inbox")); yield return AccountIdle(); CheckDialogBounds();
            Require(game.Root.Q("challenge-inbox-dialog")!=null,"Inbox stays open after loading.");
            game.ShowAccount(); Submit(AccountButton("Sign out")); yield return Settle();
            Submit(AccountButton("Sign out on this device")); yield return AccountIdle();
            Require(service.User==null && AccountButton("Continue with Google")!=null,"Sign-out returns to provider choices.");
            Submit(AccountButton("Continue with Google")); yield return AccountIdle();
            Require(service.PlayerId==uid,"Provider sign-in restores the same identity.");
            if(game.Root.Q<Toggle>(className:"account-import")!=null) { Submit(AccountButton("Open my cloud garden")); yield return AccountIdle(); }
            Require(game.Campaign.data.cards.Contains("Pip"),"Returning account restores earned cards.");
            game.ShowAccount(); Submit(AccountButton("Delete account")); yield return Settle();
            Require(game.Root.Query<TextField>().ToList().Count==0,"Provider deletion has no password field.");
            Submit(AccountButton("Delete permanently")); yield return AccountIdle();
            Require(service.User==null && AccountButton("Play as guest")!=null,"Provider reauthentication deletes the disposable emulator account.");
            checks.Add("Google emulator flow, cancellation, guest import, returning identity, inbox and provider deletion passed. Native provider picker still requires a phone.");
        }
    }
}
#endif
