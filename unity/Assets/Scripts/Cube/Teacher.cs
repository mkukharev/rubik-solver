using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* The stages of every course's method (Course.Stages has each one's, in order). Yellow stays on top throughout. The
       cube's eight come first, then the 2x2's four. */
    public enum Stage { Daisy, WhiteCross, WhiteCorners, MiddleEdges, YellowCross, YellowEdges, YellowCorners, LastTwist, FirstCorner, WhiteSide, CornerPlaces, CornerTwist }

    /* One thing to do, said in one line: Say names the line (step.<Say> in the text file), Colours fill its gaps, Look is
       the piece it's about (by its colours, so it's found again wherever it goes; null if none), Turns are quarter turns. */
    public sealed class Step
    {
        public Stage Stage;
        public string Say;
        public Colour[] Colours = Array.Empty<Colour>();
        public Colour[] Look;
        public List<Turn> Turns;
    }

    /* Solves the way a child is taught to, never the shortest way: the same few moves every time, each with its reason. */
    public static partial class Teacher
    {
        public const string Righty = "R U R' U'", Lefty = "L' U' L U", CrossMove = "F R U R' U' F'", EdgeMove = "R U R' U R U2 R' U",
            CornerMove = "U R U' L' U R' U' L", TwistMove = "R' D' R D";

        static readonly Side[] around = { Side.Front, Side.Right, Side.Back, Side.Left };

        static bool AllHolds(CubeState state, Func<CubeState, bool> front)
        {
            for (int hold = 0; hold < 4; hold++)
            {
                if (!front(state)) return false;
                state = state.After(new Turn('y'));
            }
            return true;
        }

        static bool PetalInFront(CubeState state) => state[Side.Up, 2, 1] == Colour.White;
        static bool WhiteEdgeHome(CubeState state) =>
            state[Side.Down, 0, 1] == Colour.White && state[Side.Front, 2, 1] == state.Centre(Side.Front);
        static bool WhiteCornerHome(CubeState state) => state[Side.Down, 0, 2] == Colour.White &&
            state[Side.Front, 2, 2] == state.Centre(Side.Front) && state[Side.Right, 2, 0] == state.Centre(Side.Right);
        static bool MiddleEdgeHome(CubeState state) =>
            state[Side.Front, 1, 2] == state.Centre(Side.Front) && state[Side.Right, 1, 0] == state.Centre(Side.Right);
        static bool YellowCornerPlaced(CubeState state) => state.PieceAt(new Place(1, 1, 1))
            .SetEquals(new[] { Colour.Yellow, state.Centre(Side.Front), state.Centre(Side.Right) });

        /* whether a stage is finished, and everything before it still is */
        public static bool Done(CubeState state, Stage stage)
        {
            switch (stage)
            {
                /* a petal that has gone home to the white side still counts, so the daisy stays done while the cross is made */
                case Stage.Daisy:
                    int petals = 0, home = 0;
                    var held = state;
                    for (int hold = 0; hold < 4; hold++, held = held.After(new Turn('y')))
                    {
                        if (PetalInFront(held)) petals++;
                        if (WhiteEdgeHome(held)) home++;
                    }
                    return petals + home == 4;
                case Stage.WhiteCross: return AllHolds(state, WhiteEdgeHome);
                case Stage.WhiteCorners: return Done(state, Stage.WhiteCross) && AllHolds(state, WhiteCornerHome);
                case Stage.MiddleEdges: return Done(state, Stage.WhiteCorners) && AllHolds(state, MiddleEdgeHome);
                case Stage.YellowCross: return Done(state, Stage.MiddleEdges) && AllHolds(state, front => front[Side.Up, 2, 1] == Colour.Yellow);
                case Stage.YellowEdges: return Done(state, Stage.YellowCross) && AllHolds(state, front => front[Side.Front, 0, 1] == front.Centre(Side.Front));
                case Stage.YellowCorners: return Done(state, Stage.YellowEdges) && AllHolds(state, YellowCornerPlaced);
                case Stage.LastTwist: case Stage.CornerTwist: return state.IsSolved;
                default: return TwoDone(state, stage);
            }
        }

        /* the stage a cube is at: the first not done (the last, if it's solved) */
        public static Stage Current(CubeState state)
        {
            var stages = Course.Of(state.Puzzle).Stages;
            for (int stage = stages.Length - 1; stage > 0; stage--) if (Done(state, stages[stage - 1])) return stages[stage];
            return stages[0];
        }

        /* Every sensible next thing to do in a stage, the cheapest first: each deals with one piece, or does one move, from
           finding it to done. A child may pick any of them, so the coach knows them all. Empty once the stage is done. */
        public static List<List<Step>> Options(CubeState state, Stage stage)
        {
            var options = new List<Option>();
            if (Done(state, stage)) return new List<List<Step>>();
            switch (stage)
            {
                case Stage.Daisy: Daisy(state, options); break;
                case Stage.WhiteCross: WhiteCross(state, options); break;
                case Stage.WhiteCorners: WhiteCorners(state, options); break;
                case Stage.MiddleEdges: MiddleEdges(state, options); break;
                case Stage.YellowCross: YellowCross(state, options); break;
                case Stage.YellowEdges: YellowEdges(state, options); break;
                case Stage.YellowCorners: YellowCorners(state, options); break;
                case Stage.LastTwist: case Stage.CornerTwist: LastTwist(state, stage, options); break;
                default: TwoOptions(state, stage, options); break;
            }
            return options.OrderBy(option => option.Cost).Select(option => option.Steps).ToList();
        }

        /* a stage's steps, start to finish */
        public static List<Step> Plan(CubeState state, Stage stage)
        {
            var steps = new List<Step>();
            for (int round = 0; !Done(state, stage); round++)
            {
                if (round > 12) throw new InvalidOperationException($"{stage} never ends: {state}");
                var option = Options(state, stage)[0];
                steps.AddRange(option);
                foreach (var step in option) state = state.After(step.Turns);
            }
            return steps;
        }

        /* the whole cube's */
        public static List<Step> Solve(CubeState state)
        {
            var steps = new List<Step>();
            while (!state.IsSolved)
            {
                var plan = Plan(state, Current(state));
                foreach (var step in plan) state = state.After(step.Turns);
                steps.AddRange(plan);
            }
            return steps;
        }

        sealed class Option
        {
            readonly Stage stage;
            public CubeState State;
            public readonly List<Step> Steps = new List<Step>();
            public int Cost;
            public Option(CubeState state, Stage stage) { State = state; this.stage = stage; }

            /* a step with no turns isn't worth saying */
            public Option Add(string say, List<Turn> turns, Colour[] look, params Colour[] colours)
            {
                if (turns.Count == 0) return this;
                Steps.Add(new Step { Stage = stage, Say = say, Turns = turns, Look = look, Colours = colours });
                State = State.After(turns);
                Cost += turns.Count;
                return this;
            }
            public Option Add(string say, string turns, Colour[] look, params Colour[] colours) => Add(say, Turn.Read(turns), look, colours);

            /* turns the top the shortest way until something is so */
            public Option Top(string say, Func<CubeState, bool> until, Colour[] look, params Colour[] colours)
            {
                foreach (int quarters in new[] { 0, 1, 3, 2 })
                    if (until(State.After(new Turn('U', quarters)))) return Add(say, Turn.Times('U', quarters), look, colours);
                throw new InvalidOperationException($"{say}: no turn of the top does it");
            }
        }

        static void Daisy(CubeState state, List<Option> options)
        {
            for (int hold = 0; hold < 4; hold++)
            {
                var held = state.After(new Turn('y', hold));
                Colour[] Piece(int x, int y, int z) => held.PieceAt(new Place(x, y, z)).ToArray();
                Option Start(Colour[] piece) => new Option(state, Stage.Daisy).Add("daisy.hold", Turn.Times('y', hold), piece);
                bool RightFree(CubeState now) => now[Side.Up, 1, 2] != Colour.White;
                bool LeftFree(CubeState now) => now[Side.Up, 1, 0] != Colour.White;
                bool FrontFree(CubeState now) => now[Side.Up, 2, 1] != Colour.White;

                if (held[Side.Front, 1, 2] == Colour.White)
                {
                    var piece = Piece(1, 0, 1);
                    options.Add(Start(piece).Top("daisy.space", RightFree, piece).Add("daisy.lift", "R", piece));
                }
                if (held[Side.Front, 1, 0] == Colour.White)
                {
                    var piece = Piece(-1, 0, 1);
                    options.Add(Start(piece).Top("daisy.space", LeftFree, piece).Add("daisy.lift", "L'", piece));
                }
                if (held[Side.Down, 0, 1] == Colour.White)
                {
                    var piece = Piece(0, -1, 1);
                    var option = Start(piece).Top("daisy.space", FrontFree, piece).Add("daisy.under", "F2", piece);
                    if (WhiteEdgeHome(held)) option.Cost += 20;
                    options.Add(option);
                }
                if (held[Side.Front, 0, 1] == Colour.White)
                {
                    var piece = Piece(0, 1, 1);
                    options.Add(Start(piece).Add("daisy.flip", "F", piece).Top("daisy.space", RightFree, piece).Add("daisy.lift", "R", piece));
                }
                if (held[Side.Front, 2, 1] == Colour.White)
                {
                    var piece = Piece(0, -1, 1);
                    options.Add(Start(piece).Top("daisy.space", FrontFree, piece).Add("daisy.flip", "F'", piece)
                        .Top("daisy.space", RightFree, piece).Add("daisy.lift", "R", piece));
                }
            }
        }

        /* every way to hold the cube and turn its top: what's in front then, the caller decides on. A step that brings a piece to
           its middle holds the cube first, so that the child sees the two meet in front. */
        static IEnumerable<(int top, int hold, CubeState state)> Lined(CubeState state)
        {
            for (int top = 0; top < 4; top++)
                for (int hold = 0; hold < 4; hold++)
                    yield return (top, hold, state.After(new Turn('U', top)).After(new Turn('y', hold)));
        }

        static void WhiteCross(CubeState state, List<Option> options)
        {
            foreach (var (top, hold, lined) in Lined(state))
            {
                var colour = lined.Centre(Side.Front);
                if (!PetalInFront(lined) || lined[Side.Front, 0, 1] != colour) continue;
                var piece = new[] { Colour.White, colour };
                options.Add(new Option(state, Stage.WhiteCross).Add("cross.hold", Turn.Times('y', hold), piece, colour)
                    .Add("cross.match", Turn.Times('U', top), piece, colour).Add("cross.drop", "F2", piece, colour));
            }
        }

        static void WhiteCorners(CubeState state, List<Option> options)
        {
            bool waiting = state.Puzzle.Pieces.Any(place => place.Stickers == 3 && place.Y == 1 && state.PieceAt(place).Contains(Colour.White));
            for (int hold = 0; hold < 4; hold++)
            {
                var held = state.After(new Turn('y', hold));
                if (WhiteCornerHome(held)) continue;
                Colour front = held.Centre(Side.Front), right = held.Centre(Side.Right);
                var piece = new[] { Colour.White, front, right };
                if (held.Find(piece).Y == 1)
                {
                    var option = new Option(state, Stage.WhiteCorners).Add("corner.hold", Turn.Times('y', hold), piece, front, right)
                        .Top("corner.above", now => now.Find(piece).Equals(new Place(1, 1, 1)), piece, front, right);
                    /* Righty swaps the corner on top with the one under it, turned a little: so it's in after one, three or
                       five, and between them it's either in but twisted or back on top. Each is said for what it is. */
                    for (int again = 0; !WhiteCornerHome(option.State); again++)
                        option.Add(again == 0 ? "corner.righty" : option.State.Find(piece).Y < 0 ? "corner.twisted" : "corner.back", Righty, piece);
                    options.Add(option);
                }
                else if (!waiting && held.PieceAt(new Place(1, -1, 1)).Contains(Colour.White))
                {
                    var stuck = held.PieceAt(new Place(1, -1, 1)).ToArray();
                    options.Add(new Option(state, Stage.WhiteCorners).Add("corner.stuck", Turn.Times('y', hold), stuck).Add("corner.out", Righty, stuck));
                }
            }
        }

        static void MiddleEdges(CubeState state, List<Option> options)
        {
            foreach (var (top, hold, lined) in Lined(state))
            {
                var piece = lined.PieceAt(new Place(0, 1, 1)).ToArray();
                var front = lined.Centre(Side.Front);
                if (piece.Contains(Colour.Yellow) || lined[Side.Front, 0, 1] != front) continue;
                var option = new Option(state, Stage.MiddleEdges).Add("edge.hold", Turn.Times('y', hold), piece, front)
                    .Add("edge.match", Turn.Times('U', top), piece, front);
                var other = lined[Side.Up, 2, 1];
                if (other == lined.Centre(Side.Right))
                    option.Add("edge.awayleft", "U", piece, other).Add("edge.out.righty", Righty, piece).Add("edge.nextleft", "y", piece).Add("edge.in.lefty", Lefty, piece);
                else
                    option.Add("edge.awayright", "U'", piece, other).Add("edge.out.lefty", Lefty, piece).Add("edge.nextright", "y'", piece).Add("edge.in.righty", Righty, piece);
                options.Add(option);
            }
            if (options.Count > 0) return;
            for (int hold = 0; hold < 4; hold++)
            {
                var held = state.After(new Turn('y', hold));
                var stuck = held.PieceAt(new Place(1, 0, 1)).ToArray();
                if (stuck.Contains(Colour.Yellow) || MiddleEdgeHome(held)) continue;
                options.Add(new Option(state, Stage.MiddleEdges).Add("edge.stuck", Turn.Times('y', hold), stuck).Add("edge.out", "U", stuck)
                    .Add("edge.free.righty", Righty, stuck).Add("edge.nextleft", "y", stuck).Add("edge.free.lefty", Lefty, stuck));
            }
        }

        /* what the yellow edges on top make */
        public enum YellowShape { Dot, Corner, Line, Cross }
        public static YellowShape Shape(CubeState state)
        {
            bool front = state[Side.Up, 2, 1] == Colour.Yellow, right = state[Side.Up, 1, 2] == Colour.Yellow,
                back = state[Side.Up, 0, 1] == Colour.Yellow, left = state[Side.Up, 1, 0] == Colour.Yellow;
            if (front && right && back && left) return YellowShape.Cross;
            if ((front && back) || (left && right)) return YellowShape.Line;
            return front || right || back || left ? YellowShape.Corner : YellowShape.Dot;
        }

        static void YellowCross(CubeState state, List<Option> options)
        {
            var shape = Shape(state);
            for (int hold = 0; hold < 4; hold++)
            {
                var held = state.After(new Turn('y', hold));
                bool back = held[Side.Up, 0, 1] == Colour.Yellow, left = held[Side.Up, 1, 0] == Colour.Yellow, right = held[Side.Up, 1, 2] == Colour.Yellow;
                if (shape == YellowShape.Corner && !(back && left)) continue;
                if (shape == YellowShape.Line && !(left && right)) continue;
                string name = shape == YellowShape.Corner ? "corner" : shape == YellowShape.Line ? "line" : "dot";
                options.Add(new Option(state, Stage.YellowCross).Add("yellow.hold" + name, Turn.Times('y', hold), null).Add("yellow." + name, CrossMove, null));
            }
        }

        /* which of the top's edges match their sides' middles: front, right, back, left */
        public static bool[] Matches(CubeState state) => around.Select(side => state[side, 0, 1] == state.Centre(side)).ToArray();

        static void YellowEdges(CubeState state, List<Option> options)
        {
            foreach (var (top, hold, lined) in Lined(state))
            {
                var match = Matches(lined);
                if (match.All(same => same))
                {
                    if (hold == 0) options.Add(new Option(state, Stage.YellowEdges).Add("sides.last", Turn.Times('U', top), null));
                    continue;
                }
                bool neighbours = match[1] && match[2], opposite = match[0] && match[2];
                if (!neighbours && !opposite) continue;
                options.Add(new Option(state, Stage.YellowEdges).Add("sides.match", Turn.Times('U', top), null)
                    .Add(neighbours ? "sides.hold" : "sides.holdopposite", Turn.Times('y', hold), null)
                    .Add(neighbours ? "sides.move" : "sides.moveopposite", EdgeMove, null));
            }
        }

        static void YellowCorners(CubeState state, List<Option> options)
        {
            bool some = false;
            for (int hold = 0; hold < 4; hold++) some |= YellowCornerPlaced(state.After(new Turn('y', hold)));
            for (int hold = 0; hold < 4; hold++)
            {
                var held = state.After(new Turn('y', hold));
                if (some && !YellowCornerPlaced(held)) continue;
                var piece = some ? held.PieceAt(new Place(1, 1, 1)).ToArray() : null;
                options.Add(new Option(state, Stage.YellowCorners).Add(some ? "place.hold" : "place.any", Turn.Times('y', hold), piece)
                    .Add(some ? "place.move" : "place.none", CornerMove, piece));
            }
        }

        /* the top of the corner front right, on any cube */
        static Colour TopFrontRight(CubeState state) => state[state.Puzzle.Index(new Place(1, 1, 1), new Place(0, 1, 0))];

        /* the cube's last stage, and the 2x2's: the same move, the same way */
        static void LastTwist(CubeState state, Stage stage, List<Option> options)
        {
            bool Ready(CubeState now) => TopFrontRight(now) == Colour.Yellow;
            for (int hold = 0; hold < 4; hold++)
            {
                if (Ready(state.After(new Turn('y', hold)))) continue;
                Colour[] Corner(CubeState now) => now.PieceAt(new Place(1, 1, 1)).ToArray();
                var option = new Option(state, stage);
                option.Add("twist.hold", Turn.Times('y', hold), Corner(state.After(new Turn('y', hold))));
                for (int corner = 0; corner < 4; corner++)
                {
                    var piece = Corner(option.State);
                    for (int again = 0; !Ready(option.State); again++) option.Add(again == 0 ? "twist.move" : "twist.again", TwistMove, piece);
                    var next = new[] { 1, 3, 2 }.Where(quarters => !Ready(option.State.After(new Turn('U', quarters)))).ToArray();
                    if (next.Length == 0) break;
                    /* a 2x2 has one row below, not two */
                    option.Add(Course.Of(state.Puzzle).Own("twist.next"), Turn.Times('U', next[0]), Corner(option.State.After(new Turn('U', next[0]))));
                }
                options.Add(option.Top("twist.last", now => now.IsSolved, null));
            }
        }
    }
}
