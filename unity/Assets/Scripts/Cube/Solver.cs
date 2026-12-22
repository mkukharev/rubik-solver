using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* Solves a cube in few turns, for a cube that's only to be made whole again: about twenty for a 3x3, eleven at most
       for a 2x2, a half turn counted as one. It's nothing like the way that's taught (Teacher), has no reasons to give,
       and nobody could follow it in their head: it's for "Solve my cube" and for nothing else.

       A 3x3 is solved in two phases (Kociemba's way). The first brings it to where every piece is the right way round
       and the middle row's edges are in the middle row; from there the top, the bottom and half turns of the other
       sides finish it. Every way through the first phase is tried, shortest first, and for each the shortest second
       phase, until a way of few enough turns is found or the effort allowed is spent. A 2x2 is small enough that the
       shortest way is simply found: the corner at the bottom, back and left stays where it is, and only the top, the
       right and the front turn. */
    public static class Solver
    {
        const string faces = "URFDLB";
        /* a way of this many turns is short enough to stop looking for a shorter one */
        public const int Enough = 19;
        /* how many places are looked at before the best way found so far is taken: a second or so on a phone */
        public const long Effort = 6_000_000;

        public static List<Turn> Solve(CubeState state, long effort = Effort, int enough = Enough)
        {
            if (state.IsSolved) return new List<Turn>();
            var moves = state.Puzzle == Puzzle.Two ? two.Value.Solve(state) : three.Value.Solve(state, effort, enough);
            return moves.Select(move => new Turn(faces[move / 3], move % 3 + 1)).ToList();
        }

        /* Makes ready what the first solve needs (a few million small numbers), so it can be done before it's wanted. */
        public static void Ready(Puzzle puzzle) { if (puzzle == Puzzle.Two) _ = two.Value; else _ = three.Value; }

        static readonly Lazy<Three> three = new Lazy<Three>(() => new Three());
        static readonly Lazy<Two> two = new Lazy<Two>(() => new Two());

        /* --- pieces */

        /* The corners or the edges of a puzzle as slots, each with the stickers it has: the first is the one that tells
           which way round the piece in it is (a corner's on the top or the bottom; an edge's too, or in the middle row
           the one on the front or the back), the others follow round the same way in every slot. And where each side's
           quarter turn takes the piece in a slot, and how much it turns it round on the way. */
        sealed class Pieces
        {
            public readonly int[][] Slots;
            public readonly int Ways;
            readonly int[][] to = new int[6][], turned = new int[6][];
            readonly Puzzle puzzle;

            public Pieces(Puzzle puzzle, Place[] places)
            {
                this.puzzle = puzzle;
                Ways = places[0].Stickers;
                Slots = places.Select(place =>
                {
                    var stickers = puzzle.At(place).OrderBy(index => puzzle.NormalOf(index).Y != 0 ? 0 : puzzle.NormalOf(index).Z != 0 ? 1 : 2).ToArray();
                    if (stickers.Length == 3 && Handed(puzzle.NormalOf(stickers[0]), puzzle.NormalOf(stickers[1]), puzzle.NormalOf(stickers[2])) < 0)
                        (stickers[1], stickers[2]) = (stickers[2], stickers[1]);
                    return stickers;
                }).ToArray();
                var where = new Dictionary<int, (int slot, int position)>();
                for (int slot = 0; slot < Slots.Length; slot++)
                    for (int position = 0; position < Ways; position++) where[Slots[slot][position]] = (slot, position);
                for (int face = 0; face < 6; face++)
                {
                    var source = puzzle.Source(faces[face]);
                    var goes = new int[puzzle.Count];
                    for (int index = 0; index < puzzle.Count; index++) goes[source[index]] = index;
                    to[face] = new int[Slots.Length]; turned[face] = new int[Slots.Length];
                    for (int slot = 0; slot < Slots.Length; slot++) (to[face][slot], turned[face][slot]) = where[goes[Slots[slot][0]]];
                }
            }

            static int Handed(Place one, Place two, Place three) =>
                one.X * (two.Y * three.Z - two.Z * three.Y) - one.Y * (two.X * three.Z - two.Z * three.X) + one.Z * (two.X * three.Y - two.Y * three.X);

            /* a move is a side and how far: side * 3 + quarters - 1 */
            public void Make(int move, ref int[] piece, ref int[] way, ref int[] sparePiece, ref int[] spareWay)
            {
                int face = move / 3;
                for (int quarter = 0; quarter <= move % 3; quarter++)
                {
                    for (int slot = 0; slot < piece.Length; slot++)
                    {
                        int there = to[face][slot];
                        sparePiece[there] = piece[slot];
                        spareWay[there] = (way[slot] + turned[face][slot]) % Ways;
                    }
                    (piece, sparePiece) = (sparePiece, piece);
                    (way, spareWay) = (spareWay, way);
                }
            }

            /* Which piece is in each slot of a cube and which way round, the sides' colours being these. */
            public void Read(CubeState state, Colour[] sides, int[] piece, int[] way)
            {
                var homes = new Dictionary<int, int>();
                int Key(Func<int, Colour> colour, int slot) => Slots[slot].Sum(index => 1 << (int)colour(index));
                for (int slot = 0; slot < Slots.Length; slot++) homes[Key(index => sides[index / puzzle.Face], slot)] = slot;
                for (int slot = 0; slot < Slots.Length; slot++)
                {
                    if (!homes.TryGetValue(Key(index => state[index], slot), out int home)) throw new ArgumentException("a piece no cube has: " + state);
                    var first = sides[Slots[home][0] / puzzle.Face];
                    piece[slot] = home;
                    way[slot] = Array.FindIndex(Slots[slot], index => state[index] == first);
                }
            }
        }

        /* an order of things as one number, 0 for the order they come in, and back */
        static int Rank(int[] order, int from, int count)
        {
            int rank = 0;
            for (int index = 0; index < count; index++)
            {
                int smaller = 0;
                for (int later = index + 1; later < count; later++) if (order[from + later] < order[from + index]) smaller++;
                rank = rank * (count - index) + smaller;
            }
            return rank;
        }

        static void Order(int rank, int[] order, int from, int count, int first)
        {
            var digits = new int[count];
            for (int index = count - 1; index >= 0; index--) { digits[index] = rank % (count - index); rank /= count - index; }
            var left = Enumerable.Range(first, count).ToList();
            for (int index = 0; index < count; index++) { order[from + index] = left[digits[index]]; left.RemoveAt(digits[index]); }
        }

        /* which ways round as one number: the last piece's is known from the others', so it's left out */
        static int Number(int[] way, int count, int ways)
        {
            int number = 0;
            for (int slot = 0; slot < count; slot++) number = number * ways + way[slot];
            return number;
        }

        static void Ways(int number, int[] way, int count, int ways)
        {
            int sum = 0;
            for (int slot = count - 1; slot >= 0; slot--) { way[slot] = number % ways; sum += way[slot]; number /= ways; }
            if (count < way.Length) way[count] = (ways - sum % ways) % ways;
        }

        /* How far each pair of two numbers is from the pair it should be, when a move changes both: no way from there
           is shorter, which is what lets a search turn back early. */
        static byte[] Far(int firsts, int seconds, ushort[] first, ushort[] second, int moves, int home)
        {
            var far = new byte[firsts * seconds];
            for (int index = 0; index < far.Length; index++) far[index] = 255;
            var queue = new int[far.Length];
            int read = 0, written = 0;
            queue[written++] = home; far[home] = 0;
            while (read < written)
            {
                int at = queue[read++], one = at / seconds, other = at % seconds;
                for (int move = 0; move < moves; move++)
                {
                    int next = first[one * moves + move] * seconds + second[other * moves + move];
                    if (far[next] != 255) continue;
                    far[next] = (byte)(far[at] + 1);
                    queue[written++] = next;
                }
            }
            return far;
        }

        static ushort[] Table(int size, int moves, Func<int, int, int> after)
        {
            var table = new ushort[size * moves];
            for (int at = 0; at < size; at++) for (int move = 0; move < moves; move++) table[at * moves + move] = (ushort)after(at, move);
            return table;
        }

        /* --- the 3x3 */

        sealed class Three
        {
            const int Twists = 2187, Flips = 2048, Slices = 495, Orders = 40320, Fours = 24;
            /* the second phase's moves: the top and the bottom any way, the other sides only by halves */
            static readonly int[] halves = { 0, 1, 2, 9, 10, 11, 4, 7, 13, 16 };
            static readonly bool[] half = Enumerable.Range(0, 18).Select(move => halves.Contains(move)).ToArray();

            readonly Pieces corners, edges;
            readonly ushort[] twistMove, flipMove, sliceMove, cornerMove, edgeMove, fourMove;
            readonly byte[] twistFar, flipFar, cornerFar, edgeFar;
            /* which four of the twelve edge slots hold the middle row's edges, as a number, and back */
            readonly int[] sliceOf = new int[4096], slotsOf = new int[Slices];
            readonly int sliceHome;

            public Three()
            {
                var puzzle = Puzzle.Three;
                corners = new Pieces(puzzle, puzzle.Pieces.Where(place => place.Stickers == 3).ToArray());
                /* the middle row's edges last */
                edges = new Pieces(puzzle, puzzle.Pieces.Where(place => place.Stickers == 2).OrderBy(place => place.Y == 0 ? 1 : 0).ToArray());
                for (int mask = 0, number = 0; mask < 4096; mask++)
                {
                    int count = 0;
                    for (int bit = 0; bit < 12; bit++) count += mask >> bit & 1;
                    sliceOf[mask] = count == 4 ? number : -1;
                    if (count == 4) slotsOf[number++] = mask;
                }
                sliceHome = sliceOf[0xF00];

                int[] piece = new int[8], way = new int[8], sparePiece = new int[8], spareWay = new int[8];
                int[] edge = new int[12], flip = new int[12], spareEdge = new int[12], spareFlip = new int[12];
                twistMove = Table(Twists, 18, (at, move) => { Ways(at, way, 7, 3); corners.Make(move, ref piece, ref way, ref sparePiece, ref spareWay); return Number(way, 7, 3); });
                flipMove = Table(Flips, 18, (at, move) => { Ways(at, flip, 11, 2); edges.Make(move, ref edge, ref flip, ref spareEdge, ref spareFlip); return Number(flip, 11, 2); });
                sliceMove = Table(Slices, 18, (at, move) =>
                {
                    for (int slot = 0; slot < 12; slot++) edge[slot] = (slotsOf[at] >> slot & 1) == 1 ? 8 : 0;
                    edges.Make(move, ref edge, ref flip, ref spareEdge, ref spareFlip);
                    return Slice(edge);
                });
                cornerMove = Table(Orders, 10, (at, move) => { Order(at, piece, 0, 8, 0); corners.Make(halves[move], ref piece, ref way, ref sparePiece, ref spareWay); return Rank(piece, 0, 8); });
                edgeMove = Table(Orders, 10, (at, move) =>
                {
                    Order(at, edge, 0, 8, 0); Order(0, edge, 8, 4, 8);
                    edges.Make(halves[move], ref edge, ref flip, ref spareEdge, ref spareFlip);
                    return Rank(edge, 0, 8);
                });
                fourMove = Table(Fours, 10, (at, move) =>
                {
                    Order(0, edge, 0, 8, 0); Order(at, edge, 8, 4, 8);
                    edges.Make(halves[move], ref edge, ref flip, ref spareEdge, ref spareFlip);
                    return Rank(edge, 8, 4);
                });
                twistFar = Far(Twists, Slices, twistMove, sliceMove, 18, sliceHome);
                flipFar = Far(Flips, Slices, flipMove, sliceMove, 18, sliceHome);
                cornerFar = Far(Orders, Fours, cornerMove, fourMove, 10, 0);
                edgeFar = Far(Orders, Fours, edgeMove, fourMove, 10, 0);
            }

            int Slice(int[] edge)
            {
                int mask = 0;
                for (int slot = 0; slot < 12; slot++) if (edge[slot] >= 8) mask |= 1 << slot;
                return sliceOf[mask];
            }

            /* The same cube is looked at six ways at once: held as it is, tipped forward and tipped sideways (so each
               pair of opposite sides is the top and bottom once), and each of those backwards, from solved to mixed.
               A way found for any of them is a way for the cube, read back; and a cube that's awkward one way is
               often easy another, so short ways turn up much sooner. */
            public int[] Solve(CubeState state, long effort, int enough)
            {
                var search = new Search(this, effort, enough);
                var own = Enumerable.Range(0, 6).Select(side => state.Centre((Side)side)).ToArray();
                foreach (string hold in new[] { "", "x", "z" })
                {
                    var held = state.After(hold);
                    var sides = Enumerable.Range(0, 6).Select(side => held.Centre((Side)side)).ToArray();
                    /* the side that's in each place now, as the cube was first held */
                    var was = sides.Select(colour => Array.IndexOf(own, colour)).ToArray();
                    foreach (bool backwards in new[] { false, true })
                    {
                        var start = new Start { Was = was, Backwards = backwards };
                        corners.Read(held, sides, start.Piece, start.Way);
                        edges.Read(held, sides, start.Edge, start.Flip);
                        if (backwards) { Undone(start.Piece, start.Way, 3); Undone(start.Edge, start.Flip, 2); }
                        search.Add(start);
                    }
                }
                return search.Run();
            }

            /* the cube that the turns to this one, made backwards from solved, would solve */
            static void Undone(int[] piece, int[] way, int ways)
            {
                int[] pieces = (int[])piece.Clone(), turned = (int[])way.Clone();
                for (int slot = 0; slot < piece.Length; slot++) { piece[pieces[slot]] = slot; way[pieces[slot]] = (ways - turned[slot]) % ways; }
            }

            /* one of the ways the cube is looked at: its pieces, and how a way found for it is read back */
            sealed class Start
            {
                public readonly int[] Piece = new int[8], Way = new int[8], Edge = new int[12], Flip = new int[12];
                public int[] Was;
                public bool Backwards;
                public int Twist, Turned, Slice, Least;

                public int[] Read(IEnumerable<int> moves)
                {
                    var read = moves.Select(move => Was[move / 3] * 3 + (Backwards ? 2 - move % 3 : move % 3));
                    return (Backwards ? read.Reverse() : read).ToArray();
                }
            }

            /* one cube being solved: the tables above are everyone's, what's here is its own */
            sealed class Search
            {
                readonly Three tables;
                readonly int enough;
                /* a way that's short enough ends the search, but not before this little has been looked at: a cube a few
                   turns from solved has a much shorter way than the first one found */
                readonly long atLeast;
                long left;
                readonly List<Start> starts = new List<Start>();
                Start now;
                readonly int[] path = new int[40];
                int[] best;
                bool stop;

                public Search(Three tables, long effort, int enough) { this.tables = tables; left = effort; atLeast = effort - effort / 20; this.enough = enough; }

                public void Add(Start start)
                {
                    start.Twist = Number(start.Way, 7, 3); start.Turned = Number(start.Flip, 11, 2); start.Slice = tables.Slice(start.Edge);
                    start.Least = Math.Max(tables.twistFar[start.Twist * Slices + start.Slice], tables.flipFar[start.Turned * Slices + start.Slice]);
                    starts.Add(start);
                }

                /* first phases of one length for every way of looking, then of one more */
                public int[] Run()
                {
                    for (int first = starts.Min(start => start.Least); !stop && (best == null || first < best.Length); first++)
                        foreach (var start in starts)
                        {
                            if (stop || first < start.Least || best != null && first >= best.Length) continue;
                            now = start;
                            One(start.Twist, start.Turned, start.Slice, 0, first, -1);
                            if (best != null && best.Length <= enough && left <= atLeast) stop = true;
                            /* with too little effort allowed to find any way at all, it goes on until it has one */
                            if (stop && best == null) { stop = false; left = long.MaxValue; }
                        }
                    return best;
                }

                /* never the same side twice running, and of two opposite sides, which don't mind which goes first, one order only */
                static bool Idle(int face, int last) => face == last || face % 3 == last % 3 && face < last;

                void One(int twist, int flip, int slice, int depth, int togo, int last)
                {
                    if (togo == 0)
                    {
                        /* one that ends with a move of the second phase is a shorter first phase, met before */
                        if (depth == 0 || !half[path[depth - 1]]) Two(depth);
                        return;
                    }
                    for (int move = 0; move < 18 && !stop; move++)
                    {
                        int face = move / 3;
                        if (Idle(face, last)) continue;
                        int slid = tables.sliceMove[slice * 18 + move], twisted = tables.twistMove[twist * 18 + move];
                        if (tables.twistFar[twisted * Slices + slid] >= togo) continue;
                        int flipped = tables.flipMove[flip * 18 + move];
                        if (tables.flipFar[flipped * Slices + slid] >= togo) continue;
                        if (--left < 0) { stop = true; return; }
                        path[depth] = move;
                        One(twisted, flipped, slid, depth + 1, togo - 1, face);
                    }
                }

                void Two(int depth)
                {
                    int[] piece = (int[])now.Piece.Clone(), way = new int[8], sparePiece = new int[8], spareWay = new int[8];
                    int[] edge = (int[])now.Edge.Clone(), flip = new int[12], spareEdge = new int[12], spareFlip = new int[12];
                    for (int index = 0; index < depth; index++)
                    {
                        tables.corners.Make(path[index], ref piece, ref way, ref sparePiece, ref spareWay);
                        tables.edges.Make(path[index], ref edge, ref flip, ref spareEdge, ref spareFlip);
                    }
                    int corner = Rank(piece, 0, 8), around = Rank(edge, 0, 8), four = Rank(edge, 8, 4);
                    int most = Math.Min(best == null ? 30 : best.Length - 1, path.Length) - depth;
                    int least = Math.Max(tables.cornerFar[corner * Fours + four], tables.edgeFar[around * Fours + four]);
                    for (int second = least; second <= most && !stop; second++)
                    {
                        if (!Rest(corner, around, four, depth, second, depth > 0 ? path[depth - 1] / 3 : -1)) continue;
                        best = now.Read(path.Take(depth + second));
                        if (best.Length <= enough && left <= atLeast) stop = true;
                        return;
                    }
                }

                bool Rest(int corner, int around, int four, int depth, int togo, int last)
                {
                    if (togo == 0) return true;
                    for (int move = 0; move < 10; move++)
                    {
                        int face = halves[move] / 3;
                        if (Idle(face, last)) continue;
                        int fourth = tables.fourMove[four * 10 + move], cornered = tables.cornerMove[corner * 10 + move];
                        if (tables.cornerFar[cornered * Fours + fourth] >= togo) continue;
                        int edged = tables.edgeMove[around * 10 + move];
                        if (tables.edgeFar[edged * Fours + fourth] >= togo) continue;
                        if (--left < 0) { stop = true; return false; }
                        path[depth] = halves[move];
                        if (Rest(cornered, edged, fourth, depth + 1, togo - 1, face)) return true;
                    }
                    return false;
                }
            }
        }

        /* --- the 2x2 */

        sealed class Two
        {
            const int Orders = 5040, Twists = 729;
            readonly Pieces corners;
            readonly ushort[] orderMove, twistMove;
            readonly byte[] orderFar, twistFar;

            public Two()
            {
                var puzzle = Puzzle.Two;
                var stays = new Place(-1, -1, -1);
                /* the one that stays where it is comes last */
                corners = new Pieces(puzzle, puzzle.Pieces.OrderBy(place => place.Equals(stays) ? 1 : 0).ToArray());
                int[] piece = new int[8], way = new int[8], sparePiece = new int[8], spareWay = new int[8];
                /* the top, the right and the front: moves 0 to 8 */
                orderMove = Table(Orders, 9, (at, move) => { Order(at, piece, 0, 7, 0); piece[7] = 7; corners.Make(move, ref piece, ref way, ref sparePiece, ref spareWay); return Rank(piece, 0, 7); });
                twistMove = Table(Twists, 9, (at, move) => { Ways(at, way, 6, 3); way[7] = 0; way[6] = (3 - way.Take(6).Sum() % 3) % 3; corners.Make(move, ref piece, ref way, ref sparePiece, ref spareWay); return Number(way, 6, 3); });
                var none = new ushort[9];
                orderFar = Far(Orders, 1, orderMove, none, 9, 0);
                twistFar = Far(Twists, 1, twistMove, none, 9, 0);
            }

            public int[] Solve(CubeState state)
            {
                var puzzle = Puzzle.Two;
                /* The corner that stays says what colour three of the sides will be, and the other three are opposite those. */
                var sides = new Colour[6];
                foreach (int index in corners.Slots[7])
                {
                    int side = index / puzzle.Face;
                    sides[side] = state[index];
                    sides[(side + 3) % 6] = (Colour)(((int)state[index] + 3) % 6);
                }
                int[] piece = new int[8], way = new int[8];
                corners.Read(state, sides, piece, way);
                int order = Rank(piece, 0, 7), twist = Number(way, 6, 3);
                var path = new int[12];
                for (int togo = Math.Max(orderFar[order], twistFar[twist]); ; togo++)
                    if (Rest(order, twist, 0, togo, -1, path)) return path.Take(togo).ToArray();
            }

            bool Rest(int order, int twist, int depth, int togo, int last, int[] path)
            {
                if (togo == 0) return true;
                for (int move = 0; move < 9; move++)
                {
                    if (move / 3 == last) continue;
                    int ordered = orderMove[order * 9 + move], twisted = twistMove[twist * 9 + move];
                    if (orderFar[ordered] >= togo || twistFar[twisted] >= togo) continue;
                    path[depth] = move;
                    if (Rest(ordered, twisted, depth + 1, togo - 1, move / 3, path)) return true;
                }
                return false;
            }
        }
    }
}
