using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Cubewise
{
    /* Puts a picture with the phone's photos, where the family can find it, show it and print it. It goes nowhere else:
       the phone asks first, and adding is all the app may do there. */
    public static class Keep
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void CubewiseKeepPicture(byte[] png, int length);
        [DllImport("__Internal")] static extern int CubewiseKept();
        [DllImport("__Internal")] static extern int CubewiseKeepAsks();

        /* whether the phone would ask its owner now: only the first time, and never again whatever they said */
        public static bool Asks => CubewiseKeepAsks() == 1;

        public static IEnumerator Picture(byte[] png, Action<bool> done)
        {
            CubewiseKeepPicture(png, png.Length);
            /* the phone may be asking whether it's allowed: as long as that takes */
            for (float waited = 0; CubewiseKept() == 0 && waited < 120; waited += Time.unscaledDeltaTime) yield return null;
            done(CubewiseKept() == 1);
        }
#elif UNITY_ANDROID && !UNITY_EDITOR
        /* it lets an app add a picture of its own without asking anyone */
        public static bool Asks => false;

        public static IEnumerator Picture(byte[] png, Action<bool> done)
        {
            bool worked = false;
            try
            {
                /* older phones want leave to write anywhere at all, which the app doesn't ask for */
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                    if (version.GetStatic<int>("SDK_INT") < 29) throw new NotSupportedException("this phone's photos can't be added to");
                var signed = new sbyte[png.Length];
                Buffer.BlockCopy(png, 0, signed, 0, png.Length);
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
                using (var values = new AndroidJavaObject("android.content.ContentValues"))
                using (var pictures = new AndroidJavaClass("android.provider.MediaStore$Images$Media"))
                {
                    values.Call("put", "_display_name", "cube-certificate.png");
                    values.Call("put", "mime_type", "image/png");
                    values.Call("put", "relative_path", "Pictures/" + Application.productName);
                    using (var place = resolver.Call<AndroidJavaObject>("insert", pictures.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI"), values))
                    using (var stream = resolver.Call<AndroidJavaObject>("openOutputStream", place))
                    {
                        stream.Call("write", signed);
                        stream.Call("close");
                    }
                }
                worked = true;
            }
            catch (Exception error) { Debug.LogWarning("[Cubewise] the picture can't be kept: " + error.Message); }
            done(worked);
            yield break;
        }
#else
        public static bool Asks => false;
        public static IEnumerator Picture(byte[] png, Action<bool> done) { done(false); yield break; }
#endif
    }
}
