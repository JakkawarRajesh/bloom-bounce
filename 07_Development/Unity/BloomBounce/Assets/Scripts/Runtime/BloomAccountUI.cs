using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class BloomGame
    {
        GardenCloud cloud;
        string accountUid, cloudMessage = "Play offline, or sign in to save your garden online.";
        string lastCloudJson;
        bool cloudBusy, syncRunning, cloudDirty, importGuestOnConnect;
        SaveData cloudConflict, conflictDevice;
        float nextCloudSync;
        int cloudGeneration;
        bool launchAccountShown, guestChoiceMade;
        Task cloudInitialization;
        // A completed SDK request must not update a destroyed/replaced game session.
        async Task AccountStep(Task task)
        {
            int generation = cloudGeneration; var service = cloud;
            await task;
            if (generation != cloudGeneration || cloud != service || !Ready) throw new OperationCanceledException();
        }
        async Task<T> AccountStep<T>(Task<T> task)
        {
            int generation = cloudGeneration; var service = cloud;
            var result = await task;
            if (generation != cloudGeneration || cloud != service || !Ready) throw new OperationCanceledException();
            return result;
        }
        string AccountDirectory(string uid) => string.IsNullOrEmpty(uid) ? sessionSaveDirectory : Path.Combine(sessionSaveDirectory, "accounts", uid);
        string BindingFile => Path.Combine(sessionSaveDirectory, "account-id.txt");
        void RestoreAccountDirectory()
        {
            accountUid = null;
            try { if (File.Exists(BindingFile) && CloudProgress.TryPlayerId(File.ReadAllText(BindingFile), out var uid)) accountUid = uid; }
            catch (IOException) { }
            store = new SaveStore(AccountDirectory(accountUid));
        }
        void StartCloud() { cloudInitialization = InitializeCloud(); }
        async Task InitializeCloud()
        {
            int generation = cloudGeneration;
            var service = new GardenCloud();
            try
            {
                await service.Initialize();
                if (generation != cloudGeneration || this == null) return;
                cloud = service;
                if (guestChoiceMade) cloud.SignOut();
                cloudMessage = cloud.User == null ? "Sign in to keep your levels and cards safe online." : "Account ready. Open Account to sync your garden.";
                // Only the exact authenticated owner can upload this account's local cache.
                if (accountUid == cloud.PlayerId && cloud.Verified)
                { cloudDirty = true; nextCloudSync = Time.unscaledTime + 10; }
                if (Ready && !cloudBusy && overlay?.name == "sign-in-dialog" && cloud.User != null)
                { if (accountUid == cloud.PlayerId && cloud.Verified) CloseOverlay(); else ShowAccount(); }
            }
            catch (Exception ex) { if (generation == cloudGeneration) cloudMessage = GardenCloud.Error(ex); }
        }
        async Task EnsureCloud()
        {
            if (cloud == null || !cloud.Available)
            {
                if (cloudInitialization == null || cloudInitialization.IsCompleted) StartCloud();
                if (await Task.WhenAny(cloudInitialization, Task.Delay(15000)) != cloudInitialization)
                    throw new InvalidOperationException("Connection is taking a while. Try again or play as guest.");
                await cloudInitialization;
                if (cloud == null || !cloud.Available) throw new InvalidOperationException("Couldn't connect. Try again or play as guest.");
            }
        }
        void ShowLaunchAccount()
        {
            if (launchAccountShown) return;
            launchAccountShown = true;
            if (cloud?.User != null && cloud.Verified && accountUid == cloud.PlayerId) return;
            if (cloud?.User != null) ShowAccount(); else ShowSignInChoices();
        }
        void ShowSignInChoices()
        {
            var dialog = Dialog("Welcome to your garden", "sign-in-dialog");
            overlay.Q<Button>("close-dialog").style.display = DisplayStyle.None;
            Picture("pip", "sign-in-pip", dialog);
            Text("Keep your levels and cards with you.", "sign-in-copy", dialog);
            var feedback = Text("", "sign-in-feedback", dialog); feedback.name = "sign-in-feedback";
            var google = Button("Continue with Google", () => ProviderSignIn(dialog, true), dialog, "action provider-button google-provider"); google.name = "sign-in-google";
            var googleLogo = new Image { image = Resources.Load<Texture2D>("GoogleSignInLogo"), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            googleLogo.AddToClassList("provider-logo"); google.Add(googleLogo);
            var facebook = Button("Continue with Facebook", () => ProviderSignIn(dialog, false), dialog, "action provider-button facebook-provider"); facebook.name = "sign-in-facebook";
            Button("Play as guest", PlayAsGuest, dialog, "action provider-button guest-provider").name = "play-as-guest";
            Text("Guest progress stays on this phone.", "sign-in-note", dialog);
            google.Focus();
        }
        void ProviderSignIn(VisualElement dialog, bool google)
        {
            AccountAction(dialog, async () => {
                guestChoiceMade = false;
                await EnsureCloud();
                await AccountStep(google ? cloud.Google(false) : cloud.Facebook(false));
                importGuestOnConnect = false;
                // Import stays a separate, explicit choice after provider consent.
                if (string.IsNullOrEmpty(accountUid) && (Campaign.data.earned.Count > 0 || Campaign.data.cards.Count > 0 || Campaign.data.progress.Any(p => p.moves.Count > 0)))
                    cloudMessage = "Signed in. Choose whether to bring your guest garden.";
                else await EnterAccount(false);
            }, () => { if (accountUid == cloud?.PlayerId) CloseOverlay(); else ShowAccount(); });
        }
        void PlayAsGuest()
        {
            if (cloudBusy) return;
            guestChoiceMade = true;
            if (!string.IsNullOrEmpty(accountUid) || cloud?.User != null) LeaveAccount();
            CloseOverlay();
        }
        void QueueCloudSave()
        {
            if (!string.IsNullOrEmpty(accountUid)) cloudDirty = true;
        }
        async void TickCloud()
        {
            if (!cloudDirty || cloudConflict != null || syncRunning || cloudBusy || cloud == null || !cloud.Verified || accountUid != cloud.PlayerId ||
                Time.unscaledTime < nextCloudSync || appPaused || !appFocused || Busy || CompletionPending || overlay != null) return;
            string payload = JsonUtility.ToJson(Campaign.data);
            if (payload == lastCloudJson) { cloudDirty = false; return; }
            syncRunning = true;
            int generation = cloudGeneration;
            try
            {
                var sent = JsonUtility.FromJson<SaveData>(payload);
                var merged = await cloud.Sync(Campaign.levels, sent);
                if (generation != cloudGeneration) return;
                Campaign.data.cloudSequence = merged.cloudSequence;
                sent.cloudSequence = merged.cloudSequence;
                lastCloudJson = JsonUtility.ToJson(sent);
                store.Write(Campaign.data);
                cloudDirty = JsonUtility.ToJson(Campaign.data) != lastCloudJson;
                cloudMessage = "Garden saved online.";
            }
            catch (Exception ex) { if (generation == cloudGeneration) CaptureCloudError(ex); }
            finally { if (generation == cloudGeneration) { syncRunning = false; nextCloudSync = Time.unscaledTime + 60; } }
        }
        TextField AccountField(string label, VisualElement parent, bool secret = false)
        {
            var field = new TextField(label) { maxLength = secret ? 128 : 160, isPasswordField = secret };
            field.AddToClassList("challenge-input"); parent.Add(field); return field;
        }
        public void ShowAccount()
        {
            if (!Ready || cloudBusy) return;
            if (Busy) FinishTurn();
            if (cloud?.User == null) { ShowSignInChoices(); return; }
            var dialog = Dialog("My account", "account-dialog");
            Text(cloudMessage, "social-feedback", dialog);
            if (cloud == null || !cloud.Available)
            {
                Text("Your game stays saved on this device.", "settings-note", dialog);
                Button("Try connecting", () => { StartCloud(); }, dialog, "action settings-action"); return;
            }
            if (cloudConflict != null)
            {
                Text("Both devices changed this garden. Completed levels and cards from both will be kept. Choose the unfinished moves to continue.", "guide-copy", dialog);
                Button("Keep this phone's moves", () => AccountAction(dialog, () => ResolveCloudConflict(false)), dialog, "action primary settings-action");
                Button("Keep cloud moves", () => AccountAction(dialog, () => ResolveCloudConflict(true)), dialog, "action settings-action");
                return;
            }
            if (!cloud.Verified)
            {
                var address = Text(cloud.User.Email ?? "", "settings-note", dialog); address.enableRichText = false;
                Text("Verify your email to turn on cloud saves and friend challenges.", "dialog-subtitle", dialog);
                Button("I've verified my email", () => AccountAction(dialog, async () => {
                    await AccountStep(cloud.RefreshUser());
                    if (!cloud.Verified) throw new InvalidOperationException("The email is not verified yet. Check your inbox and spam folder.");
                    // No implicit import: the next account screen offers it explicitly.
                    cloudMessage = "Email verified. Connect your garden below.";
                }), dialog, "action primary settings-action");
                Button("Resend verification", () => AccountAction(dialog, async () => { await AccountStep(cloud.VerifyEmail()); cloudMessage = "Verification email sent."; }), dialog, "action settings-action");
            }
            else if (accountUid != cloud.PlayerId)
            {
                var import = GuestImportToggle(dialog, importGuestOnConnect && string.IsNullOrEmpty(accountUid));
                import.SetEnabled(string.IsNullOrEmpty(accountUid));
                Button("Open my cloud garden", () => AccountAction(dialog, () => EnterAccount(import.value), CloseOverlay), dialog, "action primary settings-action");
            }
            else
            {
                Text("Your player ID", "guide-title", dialog);
                string code = cloud.PlayerCode;
                // Show the complete ID on narrow phones; copying retains the unchanged ID.
                string displayCode = string.Join("\n", Enumerable.Range(0, (code.Length + 19) / 20)
                    .Select(i => code.Substring(i * 20, Math.Min(20, code.Length - i * 20))));
                var id = Text(displayCode, "account-player-code", dialog); id.name = "account-player-id"; id.enableRichText = false;
                Button("Copy player ID", () => GUIUtility.systemCopyBuffer = cloud.PlayerCode, dialog, "action settings-action");
                Button("Sync now", () => AccountAction(dialog, async () => {
                    var merged = await AccountStep(cloud.Sync(Campaign.levels, Campaign.data));
                    ApplyAccountSave(merged); cloudMessage = "Your levels and cards are saved online.";
                }), dialog, "action primary settings-action");
                Button("Friend challenges", ShowCloudFriends, dialog, "action settings-action");
                if (GardenGoogle.Supported && !cloud.User.ProviderData.Any(p => p.ProviderId == "google.com"))
                    Button("Link Google", () => AccountAction(dialog, async () => { await AccountStep(cloud.Google(true)); cloudMessage = "Google linked to this same garden."; }), dialog, "action settings-action");
                if (GardenFacebook.Supported && !cloud.User.ProviderData.Any(p => p.ProviderId == "facebook.com"))
                    Button("Link Facebook", () => AccountAction(dialog, async () => { await AccountStep(cloud.Facebook(true)); cloudMessage = "Facebook linked to this same garden."; }), dialog, "action settings-action");
            }
            Button("Delete account", ShowDeleteAccount, dialog, "action settings-action");
            Button("Sign out", ShowSignOut, dialog, "action settings-action");
        }
        Toggle GuestImportToggle(VisualElement parent, bool value)
        {
            var toggle = new Toggle("Bring this device's guest progress") { value = value };
            toggle.AddToClassList("account-import");
            toggle.labelElement.style.whiteSpace = WhiteSpace.Normal;
            toggle.labelElement.style.minWidth = 0;
            toggle.labelElement.style.flexShrink = 1;
            parent.Add(toggle); return toggle;
        }
        void ShowSignOut()
        {
            var dialog = Dialog("Sign out", "sign-out-dialog");
            Text("Save online before leaving, or sign out offline. Unsynced progress stays on this phone for this account.", "guide-copy", dialog);
            Button("Save online & sign out", () => AccountAction(dialog, async () => {
                if (accountUid == cloud.PlayerId && cloud.Verified) {
                    var synced = await AccountStep(cloud.Sync(Campaign.levels, Campaign.data));
                    Campaign.data.cloudSequence = synced.cloudSequence;
                }
                LeaveAccount();
            }), dialog, "action primary settings-action");
            Button("Sign out on this device", () => AccountAction(dialog, () => {
                LeaveAccount(); return Task.CompletedTask;
            }), dialog, "action settings-action");
        }
        void LeaveAccount()
        {
            if (!store.Write(Campaign.data)) throw new InvalidOperationException(store.LastError);
            File.WriteAllText(BindingFile, ""); cloud?.SignOut(); accountUid = null;
            cloudConflict = null; conflictDevice = null; cloudDirty = false; importGuestOnConnect = false;
            store = new SaveStore(sessionSaveDirectory); ApplyAccountSave(store.Load());
            cloudMessage = "Signed out. Your guest garden is ready.";
        }
        async Task EnterAccount(bool importGuest)
        {
            Save();
            string uid = cloud.PlayerId;
            if (string.IsNullOrEmpty(uid)) return;
            conflictDevice = null;
            await AccountStep(cloud.RegisterProfile());
            var remote = await AccountStep(cloud.Load()); // A failed read never overwrites the cloud with a fresh save.
            var localStore = new SaveStore(AccountDirectory(uid));
            var local = localStore.Load();
            var selected = local ?? remote ?? new Campaign(Campaign.levels).data;
            if (importGuest && string.IsNullOrEmpty(accountUid)) {
                long baseline = selected.cloudSequence;
                selected = CloudProgress.Merge(Campaign.levels, Campaign.data, selected);
                selected.cloudSequence = baseline;
            }
            // Import is an explicit choice. A newly loaded cloud snapshot is our baseline.
            if (local == null) selected.cloudSequence = remote?.cloudSequence ?? 0;
            conflictDevice = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(selected));
            var merged = await AccountStep(cloud.Sync(Campaign.levels, selected));
            if (!localStore.Write(merged)) throw new InvalidOperationException(localStore.LastError);
            File.WriteAllText(BindingFile, uid);
            accountUid = uid; store = localStore; ApplyAccountSave(merged);
            conflictDevice = null; importGuestOnConnect = false;
            cloudMessage = "Your garden is connected. Levels and cards will sync automatically.";
        }
        void ApplyAccountSave(SaveData save)
        {
            CancelTurn(); Campaign = new Campaign(Campaign.levels, save); Campaign.ResumeOnLaunch();
            Feedback?.Apply(Campaign.data); reminders?.Cancel(); Mount(); Save(); lastThinkingTick = -1;
            lastCloudJson = null;
        }
        async void AccountAction(VisualElement dialog, Func<Task> action, Action after = null)
        {
            if (cloudBusy || syncRunning) { cloudMessage = "Saving your garden. Please try again in a moment."; return; }
            cloudBusy = true; int generation = cloudGeneration; bool failed = false; dialog.SetEnabled(false);
            try { await action(); }
            catch (Exception ex) { failed = true; if (generation == cloudGeneration) CaptureCloudError(ex); }
            finally { if (generation == cloudGeneration) { cloudBusy = false; if (Ready) {
                if (!failed && after != null) after();
                else { ShowAccount(); var feedback = root.Q<Label>("sign-in-feedback"); if (failed && feedback != null) feedback.text = cloudMessage; }
            } } }
        }
        void CaptureCloudError(Exception ex)
        {
            if (ex.GetBaseException() is CloudConflictException conflict) cloudConflict = conflict.Remote;
            else conflictDevice = null;
            cloudMessage = GardenCloud.Error(ex);
        }
        async Task ResolveCloudConflict(bool chooseCloud)
        {
            var remote = cloudConflict;
            var device = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(conflictDevice ?? Campaign.data));
            var merged = CloudProgress.Merge(Campaign.levels, device, remote);
            if (chooseCloud)
            {
                merged.active = remote.active;
                foreach (var item in merged.progress)
                {
                    var other = remote.progress.First(p => p.id == item.id);
                    item.moves = other.moves.ToList(); item.hint = other.hint; item.attempt = other.attempt;
                }
            }
            merged.cloudSequence = remote.cloudSequence;
            var saved = await AccountStep(cloud.Sync(Campaign.levels, merged));
            var target = new SaveStore(AccountDirectory(cloud.PlayerId));
            if (!target.Write(saved)) throw new InvalidOperationException(target.LastError);
            File.WriteAllText(BindingFile, cloud.PlayerId); accountUid = cloud.PlayerId; store = target;
            cloudConflict = null; conflictDevice = null; ApplyAccountSave(saved);
            cloudMessage = "Gardens combined. Your levels and cards are safe.";
        }
        void ShowDeleteAccount()
        {
            var dialog = Dialog("Delete my account", "delete-account-dialog");
            Text("This permanently deletes your online account, saved levels, cards and sent challenge. Your separate guest garden stays on this phone.", "guide-copy", dialog);
            Text("Confirm with your connected Google or Facebook account.", "settings-note", dialog);
            Button("Delete permanently", () => AccountAction(dialog, async () => {
                string uid = cloud.PlayerId;
                if (!CloudProgress.TryPlayerId(uid, out _)) throw new InvalidOperationException("Sign in again before deleting this account.");
                await AccountStep(cloud.DeleteAccount(null));
                // Remove only the two known save files for this authenticated account.
                foreach (string file in new[] { "progress-0.json", "progress-1.json" }) File.Delete(Path.Combine(AccountDirectory(uid), file));
                File.WriteAllText(BindingFile, ""); cloud.SignOut(); accountUid = null;
                store = new SaveStore(sessionSaveDirectory); ApplyAccountSave(store.Load()); cloudMessage = "Account deleted.";
            }), dialog, "action settings-action");
            Button("Keep my account", ShowAccount, dialog, "action primary settings-action");
        }
        void ShowCloudFriends()
        {
            if (cloud == null || !cloud.Verified || accountUid != cloud.PlayerId) { ShowAccount(); return; }
            var dialog = Dialog("Friend challenges", "cloud-friends-dialog");
            Text("Share your player ID from Account. Enter a friend's ID to send this level.", "dialog-subtitle", dialog);
            var recipient = AccountField("Friend's player ID", dialog);
            var result = Text(cloudMessage, "social-feedback", dialog);
            Button("Send level " + Campaign.Board.number, () => AccountAction(dialog, async () => {
                await AccountStep(cloud.SendChallenge(recipient.value, Campaign.Board)); cloudMessage = "Challenge sent! Your friend can find it in their inbox.";
            }, ShowCloudFriends), dialog, "action primary settings-action");
            Button("Open inbox", () => AccountAction(dialog, async () => {
                var invites = await AccountStep(cloud.Inbox());
                var inbox = Dialog("Challenge inbox", "challenge-inbox-dialog");
                Text(invites.Count == 0 ? "No challenges yet. Share your player ID with a friend." : "Choose a challenge. Locked levels unlock as you progress.", "dialog-subtitle", inbox);
                var inboxFeedback = Text("", "social-feedback", inbox);
                foreach (var invitation in invites)
                {
                    var entry = invitation;
                    Text("From " + CloudProgress.PlayerCode(entry.sender), "settings-note", inbox);
                    Button("Level " + entry.level, () => {
                        if (!FriendChallenges.TryRead(entry.code, Campaign.levels, out int index, out string error)) { inboxFeedback.text = error; return; }
                        if (!Campaign.IsUnlocked(index)) { cloudMessage = "Finish earlier levels to unlock this challenge."; ShowCloudFriends(); return; }
                        ShowChallengePreview(index);
                    }, inbox, "action settings-action");
                    Button("Dismiss", () => AccountAction(inbox, () => cloud.Dismiss(entry.sender), ShowCloudFriends), inbox, "action settings-action");
                }
            }, () => { }), dialog, "action settings-action");
            Text("You can send one challenge per minute. Sending a new one replaces your previous invitation.", "settings-note", dialog);
        }
    }
}
