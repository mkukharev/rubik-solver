using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* One lesson, card by card, or a warm-up: one go alone at a lesson finished before. A lesson finished before opens at
       whichever of its parts is wanted. */
    public sealed class LessonPage : CubePage
    {
        public int Lesson;
        public bool WarmUp;
        readonly System.Random random = new System.Random();
        Course course;
        Learning.Record record;
        List<Card> cards;
        /* back to the card before */
        Pressable earlier;

        public override void Build()
        {
            course = Save.Course;
            record = Save.Learning.lessons[Lesson];
            BuildCube(Words.Say(course.Key("lesson", Lesson)), App.Home);
            Cube.Show(course.Puzzle.Solved);
            if (WarmUp) { StartCoroutine(Warming()); return; }
            cards = Lessons.Cards(course, Lesson, random, Save.Learning.Learnt);
            if (record.card >= cards.Count) record.card = 0;
            earlier = Ui.Round(Root, Shapes.Before, Earlier);
            earlier.Off = true;
            earlier.GetComponent<RectTransform>().Pin(1, 1, 124, 124, -40, -18);
            StartCoroutine(record.done && !App.Auto ? Choose() : Run());
        }

        /* A lesson finished before asks where to start: whoever comes back for its last go alone doesn't have to do
           everything before it again. No key is pink: none of them is the one to press. */
        IEnumerator Choose()
        {
            record.card = record.won = 0;
            var parts = Lessons.Parts(cards);
            Say(Words.Say("lesson.parts"));
            Buttons(2, parts.Select(part => new Choice(Words.Say("part." + part.Name))).ToArray());
            if (App.Presses > 0) { App.Presses--; yield return new WaitForSeconds(0.8f); Pressed = 0; }
            while (Pressed < 0) yield return null;
            record.card = parts[Pressed].Card;
            Save.Write();
            /* one step back from any of the parts is this choice again */
            Up = Rechoose;
            yield return Run();
        }

        void Rechoose()
        {
            Settle();
            goBack = 0; practised = false;
            earlier.Off = true;
            Level();
            Cube.Finger = true;
            Cube.Show(course.Puzzle.Solved);
            Title.text = Words.Say(course.Key("lesson", Lesson));
            Up = App.Home;
            StartCoroutine(Choose());
        }

        /* back to the card before, to hear it again */
        void Earlier()
        {
            if (record.card == 0) return;
            record.card--; record.won = 0;
            Save.Write();
            Settle();
            Cube.Show(course.Puzzle.Solved);
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            while (record.card < cards.Count)
            {
                var card = cards[record.card];
                Pips(record.card, cards.Count);
                earlier.Off = record.card == 0;
                Cube.Arrow(null); Cube.Glow(null); Cube.FromLeft = false; Cube.Finger = true;
                Level();
                Title.text = Words.Say(course.Key("lesson", Lesson));
                Chips(null, 0);
                practised |= card.Kind == CardKind.Alone;
                if (App.Auto) Debug.Log($"[Cubewise] lesson {Lesson} card {record.card} {card.Kind} {card.Say}");
                switch (card.Kind)
                {
                    case CardKind.Tell: yield return Tell(card); break;
                    case CardKind.Watch: yield return Watch(card); break;
                    case CardKind.Learn: yield return Learn(card); break;
                    case CardKind.Spot: yield return Spot(card); break;
                    case CardKind.Together: yield return Together(card); break;
                    case CardKind.Mixed: yield return Mixed(card); break;
                    case CardKind.Do: yield return Do(card); break;
                    case CardKind.Alone when Lesson == course.Whole && !record.done: yield return AloneWhole(card); break;
                    default: yield return Alone(card); break;
                }
                if (goBack > 0) { record.card -= goBack; goBack = 0; } else record.card++;
                record.won = 0;
                Save.Write();
            }
            earlier.Off = true;
            Save.Learning.Finish(Lesson, Save.Today, practised);
            Save.Write();
            Pips(cards.Count, cards.Count);
            Cube.Glow(null);
            Cube.Show(course.Puzzle.Solved);
            Say(Words.Say(Lessons.Ending(course, Lesson)));
            Confetti(true);
            bool more = Lesson + 1 < course.Count;
            if (App.Auto) { Debug.Log($"[Cubewise] lesson {Lesson} finished"); if (more || Lesson == course.Whole) App.Lesson(Lesson + 1); else App.Home(); yield break; }
            yield return Wait(more ? new[] { new Choice(Words.Say("close")), new Choice(Words.Say("next"), true) } : new[] { new Choice(Words.Say("close"), true) });
            /* the whole cube learnt: there's a certificate for that, and what to do next */
            if (Lesson == course.Whole) App.Done();
            else if (Pressed == 0) App.Home();
            else if (Save.Learning.Paid(Lesson + 1)) App.Lesson(Lesson + 1);
            else App.Grown(true);
        }

        /* whether a go alone was part of this time through: a lesson opened at its end hasn't been practised */
        bool practised;

        Choice Next => new Choice(Words.Say("next"), true);

        IEnumerator Tell(Card card)
        {
            Cube.Show(card.State);
            if (card.Look != null) Cube.Look(card.Look); else Cube.Glow(card.Glow);
            Say(Words.Say("card." + card.Say, card.Colours.Select(Words.Name).ToArray()));
            var demo = card.Tip ? StartCoroutine(Tip()) : card.Turns.Count > 0 ? StartCoroutine(Demo(card)) : null;
            if (card.Again > 0)
            {
                yield return Wait(new Choice(Words.Say("again.try")), Next);
                if (Pressed == 0) goBack = card.Again;
            }
            else yield return Wait(Next);
            if (demo != null) StopCoroutine(demo);
            Level();
        }

        /* how many cards to go back instead of on */
        int goBack;

        /* looks at the cube from below and from behind, and back each time */
        IEnumerator Tip()
        {
            Cube.Loose = true;
            while (true)
                foreach (var (yaw, pitch) in new[] { (32f, -42f), (32f, 28f), (212f, 28f), (32f, 28f) })
                {
                    Cube.LookFrom(yaw, pitch);
                    yield return new WaitForSeconds(1.8f);
                }
        }

        void Level()
        {
            if (!Cube.Loose) return;
            Cube.Loose = false;
            Cube.Yaw = Mathf.Repeat(Cube.Yaw + 180, 360) - 180;
        }

        /* One more go, from a cube that's mixed up all the way, which a lesson's own goes never are. It's offered to every
           child the same: nobody is asked whether they have a cube of their own. */
        IEnumerator Mixed(Card card)
        {
            var mixed = course.Puzzle.Mixed(random);
            Cube.Glow(null);
            Cube.Show(mixed);
            Say(Words.Say("card." + card.Say));
            yield return Wait(new Choice(Words.Say("next")), new Choice(Words.Say("mixed.go"), true));
            if (Pressed == 0) yield break;
            yield return Go(new Coach(mixed, null, course.StageOf(Lesson)), false, Words.Say(course.Key("alone.goal", Lesson)));
            Say(Helped ? Words.Say("mixed.helped") : Words.Say("mixed.won"));
            Confetti();
            yield return Wait(Next);
        }

        IEnumerator Do(Card card)
        {
            /* these turns are made on a real cube: the arrow shows the side, not a finger on the screen */
            Cube.Finger = false;
            Cube.Show(card.State);
            Say(Words.Say("card." + card.Say));
            var did = new Choice(Words.Say("solve.did"), true);
            if (card.Times == 1)
            {
                for (int done = 0; done < card.Turns.Count; done++)
                {
                    Chips(card.Turns, done);
                    Cube.Arrow(card.Turns[done]);
                    yield return Wait(did);
                    yield return Cube.Play(card.Turns[done]);
                }
                yield break;
            }
            yield return Wait(new Choice(Words.Say("start"), true));
            for (int round = 0; round < card.Times; round++)
            {
                Title.text = $"{round + 1} / {card.Times}";
                Buttons();
                for (int done = 0; done < card.Turns.Count; done++)
                {
                    Chips(card.Turns, done);
                    Cube.Arrow(card.Turns[done]);
                    yield return Pause(0.5f);
                    yield return Cube.Play(card.Turns[done], 0.45f);
                }
                Chips(card.Turns, card.Turns.Count);
                yield return Wait(did);
            }
        }

        /* The card's turns, slowly, then a look at what they did, then the same again from the start: so what a move does
           to one piece can be watched as often as it takes. */
        IEnumerator Demo(Card card)
        {
            while (true)
            {
                foreach (var turn in card.Turns)
                {
                    yield return new WaitForSeconds(0.5f);
                    yield return Cube.Play(turn, 0.6f);
                }
                yield return new WaitForSeconds(1.6f);
                Cube.Show(card.State);
                yield return new WaitForSeconds(0.6f);
            }
        }

        IEnumerator Watch(Card card)
        {
            var stage = course.StageOf(Lesson).Value;
            Cube.Show(card.State);
            Say(Words.Say("card." + card.Say));
            yield return Wait(Next);
            /* the way with the most to see, but not a long one */
            var options = Teacher.Options(card.State, stage);
            var steps = options.OrderByDescending(option => option.Sum(step => step.Turns.Count) <= 18 ? option.Count : 0).First();
            foreach (var step in steps)
            {
                var from = Cube.State;
                do
                {
                    Cube.Show(from);
                    Cube.Look(step.Look);
                    Say(Words.Of(step));
                    Buttons();
                    for (int done = 0; done < step.Turns.Count; done++)
                    {
                        Chips(step.Turns, done);
                        Cube.Arrow(step.Turns[done]);
                        yield return Pause(done == 0 ? 1.5f : 0.45f);
                        yield return Cube.Play(step.Turns[done], 0.5f);
                    }
                    Chips(step.Turns, step.Turns.Count);
                    yield return Wait(new Choice(Words.Say("again")), Next);
                } while (Pressed == 0);
            }
        }

        /* A move by heart. First arrows on the cube, then only its letters, then nothing; a wrong turn doesn't go, and after
           two the right one is shown, but then the round is done again. */
        IEnumerator Learn(Card card)
        {
            Cube.FromLeft = card.Turns.All(turn => turn.Letter != 'R') && card.Turns.Any(turn => turn.Letter == 'L');
            Cube.Show(card.State);
            Say(Words.Say("card." + card.Say));
            Chips(card.Turns, -1);
            yield return Wait(new Choice(Words.Say("start"), true));
            for (int round = 0; round < card.Times;)
            {
                bool arrows = round == 0, letters = round < 2, shown = false;
                string line = Words.Say(arrows ? "learn.show" : letters ? "learn.letters" : "learn.heart");
                Cube.Show(card.State);
                Say(line);
                Buttons();
                Forget();
                for (int done = 0; done < card.Turns.Count; done++)
                {
                    var wanted = card.Turns[done];
                    for (int wrong = 0; ; wrong++)
                    {
                        bool show = arrows || wrong >= 2;
                        if (wrong >= 2) shown = true;
                        Chips(card.Turns, done, letters ? int.MaxValue : wrong >= 2 ? done + 1 : done, arrows);
                        Cube.Arrow(show ? wanted : (Turn?)null);
                        yield return WaitTurn(() => wanted);
                        if (Made.HasValue && Made.Value.Equals(wanted)) break;
                        Cube.Shake();
                        Sound.Play(Sound.Kind.Wrong);
                        Say(Words.Say(show ? "learn.follow" : "learn.oops"));
                    }
                    Say(line);
                    yield return Cube.Play(wanted, 0.22f);
                }
                Chips(card.Turns, card.Turns.Count);
                if (shown && !arrows) { yield return Pause(0.6f); continue; }
                Sound.Play(Sound.Kind.Right);
                round++;
                yield return Pause(0.7f);
            }
            if (card.Times > 2) Say(Words.Say("learn.good"));
            Cube.FromLeft = false;
            yield return Wait(Next);
        }

        IEnumerator Spot(Card card)
        {
            for (int right = 0, number = 0; right < card.Times; number++)
            {
                var question = Quiz.Ask(course, Lesson, number, random, Save.Learning.Learnt);
                var colours = question.Colours.Select(Words.Name).ToArray();
                Cube.Show(question.State);
                Cube.Glow(question.This, false);
                Say(Words.Say("ask." + question.Say, colours));
                bool good;
                if (question.Choices.Length > 0)
                {
                    Buttons(question.Choices.Length > 2, question.Choices.Select(choice => new Choice(Words.Say(choice))).ToArray());
                    if (App.Auto) { yield return null; Pressed = question.Answer; }
                    while (Pressed < 0) yield return null;
                    good = Pressed == question.Answer;
                }
                else
                {
                    Buttons();
                    Forget();
                    if (App.Auto) { yield return null; Tapped = question.Taps.First(); }
                    while (Tapped < 0) yield return null;
                    good = question.Taps.Contains(Tapped);
                }
                if (good) right++;
                Sound.Play(good ? Sound.Kind.Right : Sound.Kind.Wrong);
                Cube.Glow(question.Glow);
                string colour = ColorUtility.ToHtmlStringRGB(good ? Ui.GoodInk : Ui.PinkInk);
                Say($"<color=#{colour}><b>{Words.Say(good ? "quiz.right" : "quiz.wrong")}</b></color> {Words.Say("why." + question.Why, colours)}");
                Title.text = $"{right} / {card.Times}";
                yield return Wait(Next);
            }
            Title.text = Words.Say(course.Key("lesson", Lesson));
        }

        IEnumerator Together(Card card)
        {
            Cube.Show(Lessons.Start(course, Lesson, 0, random));
            Say(Words.Say("card." + card.Say));
            yield return Wait(new Choice(Words.Say("start"), true));
            yield return Go(new Coach(Cube.State, course.StageOf(Lesson)), true, Words.Say("card." + card.Say));
            Say(Words.Say("together.done"));
            Confetti();
            yield return Wait(Next);
        }

        IEnumerator Alone(Card card)
        {
            Cube.Show(Lessons.Start(course, Lesson, 0, random));
            Say(Words.Say("card." + card.Say));
            yield return Wait(new Choice(Words.Say("start"), true));
            /* the whole cube, done before, is only done once more */
            int times = Lesson == course.Whole ? 1 : card.Times;
            while (record.won < times)
            {
                var start = Lessons.Start(course, Lesson, record.won, random);
                yield return Go(new Coach(start, course.StageOf(Lesson)), false, Words.Say(course.Key("alone.goal", Lesson)));
                if (!Helped) { record.won++; Save.Write(); Confetti(); } else Sound.Play(Sound.Kind.Right);
                Say(Helped ? Words.Say("alone.helped") : Words.Say("alone.won", record.won, times));
                yield return Wait(Next);
            }
        }

        /* the whole cube for the first time: see Learning.WholeGoes */
        IEnumerator AloneWhole(Card card)
        {
            var progress = Save.Learning;
            string goal = Words.Say(course.Key("alone.goal", Lesson));
            while (!progress.WholeLearnt)
            {
                var start = course.Puzzle.Mixed(random);
                Cube.Show(start);
                bool counts = progress.WholeCounts(Save.Today), undo = !counts || progress.WholeWithUndo;
                if (counts)
                {
                    Say(undo ? Words.Say("card." + card.Say) : Words.Say("whole.noundo"));
                    yield return Wait(new Choice(Words.Say("start"), true));
                }
                else
                {
                    Say(Words.Say("whole.tomorrow", progress.solved, card.Times));
                    yield return Wait(new Choice(Words.Say("whole.fun")), new Choice(Words.Say("whole.bye"), true));
                    if (App.Auto) { Debug.Log($"[Cubewise] {progress.solved} solved, on to the next day"); Save.SkipDay(); continue; }
                    if (Pressed == 1) { App.Home(); yield break; }
                }
                yield return Go(new Coach(start, null), false, goal, undo);
                Sound.Play(Sound.Kind.Right);
                if (!counts) Say(Words.Say("whole.fundone"));
                else if (Helped) Say(Words.Say("alone.helped"));
                else
                {
                    progress.SolvedWhole(Save.Today);
                    Save.Write();
                    Say(Words.Say("alone.won", progress.solved, card.Times));
                }
                if (!Helped) Confetti();
                yield return Wait(Next);
            }
        }

        IEnumerator Warming()
        {
            yield return Go(new Coach(Lessons.Start(course, Lesson, 1, random), course.StageOf(Lesson)), false, Words.Say(course.Key("alone.goal", Lesson)));
            Save.Learning.WarmedUp(Lesson, !Helped, Save.Today);
            Save.Write();
            Say(Words.Say(Helped ? "warmup.helped" : "warmup.done"));
            Confetti();
            yield return Wait(new Choice(Words.Say("close"), true));
            App.Home();
        }
    }
}
