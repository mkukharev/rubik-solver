using System.Collections.Generic;
using UnityEngine;

namespace Cubewise
{
    /* The app's few sounds: files in Resources/Sounds, all made by art/sound/sounds.py. A kind with more than one (turn_0,
       turn_1...) plays one at random, never the same twice running. */
    public static class Sound
    {
        public enum Kind { Tap, Turn, Right, Wrong, Won }
        static readonly Dictionary<Kind, List<AudioClip>> clips = new Dictionary<Kind, List<AudioClip>>();
        static readonly Dictionary<Kind, int> last = new Dictionary<Kind, int>();
        static AudioSource source;

        /* an iPhone in Silent Mode plays them too, and the voice (Aloud.mm). The app's own switch still turns the sounds off */
#if UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void CubewiseAloud();
        public static void Aloud() => CubewiseAloud();
#else
        public static void Aloud() { }
#endif

        public static void Play(Kind kind)
        {
            if (Save.Progress.quiet) return;
            if (!source)
            {
                var speaker = new GameObject("sound", typeof(AudioSource));
                Object.DontDestroyOnLoad(speaker);
                source = speaker.GetComponent<AudioSource>();
                Load();
            }
            if (!clips.TryGetValue(kind, out var all)) return;
            int which = 0;
            if (all.Count > 1)
            {
                which = last.TryGetValue(kind, out int was) ? (was + Random.Range(1, all.Count)) % all.Count : Random.Range(0, all.Count);
                last[kind] = which;
            }
            source.pitch = kind == Kind.Turn ? Random.Range(0.97f, 1.03f) : 1;
            source.PlayOneShot(all[which]);
        }

        static void Load()
        {
            clips.Clear();
            foreach (var clip in Resources.LoadAll<AudioClip>("Sounds"))
            {
                if (!System.Enum.TryParse(clip.name.Split('_')[0], true, out Kind kind)) continue;
                if (!clips.TryGetValue(kind, out var all)) clips[kind] = all = new List<AudioClip>();
                all.Add(clip);
            }
        }
    }
}
