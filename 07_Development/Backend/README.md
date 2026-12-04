# Bloom Bounce accounts and cloud saves

**Current source: 0.1.10, 4 December 2026.** After the intro, players choose Google, Facebook or guest; no email/password fields appear. Returning authenticated owners skip the chooser. Guest progress remains local until the player explicitly imports it into an account. Older email service methods remain for backward compatibility.

APK **0.1.10** is built and package-verified; see the [build record](../Unity/BloomBounce/BUILD_0.1.10.md). The previous 0.1.9 APK uses the older email/Facebook entry. Native Google/Facebook pickers and live two-device restoration still need phone testing; emulator success is not real-provider certification.

All six security tests and the actual Firebase Unity SDK integration passed against loopback emulators on 4 December. The provider UI passed at four phone sizes, including Google fixture exchange, cancellation, explicit import, returning identity, inbox and provider deletion. See the [full audit](../Unity/BloomBounce/FEATURE_AUDIT_2026-12-04.md).

Draft pages in public/ have **not been published**. The owner must approve their text and public contact email separately. See [authentication launch status](AUTHENTICATION_LAUNCH.md) for precise provider configuration and remaining release work.

## Services and ownership

- Firebase: `bloom-bounce-6d3f0`, Spark, no paid upgrade.
- Firestore: Standard edition, `(default)`, `asia-south1` (Mumbai).
- Authentication: Google and Facebook enabled; Email/Password remains enabled for earlier builds. Email magic links, phone login, Analytics and Gemini were not enabled.
- Meta: `2092738188336871`, Bloom Bounce, unpublished. Exact OAuth redirect saved: `https://bloom-bounce-6d3f0.firebaseapp.com/__/auth/handler`.
- Android and iOS package: `com.bloombounce.garden`. Firebase client configuration lives in Unity Assets; it is not an administrative credential. The Meta App Secret was transferred directly into Firebase and is not in the repository.
- Owner/developer: Rajesh Jakkawar. No service-account key or deployment token is checked in.

Android packaging note: Firebase Auth brings the native Analytics library as a transitive dependency. `CloudSetup.ConfigureAndroid` explicitly deactivates Analytics collection, disables Google/Meta advertising-ID collection and Meta automatic app events, and removes advertising permissions from the merged manifest. There is no game Analytics integration. Verify these flags in the packaged APK when SDK dependencies change. See [Firebase's collection controls](https://firebase.google.com/docs/analytics/android/configure-data-collection).

APK 0.1.9 package checks confirm the production Firebase project, all three ARM64 Firebase native libraries, disabled debugging/analytics, no advertising permissions and no emulator-only code. Its signing certificate matches 0.1.8. Unity's Meta postprocessor still emitted a setup diagnostic from its [Editor key-hash helper](https://github.com/meta/facebook-sdk-for-unity/blob/main/Facebook.Unity.Editor/android/FacebookAndroidUtil.cs); APK signature verification independently confirms the registered test hash. This is not evidence of a successful native Facebook login: test it on the phone with an app-role account.

## Development and deployment

Run `npm ci`, then `npm test` here. Node and Java are required. This launches only a local Firestore emulator with `demo-bloom-bounce`, preventing accidental production writes. The lockfile pins resolved dependencies. Expected permission-denied output comes from deliberately rejected operations.

All six security tests passed on 4 December, including Google provider verification/owner isolation: private save ownership; verified email and non-enumerable profiles; schema/size/timestamp validation; Facebook accounts without email; invitations, recipient inbox access and the one-minute send clock. The emulator uses port 18085 to avoid a local conflict on 8085. Unity compiled with Firebase 14.1.0 and Meta 19.0.0 after adding the SDK's required built-in uGUI dependency. `CloudVerification.RunAll` passed reward union, card reveals, immutable first-result selection and player-ID/path validation.

On 19 November, `CloudIntegrationVerification.RunAndExit` exercised the real `GardenCloud` implementation and Firebase Unity SDK against Auth/Firestore emulators. It passed signup and email-verification refresh, private profile creation, second-client level/card restoration, stale-version conflict propagation with no overwrite, player-ID invitation delivery/dismissal, and reauthenticated deletion followed by rejected sign-in. This does not verify email deliverability, native Facebook login or a physical mobile device.

To repeat the native integration checks, start `npx firebase emulators:start --only auth,firestore --project demo-bloom-bounce`, then launch an isolated Unity checkout with `-executeMethod BloomBounce.Editor.CloudIntegrationVerification.RunAndExit`. It creates only disposable emulator accounts using `example.test` addresses. The Editor-only initializer rejects projects other than `demo-bloom-bounce` and fixes both services to loopback; it is excluded from phone builds. The report is `Logs/BackendSetup/integration-verification.txt` in the verification checkout.

For account UI checks, use that same emulator setup and an isolated Unity checkout with `-executeMethod BloomBounce.Editor.CloudUiVerification.RunAndExit --bloom-account-ui`. The runner checks four portrait sizes and exercises account creation, verification, connection, inbox and local sign-out. Reports and screenshots are under `Logs/RuntimeSmoke`. Never point these runners at a normal player's persistent-data folder.

The account UI run passed at 320×568, 360×640, 390×844 and 430×932. It checks safe-area bounds, vertical-only form scrolling, reachable last actions, the guest-import control and the actual signup/verification/account/inbox/sign-out sequence. Visual review also found a clipped player ID; the display now breaks the complete ID over short lines while Copy uses the original unchanged ID. Physical on-screen keyboard behavior remains a phone test.

Rules and indexes were successfully deployed on 18 November 2026 using the owner's authenticated Firebase CLI. Future deployments: review the rules, run the tests, then run `npx firebase deploy --only firestore:rules,firestore:indexes --project bloom-bounce-6d3f0`. Never switch the database to allow-all test mode.

Meta Android registration was saved on 19 November: package `com.bloombounce.garden`, activity `com.unity3d.player.UnityPlayerGameActivity`, test certificate key hash `7RpVFxoBaRFnahacdRgU/M9a0Mw=`. These were extracted from APK 0.1.8, not guessed. Automatic purchase logging is off. The Meta app remains unpublished. Add the release/Play App Signing certificate hash when those certificates exist; the current hash covers only the existing debug-signed playtest builds.

## Code map

| File | Purpose |
|---|---|
| `firestore.rules` | Ownership, verification, bounded payloads, invitations and send clock |
| `firestore.indexes.json` | Excludes opaque save JSON from indexing |
| `security.test.mjs` | Local security integration tests |
| Unity `Scripts/Core/CloudProgress.cs` | Reward union, server-first results, player IDs |
| Unity `Scripts/Runtime/GardenCloud.cs` | Firebase authentication, transactions, profiles, invitations, deletion |
| Unity `Scripts/Runtime/GardenFacebook.cs` | Android native Meta login, public-profile scope only |
| Unity `Scripts/Runtime/BloomAccountUI.cs` | Account forms, import, per-account cache, sync/conflicts, inbox |
| Unity `Editor/CloudSetup.cs` | Meta client settings; automatic events and advertising ID collection disabled |
| Unity `Editor/CloudVerification.cs` | Save-merge and identity checks |
| Unity `Editor/CloudIntegrationVerification.cs` | Actual Unity Firebase service against local Auth/Firestore emulators |
| Unity `Editor/CloudUiVerification.cs`, `Runtime/RuntimeSmoke.Accounts.cs` | Isolated portrait account UI flow checks |

Unity paths are relative to `../Unity/BloomBounce/Assets`.

## Storage and synchronization

`players/{firebaseUid}` contains creation time only. Verified players may look up an exact ID, but cannot list users. The shareable player ID is `BB-` followed by the unchanged Firebase UID. Email and credentials stay in Firebase Authentication.

`players/{uid}/private/save` stores schema, bounded JSON and server update time. Existing SaveData fields remain: active level, revisions/moves, completed levels, cards/reveals, preferences and first-attempt Garden IQ metrics. Garden IQ is a game-specific rating, not a validated intelligence score. `cloudSequence` is a transaction version.

Guests retain the alternating checksummed save files in the persistent-data root. Signed-in caches use `accounts/{uid}/progress-0.json` and `progress-1.json`. `account-id.txt` selects the cache to resume offline; it grants no backend access. Upload requires the exact authenticated UID. Guest import is explicit and never imports a different account's cache.

The provider connection screen requires an explicit guest-import choice; legacy email verification also retains that choice in the current session. Guest import keeps the selected account's cloud version, so bringing guest rewards into an existing account does not falsely look like an outdated device. An app restart requires an explicit import choice again; the original guest save is retained either way.

Background sync is coalesced to at most one attempt per minute and pauses while dialogs, account operations or animations are open. A failed operation preserves device progress. Transactions compare `cloudSequence`; a changed server version produces an Account conflict choice. Players choose which unfinished moves to retain, while completions/cards from both remain. The first result already accepted by the server wins over a later retry. Client-provided saves are not an anti-cheat or competitive leaderboard system.

Sign out offers an online-save path and a local-only path. Local sign-out preserves the account's cache for a later login and returns to the separate guest garden. Awaited account operations check the current game-session generation before changing UI/state; failed inbox loading returns to an enabled Account screen with an explanation.

`invitations/{senderUid}` holds one current outgoing invitation: sender/recipient UIDs, level, revision-bearing puzzle code and timestamp. Sending replaces the previous invitation. A write batch updates `players/{uid}/private/challengeClock`; rules require one minute between normal sends. Inbox reads are limited to 20 at a time. This is not chat, a contact upload, or push notifications. Existing share-sheet/WhatsApp codes remain available offline.

Deletion reauthenticates, removes private save/send clock, outgoing/incoming invitations, profile and Firebase Auth, then removes only that account's two local save files. The guest save remains separate. Other offline devices may still hold cached copies. Existing ID tokens may remain usable until they expire; immediate server-enforced revocation and deletion-race protection remain release work below.

## Release work still required

1. Verify Google authorization/cancellation, explicit guest import, reinstall restore, account switching, offline reconnect, two-device conflicts, inbox and deletion on phones. Email checks apply only to legacy accounts/builds.
2. Verify Android native Facebook sign-in with an app-role account. Add the eventual release/Play App Signing certificate hash. SDK/client configuration and debug Android registration are complete, but native sign-in is not verified.
3. Supply real privacy-policy and deletion URLs, app icon/category, and complete Meta's business verification/App Review. No placeholder policy or false approval was submitted.
4. Native provider adapters currently target Android. iOS Google/Facebook integration, applicable Apple login requirements and device validation remain unfinished. The new UI has no email/password fallback.
5. Add App Check using Play Integrity/App Attest before scale; verify device tokens before enforcing. Rules enforce ownership, but authenticated malicious clients can consume quotas. The send clock is not comprehensive abuse prevention.
6. Add backend-led provider-revocation/deletion handling and operational monitoring before public release. Spark does not include paid backups/PITR. No paid functions or server was provisioned.

## Cost

Spark is a free starting point, not unlimited free hosting or a production SLA. Firestore currently includes 1 GiB storage, 50,000 reads/day, 20,000 writes/day and 20,000 deletes/day. Transaction retries and rule-dependent reads count. At the cap, operations can fail until quota resets; local gameplay remains available. Measure active users and sync operations before upgrading. Blaze paid overage needs the owner's approval.

Sources checked 18 November 2026: [Unity setup](https://firebase.google.com/docs/unity/setup), [Firestore quotas](https://firebase.google.com/docs/firestore/quotas), [billing plans](https://firebase.google.com/docs/projects/billing/firebase-pricing-plans), [Facebook Unity login](https://firebase.google.com/docs/auth/unity/facebook-login), [account linking](https://firebase.google.com/docs/auth/unity/account-linking), [transactions](https://firebase.google.com/docs/firestore/manage-data/transactions), [Apple login services](https://developer.apple.com/app-store/review/guidelines/#login-services).
