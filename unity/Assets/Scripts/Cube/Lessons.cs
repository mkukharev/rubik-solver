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

    /* Ten lessons: meeting the cube, the method's eight stages, and the whole cube. Each ends with the child doing it alone,
       because that, not having seen it, is what the app is for. One more, not one of the ten, is for a real cube in the
       hand: always open, and free. Nobody is asked whether they have one: every lesson is the same for every child, and
       what needs a real cube is simply there for whoever has it. */
    public static class Lessons
    {
        public const int Count = 10, Whole = 9, RealCube = 10, All = 11, Free = 3;
        /* the order they're met in: the real cube's comes straight after the first, where a child with a cube wants it */
        public static readonly int[] Path = { 0, RealCube, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        /* What a finished lesson says last. One that taught a stage says to try it on a real cube too, for whoever has
           one; the last stage's doesn't, as the whole cube comes next. */
        public static string Ending(int lesson) => lesson == Whole ? "home.master" : StageOf(lesson) is Stage stage && stage != Stage.LastTwist ? "lesson.real" : "lesson.done";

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

        public static Stage? StageOf(int lesson) => lesson >= 1 && lesson <= 8 ? (Stage?)(lesson - 1) : null;

        /* the cube a go at a lesson starts from */
        public static CubeState Start(int lesson, int go, Random random)
        {
            if (lesson == Whole) return CubeState.Mixed(random);
            if (lesson > 0) return Quiz.At((Stage)(lesson - 1), random);
            /* meeting the cube: a turn or two to take back */
            var state = CubeState.Solved;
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
            Glow = places.SelectMany(place => CubeState.At(place)).Concat(middles.Select(side => (int)side * 9 + 4)).ToArray()
        };
        static readonly Side[] none = Array.Empty<Side>(), frontRight = { Side.Front, Side.Right };

        static Card Learn(string say, string turns, int times = 3) =>
            new Card { Kind = CardKind.Learn, Say = say, State = CubeState.Solved, Turns = Turn.Read(turns), Times = times };

        static IEnumerable<int> Kind(int stickers) => Enumerable.Range(0, CubeState.Count).Where(index => CubeState.PlaceOf(index).Stickers == stickers);

        /* the pieces a stage puts right */
        static IEnumerable<int> Goal(Stage stage) => Enumerable.Range(0, CubeState.Count).Where(index =>
        {
            var place = CubeState.PlaceOf(index);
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
        static List<Card> RealCards(int learnt)
        {
            var cards = new List<Card>
            {
                Tell("first.hello", CubeState.Solved),
                Tell("first.hold", CubeState.Solved, Kind(1)),
                new Card { Kind = CardKind.Do, Say = "first.turns", State = CubeState.Solved, Turns = Turn.Read("R U F L"), Times = 1 },
                new Card { Kind = CardKind.Do, Say = "first.back", State = CubeState.Solved.After(Turn.Read("R U F L")), Turns = Turn.Read("L' F' U' R'"), Times = 1 },
                Tell("first.same", CubeState.Solved),
                /* six Righties bring everything back, but only if the same side stays in front */
                new Card { Kind = CardKind.Do, Say = "first.six", State = CubeState.Solved, Turns = Turn.Read(Teacher.Righty), Times = 6 },
                Tell("first.round", CubeState.Solved),
                Tell("first.look", CubeState.Solved),
                Tell("first.lost", CubeState.Solved)
            };
            cards[4].Again = 2; cards[6].Again = 1; cards[7].Tip = true;
            if (learnt >= 2) cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 3 });
            cards.Add(Tell(learnt >= 8 ? "first.solve" : "first.far", CubeState.Solved));
            return cards;
        }

        /* learnt: how many stages the child has finished, for the real cube's lesson */
        public static List<Card> Cards(int lesson, Random random, int learnt = 8)
        {
            if (lesson == RealCube) return RealCards(learnt);
            var cards = new List<Card>();
            if (lesson == 0)
            {
                cards.Add(Tell("meet.hello", CubeState.Solved));
                cards.Add(Tell("meet.centres", CubeState.Solved, Kind(1), "R U F R' U' F'"));
                cards.Add(Tell("meet.edges", CubeState.Solved, Kind(2)));
                cards.Add(Tell("meet.corners", CubeState.Solved, Kind(3)));
                cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 4 });
                cards.Add(Learn("meet.clockwise", "R L U F", 2));
                cards.Add(Learn("meet.back", "R' L' U' F'", 2));
                cards.Add(Learn("meet.both", "R U D' L' F D", 2));
                cards.Add(new Card { Kind = CardKind.Alone, Say = "alone.0", Times = 3 });
                return cards;
            }
            if (lesson == Whole)
            {
                cards.Add(Tell("9.why", CubeState.Solved));
                cards.Add(new Card { Kind = CardKind.Spot, Say = "spot", Times = 8 });
                cards.Add(new Card { Kind = CardKind.Together, Say = "together.9" });
                cards.Add(new Card { Kind = CardKind.Alone, Say = "alone.9", Times = Progress.WholeGoes });
                cards.Add(Tell("real.9", CubeState.Solved));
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

    /* What a child has done, kept on the device and nowhere else. Days are whole days since some fixed day, given by the
       caller, so that tests choose them. */
    [Serializable]
    public sealed class Progress
    {
        [Serializable]
        public sealed class Record
        {
            /* the card they're on, goes won alone on it, whether the lesson was ever finished */
            public int card, won;
            public bool done;
            /* for warm-ups: the day it was last done alone, and how many times in a row since */
            public int day, strength;
        }

        public Record[] lessons = NewRecords();
        public bool unlocked, quiet;
        /* a sign on each colour, for a child who can't tell some of them apart */
        public bool shapes;
        /* How the app looks and feels, as the child likes it. Day or night: 0 as the phone is, 1 day, 2 night. The cube:
           0 black with tiles, 1 white with tiles, 2 no stickers. The colour behind: 0 aqua, 1 lilac, 2 peach. Turns that
           take their time, and no taps to feel. */
        public int theme, look, sky;
        public bool gentle, still;
        /* every line read out as it comes, for a child who reads slowly; and the finger that shows a turn is a left hand */
        public bool aloud, left;
        /* the child's own cube, as last painted */
        public string painted = "";
        /* whole cubes solved alone, the day of the last one, and how many of them that day */
        public int solved, solvedDay, solvedThatDay;

        /* the quickest whole cube against the clock, in seconds; 0 if there's none yet */
        public int best;

        /* Solving it twice in one sitting doesn't mean knowing it next week. So it takes five, at most two of them in a day,
           which makes three days; and for the last two there's no Undo, as on a real cube. */
        public const int WholeGoes = 5, WholeGoesADay = 2, WholeGoesWithoutUndo = 2;

        static readonly int[] daysBetween = { 1, 3, 7, 16, 35 };

        static Record[] NewRecords() => Enumerable.Range(0, Lessons.All).Select(_ => new Record()).ToArray();

        public bool Reached(int lesson) => lesson == 0 || lesson == Lessons.RealCube || lessons[lesson - 1].done;
        public bool Paid(int lesson) => unlocked || lesson < Lessons.Free || lesson == Lessons.RealCube;
        public int DoneCount => lessons.Take(Lessons.Count).Count(record => record.done);
        /* stages finished, one after the other */
        public int Learnt => lessons.Skip(1).Take(8).TakeWhile(record => record.done).Count();

        public bool WholeLearnt => solved >= WholeGoes;
        /* whether a whole cube solved alone today would count */
        public bool WholeCounts(int today) => !WholeLearnt && (solvedDay != today || solvedThatDay < WholeGoesADay);
        public bool WholeWithUndo => solved < WholeGoes - WholeGoesWithoutUndo;
        public void SolvedWhole(int today)
        {
            if (!WholeCounts(today)) return;
            solvedThatDay = solvedDay == today ? solvedThatDay + 1 : 1;
            solvedDay = today;
            solved++;
        }

        /* A whole cube solved against the clock, once the lessons are done. As with every go, one with help doesn't count:
           only a time made alone can be the best. True if this one is. */
        public bool Timed(int seconds, bool helped)
        {
            if (helped || seconds <= 0 || best > 0 && seconds >= best) return false;
            best = seconds;
            return true;
        }

        /* practised: whether a go alone was part of it. A finished lesson can be opened at any part (Lessons.Parts), and one
           opened at its last card and closed again is no practice: its warm-up still comes when it was due. */
        public void Finish(int lesson, int today, bool practised = true)
        {
            var record = lessons[lesson];
            record.card = record.won = 0;
            if (!record.done) { record.done = true; record.strength = 0; record.day = today; }
            else if (practised) record.day = today;
        }

        /* the finished lesson longest overdue for a warm-up, or -1: what isn't used is forgotten, and a little later each time */
        public int Due(int today)
        {
            int due = -1, longest = -1;
            for (int lesson = 1; lesson < Lessons.Count; lesson++)
            {
                var record = lessons[lesson];
                int over = today - record.day - daysBetween[Math.Min(record.strength, daysBetween.Length - 1)];
                if (record.done && Paid(lesson) && over >= 0 && over > longest) { due = lesson; longest = over; }
            }
            return due;
        }

        public void WarmedUp(int lesson, bool alone, int today)
        {
            lessons[lesson].strength = alone ? lessons[lesson].strength + 1 : 0;
            lessons[lesson].day = today;
        }

        /* a saved one may be older than the app, or damaged */
        public Progress Mended()
        {
            if (lessons == null) lessons = NewRecords();
            /* one from before a lesson was added keeps the others */
            if (lessons.Length != Lessons.All) Array.Resize(ref lessons, Lessons.All);
            for (int lesson = 0; lesson < lessons.Length; lesson++) if (lessons[lesson] == null) lessons[lesson] = new Record();
            painted = painted ?? "";
            return this;
        }
    }
}
