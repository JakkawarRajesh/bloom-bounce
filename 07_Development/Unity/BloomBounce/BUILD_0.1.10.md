# Android playtest 0.1.10

Built and package-verified on **4 December 2026**. This is a local Android playtest, not a store release or a completed physical-phone acceptance test.

| Property | Verified value |
| --- | --- |
| Source commit | `00842977df3a63936048fd2c508b5a6eb8611238` |
| Unity | 6000.3.25f1 |
| Version / code | 0.1.10 / 11 |
| Package | com.bloombounce.garden |
| APK | Builds/Android/BloomBounce-0.1.10.apk |
| Convenience copy | Builds/Android/BloomBounce.apk — identical bytes |
| Size | 35,470,498 bytes (35.47 MB) |
| SHA-256 | `2dffae76c21b9609812cb261666bdfa1779d0c54f6530390d40d15f5aa9ec56e` |
| Architecture | ARM64, IL2CPP, non-development; debugging disabled |
| Android | Minimum API 26 / Android 8; target API 36 |
| Signer SHA-1 | `ed1a55171a016911676a169c751814fccf5ad0cc` — matches 0.1.9 and the registered test provider certificate |
| Build result | Unity process exited 0; BuildPipeline reported Succeeded |

## Included changes

- Google/Facebook/guest choice after the animated intro; no email/password entry fields. Optional cloud saves, explicit guest import and player-ID challenges.
- Garden IQ keeps its first-attempt 0–100 gameplay rubric, rejects invalid history and checkpoints active thinking time locally. It is not a validated human IQ test.
- Four Android launcher looks: morning, afternoon, sleeping at night and gently sad Pip after more than 48 hours away. Reopening restores the local-time look. Clock tracking, scheduling and the round-icon override were corrected.
- Hold explanations survive unchanged safe-area refreshes; all 24 gardens, card rewards, hints, piano/effects, screen-awake handling and existing presentation remain included.

## Checks completed

The full source audit passed before packaging: 24 levels, 135,803 reference inputs, 19,393 transitions, ten runtime suites / 52 check groups, six security tests and actual Firebase SDK transactions against local emulators. The build reran native parity, expansion, social and progression/rating checks. See [the source audit](FEATURE_AUDIT_2026-12-04.md).

The resulting APK passed Android signature verification, 16 KB ZIP and ELF alignment, package/version/API/ABI checks, all four launcher aliases with one default, no fixed round-icon override, native Firebase libraries, production Firebase configuration and the Google native bridge. Debugging is disabled; advertising permissions are absent; Analytics and Meta automatic event/advertising collection are disabled. Editor/emulator fixtures are excluded from the compiled player.

Unity's existing Meta post-build helper logged “Your Android setup is not correct” while checking the Editor's Android configuration. The build report therefore retains one logged error despite a successful build. Independent APK signing and packaging checks passed; this does not establish a successful native Facebook login. The Meta app is still unpublished and phone verification is required with an eligible app-role account.

Local evidence: `Logs/Android0110Verification/` contains the build log, source commit, verification script/JSON, signature, alignment, manifest and badging reports. Logs and APKs are intentionally excluded from Git. APK 0.1.9 remains unchanged for comparison.

## Install and test

Copy the versioned APK to the Android phone and open it with Files. Install as an update; the signing certificate and package match the previous playtest, so uninstalling is unnecessary and would remove guest data.

Check Google authorization/cancellation, guest play/import, Facebook app-role authorization, cloud restore on a second device, cards/first-attempt rating, launcher timing, notification delivery, sound/haptics, cutouts and screen-awake behavior. The icon's background timing remains subject to Android Doze, force-stop and launcher caching. Reopening reconciles the icon. No physical-phone test was performed during this build.

This task did not publish the privacy/deletion website, change billing, publish the Meta app, create a store release or install the APK on a device. See [authentication release requirements](../../Backend/AUTHENTICATION_LAUNCH.md).
