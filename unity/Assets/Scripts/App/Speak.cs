using System.Collections;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Cubewise
{
    /* Reads a line out loud in the phone's own voice, for a child who reads slowly: nothing is recorded, nothing is sent,
       and it works with no network. Asked for with the loudspeaker on a line, or for every line with "Read to me". */
    public static class Speak
    {
        /* as it's said, not as it's written: no marks for colour and weight, and R' is "R back" (but not the L' of L'angolo) */
        static string Plain(string text) => Regex.Replace(Regex.Replace(text ?? "", "<[^>]+>", ""), "(?<![A-Za-z])([URFDLB])'(?!\\p{L})", match => Words.Say("voice.back", match.Groups[1].Value)).Trim();
        /* the voice for the language the lines are in, as the text file names it: en-GB */
        static string Voice => Words.Say("voice");

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void CubewiseSpeak(string text, string language);

        public static void Say(string text) { if (!App.Auto) CubewiseSpeak(Plain(text), Voice); }
        public static void Stop() => CubewiseSpeak("", "");
#elif UNITY_ANDROID && !UNITY_EDITOR
        sealed class Ready : AndroidJavaProxy
        {
            public volatile int State;
            public Ready() : base("android.speech.tts.TextToSpeech$OnInitListener") { }
            /* 0 is the phone's word for "it works" */
            public void onInit(int status) { State = status == 0 ? 1 : 2; }
        }

        static AndroidJavaObject voice;
        static Ready ready;
        static string waiting;

        public static void Say(string text)
        {
            if (App.Auto) return;
            try
            {
                if (voice == null)
                {
                    ready = new Ready();
                    using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                        voice = new AndroidJavaObject("android.speech.tts.TextToSpeech", activity, ready);
                }
                waiting = Plain(text);
                if (ready.State == 1) Out(); else if (ready.State == 0) App.Instance.StartCoroutine(Later());
            }
            catch (System.Exception error) { Debug.LogWarning("[Cubewise] no voice: " + error.Message); }
        }

        /* the voice takes a moment to wake the first time */
        static IEnumerator Later()
        {
            for (float waited = 0; ready.State == 0 && waited < 5; waited += Time.unscaledDeltaTime) yield return null;
            if (ready.State == 1) Out();
        }

        static void Out()
        {
            try
            {
                var named = Voice.Split('-');
                using (var language = new AndroidJavaObject("java.util.Locale", named[0], named.Length > 1 ? named[1] : "")) voice.Call<int>("setLanguage", language);
                voice.Call<int>("setSpeechRate", 0.9f);
                /* 0: instead of whatever it was saying */
                using (var nothing = new AndroidJavaObject("java.util.HashMap")) voice.Call<int>("speak", waiting, 0, nothing);
            }
            catch (System.Exception error) { Debug.LogWarning("[Cubewise] no voice: " + error.Message); }
        }

        public static void Stop()
        {
            waiting = "";
            try { if (voice != null && ready.State == 1) voice.Call<int>("stop"); } catch (System.Exception) { }
        }
#else
        public static void Say(string text) { }
        public static void Stop() { }
#endif
    }
}
