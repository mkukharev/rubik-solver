using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* The 2x2, taught the way the cube's corners are, with the same moves: one white corner down, then the others beside
       it, then the yellow corners into their places, then twisted. A 2x2 has no middles to say where a piece lives, so
       the pieces already in say it: a white corner goes beside the white corner that shares its front colour, and a
       yellow corner sits on the white corner with the same two colours. */
    public static partial class Teacher
    {
        internal static readonly Place DownFrontLeft = new Place(-1, -1, 1), DownFrontRight = new Place(1, -1, 1), DownBackRight = new Place(1, -1, -1),
            UpFrontRight = new Place(1, 1, 1);
        static readonly Place down = new Place(0, -1, 0), front = new Place(0, 0, 1), right = new Place(1, 0, 0);

        internal static Colour Facing(CubeState state, Place place, Place way) => state[state.Puzzle.Index(place, way)];
        internal static bool WhiteDown(CubeState state, Place place) => Facing(state, place, down) == Colour.White;

        /* the two white corners at the bottom in front are in, side by side: white down, and the same colour in front */
        internal static bool PairInFront(CubeState state) => WhiteDown(state, DownFrontLeft) && WhiteDown(state, DownFrontRight) &&
            Facing(state, DownFrontLeft, front) == Facing(state, DownFrontRight, front);
        internal static bool PairOnRight(CubeState state) => WhiteDown(state, DownFrontRight) && WhiteDown(state, DownBackRight) &&
            Facing(state, DownFrontRight, right) == Facing(state, DownBackRight, right);
        /* the yellow corner front right sits on the white corner with the same two colours */
        internal static bool CornerPlaced(CubeState state) => state.PieceAt(UpFrontRight)
            .SetEquals(new[] { Colour.Yellow, Facing(state, DownFrontRight, front), Facing(state, DownFrontRight, right) });

        static bool TwoDone(CubeState state, Stage stage)
        {
            switch (stage)
            {
                case Stage.FirstCorner: return state.Puzzle.Pieces.Any(place => place.Y == -1 && WhiteDown(state, place));
                case Stage.WhiteSide: return AllHolds(state, PairInFront);
                case Stage.CornerPlaces: return Done(state, Stage.WhiteSide) && AllHolds(state, CornerPlaced);
                default: throw new ArgumentException("not a stage of the 2x2: " + stage);
            }
        }

        static void TwoOptions(CubeState state, Stage stage, List<Option> options)
        {
            switch (stage)
            {
                case Stage.FirstCorner: FirstCorner(state, options); break;
                case Stage.WhiteSide: WhiteSide(state, options); break;
                case Stage.CornerPlaces: CornerPlaces(state, options); break;
                default: throw new ArgumentException("not a stage of the 2x2: " + stage);
            }
        }

        /* Righty, again and again, until it's so: each time it's said what the corner is doing (see WhiteCorners) */
        static Option Righties(Option option, Colour[] piece, Func<CubeState, bool> until, bool fromTop)
        {
            for (int again = 0; !until(option.State); again++)
            {
                if (again > 6) throw new InvalidOperationException("Righty never puts it in: " + option.State);
                option.Add(again == 0 && fromTop ? "corner.righty" : option.State.Find(piece).Y < 0 ? "corner.twisted" : "corner.back", Righty, piece);
            }
            return option;
        }

        /* Any white corner, white down, anywhere at the bottom: the first is home wherever it goes. */
        static void FirstCorner(CubeState state, List<Option> options)
        {
            for (int hold = 0; hold < 4; hold++)
            {
                var held = state.After(new Turn('y', hold));
                bool Down(CubeState now) => WhiteDown(now, DownFrontRight);
                var under = held.PieceAt(DownFrontRight).ToArray();
                if (under.Contains(Colour.White))
                    options.Add(Righties(new Option(state, Stage.FirstCorner).Add("two.start.under", Turn.Times('y', hold), under), under, Down, false));
                foreach (var place in held.Puzzle.Pieces.Where(place => place.Y == 1 && held.PieceAt(place).Contains(Colour.White)))
                {
                    var piece = held.PieceAt(place).ToArray();
                    var option = new Option(state, Stage.FirstCorner).Add("two.start.hold", Turn.Times('y', hold), piece)
                        .Top("two.start.above", now => now.Find(piece).Equals(UpFrontRight), piece);
                    options.Add(Righties(option, piece, Down, true));
                }
            }
        }

        /* Held with a white corner that's in at the bottom on the left, the one to go beside it on the right is the other
           white corner with the same front colour. Never from beside a pair already made, which it would take apart. One
           in the wrong place at the bottom is only taken out when no corner can go in as it is: else taking out one and
           putting in another would go on for ever. */
        static void WhiteSide(CubeState state, List<Option> options)
        {
            var stuck = new List<Option>();
            for (int hold = 0; hold < 4; hold++)
            {
                var held = state.After(new Turn('y', hold));
                if (!WhiteDown(held, DownFrontLeft) || PairInFront(held) || PairOnRight(held)) continue;
                var colour = Facing(held, DownFrontLeft, front);
                var left = held.PieceAt(DownFrontLeft);
                var piece = held.Puzzle.Pieces.Select(place => held.PieceAt(place))
                    .First(colours => colours.Contains(Colour.White) && colours.Contains(colour) && !colours.SetEquals(left)).ToArray();
                var at = held.Find(piece);
                if (at.Y == 1)
                {
                    var option = new Option(state, Stage.WhiteSide).Add("two.side.hold", Turn.Times('y', hold), piece, colour)
                        .Top("two.side.above", now => now.Find(piece).Equals(UpFrontRight), piece, colour);
                    options.Add(Righties(option, piece, PairInFront, true));
                }
                else if (at.Equals(DownFrontRight))
                    options.Add(Righties(new Option(state, Stage.WhiteSide).Add("two.side.hold", Turn.Times('y', hold), piece, colour), piece, PairInFront, false));
                /* in the wrong place at the bottom: out it comes, onto the top */
                else
                    for (int other = 0; other < 4; other++)
                        if (state.After(new Turn('y', other)).Find(piece).Equals(DownFrontRight))
                            stuck.Add(new Option(state, Stage.WhiteSide).Add("two.side.stuck", Turn.Times('y', other), piece).Add("corner.out", Righty, piece));
            }
            if (options.Count == 0) options.AddRange(stuck);
        }

        /* With no edges on top, the top can be anywhere: it's turned until one corner is in its place (or all four), and
           the corners move goes round the other three. If no turn of the top puts just one in its place, the move is made
           anyway, and then it's looked at again. */
        static void CornerPlaces(CubeState state, List<Option> options)
        {
            for (int top = 0; top < 4; top++)
            {
                var turned = state.After(new Turn('U', top));
                int placed = Enumerable.Range(0, 4).Count(hold => CornerPlaced(turned.After(new Turn('y', hold))));
                if (placed == 4) options.Add(new Option(state, Stage.CornerPlaces).Add("two.place.top", Turn.Times('U', top), null));
                if (placed != 1) continue;
                for (int hold = 0; hold < 4; hold++)
                {
                    var held = turned.After(new Turn('y', hold));
                    if (!CornerPlaced(held)) continue;
                    var piece = held.PieceAt(UpFrontRight).ToArray();
                    options.Add(new Option(state, Stage.CornerPlaces).Add("two.place.top", Turn.Times('U', top), piece)
                        .Add("place.hold", Turn.Times('y', hold), piece).Add("place.move", CornerMove, piece));
                }
            }
            if (options.Count > 0) return;
            for (int hold = 0; hold < 4; hold++)
                options.Add(new Option(state, Stage.CornerPlaces).Add("place.any", Turn.Times('y', hold), null).Add("two.place.none", CornerMove, null));
        }
    }
}
