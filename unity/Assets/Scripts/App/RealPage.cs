using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* The child's own cube: painted in, checked, then solved turn by turn the short way (Solver): about twenty turns, not
       the hundred and more of the way the lessons teach. It's for making a cube whole again quickly (Maxim, 22 Dec
       2026), and teaches nothing: the lessons do that. */
    public sealed class RealPage : CubePage
    {
        /* where to look from to see each side: top, right, front, bottom, left, back; and the order to paint them in */
        static readonly (float yaw, float pitch)[] views = { (0, 68), (90, 12), (0, 12), (0, -68), (-90, 12), (180, 12) };
        static readonly int[] order = { 2, 1, 5, 4, 0, 3 };

        /* the cube of the course the child is on: a 3x3's middles are painted already, as they never move; a 2x2 has none */
        Course course;
        Puzzle puzzle;
        Colour?[] paint;
        RectTransform palette;
        int colour;

        public override void Build()
        {
            course = Save.Course;
            puzzle = course.Puzzle;
            paint = new Colour?[puzzle.Count];
            BuildCube(Words.Say("home.mycube"), App.Home);
            /* the turns here are made on the child's real cube */
            Cube.Finger = false;
            /* what the short way needs is made ready while the cube is painted */
            var ready = puzzle;
            System.Threading.Tasks.Task.Run(() => Solver.Ready(ready));
            palette = Ui.Node(Root, "palette");
            string saved = Save.Learning.painted;
            for (int index = 0; index < paint.Length; index++)
            {
                int known = saved.Length == paint.Length ? "YOGWRB".IndexOf(saved[index]) : -1;
                paint[index] = puzzle.IsMiddle(index) ? (Colour)(index / puzzle.Face) : known >= 0 ? (Colour?)known : null;
            }
            StartCoroutine(Run(Words.Say(course.Key("paint.hold"))));
        }

        void Keep()
        {
            Save.Learning.painted = new string(paint.Select(one => one == null ? '.' : "YOGWRB"[(int)one]).ToArray());
            Save.Write();
        }

        int Left(int side) => Enumerable.Range(side * puzzle.Face, puzzle.Face).Count(index => paint[index] == null);

        IEnumerator Run(string line)
        {
            Say(line);
            while (true)
            {
                Up = App.Home;
                yield return Painting();
                Up = Repaint;
                yield return Solving(new CubeState(puzzle, paint.Select(one => one.Value).ToArray()));
            }
        }

        /* one step back from solving is the painted cube, as far as it has come */
        void Repaint()
        {
            Settle();
            Cube.Show(Cube.State);
            Title.text = Words.Say("home.mycube");
            StartCoroutine(Run(Words.Say("paint.full")));
        }

        void Palette()
        {
            Ui.Clear(palette);
            palette.Strip(36 + 150 + 24, 128, false, 36);
            for (int index = 0; index < 6; index++)
            {
                int number = index;
                var button = Ui.Button(palette, "", () => { colour = number; Feel.Play(Feel.Kind.Pick); Palette(); }, false, null, 50, 36);
                button.Tint(CubeView.Palette[index], Color.Lerp(CubeView.Palette[index], Color.black, 0.3f), Ui.Ink);
                button.GetComponent<RectTransform>().Pin(0.5f, 0.5f, 140, index == colour ? 132 : 104, (index - 2.5f) * 166);
                if (index == colour)
                {
                    button.Icon = Ui.Picture(button.Face.transform, "chosen", Shapes.Tick, index == 0 || index == 3 ? Ui.Dark : Color.white);
                    button.Icon.rectTransform.Pin(0.5f, 0.5f, 70, 70);
                }
            }
        }

        IEnumerator Painting()
        {
            Cube.Loose = true;
            Cube.Show(puzzle, paint);
            /* room for the palette above the buttons */
            Chips(new List<Turn> { new Turn('U') }, 0);
            HideChips();
            palette.gameObject.SetActive(true);
            Palette();
            int side = order.FirstOrDefault(one => Left(one) > 0);
            if (paint.All(one => one != null)) side = 2;
            Cube.LookFrom(views[side].yaw, views[side].pitch);
            while (true)
            {
                int left = paint.Count(one => one == null);
                var made = Buttons(new Choice(Words.Say("clear")), new Choice(left > 0 ? Words.Say("paint.left", left) : Words.Say("check"), left == 0));
                made[1].Off = left > 0;
                bool some = Enumerable.Range(0, paint.Length).Any(index => !puzzle.IsMiddle(index) && paint[index] != null);
                made[0].Off = !some;
                Tapped = -1;
                while (Pressed < 0 && Tapped < 0) yield return null;
                if (Tapped >= 0)
                {
                    int sticker = Tapped;
                    if (puzzle.IsMiddle(sticker)) { Cube.Shake(); Sound.Play(Sound.Kind.Wrong); continue; }
                    bool was = paint[sticker] == null;
                    paint[sticker] = (Colour)colour;
                    Sound.Play(Sound.Kind.Tap);
                    Cube.Glow(null);
                    Cube.Show(puzzle, paint);
                    Keep();
                    side = sticker / puzzle.Face;
                    /* whatever was said about a mistake is out of date now */
                    if (!was && paint.All(one => one != null)) Say(Words.Say("paint.full"));
                    if (was && Left(side) == 0)
                    {
                        Sound.Play(Sound.Kind.Right);
                        var empty = order.Where(one => Left(one) > 0).ToArray();
                        if (empty.Length == 0) Say(Words.Say("paint.full"));
                        else { Say(Words.Say("paint.sides")); Cube.LookFrom(views[empty[0]].yaw, views[empty[0]].pitch); }
                    }
                    continue;
                }
                if (Pressed == 0)
                {
                    /* Many small taps went into it: it's asked first. "Back" is where the finger still is, so a second
                       tap by mistake wipes nothing; the arrow says the same. */
                    Say(Words.Say("paint.sure"));
                    Up = () => Pressed = 0;
                    yield return Wait(new Choice(Words.Say("back"), true), new Choice(Words.Say("clear")));
                    Up = App.Home;
                    if (Pressed == 0) { Say(left == 0 ? Words.Say("paint.full") : Words.Say(course.Key("paint.hold"))); continue; }
                    for (int index = 0; index < paint.Length; index++) if (!puzzle.IsMiddle(index)) paint[index] = null;
                    Keep();
                    Cube.Glow(null);
                    Cube.Show(puzzle, paint);
                    Cube.LookFrom(views[2].yaw, views[2].pitch);
                    Say(Words.Say(course.Key("paint.hold")));
                    continue;
                }
                var state = new CubeState(puzzle, paint.Select(one => one.Value).ToArray());
                var problem = Checker.Check(state);
                if (problem == null && !state.IsSolved) break;
                if (problem == null) { Say(Words.Say("paint.solved")); Confetti(); continue; }
                Sound.Play(Sound.Kind.Wrong);
                var gaps = problem.Colours.Select(Words.Name).Append(problem.Number).ToArray();
                /* how many of a colour there are is the 2x2's own to say */
                Say(Words.Say(problem.Say == "many" ? course.Key("check.many") : "check." + problem.Say, gaps));
                Cube.Glow(problem.Stickers);
                if (problem.Stickers.Length > 0) { var view = views[problem.Stickers[0] / puzzle.Face]; Cube.LookFrom(view.yaw + 20, view.pitch); }
            }
            palette.gameObject.SetActive(false);
            Cube.Loose = false;
            Cube.Yaw = Mathf.Repeat(Cube.Yaw + 180, 360) - 180;
        }

        /* how many of the way's turns are shown at once, as letters */
        const int Shown = 5;

        IEnumerator Solving(CubeState state)
        {
            Cube.Show(state);
            Cube.Glow(null);
            Chips(null, 0);
            /* the short way is looked for while the line is read: it takes a second or so */
            var finding = System.Threading.Tasks.Task.Run(() => Solver.Solve(state));
            Say(Words.Say("paint.good"));
            yield return Wait(new Choice(Words.Say("start"), true));
            while (!finding.IsCompleted) yield return null;
            var turns = finding.Result;
            for (int at = 0; at < turns.Count;)
            {
                var turn = turns[at];
                Title.text = $"{at + 1} / {turns.Count}";
                Pips(at, turns.Count);
                Say(Words.Say(turn.Quarters == 2 ? "solve.twice" : "solve.turn"));
                int from = at / Shown * Shown;
                Chips(turns.GetRange(from, Mathf.Min(Shown, turns.Count - from)), at - from);
                Cube.Arrow(turn);
                /* the turn before has the sign for that, not the word "back": the arrow at the top leads elsewhere */
                var made = Buttons(new Choice("", false, Shapes.Before), new Choice(Words.Say("solve.differs")), new Choice(Words.Say("solve.did"), true));
                made[0].Off = at == 0;
                /* three keys in a row: its words stay on one line, smaller */
                made[1].Label.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
                if (App.Auto) { yield return null; Pressed = 2; }
                Forgotten();
                while (Pressed < 0) yield return null;
                if (Pressed == 1) { Differs(); yield break; }
                if (Pressed == 0) { at--; yield return Cube.Play(turns[at].Back, Seconds(turns[at])); }
                else { at++; yield return Cube.Play(turn, Seconds(turn)); }
                /* kept as it is now, so it can be gone on with another day */
                for (int index = 0; index < paint.Length; index++) paint[index] = Cube.State[index];
                Keep();
            }
            /* The app can't see a wrong turn, and the short way has no stages to stop at: so at its end it asks. A cube
               that isn't solved costs the squares that differ painted again, and a new short way from there. */
            Title.text = Words.Say("home.mycube");
            Pips(turns.Count, turns.Count);
            Chips(null, 0);
            Cube.Arrow(null);
            Say(Words.Say("solve.end"));
            yield return Wait(new Choice(Words.Say("solve.differs")), new Choice(Words.Say("yes"), true));
            if (Pressed == 0) { Differs(); yield break; }
            Up = App.Home;
            Say(Words.Say("solve.finished"));
            Confetti(true);
            yield return Wait(new Choice(Words.Say("close"), true));
            App.Home();
        }

        /* a half turn takes a little longer to watch */
        static float Seconds(Turn turn) => turn.Quarters == 2 ? 0.42f : 0.28f;

        /* The real cube no longer looks like this one: a turn went wrong somewhere. Nothing is lost: the cube here is
           what it should be by now, so only the squares that differ need painting, and the way goes on from there. */
        void Differs()
        {
            Title.text = Words.Say("home.mycube");
            Pips(0, 0);
            Chips(null, 0);
            Cube.Look(null); Cube.Arrow(null);
            Say(Words.Say(course.Key("paint.again")));
        }

        /* swipes do nothing while the real cube is the one being turned */
        void Forgotten() { Made = null; }
        void HideChips()
        {
            var chips = Root.Find("chips");
            Ui.Clear(chips);
        }
    }
}
