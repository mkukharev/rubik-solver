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
       same piece twice; and last, a cube no turning can solve, because a piece was put back twisted, flipped or swapped.
       A 2x2 is held any way, has only corners, and any of them can go anywhere: only a twisted one can't be. */
    public static class Checker
    {
        static readonly Dictionary<(Puzzle, int), Dictionary<int, Place>> homes = new Dictionary<(Puzzle, int), Dictionary<int, Place>>();

        /* where each piece with so many stickers is on a solved cube, by its colours */
        static Dictionary<int, Place> Homes(Puzzle puzzle, int stickers)
        {
            lock (homes)
            {
                if (!homes.TryGetValue((puzzle, stickers), out var found))
                    homes[(puzzle, stickers)] = found = puzzle.Pieces.Where(place => place.Stickers == stickers).ToDictionary(place => Key(puzzle.Solved, place), place => place);
                return found;
            }
        }

        static int Key(CubeState state, Place place) => state.PieceAt(place).Sum(colour => 1 << (int)colour);

        public static Problem Check(CubeState state)
        {
            var puzzle = state.Puzzle;
            for (int colour = 0; colour < 6; colour++)
            {
                var mine = Enumerable.Range(0, puzzle.Count).Where(index => state[index] == (Colour)colour).ToArray();
                if (mine.Length > puzzle.Face) return new Problem { Say = "many", Colours = new[] { (Colour)colour }, Number = mine.Length, Stickers = mine };
            }
            foreach (int stickers in puzzle.Middles ? new[] { 2, 3 } : new[] { 3 })
            {
                var homes = Homes(puzzle, stickers);
                var seen = new Dictionary<int, Place>();
                foreach (var place in puzzle.Pieces.Where(place => place.Stickers == stickers))
                {
                    int key = Key(state, place);
                    var here = puzzle.At(place).ToArray();
                    if (!homes.ContainsKey(key) || (stickers == 3 && !RightWayRound(state, place, homes[key]))) return new Problem { Say = "piece", Stickers = here };
                    if (seen.TryGetValue(key, out var twin)) return new Problem { Say = "twice", Stickers = here.Concat(puzzle.At(twin)).ToArray() };
                    seen[key] = place;
                }
            }
            if (CornerTwists(state) % 3 != 0) return new Problem { Say = "twisted" };
            if (!puzzle.Middles) return null;
            if (EdgeFlips(state) % 2 != 0) return new Problem { Say = "flipped" };
            if (Odd(state, Homes(puzzle, 3)) != Odd(state, Homes(puzzle, 2))) return new Problem { Say = "swapped" };
            return null;
        }

        /* a corner's stickers going round clockwise, from its top or bottom one */
        static int[] Clockwise(Puzzle puzzle, Place place)
        {
            int Sticker(int x, int y, int z) => puzzle.Index(place, new Place(x, y, z));
            int top = Sticker(0, place.Y, 0), side = Sticker(place.X, 0, 0), front = Sticker(0, 0, place.Z);
            return place.X * place.Y * place.Z > 0 ? new[] { top, side, front } : new[] { top, front, side };
        }

        /* the right three colours may still go round the wrong way, as on no real corner */
        static bool RightWayRound(CubeState state, Place place, Place home)
        {
            var colours = Clockwise(state.Puzzle, place).Select(index => state[index]).ToArray();
            var right = Clockwise(state.Puzzle, home).Select(index => state.Puzzle.Solved[index]).ToArray();
            int start = Array.IndexOf(right, colours[0]);
            return start >= 0 && colours[1] == right[(start + 1) % 3] && colours[2] == right[(start + 2) % 3];
        }

        static int CornerTwists(CubeState state) => state.Puzzle.Pieces.Where(place => place.Stickers == 3).Sum(place =>
            Array.FindIndex(Clockwise(state.Puzzle, place), index => state[index] == Colour.Yellow || state[index] == Colour.White));

        /* an edge's main sticker: its yellow or white one, else its green or blue one; main places: top and bottom, else
           front and back. Flipped is the main sticker not in the main place. */
        static int EdgeFlips(CubeState state) => state.Puzzle.Pieces.Where(place => place.Stickers == 2).Count(place =>
        {
            int main = place.Y != 0 ? state.Puzzle.Index(place, new Place(0, place.Y, 0)) : state.Puzzle.Index(place, new Place(0, 0, place.Z));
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
