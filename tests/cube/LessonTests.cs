using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Cubewise.Cube;

namespace Cubewise.Tests
{
    static class LessonTests
    {
        static string Root([CallerFilePath] string here = "") => Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets");
        static string[] Languages() => Directory.GetFiles(Path.Combine(Root(), "Resources/Text"), "*.txt").Select(Path.GetFileNameWithoutExtension).ToArray();

        static Dictionary<string, string> Lines(string language = "en")
        {
            var lines = new Dictionary<string, string>();
            foreach (var line in File.ReadAllLines(Path.Combine(Root(), $"Resources/Text/{language}.txt")))
            {
                if (line.Length == 0 || line[0] == '#') continue;
                int equals = line.IndexOf(" = ", StringComparison.Ordinal);
                Check.True(equals > 0, "not a line: " + line);
                Check.True(lines.TryAdd(line.Substring(0, equals), line.Substring(equals + 3)), "twice: " + line);
            }
            return lines;
        }

        public static void EveryLineIsWritten()
        {
            var lines = Lines();
            var random = new Random(1);
            var wanted = new HashSet<string>();
            void Said(string key, int colours)
            {
                wanted.Add(key);
                if (lines.TryGetValue(key, out var line)) for (int gap = 0; gap < 2; gap++) if (line.Contains("{" + gap)) Check.True(colours > gap, "no colour for " + key);
            }
            foreach (var course in Course.All)
            {
                for (int count = 0; count < 400; count++)
                    foreach (var step in Teacher.Solve(course.Puzzle.Mixed(random))) Said("step." + step.Say, step.Colours.Length);
                for (int count = 0; count < 200; count++)
                    foreach (var stage in course.Stages)
                        foreach (var option in Teacher.Options(Quiz.At(stage, random), stage)) foreach (var step in option) Said("step." + step.Say, step.Colours.Length);
                for (int learnt = 0; learnt <= course.Stages.Length; learnt++) foreach (var card in Lessons.Cards(course, course.RealCube, random, learnt)) wanted.Add("card." + card.Say);
                for (int lesson = 0; lesson < course.Total; lesson++) foreach (var part in Lessons.Parts(Lessons.Cards(course, lesson, random))) wanted.Add("part." + part.Name);
                wanted.Add(course.Key("lesson", course.RealCube));
                wanted.Add(Lessons.Ending(course, course.RealCube));
                for (int lesson = 0; lesson < course.Count; lesson++)
                {
                    wanted.Add(course.Key("lesson", lesson)); wanted.Add(course.Key("alone.goal", lesson));
                    wanted.Add(Lessons.Ending(course, lesson));
                    foreach (var card in Lessons.Cards(course, lesson, random)) Said("card." + card.Say, card.Look == null ? card.Colours.Length : 3);
                    for (int number = 0; number < 60; number++)
                    {
                        var question = Quiz.Ask(course, lesson, number, random);
                        Said("ask." + question.Say, question.Colours.Length); Said("why." + question.Why, question.Colours.Length);
                        foreach (var choice in question.Choices) wanted.Add(choice);
                    }
                }
                /* what the app says through a course: each course has its own line (a lesson's number after it is above) */
                foreach (var file in Directory.GetFiles(Path.Combine(Root(), "Scripts/App"), "*.cs"))
                    foreach (Match match in Regex.Matches(File.ReadAllText(file), "Key\\(\"([a-z0-9.]+)\"\\)")) wanted.Add(course.Key(match.Groups[1].Value));
            }
            foreach (var say in new[] { "many", "piece", "twice", "twisted", "flipped", "swapped" }) wanted.Add("check." + say);
            foreach (var file in Directory.GetFiles(Path.Combine(Root(), "Scripts/App"), "*.cs"))
                foreach (Match match in Regex.Matches(File.ReadAllText(file), "Words\\.Say\\(\"([a-z0-9.]+)\"[,)]")) wanted.Add(match.Groups[1].Value);
            var missing = wanted.Where(name => !lines.ContainsKey(name)).ToArray();
            Check.True(missing.Length == 0, "not written: " + string.Join(", ", missing));
        }

        /* what fills a gap, whatever form of it a line asks for */
        sealed class Gap : IFormattable
        {
            public string ToString(string form, IFormatProvider provider) => "gap";
        }

        /* the cube's best-known name is a trade mark, and not ours to use */
        public static void NoLineUsesTheCubesTradeName()
        {
            foreach (var language in Languages())
                foreach (var line in Lines(language)) Check.True(line.Value.IndexOf("rubik", StringComparison.OrdinalIgnoreCase) < 0, $"says the trade name: {language} {line.Key}");
        }

        /* A translation says what English says: every line of its own is one English has, with the same gaps to fill.
           It may lack a line (English is said then), and it may add forms of the colours' names (colour.green.to). */
        public static void EveryLanguageSaysTheSameLines()
        {
            var english = Lines();
            HashSet<string> Gaps(string line) => new HashSet<string>(Regex.Matches(line, "\\{(\\d+)[^}]*\\}").Select(match => match.Groups[1].Value));
            Check.True(english.ContainsKey("voice") && english.ContainsKey("date") && Enumerable.Range(1, 12).All(month => english.ContainsKey("month." + month)), "the voice and the months");
            foreach (var language in Languages().Where(language => language != "en"))
                foreach (var line in Lines(language))
                {
                    if (Regex.IsMatch(line.Key, "^colour\\.[a-z]+\\.[a-z]+$")) continue;
                    Check.True(english.TryGetValue(line.Key, out var said), $"{language} has a line English hasn't: {line.Key}");
                    Check.True(Gaps(said).SetEquals(Gaps(line.Value)), $"{language} fills other gaps in {line.Key}");
                }
            /* and every line can be filled in: no brace is left open, and a form that's asked for is there */
            foreach (var language in Languages())
            {
                var lines = Lines(language);
                foreach (var line in lines)
                {
                    try { string.Format(line.Value, new Gap(), new Gap(), new Gap()); }
                    catch (FormatException) { Check.True(false, $"{language} can't be filled in: {line.Key}"); }
                    foreach (Match form in Regex.Matches(line.Value, "\\{\\d+:([^}]*)\\}"))
                        foreach (var colour in new[] { "yellow", "orange", "green", "white", "red", "blue" })
                            Check.True(lines.ContainsKey($"colour.{colour}.{form.Groups[1].Value}"), $"{language} {line.Key} asks for colour.{colour}.{form.Groups[1].Value}");
                }
            }
        }

        /* the letters a font file can write: its table of them, as ranges (the two ways our fonts are made with) */
        static HashSet<int> Written(byte[] font)
        {
            int Short(int at) => font[at] << 8 | font[at + 1];
            int Long(int at) => Short(at) << 16 | Short(at + 2);
            var written = new HashSet<int>();
            for (int table = 0; table < Short(4); table++)
            {
                int entry = 12 + table * 16;
                if (System.Text.Encoding.ASCII.GetString(font, entry, 4) != "cmap") continue;
                int cmap = Long(entry + 8);
                for (int part = 0; part < Short(cmap + 2); part++)
                {
                    int at = cmap + Long(cmap + 4 + part * 8 + 4);
                    if (Short(at) == 4)
                    {
                        int ranges = Short(at + 6) / 2;
                        for (int range = 0; range < ranges; range++)
                            for (int letter = Short(at + 16 + ranges * 2 + range * 2); letter <= Short(at + 14 + range * 2) && letter < 0xffff; letter++) written.Add(letter);
                    }
                    else if (Short(at) == 12)
                        for (int range = 0; range < Long(at + 12); range++)
                            for (int letter = Long(at + 16 + range * 12); letter <= Long(at + 20 + range * 12); letter++) written.Add(letter);
                }
            }
            return written;
        }

        /* A language with a font of its own has in it every letter its text uses, in both weights: a letter added to a
           translation and not to the font would be an empty box on the page. No other language uses such letters. */
        public static void EveryLetterHasAFont()
        {
            foreach (var language in Languages())
            {
                var letters = File.ReadAllText(Path.Combine(Root(), $"Resources/Text/{language}.txt")).Where(Alphabet.EastAsian).Distinct().ToArray();
                if (!Alphabet.EastAsian(language))
                {
                    Check.True(letters.Length == 0, $"{language} has letters no font writes: {new string(letters)}");
                    continue;
                }
                foreach (var weight in new[] { "Medium", "Bold" })
                {
                    var written = Written(File.ReadAllBytes(Path.Combine(Root(), $"Resources/Fonts/CubewiseSans-{language}-{weight}.ttf")));
                    var missing = letters.Where(letter => !written.Contains(letter)).ToArray();
                    Check.True(missing.Length == 0, $"{language}'s {weight} font lacks {new string(missing)}: run scripts/fonts.py");
                }
            }
        }

        /* halfway through a move the cube looks worse: every lesson with such a move says so before the child's first go */
        public static void LessonsWithLongMovesSayItLooksWorseOnTheWay()
        {
            var random = new Random(3);
            foreach (var (course, lesson, mess) in new[] { (Course.Three, 3, "3.mess"), (Course.Three, 4, "4.mess"), (Course.Three, 5, "5.mess"), (Course.Three, 6, "6.mess"),
                (Course.Three, 7, "7.mess"), (Course.Two, 3, "7.mess"), (Course.Two, 4, "two.4.mess") })
            {
                var cards = Lessons.Cards(course, lesson, random);
                int said = cards.FindIndex(card => card.Say == mess), together = cards.FindIndex(card => card.Kind == CardKind.Together);
                Check.True(said >= 0 && said < together, $"lesson {lesson} of the {course.Puzzle.Size}x{course.Puzzle.Size} doesn't say it before the first go");
            }
        }

        public static void QuestionsHaveOneRightAnswer()
        {
            var random = new Random(2);
            foreach (var course in Course.All)
            for (int lesson = 0; lesson < course.Count; lesson++)
            {
                var answers = new HashSet<int>();
                for (int number = 0; number < 40; number++)
                {
                    var question = Quiz.Ask(course, lesson, number, random);
                    Check.True(Checker.Check(question.State.Canonical()) == null, "an impossible cube in " + question.Say);
                    if (question.Choices.Length == 0) { Check.True(question.Taps.Any(index => index < 3 * course.Puzzle.Face), "nothing to tap in view"); continue; }
                    Check.True(question.Answer >= 0 && question.Answer < question.Choices.Length, "no answer to " + question.Say);
                    Check.Same(question.Choices.Length, question.Choices.Distinct().Count(), "choices of " + question.Say);
                    answers.Add(question.Answer);
                }
                Check.True(answers.Count != 1, $"lesson {lesson} always has the same answer");
            }
        }

        public static void TheRealCubeOnlyAsksWhatIsLearnt()
        {
            var random = new Random(4);
            foreach (var course in Course.All)
            for (int learnt = 0; learnt <= course.Stages.Length; learnt++)
            {
                var cards = Lessons.Cards(course, course.RealCube, random, learnt);
                Check.Same(learnt >= 2, cards.Any(card => card.Kind == CardKind.Spot), $"questions after {learnt} stages");
                for (int index = 0; index < cards.Count; index++) Check.True(cards[index].Again <= index, "again goes back too far");
                if (learnt < 2) continue;
                var answers = new HashSet<string>();
                for (int number = 0; number < 60; number++)
                {
                    var question = Quiz.Ask(course, course.RealCube, number, random, learnt);
                    Check.Same(Math.Min(3, learnt), question.Choices.Length, "choices");
                    Check.True(question.Choices.All(choice => int.Parse(choice.Substring(choice.LastIndexOf('.') + 1)) <= learnt), "a stage not learnt yet");
                    Check.Same(course.Key("lesson", course.LessonOf(Teacher.Current(question.State))), question.Choices[question.Answer], "answer");
                    answers.Add(question.Choices[question.Answer]);
                }
                Check.Same(learnt, answers.Count, "every stage is asked about");
            }
        }

        /* the child can only see they did it right if it all comes back */
        public static void TurnsOnTheRealCubeComeBack()
        {
            foreach (var course in Course.All)
            {
                var state = course.Puzzle.Solved;
                foreach (var card in Lessons.Cards(course, course.RealCube, new Random(5)).Where(card => card.Kind == CardKind.Do))
                {
                    Check.True(state.Equals(card.State), card.Say + " doesn't start where the last one ended");
                    for (int round = 0; round < card.Times; round++) state = state.After(card.Turns);
                    if (card.Say != "first.turns") Check.True(state.IsSolved, card.Say + " doesn't come back");
                }
            }
        }

        public static void TheWholeCubeTakesThreeDays()
        {
            var progress = new Learning(Course.Three);
            Check.True(progress.WholeCounts(100) && progress.WholeWithUndo, "the first");
            progress.SolvedWhole(100); progress.SolvedWhole(100);
            Check.True(!progress.WholeCounts(100), "two are enough for a day");
            progress.SolvedWhole(100);
            Check.Same(2, progress.solved, "a third that day doesn't count");
            Check.True(progress.WholeCounts(101) && progress.WholeWithUndo, "the next day");
            progress.SolvedWhole(101);
            Check.True(!progress.WholeWithUndo && progress.WholeCounts(101), "the last two have no Undo");
            progress.SolvedWhole(101);
            Check.True(!progress.WholeLearnt && !progress.WholeCounts(101), "not in two days");
            progress.SolvedWhole(105);
            Check.True(progress.WholeLearnt && !progress.WholeCounts(106), "learnt");
        }

        public static void OnlyATimeMadeAloneIsABest()
        {
            var progress = new Learning(Course.Three);
            Check.True(!progress.Timed(90, true) && progress.best == 0, "a go with help is no best");
            Check.True(progress.Timed(90, false), "the first alone is the best");
            Check.True(!progress.Timed(90, false) && !progress.Timed(120, false), "as slow or slower isn't");
            Check.True(!progress.Timed(60, true), "quicker with help isn't either");
            Check.True(progress.Timed(75, false), "quicker alone is");
            Check.Same(75, progress.best, "the best");
        }

        /* Nobody is asked whether they have a cube, so nothing can depend on the answer. Every lesson that teaches a
           stage ends the same for every child: one more go from a cube mixed up all the way, then a word about trying it
           on a real one. The real cube's own lesson is met straight after the first, open to whoever has a cube. */
        public static void EveryChildGetsTheSameLessons()
        {
            var random = new Random(4);
            foreach (var course in Course.All)
            {
                for (int lesson = 0; lesson < course.Total; lesson++)
                {
                    var cards = Lessons.Cards(course, lesson, random);
                    bool stage = lesson >= 1 && lesson < course.Stages.Length;
                    Check.Same(stage ? 1 : 0, cards.Count(card => card.Kind == CardKind.Mixed), $"goes from a mixed-up cube in lesson {lesson}");
                    if (stage) Check.True(cards.Last().Kind == CardKind.Mixed && "card." + cards.Last().Say == course.Key("card.mixed", lesson), $"lesson {lesson} ends with a go from a mixed-up cube");
                    Check.Same(stage ? "lesson.real" : lesson == course.Whole ? course.Key("home.master") : "lesson.done", Lessons.Ending(course, lesson), $"what lesson {lesson} says last");
                }
                Check.True(course.Path.OrderBy(lesson => lesson).SequenceEqual(Enumerable.Range(0, course.Total)), "every lesson is on the path once");
                Check.True(course.Path[0] == 0 && course.Path[1] == course.RealCube, "the real cube's lesson comes straight after the first");
                Check.True(course.Path.Where(lesson => lesson != course.RealCube).SequenceEqual(Enumerable.Range(0, course.Count)), "the lessons are in their order");
            }
        }

        /* A card that says what a move does shows it. The move is made on a cube where it's wanted, the piece it's about
           is lit, and when the turns are over everything done before is whole again, as the card promises. */
        public static void WhatAMoveDoesIsShown()
        {
            for (int seed = 0; seed < 40; seed++)
            {
                var random = new Random(seed);
                for (int lesson = 3; lesson <= 7; lesson++)
                {
                    var mess = Lessons.Cards(Course.Three, lesson, random).Single(card => card.Say == lesson + ".mess");
                    Check.True(mess.Turns.Count >= 4, $"lesson {lesson}'s move isn't shown");
                    var after = mess.State.After(mess.Turns);
                    Check.True(after.IsSolved || (int)Teacher.Current(after) >= lesson - 1, $"lesson {lesson}'s move leaves what was done broken");
                    var halfway = mess.State.After(mess.Turns.Take(mess.Turns.Count / 2).ToList());
                    Check.True((int)Teacher.Current(halfway) < lesson - 1, $"lesson {lesson}'s move never looks broken on the way");
                }
                var cards = Lessons.Cards(Course.Three, 3, random);
                Card Named(string say) => cards.Single(card => card.Say == say);
                /* where a piece lives is told a thing at a time, each card lighting exactly what its line names */
                var home = Named("3.home.1"); var front = home.State.Centre(Side.Front); var right = home.State.Centre(Side.Right);
                var above = home.State.PieceAt(new Place(1, 1, 1)).ToArray();
                Check.True(above.Contains(Colour.White) && above.Contains(front) && above.Contains(right), "the corner shown isn't the one that lives between the middles in sight");
                Check.True(home.Colours.SequenceEqual(new[] { front, right }) && Named("3.home.2").Colours.SequenceEqual(new[] { front, right }), "the colours named aren't the corner's");
                Check.True(home.Glow.Length == 3 && Named("3.home.2").Glow.Length == 5 && Named("3.home.3").Glow.Length == 8, "a card lights more or less than it names");
                Check.True(Named("3.home.2").Glow.Contains((int)Side.Front * 9 + 4) && Named("3.home.3").Glow.Intersect(Puzzle.Three.At(new Place(1, -1, 1))).Count() == 3, "the middles or the home aren't lit");
                var does = Named("3.does");
                Check.Same(4, does.Turns.Count, "turns in one Righty");
                Check.True(does.State.After(does.Turns)[Side.Down, 0, 2] == Colour.White && does.State.After(does.Turns).Find(does.Look).Equals(new Place(1, -1, 1)), "one Righty doesn't take it home");
                var twisted = Named("3.twisted"); var once = twisted.State.After(twisted.Turns.Take(4).ToList()); var twice = twisted.State.After(twisted.Turns.Take(8).ToList());
                Check.Same(12, twisted.Turns.Count, "turns in three Righties");
                Check.True(once.Find(twisted.Look).Y == -1 && once[Side.Down, 0, 2] != Colour.White, "it doesn't go in twisted first");
                Check.True(twice.Find(twisted.Look).Y == 1, "it doesn't come out again");
                Check.True(twisted.State.After(twisted.Turns)[Side.Down, 0, 2] == Colour.White, "the third doesn't put it right");
                Card In(int lesson, string say) => Lessons.Cards(Course.Three, lesson, random).Single(card => card.Say == say);
                var lift = In(1, "1.does"); var lifted = lift.State.After(lift.Turns);
                Check.True(lift.State.Find(lift.Look).Y == 0 && lifted.Find(lift.Look).Y == 1 && Puzzle.Three.At(lifted.Find(lift.Look)).Any(index => index < 9 && lifted[index] == Colour.White), "the white edge isn't carried up to be a petal");
                var drop = In(2, "2.does"); var dropped = drop.State.After(drop.Turns);
                Check.True(drop.State.Find(drop.Look).Y == 1 && dropped.Find(drop.Look).Equals(new Place(0, -1, 1)) && dropped[Side.Front, 2, 1] == dropped.Centre(Side.Front), "the petal doesn't go down on its own side");
                var four = Lessons.Cards(Course.Three, 4, random);
                var edgeHome = four.Single(card => card.Say == "4.home.1"); var edge = edgeHome.State.PieceAt(new Place(0, 1, 1)).ToArray();
                Check.True(edgeHome.Turns.Count == 0 && edge.OrderBy(c => c).SequenceEqual(edgeHome.Colours.OrderBy(c => c)) && !edge.Contains(Colour.Yellow), "the edge isn't shown where its home can be read");
                Check.True(edgeHome.Colours.SequenceEqual(new[] { edgeHome.State.Centre(Side.Front), edgeHome.State.Centre(Side.Right) }), "the edge's home isn't between the two middles in sight");
                Check.True(edgeHome.Glow.Length == 2 && four.Single(card => card.Say == "4.home.3").Glow.Intersect(Puzzle.Three.At(new Place(1, 0, 1))).Count() == 2, "the edge or its home isn't lit");
                var outward = In(4, "4.out"); var inward = In(4, "4.in");
                Check.True(outward.Look.Contains(Colour.White) && outward.State.Find(outward.Look).Y == -1 && outward.State.After(outward.Turns).Find(outward.Look).Y == 1, "the first half doesn't lift the white corner out");
                Check.True(inward.State.Find(inward.Look).Y == 1 && inward.State.After(inward.Turns).Find(inward.Look).Y == 0 && (int)Teacher.Current(inward.State.After(inward.Turns)) >= 3, "the second half doesn't put the edge in and the corner back");
                var dot = In(5, "5.dot"); var bend = In(5, "5.corner"); var line = In(5, "5.mess");
                Check.True(Teacher.Shape(dot.State) == Teacher.YellowShape.Dot && Teacher.Shape(dot.State.After(dot.Turns)) == Teacher.YellowShape.Corner, "a dot doesn't become a corner shape");
                Check.True(Teacher.Shape(bend.State) == Teacher.YellowShape.Corner && Teacher.Shape(bend.State.After(bend.Turns)) == Teacher.YellowShape.Line, "a corner shape doesn't become a line");
                Check.True(Teacher.Shape(line.State) == Teacher.YellowShape.Line && Teacher.Shape(line.State.After(line.Turns)) == Teacher.YellowShape.Cross, "a line doesn't become the cross");
                var sides = In(6, "6.does"); var swapped = sides.State.After(sides.Turns);
                Check.True(sides.State.Find(sides.Look).Equals(new Place(0, 1, 1)) && swapped.Find(sides.Look).Equals(new Place(-1, 1, 0)), "the front edge doesn't go to the left");
                Check.True(swapped.PieceAt(new Place(1, 1, 0)).SequenceEqual(sides.State.PieceAt(new Place(1, 1, 0))) && swapped.PieceAt(new Place(0, 1, -1)).SequenceEqual(sides.State.PieceAt(new Place(0, 1, -1))), "the back and right edges don't stay");
                var placed = In(7, "7.home.1"); var around = new[] { Colour.Yellow, placed.State.Centre(Side.Front), placed.State.Centre(Side.Right) };
                Check.True(placed.Turns.Count == 0 && placed.State.PieceAt(new Place(1, 1, 1)).OrderBy(c => c).SequenceEqual(around.OrderBy(c => c)), "the corner shown isn't one in its place");
                Check.True(placed.Colours.SequenceEqual(around.Skip(1)), "the colours named aren't the corner's");
                var cycle = In(7, "7.does"); var cycled = cycle.State.After(cycle.Turns);
                Check.True(cycle.State.Find(cycle.Look).Equals(new Place(-1, 1, 1)) && cycled.Find(cycle.Look).Y == 1 && !cycled.Find(cycle.Look).Equals(new Place(-1, 1, 1)), "the corner watched doesn't move round the top");
                Check.True(cycled.PieceAt(new Place(1, 1, 1)).OrderBy(c => c).SequenceEqual(cycle.State.PieceAt(new Place(1, 1, 1)).OrderBy(c => c)), "the front right corner doesn't stay");
                var twist = In(8, "8.does"); var down = twist.State.After(twist.Turns.Take(4).ToList()); var up = twist.State.After(twist.Turns);
                Check.True(twist.Turns.Count == 8 && down.Find(twist.Look).Y == -1 && up.Find(twist.Look).Equals(new Place(1, 1, 1)) && up[Side.Up, 2, 2] == Colour.Yellow, "two twists don't take the corner down and back, yellow up");
                var whole = In(8, "8.mess");
                Check.True(whole.State.After(whole.Turns).IsSolved && !Teacher.Done(whole.State.After(whole.Turns.Take(whole.Turns.Count / 2).ToList()), Stage.MiddleEdges), "the last twist isn't shown from broken to solved");
                var petal = Named("3.mess");
                Check.True(petal.Look.Length == 2 && petal.Look.Contains(Colour.White) && petal.State.Find(petal.Look).Y == -1, "the piece lit isn't a petal of the cross");
                Check.True(petal.State.After(petal.Turns.Take(1).ToList()).Find(petal.Look).Y != -1, "Righty's first turn doesn't lift it out");
                Check.True(petal.State.After(petal.Turns).Find(petal.Look).Equals(petal.State.Find(petal.Look)), "it isn't put back");
            }
        }

        /* The 2x2's cards show what they say, as the cube's do: where a white corner lives, told a thing at a time, each
           card lighting what it names; Righty taking a corner down beside the first; a yellow corner in its place over
           the white corner with its colours; and the long moves coming back whole. */
        public static void WhatATwoMoveDoesIsShown()
        {
            var two = Puzzle.Two;
            Place downLeft = new Place(-1, -1, 1), downRight = new Place(1, -1, 1), upRight = new Place(1, 1, 1), front = new Place(0, 0, 1), right = new Place(1, 0, 0);
            Colour Facing(CubeState state, Place place, Place way) => state[two.Index(place, way)];
            for (int seed = 0; seed < 30; seed++)
            {
                var random = new Random(seed);
                Card In(int lesson, string say) => Lessons.Cards(Course.Two, lesson, random).Single(card => card.Say == say);
                var side = Lessons.Cards(Course.Two, 2, random);
                Card Named(string say) => side.Single(card => card.Say == say);
                var first = Named("two.2.home.1"); var colour = Facing(first.State, downLeft, front);
                Check.True(first.State[two.Index(downLeft, new Place(0, -1, 0))] == Colour.White && first.Colours.SequenceEqual(new[] { colour }), "the corner that's in isn't white down, or its front isn't named");
                Check.True(first.Glow.OrderBy(index => index).SequenceEqual(two.At(downLeft).OrderBy(index => index)), "the corner that's in isn't the one lit");
                var other = Named("two.2.home.2"); var lit = other.State.PieceAt(two.PlaceOf(other.Glow[0]));
                Check.True(other.Glow.Length == 3 && lit.Contains(Colour.White) && lit.Contains(colour) && !lit.SetEquals(first.State.PieceAt(downLeft)), "the corner lit isn't the other white one with that colour");
                Check.True(Named("two.2.home.3").Glow.Length == 6 && Named("two.2.home.3").Glow.Intersect(two.At(downRight)).Count() == 3, "its home isn't lit");
                var beside = Named("two.2.does"); var after = beside.State.After(beside.Turns);
                Check.True(beside.Turns.Count >= 4 && after.Find(beside.Look).Equals(downRight) && Facing(after, downRight, front) == Facing(after, downLeft, front), "Righty doesn't take it down beside the first, fronts matching");
                var down = In(1, "3.does"); var downed = down.State.After(down.Turns);
                Check.True(down.Turns.Count == 4 && downed.Find(down.Look).Equals(downRight) && downed[two.Index(downRight, new Place(0, -1, 0))] == Colour.White, "one Righty doesn't take the first corner down, white down");
                var twisted = In(1, "3.twisted");
                Check.True(twisted.Turns.Count == 12 && twisted.State.After(twisted.Turns)[two.Index(downRight, new Place(0, -1, 0))] == Colour.White, "three Righties don't put it right");
                var placed = In(3, "7.home.1"); var around = new[] { Colour.Yellow, Facing(placed.State, downRight, front), Facing(placed.State, downRight, right) };
                Check.True(placed.State.PieceAt(upRight).SetEquals(around) && placed.Colours.SequenceEqual(around.Skip(1)), "the corner shown isn't in its place over the white corner, or its colours aren't named");
                Check.True(In(3, "two.3.home.2").Glow.Length == 6, "the corner and the white one under it aren't both lit");
                var cycle = In(3, "7.does"); var cycled = cycle.State.After(cycle.Turns);
                Check.True(cycled.PieceAt(upRight).SetEquals(cycle.State.PieceAt(upRight)) && !cycled.Find(cycle.Look).Equals(cycle.State.Find(cycle.Look)), "the corners move doesn't keep the front right one and move the others");
                foreach (var (lesson, say, stage) in new[] { (3, "7.mess", Stage.CornerPlaces), (4, "two.4.mess", Stage.CornerTwist) })
                {
                    var mess = In(lesson, say);
                    var whole = mess.State.After(mess.Turns);
                    Check.True(whole.IsSolved || Course.Two.Index(Teacher.Current(whole)) >= Course.Two.Index(stage), say + " leaves what was done broken");
                    Check.True(!Teacher.Done(mess.State.After(mess.Turns.Take(mess.Turns.Count / 2).ToList()), Stage.WhiteSide), say + " never looks broken on the way");
                }
            }
        }

        /* Progress from before there was more than one course, with the cube's ten lessons only and what was bought, is
           kept as the cube's own; the other courses start afresh. */
        public static void OldProgressIsKept()
        {
            var records = Enumerable.Range(0, Course.Three.Count).Select(lesson => new Learning.Record { done = lesson < 4, day = 100 }).ToArray();
            var mended = new Progress { lessons = records, unlocked = true, painted = "YOG", solved = 2, best = 61 }.Mended();
            var cube = mended.Of(Course.Three);
            Check.Same(Course.Three.Total, cube.lessons.Length, "lessons");
            Check.Same(4, cube.DoneCount, "done");
            Check.Same(3, cube.Learnt, "stages learnt");
            Check.True(cube.lessons.All(record => record != null), "every lesson has a record");
            Check.True(cube.unlocked && cube.painted == "YOG" && cube.solved == 2 && cube.best == 61, "what was bought, painted and solved");
            Check.True(mended.lessons.Length == 0 && !mended.unlocked, "kept twice");
            Check.True(mended.Of(Course.Two).DoneCount == 0 && !mended.Of(Course.Two).unlocked && mended.Of(Course.Two).lessons.Length == Course.Two.Total, "the 2x2 starts afresh");
            Check.Same(Course.Three, mended.Course, "the course they're on");
            cube.Finish(Course.Three.RealCube, 100);
            Check.Same(4, cube.DoneCount, "the real cube's isn't one of the ten");
            Check.True(new Learning(Course.Three).Reached(Course.Three.RealCube) && new Learning(Course.Three).Paid(Course.Three.RealCube), "always open");
        }

        public static void LearningAMoveNeverLeavesTheChildStuck()
        {
            foreach (var course in Course.All)
            foreach (int lesson in Enumerable.Range(0, course.Total))
                foreach (var card in Lessons.Cards(course, lesson, new Random(3)))
                {
                    if (card.Kind == CardKind.Learn) Check.True(card.Turns.Count > 0 && card.Times >= 2, "an empty move");
                    if (card.Kind == CardKind.Alone) Check.True(card.Times >= 2, "alone only once");
                }
        }

        /* a finished lesson opens at any part, so that its last go can be had again without all that's before it */
        public static void AFinishedLessonOpensAtAnyPart()
        {
            var random = new Random(6);
            foreach (var course in Course.All)
            for (int lesson = 0; lesson < course.Total; lesson++)
                for (int learnt = 0; learnt <= course.Stages.Length; learnt += course.Stages.Length)
                {
                    var cards = Lessons.Cards(course, lesson, random, learnt);
                    var parts = Lessons.Parts(cards);
                    Check.Same(0, parts[0].Card, $"lesson {lesson} starts at its start");
                    Check.True(parts.Count >= 2 && parts.Count <= 6, $"lesson {lesson} has {parts.Count} parts to choose from");
                    Check.Same(parts.Count, parts.Select(part => part.Name).Distinct().Count(), $"lesson {lesson} has two parts of one name");
                    for (int index = 1; index < parts.Count; index++)
                    {
                        Check.True(parts[index].Card > parts[index - 1].Card, $"lesson {lesson}'s parts are out of order");
                        Check.True(cards[parts[index].Card].Kind != CardKind.Tell, $"lesson {lesson}'s part {parts[index].Name} starts in the middle of what's told");
                    }
                    /* every go the child makes can be gone straight to */
                    foreach (var kind in new[] { CardKind.Together, CardKind.Alone, CardKind.Mixed })
                        for (int index = 0; index < cards.Count; index++)
                            if (cards[index].Kind == kind) Check.True(parts.Any(part => part.Card == index), $"lesson {lesson} can't be opened at {kind}");
                }
            /* opened at its end and closed again isn't practice: the warm-up still comes */
            var progress = new Learning(Course.Three);
            progress.Finish(1, 100);
            progress.Finish(1, 101, false);
            Check.Same(1, progress.Due(101), "looked at, not practised");
            progress.Finish(1, 101);
            Check.Same(-1, progress.Due(101), "practised");
        }

        public static void ProgressOpensTheNextLessonAndAsksForWarmUps()
        {
            var progress = new Learning(Course.Three);
            Check.True(progress.Reached(0) && !progress.Reached(1), "only the first is open");
            Check.Same(-1, progress.Due(100), "nothing to warm up");
            progress.Finish(0, 100); progress.Finish(1, 100);
            Check.True(progress.Reached(2) && !progress.Reached(3), "the next is open");
            Check.Same(-1, progress.Due(100), "not the same day");
            Check.Same(1, progress.Due(101), "the next day");
            progress.WarmedUp(1, true, 101);
            Check.Same(-1, progress.Due(103), "then not for three days");
            Check.Same(1, progress.Due(104), "after three days");
            progress.WarmedUp(1, false, 104);
            Check.Same(1, progress.Due(105), "forgotten, so soon again");
            Check.True(progress.Paid(2) && !progress.Paid(3), "three are free");
            /* about a third of every course is free, the real cube's lesson besides */
            var two = new Learning(Course.Two);
            Check.True(two.Paid(1) && !two.Paid(2) && two.Paid(Course.Two.RealCube), "two of the 2x2's are free");
            two.unlocked = true;
            Check.True(two.Paid(Course.Two.Whole) && !progress.Paid(3), "each course is bought on its own");
        }
    }
}
