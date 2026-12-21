using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* The child's own cube: painted in, checked, then solved turn by turn with the same steps the lessons teach. */
    public sealed class RealPage : CubePage
    {
        /* where to look from to see each side: top, right, front, bottom, left, back; and the order to paint them in */
        static readonly (float yaw, float pitch)[] views = { (0, 68), (90, 12), (0, 12), (0, -68), (-90, 12), (180, 12) };
        static readonly int[] order = { 2, 1, 5, 4, 0, 3 };

        readonly Colour?[] paint = new Colour?[CubeState.Count];
        RectTransform palette;
        int colour;

        public override void Build()
        {
            BuildCube(Words.Say("home.mycube"), App.Home);
            /* the turns here are made on the child's real cube */
            Cube.Finger = false;
            palette = Ui.Node(Root, "palette");
            string saved = Save.Progress.painted;
            for (int index = 0; index < paint.Length; index++)
            {
                int known = saved.Length == paint.Length ? "YOGWRB".IndexOf(saved[index]) : -1;
                paint[index] = index % 9 == 4 ? (Colour)(index / 9) : known >= 0 ? (Colour?)known : null;
            }
            StartCoroutine(Run());
        }

        void Keep()
        {
            Save.Progress.painted = new string(paint.Select(one => one == null ? '.' : "YOGWRB"[(int)one]).ToArray());
            Save.Write();
        }

        int Left(int side) => Enumerable.Range(side * 9, 9).Count(index => paint[index] == null);

        IEnumerator Run()
        {
            Say(Words.Say("paint.hold"));
            while (true)
            {
                yield return Painting();
                yield return Solving(new CubeState(paint.Select(one => one.Value).ToArray()));
            }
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
            Cube.Show(paint);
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
                Tapped = -1;
                while (Pressed < 0 && Tapped < 0) yield return null;
                if (Tapped >= 0)
                {
                    int sticker = Tapped;
                    if (sticker % 9 == 4) { Cube.Shake(); Sound.Play(Sound.Kind.Wrong); continue; }
                    bool was = paint[sticker] == null;
                    paint[sticker] = (Colour)colour;
                    Sound.Play(Sound.Kind.Tap);
                    Cube.Glow(null);
                    Cube.Show(paint);
                    Keep();
                    side = sticker / 9;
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
                    for (int index = 0; index < paint.Length; index++) if (index % 9 != 4) paint[index] = null;
                    Keep();
                    Cube.Glow(null);
                    Cube.Show(paint);
                    Cube.LookFrom(views[2].yaw, views[2].pitch);
                    Say(Words.Say("paint.hold"));
                    continue;
                }
                var state = new CubeState(paint.Select(one => one.Value).ToArray());
                var problem = Checker.Check(state);
                if (problem == null && !state.IsSolved) break;
                if (problem == null) { Say(Words.Say("paint.solved")); Confetti(); continue; }
                Sound.Play(Sound.Kind.Wrong);
                var gaps = problem.Colours.Select(Words.Name).Append(problem.Number).ToArray();
                Say(Words.Say("check." + problem.Say, gaps));
                Cube.Glow(problem.Stickers);
                if (problem.Stickers.Length > 0) { var view = views[problem.Stickers[0] / 9]; Cube.LookFrom(view.yaw + 20, view.pitch); }
            }
            palette.gameObject.SetActive(false);
            Cube.Loose = false;
            Cube.Yaw = Mathf.Repeat(Cube.Yaw + 180, 360) - 180;
        }

        IEnumerator Solving(CubeState state)
        {
            Cube.Show(state);
            Cube.Glow(null);
            Chips(null, 0);
            Say(Words.Say("paint.good"));
            yield return Wait(new Choice(Words.Say("start"), true));
            var steps = Teacher.Solve(state);
            var turns = steps.SelectMany(step => step.Turns.Select((turn, done) => (step, turn, done))).ToList();
            int at = 0, sure = 0;
            while (at < turns.Count)
            {
                var (step, turn, done) = turns[at];
                /* A stage is done: the moment to hold the real cube beside this one. The app can't see a wrong turn, and
                   one caught here costs a few squares painted again, not a cube that never comes out. */
                if (at > sure && step.Stage != turns[at - 1].step.Stage)
                {
                    sure = at;
                    Pips((int)step.Stage, 8);
                    Cube.Look(null); Cube.Arrow(null);
                    Chips(null, 0);
                    Say(Words.Say("solve.same", Words.Say("lesson." + ((int)turns[at - 1].step.Stage + 1))));
                    yield return Wait(new Choice(Words.Say("solve.differs")), new Choice(Words.Say("yes"), true));
                    if (Pressed == 0) { Differs(); yield break; }
                }
                Title.text = Words.Say("lesson." + ((int)step.Stage + 1));
                Pips((int)step.Stage, 8);
                Say(Words.Of(step));
                Cube.Look(step.Look);
                Chips(step.Turns, done);
                Cube.Arrow(turn);
                var made = Buttons(new Choice(Words.Say("back")), new Choice(Words.Say("solve.differs")), new Choice(Words.Say("solve.did"), true));
                made[0].Off = at == 0;
                /* three keys in a row: its words stay on one line, smaller */
                made[1].Label.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
                if (App.Auto) { yield return null; Pressed = 2; }
                Forgotten();
                while (Pressed < 0) yield return null;
                if (Pressed == 1) { Differs(); yield break; }
                if (Pressed == 0) { at--; yield return Cube.Play(turns[at].turn.Back); }
                else { at++; yield return Cube.Play(turn); }
                /* kept as held at first, so it can be gone on with another day */
                var now = Cube.State.Canonical();
                for (int index = 0; index < paint.Length; index++) paint[index] = now[index];
                Keep();
            }
            Pips(8, 8);
            Chips(null, 0);
            Cube.Look(null);
            Say(Words.Say("solve.finished"));
            Confetti(true);
            yield return Wait(new Choice(Words.Say("close"), true));
            App.Home();
        }

        /* The real cube no longer looks like this one: a turn went wrong somewhere. Nothing is lost: the cube here is
           what it should be by now, so only the squares that differ need painting, and the way goes on from there. */
        void Differs()
        {
            Title.text = Words.Say("home.mycube");
            Pips(0, 0);
            Chips(null, 0);
            Cube.Look(null); Cube.Arrow(null);
            Say(Words.Say("paint.again"));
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
