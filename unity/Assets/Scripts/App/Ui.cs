using System;
using Cubewise.Cube;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Cubewise
{
    /* The pieces every screen is built from. By day, a warm off-white running into a pale colour behind and dark ink for
       words; by night, deep blue behind and pale words. Either way the cube's own six colours stand out, and pink, which
       no cube has, always and only means "this is what to do". What's read lies on cards with a soft shadow; what's
       pressed is a key with an edge it sinks onto; what floats over the page to get about (back, the grown-ups' corner)
       is a round of frosted glass. Sizes are for a screen 1080 wide. */
    public static class Ui
    {
        /* the same day and night */
        public static readonly Color Pink = Hex("e0176f"), PinkDark = Hex("a30d50"), Good = Hex("078560"), GoodDark = Hex("055f45"), Dark = Hex("11293b"), Gold = Hex("f5b400");
        /* these change with Dress: what's behind (top and bottom), words, cards, plain keys, what's shut, shadows, what's not
           there yet, glass, and pink and green for words on a card */
        public static Color Top, Back, Ink, Faint, Card, Plain, PlainDark, Quiet, QuietDark, Shade, Dim, Glass, GlassRim, PinkInk, GoodInk;
        public static bool Night;
        /* how much darker a shadow has to be to show */
        static float depth = 1;

        static Ui() { Dress(false, 0); }

        /* day or night, and which colour the background runs into: 0 aqua, 1 lilac, 2 peach */
        public static void Dress(bool night, int sky)
        {
            Night = night;
            sky = Mathf.Clamp(sky, 0, 2);
            if (night)
            {
                Top = Hex("0e1524"); Back = Hex(new[] { "0c2a33", "1f1a40", "33221c" }[sky]);
                Ink = Hex("eef4f6"); Faint = Hex("9db2bf"); Card = Hex("1d2c3f");
                Plain = Hex("2b3e54"); PlainDark = Hex("162231"); Quiet = Hex("1b2838"); QuietDark = Hex("111a26");
                Shade = Color.black; Dim = Color.white.Faded(0.16f); Glass = Hex("24364a").Faded(0.7f); GlassRim = Hex("5c7489").Faded(0.55f);
                PinkInk = Hex("ff7ab3"); GoodInk = Hex("4ddcab");
                depth = 2.4f;
            }
            else
            {
                Top = Hex("fbf8f1"); Back = Hex(new[] { "dcf1ee", "e4e1fa", "fbe4d4" }[sky]);
                Ink = Dark; Faint = Hex("52697a"); Card = Color.white;
                Plain = Color.white; PlainDark = Hex("c3d9dc"); Quiet = Hex("cfe3e3"); QuietDark = Hex("b3cdce");
                Shade = Hex("0e3a4a"); Dim = Shade.Faded(0.14f); Glass = Color.white.Faded(0.74f); GlassRim = Color.white.Faded(0.95f);
                PinkInk = Pink; GoodInk = Good;
                depth = 1;
            }
        }

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString("#" + hex, out var colour) ? colour : Color.magenta;
        public static Color Faded(this Color colour, float much) => new Color(colour.r, colour.g, colour.b, much);

        static TMP_FontAsset medium, bold;
        public static TMP_FontAsset Medium => medium ? medium : medium = Letters.Lend(Resources.Load<TMP_FontAsset>("Fonts/CubewiseSans-Medium SDF"), false);
        public static TMP_FontAsset Bold => bold ? bold : bold = Letters.Lend(Resources.Load<TMP_FontAsset>("Fonts/CubewiseSans-ExtraBold SDF"), true);

        /* what the phone's owner has set for text, within what the pages have room for; and whether glass should be solid */
        public static float TextSize = 1;
        public static bool Solid;

        public static RectTransform Node(Transform parent, string name)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect.Fill();
        }

        /* fills its parent, less these margins */
        public static RectTransform Fill(this RectTransform rect, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        /* a fixed size, hung by this point of its parent and of itself */
        public static RectTransform Pin(this RectTransform rect, float x, float y, float width, float height, float right = 0, float up = 0)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(right, up);
            return rect;
        }

        /* a strip across its parent, so far down from the top, or up from the bottom if fromTop is false */
        public static RectTransform Strip(this RectTransform rect, float away, float height, bool fromTop = true, float side = 48)
        {
            float edge = fromTop ? 1 : 0;
            rect.anchorMin = new Vector2(0, edge); rect.anchorMax = new Vector2(1, edge); rect.pivot = new Vector2(0.5f, edge);
            rect.sizeDelta = new Vector2(-2 * side, height);
            rect.anchoredPosition = new Vector2(0, fromTop ? -away : away);
            return rect;
        }

        public static Image Picture(Transform parent, string name, Sprite sprite, Color colour)
        {
            var image = Node(parent, name).gameObject.AddComponent<Image>();
            image.sprite = sprite; image.color = colour; image.raycastTarget = false;
            if (sprite && sprite.border != Vector4.zero) image.type = Image.Type.Sliced;
            return image;
        }

        public static TextMeshProUGUI Label(Transform parent, string text, float size, bool heavy = false, TextAlignmentOptions align = TextAlignmentOptions.Center, Color? colour = null)
        {
            var label = Node(parent, "label").gameObject.AddComponent<TextMeshProUGUI>();
            label.font = heavy ? Bold : Medium;
            /* the phone's own letters for Chinese, Japanese and Korean fill their line: a little more room between lines */
            if (Alphabet.EastAsian(Words.Language)) label.lineSpacing = 14;
            label.fontSize = size; label.alignment = align; label.color = colour ?? Ink; label.text = text;
            label.raycastTarget = false;
            return label;
        }

        /* the soft shadow something casts on the page: laid first, so it's behind */
        public static Image Shadow(Transform parent, int radius, int blur = 36, float drop = 14, float dark = 0.16f)
        {
            var shadow = Picture(parent, "shadow", Shapes.Shadow(radius, blur), Shade.Faded(Mathf.Min(0.6f, dark * depth)));
            shadow.rectTransform.Fill(-blur, -blur - drop, -blur, -blur + drop);
            return shadow;
        }

        /* A white card for what's read. What goes on it is put into what this gives back, which is also what's placed. */
        public static RectTransform Sheet(Transform parent, string name, int radius = 56, bool glass = false)
        {
            var root = Node(parent, name);
            Shadow(root, radius, glass ? 30 : 40, glass ? 10 : 16, glass ? 0.13f : 0.12f);
            /* frosted glass: the page shows through a little, and its edge catches the light */
            if (glass && !Solid) Picture(root, "rim", Shapes.Box(radius), GlassRim).rectTransform.Fill(-3, -3, -3, -3);
            Picture(root, "face", Shapes.Box(radius), glass && !Solid ? Glass : Card);
            return root;
        }

        /* A key with an edge below that it sinks onto when pressed. */
        public static Pressable Button(Transform parent, string text, Action pressed, bool main = false, Sprite icon = null, float size = 50, int radius = 44)
        {
            var root = Node(parent, "button " + text);
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            Shadow(root, radius, 26, 12, main ? 0.2f : 0.11f);
            var edge = Picture(root, "edge", Shapes.Box(radius), main ? PinkDark : PlainDark);
            var face = Picture(root, "face", Shapes.Box(radius), main ? Pink : Plain);
            face.rectTransform.Fill(0, Pressable.Lip);
            var button = root.gameObject.AddComponent<Pressable>();
            button.Face = face; button.Edge = edge; button.Pressed = pressed;
            var ink = main ? Color.white : Ink;
            if (text.Length > 0)
            {
                button.Label = Label(face.transform, text, size, true, TextAlignmentOptions.Center, ink);
                button.Label.rectTransform.Fill(icon ? 110 : 28, 4, 28, 4);
                button.Label.enableAutoSizing = true; button.Label.fontSizeMin = 30; button.Label.fontSizeMax = size;
            }
            if (icon)
            {
                button.Icon = Picture(face.transform, "icon", icon, ink);
                if (text.Length > 0) button.Icon.rectTransform.Pin(0, 0.5f, 60, 60, 36);
                else button.Icon.rectTransform.Pin(0.5f, 0.5f, 64, 64);
            }
            return button;
        }

        /* A round of frosted glass with a sign on it, floating over the page: for getting about, not for doing. */
        public static Pressable Round(Transform parent, Sprite icon, Action pressed, float size = 124)
        {
            var root = Node(parent, "round");
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            /* a small finger may land a little off */
            hit.raycastPadding = new Vector4(-16, -16, -16, -16);
            Shadow(root, 56, 26, 8, 0.14f);
            if (!Solid) Picture(root, "rim", Shapes.Disc, GlassRim).rectTransform.Fill(-3, -3, -3, -3);
            var face = Picture(root, "face", Shapes.Disc, Solid ? Card : Glass);
            var button = root.gameObject.AddComponent<Pressable>();
            button.Face = face; button.Pressed = pressed; button.Flat = true;
            button.Icon = Picture(face.transform, "icon", icon, Ink);
            button.Icon.rectTransform.Pin(0.5f, 0.5f, size * 0.5f, size * 0.5f);
            return button;
        }

        /* left for right, about its own middle */
        public static void Mirror(this Image image)
        {
            var rect = image.rectTransform;
            rect.anchoredPosition += Vector2.Scale(new Vector2(0.5f, 0.5f) - rect.pivot, rect.sizeDelta);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.localScale = new Vector3(-1, 1, 1);
        }

        public static void Clear(Transform parent)
        {
            for (int index = parent.childCount - 1; index >= 0; index--)
            {
                var child = parent.GetChild(index).gameObject;
                child.SetActive(false);
                UnityEngine.Object.Destroy(child);
            }
        }
    }

    /* A list longer than its window. A finger drags it, lets it run and pulls it past its ends as ever. A wheel, or two
       fingers on a trackpad, only say how much further, in steps: many small ones or a few big ones. The list glides
       after them all in one movement, and stops where it ends. A finger that lands on it has it at once. With motion
       reduced it doesn't glide: it's there. */
    public sealed class Scroller : ScrollRect
    {
        Sprung glide;
        float goal;
        bool gliding, held;

        /* how far up its content can go: it hangs from the top of the window */
        float End => Mathf.Max(0, content.rect.height - viewport.rect.height);

        public override void OnScroll(PointerEventData pointer)
        {
            if (held) return;
            /* A phone's own numbers for a wheel have up and down first, where across is looked for, and the other way
               round: whichever is bigger is meant, as in every list of the engine's. */
            Vector2 sent = pointer.scrollDelta;
            float further = (Mathf.Abs(sent.x) > Mathf.Abs(sent.y) ? sent.x : -sent.y) * scrollSensitivity;
            if (further == 0) return;
            Motion.Quick();
            if (!gliding)
            {
                /* on from where it is, and as fast as it was still running */
                goal = content.anchoredPosition.y;
                glide = new Sprung(goal, 0.3f, 0) { Speed = velocity.y };
                gliding = true;
            }
            StopMovement();
            goal = Mathf.Clamp(goal + further, 0, End);
        }

        /* glides to so far down, by itself */
        public void To(float down)
        {
            StopMovement();
            glide = new Sprung(content.anchoredPosition.y, 0.5f, 0);
            goal = Mathf.Clamp(down, 0, End);
            gliding = true;
        }

        public override void OnInitializePotentialDrag(PointerEventData pointer) { gliding = false; base.OnInitializePotentialDrag(pointer); }
        public override void OnBeginDrag(PointerEventData pointer) { gliding = false; held = true; base.OnBeginDrag(pointer); }
        public override void OnEndDrag(PointerEventData pointer) { held = false; base.OnEndDrag(pointer); }

        protected override void LateUpdate()
        {
            if (gliding)
            {
                /* pulled past an end by a finger just before, it comes back, but it never goes further out */
                float from = content.anchoredPosition.y;
                glide.At = from;
                float at = Motion.Calm ? goal : Mathf.Clamp(glide.Towards(goal, Time.unscaledDeltaTime), Mathf.Min(0, from), Mathf.Max(End, from));
                if (Mathf.Abs(goal - at) < 0.25f && Mathf.Abs(glide.Speed) < 10 || Motion.Calm) { at = goal; gliding = false; }
                content.anchoredPosition = new Vector2(content.anchoredPosition.x, at);
            }
            /* running on after a finger let go of it, or springing back */
            else if (Mathf.Abs(velocity.y) > 60) Motion.Quick();
            base.LateUpdate();
        }
    }

    /* What a finger presses. A key sinks onto its edge and springs back up; a round of glass gives a little. Either way
       the finger feels it the moment it lands. */
    public sealed class Pressable : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
    {
        public const float Lip = 12;
        /* how much is left of a key that does nothing just now */
        public const float Faint = 0.45f;
        public Image Face, Edge, Icon;
        public TextMeshProUGUI Label;
        public Action Pressed;
        /* no edge to sink onto */
        public bool Flat;
        bool off, down;
        Sprung sunk = new Sprung(0, 0.3f, 0.35f);

        public bool Off
        {
            get => off;
            set { off = value; var group = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>(); group.alpha = off ? Faint : 1; }
        }

        public void Tint(Color face, Color edge, Color ink)
        {
            Face.color = face;
            if (Edge) Edge.color = edge;
            if (Label) Label.color = ink;
            if (Icon) Icon.color = ink;
        }

        void Update()
        {
            float goal = down ? 1 : 0;
            if (sunk.At == goal && sunk.Speed == 0) return;
            float at = sunk.Towards(goal, Time.unscaledDeltaTime);
            if (Mathf.Abs(at - goal) < 0.002f && Mathf.Abs(sunk.Speed) < 0.02f) { sunk.At = at = goal; sunk.Speed = 0; }
            if (Flat) transform.localScale = Vector3.one * (1 - 0.08f * at);
            else
            {
                float low = Mathf.Max(0, Lip - 9 * at);
                Face.rectTransform.Fill(0, low, 0, Lip - low);
            }
        }

        void Sink(bool pressed)
        {
            if (pressed && !down) Feel.Play(Feel.Kind.Tap);
            down = pressed;
        }

        public void OnPointerDown(PointerEventData pointer) { if (!off) Sink(true); }
        public void OnPointerUp(PointerEventData pointer) => Sink(false);
        public void OnPointerExit(PointerEventData pointer) => Sink(false);
        public void OnPointerClick(PointerEventData pointer)
        {
            if (off) return;
            Sound.Play(Sound.Kind.Tap);
            Pressed?.Invoke();
        }
    }
}
