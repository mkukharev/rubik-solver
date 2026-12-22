using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* The 2x2's lessons: meeting it, its four stages, the whole cube, and a real one in the hand. Where a line of the
       cube's says just what's wanted, it's said here too; the rest are the 2x2's own (two.*). */
    public static partial class Lessons
    {
        static readonly Puzzle two = Puzzle.Two;

        /* the stickers a stage of the 2x2 puts right, on a cube where it's done */
        static IEnumerable<int> TwoGoal(Stage stage, CubeState state) => Enumerable.Range(0, two.Count).Where(index =>
        {
            var place = two.PlaceOf(index);
            switch (stage)
            {
                /* one white corner, white down: the first there is */
                case Stage.FirstCorner: return place.Equals(two.Pieces.First(piece => piece.Y == -1 && Teacher.WhiteDown(state, piece)));
                case Stage.WhiteSide: return place.Y == -1;
                default: return true;
            }
        });

        static Card TwoReached(string say, Stage stage, Random random)
        {
            var state = Reached(stage, random);
            return Tell(say, state, TwoGoal(stage, state));
        }

        static List<Card> TwoCards(int lesson, Random random, int learnt)
        {
            var course = Course.Two;
            if (lesson == course.RealCube) return RealCards(course, learnt);
            var solved = two.Solved;
            var cards = new List<Card>();
            if (lesson == 0)
            {
                cards.Add(Tell("two.meet.hello", solved));
                cards.Add(Tell("two.meet.corners", solved));
                cards.Add(Tell("two.meet.nomiddle", solved, null, "R U F R' U' F'"));
                cards.Add(Tell("two.meet.colours", solved));
                cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 4 });
                cards.Add(Learn("meet.clockwise", "R L U F", 2, two));
                cards.Add(Learn("meet.back", "R' L' U' F'", 2, two));
                cards.Add(Learn("meet.both", "R U D' L' F D", 2, two));
                cards.Add(new Card { Kind = CardKind.Alone, Say = "alone.0", Times = 3 });
                return cards;
            }
            if (lesson == course.Whole)
            {
                cards.Add(Tell("two.5.why", solved));
                cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 4 });
                cards.Add(new Card { Kind = CardKind.Together, Say = "together.9" });
                cards.Add(new Card { Kind = CardKind.Alone, Say = "alone.9", Times = Learning.WholeGoes });
                cards.Add(Tell("two.real.5", solved));
                return cards;
            }
            var stage = course.StageOf(lesson).Value;
            bool Says(List<Step> plan, int index, string start) => index < plan.Count && plan[index].Say.StartsWith(start);
            bool Twisted(List<Step> plan, int index) => index + 1 < plan.Count && plan[index + 1].Say == "corner.twisted";
            switch (stage)
            {
                case Stage.FirstCorner:
                    cards.Add(TwoReached("two.1.why", stage, random));
                    cards.Add(Tell("two.1.how", Quiz.At(stage, random)));
                    cards.Add(new Card { Kind = CardKind.Watch, Say = "watch", State = Quiz.At(stage, random) });
                    cards.Add(Learn("learn.righty", Teacher.Righty, 3, two));
                    cards.Add(Shown("3.does", Moment(stage, random, (plan, index) => plan[index].Say == "corner.righty" && !Twisted(plan, index) ? 1 : 0)));
                    cards.Add(Shown("3.twisted", Moment(stage, random, (plan, index) =>
                        plan[index].Say == "corner.righty" && Twisted(plan, index) && !Twisted(plan, index + 2) ? 3 : 0)));
                    break;
                case Stage.WhiteSide:
                {
                    cards.Add(TwoReached("two.2.why", stage, random));
                    /* where a white corner lives, a thing at a time: the one that's in, its front colour, the other corner with
                       that colour, and its home beside the first */
                    var cube = Moment(stage, random, (plan, index) => plan[index].Say == "two.side.above" ? 1 : 0).State;
                    var colour = Teacher.Facing(cube, Teacher.DownFrontLeft, new Place(0, 0, 1));
                    var left = cube.PieceAt(Teacher.DownFrontLeft);
                    var other = two.Pieces.First(place => cube.PieceAt(place).Contains(Colour.White) && cube.PieceAt(place).Contains(colour) && !cube.PieceAt(place).SetEquals(left));
                    cards.Add(Lit("two.2.home.1", cube, new[] { Teacher.DownFrontLeft }, none, colour));
                    cards.Add(Lit("two.2.home.2", cube, new[] { other }, none, colour));
                    cards.Add(Lit("two.2.home.3", cube, new[] { other, Teacher.DownFrontRight }, none, colour));
                    cards.Add(Tell("two.2.how", Quiz.At(stage, random)));
                    cards.Add(new Card { Kind = CardKind.Watch, Say = "watch", State = Quiz.At(stage, random) });
                    cards.Add(Shown("two.2.does", Moment(stage, random, (plan, index) =>
                        Says(plan, index, "two.side.above") && Says(plan, index + 1, "corner.righty") && !Says(plan, index + 2, "corner.") ? 2 : 0)));
                    break;
                }
                case Stage.CornerPlaces:
                {
                    cards.Add(TwoReached("7.why", stage, random));
                    var move = Moment(stage, random, (plan, index) => plan[index].Say == "place.move" ? 1 : 0);
                    var cube = move.State;
                    Colour front = Teacher.Facing(cube, Teacher.DownFrontRight, new Place(0, 0, 1)), right = Teacher.Facing(cube, Teacher.DownFrontRight, new Place(1, 0, 0));
                    cards.Add(Lit("7.home.1", cube, new[] { Teacher.UpFrontRight }, none, front, right));
                    cards.Add(Lit("two.3.home.2", cube, new[] { Teacher.UpFrontRight, Teacher.DownFrontRight }, none, front, right));
                    cards.Add(Tell("two.3.how", Quiz.At(stage, random)));
                    cards.Add(new Card { Kind = CardKind.Watch, Say = "watch", State = Quiz.At(stage, random) });
                    cards.Add(Learn("learn.corners", Teacher.CornerMove, 3, two));
                    var round = Moment(stage, random, (plan, index) => plan[index].Say == "place.move" ? 1 : 0);
                    cards.Add(Shown("7.does", round, round.State.PieceAt(new Place(-1, 1, 1)).ToArray()));
                    cards.Add(Shown("7.mess", Moment(stage, random, (plan, index) => plan[index].Say == "place.move" ? 1 : 0)));
                    break;
                }
                default:
                    cards.Add(TwoReached("8.why", stage, random));
                    cards.Add(Tell("8.how", Quiz.At(stage, random)));
                    cards.Add(new Card { Kind = CardKind.Watch, Say = "watch", State = Quiz.At(stage, random) });
                    cards.Add(Learn("learn.twist", Teacher.TwistMove, 3, two));
                    cards.Add(Shown("8.does", Moment(stage, random, (plan, index) =>
                        plan[index].Say == "twist.move" && Says(plan, index + 1, "twist.again") && !Says(plan, index + 2, "twist.again") ? 2 : 0)));
                    /* six twists in all is the fewest there can be: short enough to watch to the end, where it all comes back */
                    cards.Add(Shown("two.4.mess", Moment(stage, random, (plan, index) =>
                        index == 0 && plan.Count(step => step.Say == "twist.move" || step.Say == "twist.again") == 6 ? plan.Count : 0), null));
                    break;
            }
            cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 4 });
            cards.Add(new Card { Kind = CardKind.Together, Say = "together" });
            cards.Add(new Card { Kind = CardKind.Alone, Say = "alone", Times = 3 });
            /* after the last stage there's nothing new to try: the next lesson is the whole cube */
            if (stage == course.Last) cards.Add(TwoReached("real.8", stage, random));
            else
            {
                var reached = Reached(stage, random);
                cards.Add(new Card { Kind = CardKind.Mixed, Say = "two.mixed." + lesson, State = reached, Glow = TwoGoal(stage, reached).ToArray() });
            }
            return cards;
        }
    }
}
