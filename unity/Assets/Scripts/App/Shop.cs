using System;
using System.Collections;
using System.Linq;
using System.Runtime.InteropServices;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* One purchase a course, each opening that course's lessons for good, for every child on the device: Apple's shop on
       an iPhone (Shop.swift), Google Play on Android (Shop.java). What the shop's account has bought is found again at
       every start, so a new phone or the app put on again opens by itself. The shop checks its own purchases on the
       phone: nothing goes anywhere of ours. A development build whose shop has nothing to sell (a simulator, a phone with
       no test account) opens a course for free, and says "(test)" on the key. */
    public static class Shop
    {
        public enum Answer { Bought, NotBought, Failed, Waiting, Nothing, Unanswered }

        /* as the shops know them: App Store Connect and Google Play have products with these names */
        static readonly string[] names = { "three", "two" };
        public static string Id(Course course) => "nz.co.redium.daisycube." + names[course.Number];

        /* the shop's numbers (Shop.swift, Shop.java): how the last purchase or restore came out */
        const int Asking = 1, Done = 2, Declined = 3, Pending = 5;
        /* the shop is being asked, or its own sheet is up. It can be many seconds before that sheet comes, so the page says
           so (GrownPage.Offer), or a grown-up presses again and again and thinks it's broken. */
        public static bool Busy { get; private set; }
        /* what was asked last, and how it came out */
        public static Course Asked { get; private set; }
        public static Answer Last { get; private set; }
        static int seen = -1;
        static float looked;

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void CubewiseShopAsk(string ids);
        [DllImport("__Internal")] static extern string CubewiseShopPrice(string id);
        [DllImport("__Internal")] [return: MarshalAs(UnmanagedType.U1)] static extern bool CubewiseShopOwned(string id);
        [DllImport("__Internal")] static extern void CubewiseShopBuy(string id);
        [DllImport("__Internal")] static extern void CubewiseShopRestore(string id);
        [DllImport("__Internal")] static extern string CubewiseShopTrouble();
        [DllImport("__Internal")] static extern int CubewiseShopState();
        [DllImport("__Internal")] static extern int CubewiseShopChanged();

        static void Ask(string ids) => CubewiseShopAsk(ids);
        static string PriceOf(string id) => CubewiseShopPrice(id) ?? "";
        static bool Owned(string id) => CubewiseShopOwned(id);
        static void Purchase(string id) => CubewiseShopBuy(id);
        static void Find(string id) => CubewiseShopRestore(id);
        public static string Trouble => CubewiseShopTrouble() ?? "";
        static int State => CubewiseShopState();
        static int Changed => CubewiseShopChanged();
#elif UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaClass java;
        static AndroidJavaClass Java => java ?? (java = new AndroidJavaClass("cubewise.Shop"));
        static AndroidJavaObject Activity()
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) return player.GetStatic<AndroidJavaObject>("currentActivity");
        }

        static void Ask(string ids) { using (var activity = Activity()) Java.CallStatic("ask", activity, ids); }
        static string PriceOf(string id) => Java.CallStatic<string>("price", id) ?? "";
        static bool Owned(string id) => Java.CallStatic<bool>("owned", id);
        static void Purchase(string id) { using (var activity = Activity()) Java.CallStatic("buy", activity, id); }
        static void Find(string id) => Java.CallStatic("restore");
        public static string Trouble => "";
        static int State => Java.CallStatic<int>("state");
        static int Changed => Java.CallStatic<int>("changed");
#else
        static void Ask(string ids) { }
        static string PriceOf(string id) => "";
        static bool Owned(string id) => false;
        static void Purchase(string id) { }
        static void Find(string id) { }
        public static string Trouble => "";
        static int State => 4;
        static int Changed => 0;
#endif

        /* The prices, and what was bought before: at the start, and again whenever the page that sells is shown, as the
           account may be another one by then, or there was no network at the start. The app playing itself leaves the
           shop alone. */
        public static void Start()
        {
            if (App.Auto) return;
            try { Ask(string.Join(",", Course.All.Select(Id))); }
            catch (Exception error) { Debug.LogWarning("[Cubewise] the shop can't be asked: " + error.Message); }
        }

        /* now and then while the app is open: a purchase approved later, or made on another device, opens by itself */
        public static void Look()
        {
            if (App.Auto || Time.unscaledTime < looked + 1) return;
            looked = Time.unscaledTime;
            int changed = Changed;
            if (changed == seen) return;
            seen = changed;
            OpenOwned();
        }

        static void OpenOwned()
        {
            foreach (var course in Course.All) if (Owned(Id(course))) Open(course);
        }

        static void Open(Course course)
        {
            if (Save.Progress.Of(course).unlocked) return;
            Save.Progress.Of(course).unlocked = true;
            Save.Write();
        }

        /* the shop has nothing to sell, in a build made for trying the app */
        static bool Pretend(Course course) => Debug.isDebugBuild && PriceOf(Id(course)).Length == 0;

        /* in the grown-up's own money, as the shop writes it; nothing until the shop has said */
        public static string Price(Course course) => Pretend(course) ? "(test)" : PriceOf(Id(course));

        public static void Buy(Course course)
        {
            if (Busy) return;
            Asked = course;
            if (Pretend(course)) { Open(course); Last = Answer.Bought; return; }
            Busy = true;
            Purchase(Id(course));
            App.Instance.StartCoroutine(Wait(course, Answer.Failed, Answer.Failed));
        }

        /* "I bought it before": the shop looks again for what its account bought, and may ask the grown-up to sign in */
        public static void Restore(Course course)
        {
            if (Busy) return;
            Asked = course;
            if (Pretend(course)) { Last = Save.Progress.Of(course).unlocked ? Answer.Bought : Answer.Nothing; return; }
            Busy = true;
            Find(Id(course));
            App.Instance.StartCoroutine(Wait(course, Answer.Nothing, Answer.Unanswered));
        }

        /* the shop's own sheet stays up as long as the grown-up takes */
        static IEnumerator Wait(Course course, Answer none, Answer wrong)
        {
            while (State == Asking) yield return null;
            int state = State;
            OpenOwned();
            Last = Save.Progress.Of(course).unlocked ? Answer.Bought : state == Done ? none : state == Declined ? Answer.NotBought
                : state == Pending ? Answer.Waiting : wrong;
            Busy = false;
        }
    }
}
