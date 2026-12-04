using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using BloomBounce.Core;
using Firebase;
using UnityEditor;
using UnityEngine;

namespace BloomBounce.Editor
{
    // Runs the actual game service and native Firebase Unity SDK, with no production users or writes.
    public static class CloudIntegrationVerification
    {
        const string Report = "Logs/BackendSetup/integration-verification.txt";
        const string Password = "Emulator-only-123!";
        static void Check(bool value, string message) { if (!value) throw new Exception(message); }
        static void Passed(string name) { File.AppendAllText(Report, "PASS: " + name + Environment.NewLine); }
        static async Task Within(Task task)
        {
            if (await Task.WhenAny(task, Task.Delay(45000)) != task) throw new TimeoutException("Cloud integration step timed out.");
            await task;
        }
        static async Task VerifyEmulatorEmail(GardenCloud service)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", "Bearer owner");
                var body = "{\"localId\":\"" + service.PlayerId + "\",\"emailVerified\":true}";
                var reply = await client.PostAsync("http://127.0.0.1:19099/identitytoolkit.googleapis.com/v1/projects/demo-bloom-bounce/accounts:update",
                    new StringContent(body, Encoding.UTF8, "application/json"));
                if (!reply.IsSuccessStatusCode) throw new Exception("Emulator verification setup failed: " + reply.StatusCode);
            }
            await service.RefreshUser();
            Check(service.Verified, "Verified email was not refreshed.");
        }
        static GardenCloud Service(string name)
        {
            var app = FirebaseApp.Create(new AppOptions { ProjectId = "demo-bloom-bounce", ApiKey = "demo-key", AppId = "1:123456789:android:demo" }, name);
            var service = new GardenCloud(); service.InitializeForVerification(app); return service;
        }
        public static async void RunAndExit()
        {
            Directory.CreateDirectory("Logs/BackendSetup"); File.WriteAllText(Report, "Firebase Unity SDK integration against loopback emulators\n");
            try { await Within(Run()); File.AppendAllText(Report, "ALL CHECKS PASSED\n"); EditorApplication.Exit(0); }
            catch (Exception ex) { File.AppendAllText(Report, "FAIL: " + ex + "\n"); Debug.LogException(ex); EditorApplication.Exit(1); }
        }
        static async Task Run()
        {
            Check(await FirebaseApp.CheckAndFixDependenciesAsync() == DependencyStatus.Available, "Firebase dependencies unavailable.");
            var levels = JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Levels").text).levels;
            string run = Guid.NewGuid().ToString("N");
            string email = "alice-" + run + "@example.test";
            var a = Service("test-alice-" + run); var a2 = Service("test-device2-" + run); var b = Service("test-bob-" + run);
            await a.SignIn(email, Password, true);
            Check(!a.Verified, "New email unexpectedly verified.");
            try { await a.RegisterProfile(); throw new Exception("Unverified account was allowed to sync."); }
            catch (InvalidOperationException) { }
            await VerifyEmulatorEmail(a); await a.RegisterProfile();
            Passed("email signup, verification refresh and private profile creation");

            var data = new Campaign(levels).data;
            data.earned.Add(levels[0].id); data.cards.Add("Pip");
            var saved = await a.Sync(levels, data);
            Check(saved.cloudSequence == 1, "Initial save version incorrect.");
            await a2.SignIn(email, Password, false);
            var restored = await a2.Load();
            Check(restored.earned.Contains(levels[0].id) && restored.cards.Contains("Pip"), "Second device lost rewards.");
            Passed("native email login and second-device level/card restoration");

            saved.earned.Add(levels[1].id); saved = await a.Sync(levels, saved);
            bool conflict = false;
            try { await a2.Sync(levels, restored); }
            catch (Exception ex) { conflict = ex.GetBaseException() is CloudConflictException c && c.Remote.cloudSequence == saved.cloudSequence; }
            Check(conflict, "SDK transaction did not preserve the cloud conflict signal.");
            Check((await a.Load()).earned.Contains(levels[1].id), "Stale device overwrote newer progress.");
            Passed("stale-device transaction conflict without overwriting progress");

            await b.SignIn("bob-" + run + "@example.test", Password, true); await VerifyEmulatorEmail(b); await b.RegisterProfile();
            await a.SendChallenge(b.PlayerCode, levels[0]);
            var inbox = await b.Inbox();
            Check(inbox.Count == 1 && inbox[0].sender == a.PlayerId && inbox[0].level == 1, "Friend invitation missing.");
            await b.Dismiss(a.PlayerId); Check((await b.Inbox()).Count == 0, "Dismissed invitation still visible.");
            Passed("player-ID challenge delivery and recipient dismissal");

            await b.DeleteAccount(Password); await a.DeleteAccount(Password);
            bool deleted = false;
            a2.SignOut();
            try { await a2.SignIn(email, Password, false); } catch { deleted = true; }
            Check(deleted, "Deleted account can still sign in.");
            Passed("reauthenticated account deletion and rejected later sign-in");
        }
    }
}
