using System;
using TMPro;
using Cubewise.Cube;
using UnityEngine;
using UnityEngine.UI;

namespace Cubewise
{
    /* How the app looks and feels, for the child to choose: nothing here costs anything or leads anywhere, so it needs no
       grown-up. The cube on top shows each choice as it's made. What's chosen is the key in ink, never pink: pink is for
       what to do. */
    public sealed class LookPage : Page
    {
        CubeView cube;
        RectTransform body;

        public override void Build()
        {
            TopBar(Words.Say("look.title"), App.Home);
            cube = CubeView.Add(Root);
            ((RectTransform)cube.transform).Pin(0.5f, 1, 900, 400, 0, -124);
            cube.Spinning = true;
            cube.View = 25.5f;
            /* the cube they're learning */
            cube.Show(Save.Course.Puzzle.Solved);
            cube.GetComponent<RawImage>().raycastTarget = false;
            body = Ui.Node(Root, "body");
            Rows();
        }

        void Rows()
        {
            Ui.Clear(body);
            var progress = Save.Progress;
            float down = 520;
            string[] Named(string name, int count) { var names = new string[count]; for (int index = 0; index < count; index++) names[index] = Words.Say(name + "." + index); return names; }
            down = Row(down, Words.Say("look.cube"), Named("look.cube", 3), progress.look, pick => { progress.look = pick; Chosen(false); });
            down = Row(down, Words.Say("settings.shapes"), new[] { Words.Say("off"), Words.Say("on") }, progress.shapes ? 1 : 0, pick => { progress.shapes = pick == 1; Chosen(false); });
            down = Row(down, Words.Say("look.theme"), Named("look.theme", 3), progress.theme, pick => { progress.theme = pick; Chosen(true); });
            down = Row(down, Words.Say("look.sky"), new[] { "", "", "" }, progress.sky, pick => { progress.sky = pick; Chosen(true); },
                new[] { Ui.Hex("8fded3"), Ui.Hex("b9b0f5"), Ui.Hex("ffbf94") });
            down = Row(down, Words.Say("look.turns"), Named("look.turns", 2), progress.gentle ? 1 : 0, pick => { progress.gentle = pick == 1; Chosen(false); });
            down = Row(down, Words.Say("look.aloud"), new[] { Words.Say("off"), Words.Say("on") }, progress.aloud ? 1 : 0, pick =>
            {
                progress.aloud = pick == 1;
                Chosen(false);
                /* so it's heard at once what that means */
                if (progress.aloud) Speak.Say(Words.Say("look.aloud.hear")); else Speak.Stop();
            });
            Row(down, Words.Say("look.hand"), Named("look.hand", 2), progress.left ? 1 : 0, pick => { progress.left = pick == 1; Chosen(false); });
        }

        /* kept, and shown at once: new colours need the whole page made again, the rest only the cube and the keys */
        void Chosen(bool colours)
        {
            Save.Write();
            if (colours) { App.Dress(); return; }
            cube.Dress();
            Rows();
        }

        /* a name, and under it the choices side by side */
        float Row(float down, string name, string[] choices, int chosen, Action<int> pick, Color[] paints = null)
        {
            const float under = 50, tall = 102;
            var title = Ui.Label(body, name, 36, true, TextAlignmentOptions.Left, Ui.Faint);
            title.rectTransform.Strip(down, 48, true, 64);
            for (int index = 0; index < choices.Length; index++)
            {
                int number = index;
                var button = Ui.Button(body, choices[index], () => { Feel.Play(Feel.Kind.Pick); if (number != chosen) pick(number); }, false, null, 42);
                var rect = button.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(index / (float)choices.Length, 1); rect.anchorMax = new Vector2((index + 1f) / choices.Length, 1);
                rect.pivot = new Vector2(0.5f, 1);
                rect.offsetMin = new Vector2(index == 0 ? 48 : 9, -down - under - tall); rect.offsetMax = new Vector2(index == choices.Length - 1 ? -48 : -9, -down - under);
                if (paints != null)
                {
                    button.Tint(paints[index], Color.Lerp(paints[index], Color.black, 0.28f), Ui.Dark);
                    if (index == chosen) Ui.Picture(button.Face.transform, "chosen", Shapes.Tick, Ui.Dark).rectTransform.Pin(0.5f, 0.5f, 58, 58);
                }
                else if (index == chosen) button.Tint(Ui.Ink, Color.Lerp(Ui.Ink, Color.black, 0.4f), Ui.Card);
            }
            return down + under + tall + 22;
        }
    }
}
