using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Cubewise.Cube
{
    /* The app always holds the cube with yellow on top, so a colour's number is also its side's on a solved cube. */
    public enum Colour { Yellow, Orange, Green, White, Red, Blue }
    public enum Side { Up, Right, Front, Down, Left, Back }

    /* A small cube's place, or a direction: x to the right, y up, z towards the child; each -1, 0 or 1. A 2x2 has no
       middle row, so its places are only -1 and 1. */
    public readonly struct Place : IEquatable<Place>
    {
        public readonly int X, Y, Z;
        public Place(int x, int y, int z) { X = x; Y = y; Z = z; }
        public int Axis(int axis) => axis == 0 ? X : axis == 1 ? Y : Z;
        /* how many stickers a small cube here has: 1 a centre, 2 an edge, 3 a corner (on a 2x2, every one) */
        public int Stickers => Math.Abs(X) + Math.Abs(Y) + Math.Abs(Z);
        public bool Equals(Place other) => X == other.X && Y == other.Y && Z == other.Z;
        public override bool Equals(object other) => other is Place place && Equals(place);
        public override int GetHashCode() => (X + 1) * 9 + (Y + 1) * 3 + Z + 1;
        public override string ToString() => $"({X},{Y},{Z})";
    }

    /* A turn of one side (U R F D L B) or of the whole cube (x y z, which follow R, U and F). Quarters is 1
       (clockwise, looking at that side), 2, or 3 (the other way, written with a '). */
    public readonly struct Turn : IEquatable<Turn>
    {
        public readonly char Letter;
        public readonly int Quarters;
        public Turn(char letter, int quarters = 1) { Letter = letter; Quarters = ((quarters % 4) + 4) % 4; }
        public Turn Back => new Turn(Letter, 4 - Quarters);
        public bool WholeCube => Letter == 'x' || Letter == 'y' || Letter == 'z';
        public bool Equals(Turn other) => Letter == other.Letter && Quarters == other.Quarters;
        public override bool Equals(object other) => other is Turn turn && Equals(turn);
        public override int GetHashCode() => Letter * 4 + Quarters;
        public override string ToString() => Letter + (Quarters == 2 ? "2" : Quarters == 3 ? "'" : Quarters == 0 ? "0" : "");

        /* 0 for x, 1 for y, 2 for z: the line it turns about */
        public int Axis => "RLx".IndexOf(Letter) >= 0 ? 0 : "UDy".IndexOf(Letter) >= 0 ? 1 : 2;
        /* 1 if clockwise is seen from the axis's positive end, else -1 */
        public int Sign => "LDB".IndexOf(Letter) >= 0 ? -1 : 1;
        public bool Moves(Place place) => WholeCube || place.Axis(Axis) == Sign;

        /* The turn a finger asks for when it pushes a sticker (the one at this place, facing along normal) one way along
           the side it's on: the row or column the sticker is in goes that way, round the cube. So a side is turned by
           pushing the stickers round its rim, never the ones on its own face. A middle row stays put: pushed sideways,
           it takes the whole cube round with it, which is what a child pushing it means; pushed up or down it's null,
           as the cube never goes head over heels (yellow stays on top). */
        public static Turn? Pushed(Place place, Place normal, Place pull)
        {
            /* the line it turns about: normal x pull, counterclockwise seen from where that points */
            var about = new Place(normal.Y * pull.Z - normal.Z * pull.Y, normal.Z * pull.X - normal.X * pull.Z, normal.X * pull.Y - normal.Y * pull.X);
            int line = about.X != 0 ? 0 : about.Y != 0 ? 1 : 2, layer = place.Axis(line);
            if (layer == 0) return line == 1 ? new Turn('y', about.Y > 0 ? 3 : 1) : (Turn?)null;
            return new Turn((layer > 0 ? "RUF" : "LDB")[line], about.Axis(line) * layer > 0 ? 3 : 1);
        }

        static readonly Place[] ways = { new Place(1, 0, 0), new Place(-1, 0, 0), new Place(0, 1, 0), new Place(0, -1, 0), new Place(0, 0, 1), new Place(0, 0, -1) };

        /* How a finger makes this turn on the cube as it's seen (the front, the top, and the right side, or the left one):
           the sticker to press and the sticker to slide to, at the two ends of one row. On the front where that can be,
           as it's the biggest; a turn of the front or the back is made on the top. Null for a turn of the whole cube,
           which no row makes. */
        public (int from, int to)? Slide(Puzzle puzzle, bool fromLeft)
        {
            if (WholeCube) return null;
            var wanted = new Turn(Letter, Quarters == 3 ? 3 : 1);
            foreach (var side in new[] { Side.Front, Side.Up, fromLeft ? Side.Left : Side.Right })
                foreach (var pull in ways)
                {
                    int from = -1, to = -1;
                    for (int index = (int)side * puzzle.Face; index < (int)side * puzzle.Face + puzzle.Face; index++)
                    {
                        Place place = puzzle.PlaceOf(index), normal = puzzle.NormalOf(index);
                        if (pull.X * normal.X + pull.Y * normal.Y + pull.Z * normal.Z != 0 || !wanted.Equals(Pushed(place, normal, pull))) continue;
                        int along = place.X * pull.X + place.Y * pull.Y + place.Z * pull.Z;
                        if (along < 0) from = index;
                        if (along > 0) to = index;
                    }
                    if (from >= 0 && to >= 0) return (from, to);
                }
            return null;
        }

        /* "R U R' U2" as quarter turns, which is how they're shown and counted: a half turn is two */
        public static List<Turn> Read(string text)
        {
            var turns = new List<Turn>();
            foreach (var word in text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if ("URFDLBxyz".IndexOf(word[0]) < 0 || word.Length > 2) throw new FormatException($"not a turn: {word}");
                if (word.EndsWith("2")) { turns.Add(new Turn(word[0])); turns.Add(new Turn(word[0])); }
                else turns.Add(new Turn(word[0], word.EndsWith("'") ? 3 : 1));
            }
            return turns;
        }

        /* the shortest way to turn it clockwise so many quarters, as quarter turns */
        public static List<Turn> Times(char letter, int quarters)
        {
            quarters = ((quarters % 4) + 4) % 4;
            if (quarters == 3) return new List<Turn> { new Turn(letter, 3) };
            return Enumerable.Repeat(new Turn(letter), quarters).ToList();
        }
    }

    /* The shape of a cube of some size: where each of its stickers is, and where each turn takes it. Stickers are read
       side after side, each left to right and top to bottom looking straight at it (the top as seen with the front
       nearest, the bottom likewise). */
    public sealed class Puzzle
    {
        public static readonly Puzzle Three = new Puzzle(3), Two = new Puzzle(2);

        /* rows a side, stickers a side, stickers in all */
        public readonly int Size, Face, Count;
        readonly Place[] places, normals;
        readonly Dictionary<(Place, Place), int> indexes = new Dictionary<(Place, Place), int>();
        readonly Dictionary<char, int[]> sources = new Dictionary<char, int[]>();
        public readonly Place[] Pieces;
        public readonly CubeState Solved;

        Puzzle(int size)
        {
            Size = size; Face = size * size; Count = 6 * Face;
            places = new Place[Count]; normals = new Place[Count];
            for (int side = 0; side < 6; side++)
                for (int row = 0; row < size; row++)
                    for (int column = 0; column < size; column++)
                    {
                        int across = From(column), down = From(row);
                        Place place, normal;
                        switch ((Side)side)
                        {
                            case Side.Up: place = new Place(across, 1, down); normal = new Place(0, 1, 0); break;
                            case Side.Right: place = new Place(1, -down, -across); normal = new Place(1, 0, 0); break;
                            case Side.Front: place = new Place(across, -down, 1); normal = new Place(0, 0, 1); break;
                            case Side.Down: place = new Place(across, -1, -down); normal = new Place(0, -1, 0); break;
                            case Side.Left: place = new Place(-1, -down, across); normal = new Place(-1, 0, 0); break;
                            default: place = new Place(-across, -down, -1); normal = new Place(0, 0, -1); break;
                        }
                        int index = Index((Side)side, row, column);
                        places[index] = place; normals[index] = normal;
                        indexes[(place, normal)] = index;
                    }
            foreach (char letter in "URFDLBxyz")
            {
                var turn = new Turn(letter);
                var source = new int[Count];
                for (int index = 0; index < Count; index++)
                {
                    if (!turn.Moves(places[index])) { source[index] = index; continue; }
                    source[indexes[(Quarter(places[index], turn), Quarter(normals[index], turn))]] = index;
                }
                sources[letter] = source;
            }
            Pieces = places.Distinct().ToArray();
            Solved = new CubeState(this, Enumerable.Range(0, Count).Select(index => (Colour)(index / Face)).ToArray());
        }

        /* a row's or a column's place, counted from the middle: -1, 0, 1, or on a 2x2 -1, 1 */
        int From(int row) => Size % 2 == 1 || row < Size / 2 ? row - Size / 2 : row - Size / 2 + 1;

        /* where a place goes in one clockwise quarter */
        static Place Quarter(Place place, Turn turn)
        {
            int sign = turn.Sign;
            if (turn.Axis == 0) return new Place(place.X, sign * place.Z, -sign * place.Y);
            if (turn.Axis == 1) return new Place(-sign * place.Z, place.Y, sign * place.X);
            return new Place(sign * place.Y, -sign * place.X, place.Z);
        }

        /* the cube a saved one is, by how many stickers it has */
        public static Puzzle Of(int count) => count == Two.Count ? Two : count == Three.Count ? Three : throw new ArgumentException($"no cube has {count} stickers");

        public int Index(Side side, int row, int column) => (int)side * Face + row * Size + column;
        public int Index(Place place, Place normal) => indexes.TryGetValue((place, normal), out int index) ? index : -1;
        public Place PlaceOf(int index) => places[index];
        public Place NormalOf(int index) => normals[index];
        /* the stickers of the small cube at a place */
        public IEnumerable<int> At(Place place) => Enumerable.Range(0, Count).Where(index => places[index].Equals(place));
        internal int[] Source(char letter) => sources[letter];

        /* A 3x3's middles never move, and say what colour their side will be. A 2x2 has none. */
        public bool Middles => Size % 2 == 1;
        public int Middle(Side side) => Middles ? (int)side * Face + Face / 2 : throw new InvalidOperationException("a 2x2 has no middles");
        public bool IsMiddle(int index) => Middles && index % Face == Face / 2;

        /* mixed by this many random turns, held as always */
        public CubeState Mixed(Random random, int turns = 30)
        {
            var state = Solved;
            char last = ' ';
            for (int count = 0; count < turns; count++)
            {
                char letter;
                do letter = "URFDLB"[random.Next(6)]; while (letter == last);
                last = letter;
                state = state.After(new Turn(letter, random.Next(1, 4)));
            }
            return state;
        }
    }

    /* The stickers of a cube, in its puzzle's order. Never changed once made. */
    public sealed class CubeState : IEquatable<CubeState>
    {
        public readonly Puzzle Puzzle;
        readonly Colour[] stickers;

        public CubeState(Puzzle puzzle, Colour[] stickers)
        {
            if (stickers.Length != puzzle.Count) throw new ArgumentException($"a {puzzle.Size}x{puzzle.Size} cube has {puzzle.Count} stickers");
            Puzzle = puzzle;
            this.stickers = stickers;
        }
        /* the puzzle it is, by how many stickers there are */
        public CubeState(Colour[] stickers) : this(Puzzle.Of(stickers.Length), stickers) { }

        public int Count => stickers.Length;
        public Colour this[int index] => stickers[index];
        public Colour this[Side side, int row, int column] => stickers[Puzzle.Index(side, row, column)];
        /* a 3x3's middle; a 2x2 has none */
        public Colour Centre(Side side) => stickers[Puzzle.Middle(side)];
        public Colour[] Copy() => (Colour[])stickers.Clone();

        public CubeState After(Turn turn)
        {
            var now = stickers;
            var source = Puzzle.Source(turn.Letter);
            for (int quarter = 0; quarter < turn.Quarters; quarter++)
            {
                var next = new Colour[now.Length];
                for (int index = 0; index < now.Length; index++) next[index] = now[source[index]];
                now = next;
            }
            return new CubeState(Puzzle, now);
        }

        public CubeState After(IEnumerable<Turn> turns) => turns.Aggregate(this, (state, turn) => state.After(turn));
        public CubeState After(string turns) => After(Turn.Read(turns));

        public HashSet<Colour> PieceAt(Place place) => new HashSet<Colour>(Puzzle.At(place).Select(index => stickers[index]));

        /* where the piece with just these colours is */
        public Place Find(params Colour[] colours)
        {
            foreach (var place in Puzzle.Pieces)
                if (place.Stickers == colours.Length && PieceAt(place).SetEquals(colours)) return place;
            throw new ArgumentException("no such piece: " + string.Join(" ", colours));
        }

        /* every side one colour, whichever way it's held */
        public bool IsSolved
        {
            get
            {
                int face = Puzzle.Face;
                for (int index = 0; index < stickers.Length; index++) if (stickers[index] != stickers[index / face * face]) return false;
                return true;
            }
        }

        /* The same cube held one chosen way, so that two holds of one cube compare equal (yellow stays on top): a 3x3 with
           green in front, and a 2x2, which has no middle to go by, as the first of its four holds in the order of their
           letters. */
        public CubeState Canonical()
        {
            if (!Puzzle.Middles)
            {
                var first = this;
                var held = this;
                for (int hold = 1; hold < 4; hold++)
                {
                    held = held.After(new Turn('y'));
                    if (string.CompareOrdinal(held.ToString(), first.ToString()) < 0) first = held;
                }
                return first;
            }
            var state = this;
            for (int hold = 0; hold < 4 && state.Centre(Side.Front) != Colour.Green; hold++) state = state.After(new Turn('y'));
            return state;
        }

        public bool Equals(CubeState other) => other != null && stickers.SequenceEqual(other.stickers);
        public override bool Equals(object other) => Equals(other as CubeState);
        public override int GetHashCode() { int hash = 17; foreach (var colour in stickers) hash = unchecked(hash * 31 + (int)colour); return hash; }

        /* a letter a sticker (YOGWRB), side after side: how a cube is saved */
        public override string ToString()
        {
            var text = new StringBuilder();
            foreach (var colour in stickers) text.Append("YOGWRB"[(int)colour]);
            return text.ToString();
        }
        public static CubeState Read(string text) => new CubeState(text.Select(letter => (Colour)"YOGWRB".IndexOf(letter)).ToArray());
    }
}
