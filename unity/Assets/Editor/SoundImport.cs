using UnityEditor;
using UnityEngine;

namespace Cubewise.EditorTools
{
    /* Import settings for what art/sound/sounds.py makes (Resources/Sounds): mono, and ready in memory, so that a sound
       comes with the finger and not after it. */
    public class SoundImport : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Sounds/")) return;
            var importer = (AudioImporter)assetImporter;
            importer.forceToMono = true;
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
            settings.preloadAudioData = true;
            importer.defaultSampleSettings = settings;
        }
    }
}
