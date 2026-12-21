using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* What's wrong with a cube typed in from a real one. Say names the line (check.<Say>), Stickers are the ones to look at. */
    public sealed class Problem
    {
        public string Say;
        public Colour[] Colours = Array.Empty<Colour>();
        public int Number;
        public int[] Stickers = Array.Empty<int>();
    }

    /* Finds the first thing wrong with a cube held as always (yellow on top, green in front), so a child has one thing to fix at a time: a miscounted colour, a piece no cube has, the
       same piece twice; and last, a cube no turning can solve, because a piece was put back twisted, flipped or swapped. */
    public static class Checker
    {
        static readonly Dictionary<int, Place> edgeHomes = Homes(2), cornerHomes = Homes(3);

        static Dictionary<int, Place> Homes(int stickers) => CubeState.Pieces.Where(place => place.Stickers == stickers)
            .ToDictionary(place => Key(CubeState.Solved, place), place => place);

        static int Key(CubeState state, Place place) => state.PieceAt(place).Sum(colour => 1 << (int)colour);

        public static Problem Check(CubeState state)
        {
            for (int colour = 0; colour < 6; colour++)
            {
                var mine = Enumerable.Range(0, CubeState.Count).Where(index => state[index] == (Colour)colour).ToArray();
                if (mine.Length > 9) return new Problem { Say = "many", Colours = new[] { (Colour)colour }, Number = mine.Length, Stickers = mine };
            }
            foreach (int stickers in new[] { 2, 3 })
            {
                var homes = stickers == 2 ? edgeHomes : cornerHomes;
                var seen = new Dictionary<int, Place>();
                foreach (var place in CubeState.Pieces.Where(place => place.Stickers == stickers))
                {
                    int key = Key(state, place);
                    var here = CubeState.At(place).ToArray();
                    if (!homes.ContainsKey(key) || (stickers == 3 && !RightWayRound(state, place, homes[key]))) return new Problem { Say = "piece", Stickers = here };
                    if (seen.TryGetValue(key, out var twin)) return new Problem { Say = "twice", Stickers = here.Concat(CubeState.At(twin)).ToArray() };
                    seen[key] = place;
                }
            }
            if (CornerTwists(state) % 3 != 0) return new Problem { Say = "twisted" };
            if (EdgeFlips(state) % 2 != 0) return new Problem { Say = "flipped" };
            if (Odd(state, cornerHomes) != Odd(state, edgeHomes)) return new Problem { Say = "swapped" };
            return null;
        }

        /* a corner's stickers going round clockwise, from its top or bottom one */
        static int[] Clockwise(Place place)
        {
            int Sticker(int x, int y, int z) => CubeState.Index(place, new Place(x, y, z));
            int top = Sticker(0, place.Y, 0), side = Sticker(place.X, 0, 0), front = Sticker(0, 0, place.Z);
            return place.X * place.Y * place.Z > 0 ? new[] { top, side, front } : new[] { top, front, side };
        }

        /* the right three colours may still go round the wrong way, as on no real corner */
        static bool RightWayRound(CubeState state, Place place, Place home)
        {
            var colours = Clockwise(place).Select(index => state[index]).ToArray();
            var right = Clockwise(home).Select(index => CubeState.Solved[index]).ToArray();
            int start = Array.IndexOf(right, colours[0]);
            return start >= 0 && colours[1] == right[(start + 1) % 3] && colours[2] == right[(start + 2) % 3];
        }

        static int CornerTwists(CubeState state) => CubeState.Pieces.Where(place => place.Stickers == 3).Sum(place =>
            Array.FindIndex(Clockwise(place), index => state[index] == Colour.Yellow || state[index] == Colour.White));

        /* an edge's main sticker: its yellow or white one, else its green or blue one; main places: top and bottom, else
           front and back. Flipped is the main sticker not in the main place. */
        static int EdgeFlips(CubeState state) => CubeState.Pieces.Where(place => place.Stickers == 2).Count(place =>
        {
            int main = place.Y != 0 ? CubeState.Index(place, new Place(0, place.Y, 0)) : CubeState.Index(place, new Place(0, 0, place.Z));
            var colours = state.PieceAt(place);
            bool topped = colours.Contains(Colour.Yellow) || colours.Contains(Colour.White);
            var colour = state[main];
            return topped ? colour != Colour.Yellow && colour != Colour.White : colour != Colour.Green && colour != Colour.Blue;
        });

        static bool Odd(CubeState state, Dictionary<int, Place> homes)
        {
            var left = new HashSet<Place>(homes.Values);
            bool odd = false;
            while (left.Count > 0)
            {
                var start = left.First();
                int length = 0;
                for (var place = start; left.Remove(place); place = homes[Key(state, place)]) length++;
                if (length % 2 == 0) odd = !odd;
            }
            return odd;
        }
    }
}
