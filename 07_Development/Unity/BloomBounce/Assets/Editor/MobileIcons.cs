using System;
using System.IO;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

namespace BloomBounce.Editor
{
    // Editor-only branding: installed launchers use these assets, independent of game sprites.
    public sealed class MobileIcons : IPostGenerateGradleAndroidProject
    {
        const string Folder = "Assets/Branding/";
        public int callbackOrder => 100;

        public static void Apply()
        {
            var flat = Load("BloomBounce-icon.png");
            var background = Load("BloomBounce-background.png");
            var foreground = Load("BloomBounce-foreground.png");
            Load("BloomBounce-monochrome.png");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { flat }, IconKind.Any);
            Assign(AndroidPlatformIconKind.Adaptive, background, foreground);
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
                if (!kind.Equals(AndroidPlatformIconKind.Adaptive)) Assign(kind, flat);
        }

        static void Assign(PlatformIconKind kind, params Texture2D[] textures)
        {
            var slots = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            if (slots.Length == 0) throw new InvalidOperationException("Android icon slots unavailable: " + kind);
            foreach (var slot in slots) slot.SetTextures(textures);
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, slots);
        }

        static Texture2D Load(string name)
        {
            string path = Folder + name;
            if (!File.Exists(path)) throw new FileNotFoundException("Missing Bloom Bounce app icon. Run Tools/export-app-icons.cjs.", path);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("App icon is not a texture: " + path);
            if (importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed ||
                importer.maxTextureSize != 1024 || importer.npotScale != TextureImporterNPOTScale.None ||
                !importer.alphaIsTransparency || importer.wrapMode != TextureWrapMode.Clamp)
            {
                importer.textureType = TextureImporterType.Default;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 1024;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null || texture.width != 1024 || texture.height != 1024)
                throw new InvalidOperationException("App icon must import at 1024 x 1024: " + path);
            return texture;
        }

        public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
        {
            // Unity 6000.3 exposes two adaptive layers; supply the Android 13 themed layer here.
            var res = Path.GetFullPath(Path.Combine(unityLibraryPath, "../launcher/src/main/res"));
            var drawable = Path.Combine(res, "drawable-nodpi");
            Directory.CreateDirectory(drawable);
            File.Copy(Folder + "BloomBounce-monochrome.png", Path.Combine(drawable, "bloombounce_monochrome.png"), true);
            XNamespace android = "http://schemas.android.com/apk/res/android";
            int updated = 0;
            foreach (var file in Directory.GetFiles(res, "*.xml", SearchOption.AllDirectories))
            {
                var document = XDocument.Load(file);
                if (document.Root == null || document.Root.Name.LocalName != "adaptive-icon") continue;
                var monochrome = document.Root.Element("monochrome");
                if (monochrome == null) { monochrome = new XElement("monochrome"); document.Root.Add(monochrome); }
                monochrome.SetAttributeValue(android + "drawable", "@drawable/bloombounce_monochrome");
                document.Save(file);
                updated++;
            }
            if (updated == 0) throw new InvalidOperationException("Android adaptive launcher resources were not generated.");
            MobileLaunchTheme.Configure(unityLibraryPath);
            TimeOfDayIcons.ConfigureAndroid(unityLibraryPath);
            CloudSetup.ConfigureAndroid(unityLibraryPath);
            Debug.Log("Bloom Bounce branding applied to " + updated + " adaptive launcher resources.");
        }
    }
}
