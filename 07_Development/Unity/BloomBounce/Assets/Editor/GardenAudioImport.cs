using UnityEditor;
using UnityEngine;

namespace BloomBounce.Editor
{
    public sealed class GardenAudioImport : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Audio/")) return;
            bool music = assetPath.EndsWith("garden-music.wav");
            var importer = (AudioImporter)assetImporter;
            // Effects are already mono. Unity's mono conversion normalizes their
            // peaks, which would undo the quieter levels prepared by our audio tool.
            importer.forceToMono = false;
            importer.loadInBackground = music;
            var settings = importer.defaultSampleSettings;
            settings.loadType = music ? UnityEngine.AudioClipLoadType.Streaming : UnityEngine.AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
            settings.preloadAudioData = !music;
            settings.quality = .65f;
            settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
            importer.defaultSampleSettings = settings;
        }
    }
}
