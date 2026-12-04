# Pip launcher artwork and local-time icons

The approved Pip SVG is copied from `02_Playable_Preview/Validation_12/art/pip.svg`. Its silhouette, colors and face remain unchanged in gameplay. The night launcher drawing replaces only its eyes with closed curves. These icons are vector compositions; they do not modify the character textures or home artwork.

| Phone local time | Scene |
| --- | --- |
| 06:00-11:59 | Morning: peach sky, rising sun, Pip and a pink bloom |
| 12:00-18:59 | Afternoon: blue sky, sunshine, green garden |
| 19:00-05:59 | Night: moon, stars and sleeping Pip |
| More than 48 hours since last foreground visit (Android) | Cloudy sky and gently sad Pip; takes priority over local time until the game reopens |

Run `node Tools/export-app-icons.cjs` from the Unity project. It uses the same `BLOOM_PLAYWRIGHT_PATH` and `BLOOM_CHROMIUM_PATH` overrides as the existing art pipeline. Outputs:

- `Assets/Branding/TimeOfDay/{morning,afternoon,night,missing}/{icon,background,foreground,monochrome}.png`: 1024px assets for Android.
- `Assets/Branding/BloomBounce-*.png`: morning artwork as the default/first-install icon.
- `Tools/AppIcon/*-{icon,background,foreground,monochrome}.svg`: inspectable vector compositions.
- `Tools/AppIcon/iOS/Bloom*.appiconset`: opaque RGB PNGs at iPhone/iPad/marketing sizes and catalog metadata.
- `Logs/AppIcon/time-of-day-preview.png`: large, round, rounded-square and small-size previews.

## Android behavior

`LauncherIcons.cs` calls the Java helper on launch, foreground return, foreground exit and every 60 seconds while active. `Tools/AndroidIcons/IconClock.java` derives the scene and next 06:00/12:00/19:00 boundary from the phone's local Calendar; no location or network access is used. `LauncherIcon.java` switches launcher activity aliases, then schedules a single non-wakeup, inexact 10-minute-window alarm at the next scene or inactivity boundary, whichever comes first. `IconReceiver.java` handles that alarm, reboot, timezone/time changes and app updates after the first app launch. Battery saving, force-stop and launcher caches can delay a cosmetic change. Opening the game reconciles it. Before the first launch, morning is the default.

The new `Missing` alias activates strictly after 48 hours of inactivity. Local SharedPreferences hold a wall-clock timestamp, monotonic elapsed time and boot counter; receivers preserve elapsed inactivity instead of counting as a visit. Same-boot clock edits cannot create early sadness; a reboot falls back to the saved UTC timestamp, then re-anchors. If no reliable timestamp exists after an upgrade, wait a new 48 hours. Once sad, no further daily icon alarms run until reopening. No account data is involved. This is Android-only: iOS still uses the three manual choices below.

`MobileIcons.cs` calls `MobileLaunchTheme.Configure` followed by `TimeOfDayIcons.ConfigureAndroid` during Gradle export. The latter copies Java/resources and adds four launcher aliases. It removes the fixed application `roundIcon` so the selected alias's adaptive artwork supplies round and other masks. The actual Unity activity remains enabled; deep links and notification activity discovery remain available. Exactly one alias is enabled at a time (atomically on Android 13+, replacement first on older versions). Keep alias names stable in future updates so persisted component states remain valid. R8 keep rules preserve the JNI entry point and receiver. No exact-alarm permission, wake lock, service or notification permission is needed for icon changes.

Themed launchers use the monochrome Pip mark: the user's launcher controls its tint, so the full-color sky is visible only with themed icons disabled. The night monochrome mark still has closed eyes.

## iPhone/iPad behavior

Apple's alternate icon API shows a system confirmation and is used as an explicit choice, not a background clock service. On iOS, Settings > Pip's app icon offers Morning, Afternoon and Sleeping Pip. `BloomLauncherIcon.mm` runs on the main queue and reports success/failure to `BloomGame.Icons.cs`. `IosTimeOfDayIcons.cs` adds the asset catalogs to the Xcode export and sets primary/alternate icon build settings; Xcode generates its own plist icon entries. Morning is the primary icon.

This Windows Editor has no iOS Build Support or Xcode, so native iOS compilation and device behavior remain unverified. Test on a Mac/iPhone before distributing an iOS version.

## Verification

- Unity menu: **Bloom Bounce > Verify launcher icon packaging**. Checks all four PNG sets, generated adaptive/themed XML, absence of a fixed round-icon override, one default launcher, real activity preservation, deep links, receiver, permission scope and repeated setup.
- `LauncherIconVerification.CompileAndroid` compiles non-development Android C# assemblies only, without producing an APK.
- Compile `Tools/AndroidIcons/*.java` against the Android SDK `android.jar`; run `Tests/IconClockTest.java`. Covers all hours and 2,304 boundary assertions in Kolkata, New York, London and Auckland, including DST/year changes.
- Phone follow-up after an approved APK: each scene boundary, changing timezone, background/force-stop/reboot, app update, one launcher entry, launcher shortcut persistence, notification tap, themed icons and opening from the active alias. Android launcher caching varies by device.

References: [Android activity aliases](https://developer.android.com/guide/topics/manifest/activity-alias-element), [inexact alarms](https://developer.android.com/develop/background-work/services/alarms), [Apple alternate icons](https://developer.apple.com/documentation/xcode/configuring-your-app-to-use-alternate-app-icons).

The original three scenes were packaged in Android 0.1.5. The 4 December inactivity, scheduling and round-icon fixes are included in the verified [0.1.10 APK](../../BUILD_0.1.10.md). Device launcher behavior still needs phone testing.
