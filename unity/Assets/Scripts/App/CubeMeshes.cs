using System.Collections.Generic;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* The cube's shapes, made here: the small cube with soft edges, its sticker, and the arrows that show a turn. The
       cube's own space has z towards the child (Place); Unity's has it away, so z changes sign on the way. */
    public static class CubeMeshes
    {
        public static Vector3 ToUnity(Place place) => new Vector3(place.X, place.Y, -place.Z);

        static Mesh body, sticker, ground, card;

        /* a cube 0.98 wide with its edges rounded */
        public static Mesh Body
        {
            get
            {
                if (body) return body;
                const int steps = 10;
                const float half = 0.49f, radius = 0.09f;
                var points = new List<Vector3>(); var normals = new List<Vector3>(); var triangles = new List<int>();
                foreach (var normal in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
                {
                    var across = new Vector3(normal.y, normal.z, normal.x);
                    var up = Vector3.Cross(normal, across);
                    int first = points.Count;
                    for (int row = 0; row <= steps; row++)
                        for (int column = 0; column <= steps; column++)
                        {
                            var point = (normal + across * Spread(column, steps) + up * Spread(row, steps)) * half;
                            var inner = new Vector3(Mathf.Clamp(point.x, -half + radius, half - radius), Mathf.Clamp(point.y, -half + radius, half - radius), Mathf.Clamp(point.z, -half + radius, half - radius));
                            var outward = (point - inner).normalized;
                            points.Add(inner + outward * radius); normals.Add(outward);
                            if (row == steps || column == steps) continue;
                            int corner = first + row * (steps + 1) + column;
                            triangles.AddRange(new[] { corner, corner + 1, corner + steps + 2, corner, corner + steps + 2, corner + steps + 1 });
                        }
                }
                return body = Make("body", points, normals, triangles);
            }
        }

        /* more of the grid's lines near the edges, where it's round */
        static float Spread(int index, int steps)
        {
            float part = index / (float)steps * 2 - 1;
            return Mathf.Sign(part) * (1 - Mathf.Pow(1 - Mathf.Abs(part), 1.7f));
        }

        /* A tile lying on its back, facing up: a rounded square, a little domed, so the lamps slide over it as it turns,
           with its edge sloping down to the plastic. */
        public static Mesh Sticker
        {
            get
            {
                if (sticker) return sticker;
                const float half = 0.425f, radius = 0.12f, slope = 0.034f, high = 0.034f;
                const int each = 9, around = 4 * each;
                var points = new List<Vector3> { new Vector3(0, high, 0) }; var normals = new List<Vector3> { Vector3.up }; var triangles = new List<int>();
                /* the top's edge, then the foot of the slope */
                for (int ring = 0; ring < 2; ring++)
                    for (int corner = 0; corner < 4; corner++)
                        for (int step = 0; step < each; step++)
                        {
                            float angle = (corner * 90 + step * 90f / (each - 1)) * Mathf.Deg2Rad;
                            float right = corner == 0 || corner == 3 ? 1 : -1, forward = corner < 2 ? 1 : -1;
                            var outward = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
                            var centre = new Vector3(right * (half - radius), 0, forward * (half - radius));
                            points.Add(centre + outward * (ring == 0 ? radius - slope : radius) + Vector3.up * (ring == 0 ? high : 0));
                            normals.Add((Vector3.up + outward * (ring == 0 ? 0.12f : 2.2f)).normalized);
                        }
                for (int index = 0; index < around; index++)
                {
                    int top = 1 + index, next = 1 + (index + 1) % around, foot = top + around, nextFoot = next + around;
                    triangles.AddRange(new[] { 0, next, top, top, next, nextFoot, top, nextFoot, foot });
                }
                return sticker = Make("sticker", points, normals, triangles);
            }
        }

        /* the ground under the cube, for its shadow to lie on */
        public static Mesh Ground
        {
            get
            {
                if (ground) return ground;
                const float half = 2.9f;
                ground = Make("ground", new List<Vector3> { new Vector3(-half, 0, -half), new Vector3(-half, 0, half), new Vector3(half, 0, half), new Vector3(half, 0, -half) },
                    new List<Vector3> { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, new List<int> { 0, 1, 2, 0, 2, 3 });
                ground.SetUVs(0, new List<Vector2> { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) });
                return ground;
            }
        }

        /* An arrow that goes the way a turn goes, written into a mesh: a band close round the layer, on the part of it
           nearest the viewer. It lies over the very stickers a finger pushes to make that turn, and never as a ring on a
           side's own face: a finger following a ring there would push other rows. "Wider" makes the white edge behind
           it; "shift" is how many degrees along it has slid. */
        public static void Arrow(Mesh mesh, Turn turn, Vector3 viewer, float wider, float shift)
        {
            var axis = Axis(turn);
            float way = Spin(turn) > 0 ? 1 : -1;
            var points = new List<Vector3>(); var triangles = new List<int>();
            var towards = Vector3.ProjectOnPlane(viewer, axis).normalized;
            float sweep = 128, head = 27, from = shift - sweep / 2;
            /* the edge lies just under the arrow */
            float under = wider > 0 ? 0.02f : 0;
            float thick = 0.2f + wider, wing = 0.48f + wider * 2, ends = wider * 32;
            Vector3 At(float angle, float off)
            {
                var outward = Quaternion.AngleAxis(angle * way, axis) * towards;
                float reach = (turn.WholeCube ? 1.95f : 1.66f) - under;
                reach /= Mathf.Pow(Mathf.Pow(Mathf.Abs(outward.x), 6) + Mathf.Pow(Mathf.Abs(outward.y), 6) + Mathf.Pow(Mathf.Abs(outward.z), 6), 1 / 6f);
                return axis * (turn.WholeCube ? 0 : turn.Sign) + outward * reach + axis * off;
            }
            void Strip(float first, float last, int steps, System.Func<float, float> half)
            {
                for (int step = 0; step <= steps; step++)
                {
                    float part = step / (float)steps, angle = Mathf.Lerp(first, last, part);
                    points.Add(At(angle, -half(part))); points.Add(At(angle, half(part)));
                    if (step == 0) continue;
                    int corner = points.Count - 4;
                    triangles.AddRange(new[] { corner, corner + 1, corner + 2, corner + 1, corner + 3, corner + 2 });
                }
            }
            Strip(from - ends, from + sweep - head, 44, _ => thick);
            Strip(from + sweep - head - ends, from + sweep + ends * 1.8f, 14, part => wing * (1 - part));
            mesh.Clear();
            mesh.SetVertices(points); mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
        }

        /* a square to hang a picture on, one wide */
        public static Mesh Card
        {
            get
            {
                if (card) return card;
                card = Make("card", new List<Vector3> { new Vector3(-0.5f, -0.5f, 0), new Vector3(-0.5f, 0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(0.5f, -0.5f, 0) },
                    new List<Vector3> { Vector3.back, Vector3.back, Vector3.back, Vector3.back }, new List<int> { 0, 1, 2, 0, 2, 3 });
                card.SetUVs(0, new List<Vector2> { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) });
                return card;
            }
        }

        /* The line a finger leaves as it slides, written into a mesh: it lies flat on what the finger slides over ("up" is
           the way out of that), from where the finger pressed to where it is, with an arrow's head there. "Wider" makes
           the white edge behind it. */
        public static void Line(Mesh mesh, Vector3 from, Vector3 to, Vector3 up, float wider)
        {
            mesh.Clear();
            var along = to - from;
            float length = along.magnitude;
            if (length < 0.03f) return;
            along /= length;
            var across = Vector3.Cross(up, along).normalized;
            float thick = 0.1f + wider, wing = 0.27f + wider * 1.7f;
            Vector3 start = from - along * wider, neck = to - along * wider;
            var points = new List<Vector3> { start + across * thick, start - across * thick, to + across * thick, to - across * thick,
                neck + across * wing, neck - across * wing, to + along * (0.4f + wider * 1.6f) };
            var middles = new List<Vector2>();
            for (int index = 0; index < points.Count; index++) middles.Add(new Vector2(0.5f, 0.5f));
            mesh.SetVertices(points); mesh.SetUVs(0, middles); mesh.SetTriangles(new List<int> { 0, 1, 2, 1, 3, 2, 4, 5, 6 }, 0);
            mesh.RecalculateBounds();
        }

        public static Vector3 Axis(Turn turn) => turn.Axis == 0 ? Vector3.right : turn.Axis == 1 ? Vector3.up : Vector3.back;
        /* degrees about that axis, as Unity counts them, the short way round */
        public static float Spin(Turn turn) => (turn.Quarters == 3 ? -90 : turn.Quarters * 90) * turn.Sign;

        static Mesh Make(string name, List<Vector3> points, List<Vector3> normals, List<int> triangles)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
