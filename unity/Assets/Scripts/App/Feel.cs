using System.Runtime.InteropServices;
using UnityEngine;

namespace Cubewise
{
    /* What a finger feels: a short, crisp tap when something it did lands, the same moment it's seen and heard. A side
       clicks home, a button gives. A mistake is never felt: nobody is told off. The phone's own switch turns it all off. */
    public static class Feel
    {
        public enum Kind { Tap, Press, Click, Pick, Won }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void CubewiseFeel(int kind);
        [DllImport("__Internal")] static extern bool CubewiseCalm();
        [DllImport("__Internal")] static extern bool CubewiseSolid();
        [DllImport("__Internal")] static extern float CubewiseTextSize();
        [DllImport("__Internal")] static extern bool CubewiseNight();
        [DllImport("__Internal")] static extern float CubewiseWindowButtons();

        public static void Play(Kind kind) { if (!App.Auto && !Save.Progress.still) CubewiseFeel((int)kind); }
        public static bool Night => CubewiseNight();
        public static bool Calm => CubewiseCalm();
        public static bool Solid => CubewiseSolid();
        public static float TextSize => CubewiseTextSize();
        /* how far down a tablet window's own buttons reach, in the screen's dots; 0 where it has none */
        public static float Buttons => CubewiseWindowButtons();
#elif UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject view;

        /* the phone's own named taps: they need no permission and keep to its owner's settings */
        public static void Play(Kind kind)
        {
            if (App.Auto || Save.Progress.still) return;
            try
            {
                if (view == null)
                    using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    using (var window = activity.Call<AndroidJavaObject>("getWindow"))
                        view = window.Call<AndroidJavaObject>("getDecorView");
                /* a key's tap, a long press, a clock's tick, a confirmation */
                int named = kind == Kind.Tap ? 3 : kind == Kind.Press ? 0 : kind == Kind.Won ? 16 : 4;
                view.Call<bool>("performHapticFeedback", named);
            }
            catch (System.Exception error) { Debug.LogWarning("[Cubewise] no tap to feel: " + error.Message); }
        }

        static float Setting(string name, float otherwise)
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
                using (var settings = new AndroidJavaClass(name == "font_scale" ? "android.provider.Settings$System" : "android.provider.Settings$Global"))
                    return settings.CallStatic<float>("getFloat", resolver, name, otherwise);
            }
            catch (System.Exception) { return otherwise; }
        }

        public static bool Calm => Setting("animator_duration_scale", 1) == 0;
        public static bool Night
        {
            get
            {
                try
                {
                    using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    using (var resources = activity.Call<AndroidJavaObject>("getResources"))
                    using (var setting = resources.Call<AndroidJavaObject>("getConfiguration"))
                        /* the part of the setting that says night, and what it is when it's on */
                        return (setting.Get<int>("uiMode") & 48) == 32;
                }
                catch (System.Exception) { return false; }
            }
        }
        /* a colour as Android writes it */
        static int Number(Color32 colour) => unchecked((int)0xff000000) | colour.r << 16 | colour.g << 8 | colour.b;

        /* the phone's clock and its own bar, written to be read on the page (Bars.java) */
        public static void Bars(bool night, Color top, Color bottom)
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var bars = new AndroidJavaClass("cubewise.Bars")) bars.CallStatic("dress", activity, night, Number(top), Number(bottom));
            }
            catch (System.Exception error) { Debug.LogWarning("[Cubewise] the phone's bars stay as they are: " + error.Message); }
        }

        public static bool Solid => false;
        public static float TextSize => Setting("font_scale", 1);
        public static float Buttons => 0;
#else
        public static void Play(Kind kind) { }
        public static bool Night => false;
        public static bool Calm => false;
        public static bool Solid => false;
        public static float TextSize => 1;
        public static float Buttons => 0;
#endif
    }
}
