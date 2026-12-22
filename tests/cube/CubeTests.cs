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

        static readonly Puzzle[] puzzles = { Puzzle.Three, Puzzle.Two };

        /* a sticker pushed along its side goes that way: one sticker is marked, pushed, and looked for */
        public static void APushedStickerGoesTheWayItIsPushed()
        {
            foreach (var puzzle in puzzles)
            for (int index = 0; index < puzzle.Count; index++)
                foreach (var pull in ways)
                {
                    Place place = puzzle.PlaceOf(index), normal = puzzle.NormalOf(index);
                    if (Dot(pull, normal) != 0) continue;
                    var turn = Turn.Pushed(place, normal, pull);
                    Check.True(turn != null || puzzle.Middles, "a 2x2 has no middle row to stay put");
                    if (turn == null) continue;
                    Check.True(!turn.Value.WholeCube || puzzle.Middles, "a 2x2's row turned the whole cube");
                    var marked = Enumerable.Repeat(Colour.White, puzzle.Count).ToArray();
                    marked[index] = Colour.Red;
                    var after = new CubeState(marked).After(turn.Value);
                    int now = Enumerable.Range(0, puzzle.Count).Single(sticker => after[sticker] == Colour.Red);
                    Place there = puzzle.PlaceOf(now), facing = puzzle.NormalOf(now);
                    /* where the sticker's middle went, in halves, so a sticker carried round a corner counts too */
                    int gone = 2 * Dot(there, pull) + Dot(facing, pull) - 2 * Dot(place, pull) - Dot(normal, pull);
                    Check.True(gone > 0, $"sticker {index} pushed {pull} made {turn} and went the other way");
                }
        }

        /* The middle row doesn't turn alone. Pushed sideways it takes the whole cube with it, the way the top row
           beside it would go; pushed up or down nothing turns, as yellow stays on top. */
        public static void TheMiddleRowPushedSidewaysTurnsTheWholeCube()
        {
            for (int index = 0; index < Puzzle.Three.Count; index++)
                foreach (var pull in ways)
                {
                    Place place = Puzzle.Three.PlaceOf(index), normal = Puzzle.Three.NormalOf(index);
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
            foreach (var puzzle in puzzles)
            foreach (var sides in new[] { new[] { Side.Up, Side.Front, Side.Right }, new[] { Side.Up, Side.Front, Side.Left } })
            {
                var asked = new HashSet<Turn>();
                foreach (var side in sides)
                    for (int index = (int)side * puzzle.Face; index < (int)side * puzzle.Face + puzzle.Face; index++)
                        foreach (var pull in ways)
                        {
                            Place place = puzzle.PlaceOf(index), normal = puzzle.NormalOf(index);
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
            foreach (var puzzle in puzzles)
            foreach (bool fromLeft in new[] { false, true })
                foreach (char letter in "RLUDFB")
                    foreach (int quarters in new[] { 1, 3 })
                    {
                        var turn = new Turn(letter, quarters);
                        var slide = turn.Slide(puzzle, fromLeft);
                        Check.True(slide != null, $"no way is shown to make {turn}");
                        var (from, to) = slide.Value;
                        Place start = puzzle.PlaceOf(from), end = puzzle.PlaceOf(to), normal = puzzle.NormalOf(from);
                        Check.True(normal.Equals(puzzle.NormalOf(to)), $"{turn} is shown across two sides");
                        var pull = new Place((end.X - start.X) / 2, (end.Y - start.Y) / 2, (end.Z - start.Z) / 2);
                        Check.Same((Turn?)turn, Turn.Pushed(start, normal, pull), "the slide shown for " + turn);
                        var side = (Side)(from / puzzle.Face);
                        Check.True(side == Side.Front || side == Side.Up || side == (fromLeft ? Side.Left : Side.Right), $"{turn} is shown out of sight");
                        if ("RLUD".IndexOf(letter) >= 0) Check.Same(Side.Front, side, "where " + turn + " is shown");
                    }
            Check.True(new Turn('y').Slide(Puzzle.Three, false) == null, "the whole cube has no row to slide");
        }

        /* A side isn't turned by pushing the stickers on its own face: those belong to the rows round it. So an arrow
           that shows a turn has to lie on the side's rim, where the finger goes (CubeMeshes.Arrow). */
        public static void ASidesOwnStickersNeverTurnIt()
        {
            foreach (var puzzle in puzzles)
            for (int index = 0; index < puzzle.Count; index++)
                foreach (var pull in ways)
                {
                    Place place = puzzle.PlaceOf(index), normal = puzzle.NormalOf(index);
                    if (Dot(pull, normal) != 0) continue;
                    var turn = Turn.Pushed(place, normal, pull);
                    if (turn == null) continue;
                    var own = new Place(turn.Value.Axis == 0 ? turn.Value.Sign : 0, turn.Value.Axis == 1 ? turn.Value.Sign : 0, turn.Value.Axis == 2 ? turn.Value.Sign : 0);
                    Check.True(!own.Equals(normal), $"sticker {index} on a side's own face turned it");
                }
        }

        public static void TurnsComeBackRound()
        {
            foreach (var puzzle in puzzles)
            foreach (char letter in "URFDLBxyz")
            {
                Check.True(!puzzle.Solved.After(new Turn('R')).After(new Turn(letter)).Equals(puzzle.Solved.After(new Turn('R'))), $"{letter} does nothing");
                Check.Same(puzzle.Solved, puzzle.Solved.After(Enumerable.Repeat(new Turn(letter), 4)), letter + " four times");
            }
            /* known orders: they'd differ if any side turned the wrong way or any sticker went astray */
            foreach (var (move, order) in new[] { (Teacher.Righty, 6), (Teacher.Lefty, 6), ("R U", 105), ("R U'", 63), ("F B L R U D", 0), ("R L' F B' U D'", 4) })
            {
                var state = Puzzle.Three.Solved.After(move);
                int count = 1;
                while (!state.IsSolved && count < 2000) { state = state.After(move); count++; }
                if (order > 0) Check.Same(order, count, move);
            }
        }

        public static void TurnsGoTheRightWay()
        {
            Check.Same(Colour.Green, Puzzle.Three.Solved.After("R")[Side.Up, 1, 2], "R takes the front up");
            Check.Same(Colour.Green, Puzzle.Three.Solved.After("L'")[Side.Up, 1, 0], "L' takes the front up");
            Check.Same(Colour.Green, Puzzle.Three.Solved.After("U")[Side.Left, 0, 1], "U takes the front left");
            Check.Same(Colour.Yellow, Puzzle.Three.Solved.After("F")[Side.Right, 1, 0], "F takes the top right");
            Check.Same(Colour.Green, Puzzle.Three.Solved.After("D")[Side.Right, 2, 1], "D takes the front right");
            Check.Same(Colour.Yellow, Puzzle.Three.Solved.After("B")[Side.Left, 1, 0], "B takes the top left");
            Check.Same(Colour.Orange, Puzzle.Three.Solved.After("y").Centre(Side.Front), "y brings the right to the front");
        }

        /* A 2x2 is a 3x3's corners: whatever is turned, each of its stickers is the colour of the 3x3's corner sticker in
           the same place. And a whole 2x2 that's turned round is solved whichever way it's held. */
        public static void ATwoTurnsAsACubesCorners()
        {
            var random = new Random(12);
            for (int count = 0; count < 200; count++)
            {
                var turns = Enumerable.Range(0, 20).Select(_ => new Turn("URFDLBxyz"[random.Next(9)], random.Next(1, 4))).ToList();
                CubeState three = Puzzle.Three.Solved.After(turns), two = Puzzle.Two.Solved.After(turns);
                for (int index = 0; index < two.Count; index++)
                    Check.Same(three[Puzzle.Three.Index(Puzzle.Two.PlaceOf(index), Puzzle.Two.NormalOf(index))], two[index], $"sticker {index} after {string.Join(" ", turns)}");
                var whole = Puzzle.Two.Solved.After(turns.Where(turn => turn.WholeCube));
                Check.True(whole.IsSolved && whole.Canonical().Equals(whole.After(new Turn('y', random.Next(4))).Canonical()), "held another way");
            }
        }

        public static void MixedCubesAreGood()
        {
            var random = new Random(1);
            foreach (var puzzle in puzzles)
            for (int count = 0; count < 500; count++)
            {
                var state = puzzle.Mixed(random);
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
                var state = Puzzle.Three.Mixed(random);
                int up = Puzzle.Three.Index(Side.Up, 2, 2), right = Puzzle.Three.Index(Side.Right, 0, 0), front = Puzzle.Three.Index(Side.Front, 0, 2);
                Check.Same("twisted", Changed(state, (up, right), (right, front), (front, up)), "a corner twisted");
                int edgeUp = Puzzle.Three.Index(Side.Up, 2, 1), edgeFront = Puzzle.Three.Index(Side.Front, 0, 1);
                Check.Same("flipped", Changed(state, (edgeUp, edgeFront), (edgeFront, edgeUp)), "an edge flipped");
                int otherUp = Puzzle.Three.Index(Side.Up, 1, 2), otherRight = Puzzle.Three.Index(Side.Right, 0, 1);
                Check.True(new[] { "swapped", "flipped" }.Contains(Changed(state, (edgeUp, otherUp), (otherUp, edgeUp), (edgeFront, otherRight), (otherRight, edgeFront))), "two edges swapped");
                Check.Same("piece", Changed(state, (up, right), (right, up)), "a corner mirrored");
                var stickers = state.Copy();
                int wrong = Enumerable.Range(0, 54).First(index => stickers[index] != Colour.Red);
                stickers[wrong] = Colour.Red;
                Check.Same("many", Checker.Check(new CubeState(stickers)).Say, "ten reds");
            }
        }

        /* A 2x2 has only corners: one twisted or mirrored is caught, and so are too many of a colour, but two swapped are
           fine: any 2x2 can be turned to any order of its corners. */
        public static void BadTwosAreCaught()
        {
            var random = new Random(13);
            var two = Puzzle.Two;
            for (int count = 0; count < 300; count++)
            {
                var state = two.Mixed(random);
                int up = two.Index(Side.Up, 1, 1), right = two.Index(Side.Right, 0, 0), front = two.Index(Side.Front, 0, 1);
                Check.Same("twisted", Changed(state, (up, right), (right, front), (front, up)), "a corner twisted");
                Check.Same("piece", Changed(state, (up, right), (right, up)), "a corner mirrored");
                int otherUp = two.Index(Side.Up, 1, 0), otherFront = two.Index(Side.Front, 0, 0), otherLeft = two.Index(Side.Left, 0, 1);
                /* the one front right goes front left as the top would take it, and back the other way */
                Check.Same(null, Changed(state, (up, otherUp), (otherUp, up), (otherLeft, front), (otherFront, right), (front, otherLeft), (right, otherFront)), "two corners swapped");
                var stickers = state.Copy();
                int wrong = Enumerable.Range(0, two.Count).First(index => stickers[index] != Colour.Red);
                stickers[wrong] = Colour.Red;
                Check.Same("many", Checker.Check(new CubeState(stickers)).Say, "five reds");
            }
        }

        static string Changed(CubeState state, params (int to, int from)[] moves)
        {
            var stickers = state.Copy();
            foreach (var (to, from) in moves) stickers[to] = state[from];
            return Checker.Check(new CubeState(stickers))?.Say;
        }
    }

    static class SolverTests
    {
        /* the short way does solve the cube, with turns of its sides only, and is short */
        public static void TheShortWaySolvesAnyCubeInFewTurns()
        {
            var random = new Random(11);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            Solver.Ready(Puzzle.Three);
            long ready = watch.ElapsedMilliseconds;
            var turns = new List<int>();
            long longest = 0;
            for (int count = 0; count < 40; count++)
            {
                var state = Puzzle.Three.Mixed(random);
                watch.Restart();
                var way = Solver.Solve(state);
                longest = Math.Max(longest, watch.ElapsedMilliseconds);
                Check.True(way.All(turn => !turn.WholeCube && turn.Quarters >= 1 && turn.Quarters <= 3), "not a turn of a side");
                Check.True(state.After(way).IsSolved, $"not solved: {state}");
                Check.True(way.Count <= 21, $"{way.Count} turns for {state}");
                turns.Add(way.Count);
            }
            Console.WriteLine($"      3x3: ready in {ready} ms; {turns.Average():0.0} turns on average, {turns.Max()} at most, {turns.Count(count => count < 20)} of {turns.Count} under 20; {longest} ms at most");
            /* a cube a few turns from solved is solved in no more than those */
            for (int count = 0; count < 20; count++)
            {
                var state = Puzzle.Three.Mixed(random, 4);
                var way = Solver.Solve(state);
                Check.True(state.After(way).IsSolved && way.Count <= 4, $"{way.Count} turns for a cube 4 turns away");
            }
            Check.Same(0, Solver.Solve(Puzzle.Three.Solved).Count, "nothing to do to a solved cube");
        }

        /* a 2x2's shortest way is found: never more than eleven turns, however it's held */
        public static void TheShortWaySolvesA2x2InElevenAtMost()
        {
            var random = new Random(12);
            var turns = new List<int>();
            for (int count = 0; count < 400; count++)
            {
                var state = Puzzle.Two.Mixed(random).After(new Turn('y', random.Next(4)));
                var way = Solver.Solve(state);
                Check.True(way.All(turn => "URF".IndexOf(turn.Letter) >= 0), "a 2x2 is solved with the top, the right and the front");
                Check.True(state.After(way).IsSolved, $"not solved: {state}");
                Check.True(way.Count <= 11, $"{way.Count} turns for {state}");
                turns.Add(way.Count);
            }
            Console.WriteLine($"      2x2: {turns.Average():0.0} turns on average, {turns.Max()} at most");
            for (int count = 0; count < 20; count++)
            {
                var state = Puzzle.Two.Mixed(random, 3);
                Check.True(Solver.Solve(state).Count <= 3, "more turns than it took to mix");
            }
        }
    }

    static class TeacherTests
    {
        public static void EveryCubeIsSolved()
        {
            var random = new Random(3);
            foreach (var course in Course.All)
            {
                var turns = new List<int>();
                for (int count = 0; count < (course == Course.Three ? 4000 : 2000); count++)
                {
                    var state = course.Puzzle.Mixed(random).After(new Turn('y', random.Next(4)));
                    var steps = Teacher.Solve(state);
                    var stage = course.First;
                    foreach (var step in steps)
                    {
                        Check.True(course.Index(step.Stage) >= course.Index(stage), $"back to {step.Stage} from {stage}");
                        stage = step.Stage;
                        state = state.After(step.Turns);
                    }
                    Check.True(state.IsSolved, "not solved");
                    turns.Add(steps.Sum(step => step.Turns.Count(turn => !turn.WholeCube)));
                }
                Console.WriteLine($"      {course.Puzzle.Size}x{course.Puzzle.Size}: {turns.Average():0} quarter turns on average, {turns.Max()} at most");
            }
        }

        /* every option, not only the cheapest, ends with the earlier stages still done and gets nearer the goal */
        public static void EveryOptionIsSound()
        {
            var random = new Random(4);
            foreach (var course in Course.All)
            for (int count = 0; count < 150; count++)
            {
                var state = course.Puzzle.Mixed(random);
                while (!state.IsSolved)
                {
                    var stage = Teacher.Current(state);
                    foreach (var option in Teacher.Options(state, stage))
                    {
                        var after = option.Aggregate(state, (now, step) => now.After(step.Turns));
                        Check.True(!(course.Before(stage) is Stage before) || Teacher.Done(after, before), $"{stage} option breaks what's before: {option[0].Say}");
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
            foreach (var course in Course.All)
            for (int count = 0; count < 300; count++)
                Check.True(Follow(new Coach(course.Puzzle.Mixed(random), null), random, 0) < 400, "too long");
        }

        public static void FromMixedToAnyStage()
        {
            var random = new Random(17);
            foreach (var course in Course.All)
            foreach (var stage in course.Stages)
                for (int count = 0; count < 40; count++)
                {
                    var coach = new Coach(course.Puzzle.Mixed(random), null, stage);
                    Follow(coach, random, count % 2 * 0.08);
                    Check.True(Teacher.Done(coach.State, stage), "stopped before the end of " + stage);
                }
        }

        public static void StrayingIsForgiven()
        {
            var random = new Random(6);
            foreach (var course in Course.All)
            {
                for (int count = 0; count < 100; count++) Follow(new Coach(course.Puzzle.Mixed(random), null), random, 0.08);
                foreach (var stage in course.Stages)
                    for (int count = 0; count < 40; count++) Follow(new Coach(Quiz.At(stage, random), stage), random, 0.1);
            }
        }

        /* doing any sensible thing, in whatever hold, is never called lost; on a 2x2 a way may end in a solved cube a turn
           early, as a turn of the bottom and one of the top the other way are the whole cube turned */
        public static void OtherGoodWaysAreNotLost()
        {
            var random = new Random(7);
            foreach (var course in Course.All)
            for (int count = 0; count < 100; count++)
            {
                var coach = new Coach(course.Puzzle.Mixed(random), null);
                while (!coach.Finished)
                {
                    var options = Teacher.Options(coach.State, coach.Stage);
                    foreach (var turn in options[random.Next(options.Count)].SelectMany(step => step.Turns))
                    {
                        if (coach.Finished) break;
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
            foreach (var stage in new[] { Stage.YellowCross, Stage.CornerTwist })
            for (int count = 0; count < 50; count++)
            {
                var coach = new Coach(Quiz.At(stage, random), stage);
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
                var coach = new Coach(Puzzle.Three.Mixed(random), null);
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
            foreach (var course in Course.All)
            {
                var start = course.Puzzle.Mixed(random);
                var coach = new Coach(start, null);
                for (int count = 0; count < 60; count++) coach.Make(new Turn("URFDLBy"[random.Next(7)]));
                while (coach.CanUndo) coach.Undo();
                Check.Same(start, coach.State, "undone");
                Follow(coach, random, 0);
            }
        }
    }
}
