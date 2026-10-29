# Bloom Bounce app icon

The app icon uses Pip with a pink bloom on a mint garden background. Pip is the original approved game vector copied from 02_Playable_Preview/Validation_12/art/pip.svg, preserving the in-game face and silhouette. The flower, backdrop, and monochrome mask are vector compositions in Tools/export-app-icons.cjs. No new image-generation model was used.

Run node Tools/export-app-icons.cjs to regenerate the four 1024px PNGs in Assets/Branding and the mask preview in Logs/AppIcon. The exporter uses the same configurable Playwright/Chromium paths as Tools/export-art.cjs. Source SVGs are saved beside this README.

Assets/Editor/MobileIcons.cs applies the default icon plus every Android adaptive, round, and legacy slot during MobileBuild.Prepare. Adaptive layers keep the important character and bloom within Android’s safe area. A Gradle postprocessor supplies the separate monochrome layer for supported themed launchers, because this Unity version exposes only background and foreground slots.

Version 0.1.1 / Android version code 2 includes the new icon. Package ID and local debug signing certificate match 0.1.0 for in-place updates. The actual packaged PNGs and adaptive-icon XML were inspected; signature and manifest checks passed. Physical launcher testing remains to be done on the phone.

References: https://developer.android.com/develop/ui/compose/system/icon_design_adaptive and https://docs.unity.com/en-us/engine/6000.0/script-reference/unityeditor/playersettings/setplatformicons
