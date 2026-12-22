using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    public enum CardKind
    {
        /* something to read, with a cube that shows it */
        Tell,
        /* the app does one piece, a step at a time, saying why */
        Watch,
        /* a move by heart: with arrows, then with its letters only, then with nothing */
        Learn,
        /* questions about what to do when */
        Spot,
        /* the child turns, the coach says what's next */
        Together,
        /* the child turns, and the coach only speaks when asked; needs a few goes with no help at all */
        Alone,
        /* one more go, from a cube that's mixed up all the way, which a lesson's own goes never are */
        Mixed,
        /* the app shows it, the child does it on the real cube and says when it's done: turn by turn, or with Times over 1
           the whole move each time */
        Do
    }

    public sealed class Card
    {
        public CardKind Kind;
        /* the line it says: card.<Say> */
        public string Say;
        public CubeState State;
        /* Tell: turns it shows over and over; Learn: the move */
        public List<Turn> Turns = new List<Turn>();
        public int[] Glow = Array.Empty<int>();
        /* Tell: a piece to light up by its colours, wherever the turns shown take it */
        public Colour[] Look;
        /* Tell: the colours its line names, as a step's line does */
        public Colour[] Colours = Array.Empty<Colour>();
        /* Learn: rounds, the last with nothing shown if there are three. Spot: questions to get right. Alone: goes to win */
        public int Times;
        /* Tell: shows how to tip the cube to see under and behind it */
        public bool Tip;
        /* Tell: how many cards "again" goes back, if it's offered */
        public int Again;
    }

    /* A course's lessons (Course): meeting the cube, its method's stages, and the whole cube; the cube's are ten. Each ends
       with the child doing it alone, because that, not having seen it, is what the app is for. One more is for a real
       cube in the hand: always open, and free. Nobody is asked whether they have one: every lesson is the same for every
       child, and what needs a real cube is simply there for whoever has it. The 2x2's own are in Lessons.Two.cs. */
    public static partial class Lessons
    {
        /* What a finished lesson says last. One that taught a stage says to try it on a real cube too, for whoever has
           one; the last stage's doesn't, as the whole cube comes next. */
        public static string Ending(Course course, int lesson) => lesson == course.Whole ? course.Key("home.master")
            : course.StageOf(lesson) is Stage stage && stage != course.Last ? "lesson.real" : "lesson.done";

        /* The parts of a lesson, for whoever comes back to a finished one and wants only its last go, not all of it again:
           each one's name (part.<name>) and the card it starts at. A card that only tells belongs to what came before
           it, so no part starts in the middle of something being explained; the first part is the lesson from its start. */
        public static List<(string Name, int Card)> Parts(List<Card> cards)
        {
            var parts = new List<(string Name, int Card)> { ("start", 0) };
            for (int index = 1; index < cards.Count; index++)
            {
                string name = PartOf(cards[index].Kind);
                if (name != null && name != parts[parts.Count - 1].Name) parts.Add((name, index));
            }
            return parts;
        }

        static string PartOf(CardKind kind)
        {
            switch (kind)
            {
                case CardKind.Watch: return "start";
                case CardKind.Do: return "do";
                case CardKind.Learn: return "move";
                case CardKind.Spot: return "spot";
                case CardKind.Together: return "together";
                case CardKind.Alone: return "alone";
                case CardKind.Mixed: return "mixed";
                default: return null;
            }
        }

        /* the cube a go at a lesson starts from */
        public static CubeState Start(Course course, int lesson, int go, Random random)
        {
            if (lesson == course.Whole) return course.Puzzle.Mixed(random);
            if (course.StageOf(lesson) is Stage stage) return Quiz.At(stage, random);
            /* meeting the cube: a turn or two to take back */
            var state = course.Puzzle.Solved;
            char last = ' ';
            for (int count = 0; count < (go == 0 ? 1 : 2); count++)
            {
                char letter;
                do letter = "URFL"[random.Next(4)]; while (letter == last || "RL".IndexOf(letter) >= 0 && "RL".IndexOf(last) >= 0);
                last = letter;
                state = state.After(new Turn(letter, random.Next(2) * 2 + 1));
            }
            return state;
        }

        static Card Tell(string say, CubeState state, IEnumerable<int> glow = null, string turns = "") =>
            new Card { Kind = CardKind.Tell, Say = say, State = state, Glow = glow?.ToArray() ?? Array.Empty<int>(), Turns = Turn.Read(turns) };
        /* A moment in a stage, from a cube as that stage meets it: the cube just before the step that take says to start
           at, and that step with as many after it as take asks for. What a move does is shown on it, not only said. */
        static (CubeState State, List<Step> Steps) Moment(Stage stage, Random random, Func<List<Step>, int, int> take)
        {
            for (int tries = 0; tries < 400; tries++)
            {
                var state = Quiz.At(stage, random);
                var plan = Teacher.Plan(state, stage);
                for (int index = 0; index < plan.Count; index++)
                {
                    int count = take(plan, index);
                    if (count > 0) return (state, plan.GetRange(index, count));
                    state = state.After(plan[index].Turns);
                }
            }
            throw new InvalidOperationException($"no such moment in {stage}");
        }

        /* a card that shows those steps' turns over and over, with a piece lit up: the one the first step is about, or
           another that's worth watching; with still, the cube as it is before them, to be looked at */
        static Card Shown(string say, (CubeState State, List<Step> Steps) moment, Colour[] look, bool still = false) => new Card
        {
            Kind = CardKind.Tell, Say = say, State = moment.State, Look = look,
            Turns = still ? new List<Turn>() : moment.Steps.SelectMany(step => step.Turns).ToList()
        };
        static Card Shown(string say, (CubeState State, List<Step> Steps) moment, bool still = false) => Shown(say, moment, moment.Steps[0].Look, still);
        static Colour[] Piece(CubeState state, int x, int y, int z) => state.PieceAt(new Place(x, y, z)).ToArray();

        /* A card that says one plain thing about a cube and lights exactly what it names: these places and these sides'
           middles, and nothing else. How a piece's colours say where it lives is told in such cards, a thing at a time:
           the piece and its colours, then the middles of those colours, then the place between them. */
        static Card Lit(string say, CubeState state, Place[] places, Side[] middles, params Colour[] colours) => new Card
        {
            Kind = CardKind.Tell, Say = say, State = state, Colours = colours,
            Glow = places.SelectMany(place => state.Puzzle.At(place)).Concat(middles.Select(side => state.Puzzle.Middle(side))).ToArray()
        };
        static readonly Side[] none = Array.Empty<Side>(), frontRight = { Side.Front, Side.Right };

        static Card Learn(string say, string turns, int times = 3, Puzzle puzzle = null) =>
            new Card { Kind = CardKind.Learn, Say = say, State = (puzzle ?? Puzzle.Three).Solved, Turns = Turn.Read(turns), Times = times };

        static IEnumerable<int> Kind(int stickers) => Enumerable.Range(0, Puzzle.Three.Count).Where(index => Puzzle.Three.PlaceOf(index).Stickers == stickers);

        /* the pieces a stage puts right */
        static IEnumerable<int> Goal(Stage stage) => Enumerable.Range(0, Puzzle.Three.Count).Where(index =>
        {
            var place = Puzzle.Three.PlaceOf(index);
            switch (stage)
            {
                case Stage.Daisy: return index < 9 && (place.Stickers == 2 || place.Stickers == 1);
                case Stage.WhiteCross: return place.Stickers == 2 && place.Y == -1 || place.Stickers == 1 && place.Y <= 0;
                case Stage.WhiteCorners: return place.Y == -1;
                case Stage.MiddleEdges: return place.Y == 0;
                case Stage.YellowCross: return index < 9 && place.Stickers <= 2;
                case Stage.YellowEdges: return place.Stickers == 2 && place.Y == 1 || place.Stickers == 1 && place.Y == 0;
                case Stage.YellowCorners: return place.Stickers == 3 && place.Y == 1 || place.Stickers == 1 && place.Y == 0;
                default: return true;
            }
        });

        static CubeState Reached(Stage stage, Random random)
        {
            var state = Quiz.At(stage, random);
            foreach (var step in Teacher.Plan(state, stage)) state = state.After(step.Turns);
            return state.Canonical();
        }

        /* For the first time with a real cube: holding it, turning it with nothing lost, looking round it, and finding the way
           back with no Undo. What can be asked depends on how many stages are learnt. */
        static List<Card> RealCards(Course course, int learnt)
        {
            var solved = course.Puzzle.Solved;
            var cards = new List<Card>
            {
                Tell("first.hello", solved),
                /* a 2x2 has no middles to show */
                solved.Puzzle.Middles ? Tell("first.hold", solved, Kind(1)) : Tell(course.Own("first.hold"), solved),
                new Card { Kind = CardKind.Do, Say = "first.turns", State = solved, Turns = Turn.Read("R U F L"), Times = 1 },
                new Card { Kind = CardKind.Do, Say = "first.back", State = solved.After(Turn.Read("R U F L")), Turns = Turn.Read("L' F' U' R'"), Times = 1 },
                Tell("first.same", solved),
                /* six Righties bring everything back, but only if the same side stays in front */
                new Card { Kind = CardKind.Do, Say = "first.six", State = solved, Turns = Turn.Read(Teacher.Righty), Times = 6 },
                Tell("first.round", solved),
                Tell("first.look", solved),
                Tell(course.Own("first.lost"), solved)
            };
            cards[4].Again = 2; cards[6].Again = 1; cards[7].Tip = true;
            if (learnt >= 2) cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 3 });
            cards.Add(Tell(learnt >= course.Stages.Length ? "first.solve" : "first.far", solved));
            return cards;
        }

        /* learnt: how many stages the child has finished, for the real cube's lesson */
        public static List<Card> Cards(Course course, int lesson, Random random, int learnt = int.MaxValue)
        {
            learnt = Math.Min(learnt, course.Stages.Length);
            if (course != Course.Three) return TwoCards(lesson, random, learnt);
            if (lesson == Course.Three.RealCube) return RealCards(course, learnt);
            var cards = new List<Card>();
            if (lesson == 0)
            {
                cards.Add(Tell("meet.hello", Puzzle.Three.Solved));
                cards.Add(Tell("meet.centres", Puzzle.Three.Solved, Kind(1), "R U F R' U' F'"));
                cards.Add(Tell("meet.edges", Puzzle.Three.Solved, Kind(2)));
                cards.Add(Tell("meet.corners", Puzzle.Three.Solved, Kind(3)));
                cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 4 });
                cards.Add(Learn("meet.clockwise", "R L U F", 2));
                cards.Add(Learn("meet.back", "R' L' U' F'", 2));
                cards.Add(Learn("meet.both", "R U D' L' F D", 2));
                cards.Add(new Card { Kind = CardKind.Alone, Say = "alone.0", Times = 3 });
                return cards;
            }
            if (lesson == Course.Three.Whole)
            {
                cards.Add(Tell("9.why", Puzzle.Three.Solved));
                cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 8 });
                cards.Add(new Card { Kind = CardKind.Together, Say = "together.9" });
                cards.Add(new Card { Kind = CardKind.Alone, Say = "alone.9", Times = Learning.WholeGoes });
                cards.Add(Tell("real.9", Puzzle.Three.Solved));
                return cards;
            }
            var stage = (Stage)(lesson - 1);
            cards.Add(Tell(lesson + ".why", Reached(stage, random), Goal(stage)));
            /* a white corner above its home, one Righty from in, and one that takes three: what's said about them is seen */
            bool Twisted(List<Step> plan, int index) => index + 1 < plan.Count && plan[index + 1].Say == "corner.twisted";
            var corner = stage != Stage.WhiteCorners ? default : Moment(stage, random, (plan, index) => plan[index].Say == "corner.righty" && !Twisted(plan, index) ? 1 : 0);
            bool Says(List<Step> plan, int index, string start) => index < plan.Count && plan[index].Say.StartsWith(start);
            /* why this stage is done this way, and how a child can tell where a piece belongs: before how it's done */
            switch (stage)
            {
                case Stage.Daisy: cards.Add(Tell("1.because", Reached(stage, random), Goal(stage))); break;
                case Stage.WhiteCross: cards.Add(Tell("2.because", Reached(stage, random), Goal(stage))); break;
                case Stage.WhiteCorners:
                {
                    var cube = corner.State; Place piece = new Place(1, 1, 1), home = new Place(1, -1, 1);
                    Colour front = cube.Centre(Side.Front), right = cube.Centre(Side.Right);
                    cards.Add(Lit("3.home.1", cube, new[] { piece }, none, front, right));
                    cards.Add(Lit("3.home.2", cube, new[] { piece }, frontRight, front, right));
                    cards.Add(Lit("3.home.3", cube, new[] { piece, home }, frontRight));
                    break;
                }
                case Stage.MiddleEdges:
                {
                    /* an edge that goes to the right, so that both its middles and its home are in sight */
                    var cube = Moment(stage, random, (plan, index) => plan[index].Say == "edge.awayleft" ? 1 : 0).State;
                    Place piece = new Place(0, 1, 1), home = new Place(1, 0, 1);
                    Colour front = cube.Centre(Side.Front), right = cube.Centre(Side.Right);
                    cards.Add(Lit("4.home.1", cube, new[] { piece }, none, front, right));
                    cards.Add(Lit("4.home.2", cube, new[] { piece }, frontRight, front, right));
                    cards.Add(Lit("4.home.3", cube, new[] { piece, home }, frontRight));
                    break;
                }
            }
            cards.Add(Tell(lesson + ".how", Quiz.At(stage, random)));
            /* and what the stage's one little turn does to a piece, before a whole one is watched */
            switch (stage)
            {
                case Stage.Daisy: cards.Add(Shown("1.does", Moment(stage, random, (plan, index) => plan[index].Say == "daisy.lift" ? 1 : 0))); break;
                case Stage.WhiteCross:
                    cards.Add(Shown("2.does", Moment(stage, random, (plan, index) => plan[index].Say == "cross.match" && Says(plan, index + 1, "cross.drop") ? 2 : 0)));
                    break;
                case Stage.YellowCorners:
                {
                    var cube = Moment(stage, random, (plan, index) => plan[index].Say == "place.move" ? 1 : 0).State;
                    var piece = new[] { new Place(1, 1, 1) };
                    Colour front = cube.Centre(Side.Front), right = cube.Centre(Side.Right);
                    cards.Add(Lit("7.home.1", cube, piece, none, front, right));
                    cards.Add(Lit("7.home.2", cube, piece, new[] { Side.Up, Side.Front, Side.Right }, front, right));
                    break;
                }
            }
            cards.Add(new Card { Kind = CardKind.Watch, Say = "watch", State = Quiz.At(stage, random) });
            switch (stage)
            {
                case Stage.WhiteCorners:
                    cards.Add(Learn("learn.righty", Teacher.Righty));
                    cards.Add(Shown("3.does", corner));
                    cards.Add(Shown("3.twisted", Moment(stage, random, (plan, index) =>
                        plan[index].Say == "corner.righty" && Twisted(plan, index) && !Twisted(plan, index + 2) ? 3 : 0)));
                    break;
                case Stage.MiddleEdges:
                    cards.Add(Learn("learn.lefty", Teacher.Lefty));
                    cards.Add(Learn("learn.edgeright", "U " + Teacher.Righty + " y " + Teacher.Lefty));
                    cards.Add(Learn("learn.edgeleft", "U' " + Teacher.Lefty + " y' " + Teacher.Righty));
                    /* the move's two halves: the white corner under the edge's home comes up, then goes back with the edge */
                    var first = Moment(stage, random, (plan, index) => Says(plan, index, "edge.away") ? 2 : 0);
                    cards.Add(Shown("4.out", first, Piece(first.State, first.Steps[1].Say == "edge.out.righty" ? 1 : -1, -1, 1)));
                    cards.Add(Shown("4.in", Moment(stage, random, (plan, index) => Says(plan, index, "edge.next") && Says(plan, index + 1, "edge.in.") ? 2 : 0)));
                    break;
                case Stage.YellowCross:
                    cards.Add(Learn("learn.cross", Teacher.CrossMove));
                    cards.Add(Shown("5.dot", Moment(stage, random, (plan, index) => plan[index].Say == "yellow.dot" ? 1 : 0), null));
                    cards.Add(Shown("5.corner", Moment(stage, random, (plan, index) => plan[index].Say == "yellow.corner" ? 1 : 0), null));
                    break;
                case Stage.YellowEdges:
                    cards.Add(Learn("learn.sides", Teacher.EdgeMove));
                    var swap = Moment(stage, random, (plan, index) => plan[index].Say == "sides.move" ? 1 : 0);
                    cards.Add(Shown("6.does", swap, Piece(swap.State, 0, 1, 1)));
                    break;
                case Stage.YellowCorners:
                    cards.Add(Learn("learn.corners", Teacher.CornerMove));
                    var round = Moment(stage, random, (plan, index) => plan[index].Say == "place.move" ? 1 : 0);
                    cards.Add(Shown("7.does", round, Piece(round.State, -1, 1, 1)));
                    break;
                case Stage.LastTwist:
                    cards.Add(Learn("learn.twist", Teacher.TwistMove));
                    cards.Add(Shown("8.does", Moment(stage, random, (plan, index) =>
                        plan[index].Say == "twist.move" && Says(plan, index + 1, "twist.again") && !Says(plan, index + 2, "twist.again") ? 2 : 0)));
                    /* six twists in all is the fewest there can be: short enough to watch to the end, where it all comes back */
                    cards.Add(Shown("8.mess", Moment(stage, random, (plan, index) => index == 0 && plan.Count(step => step.Say.StartsWith("twist.move") || step.Say == "twist.again") == 6 ? plan.Count : 0), null));
                    break;
            }
            /* A move takes apart what's done and puts it back. Halfway, the cube looks worse than before, and that's where
               children stop: so it's shown before their first go, in every lesson with such a move: the move is made on a
               cube where it's wanted, over and over, and what was done comes back each time. The last twist says it in
               its own way. */
            switch (stage)
            {
                /* the petal on the right is the one Righty lifts out of the cross and puts back */
                case Stage.WhiteCorners: cards.Add(Shown("3.mess", corner, Piece(corner.State, 1, -1, 0))); break;
                case Stage.MiddleEdges: cards.Add(Shown("4.mess", Moment(stage, random, (plan, index) => plan[index].Say.StartsWith("edge.away") ? 4 : 0))); break;
                case Stage.YellowCross: cards.Add(Shown("5.mess", Moment(stage, random, (plan, index) => plan[index].Say == "yellow.line" ? 1 : 0), null)); break;
                case Stage.YellowEdges: cards.Add(Shown("6.mess", Moment(stage, random, (plan, index) => plan[index].Say == "sides.move" ? 1 : 0), null)); break;
                case Stage.YellowCorners: cards.Add(Shown("7.mess", Moment(stage, random, (plan, index) => plan[index].Say == "place.move" ? 1 : 0))); break;
            }
            cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 4 });
            cards.Add(new Card { Kind = CardKind.Together, Say = "together" });
            cards.Add(new Card { Kind = CardKind.Alone, Say = "alone", Times = 3 });
            /* after the last stage there's nothing new to try: the next lesson is the whole cube */
            if (stage == Stage.LastTwist) cards.Add(Tell("real." + lesson, Reached(stage, random), Goal(stage)));
            else cards.Add(new Card { Kind = CardKind.Mixed, Say = "mixed." + lesson, State = Reached(stage, random), Glow = Goal(stage).ToArray() });
            return cards;
        }
    }
}
