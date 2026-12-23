using System.Collections;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* A cube to play with, mixed or not, and the coach if it's asked. For a child who has finished the lessons it can be
       against the clock: the clock starts with their first turn, so there's time to look first, and only a time made with
       no help can be their best. */
    public sealed class PlayPage : CubePage
    {
        public bool Timed;
        /* opened from the certificate */
        public bool Proud;
        /* when the clock started, or under 0 while it waits for the first turn */
        float began = -1;
        bool running;

        public override void Build()
        {
            BuildCube(Words.Say(Timed ? "time.title" : "home.play"), Timed || Proud ? App.Done : App.Home);
            Cube.Asked += _ => { if (running && began < 0) began = Time.realtimeSinceStartup; };
            StartCoroutine(Run());
        }

        public static string Clock(int seconds) => $"{seconds / 60}:{seconds % 60:00}";

        void Update()
        {
            if (running) Title.text = Clock(began < 0 ? 0 : (int)(Time.realtimeSinceStartup - began));
        }

        IEnumerator Run()
        {
            var random = new System.Random();
            var course = Save.Course;
            var progress = Save.Learning;
            while (true)
            {
                Cube.Show(course.Puzzle.Solved);
                Forget();
                if (Timed)
                {
                    Title.text = Words.Say("time.title");
                    Say(progress.best > 0 ? Words.Say("time.ready.best", Clock(progress.best)) : Words.Say("time.ready"));
                    yield return Wait(new Choice(Words.Say("mix"), true));
                }
                else
                {
                    Say(Words.Say("play.free"));
                    Buttons(new Choice(Words.Say("mix"), true));
                    while (Pressed < 0)
                    {
                        yield return WaitTurn(() => new Turn('R'));
                        if (Made.HasValue) yield return Cube.Play(Made.Value);
                    }
                }
                Buttons();
                var state = Cube.State;
                foreach (var letter in "RUFLDBRUFLDB")
                {
                    var turn = new Turn(letter, random.Next(2) * 2 + 1);
                    state = state.After(turn);
                    yield return Cube.Play(turn, 0.09f);
                }
                state = course.Puzzle.Mixed(random);
                began = -1; running = Timed;
                yield return Go(new Coach(state, null), false, Words.Say(Timed ? "time.go" : course.Key("alone.goal", course.Whole)));
                running = false;
                if (Timed)
                {
                    int seconds = Mathf.Max(1, Mathf.RoundToInt(Time.realtimeSinceStartup - began));
                    Title.text = Clock(seconds);
                    bool best = progress.Timed(seconds, Helped);
                    if (best) Save.Write();
                    Say(Helped ? Words.Say("time.helped", Clock(seconds)) : best ? Words.Say("time.best", Clock(seconds)) : Words.Say("time.done", Clock(seconds), Clock(progress.best)));
                }
                else Say(Helped ? Words.Say("together.done") : Words.Say(course.Key("home.master")));
                Confetti(!Helped);
                yield return Wait(new Choice(Words.Say("play.again"), true));
            }
        }
    }
}
