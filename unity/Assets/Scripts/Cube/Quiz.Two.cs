using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* The 2x2's questions. With no middles, what a child has to see is which pieces belong together: the colours a piece
       shares with the pieces already in. */
    public static partial class Quiz
    {
        static readonly Colour[] colours = { Colour.Yellow, Colour.Orange, Colour.Green, Colour.White, Colour.Red, Colour.Blue };

        static Question TwoAsk(int lesson, int number, Random random)
        {
            bool wantYes = random.Next(2) == 0;
            switch (Course.Two.StageOf(lesson))
            {
                case null: return TwoMeet(number, random);
                case Stage.FirstCorner: return number % 2 == 0 ? TwoWhiteOnTop(random) : TwoDown(wantYes, random);
                case Stage.WhiteSide: return number % 2 == 0 ? TwoBeside(random) : TwoAbove(wantYes, random);
                case Stage.CornerPlaces: return number % 2 == 0 ? TwoPlaced(wantYes, random) : TwoWhich(random);
                default: return Twist(wantYes, random, Stage.CornerTwist);
            }
        }

        /* the stickers of these pieces, if any of them can be seen without turning the cube */
        static int[] Seen(CubeState state, IEnumerable<Place> places)
        {
            var stickers = Stickers(state, places.ToArray());
            return stickers.Any(index => InView(state, index)) ? stickers : Array.Empty<int>();
        }

        /* Every piece is a corner, and a piece is known by its colours: the corners with one of them, then the one corner
           with two. */
        static Question TwoMeet(int number, Random random)
        {
            while (true)
            {
                var state = Puzzle.Two.Mixed(random);
                if (number % 2 == 0)
                {
                    var colour = colours[random.Next(6)];
                    var right = Seen(state, state.Puzzle.Pieces.Where(place => state.PieceAt(place).Contains(colour)));
                    if (right.Length == 0) continue;
                    return new Question { Say = "two.tap", Why = "two.tap", Colours = new[] { colour }, State = state, Taps = new HashSet<int>(right), Glow = right };
                }
                var piece = state.Puzzle.Pieces[random.Next(8)];
                var two = state.PieceAt(piece).OrderBy(_ => random.Next()).Take(2).ToArray();
                var only = Seen(state, new[] { piece });
                if (only.Length == 0) continue;
                return new Question { Say = "two.both", Why = "two.both", Colours = two, State = state, Taps = new HashSet<int>(only), Glow = only };
            }
        }

        static Question TwoWhiteOnTop(Random random)
        {
            bool White(CubeState now, Place place) => place.Y == 1 && now.PieceAt(place).Contains(Colour.White);
            var state = Until(() => TurnedTop(At(Stage.FirstCorner, random), random), now => now.Puzzle.Pieces.Any(place => White(now, place) &&
                now.Puzzle.At(place).Any(index => InView(now, index) && now[index] == Colour.White)));
            var right = Stickers(state, state.Puzzle.Pieces.Where(place => White(state, place)).ToArray());
            return new Question { Say = "tap.white", Why = "tap.white", State = state, Taps = new HashSet<int>(right), Glow = right };
        }

        /* a white corner down front right after some Righties: is its white underneath? It can't be seen, but its other
           two sides can */
        static Question TwoDown(bool wantYes, Random random)
        {
            var state = Until(() =>
            {
                var now = TurnedTop(At(Stage.FirstCorner, random), random);
                for (int count = random.Next(1, 4) * 2 - 1; count > 0; count--) now = now.After(Teacher.Righty);
                return now;
            }, now => now.PieceAt(Teacher.DownFrontRight).Contains(Colour.White) && Teacher.WhiteDown(now, Teacher.DownFrontRight) == wantYes);
            return Choose("two.down", wantYes ? "two.down.yes" : "two.down.no", state, yesNo, wantYes ? 0 : 1, Teacher.DownFrontRight);
        }

        /* a white corner in at the bottom left, with nothing beside it yet: which corner goes there? */
        static bool Waiting(CubeState now) => Teacher.WhiteDown(now, Teacher.DownFrontLeft) && !Teacher.PairInFront(now) && !Teacher.PairOnRight(now);
        static Colour[] Beside(CubeState now)
        {
            var colour = Teacher.Facing(now, Teacher.DownFrontLeft, new Place(0, 0, 1));
            var left = now.PieceAt(Teacher.DownFrontLeft);
            return now.Puzzle.Pieces.Select(now.PieceAt).First(piece => piece.Contains(Colour.White) && piece.Contains(colour) && !piece.SetEquals(left)).ToArray();
        }

        static Question TwoBeside(Random random)
        {
            var state = Until(() => TurnedTop(At(Stage.WhiteSide, random), random), now => Waiting(now) &&
                !now.Find(Beside(now)).Equals(Teacher.DownFrontRight) && Seen(now, new[] { now.Find(Beside(now)) }).Length > 0);
            var colour = Teacher.Facing(state, Teacher.DownFrontLeft, new Place(0, 0, 1));
            var right = Stickers(state, state.Find(Beside(state)));
            return new Question
            {
                Say = "two.beside", Why = "two.beside", Colours = new[] { colour }, State = state, Taps = new HashSet<int>(right), Glow = right,
                This = Stickers(state, Teacher.DownFrontLeft)
            };
        }

        static Question TwoAbove(bool wantYes, Random random)
        {
            var state = Until(() => TurnedTop(At(Stage.WhiteSide, random), random), now => Waiting(now) &&
                now.PieceAt(Teacher.UpFrontRight).Contains(Colour.White) && now.PieceAt(Teacher.UpFrontRight).SetEquals(Beside(now)) == wantYes);
            var question = Choose("two.above", wantYes ? "two.above.yes" : "two.above.no", state, yesNo, wantYes ? 0 : 1, Teacher.UpFrontRight, Teacher.DownFrontLeft);
            question.Colours = new[] { Teacher.Facing(state, Teacher.DownFrontLeft, new Place(0, 0, 1)) };
            return question;
        }

        static Question TwoPlaced(bool wantYes, Random random)
        {
            var state = Until(() => TurnedTop(At(Stage.CornerPlaces, random), random), now => Teacher.CornerPlaced(now) == wantYes);
            var question = Choose("placed", wantYes ? "two.placed.yes" : "two.placed.no", state, yesNo, wantYes ? 0 : 1, Teacher.UpFrontRight, Teacher.DownFrontRight);
            question.Colours = new[] { Teacher.Facing(state, Teacher.DownFrontRight, new Place(0, 0, 1)), Teacher.Facing(state, Teacher.DownFrontRight, new Place(1, 0, 0)) };
            return question;
        }

        /* the one yellow corner on top that's in its place, as the top is now */
        static Question TwoWhich(Random random)
        {
            Place[] Placed(CubeState now) => Enumerable.Range(0, 4).Where(hold => Teacher.CornerPlaced(now.After(new Turn('y', hold))))
                .Select(hold => now.After(new Turn('y', hold)).PieceAt(Teacher.UpFrontRight).ToArray()).Select(now.Find).ToArray();
            var state = Until(() => TurnedTop(At(Stage.CornerPlaces, random), random), now => Placed(now).Length == 1);
            var right = Stickers(state, Placed(state));
            return new Question { Say = "two.which", Why = "two.which", State = state, Taps = new HashSet<int>(right), Glow = right };
        }
    }
}
