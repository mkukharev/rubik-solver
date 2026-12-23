using System;
using System.Linq;
using Cubewise.Cube;
using TMPro;
using UnityEngine;

namespace Cubewise
{
    /* What's for grown-ups only, behind a sum a child of ten won't do quickly: the purchase of the course the child is
       on, the settings with the way out to the privacy policy, and what the phone itself asks (Photos). */
    public sealed class GrownPage : Page
    {
        public bool Unlock;
        /* the certificate's picture waits: after the sum it's back to it, and the phone asks */
        public bool Photos;
        /* the only way out of the app: the phone's browser opens it (the shops want it to be found in the app too) */
        const string Policy = "https://redium.co.nz/daisycube/privacy/";
        /* for the tour of the pages (App.Tour): which part to show, with no sum asked */
        public int Part;
        static bool passed;
        RectTransform body;

        public override void Build()
        {
            passed = false;
            TopBar(Words.Say("grown.title"), Photos ? App.Done : (Action)App.Home);
            body = Ui.Node(Root, "body").Fill(0, 40, 0, 180);
            if (Part > 0) Show();
            else if (Photos || Unlock && !Save.Learning.unlocked) Hand(); else Ask(Words.Say("grown.ask"));
        }

        void Show()
        {
            passed = true;
            if (Part == 1) Hand();
            else if (Part == 2) Offer(Words.Say(Save.Course.Key("unlock.text")));
            else if (Part == 3) Settings();
            else if (Part == 4) Guide();
            else Sure(Words.Say("settings.gone"), Words.Say("settings.remove.yes"), Settings);
        }

        /* A child who taps something shut comes here first: no sum and no price, only what to do next. Nothing is pink:
           there's nothing here for the child to do but fetch someone, or go back. */
        void Hand()
        {
            Ui.Clear(body);
            Ui.Picture(body, "lock", Shapes.Lock, Ui.Faint).rectTransform.Pin(0.5f, 1, 120, 120, 0, -30);
            Card(Words.Say("grown.hand"), 260).transform.parent.GetComponent<RectTransform>().Strip(190, 260);
            Ui.Button(body, Words.Say("grown.me"), () => Ask(Words.Say("grown.ask"))).GetComponent<RectTransform>().Strip(490, 136);
        }

        TextMeshProUGUI Card(string text, float height)
        {
            var card = Ui.Sheet(body, "card", 60).Strip(0, height);
            var label = Ui.Label(card, text, 46);
            label.rectTransform.Fill(50, 24, 50, 24);
            label.enableAutoSizing = true; label.fontSizeMin = 34; label.fontSizeMax = 46 * Ui.TextSize;
            return label;
        }

        void Ask(string line)
        {
            Ui.Clear(body);
            int first = UnityEngine.Random.Range(12, 20), second = UnityEngine.Random.Range(6, 10), answer = first * second;
            Card(string.Format(line, first, second), 250);
            var typed = Ui.Label(body, "", 96, true);
            typed.rectTransform.Strip(280, 130);
            for (int key = 1; key <= 10; key++)
            {
                string digit = (key % 10).ToString();
                int column = key == 10 ? 1 : (key - 1) % 3, row = key == 10 ? 3 : (key - 1) / 3;
                Ui.Button(body, digit, () =>
                {
                    typed.text += digit;
                    if (typed.text.Length < answer.ToString().Length) return;
                    if (typed.text != answer.ToString()) { Sound.Play(Sound.Kind.Wrong); Ask(Words.Say("grown.wrong") + " " + Words.Say("grown.ask")); return; }
                    passed = true;
                    if (Photos) App.Kept();
                    else if (Unlock && !Save.Learning.unlocked) Offer(Words.Say(Save.Course.Key("unlock.text"))); else Settings();
                }, false, null, 70).GetComponent<RectTransform>().Pin(0.5f, 1, 250, 150, (column - 1) * 274, -440 - row * 170);
            }
        }

        void Offer(string text)
        {
            if (!passed) return;
            Ui.Clear(body);
            var course = Save.Course;
            var title = Ui.Label(body, Words.Say(course.Key("unlock.title")), 60, true);
            title.rectTransform.Strip(0, 90);
            title.enableAutoSizing = true; title.fontSizeMin = 40; title.fontSizeMax = 60;
            /* how far the child has come, for the grown-up deciding */
            Ui.Label(body, Words.Say("home.done", Save.Learning.DoneCount, course.Count), 40, false, TextAlignmentOptions.Center, Ui.Faint).rectTransform.Strip(88, 54);
            Card(text, 400).transform.parent.GetComponent<RectTransform>().Strip(160, 400);
            if (Save.Learning.unlocked)
            {
                Ui.Button(body, Words.Say("ok"), App.Home, true).GetComponent<RectTransform>().Strip(600, 140);
                return;
            }
            /* the page may have been left while the shop's sheet was up */
            Action<Shop.Answer> finished = answer =>
            {
                if (this == null) return;
                Offer(Words.Say(answer == Shop.Answer.Bought ? course.Key("unlock.thanks") : answer == Shop.Answer.NotBought ? course.Key("unlock.text")
                    : answer == Shop.Answer.Waiting ? "unlock.waiting" : answer == Shop.Answer.Nothing ? "unlock.nothing" : "unlock.none"));
            };
            Ui.Button(body, Words.Say("unlock.buy", Shop.Price(course)).Trim(), () => Shop.Buy(course, finished), true).GetComponent<RectTransform>().Strip(600, 140);
            Ui.Button(body, Words.Say("unlock.restore"), () => Shop.Restore(course, finished)).GetComponent<RectTransform>().Strip(760, 130);
        }

        void Settings()
        {
            if (!passed) return;
            Ui.Clear(body);
            Card(Words.Say("settings.privacy"), 170);
            float down = 196;
            void Row(string text, Action pressed, bool main = false) { Ui.Button(body, text, pressed, main, null, 44).GetComponent<RectTransform>().Strip(down, 112); down += 126; }
            Row(Words.Say("settings.policy"), () => Application.OpenURL(Policy));
            Row(Words.Say("settings.guide"), () => Guide());
            Row(Words.Say("setting", Words.Say("settings.sound"), Words.Say(Save.Progress.quiet ? "off" : "on")), () => { Save.Progress.quiet = !Save.Progress.quiet; Save.Write(); Settings(); });
            Row(Words.Say("setting", Words.Say("settings.feel"), Words.Say(Save.Progress.still ? "off" : "on")), () => { Save.Progress.still = !Save.Progress.still; Save.Write(); Settings(); });
            Row(Words.Say("setting", Words.Say("settings.shapes"), Words.Say(Save.Progress.shapes ? "on" : "off")), () => { Save.Progress.shapes = !Save.Progress.shapes; Save.Write(); Settings(); });
            /* whoever tapped the wrong answer in the first lesson */
            if (!Save.Learning.unlocked) Row(Words.Say(Save.Course.Key("unlock.title")), () => Offer(Words.Say(Save.Course.Key("unlock.text"))));
            /* a brother or sister gets their own progress, and starts at once */
            if (Save.Family.players.Count < Family.Most) Row(Words.Say("settings.add"), () => { if (Save.Add() >= 0) App.Become(Save.Player); });
            Row(Words.Say("settings.reset"), () => Sure(Words.Say("settings.sure"), Words.Say("settings.yes"), () => { Save.Forget(); App.Home(); }));
            if (Save.Family.players.Count > 1)
                Row(Words.Say("settings.remove"), () => Sure(Words.Say("settings.gone"), Words.Say("settings.remove.yes"), () => { Save.Remove(); App.Become(Save.Player); }));
        }

        /* what can't be taken back is asked twice, and "no" is the big key */
        void Sure(string question, string yes, Action done)
        {
            Ui.Clear(body);
            Card(question, 220);
            Ui.Button(body, Words.Say("no"), Settings, true).GetComponent<RectTransform>().Strip(250, 130);
            Ui.Button(body, yes, done).GetComponent<RectTransform>().Strip(400, 130);
        }

        /* What a grown-up who has never solved a cube needs to know to help: read once, a card a thing. */
        void Guide()
        {
            Ui.Clear(body);
            var back = Ui.Button(body, Words.Say("back"), Settings, false, null, 44);
            back.GetComponent<RectTransform>().Strip(0, 112, false);
            var window = Ui.Node(body, "guide").Fill(0, 136, 0, 0);
            window.gameObject.AddComponent<UnityEngine.UI.RectMask2D>().softness = new Vector2Int(0, 40);
            window.gameObject.AddComponent<UnityEngine.UI.Image>().color = Color.clear;
            var content = Ui.Node(window, "content");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = Vector2.one; content.pivot = new Vector2(0.5f, 1);
            var scroll = window.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
            scroll.content = content; scroll.viewport = window; scroll.horizontal = false; scroll.scrollSensitivity = 40;
            float down = 20;
            foreach (var name in new[] { "time", "cube", "help", "mess", "days", "wrong", "read", "share" })
            {
                var title = Ui.Label(content, Words.Say("guide." + name + ".title"), 44, true, TextAlignmentOptions.Left);
                title.rectTransform.Strip(down, 60, true, 64);
                down += 68;
                string text = Words.Say("guide." + name);
                /* as tall as its words need */
                var card = Ui.Sheet(content, "card", 48);
                var label = Ui.Label(card, text, 38 * Ui.TextSize, false, TextAlignmentOptions.TopLeft);
                label.rectTransform.Fill(40, 26, 40, 26);
                float tall = label.GetPreferredValues(text, 1080 - 96 - 80, 0).y + 56;
                card.Strip(down, tall);
                down += tall + 36;
            }
            content.sizeDelta = new Vector2(0, down + 20);
        }
    }
}
