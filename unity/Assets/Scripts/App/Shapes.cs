using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cubewise
{
    /* The app's pictures: plain shapes drawn here once, white, and tinted where they're used. Each is a distance to the
       shape's edge (under 0 inside) over a square from -1 to 1, y up. */
    public static class Shapes
    {
        static readonly Dictionary<string, Sprite> made = new Dictionary<string, Sprite>();

        static Sprite Draw(string name, Func<Vector2, float> distance, int size = 160)
        {
            if (made.TryGetValue(name, out var sprite) && sprite) return sprite;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    var point = new Vector2((x + 0.5f) / size * 2 - 1, (y + 0.5f) / size * 2 - 1);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(0.5f - distance(point) * size / 2) * 255));
                }
            return made[name] = Sprite.Create(Texture(size, pixels), new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
        }

        static Texture2D Texture(int size, Color32[] pixels)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            texture.SetPixels32(pixels);
            texture.Apply(true);
            return texture;
        }

        /* How far a point is beyond a rounded corner's edge (under 0 inside), given how far into the corner's square it is
           each way. The corner is a little squarer than a circle's, so the straight edge runs into the curve without a
           join to be seen, as on the phone's own shapes. */
        static float Corner(float across, float up, float radius, float power = 2.6f)
        {
            if (across <= 0 || up <= 0) return Mathf.Max(across, up) - radius;
            float reach = Mathf.Pow(Mathf.Pow(across, power) + Mathf.Pow(up, power), 1 / power);
            float slope = Mathf.Sqrt(Mathf.Pow(across, 2 * power - 2) + Mathf.Pow(up, 2 * power - 2)) / Mathf.Pow(reach, power - 1);
            return (reach - radius) / Mathf.Max(slope, 0.0001f);
        }

        /* a rounded rectangle that stretches to any size, its corners so wide */
        public static Sprite Box(int radius)
        {
            string name = "box " + radius;
            if (made.TryGetValue(name, out var sprite) && sprite) return sprite;
            int size = radius * 2 + 4;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float across = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0), up = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(0.5f - Corner(across, up, radius)) * 255));
                }
            return made[name] = Sprite.Create(Texture(size, pixels), new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect,
                new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
        }

        public static Sprite Round => Box(40);

        /* only the edge of such a rectangle, so thick, just inside it */
        public static Sprite Outline(int radius, int thick = 8)
        {
            string name = $"outline {radius} {thick}";
            if (made.TryGetValue(name, out var sprite) && sprite) return sprite;
            int size = radius * 2 + 4;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float across = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0), up = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(0.5f - (Mathf.Abs(Corner(across, up, radius) + thick / 2f) - thick / 2f)) * 255));
                }
            return made[name] = Sprite.Create(Texture(size, pixels), new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect,
                new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
        }

        /* the soft shadow of such a rectangle: it reaches "blur" beyond the rectangle each way, so it's laid that much wider */
        public static Sprite Shadow(int radius, int blur)
        {
            string name = $"shadow {radius} {blur}";
            if (made.TryGetValue(name, out var sprite) && sprite) return sprite;
            int corner = radius + blur, size = corner * 2 + 4;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float across = Mathf.Max(corner - x - 0.5f, x + 0.5f - (size - corner), 0), up = Mathf.Max(corner - y - 0.5f, y + 0.5f - (size - corner), 0);
                    float dark = Mathf.Clamp01(0.5f - Corner(across, up, radius, 2) / (2 * blur));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(dark * dark * (3 - 2 * dark) * 255));
                }
            return made[name] = Sprite.Create(Texture(size, pixels), new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect,
                new Vector4(corner + 1, corner + 1, corner + 1, corner + 1));
        }

        /* what's behind everything: one colour running softly into another from top to bottom, with a little grain so the
           screen shows no steps */
        public static Texture2D Sky(Color top, Color bottom)
        {
            const int wide = 8, tall = 256;
            var pixels = new Color32[wide * tall];
            var random = new System.Random(7);
            for (int y = 0; y < tall; y++)
                for (int x = 0; x < wide; x++)
                {
                    float part = y / (tall - 1f);
                    var colour = Color.Lerp(bottom, top, part * part * (3 - 2 * part));
                    float grain = ((float)random.NextDouble() - 0.5f) / 255;
                    pixels[y * wide + x] = new Color(colour.r + grain, colour.g + grain, colour.b + grain, 1);
                }
            var texture = new Texture2D(wide, tall, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            texture.SetPixels32(pixels);
            texture.Apply(false);
            return texture;
        }

        public static Sprite Soft
        {
            get
            {
                if (made.TryGetValue("soft", out var sprite) && sprite) return sprite;
                const int size = 64;
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float near = Mathf.Clamp01(1 - new Vector2((x + 0.5f) / size * 2 - 1, (y + 0.5f) / size * 2 - 1).magnitude);
                        pixels[y * size + x] = new Color32(255, 255, 255, (byte)(near * near * (3 - 2 * near) * 255));
                    }
                return made["soft"] = Sprite.Create(Texture(size, pixels), new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            }
        }

        static float Stroke(Vector2 point, Vector2 from, Vector2 to, float thick)
        {
            var along = to - from;
            float part = Mathf.Clamp01(Vector2.Dot(point - from, along) / along.sqrMagnitude);
            return (point - from - along * part).magnitude - thick;
        }

        static float Polygon(Vector2 point, params Vector2[] corners)
        {
            float nearest = float.MaxValue;
            bool inside = false;
            for (int index = 0, before = corners.Length - 1; index < corners.Length; before = index++)
            {
                Vector2 from = corners[before], to = corners[index];
                nearest = Mathf.Min(nearest, Stroke(point, from, to, 0));
                if (from.y > point.y != to.y > point.y && point.x < (to.x - from.x) * (point.y - from.y) / (to.y - from.y) + from.x) inside = !inside;
            }
            return inside ? -nearest : nearest;
        }

        static float Box(Vector2 point, Vector2 centre, Vector2 half, float radius)
        {
            var away = new Vector2(Mathf.Abs(point.x - centre.x) - half.x + radius, Mathf.Abs(point.y - centre.y) - half.y + radius);
            return Vector2.Max(away, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(away.x, away.y), 0) - radius;
        }

        public static Sprite Disc => Draw("disc", point => point.magnitude - 0.97f, 256);
        public static Sprite Ring => Draw("ring", point => Mathf.Abs(point.magnitude - 0.9f) - 0.07f, 256);
        /* a cube seen from its corner: three sides, each a little apart */
        public static Sprite Cube => Draw("cube", point =>
        {
            Vector2 top = new Vector2(0, 0.86f), left = new Vector2(-0.76f, 0.44f), right = new Vector2(0.76f, 0.44f), middle = new Vector2(0, 0.02f),
                lowLeft = new Vector2(-0.76f, -0.44f), lowRight = new Vector2(0.76f, -0.44f), low = new Vector2(0, -0.86f);
            float sides = Mathf.Min(Polygon(point, top, right, middle, left), Polygon(point, left, middle, low, lowLeft), Polygon(point, middle, right, lowRight, low));
            return sides + 0.045f;
        });
        /* A finger pointing up and to the left, to show where to press: white, with a dark edge and a nail, fading away
           towards the wrist as it runs off the picture. Its tip is at FingerTip of the picture, across and up. */
        public static readonly Vector2 FingerTip = new Vector2(0.31f, 0.75f);
        static Texture2D finger;
        public static Texture2D Finger
        {
            get
            {
                if (finger) return finger;
                const int size = 256;
                const float pixel = 2f / size;
                var pixels = new Color32[size * size];
                Vector2 tip = new Vector2(-0.38f, 0.5f), wrist = new Vector2(0.62f, -1.3f), along = (tip - wrist).normalized, across = new Vector2(-along.y, along.x);
                Color edge = Ui.Dark, skin = Color.white, nail = Ui.Hex("9fb3bf");
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        var point = new Vector2((x + 0.5f) / size * 2 - 1, (y + 0.5f) / size * 2 - 1);
                        float away = Stroke(point, tip, wrist, 0.31f);
                        var fromNail = point - (tip + along * 0.05f);
                        float oval = new Vector2(Vector2.Dot(fromNail, across) / 0.16f, Vector2.Dot(fromNail, along) / 0.2f).magnitude - 1;
                        var inside = Color.Lerp(skin, nail, Mathf.Clamp01(1.5f - Mathf.Abs(oval) * 9));
                        var colour = Color.Lerp(edge, inside, Mathf.Clamp01((-0.065f - away) / pixel + 0.5f));
                        colour.a = Mathf.Clamp01(0.5f - away / pixel) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-0.75f, -0.15f, point.y));
                        pixels[y * size + x] = colour;
                    }
                return finger = Texture(size, pixels);
            }
        }

        /* a painter's palette */
        public static Sprite Palette => Draw("palette", point =>
        {
            float holes = Mathf.Min(Mathf.Min((point - new Vector2(-0.42f, 0.3f)).magnitude, (point - new Vector2(0.02f, 0.5f)).magnitude), (point - new Vector2(0.44f, 0.24f)).magnitude) - 0.15f;
            return Mathf.Max(point.magnitude - 0.9f, -Mathf.Min(holes, (point - new Vector2(0.34f, -0.36f)).magnitude - 0.24f));
        });
        /* a loudspeaker with two waves of sound coming out of it: read this to me */
        public static Sprite Speaker => Draw("speaker", point =>
        {
            float horn = Polygon(point, new Vector2(-0.8f, 0.22f), new Vector2(-0.5f, 0.22f), new Vector2(-0.12f, 0.58f), new Vector2(-0.12f, -0.58f), new Vector2(-0.5f, -0.22f), new Vector2(-0.8f, -0.22f)) - 0.07f;
            var from = point - new Vector2(-0.02f, 0);
            float cone = Mathf.Abs(from.y) - from.x * 0.95f;
            float waves = Mathf.Min(Mathf.Abs(from.magnitude - 0.36f), Mathf.Abs(from.magnitude - 0.72f)) - 0.075f;
            return Mathf.Min(horn, Mathf.Max(waves, cone));
        });
        /* a stopwatch: a ring, a button on top and one hand */
        public static Sprite Clock => Draw("clock", point =>
        {
            var from = point - new Vector2(0, -0.1f);
            float ring = Mathf.Abs(from.magnitude - 0.66f) - 0.1f;
            return Mathf.Min(ring, Stroke(point, new Vector2(0, 0.72f), new Vector2(0, 0.86f), 0.13f), Stroke(from, Vector2.zero, new Vector2(0.24f, 0.3f), 0.08f));
        });
        public static Sprite Play => Draw("play", point => Polygon(point, new Vector2(-0.36f, 0.56f), new Vector2(0.6f, 0), new Vector2(-0.36f, -0.56f)) - 0.1f);
        public static Sprite ArrowUp => Draw("arrow", point => Mathf.Min(Stroke(point, new Vector2(0, -0.7f), new Vector2(0, 0.3f), 0.16f),
            Polygon(point, new Vector2(-0.58f, 0.15f), new Vector2(0.58f, 0.15f), new Vector2(0, 0.85f)) - 0.06f));
        /* round to the right, as a clock's hands go */
        public static Sprite ArrowRound => Draw("round arrow", point =>
        {
            float angle = Mathf.Atan2(point.x, point.y) * Mathf.Rad2Deg, ring = Mathf.Abs(point.magnitude - 0.58f) - 0.14f;
            if (angle < 0) angle += 360;
            float gap = angle < 75 ? 1 : ring;
            return Mathf.Min(gap, Polygon(point, new Vector2(-0.02f, 0.98f), new Vector2(-0.02f, 0.18f), new Vector2(0.58f, 0.58f)) - 0.04f,
                Stroke(point, new Vector2(0.54f, 0.12f), new Vector2(0.56f, 0.14f), 0.14f));
        });
        public static Sprite Back => Draw("back", point => Mathf.Min(Stroke(point, new Vector2(0.22f, 0.5f), new Vector2(-0.28f, 0), 0.13f), Stroke(point, new Vector2(0.22f, -0.5f), new Vector2(-0.28f, 0), 0.13f)));
        /* the one before, as on a music player: not the round arrow, which takes a turn back */
        public static Sprite Before => Draw("before", point => Mathf.Min(Stroke(point, new Vector2(-0.52f, 0.46f), new Vector2(-0.52f, -0.46f), 0.1f),
            Polygon(point, new Vector2(0.48f, 0.46f), new Vector2(-0.2f, 0), new Vector2(0.48f, -0.46f)) - 0.1f));
        /* takes the last digit away */
        public static Sprite Erase => Draw("erase", point => Mathf.Max(
            Polygon(point, new Vector2(-0.8f, 0), new Vector2(-0.34f, 0.46f), new Vector2(0.72f, 0.46f), new Vector2(0.72f, -0.46f), new Vector2(-0.34f, -0.46f)) - 0.12f,
            -Mathf.Min(Stroke(point, new Vector2(0, 0.22f), new Vector2(0.44f, -0.22f), 0.08f), Stroke(point, new Vector2(0, -0.22f), new Vector2(0.44f, 0.22f), 0.08f))));
        public static Sprite Tick => Draw("tick", point => Mathf.Min(Stroke(point, new Vector2(-0.5f, -0.02f), new Vector2(-0.14f, -0.4f), 0.14f), Stroke(point, new Vector2(-0.14f, -0.4f), new Vector2(0.52f, 0.42f), 0.14f)));
        public static Sprite Lock => Draw("lock", point =>
        {
            float shackle = Mathf.Max(Mathf.Abs((point - new Vector2(0, 0.2f)).magnitude - 0.34f) - 0.1f, 0.2f - point.y);
            float legs = Mathf.Min(Stroke(point, new Vector2(-0.34f, 0), new Vector2(-0.34f, 0.2f), 0.1f), Stroke(point, new Vector2(0.34f, 0), new Vector2(0.34f, 0.2f), 0.1f));
            float body = Mathf.Max(Box(point, new Vector2(0, -0.28f), new Vector2(0.58f, 0.42f), 0.14f), 0.12f - (point - new Vector2(0, -0.26f)).magnitude);
            return Mathf.Min(shackle, legs, body);
        });
        public static Sprite Star => Draw("star", point =>
        {
            var corners = new Vector2[10];
            for (int index = 0; index < 10; index++)
            {
                float angle = index * Mathf.PI / 5, reach = index % 2 == 0 ? 0.86f : 0.44f;
                corners[index] = new Vector2(Mathf.Sin(angle) * reach, Mathf.Cos(angle) * reach - 0.05f);
            }
            return Polygon(point, corners) - 0.08f;
        });
        public static Sprite Gear => Draw("gear", point =>
        {
            float angle = Mathf.Atan2(point.y, point.x), far = point.magnitude;
            float tooth = Mathf.Clamp(Mathf.Cos(angle * 8) * 3, -1, 1) * 0.1f;
            return Mathf.Max(far - 0.68f - tooth, 0.27f - far);
        });
    }
}
