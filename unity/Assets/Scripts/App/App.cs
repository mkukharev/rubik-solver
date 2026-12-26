using System;
using System.Collections;
using System.IO;
using System.Linq;
using Cubewise.Cube;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Cubewise
{
    /* The app's one object in its one scene: it makes the canvas and shows one page at a time. */
    public sealed class App : MonoBehaviour
    {
        public static App Instance { get; private set; }
        /* a development build with a file called auto in its folder plays itself, right answers only: a quick test of it all */
        public static bool Auto { get; private set; }
        /* With a file called tour there instead, it shows every other page for a moment, one after another. Either way it
           logs each label whose words don't fit where they're put ("tight"): how a new language is checked. */
        public static bool Tour { get; private set; }
        /* keys a page is to press by itself, when a picture of what follows them is wanted (the file called show) */
        public static int Presses;

        RectTransform column, safe;
        CanvasScaler scaler;
        Transform screen;
        Action again;

        static bool WantsNight => Save.Progress.theme == 2 || Save.Progress.theme == 0 && Feel.Night;

        /* Puts on the colours that are wanted now, and shows the same page again in them. */
        public static void Dress()
        {
            Ui.Dress(WantsNight, Save.Progress.sky);
            Instance.Backdrop();
            Instance.again?.Invoke();
        }

        /* the phone may have gone from day to night while the app was away */
        void OnApplicationFocus(bool back)
        {
            if (back && page && !Auto && Save.Progress.theme == 0 && Feel.Night != Ui.Night) Dress();
#if UNITY_ANDROID && !UNITY_EDITOR
            /* the engine sees to the phone's bars again whenever the app comes back */
            if (back) Feel.Bars(Ui.Night, Ui.Top, Ui.Back);
#endif
        }
        Page page;
        Rect lastSafe;
        int lastWide, lastTall;
        float lastButtons;
        /* A development build with a file called shape in its folder, holding a screen's size as 1248x1972, shows the
           pages as that screen would, in the middle of this one: a wide phone, an unfolded one or a tablet, tried on
           whatever is at hand. */
        static Vector2 shape;
        /* the screen the pages are on, in this screen's dots: all of it, but when another's shape is tried */
        public static Rect Shown
        {
            get
            {
                if (shape == Vector2.zero) return new Rect(0, 0, Screen.width, Screen.height);
                float fit = Mathf.Min(Screen.width / shape.x, Screen.height / shape.y);
                return new Rect((Screen.width - shape.x * fit) / 2, (Screen.height - shape.y * fit) / 2, shape.x * fit, shape.y * fit);
            }
        }
        /* about what a fingertip covers, each way from its middle: 4 mm, whatever the size of the screen or the window.
           Another screen's shape is tried as large as that screen is, so there it's a part of the shape. */
        public static float Fingertip => shape == Vector2.zero && Screen.dpi > 0 ? Screen.dpi * 0.16f : (Shown.width + Shown.height) / 2 * 0.035f;

        void Awake()
        {
            Instance = this;
            /* A development build has a panel of the engine's own figures that three fingers tapping twice bring up, over
               the page and in the way of every key, and another that comes up over an error. Neither is for a child's
               hands: what goes wrong is in the log. */
            UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
            Debug.developerConsoleEnabled = false;
            /* as smooth as the screen can show */
            Application.targetFrameRate = Mathf.Clamp(Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value), 60, 120);
            Auto = Debug.isDebugBuild && File.Exists(Path.Combine(Application.persistentDataPath, "auto"));
            Tour = Debug.isDebugBuild && !Auto && File.Exists(Path.Combine(Application.persistentDataPath, "tour"));
            Words.Stretch = Debug.isDebugBuild && File.Exists(Path.Combine(Application.persistentDataPath, "long"));
            string tried = Path.Combine(Application.persistentDataPath, "shape");
            if (Debug.isDebugBuild && File.Exists(tried))
            {
                var sizes = File.ReadAllText(tried).Trim().Split('x');
                if (sizes.Length == 2 && float.TryParse(sizes[0], out float wide) && float.TryParse(sizes[1], out float tall) && wide > 0 && tall > 0) shape = new Vector2(wide, tall);
            }
            Motion.Calm = Feel.Calm;
            Ui.Solid = Feel.Solid;
            Ui.TextSize = Mathf.Clamp(Feel.TextSize, 1, 1.25f);

            var canvas = new GameObject("canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            /* how large everything is follows the window (Fit) */
            scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            new GameObject("events", typeof(EventSystem), typeof(StandaloneInputModule));

            screen = canvas.transform;
            Ui.Dress(WantsNight, Save.Progress.sky);
            Backdrop();
            safe = Ui.Node(canvas.transform, "safe");
            /* a tablet is wider than the pages need: they stay a column in the middle */
            column = Ui.Node(safe, "column");
            column.anchorMin = new Vector2(0.5f, 0); column.anchorMax = new Vector2(0.5f, 1);
            column.sizeDelta = new Vector2(1080, 0);
            Fit();
            Shop.Start();
            Sound.Aloud();
            if (Auto || Tour) { Log(); StartCoroutine(Watch()); }
            /* A development build with a file called show in its folder, holding a page's name (home, look, real, done,
               play, or lesson and its number), opens straight at that page: how the shops' pictures are taken. A number
               after "lesson 3" is how many pink keys the page then presses itself, to show what comes after them. "two"
               first ("two lesson 3") is the 2x2's. */
            string show = Path.Combine(Application.persistentDataPath, "show");
            string[] straight = Debug.isDebugBuild && !Auto && !Tour && File.Exists(show) ? File.ReadAllText(show).Trim().Split(' ') : null;
            if (straight != null && straight[0] == "two") { Save.Take(Course.Two); straight = straight.Skip(1).DefaultIfEmpty("home").ToArray(); }
            /* with no loading page, an iPhone's start screen still has to be told the app has drawn (First.mm) */
            if (Auto || Tour || straight != null) StartCoroutine(Drawn());
            if (Auto) Lesson(Mathf.Max(0, Array.FindIndex(Save.Learning.lessons, record => !record.done)));
            else if (Tour) StartCoroutine(Round());
            else if (straight != null)
                switch (straight[0])
                {
                    case "look": Look(); break;
                    case "real": Real(); break;
                    case "done": Done(); break;
                    case "play": Play(); break;
                    case "lesson" when straight.Length > 1 && int.TryParse(straight[1], out int lesson) && lesson >= 0 && lesson < Save.Course.Total:
                        if (straight.Length > 2) int.TryParse(straight[2], out Presses);
                        Lesson(lesson);
                        break;
                    default: Home(); break;
                }
            /* a phone that's shared: whose turn is it? */
            else StartCoroutine(Loading(() => { if (Save.Family.players.Count > 1) Who(); else Home(); }));
        }

        IEnumerator Drawn()
        {
            Motion.Quick();
            yield return new WaitForEndOfFrame();
            FirstDrawn();
        }

#if UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void CubewiseFirstDrawn();
        static void FirstDrawn() => CubewiseFirstDrawn();
#else
        static void FirstDrawn() { }
#endif

        /* The first second. The phone's own start screen had the cube on the page's colour (Setup.Start); this has the
           same cube at the same place, so nothing jumps, then light comes up behind it and the name under it, and the
           first page arrives. Nothing is waited for. With "reduce motion" nothing fades. */
        IEnumerator Loading(Action then)
        {
            var cover = Ui.Node(screen, "loading");
            var whole = cover.gameObject.AddComponent<CanvasGroup>();
            cover.gameObject.AddComponent<Image>().color = Ui.Top;
            var light = Ui.Node(cover, "light").gameObject.AddComponent<RawImage>();
            light.texture = Resources.Load<Texture2D>(Ui.Night ? "Art/Night" : "Art/Day");
            light.raycastTarget = false;
            var cube = Ui.Node(cover, "cube").gameObject.AddComponent<RawImage>();
            cube.texture = Resources.Load<Texture2D>(Ui.Night ? "Art/CubeNight" : "Art/Cube");
            cube.raycastTarget = false;
            var name = Ui.Label(cover, Words.Say("app.name"), 100, true);
            name.enableAutoSizing = true; name.fontSizeMin = 10; name.fontSizeMax = 400;
            name.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            name.raycastTarget = false;
            /* again in every frame: a tablet may be turned just now */
            void Place()
            {
                /* the square picture covers the screen, whatever its shape, cut about its middle */
                float wide = Shown.width, tall = Shown.height;
                light.uvRect = wide < tall ? new Rect((1 - wide / tall) / 2, 0, wide / tall, 1) : new Rect(0, (1 - tall / wide) / 2, 1, tall / wide);
                /* as wide as 86 hundredths of the screen but never taller than half of it, its middle 44 hundredths down */
                float across = Mathf.Min(wide * 0.86f, tall * 0.5f);
                Vector2 middle = new Vector2(Shown.center.x / Screen.width, (Shown.yMin + tall * 0.56f) / Screen.height), half = new Vector2(across / Screen.width, across / Screen.height) / 2;
                cube.rectTransform.anchorMin = middle - half; cube.rectTransform.anchorMax = middle + half;
                float below = across * 0.44f / Screen.height, room = across * 0.08f / Screen.height;
                name.rectTransform.anchorMin = new Vector2(0, middle.y - below - room); name.rectTransform.anchorMax = new Vector2(1, middle.y - below + room);
            }
            Place();

            const float up = 0.35f, shown = 0.9f, away = 0.35f;
            void Lit(float much) { light.color = new Color(1, 1, 1, much); name.alpha = much; }
            Lit(Motion.Calm ? 1 : 0);
            /* an iPhone keeps its start screen over the app until this has been drawn once (First.mm) */
            Motion.Quick();
            yield return new WaitForEndOfFrame();
            FirstDrawn();
            /* the first frames are slow ones: time is counted in frames that were seen, none longer than a twentieth */
            float since = 0;
            bool Until(float when) { Motion.Quick(); Place(); since += Mathf.Min(Time.unscaledDeltaTime, 0.05f); return since < when; }
            yield return null;
            while (!Motion.Calm && Until(up)) { Lit(Mathf.SmoothStep(0, 1, since / up)); yield return null; }
            Lit(1);
            while (Until(shown)) yield return null;
            then();
            while (!Motion.Calm && Until(shown + away)) { whole.alpha = 1 - Mathf.SmoothStep(0, 1, (since - shown) / away); yield return null; }
            Destroy(cover.gameObject);
            Resources.UnloadUnusedAssets();
        }

        /* another child plays: their progress, and their colours */
        public static void Become(int player)
        {
            Save.Choose(player);
            Ui.Dress(WantsNight, Save.Progress.sky);
            Instance.Backdrop();
            Home();
        }

        static void Log()
        {
            string log = Path.Combine(Application.persistentDataPath, "auto.log");
            File.WriteAllText(log, "");
            Application.logMessageReceived += (message, trace, type) =>
            {
                if (type != LogType.Log || message.StartsWith("[Cubewise]")) File.AppendAllText(log, $"{type} {Time.realtimeSinceStartup:0.0} {message}\n{(type == LogType.Exception ? trace : "")}");
            };
        }

        IEnumerator Round()
        {
            Action Part(int part) => () => Open<GrownPage>(opened => opened.Part = part, null);
            foreach (var show in new Action[] { Home, Look, Part(1), Part(2), Part(3), Part(4), Part(5), Part(6), () => Grown(false), () => Lesson(3), () => Lesson(Save.Course.RealCube), Real, () => Play(), () => Play(true), Done, Who })
            {
                show();
                yield return new WaitForSeconds(1.3f);
            }
            Debug.Log("[Cubewise] tour finished");
        }

        /* Words that are wider or taller than the room they were given, each said once. Looked at when the page has
           been drawn, so a card that's there for a moment is seen too. */
        IEnumerator Watch()
        {
            var said = new System.Collections.Generic.HashSet<string>();
            var drawn = new WaitForEndOfFrame();
            while (true)
            {
                yield return drawn;
                foreach (var label in column.GetComponentsInChildren<TMPro.TextMeshProUGUI>())
                {
                    if (string.IsNullOrEmpty(label.text) || said.Contains(label.text)) continue;
                    Vector2 room = label.rectTransform.rect.size, needs = label.textBounds.size;
                    if (needs.x <= room.x + 4 && needs.y <= room.y + 4) continue;
                    said.Add(label.text);
                    Debug.Log($"[Cubewise] tight {(page ? page.GetType().Name : "")} {needs.x:0}x{needs.y:0} in {room.x:0}x{room.y:0}: {label.text}");
                }
            }
        }

        void Update()
        {
            /* a finger is down; and the self-play and the tour look at each page as it's drawn */
            if (Input.touchCount > 0 || Input.GetMouseButton(0) || Auto || Tour) Motion.Quick();
            else Motion.Rest();
            /* a window being pulled is drawn at every size it has on the way */
            if (Screen.safeArea != lastSafe || Screen.width != lastWide || Screen.height != lastTall || Feel.Buttons != lastButtons) { Motion.Quick(); Fit(); }
            Shop.Look();
            if (Input.GetKeyDown(KeyCode.Escape) && page) page.Back();
            /* the light behind drifts, slowly enough not to be watched */
            for (int index = 0; index < glows.Length && !Motion.Calm && Motion.Seen; index++)
                glows[index].anchoredPosition = glowHomes[index] + new Vector2(Mathf.Sin(Time.time * 0.11f + index * 2.1f), Mathf.Cos(Time.time * 0.07f + index * 1.3f)) * 90;
        }

        RectTransform[] glows = new RectTransform[0];
        Vector2[] glowHomes;

        RawImage sky;

        /* What's behind every page: one colour at the top running into another, and soft light in it here and there. It
           goes under the clock and the home bar too, edge to edge. */
        void Backdrop()
        {
            if (sky) { Destroy(sky.texture); Destroy(sky.gameObject); }
            sky = Ui.Node(screen, "back").gameObject.AddComponent<RawImage>();
            sky.transform.SetAsFirstSibling();
            sky.texture = Shapes.Sky(Ui.Top, Ui.Back);
            sky.raycastTarget = false;
            var lights = new[] { (Ui.Hex("9be4dc"), 0.15f, 0.2f, 1500f, 0.5f), (Ui.Hex("ffd9a8"), 0.9f, 0.72f, 1300f, 0.45f), (Ui.Hex("c9d2ff"), 0.85f, 0.12f, 1100f, 0.4f) };
            glows = new RectTransform[lights.Length]; glowHomes = new Vector2[lights.Length];
            for (int index = 0; index < lights.Length; index++)
            {
                var (colour, x, y, size, much) = lights[index];
                glows[index] = Ui.Picture(sky.transform, "light", Shapes.Soft, colour.Faded(Ui.Night ? much * 0.09f : much)).rectTransform.Pin(x, y, size, size);
                glowHomes[index] = glows[index].anchoredPosition;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            Feel.Bars(Ui.Night, Ui.Top, Ui.Back);
#endif
        }

        /* Fits the pages to the window, now and whenever it changes: a tablet is turned, and its window (or a Mac's) is
           pulled to any shape. A page needs 1080 across and 1920 down, with never less than 1840 of that clear of the
           clock, the home bar and the window's own buttons: everything is made as large as leaves it that. The page is
           the same one at another size, so nothing a child was in the middle of is lost. */
        void Fit()
        {
            lastSafe = Screen.safeArea; lastWide = Screen.width; lastTall = Screen.height; lastButtons = Feel.Buttons;
            var area = shape == Vector2.zero ? lastSafe : Shown;
            if (shape == Vector2.zero) area.yMax = Mathf.Min(area.yMax, Screen.height - lastButtons);
            scaler.scaleFactor = Mathf.Max(0.1f, Mathf.Min(Mathf.Min(Shown.width, area.width) / 1080, Shown.height / 1920, area.height / 1840));
            safe.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
            safe.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
            safe.offsetMin = safe.offsetMax = Vector2.zero;
        }

        public static void Home() => Instance.Open<HomePage>(null, Home);
        public static void Lesson(int lesson, bool warmUp = false) => Instance.Open<LessonPage>(opened => { opened.Lesson = lesson; opened.WarmUp = warmUp; }, () => Lesson(lesson, warmUp));
        /* proud: from the certificate, which is then where "back" leads */
        public static void Play(bool timed = false, bool proud = false) => Instance.Open<PlayPage>(opened => { opened.Timed = timed; opened.Proud = proud; }, () => Play(timed, proud));
        public static void Who() => Instance.Open<WhoPage>(null, Who);
        public static void Real() => Instance.Open<RealPage>(null, Real);
        public static void Grown(bool unlock) => Instance.Open<GrownPage>(opened => opened.Unlock = unlock, () => Grown(unlock));
        /* the phone is about to ask whether a picture may go with its photos: a grown-up's to answer */
        public static void Photos() => Instance.Open<GrownPage>(opened => opened.Photos = true, Photos);
        public static void Look() => Instance.Open<LookPage>(null, Look);
        public static void Done() => Instance.Open<DonePage>(null, Done);
        /* a grown-up has said so (Photos): the certificate again, and its picture is kept */
        public static void Kept() => Instance.Open<DonePage>(opened => opened.Keeps = true, Done);

        void Open<T>(Action<T> ready, Action same) where T : Page
        {
            again = same;
            Speak.Stop();
            if (page) { page.gameObject.SetActive(false); Destroy(page.gameObject); }
            var opened = Ui.Node(column, typeof(T).Name).gameObject.AddComponent<T>();
            page = opened;
            /* Android's own "back" goes a step back, as the arrow does, and leaves the app from the home page */
            Input.backButtonLeavesApp = opened is HomePage;
            ready?.Invoke(opened);
            opened.Build();
            if (Auto) return;
            /* a page comes up into place; with motion reduced it only fades in */
            var group = opened.gameObject.AddComponent<CanvasGroup>();
            var rect = (RectTransform)opened.transform;
            Motion.Spring(opened, 0.22f, 0, part => group.alpha = Mathf.Clamp01(part));
            if (!Motion.Calm) Motion.Spring(opened, 0.45f, 0.18f, part => rect.anchoredPosition = new Vector2(0, -70 * (1 - part)));
        }
    }

    public abstract class Page : MonoBehaviour
    {
        protected RectTransform Root => (RectTransform)transform;
        public abstract void Build();

        /* The arrow at the top. It goes one step back, to what was there before, never further (Maxim, 23 Dec 2026): a
           page that shows one thing after another says where that is as it goes. It's the only way back there is, so two
           never lead to different places. */
        protected Action Up;
        public void Back() => Up?.Invoke();

        /* Everything the page was doing stops, and what was still on its way in is in its place. */
        protected virtual void Settle()
        {
            StopAllCoroutines();
            var group = GetComponent<CanvasGroup>();
            if (group) group.alpha = 1;
            Root.anchoredPosition = Vector2.zero;
        }

        protected TMPro.TextMeshProUGUI TopBar(string title, Action back)
        {
            Up = back;
            var button = Ui.Round(Root, Shapes.Back, Back);
            button.GetComponent<RectTransform>().Pin(0, 1, 124, 124, 40, -18);
            var label = Ui.Label(Root, title, 54, true);
            label.rectTransform.Strip(18, 124, true, 184);
            label.enableAutoSizing = true; label.fontSizeMin = 36; label.fontSizeMax = 54;
            return label;
        }

        /* Paper in the cube's colours, thrown up and falling: a handful from the cube for a go well done, the whole page
           for a lesson finished. Never pink: that's for what to do. With motion reduced, only the sound and the tap. */
        protected void Confetti(bool whole = false) => StartCoroutine(Throw(whole));
        IEnumerator Throw(bool whole)
        {
            Sound.Play(whole ? Sound.Kind.Won : Sound.Kind.Right);
            Feel.Play(Feel.Kind.Won);
            if (Motion.Calm || App.Auto) yield break;
            var holder = Ui.Node(Root, "confetti");
            int count = whole ? 90 : 26;
            var bits = new RectTransform[count]; var speed = new Vector2[count]; var spin = new float[count]; var flip = new float[count];
            for (int index = 0; index < count; index++)
            {
                bool strip = index % 3 > 0;
                var bit = Ui.Picture(holder, "bit", index % 3 == 2 ? Shapes.Disc : Shapes.Round, CubeView.Palette[index % 6]);
                bits[index] = bit.rectTransform.Pin(0.5f, whole ? 0.42f : 0.5f, strip ? 22 : 30, strip ? 40 : 30, UnityEngine.Random.Range(-60f, 60f), 0);
                bit.pixelsPerUnitMultiplier = 6;
                float angle = UnityEngine.Random.Range(-1f, 1f) * (whole ? 0.75f : 1.3f), fast = whole ? UnityEngine.Random.Range(1100f, 2700f) : UnityEngine.Random.Range(500f, 1300f);
                speed[index] = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * fast;
                spin[index] = UnityEngine.Random.Range(-500f, 500f);
                flip[index] = UnityEngine.Random.Range(4f, 11f);
            }
            var group = holder.gameObject.AddComponent<CanvasGroup>();
            float lasts = whole ? 2.4f : 1.3f;
            for (float time = 0; time < lasts; time += Time.deltaTime)
            {
                for (int index = 0; index < count; index++)
                {
                    /* paper is slowed by the air, and turns over as it falls */
                    speed[index] *= Mathf.Exp(-Time.deltaTime * 1.1f);
                    speed[index].y -= 2300 * Time.deltaTime;
                    bits[index].anchoredPosition += speed[index] * Time.deltaTime;
                    bits[index].Rotate(0, 0, spin[index] * Time.deltaTime);
                    bits[index].localScale = new Vector3(1, Mathf.Cos(time * flip[index]), 1);
                }
                group.alpha = Mathf.Clamp01((lasts - time) * 3);
                Motion.Quick();
                yield return null;
            }
            Destroy(holder.gameObject);
        }
    }
}
