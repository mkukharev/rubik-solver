using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cubewise.Cube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Cubewise
{
    /* A page with a cube in the middle: what's said above it, the move's turns and the buttons below. Pages that follow it
       are written as one long conversation: say something, wait for a turn, a tap or a button, go on. */
    public abstract class CubePage : Page
    {
        protected CubeView Cube;
        protected TextMeshProUGUI Title;
        readonly Queue<Turn> turns = new Queue<Turn>();
        protected int Pressed = -1, Tapped = -1;
        TextMeshProUGUI says;
        RectTransform chips, buttons, pips, card;
        bool chipsShown;
        /* how tall the card is: more when a line is long, as lines in other languages are */
        float cardTall = 250;

        protected void BuildCube(string title, Action back)
        {
            Cube = CubeView.Add(Root);
            Cube.Ground = true;
            Title = TopBar(title, back);
            pips = Ui.Node(Root, "pips").Strip(146, 24);
            card = Ui.Sheet(Root, "card", 60).Strip(196, 250);
            says = Ui.Label(card, "", 50);
            says.rectTransform.Fill(48, 22, 48, 22);
            says.enableAutoSizing = true; says.fontSizeMin = 34; says.fontSizeMax = 50 * Ui.TextSize;
            /* the app's font has room to spare between lines; the phone's letters for Chinese, Japanese and Korean have none */
            says.lineSpacing = Alphabet.EastAsian(Words.Language) ? 14 : -8;
            /* a loudspeaker on the card's corner reads the line out, for whoever reads slowly */
            Ui.Round(card, Shapes.Speaker, () => Speak.Say(says.text), 92).GetComponent<RectTransform>().Pin(1, 0, 88, 88, 20, -50);
            chips = Ui.Node(Root, "chips");
            buttons = Ui.Node(Root, "buttons");
            Cube.Asked += turn => turns.Enqueue(turn);
            Cube.Tapped += sticker => Tapped = sticker;
            Cube.Stuck += () => { Sound.Play(Sound.Kind.Wrong); Say(Words.Say("middle.row")); };
            Buttons();
            Arrange(0);
        }

        protected override void Settle()
        {
            base.Settle();
            card.localScale = Vector3.one;
            shownButtons = "";
            Forget();
            Pips(0, 0);
            Chips(null, 0);
            Cube.Arrow(null); Cube.Glow(null); Cube.FromLeft = false;
        }

        /* new words come with a nudge, so they're noticed */
        protected void Say(string text)
        {
            if (says.text == text) return;
            /* a line too long to be read easily in the card as it is gets a taller card, and the cube a little less room */
            says.enableAutoSizing = false;
            says.fontSize = 42 * Ui.TextSize;
            float tall = Mathf.Clamp(Mathf.Ceil(says.GetPreferredValues(text, 1080 - 96 - 96, 0).y) + 48, 250, 400);
            says.enableAutoSizing = true;
            if (tall != cardTall) { cardTall = tall; Arrange(buttons.sizeDelta.y); }
            says.text = text;
            Motion.Pop(card, 0.035f);
            if (Save.Progress.aloud) Speak.Say(text);
        }

        /* the cube gets what the buttons and the move's turns leave */
        void Arrange(float buttonsHeight)
        {
            card.Strip(196, cardTall);
            buttons.Strip(36, buttonsHeight, false);
            chips.Strip(36 + buttonsHeight + 24, 128, false, 36);
            ((RectTransform)Cube.transform).Fill(0, 36 + buttonsHeight + (chipsShown ? 160 : 10), 0, 206 + cardTall);
        }

        /* how far along: filled, the one now, and those to come */
        protected void Pips(int done, int all)
        {
            Ui.Clear(pips);
            if (all < 2) return;
            float wide = Mathf.Min(64, 740f / all - 10);
            for (int index = 0; index < all; index++)
            {
                /* the one now is pink and taller too, for whoever can't tell it by its colour */
                var pip = Ui.Picture(pips, "pip", Shapes.Round, index < done ? Ui.Good : index == done ? Ui.Pink : Ui.Dim);
                pip.rectTransform.Pin(0.5f, 0.5f, wide, index == done ? 24 : 16, (index - (all - 1) / 2f) * (wide + 10));
                pip.pixelsPerUnitMultiplier = 4;
                if (index == done - 1 && done != shownDone) Motion.Pop(pip.rectTransform, 0.5f);
            }
            shownDone = done;
        }

        int shownDone;
        string shownButtons = "";

        protected readonly struct Choice
        {
            public readonly string Text; public readonly bool Main; public readonly Sprite Icon;
            public Choice(string text, bool main = false, Sprite icon = null) { Text = text; Main = main; Icon = icon; }
        }

        protected Pressable[] Buttons(params Choice[] choices) => Buttons(choices.Length, choices);

        /* side by side, or one below the other */
        protected Pressable[] Buttons(bool stacked, params Choice[] choices) => Buttons(stacked ? 1 : choices.Length, choices);

        /* so many side by side, and the rest in rows below; Pressed becomes the number of the one pressed */
        protected Pressable[] Buttons(int across, params Choice[] choices)
        {
            Ui.Clear(buttons);
            Pressed = -1;
            /* a number that counts down on a key doesn't make it another key */
            string all = string.Concat(string.Join("|", choices.Select(choice => choice.Text)).Where(letter => !char.IsDigit(letter)));
            bool fresh = all != shownButtons;
            shownButtons = all;
            bool stacked = across == 1, rows = stacked || across < choices.Length;
            Arrange(choices.Length == 0 ? 0 : rows ? (choices.Length + across - 1) / across * 148 - 14 : 150);
            var made = new Pressable[choices.Length];
            for (int index = 0; index < choices.Length; index++)
            {
                int number = index;
                var button = made[index] = Ui.Button(buttons, choices[index].Text, () => Pressed = number, choices[index].Main, choices[index].Icon);
                var rect = button.GetComponent<RectTransform>();
                if (stacked) rect.Strip(index * 148, 134, true, 60);
                else
                {
                    /* a last row with fewer in it shares the width among those */
                    int row = rows ? index / across : 0, beside = rows ? Mathf.Min(across, choices.Length - row * across) : choices.Length, place = index - row * across * (rows ? 1 : 0);
                    rect.anchorMin = new Vector2(place / (float)beside, rows ? 1 : 0); rect.anchorMax = new Vector2((place + 1f) / beside, 1);
                    rect.offsetMin = new Vector2(place == 0 ? 0 : 12, rows ? -row * 148 - 134 : 0); rect.offsetMax = new Vector2(place == beside - 1 ? 0 : -12, rows ? -row * 148 : 0);
                }
                /* new buttons arrive; the same ones made again just stay */
                if (fresh) Motion.Arrive(rect, 0.04f * index, 0.94f);
            }
            return made;
        }

        /* The turns of a move in a row: the done ones green, the next one pink. Those from "hidden" on show only a question
           mark (a move by heart). */
        protected void Chips(List<Turn> move, int done, int hidden = int.MaxValue, bool arrows = true)
        {
            Ui.Clear(chips);
            bool some = move != null && move.Count > 0;
            if (some != chipsShown) { chipsShown = some; Arrange(buttons.sizeDelta.y); }
            int before = chipsDone;
            chipsDone = some ? done : -1;
            if (!some) return;
            float wide = Mathf.Min(116, 1008f / move.Count - 10);
            for (int index = 0; index < move.Count; index++)
            {
                var face = index < done ? Ui.Good : index == done ? Ui.Pink : Ui.Plain;
                var ink = index <= done ? Color.white : Ui.Ink;
                /* the one to do now is pink and bigger */
                var spot = Ui.Node(chips, "chip").Pin(0.5f, 0.5f, wide, index == done ? 132 : 118, (index - (move.Count - 1) / 2f) * (wide + 10));
                if (index > done) Ui.Shadow(spot, 28, 18, 8, 0.1f);
                var chip = Ui.Picture(spot, "face", Shapes.Box(28), face);
                if (index == done - 1 && done != before) Motion.Pop(spot, 0.16f);
                if (index >= hidden && index >= done) { Ui.Label(chip.transform, "?", 64, true, TextAlignmentOptions.Center, ink); continue; }
                var turn = move[index];
                string letter = turn.WholeCube ? Words.Say("whole.turn") : turn.ToString();
                var label = Ui.Label(chip.transform, letter, turn.WholeCube ? Mathf.Min(36, wide * 0.4f) : arrows ? 52 : 66, true, TextAlignmentOptions.Center, ink);
                label.textWrappingMode = TextWrappingModes.NoWrap;
                /* a language's word for the whole cube may be wider than the chip: then it's written smaller */
                if (turn.WholeCube) { label.enableAutoSizing = true; label.fontSizeMin = 22; label.fontSizeMax = label.fontSize; label.margin = new Vector4(6, 0, 6, 0); }
                if (!arrows) continue;
                label.rectTransform.Fill(0, 4, 0, 58);
                var icon = Ui.Picture(chip.transform, "way", Way(turn, out float angle, out bool mirrored), ink).rectTransform;
                float size = Mathf.Min(54, wide - 10);
                icon.Pin(0.5f, 1, size, size, 0, -10 - size / 2);
                icon.pivot = new Vector2(0.5f, 0.5f);
                icon.localRotation = Quaternion.Euler(0, 0, angle);
                icon.localScale = new Vector3(mirrored ? -1 : 1, 1, 1);
            }
        }

        int chipsDone = -1;

        /* which way the front of a side goes */
        static Sprite Way(Turn turn, out float angle, out bool mirrored)
        {
            bool back = turn.Quarters == 3;
            angle = 0; mirrored = false;
            switch (turn.Letter)
            {
                case 'R': angle = back ? 180 : 0; return Shapes.ArrowUp;
                case 'L': angle = back ? 0 : 180; return Shapes.ArrowUp;
                case 'U': case 'y': angle = back ? -90 : 90; return Shapes.ArrowUp;
                case 'D': angle = back ? 90 : -90; return Shapes.ArrowUp;
                default: mirrored = back != (turn.Letter == 'B'); return Shapes.ArrowRound;
            }
        }

        /* --- waiting */

        protected void Forget() { turns.Clear(); Pressed = Tapped = -1; }

        protected IEnumerator Wait(params Choice[] choices)
        {
            Buttons(choices);
            if (App.Auto) { yield return null; Pressed = Mathf.Max(0, Array.FindIndex(choices, choice => choice.Main)); }
            /* for a picture of what comes after a key: the page presses its own pink key, as often as it was told to */
            else if (App.Presses > 0) { App.Presses--; yield return new WaitForSeconds(0.8f); Pressed = Mathf.Max(0, Array.FindIndex(choices, choice => choice.Main)); }
            while (Pressed < 0) { turns.Clear(); yield return null; }
        }

        /* until the child turns something (Made) or presses a button (Pressed) */
        protected Turn? Made;
        protected IEnumerator WaitTurn(Func<Turn> auto)
        {
            Made = null;
            if (App.Auto)
            {
                /* the self-play makes its turns with a finger where a child would, and says where that didn't work; then
                   it goes on as if it had, to find the next thing */
                yield return null;
                var wanted = auto();
                turns.Clear();
                if (Cube.Touch(wanted, out string wrong))
                {
                    wrong = wrong ?? (turns.Count == 0 ? "the slide made no turn" : turns.Peek().Equals(wanted) ? null : "the slide made " + turns.Peek());
                    if (wrong != null) Debug.Log($"[Cubewise] finger {GetType().Name} {wanted}: {wrong}");
                }
                turns.Clear();
                Made = wanted;
                yield break;
            }
            while (Pressed < 0 && turns.Count == 0) yield return null;
            if (turns.Count > 0) Made = turns.Dequeue();
        }

        /* --- with the coach */

        protected bool Helped;

        /* what comes next: said, shown on the cube and in the move's turns */
        protected void ShowHint(Hint hint)
        {
            if (hint.GoBack)
            {
                Say(Words.Say("lost"));
                Chips(null, 0);
                Cube.Look(null);
            }
            else
            {
                Say(hint.Hold ? Words.Say("hold") : Words.Of(hint.Step));
                Chips(hint.Hold ? null : hint.Step.Turns, hint.Done);
                Cube.Look(hint.Step.Look);
            }
            Cube.Arrow(hint.Turn);
        }

        void NoHint(string text)
        {
            Say(text);
            Chips(null, 0);
            Cube.Look(null);
            Cube.Arrow(null);
        }

        /* A go at a stage or the whole cube, until it's done. With always, every next turn is shown; else only once asked
           for, until that step is done, and Helped tells. Without undo there's no such button, but turning back by hand
           always works. */
        protected IEnumerator Go(Coach coach, bool always, string goal, bool undo = true)
        {
            Helped = false;
            bool helping = always, showing = false;
            Step step = null;
            var stage = coach.Stage;
            string news = null;
            int astray = 0;
            Cube.Show(coach.State);
            Forget();
            /* not pink: a go alone is for trying first */
            var help = new Choice(Words.Say("help"));
            while (!coach.Finished)
            {
                var hint = helping ? coach.Next() : null;
                if (hint != null) { ShowHint(hint); step = step ?? hint.Step; }
                else if (news != null || showing || Made == null) NoHint(news ?? goal);
                showing = helping;
                if (always) Buttons();
                else
                {
                    var made = undo ? Buttons(new Choice(Words.Say("undo"), false, Shapes.ArrowRound), help) : Buttons(help);
                    made[made.Length - 1].Off = helping;
                    if (undo) { made[0].Icon.Mirror(); made[0].Off = !coach.CanUndo; }
                }
                yield return WaitTurn(() => coach.Next().Turn);
                if (Made == null)
                {
                    if (Pressed == 1 || !undo) { Helped = helping = true; step = null; continue; }
                    yield return Cube.Play(coach.Undo());
                }
                else
                {
                    coach.Make(Made.Value);
                    news = null;
                    yield return Cube.Play(Made.Value);
                    /* a few turns off the way in a go alone: that help is there is said once, kindly, and taken back
                       when the way is found again */
                    bool lost = !helping && coach.Lost;
                    if (lost && !Made.Value.WholeCube) { if (++astray == 5) news = Words.Say("alone.stuck"); }
                    else if (!lost) { if (astray >= 5) news = goal; astray = 0; }
                }
                if (coach.Finished) break;
                /* a stage done: its lesson is named, which is the one before the next stage's */
                if (coach.Course.Index(coach.Stage) > coach.Course.Index(stage))
                {
                    stage = coach.Stage;
                    news = Words.Say("stage.done", Words.Say(coach.Course.Key("lesson", coach.Course.Index(stage))));
                    Sound.Play(Sound.Kind.Right);
                }
                /* help goes on to the end of the step it was asked for */
                if (helping && !always && step != null && coach.Next() is Hint next && next.Step != null && next.Step != step) helping = false;
            }
            NoHint(goal);
            Buttons();
        }

        protected IEnumerator Pause(float seconds) { if (!App.Auto) yield return new WaitForSeconds(seconds); }
    }
}
