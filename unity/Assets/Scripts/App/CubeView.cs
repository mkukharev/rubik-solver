using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cubewise.Cube;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Cubewise
{
    /* A cube inside the interface, drawn by its own camera into a picture. It shows a state, turns, lights up pieces, draws
       the arrow of a turn, and tells what the child's finger asks for: a side turned (a swipe over its stickers), the whole
       cube turned (a drag far enough beside it, else it springs back, so a short drag is a peek), or a sticker tapped. It
       never turns by itself: whoever listens decides. */
    public sealed class CubeView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public static readonly Color[] Palette = { Ui.Hex("ffd60a"), Ui.Hex("ff7a00"), Ui.Hex("00a84f"), Ui.Hex("f8f8f4"), Ui.Hex("d9122b"), Ui.Hex("1a6ae6") };
        static readonly Color blank = Ui.Hex("8fa3a8"), dark = Ui.Hex("22292d");
        const float RestYaw = 32, RestPitch = 28;

        public event Action<Turn> Asked;
        public event Action<int> Tapped;
        public event Action Stuck;

        public CubeState State { get; private set; } = Puzzle.Three.Solved;
        /* the cube its pieces were made for */
        Puzzle built;
        public bool Busy { get; private set; }
        /* looking from the left instead, to see the left side */
        public bool FromLeft;
        /* stays where it's turned to, for painting */
        public bool Loose;
        public bool Spinning;
        /* degrees of the shorter side it's seen in: less is nearer */
        public float View = 25;
        public float Yaw = RestYaw, Pitch = RestPitch;
        float? goalYaw, goalPitch;

        /* Shows how a finger makes the turn an arrow is for: where to press, and which way to slide. Off where the child
           turns a real cube, and the picture only shows which side goes which way. */
        public bool Finger = true;
        /* Keeps the ground in front of the cube in the picture, with room for a finger: that's where it slides to turn
           the whole cube. Where the picture is too short for the cube in its middle and the ground too (a wide phone,
           an unfolded one, a tablet), the cube sits higher in it. */
        public bool Ground;

        Transform guide, hand, ripple, dot;
        Mesh lineEdge, lineFace;
        Material lineEdgePaint, linePaint, handPaint, ripplePaint, dotPaint;
        Vector3 slideFrom, slideTo, slideUp;
        bool sliding;
        float slideBegan;
        Transform rig, cube, arrow;
        Material shadow, plastic;
        float tile = 1;
        Camera eye;
        RawImage picture;
        RenderTexture texture;
        readonly Dictionary<Place, Transform> pieces = new Dictionary<Place, Transform>();
        Renderer[] stickers = new Renderer[0];
        Material sticker;
        Transform ground;
        Colour?[] paint;
        HashSet<int> shown;
        int[] glow = Array.Empty<int>();
        Colour[] look;
        bool dimming = true;
        HashSet<int> lit = new HashSet<int>();
        Turn? arrowTurn;
        Mesh arrowEdge, arrowFace;
        static int count;

        public static CubeView Add(Transform parent)
        {
            var rect = Ui.Node(parent, "cube");
            rect.gameObject.AddComponent<RawImage>().color = Color.white;
            return rect.gameObject.AddComponent<CubeView>();
        }

        void Awake()
        {
            picture = GetComponent<RawImage>();
            picture.material = Resources.Load<Material>("Materials/Picture");
            picture.enabled = false;
            rig = new GameObject("cube rig").transform;
            /* far from the interface and from each other */
            rig.position = new Vector3(1000, 100 * (count++ % 50), 0);
            cube = new GameObject("cube").transform;
            cube.SetParent(rig, false);
            sticker = Resources.Load<Material>("Materials/Sticker");
            /* this cube's own plastic, as it may be black or white */
            plastic = new Material(Resources.Load<Material>("Materials/Plastic"));
            ground = Shape("shadow", rig, CubeMeshes.Ground, Resources.Load<Material>("Materials/Shadow"));
            shadow = ground.GetComponent<Renderer>().material;
            Build(State.Puzzle);
            arrow = new GameObject("arrow").transform;
            arrow.SetParent(rig, false);
            arrowEdge = new Mesh { name = "arrow edge" }; arrowFace = new Mesh { name = "arrow" };
            arrowEdge.MarkDynamic(); arrowFace.MarkDynamic();
            Shape("edge", arrow, arrowEdge, Resources.Load<Material>("Materials/ArrowEdge"));
            Shape("arrow", arrow, arrowFace, Resources.Load<Material>("Materials/Arrow"));
            arrow.gameObject.SetActive(false);
            guide = new GameObject("finger's way").transform;
            guide.SetParent(rig, false);
            lineEdge = new Mesh { name = "line edge" }; lineFace = new Mesh { name = "line" };
            lineEdge.MarkDynamic(); lineFace.MarkDynamic();
            var sign = Resources.Load<Material>("Materials/Sign");
            lineEdgePaint = Sign(sign, "edge", lineEdge, null, 10, out _);
            linePaint = Sign(sign, "line", lineFace, null, 11, out _);
            dotPaint = Sign(sign, "dot", CubeMeshes.Card, Shapes.Disc.texture, 12, out dot);
            ripplePaint = Sign(sign, "ripple", CubeMeshes.Card, Shapes.Ring.texture, 13, out ripple);
            handPaint = Sign(sign, "hand", CubeMeshes.Card, Shapes.Finger, 14, out hand);
            guide.gameObject.SetActive(false);
            eye = new GameObject("eye", typeof(Camera)).GetComponent<Camera>();
            eye.transform.SetParent(rig, false);
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = Color.clear;
            eye.nearClipPlane = 1; eye.farClipPlane = 40;
            eye.enabled = false;
            eye.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            Dress();
        }

        /* the pieces of a cube of this kind, and their stickers; any there were before go */
        void Build(Puzzle puzzle)
        {
            if (built == puzzle) return;
            foreach (var renderer in stickers) if (renderer) Destroy(renderer.material);
            foreach (var piece in pieces.Values) Destroy(piece.gameObject);
            pieces.Clear();
            built = puzzle;
            stickers = new Renderer[puzzle.Count];
            float size = CubeMeshes.Piece(puzzle);
            foreach (var place in puzzle.Pieces)
            {
                var piece = Shape("piece", cube, CubeMeshes.Body, plastic);
                piece.localPosition = CubeMeshes.ToUnity(place, puzzle);
                piece.localScale = Vector3.one * size;
                pieces[place] = piece;
                foreach (int index in puzzle.At(place))
                {
                    var normal = CubeMeshes.ToUnity(puzzle.NormalOf(index));
                    var face = Shape("sticker", piece, CubeMeshes.Sticker, sticker);
                    face.localPosition = normal * 0.486f;
                    face.localRotation = Quaternion.FromToRotation(Vector3.up, normal);
                    stickers[index] = face.GetComponent<Renderer>();
                }
            }
            /* the shadow lies just under it */
            ground.localPosition = new Vector3(0, -CubeMeshes.Half(puzzle) - 0.12f, 0);
        }

        /* one of the things that show a finger's way, each with its own paint, drawn in this order over the cube */
        Material Sign(Material like, string name, Mesh mesh, Texture picture, int order, out Transform shape)
        {
            var paint = new Material(like);
            if (picture) paint.SetTexture("_MainTex", picture);
            shape = Shape(name, guide, mesh, paint);
            shape.GetComponent<MeshRenderer>().sortingOrder = order;
            return paint;
        }

        static Transform Shape(string name, Transform parent, Mesh mesh, Material material)
        {
            var shape = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            shape.GetComponent<MeshFilter>().sharedMesh = mesh;
            shape.GetComponent<MeshRenderer>().sharedMaterial = material;
            shape.transform.SetParent(parent, false);
            return shape.transform;
        }

        /* The cube as the child likes it: black plastic with tiles, white plastic with tiles, or with no stickers, where
           each side of a piece is its colour right to the edge. */
        public void Dress()
        {
            int look = Save.Progress.look;
            plastic.SetColor("_BaseColor", look == 1 ? Ui.Hex("eceff0") : Ui.Hex("14181c"));
            plastic.SetFloat("_Gloss", look == 1 ? 0.3f : 0.45f);
            tile = look == 2 ? 1.13f : 1;
            Paint();
        }

        void OnDestroy()
        {
            Destroy(plastic);
            if (rig) Destroy(rig.gameObject);
            Destroy(arrowEdge); Destroy(arrowFace); Destroy(lineEdge); Destroy(lineFace);
            foreach (var paint in new[] { lineEdgePaint, linePaint, handPaint, ripplePaint, dotPaint }) Destroy(paint);
            if (texture) { texture.Release(); Destroy(texture); }
        }

        /* --- what it shows */

        public void Show(CubeState state)
        {
            StopTurning();
            Build(state.Puzzle);
            State = state; paint = null;
            Paint();
        }

        /* a cube still being painted: nothing where there's no colour yet */
        public void Show(Puzzle puzzle, Colour?[] colours)
        {
            if (State.Puzzle != puzzle) { StopTurning(); Build(puzzle); State = puzzle.Solved; }
            paint = colours;
            Paint();
        }

        /* colours only these, the rest grey; null for all */
        public void Only(IEnumerable<int> some) { shown = some == null ? null : new HashSet<int>(some); Paint(); }

        /* lights up stickers by where they are, or a piece by its colours wherever it goes; the rest goes darker, but for
           the middles, which say where it belongs */
        public void Glow(int[] places, bool dim = true) { glow = places ?? Array.Empty<int>(); look = null; dimming = dim; Paint(); }
        public void Look(Colour[] piece) { look = piece; glow = Array.Empty<int>(); dimming = true; Paint(); }

        void Paint()
        {
            lit = new HashSet<int>(look != null && paint == null ? State.Puzzle.At(State.Find(look)) : glow);
            for (int index = 0; index < stickers.Length; index++)
            {
                var colour = paint != null ? paint[index] : State[index];
                var shade = colour == null || (shown != null && !shown.Contains(index)) ? blank : Palette[(int)colour];
                if (dimming && lit.Count > 0 && !lit.Contains(index) && !(look != null && State.Puzzle.IsMiddle(index))) shade = Color.Lerp(shade, dark, 0.66f);
                stickers[index].material.SetColor("_BaseColor", shade);
                stickers[index].material.SetFloat("_Glow", 0);
                /* with signs on, each colour has its own, for whoever can't tell them apart by colour alone */
                stickers[index].material.SetFloat("_Mark", Save.Progress.shapes && shade != blank ? (int)colour.Value + 1 : 0);
                stickers[index].transform.localScale = new Vector3(tile, 1, tile);
            }
        }

        /* Shows a turn to make. Where the child's own finger makes it, a finger shows how: it presses where to press and
           slides the way to slide, and the line it leaves is the arrow. Otherwise an arrow goes round the side. */
        public void Arrow(Turn? turn)
        {
            if (!Equals(turn, arrowTurn)) slideBegan = Time.time;
            arrowTurn = turn;
            sliding = turn != null && Finger && Route(turn.Value);
            arrow.gameObject.SetActive(turn != null && !sliding);
            guide.gameObject.SetActive(sliding);
            if (sliding) Guide(); else if (turn != null) Slide();
        }

        /* Where a finger presses and where it slides to, to make this turn: along a row for a side, and for the whole cube
           beside it, on the ground in front. False if there's no such way. */
        bool Route(Turn turn)
        {
            var viewer = Eye(FromLeft ? -RestYaw : RestYaw, RestPitch);
            if (turn.WholeCube)
            {
                if (turn.Letter != 'y') return false;
                Vector3 near = new Vector3(viewer.x, 0, viewer.z).normalized, right = Vector3.Cross(Vector3.up, -viewer).normalized, middle = near * 2.9f + Vector3.down * 1.55f;
                /* the front goes left for a turn, and right for a turn back */
                float way = turn.Quarters == 3 ? 1 : -1;
                slideFrom = middle - right * (1.5f * way); slideTo = middle + right * (1.5f * way); slideUp = Vector3.up;
                return true;
            }
            var puzzle = State.Puzzle;
            var slide = turn.Slide(puzzle, FromLeft);
            if (slide == null) return false;
            /* just above the stickers' faces */
            float above = CubeMeshes.Piece(puzzle) / 2 + 0.1f;
            slideUp = CubeMeshes.ToUnity(puzzle.NormalOf(slide.Value.from));
            slideFrom = CubeMeshes.ToUnity(puzzle.PlaceOf(slide.Value.from), puzzle) + slideUp * above;
            slideTo = CubeMeshes.ToUnity(puzzle.PlaceOf(slide.Value.to), puzzle) + slideUp * above;
            return true;
        }

        /* A finger comes, presses, slides and lifts, and the line it drew stays a moment: again and again. With motion
           reduced it's a picture: the finger where it presses, and the whole line. */
        void Guide()
        {
            if (!Route(arrowTurn.Value)) return;
            float time = Mathf.Repeat(Time.time - slideBegan, 3.1f);
            float come = Mathf.Clamp01(time / 0.35f), press = Mathf.Clamp01((time - 0.35f) / 0.4f), slid = Mathf.SmoothStep(0, 1, Mathf.Clamp01((time - 0.75f) / 1f)),
                lift = Mathf.Clamp01((time - 1.85f) / 0.3f), gone = Mathf.Clamp01((time - 2.6f) / 0.4f);
            if (Motion.Calm) { come = press = 1; slid = lift = gone = 0; }
            /* till it has lifted; the line it leaves only fades */
            else if (lift < 1) Motion.Quick();
            var at = Vector3.Lerp(slideFrom, slideTo, slid);
            CubeMeshes.Line(lineEdge, slideFrom, Motion.Calm ? slideTo : at, slideUp, 0.05f);
            CubeMeshes.Line(lineFace, slideFrom, Motion.Calm ? slideTo : at, slideUp, 0);
            lineEdgePaint.SetColor("_BaseColor", new Color(1, 1, 1, 1 - gone));
            linePaint.SetColor("_BaseColor", Ui.Pink.Faded(1 - gone));
            var middle = new Vector2(0.5f, 0.5f);
            Put(dot, slideFrom, 0.32f, middle);
            dotPaint.SetColor("_BaseColor", Ui.Pink.Faded((1 - gone) * Mathf.Clamp01(press * 4)));
            /* where it presses, a ring spreads */
            Put(ripple, slideFrom, Mathf.Lerp(0.3f, 1.25f, press), middle);
            ripplePaint.SetColor("_BaseColor", Ui.Pink.Faded(press > 0 && press < 1 ? 1 - press : 0));
            /* it comes from below on the right, dips as it presses, and goes the way it came */
            /* a left hand comes from the left: the same picture, turned over */
            bool left = Save.Progress.left;
            var away = eye.transform.localRotation * new Vector3(left ? -1 : 1, -1, 0) * (0.45f * (1 - come) + 0.35f * lift);
            Put(hand, at + away, 1.6f * (1 + 0.15f * (1 - come)) * (1 - 0.07f * Mathf.Sin(press * Mathf.PI)), Shapes.FingerTip, left);
            handPaint.SetColor("_BaseColor", new Color(1, 1, 1, come * (1 - lift)));
        }

        /* puts a picture flat to the eye, this big, so that this point of it (0 to 1 across and up) is here; mirrored, it's
           seen left for right */
        void Put(Transform card, Vector3 here, float size, Vector2 point, bool mirrored = false)
        {
            card.localRotation = eye.transform.localRotation;
            card.localScale = new Vector3(mirrored ? -size : size, size, size);
            card.localPosition = here + eye.transform.localRotation * new Vector3(mirrored ? point.x - 0.5f : 0.5f - point.x, 0.5f - point.y, 0) * size;
        }

        /* where a point of the cube's own space is on the screen */
        Vector2 OnScreen(Vector3 point)
        {
            var area = (RectTransform)transform;
            var seen = eye.WorldToViewportPoint(rig.TransformPoint(point));
            return area.TransformPoint(new Vector3(area.rect.xMin + seen.x * area.rect.width, area.rect.yMin + seen.y * area.rect.height));
        }

        /* A finger doing what the finger shown does, near enough: it starts by the line and goes the line's way. A small
           finger needn't land on the very sticker, which may be a thin one on the top. */
        bool Follows(Vector2 from, Vector2 to)
        {
            Vector2 start = OnScreen(slideFrom), along = OnScreen(slideTo) - start;
            float length = along.magnitude;
            if (length < 1) return false;
            along /= length;
            if (Vector2.Dot((to - from).normalized, along) < 0.72f) return false;
            float part = Vector2.Dot(from - start, along) / length, beside = Mathf.Abs((from - start).x * along.y - (from - start).y * along.x);
            return part > -0.35f && part < 1.05f && beside < length * 0.42f;
        }

        void Slide()
        {
            var viewer = Eye(FromLeft ? -RestYaw : RestYaw, RestPitch);
            float shift = Mathf.SmoothStep(-9, 9, Mathf.Repeat(Time.time * 0.8f, 1));
            CubeMeshes.Arrow(arrowEdge, State.Puzzle, arrowTurn.Value, viewer, 0.07f, shift);
            CubeMeshes.Arrow(arrowFace, State.Puzzle, arrowTurn.Value, viewer, 0, shift);
        }

        /* --- turning */

        Coroutine turning;
        void StopTurning()
        {
            if (turning != null) StopCoroutine(turning);
            turning = null; Busy = false;
            foreach (var piece in pieces) { piece.Value.localPosition = CubeMeshes.ToUnity(piece.Key, built); piece.Value.localRotation = Quaternion.identity; }
        }

        public Coroutine Play(Turn turn, float seconds = 0.28f)
        {
            StopTurning();
            Arrow(null);
            if (turn.WholeCube && pendingHold.HasValue && pendingHold.Value.Equals(turn) && Time.time - pendingTime < 0.5f)
            {
                /* the finger has turned it already: only say so */
                Yaw -= turn.Quarters == 3 ? -90 : 90 * turn.Quarters;
                pendingHold = null;
                State = State.After(turn);
                Paint();
                return null;
            }
            if (App.Auto) { State = State.After(turn); Paint(); return null; }
            Sound.Play(Sound.Kind.Turn);
            Busy = true;
            if (Save.Progress.gentle) seconds *= 1.7f;
            /* a turn the child's own finger asked for is felt as it clicks home; one they only watch isn't */
            bool own = asked;
            asked = false;
            return turning = StartCoroutine(Turning(turn, seconds * (turn.WholeCube ? 1.5f : 1), own));
        }

        IEnumerator Turning(Turn turn, float seconds, bool own)
        {
            var axis = CubeMeshes.Axis(turn);
            float angle = CubeMeshes.Spin(turn);
            var moving = pieces.Where(piece => turn.Moves(piece.Key)).ToArray();
            for (float time = 0; time < seconds; time += Time.deltaTime)
            {
                /* off at once, a little too far, and back: a side that clicks home */
                float left = 1 - time / seconds;
                var turned = Quaternion.AngleAxis(angle * (1 - 1.9f * left * left * left + 0.9f * left * left), axis);
                foreach (var piece in moving) { piece.Value.localPosition = turned * CubeMeshes.ToUnity(piece.Key, built); piece.Value.localRotation = turned; }
                Motion.Quick();
                yield return null;
            }
            StopTurning();
            State = State.After(turn);
            Paint();
            if (own) Feel.Play(Feel.Kind.Click);
        }

        public void Shake() { shaking = 0.4f; asked = false; }
        float shaking;

        /* goes to look at the cube from here, for painting */
        public void LookFrom(float yaw, float pitch)
        {
            goalYaw = Yaw + Mathf.DeltaAngle(Yaw, yaw); goalPitch = pitch;
        }

        /* --- the camera */

        static Vector3 Eye(float yaw, float pitch) => Quaternion.Euler(pitch, -yaw, 0) * Vector3.back;

        void LateUpdate()
        {
            float yaw = Yaw, pitch = Pitch;
            if (Spinning) { Yaw += Time.deltaTime * 16; Pitch = 26 * Mathf.Sin(Time.time * 0.45f + 1); }
            else if (!dragging && !Loose)
            {
                float part = 1 - Mathf.Exp(-Time.deltaTime * 9);
                Yaw = Mathf.Lerp(Yaw, FromLeft ? -RestYaw : RestYaw, part);
                Pitch = Mathf.Lerp(Pitch, RestPitch, part);
            }
            else if (goalYaw.HasValue && !dragging)
            {
                float part = 1 - Mathf.Exp(-Time.deltaTime * 6);
                Yaw = Mathf.Lerp(Yaw, goalYaw.Value, part); Pitch = Mathf.Lerp(Pitch, goalPitch.Value, part);
            }
            Aim();
            /* faster than it ever goes round by itself */
            if (shaking > 0 || Mathf.Abs(Yaw - yaw) + Mathf.Abs(Pitch - pitch) > 30 * Time.deltaTime) Motion.Quick();

            shaking = Mathf.Max(0, shaking - Time.deltaTime);
            cube.localRotation = Quaternion.Euler(0, Mathf.Sin(shaking * 40) * shaking * 18, 0);

            float beat = Mathf.Sin(Time.time * 6);
            foreach (int index in lit)
            {
                stickers[index].transform.localScale = new Vector3(tile * (1 + 0.06f * beat), 1, tile * (1 + 0.06f * beat));
                stickers[index].material.SetFloat("_Glow", 0.1f + 0.1f * beat);
            }
            /* seen from below, the ground would be in the way */
            float ground = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(4, 18, Pitch));
            /* by day the cube casts a shadow; by night it stands in a pool of light, or it would be lost in the dark */
            shadow.SetColor("_BaseColor", Ui.Night ? new Color(0.45f, 0.8f, 0.95f, 0.2f * ground) : new Color(0.05f, 0.1f, 0.16f, 0.34f * ground));
            if (arrowTurn.HasValue) { if (sliding) Guide(); else Slide(); }
            Draw();
        }

        void Aim()
        {
            var direction = Eye(Yaw, Pitch);
            eye.transform.localRotation = Quaternion.LookRotation(-direction, Vector3.up);
            eye.transform.localPosition = direction * 14 - eye.transform.localRotation * Vector3.up * Lift();
        }

        /* How far the eye looks below the cube's middle, so that the cube sits higher. Across the picture's shorter side
           the cube takes 1 each way from its middle; the ground where a finger slides, and the finger, reach 1.14 down. */
        float Lift()
        {
            var rect = ((RectTransform)transform).rect;
            if (!Ground || rect.width < 10 || rect.height < 10) return 0;
            float down = Mathf.Max(1, rect.height / rect.width);
            return Mathf.Clamp(1.14f - down, 0, 0.2f) * Mathf.Tan(View / 2 * Mathf.Deg2Rad) * 14;
        }

        /* The shorter side of the cube's picture, in the screen's dots. A finger's slide is measured against it, so it's
           the same slide on a phone, an unfolded one and a tablet: against the screen's width, a tablet's child would
           have to drag three times as far as the cube is wide. */
        float Span
        {
            get
            {
                var corners = new Vector3[4];
                ((RectTransform)transform).GetWorldCorners(corners);
                return Mathf.Max(1, Mathf.Min(corners[2].x - corners[0].x, corners[2].y - corners[0].y));
            }
        }

        void Draw()
        {
            var rect = ((RectTransform)transform).rect;
            float scale = picture.canvas ? picture.canvas.scaleFactor : 1;
            int width = Mathf.Clamp(Mathf.RoundToInt(rect.width * scale), 16, 2048), height = Mathf.Clamp(Mathf.RoundToInt(rect.height * scale), 16, 2048);
            if (rect.width < 10 || rect.height < 10) return;
            if (!texture || texture.width != width || texture.height != height)
            {
                if (texture) { eye.targetTexture = null; texture.Release(); Destroy(texture); }
                texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                eye.targetTexture = texture;
                picture.texture = texture;
                eye.aspect = width / (float)height;
                /* the cube, arrows and all, fits the shorter side */
                eye.fieldOfView = width >= height ? View : 2 * Mathf.Atan(Mathf.Tan(View / 2 * Mathf.Deg2Rad) * height / width) * Mathf.Rad2Deg;
            }
            eye.enabled = true;
            picture.enabled = true;
        }

        /* --- the finger */

        bool dragging, swiped, asked;
        int touched = -1;
        Vector2 began;
        Turn? pendingHold;
        float pendingTime;

        public void OnPointerDown(PointerEventData pointer)
        {
            began = pointer.position;
            touched = Under(pointer.position);
            swiped = dragging = false;
        }

        public void OnDrag(PointerEventData pointer)
        {
            if (Spinning || swiped) return;
            float span = Span;
            /* with a finger showing how, doing as it does is enough */
            if (sliding && !dragging && !Loose)
            {
                if ((pointer.position - began).magnitude < span * 0.03f) return;
                if (Follows(began, pointer.position))
                {
                    /* the whole cube goes round with the finger; one that pressed just beside the cube, on the ground
                       where the finger shown does, didn't mean the row next to it */
                    if (arrowTurn.Value.WholeCube) { if (Under(began, 1.5f) < 0) touched = -1; }
                    else
                    {
                        swiped = true;
                        if (Busy) return;
                        asked = true;
                        Asked?.Invoke(arrowTurn.Value);
                        return;
                    }
                }
            }
            if (touched >= 0 && !Loose)
            {
                if ((pointer.position - began).magnitude < span * 0.035f) return;
                swiped = true;
                Swipe(pointer.position - began);
                return;
            }
            if (!dragging && (pointer.position - began).magnitude < span * 0.02f) return;
            dragging = true; goalYaw = null;
            float perPixel = 190f / span;
            Yaw -= pointer.delta.x * perPixel;
            Pitch = Mathf.Clamp(Pitch - pointer.delta.y * perPixel, -70, 75);
            if (!Loose) Yaw = Mathf.Clamp(Yaw, -105, 105 + RestYaw);
        }

        public void OnPointerUp(PointerEventData pointer)
        {
            if (!dragging && !swiped)
            {
                if (touched >= 0 && Under(pointer.position) == touched) Tapped?.Invoke(touched);
                return;
            }
            if (!dragging) return;
            dragging = false;
            if (Loose) return;
            /* a third of the way round is far enough to mean it: less is a peek, and it springs back */
            float round = Yaw - (FromLeft ? -RestYaw : RestYaw);
            int quarters = Mathf.Abs(round) < 30 ? 0 : (int)Mathf.Sign(round);
            if (quarters == 0 || Busy) return;
            pendingHold = new Turn('y', quarters); pendingTime = Time.time;
            Asked?.Invoke(pendingHold.Value);
        }

        /* The self-play's finger: makes a turn the way a child's would, pressing and sliding where the app shows how.
           False where no finger makes this turn here. What's wrong is said: something else lies where the finger is to
           press, or there's no room for a fingertip there. Whether the turn came of it is for whoever listens. */
        public bool Touch(Turn turn, out string wrong)
        {
            wrong = null;
            if (!Finger || Loose || Spinning || !Route(turn)) return false;
            /* a child waits for the cube to come to rest; the self-play doesn't, so it's put there */
            Yaw = FromLeft ? -RestYaw : RestYaw; Pitch = RestPitch; goalYaw = goalPitch = null;
            Aim();
            Vector2 from = OnScreen(slideFrom), to = OnScreen(slideTo);
            foreach (var beside in new[] { Vector2.zero, Vector2.up, Vector2.down, Vector2.left, Vector2.right })
            {
                var press = new PointerEventData(EventSystem.current) { position = from + beside * App.Fingertip };
                var under = new List<RaycastResult>();
                EventSystem.current.RaycastAll(press, under);
                if (under.Count > 0 && under[0].gameObject == gameObject) continue;
                wrong = $"no room to press at {press.position.x:0},{press.position.y:0}: {(under.Count > 0 ? under[0].gameObject.name : "nothing")} is there";
                return true;
            }
            var finger = new PointerEventData(EventSystem.current) { position = from };
            OnPointerDown(finger);
            for (int step = 1; step <= 8; step++)
            {
                var at = Vector2.Lerp(from, to, step / 8f);
                finger.delta = at - finger.position;
                finger.position = at;
                OnDrag(finger);
            }
            OnPointerUp(finger);
            return true;
        }

        /* the sticker under a point of the screen, or -1; a small finger that lands just off the cube's edge, or on an
           arrow floating beside it, means the sticker nearest to it */
        int Under(Vector2 point)
        {
            float half = CubeMeshes.Half(State.Puzzle);
            int exact = Under(point, half);
            return exact >= 0 ? exact : Under(point, half * 1.85f / 1.5f);
        }

        int Under(Vector2 point, float reach)
        {
            var area = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, point, picture.canvas.worldCamera, out var local)) return -1;
            var ray = eye.ViewportPointToRay(Rect.PointToNormalized(area.rect, local));
            var from = ray.origin - rig.position;
            var puzzle = State.Puzzle;
            float best = float.MaxValue, half = CubeMeshes.Half(puzzle), piece = CubeMeshes.Piece(puzzle);
            int found = -1;
            /* which row a point across a side is in, counted as places are: -1, 0, 1, or on a 2x2 -1, 1 */
            float Row(float across) => puzzle.Middles ? Mathf.Clamp(Mathf.Round(across / piece), -1, 1) : across < 0 ? -1 : 1;
            for (int axis = 0; axis < 3; axis++)
            {
                if (Mathf.Abs(ray.direction[axis]) < 0.0001f) continue;
                float side = ray.direction[axis] > 0 ? -1 : 1, far = (side * half - from[axis]) / ray.direction[axis];
                var hit = from + ray.direction * far;
                int one = (axis + 1) % 3, other = (axis + 2) % 3;
                if (far < 0 || far > best || Mathf.Abs(hit[one]) > reach || Mathf.Abs(hit[other]) > reach) continue;
                var place = Vector3.zero; var normal = Vector3.zero;
                place[axis] = normal[axis] = side;
                place[one] = Row(hit[one]); place[other] = Row(hit[other]);
                best = far; found = puzzle.Index(FromUnity(place), FromUnity(normal));
            }
            return found;
        }

        static Place FromUnity(Vector3 vector) => new Place(Mathf.RoundToInt(vector.x), Mathf.RoundToInt(vector.y), -Mathf.RoundToInt(vector.z));

        /* which layer a swipe over the touched sticker pulls, and which way */
        void Swipe(Vector2 swipe)
        {
            Place place = State.Puzzle.PlaceOf(touched), normal = State.Puzzle.NormalOf(touched);
            var here = rig.position + CubeMeshes.ToUnity(place, State.Puzzle);
            float best = 0;
            Place pull = default;
            foreach (var way in new[] { new Place(1, 0, 0), new Place(0, 1, 0), new Place(0, 0, 1) })
            {
                if (way.X * normal.X + way.Y * normal.Y + way.Z * normal.Z != 0) continue;
                var across = (Vector2)(eye.WorldToScreenPoint(here + CubeMeshes.ToUnity(way)) - eye.WorldToScreenPoint(here));
                float along = Vector2.Dot(swipe, across.normalized);
                if (Mathf.Abs(along) <= Mathf.Abs(best)) continue;
                best = along; pull = along > 0 ? way : new Place(-way.X, -way.Y, -way.Z);
            }
            var turn = Turn.Pushed(place, normal, pull);
            if (turn == null) { Shake(); Stuck?.Invoke(); return; }
            if (Busy) return;
            asked = true;
            Asked?.Invoke(turn.Value);
        }
    }
}
