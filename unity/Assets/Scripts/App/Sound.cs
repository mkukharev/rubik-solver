using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cubewise
{
    /* The app's few sounds, made here from plain tones and a little noise. */
    public static class Sound
    {
        public enum Kind { Tap, Turn, Right, Wrong, Won }
        const int Rate = 44100;
        static readonly Dictionary<Kind, AudioClip> clips = new Dictionary<Kind, AudioClip>();
        static AudioSource source;

        public static void Play(Kind kind)
        {
            if (Save.Progress.quiet) return;
            if (!source)
            {
                var speaker = new GameObject("sound", typeof(AudioSource));
                UnityEngine.Object.DontDestroyOnLoad(speaker);
                source = speaker.GetComponent<AudioSource>();
            }
            if (!clips.TryGetValue(kind, out var clip)) clips[kind] = clip = Make(kind);
            source.pitch = kind == Kind.Turn ? UnityEngine.Random.Range(0.92f, 1.08f) : 1;
            source.PlayOneShot(clip);
        }

        /* All from one family: soft wooden notes of one five-note scale (C D E G A), so nothing jars and everything sounds
           like the same toy. Going up means good; "not that one" is two low notes going gently down, never a buzzer. */
        static AudioClip Make(Kind kind)
        {
            switch (kind)
            {
                case Kind.Tap: return Clip(0.09f, time => Note(time, 784, 55) * 0.2f);
                case Kind.Turn:
                {
                    /* plastic sliding, then the clack as it stops: a low knock under a short bright tick */
                    var random = new System.Random(1);
                    float last = 0;
                    return Clip(0.2f, time =>
                    {
                        last += ((float)random.NextDouble() * 2 - 1 - last) * 0.3f;
                        float slide = last * 0.16f * Mathf.Sin(Mathf.Clamp01(time / 0.12f) * Mathf.PI), stop = time - 0.11f;
                        return slide + (stop > 0 ? Mathf.Sin(2 * Mathf.PI * 190 * stop) * Mathf.Exp(-stop * 70) * 0.4f + Note(stop, 1320, 150) * 0.16f + last * 0.4f * Mathf.Exp(-stop * 170) : 0);
                    });
                }
                case Kind.Right: return Notes(0.1f, 0.2f, 659, 880);
                case Kind.Wrong: return Notes(0.13f, 0.16f, 330, 262);
                default: return Notes(0.1f, 0.2f, 523, 659, 784, 1047, 880, 1319);
            }
        }

        /* a note struck on wood: it starts at once and dies away, its high ring going first */
        static float Note(float time, float pitch, float fade) =>
            (Mathf.Sin(2 * Mathf.PI * pitch * time) + 0.22f * Mathf.Sin(8 * Mathf.PI * pitch * time) * Mathf.Exp(-time * fade * 2.5f)) * Mathf.Exp(-time * fade) * Mathf.Clamp01(time * 600);

        static AudioClip Notes(float apart, float loud, params float[] pitches) => Clip(apart * pitches.Length + 0.45f, time =>
        {
            float sum = 0;
            for (int note = 0; note < pitches.Length; note++) if (time > note * apart) sum += Note(time - note * apart, pitches[note], 8) * loud;
            return sum;
        });

        static AudioClip Clip(float seconds, Func<float, float> wave)
        {
            var samples = new float[(int)(seconds * Rate)];
            for (int index = 0; index < samples.Length; index++) samples[index] = wave(index / (float)Rate) * Mathf.Clamp01((samples.Length - index) / 400f);
            var clip = AudioClip.Create("sound", samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
