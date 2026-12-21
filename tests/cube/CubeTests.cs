using System;
using System.Collections.Generic;
using System.Linq;
using Cubewise.Cube;

namespace Cubewise.Tests
{
    static class CubeTests
    {
        static readonly Place[] ways = { new Place(1, 0, 0), new Place(-1, 0, 0), new Place(0, 1, 0), new Place(0, -1, 0), new Place(0, 0, 1), new Place(0, 0, -1) };
        static int Dot(Place one, Place other) => one.X * other.X + one.Y * other.Y + one.Z * other.Z;

        /* a sticker pushed along its side goes that way: one sticker is marked, pushed, and looked for */
        public static void APushedStickerGoesTheWayItIsPushed()
        {
            for (int index = 0; index < CubeState.Count; index++)
                foreach (var pull in ways)
                {
                    Place place = CubeState.PlaceOf(index), normal = CubeState.NormalOf(index);
                    if (Dot(pull, normal) != 0) continue;
                    var turn = Turn.Pushed(place, normal, pull);
                    if (turn == null) continue;
                    var marked = Enumerable.Repeat(Colour.White, CubeState.Count).ToArray();
                    marked[index] = Colour.Red;
                    var after = new CubeState(marked).After(turn.Value);
                    int now = Enumerable.Range(0, CubeState.Count).Single(sticker => after[sticker] == Colour.Red);
                    Place there = CubeState.PlaceOf(now), facing = CubeState.NormalOf(now);
                    /* where the sticker's middle went, in halves, so a sticker carried round a corner counts too */
                    int gone = 2 * Dot(there, pull) + Dot(facing, pull) - 2 * Dot(place, pull) - Dot(normal, pull);
                    Check.True(gone > 0, $"sticker {index} pushed {pull} made {turn} and went the other way");
                }
        }

        /* The middle row doesn't turn alone. Pushed sideways it takes the whole cube with it, the way the top row
           beside it would go; pushed up or down nothing turns, as yellow stays on top. */
        public static void TheMiddleRowPushedSidewaysTurnsTheWholeCube()
        {
            for (int index = 0; index < CubeState.Count; index++)
                foreach (var pull in ways)
                {
                    Place place = CubeState.PlaceOf(index), normal = CubeState.NormalOf(index);
                    if (Dot(pull, normal) != 0) continue;
                    var turn = Turn.Pushed(place, normal, pull);
                    bool level = pull.Y == 0 && normal.Y == 0;
                    if (turn != null && turn.Value.WholeCube)
                    {
                        Check.True(place.Y == 0 && level && turn.Value.Letter == 'y', $"sticker {index} pushed {pull} turned the whole cube: {turn}");
                        var above = Turn.Pushed(new Place(place.X, 1, place.Z), normal, pull);
                        Check.Same((Turn?)new Turn('U', turn.Value.Quarters), above, "the top row beside it");
                    }
                    else Check.True(!(level && place.Y == 0), $"sticker {index} pushed {pull} sideways in the middle row made {turn}");
                }
        }

        /* every turn of every side can be asked for on the three sides in sight, whether the cube is seen from the right
           or from the left */
        public static void EveryTurnCanBePushedOnTheSidesInSight()
        {
            foreach (var sides in new[] { new[] { Side.Up, Side.Front, Side.Right }, new[] { Side.Up, Side.Front, Side.Left } })
            {
                var asked = new HashSet<Turn>();
                foreach (var side in sides)
                    for (int index = (int)side * 9; index < (int)side * 9 + 9; index++)
                        foreach (var pull in ways)
                        {
                            Place place = CubeState.PlaceOf(index), normal = CubeState.NormalOf(index);
                            if (Dot(pull, normal) != 0) continue;
                            var turn = Turn.Pushed(place, normal, pull);
                            if (turn != null) asked.Add(turn.Value);
                            /* a corner is in no middle row: it always goes */
                            else Check.True(place.Stickers < 3, "a corner stayed put");
                        }
                foreach (char letter in "RLUDFB")
                    foreach (int quarters in new[] { 1, 3 })
                        Check.True(asked.Contains(new Turn(letter, quarters)), $"{new Turn(letter, quarters)} can't be asked for on {string.Join(", ", sides)}");
            }
        }

        /* the way a finger is shown to make a turn does make that turn, starts and ends in sight, and is on the front
           wherever that can be */
        public static void TheSlideShownForATurnMakesThatTurn()
        {
            foreach (bool fromLeft in new[] { false, true })
                foreach (char letter in "RLUDFB")
                    foreach (int quarters in new[] { 1, 3 })
                    {
                        var turn = new Turn(letter, quarters);
                        var slide = turn.Slide(fromLeft);
                        Check.True(slide != null, $"no way is shown to make {turn}");
                        var (from, to) = slide.Value;
                        Place start = CubeState.PlaceOf(from), end = CubeState.PlaceOf(to), normal = CubeState.NormalOf(from);
                        Check.True(normal.Equals(CubeState.NormalOf(to)), $"{turn} is shown across two sides");
                        var pull = new Place((end.X - start.X) / 2, (end.Y - start.Y) / 2, (end.Z - start.Z) / 2);
                        Check.Same((Turn?)turn, Turn.Pushed(start, normal, pull), "the slide shown for " + turn);
                        var side = (Side)(from / 9);
                        Check.True(side == Side.Front || side == Side.Up || side == (fromLeft ? Side.Left : Side.Right), $"{turn} is shown out of sight");
                        if ("RLUD".IndexOf(letter) >= 0) Check.Same(Side.Front, side, "where " + turn + " is shown");
                    }
            Check.True(new Turn('y').Slide(false) == null, "the whole cube has no row to slide");
        }

        /* A side isn't turned by pushing the stickers on its own face: those belong to the rows round it. So an arrow
           that shows a turn has to lie on the side's rim, where the finger goes (CubeMeshes.Arrow). */
        public static void ASidesOwnStickersNeverTurnIt()
        {
            for (int index = 0; index < CubeState.Count; index++)
                foreach (var pull in ways)
                {
                    Place place = CubeState.PlaceOf(index), normal = CubeState.NormalOf(index);
                    if (Dot(pull, normal) != 0) continue;
                    var turn = Turn.Pushed(place, normal, pull);
                    if (turn == null) continue;
                    var own = new Place(turn.Value.Axis == 0 ? turn.Value.Sign : 0, turn.Value.Axis == 1 ? turn.Value.Sign : 0, turn.Value.Axis == 2 ? turn.Value.Sign : 0);
                    Check.True(!own.Equals(normal), $"sticker {index} on a side's own face turned it");
                }
        }

        public static void TurnsComeBackRound()
        {
            foreach (char letter in "URFDLBxyz")
            {
                Check.True(!CubeState.Solved.After(new Turn('R')).After(new Turn(letter)).Equals(CubeState.Solved.After(new Turn('R'))), $"{letter} does nothing");
                Check.Same(CubeState.Solved, CubeState.Solved.After(Enumerable.Repeat(new Turn(letter), 4)), letter + " four times");
            }
            /* known orders: they'd differ if any side turned the wrong way or any sticker went astray */
            foreach (var (move, order) in new[] { (Teacher.Righty, 6), (Teacher.Lefty, 6), ("R U", 105), ("R U'", 63), ("F B L R U D", 0), ("R L' F B' U D'", 4) })
            {
                var state = CubeState.Solved.After(move);
                int count = 1;
                while (!state.IsSolved && count < 2000) { state = state.After(move); count++; }
                if (order > 0) Check.Same(order, count, move);
            }
        }

        public static void TurnsGoTheRightWay()
        {
            Check.Same(Colour.Green, CubeState.Solved.After("R")[Side.Up, 1, 2], "R takes the front up");
            Check.Same(Colour.Green, CubeState.Solved.After("L'")[Side.Up, 1, 0], "L' takes the front up");
            Check.Same(Colour.Green, CubeState.Solved.After("U")[Side.Left, 0, 1], "U takes the front left");
            Check.Same(Colour.Yellow, CubeState.Solved.After("F")[Side.Right, 1, 0], "F takes the top right");
            Check.Same(Colour.Green, CubeState.Solved.After("D")[Side.Right, 2, 1], "D takes the front right");
            Check.Same(Colour.Yellow, CubeState.Solved.After("B")[Side.Left, 1, 0], "B takes the top left");
            Check.Same(Colour.Orange, CubeState.Solved.After("y").Centre(Side.Front), "y brings the right to the front");
        }

        public static void MixedCubesAreGood()
        {
            var random = new Random(1);
            for (int count = 0; count < 500; count++)
            {
                var state = CubeState.Mixed(random);
                var problem = Checker.Check(state);
                Check.True(problem == null, $"{state}: {problem?.Say}");
                Check.Same(state, CubeState.Read(state.ToString()), "saved and read");
            }
        }

        public static void BadCubesAreCaught()
        {
            var random = new Random(2);
            for (int count = 0; count < 300; count++)
            {
                var state = CubeState.Mixed(random);
                int up = CubeState.Index(Side.Up, 2, 2), right = CubeState.Index(Side.Right, 0, 0), front = CubeState.Index(Side.Front, 0, 2);
                Check.Same("twisted", Changed(state, (up, right), (right, front), (front, up)), "a corner twisted");
                int edgeUp = CubeState.Index(Side.Up, 2, 1), edgeFront = CubeState.Index(Side.Front, 0, 1);
                Check.Same("flipped", Changed(state, (edgeUp, edgeFront), (edgeFront, edgeUp)), "an edge flipped");
                int otherUp = CubeState.Index(Side.Up, 1, 2), otherRight = CubeState.Index(Side.Right, 0, 1);
                Check.True(new[] { "swapped", "flipped" }.Contains(Changed(state, (edgeUp, otherUp), (otherUp, edgeUp), (edgeFront, otherRight), (otherRight, edgeFront))), "two edges swapped");
                Check.Same("piece", Changed(state, (up, right), (right, up)), "a corner mirrored");
                var stickers = state.Copy();
                int wrong = Enumerable.Range(0, 54).First(index => stickers[index] != Colour.Red);
                stickers[wrong] = Colour.Red;
                Check.Same("many", Checker.Check(new CubeState(stickers)).Say, "ten reds");
            }
        }

        static string Changed(CubeState state, params (int to, int from)[] moves)
        {
            var stickers = state.Copy();
            foreach (var (to, from) in moves) stickers[to] = state[from];
            return Checker.Check(new CubeState(stickers))?.Say;
        }
    }

    static class TeacherTests
    {
        public static void EveryCubeIsSolved()
        {
            var random = new Random(3);
            var turns = new List<int>();
            for (int count = 0; count < 4000; count++)
            {
                var state = CubeState.Mixed(random).After(new Turn('y', random.Next(4)));
                var steps = Teacher.Solve(state);
                var stage = Stage.Daisy;
                foreach (var step in steps)
                {
                    Check.True(step.Stage >= stage, $"back to {step.Stage} from {stage}");
                    stage = step.Stage;
                    state = state.After(step.Turns);
                }
                Check.True(state.IsSolved, "not solved");
                turns.Add(steps.Sum(step => step.Turns.Count(turn => !turn.WholeCube)));
            }
            Console.WriteLine($"      {turns.Average():0} quarter turns on average, {turns.Max()} at most");
        }

        /* every option, not only the cheapest, ends with the earlier stages still done and gets nearer the goal */
        public static void EveryOptionIsSound()
        {
            var random = new Random(4);
            for (int count = 0; count < 150; count++)
            {
                var state = CubeState.Mixed(random);
                while (!state.IsSolved)
                {
                    var stage = Teacher.Current(state);
                    foreach (var option in Teacher.Options(state, stage))
                    {
                        var after = option.Aggregate(state, (now, step) => now.After(step.Turns));
                        Check.True(stage == Stage.Daisy || Teacher.Done(after, stage - 1), $"{stage} option breaks what's before: {option[0].Say}");
                        Teacher.Plan(after, stage);
                    }
                    foreach (var step in Teacher.Plan(state, stage)) state = state.After(step.Turns);
                }
            }
        }
    }

    static class CoachTests
    {
        static int Follow(Coach coach, Random random, double stray)
        {
            int count = 0;
            for (; !coach.Finished; count++)
            {
                Check.True(count < 4000, $"the coach never finishes {coach.Stage}");
                var hint = coach.Next();
                if (random.NextDouble() < stray) coach.Make(new Turn("URFDLBy"[random.Next(7)], random.Next(2) * 2 + 1));
                else coach.Make(hint.Turn);
            }
            Check.True(coach.Next() == null, "a hint after the end");
            return count;
        }

        public static void FollowingTheCoachSolves()
        {
            var random = new Random(5);
            for (int count = 0; count < 300; count++)
                Check.True(Follow(new Coach(CubeState.Mixed(random), null), random, 0) < 400, "too long");
        }

        public static void FromMixedToAnyStage()
        {
            var random = new Random(17);
            foreach (Stage stage in Enum.GetValues(typeof(Stage)))
                for (int count = 0; count < 40; count++)
                {
                    var coach = new Coach(CubeState.Mixed(random), null, stage);
                    Follow(coach, random, count % 2 * 0.08);
                    Check.True(Teacher.Done(coach.State, stage), "stopped before the end of " + stage);
                }
        }

        public static void StrayingIsForgiven()
        {
            var random = new Random(6);
            for (int count = 0; count < 100; count++) Follow(new Coach(CubeState.Mixed(random), null), random, 0.08);
            foreach (Stage stage in Enum.GetValues(typeof(Stage)))
                for (int count = 0; count < 40; count++)
                {
                    var state = CubeState.Mixed(random);
                    while (Teacher.Current(state) < stage) foreach (var step in Teacher.Plan(state, Teacher.Current(state))) state = state.After(step.Turns);
                    Follow(new Coach(state, stage), random, 0.1);
                }
        }

        /* doing any sensible thing, in whatever hold, is never called lost */
        public static void OtherGoodWaysAreNotLost()
        {
            var random = new Random(7);
            for (int count = 0; count < 100; count++)
            {
                var coach = new Coach(CubeState.Mixed(random), null);
                while (!coach.Finished)
                {
                    var options = Teacher.Options(coach.State, coach.Stage);
                    foreach (var turn in options[random.Next(options.Count)].SelectMany(step => step.Turns))
                    {
                        coach.Make(turn);
                        Check.True(!coach.Lost, $"lost on a good way in {coach.Stage}");
                    }
                }
            }
        }

        /* turning the whole cube in the middle of a move is no mistake: the coach asks for the old hold, then goes on */
        public static void AnotherHoldIsAskedBack()
        {
            var random = new Random(9);
            for (int count = 0; count < 50; count++)
            {
                var coach = new Coach(Quiz.At(Stage.YellowCross, random), Stage.YellowCross);
                while (coach.Next().Turn.WholeCube) coach.Make(coach.Next().Turn);
                coach.Make(coach.Next().Turn);
                var wanted = coach.Next().Turn;
                coach.Make(new Turn('y'));
                var hint = coach.Next();
                Check.True(hint.Hold && !coach.Lost, "the hold isn't asked back");
                coach.Make(hint.Turn);
                Check.Same(wanted, coach.Next().Turn, "the next turn after holding it right");
            }
        }

        /* a hold that takes two turns of the whole cube: after the first, the coach shows one made and one to go */
        public static void HalfAHoldIsCounted()
        {
            var random = new Random(11);
            int seen = 0;
            for (int count = 0; count < 200; count++)
            {
                var coach = new Coach(CubeState.Mixed(random), null);
                var hint = coach.Next();
                if (!hint.Turn.WholeCube || hint.Step.Turns.Count != 2) continue;
                seen++;
                Check.Same(0, hint.Done, "none made yet");
                coach.Make(hint.Turn);
                var next = coach.Next();
                Check.True(next.Step == hint.Step && next.Turn.WholeCube, "the same hold goes on");
                Check.Same(1, next.Done, "one made");
            }
            Check.True(seen > 5, "no hold of two turns was tried");
        }

        public static void UndoGoesAllTheWayBack()
        {
            var random = new Random(8);
            var start = CubeState.Mixed(random);
            var coach = new Coach(start, null);
            for (int count = 0; count < 60; count++) coach.Make(new Turn("URFDLBy"[random.Next(7)]));
            while (coach.CanUndo) coach.Undo();
            Check.Same(start, coach.State, "undone");
            Follow(coach, random, 0);
        }
    }
}
