using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* A cube to look at and something to decide about it: by picking one of the Choices (text keys), or, if there are none,
       by tapping one of the right stickers. Say and Why name lines (ask.<Say>, why.<Why>). */
    public sealed class Question
    {
        public string Say, Why;
        public Colour[] Colours = Array.Empty<Colour>();
        public CubeState State;
        public string[] Choices = Array.Empty<string>();
        public int Answer;
        public HashSet<int> Taps = new HashSet<int>();
        /* the piece it's about, if it's about one: shown from the start */
        public int[] This = Array.Empty<int>();
        /* what to light up once it's answered */
        public int[] Glow = Array.Empty<int>();
    }

    /* Knowing a move isn't enough to solve a cube alone: a child has to see which one it's time for. These ask just that. */
    public static partial class Quiz
    {
        static readonly string[] yesNo = { "yes", "no" };
        static readonly Place frontRight = new Place(1, 1, 1), topFront = new Place(0, 1, 1);

        /* a cube at the start of a stage: everything before it done, the stage itself not */
        public static CubeState At(Stage stage, Random random)
        {
            while (true)
            {
                var state = Course.Of(stage).Puzzle.Mixed(random);
                while (Teacher.Current(state) != stage && !Teacher.Done(state, stage))
                    foreach (var step in Teacher.Plan(state, Teacher.Current(state))) state = state.After(step.Turns);
                if (!state.IsSolved && Teacher.Current(state) == stage) return state.Canonical();
            }
        }

        static CubeState Until(Func<CubeState> make, Func<CubeState, bool> good)
        {
            for (int count = 0; count < 20000; count++)
            {
                var state = make();
                if (good(state)) return state;
            }
            throw new InvalidOperationException("no such cube");
        }

        /* the stickers seen without turning the cube: top, front and right */
        static bool InView(CubeState state, int sticker) => sticker < 3 * state.Puzzle.Face;
        static int[] Stickers(CubeState state, params Place[] places) => places.SelectMany(state.Puzzle.At).ToArray();
        static CubeState TurnedTop(CubeState state, Random random) => state.After(new Turn('y', random.Next(4))).After(new Turn('U', random.Next(4)));

        static readonly string[] aboutOne = { "petal", "above", "way", "match", "placed", "space", "two.down", "two.above" };

        /* a question about one piece names it first in glow */
        static Question Choose(string say, string why, CubeState state, string[] choices, int answer, params Place[] glow) => new Question
        {
            Say = say, Why = why, State = state, Choices = choices, Answer = answer, Glow = Stickers(state, glow),
            This = aboutOne.Contains(say) ? Stickers(state, glow[0]) : Array.Empty<int>()
        };

        /* a lesson's question; number goes 0, 1, 2... so that the kinds take turns. Lesson 0 is meeting the cube, then
           the stages, then the whole cube; the real cube's lesson asks about the stages learnt so far. */
        public static Question Ask(Course course, int lesson, int number, Random random, int learnt = int.MaxValue)
        {
            learnt = Math.Min(learnt, course.Stages.Length);
            if (lesson == course.Whole) return Order(course, course.Stages.Length, random);
            if (lesson == course.RealCube) return Order(course, learnt, random);
            if (course != Course.Three) return TwoAsk(lesson, number, random);
            if (lesson == 0) return Meet(number, random);
            bool wantYes = random.Next(2) == 0;
            switch ((Stage)(lesson - 1))
            {
                case Stage.Daisy: return Daisy(number, wantYes, random);
                case Stage.WhiteCross:
                {
                    var state = Until(() => TurnedTop(At(Stage.WhiteCross, random), random), now =>
                        now[Side.Up, 2, 1] == Colour.White && (now[Side.Front, 0, 1] == now.Centre(Side.Front)) == wantYes);
                    return Choose("petal", wantYes ? "petal.yes" : "petal.no", state, yesNo, wantYes ? 0 : 1, topFront, new Place(0, 0, 1));
                }
                case Stage.WhiteCorners: return Corners(number, wantYes, random);
                case Stage.MiddleEdges: return Middle(random);
                case Stage.YellowCross: return Shapes(number, wantYes, random);
                case Stage.YellowEdges: return Sides(number, wantYes, random);
                case Stage.YellowCorners:
                {
                    var state = Until(() => At(Stage.YellowCorners, random).After(new Turn('y', random.Next(4))), now =>
                        now.PieceAt(frontRight).SetEquals(new[] { Colour.Yellow, now.Centre(Side.Front), now.Centre(Side.Right) }) == wantYes);
                    return Choose("placed", wantYes ? "placed.yes" : "placed.no", state, yesNo, wantYes ? 0 : 1, frontRight, new Place(0, 0, 1), new Place(1, 0, 0));
                }
                default: return Twist(wantYes, random);
            }
        }

        static Question Meet(int number, Random random)
        {
            var state = Puzzle.Three.Mixed(random);
            if (number % 4 == 3)
            {
                var colours = new[] { state.Centre(Side.Front), state[Side.Front, 0, 0], state[Side.Front, 0, 1], state[Side.Front, 1, 0], state[Side.Front, 2, 2], Colour.Blue, Colour.White }
                    .Distinct().Take(3).OrderBy(colour => colour).ToArray();
                return Choose("middle", "middle", state, colours.Select(colour => "colour." + colour.ToString().ToLowerInvariant()).ToArray(),
                    Array.IndexOf(colours, state.Centre(Side.Front)), new Place(0, 0, 1));
            }
            int stickers = new[] { 3, 2, 1 }[number % 4];
            string name = new[] { "", "centre", "edge", "corner" }[stickers];
            var right = Enumerable.Range(0, Puzzle.Three.Count).Where(index => Puzzle.Three.PlaceOf(index).Stickers == stickers).ToArray();
            return new Question { Say = "tap." + name, Why = "tap." + name, State = state, Taps = new HashSet<int>(right), Glow = right };
        }

        static Question Daisy(int number, bool wantYes, Random random)
        {
            if (number % 2 == 0)
            {
                /* white edges that aren't petals, with at least one whose white is in view */
                bool Waiting(CubeState now, Place place) => place.Stickers == 2 && now.PieceAt(place).Contains(Colour.White) &&
                    !(place.Y == 1 && now[now.Puzzle.Index(place, new Place(0, 1, 0))] == Colour.White);
                var state = Until(() => At(Stage.Daisy, random), now => now.Puzzle.Pieces.Any(place => Waiting(now, place) &&
                    now.Puzzle.At(place).Any(index => InView(now, index) && now[index] == Colour.White)));
                var right = Stickers(state, state.Puzzle.Pieces.Where(place => Waiting(state, place)).ToArray());
                return new Question { Say = "tap.petal", Why = "tap.petal", State = state, Taps = new HashSet<int>(right), Glow = right };
            }
            var lift = Until(() => TurnedTop(At(Stage.Daisy, random), random), now =>
                now[Side.Front, 1, 2] == Colour.White && (now[Side.Up, 1, 2] != Colour.White) == wantYes);
            return Choose("space", wantYes ? "space.yes" : "space.no", lift, yesNo, wantYes ? 0 : 1, new Place(1, 0, 1), new Place(1, 1, 0));
        }

        static Question Corners(int number, bool wantYes, Random random)
        {
            if (number % 2 == 0)
            {
                bool White(CubeState now, Place place) => place.Stickers == 3 && place.Y == 1 && now.PieceAt(place).Contains(Colour.White);
                var state = Until(() => TurnedTop(At(Stage.WhiteCorners, random), random), now => now.Puzzle.Pieces.Any(place => White(now, place) &&
                    now.Puzzle.At(place).Any(index => InView(now, index) && now[index] == Colour.White)));
                var right = Stickers(state, state.Puzzle.Pieces.Where(place => White(state, place)).ToArray());
                return new Question { Say = "tap.white", Why = "tap.white", State = state, Taps = new HashSet<int>(right), Glow = right };
            }
            var above = Until(() => TurnedTop(At(Stage.WhiteCorners, random), random), now => now.PieceAt(frontRight).Contains(Colour.White) &&
                now.PieceAt(frontRight).SetEquals(new[] { Colour.White, now.Centre(Side.Front), now.Centre(Side.Right) }) == wantYes);
            return Choose("above", wantYes ? "above.yes" : "above.no", above, yesNo, wantYes ? 0 : 1, frontRight, new Place(0, 0, 1), new Place(1, 0, 0));
        }

        static Question Middle(Random random)
        {
            int wanted = random.Next(3);
            int Way(CubeState now)
            {
                if (now.PieceAt(topFront).Contains(Colour.Yellow)) return 2;
                if (now[Side.Front, 0, 1] != now.Centre(Side.Front)) return -1;
                return now[Side.Up, 2, 1] == now.Centre(Side.Left) ? 0 : 1;
            }
            var state = Until(() => TurnedTop(At(Stage.MiddleEdges, random), random), now => Way(now) == wanted);
            return Choose("way", new[] { "way.left", "way.right", "way.none" }[wanted], state, new[] { "left", "right", "leave" }, wanted,
                topFront, new Place(0, 0, 1), new Place(1, 0, 0), new Place(-1, 0, 0));
        }

        static Question Shapes(int number, bool wantYes, Random random)
        {
            var top = new[] { new Place(0, 1, 1), new Place(1, 1, 0), new Place(0, 1, -1), new Place(-1, 1, 0), new Place(0, 1, 0) };
            if (number % 2 == 0)
            {
                var wanted = (Teacher.YellowShape)random.Next(3);
                var state = Until(() => TurnedTop(At(Stage.YellowCross, random), random), now => Teacher.Shape(now) == wanted);
                return Choose("shape", "shape." + wanted.ToString().ToLowerInvariant(), state, new[] { "shape.dot", "shape.corner", "shape.line" }, (int)wanted, top);
            }
            bool Held(CubeState now) => Teacher.Shape(now) == Teacher.YellowShape.Line ? now[Side.Up, 1, 0] == Colour.Yellow
                : now[Side.Up, 1, 0] == Colour.Yellow && now[Side.Up, 0, 1] == Colour.Yellow;
            var held = Until(() => TurnedTop(At(Stage.YellowCross, random), random), now => Teacher.Shape(now) != Teacher.YellowShape.Dot && Held(now) == wantYes);
            string shape = Teacher.Shape(held) == Teacher.YellowShape.Line ? "line" : "corner";
            return Choose("held", "held." + shape, held, yesNo, wantYes ? 0 : 1, top);
        }

        static Question Sides(int number, bool wantYes, Random random)
        {
            if (number % 2 == 0)
            {
                var state = Until(() => TurnedTop(At(Stage.YellowEdges, random), random), now => Teacher.Matches(now)[0] == wantYes);
                return Choose("match", wantYes ? "match.yes" : "match.no", state, yesNo, wantYes ? 0 : 1, topFront, new Place(0, 0, 1));
            }
            /* two neighbours match: where do they go? Shown held right or wrong, so it can't be read off the cube */
            var two = Until(() => TurnedTop(At(Stage.YellowEdges, random), random), now =>
            {
                var match = Teacher.Matches(now);
                return match.Count(same => same) == 2 && !(match[0] && match[2]) && !(match[1] && match[3]);
            });
            var matched = Teacher.Matches(two);
            var places = new[] { new Place(0, 1, 1), new Place(1, 1, 0), new Place(0, 1, -1), new Place(-1, 1, 0) };
            return Choose("where", "where", two, new[] { "where.frontleft", "where.backright", "where.frontright" }, 1,
                places.Where((place, index) => matched[index]).ToArray());
        }

        /* the cube's last stage, or the 2x2's */
        static Question Twist(bool again, Random random, Stage stage = Stage.LastTwist)
        {
            /* a cube on the way, between two twists */
            while (true)
            {
                var state = At(stage, random);
                int top = state.Puzzle.Index(frontRight, new Place(0, 1, 0));
                var found = new List<CubeState>();
                foreach (var step in Teacher.Plan(state, stage))
                {
                    state = state.After(step.Turns);
                    if (step.Say != "twist.move" && step.Say != "twist.again") continue;
                    if ((state[top] != Colour.Yellow) == again && !Enumerable.Range(0, 4).All(turned => state.After(new Turn('U', turned))[top] == Colour.Yellow))
                        found.Add(state);
                }
                if (found.Count > 0) return Choose("twist", again ? "twist.again" : "twist.top", found[random.Next(found.Count)],
                    new[] { "twist.again", "twist.top", "twist.whole" }, again ? 0 : 1, frontRight);
            }
        }

        /* which of the stages learnt this cube is at; each one's lesson is a choice */
        static Question Order(Course course, int stages, Random random)
        {
            int stage = random.Next(stages);
            var state = At(course.Stages[stage], random);
            var choices = Enumerable.Range(0, stages).Where(other => other != stage).OrderBy(_ => random.Next()).Take(2).Append(stage).OrderBy(other => other).ToArray();
            return Choose("next", "next." + course.Stages[stage].ToString().ToLowerInvariant(), state, choices.Select(other => course.Key("lesson", other + 1)).ToArray(), Array.IndexOf(choices, stage));
        }
    }
}
