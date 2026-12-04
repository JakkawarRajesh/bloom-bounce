# Authentication launch status

Last checked: **4 December 2026**. Owner: Rajesh Jakkawar.

## Latest source: Google, Facebook and guest

The opening animation now leads to a three-button account choice: **Continue with Google**, **Continue with Facebook**, **Play as guest**. No email/password fields appear in the entry or provider-deletion screens. A signed-in owner with the matching local account cache goes directly to gameplay. Guests keep local progress and can later connect from Settings. Bringing existing guest rewards into a cloud account is a separate explicit choice after provider authorization. Cancelling the provider picker returns to the three choices.

Google was enabled in the live Firebase project on 4 December. The owner approved `jakkawar.rajesh.03@gmail.com` as the Google consent-screen support email. This does **not** approve publishing the draft privacy/deletion website. Firebase generated Web/Android OAuth clients after registering the existing playtest certificate SHA-1 `ed1a55171a016911676a169c751814fccf5ad0cc`. The Android client is restricted to `com.bloombounce.garden` with this certificate. Register the release/Play App Signing certificate separately before store distribution.

Implementation map (paths relative to Unity `Assets/`):

- `Scripts/Runtime/GardenGoogle.cs`: one in-flight native picker, cryptographic nonce, request correlation, cancellation/timeout and Firebase Google credential creation. Tokens are not logged or saved by the game.
- `Plugins/Android/BloomGoogleSignIn.java`: explicit-button Credential Manager flow with `GetSignInWithGoogleOption`; clears provider credential state on sign-out. No additional contacts, Drive or other Google API scopes.
- `Editor/GoogleAuthDependencies.xml`: pins Credential Manager/Play Services Auth 1.5.0 and Google ID 1.2.1. The Gradle template also declares these outside the generated resolver block.
- `Resources/GoogleClient.json`: public Web OAuth client ID derived from the refreshed `google-services.json`; no client secret. Keep it synchronized if Firebase clients change.
- `Resources/GoogleSignInLogo.png`: unmodified official [Google sign-in logo](https://developers.google.com/static/identity/images/g-logo.png), used only on the Google authorization button. See [Google branding guidance](https://developers.google.com/identity/branding-guidelines).
- `BloomAccountUI.cs` and `BloomGame.cs`: intro-to-account flow, returning-session bypass, guest exit, explicit import and password-free deletion.

The Android bridge compiled successfully with the game's cached Gradle project using `:unityLibrary:compileReleaseJavaWithJavac`; this compiles the native code without building an APK. The Unity account run passed four portrait sizes, Google emulator credential exchange, cancellation, guest import, restored identity, inbox and reauthenticated deletion. It uses unsigned **demo-emulator-only** tokens; that fixture is Editor-only and rejected unless the service uses `demo-bloom-bounce`. It is not evidence of real Google/Facebook authorization. Screenshots and current reports are under `Logs/AuthSetupDecember04/` in the Unity project.

The native provider adapters currently target **Android**. iOS provider SDK integration/device validation remains outstanding. Existing email/password service methods and the enabled backend provider remain for compatibility with earlier builds and legacy-account checks; the new game UI does not offer email login. A legacy password-only account can link an authorized provider while still signed in before using provider-based deletion. Do not remove old backend accounts to migrate them.

APK **0.1.10/code 11** was built and package-verified on 4 December; it includes the new provider-only entry. See the [build record and phone checks](../Unity/BloomBounce/BUILD_0.1.10.md). The previous APK 0.1.9 contains the older email/Facebook entry screen.

## Current service state

- Firebase project `bloom-bounce-6d3f0` remains on the Spark plan. Google and Facebook are enabled; Email/Password remains enabled for earlier builds.
- Firestore rules and indexes were deployed on 18 November. This session did not change those rules or write production player data.
- Meta app `2092738188336871` is unpublished. Its Publish page requires a privacy-policy URL, data-deletion URL and identity/business verification. Basic settings also need the app icon and category.
- Android package `com.bloombounce.garden`, activity `com.unity3d.player.UnityPlayerGameActivity` and playtest certificate hash `7RpVFxoBaRFnahacdRgU/M9a0Mw=` are registered. Meta automatic purchase logging is disabled.
- Facebook sign-in is restricted to eligible app-role/test accounts until Meta's launch requirements are completed. Native Facebook login has not been verified on a phone. iOS Facebook login is not implemented.
- Firebase rejected the attempt to customize verification-email branding with: “Email template updates are currently unavailable for this project.” The default template remains unchanged. No support email was sent and no paid email service was configured.

## Prepared public pages — awaiting owner approval

The `public/` directory contains a responsive account-help page, privacy policy, account-deletion instructions, stylesheet and the existing Pip icon. They were checked at a 320-pixel phone width with no horizontal overflow or missing images.

Before publishing, the owner must approve the stated data practices and **public use of `jakkawar.rajesh.03@gmail.com`** for support/deletion requests. The deletion page commits the owner to handling requests and confirming account ownership. A player ID alone is not proof of ownership; never request passwords, sign-in codes, tokens or identity documents by email. The pages do not claim legal certification or a guaranteed response deadline.

The existing Firebase Hosting site is `bloom-bounce-6d3f0`. After owner approval, run from this backend directory:

```powershell
.\node_modules\.bin\firebase.cmd deploy --only hosting --config firebase.hosting.json --project bloom-bounce-6d3f0
```

This configuration publishes only `public/`; it does not deploy database rules, Unity files or credentials. Planned URLs:

- `https://bloom-bounce-6d3f0.web.app/privacy`
- `https://bloom-bounce-6d3f0.web.app/account-deletion`

Verify both deployed pages over HTTPS before adding them to Meta. Upload the existing 1024-pixel Pip icon and choose the appropriate game category. The owner must complete any identity/authentication prompts using genuine information. Do not mark Facebook ready for public use until Meta requirements and physical-phone checks pass.

## Earlier 4 December changes and validation

- `GardenCloud.cs`: if account creation succeeds but sending verification email fails, keep the account signed in and explain how to resend. Sign-out also clears the native Facebook session.
- `GardenFacebook.cs`: clear cached provider state before a fresh login and on sign-out. Actual provider behavior still needs a phone check.
- `BloomAccountUI.cs`: preserve the explicit guest-import choice on returning sign-in; show the unverified email address as plain text on the verification screen.
- `RuntimeSmoke.Accounts.cs`: cover signing out of an unverified account, signing back in with import disabled, verifying it, and retaining that choice before explicitly importing.

The real Unity account UI runner passed against **local Auth/Firestore emulators only** at 320×568, 360×640, 390×844 and 430×932. It exercised signup, verification, import, account connection, inbox, sign-out, returning identity and disposable-account deletion. Report timestamp: `2026-12-04T09:01:32.8096471Z`. Evidence is in the Unity project's `Logs/AuthSetupDecember04/` directory (ignored by Git).

No APK was created during this setup update. APK **0.1.9** remains the prior playtest build and does not contain these new source fixes. Emulator success does not establish email delivery, a real Facebook session, mobile keyboard behavior or live cross-device synchronization.

## Remaining phone checks

1. Google account picker on Android: new account, returning account, cancellation, retry and account switching. Older APK 0.1.9 still needs email verification/delivery checks if testing that version.
2. Connect guest progress by choice; close/reopen, sign out/in, and restore levels/cards on a second device.
3. Facebook login using an eligible Meta app-role account; cancellation, retry and account switching.
4. Delete a disposable account, confirm cloud access is removed, and check the other device's behavior.

Build a fresh APK only when requested. Keep gameplay and card collection usable offline as a guest.

## Reference documentation

- [Firebase Unity account management](https://firebase.google.com/docs/auth/unity/manage-users)
- [Firebase Hosting configuration](https://firebase.google.com/docs/hosting/full-config)
- [Meta data-deletion instructions](https://developers.facebook.com/documentation/development/create-an-app/app-dashboard/data-deletion-callback)
- [Google Play account-deletion requirements](https://support.google.com/googleplay/android-developer/answer/13327111)
