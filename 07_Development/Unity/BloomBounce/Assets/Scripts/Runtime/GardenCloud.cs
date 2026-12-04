using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BloomBounce.Core;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;

namespace BloomBounce
{
    // No passwords, refresh tokens, or provider secrets are written by game code.
    // Firebase owns credential persistence; SaveStore remains the offline source of truth.
    public sealed class GardenCloud
    {
        FirebaseAuth auth;
        FirebaseFirestore db;
        public FirebaseUser User => auth?.CurrentUser;
        public bool Available => auth != null && db != null;
        public bool Verified => User != null && (User.IsEmailVerified || User.ProviderData.Any(p => p.ProviderId == "facebook.com"));
        public string PlayerId => User?.UserId;
        public string PlayerCode => User == null ? "" : CloudProgress.PlayerCode(User.UserId);

        public async Task Initialize()
        {
            if (await FirebaseApp.CheckAndFixDependenciesAsync() != DependencyStatus.Available)
                throw new InvalidOperationException("Account services are unavailable. You can keep playing offline.");
            auth = FirebaseAuth.DefaultInstance; db = FirebaseFirestore.DefaultInstance;
        }
#if UNITY_EDITOR
        Func<Task<Credential>> googleVerificationCredential;
        public void SetGoogleCredentialForVerification(Func<Task<Credential>> credential)
        {
            if (auth?.App.Options.ProjectId != "demo-bloom-bounce") throw new InvalidOperationException("Provider fixtures require the demo emulator project.");
            googleVerificationCredential = credential;
        }
        // Verification is restricted to a named demo project and loopback emulators.
        // This entry point is excluded from Android/iOS players.
        public void InitializeForVerification(FirebaseApp app)
        {
            if (app == null || app.Options.ProjectId != "demo-bloom-bounce")
                throw new InvalidOperationException("Cloud verification requires the demo project.");
            auth = FirebaseAuth.GetAuth(app);
            auth.UseEmulator("127.0.0.1", 19099);
            db = FirebaseFirestore.GetInstance(app);
            db.Settings.Host = "127.0.0.1:18085";
            db.Settings.SslEnabled = false;
            db.Settings.PersistenceEnabled = false;
        }
#endif
        public async Task SignIn(string email, string password, bool create)
        {
            if (create)
            {
                var result = await auth.CreateUserWithEmailAndPasswordAsync(email.Trim(), password);
                try { await result.User.SendEmailVerificationAsync(); }
                catch (Exception)
                {
                    // Creation succeeded. Keep the session so the verification screen
                    // can resend the email instead of asking the player to sign up again.
                    throw new InvalidOperationException("Your account was created, but the verification email could not be sent. Check your connection, then tap Resend verification.");
                }
            }
            else await auth.SignInWithEmailAndPasswordAsync(email.Trim(), password);
        }
        public Task ResetPassword(string email) => auth.SendPasswordResetEmailAsync(email.Trim());
        public Task VerifyEmail() => User.SendEmailVerificationAsync();
        public async Task RefreshUser() { if (User != null) { await User.ReloadAsync(); await User.TokenAsync(true); } }
        public void SignOut()
        {
            auth?.SignOut();
            GardenFacebook.SignOut();
            GardenGoogle.SignOut();
        }
        public async Task Google(bool link)
        {
            using (var credential = await GoogleCredential())
            {
                if (link && User != null) await User.LinkWithCredentialAsync(credential);
                else await auth.SignInWithCredentialAsync(credential);
            }
        }
        Task<Credential> GoogleCredential()
        {
#if UNITY_EDITOR
            if (googleVerificationCredential != null) return googleVerificationCredential();
#endif
            return GardenGoogle.Credential();
        }
        public async Task Facebook(bool link)
        {
            using (var credential = await GardenFacebook.Credential())
            {
                if (link && User != null) await User.LinkWithCredentialAsync(credential);
                else await auth.SignInWithCredentialAsync(credential);
            }
        }
        public Task LinkEmail(string email, string password) => User.LinkWithCredentialAsync(EmailAuthProvider.GetCredential(email.Trim(), password));
        public async Task RegisterProfile()
        {
            RequireVerified();
            var doc = db.Collection("players").Document(PlayerId);
            await db.RunTransactionAsync(async t => {
                var current = await t.GetSnapshotAsync(doc);
                if (!current.Exists) t.Set(doc, new Dictionary<string, object> { { "createdAt", FieldValue.ServerTimestamp } });
                return true;
            });
        }
        public async Task<SaveData> Load()
        {
            RequireVerified();
            var snap = await SaveRef.GetSnapshotAsync(Source.Server);
            return ReadSave(snap);
        }
        DocumentReference SaveRef => db.Collection("players").Document(PlayerId).Collection("private").Document("save");
        static SaveData ReadSave(DocumentSnapshot snap)
        {
            if (!snap.Exists) return null;
            if (!snap.TryGetValue<string>("payload", out var json) || json.Length > 250000)
                throw new InvalidOperationException("Cloud save could not be read. Your device save is safe.");
            var save = JsonUtility.FromJson<SaveData>(json);
            if (save == null || save.schema != 1) throw new InvalidOperationException("Update Bloom Bounce to read this cloud save.");
            return save;
        }
        public async Task<SaveData> Sync(Level[] levels, SaveData data)
        {
            RequireVerified();
            string immutable = JsonUtility.ToJson(data);
            var doc = SaveRef;
            return await db.RunTransactionAsync(async t => {
                var snap = await t.GetSnapshotAsync(doc);
                var device = JsonUtility.FromJson<SaveData>(immutable);
                var remote = ReadSave(snap);
                if (remote != null && remote.cloudSequence != device.cloudSequence) throw new CloudConflictException(remote);
                var merged = CloudProgress.Merge(levels, device, remote);
                merged.cloudSequence = (remote?.cloudSequence ?? 0) + 1;
                t.Set(doc, new Dictionary<string, object> { { "schema", 1 }, { "payload", JsonUtility.ToJson(merged) }, { "updatedAt", FieldValue.ServerTimestamp } });
                return merged;
            });
        }
        void RequireVerified()
        {
            if (!Verified) throw new InvalidOperationException("Verify your email first, then tap I've verified my email.");
        }
        // One replaceable invitation per sender, no public list of players and no free text.
        // The sender shares their own ID/code through the phone's share sheet.
        public async Task SendChallenge(string recipientCode, Level level)
        {
            RequireVerified();
            if (!CloudProgress.TryPlayerId(recipientCode, out var recipient) || recipient == PlayerId)
                throw new InvalidOperationException("Enter your friend's player ID.");
            var target = await db.Collection("players").Document(recipient).GetSnapshotAsync(Source.Server);
            if (!target.Exists) throw new InvalidOperationException("Player not found. Check the ID with your friend.");
            var doc = db.Collection("invitations").Document(PlayerId);
            var batch = db.StartBatch();
            batch.Set(db.Collection("players").Document(PlayerId).Collection("private").Document("challengeClock"), new Dictionary<string, object> { { "sentAt", FieldValue.ServerTimestamp } });
            batch.Set(doc, new Dictionary<string, object> {
                { "sender", PlayerId }, { "recipient", recipient }, { "code", FriendChallenges.Code(level) },
                { "level", level.number }, { "sentAt", FieldValue.ServerTimestamp }
            });
            await batch.CommitAsync();
        }
        public async Task<List<CloudInvitation>> Inbox()
        {
            RequireVerified();
            var snapshot = await db.Collection("invitations").WhereEqualTo("recipient", PlayerId).Limit(20).GetSnapshotAsync(Source.Server);
            return snapshot.Documents.Select(d => new CloudInvitation {
                sender = d.GetValue<string>("sender"), code = d.GetValue<string>("code"), level = (int)d.GetValue<long>("level")
            }).ToList();
        }
        public Task Dismiss(string sender) { RequireVerified(); return db.Collection("invitations").Document(sender).DeleteAsync(); }
        public async Task DeleteAccount(string password)
        {
            if (User == null) return;
            if (User.ProviderData.Any(p => p.ProviderId == "google.com"))
            { using (var credential = await GoogleCredential()) await User.ReauthenticateAsync(credential); }
            else if (User.ProviderData.Any(p => p.ProviderId == "facebook.com"))
            { using (var credential = await GardenFacebook.Credential()) await User.ReauthenticateAsync(credential); }
            else if (!string.IsNullOrEmpty(password) && User.ProviderData.Any(p => p.ProviderId == "password"))
            { using (var credential = EmailAuthProvider.GetCredential(User.Email, password)) await User.ReauthenticateAsync(credential); }
            else throw new InvalidOperationException("Link Google or Facebook in Account first, then confirm deletion with that account.");
            if (!Verified) { await User.DeleteAsync(); return; }
            while (true)
            {
                var incoming = await Inbox();
                if (incoming.Count == 0) break;
                foreach (var invitation in incoming) await Dismiss(invitation.sender);
            }
            await db.Collection("invitations").Document(PlayerId).DeleteAsync();
            await SaveRef.DeleteAsync();
            await db.Collection("players").Document(PlayerId).Collection("private").Document("challengeClock").DeleteAsync();
            await db.Collection("players").Document(PlayerId).DeleteAsync();
            await User.DeleteAsync();
        }
        public static string Error(Exception exception)
        {
            var ex = exception.GetBaseException();
            if (ex is FirestoreException) return "Cloud connection unavailable. Progress remains saved on this device. Try again shortly.";
            if (ex is FirebaseException firebase)
            {
                switch ((AuthError)firebase.ErrorCode)
                {
                    case AuthError.EmailAlreadyInUse: return "This email already has an account. Sign in or reset your password.";
                    case AuthError.InvalidEmail: return "Enter a valid email address.";
                    case AuthError.WeakPassword: return "Choose a stronger password, at least 8 characters.";
                    case AuthError.TooManyRequests: return "Too many attempts. Please wait before trying again.";
                    case AuthError.AccountExistsWithDifferentCredentials: return "This account uses another sign-in method. Use that method, then link accounts in Settings.";
                    case AuthError.CredentialAlreadyInUse: return "That sign-in belongs to another account. Sign out before using it.";
                    default: return "Sign-in could not finish. Check your details and connection, then try again.";
                }
            }
            if (ex is OperationCanceledException) return "Sign-in cancelled. Your game is safe.";
            return ex is InvalidOperationException ? ex.Message : "Unable to connect. Your progress is safe on this device.";
        }
    }
    public sealed class CloudInvitation { public string sender, code; public int level; }
    public sealed class CloudConflictException : InvalidOperationException
    {
        public SaveData Remote { get; }
        public CloudConflictException(SaveData remote) : base("Another device has updated your garden. Open Account to choose which unfinished moves to keep. Your levels and cards stay safe.") { Remote = remote; }
    }
}
