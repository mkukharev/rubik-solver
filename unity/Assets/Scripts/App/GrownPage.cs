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
        TextMeshProUGUI title;
        /* what was there before: the child's "ask a grown-up", or the settings */
        bool handed, settled;
        /* while the course is for sale: the key with its price, or the dots that say the shop is being asked */
        Pressable buy;
        bool back;
        RectTransform dots;
        float looked;

        public override void Build()
        {
            passed = false;
            title = TopBar(Words.Say("grown.title"), Out);
            body = Ui.Node(Root, "body").Fill(0, 40, 0, 180);
            if (Part > 0) Show();
            else if (Photos || Unlock && !Save.Learning.unlocked) Hand(); else Ask(Words.Say("grown.ask"));
        }

        void Out() { if (Photos) App.Done(); else App.Home(); }

        /* something else is shown now, and "back" leads from it to here */
        void Fresh(Action back, string name = "grown.title")
        {
            Ui.Clear(body);
            title.text = Words.Say(name);
            Up = back;
        }

        void Show()
        {
            passed = true;
            if (Part == 1) Hand();
            else if (Part == 2) Offer(Words.Say(Save.Course.Key("unlock.text")));
            else if (Part == 3) Settings();
            else if (Part == 4) Guide();
            else if (Part == 6) Offer(Words.Say("unlock.again", "NZ$6.99"), true);
            else Sure(Words.Say("settings.gone"), Words.Say("settings.remove.yes"), Settings);
        }

        /* A child who taps something shut comes here first: no sum and no price, only what to do next. Nothing is pink:
           there's nothing here for the child to do but fetch someone, or go back. */
        void Hand()
        {
            Fresh(Out);
            handed = true;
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
            Fresh(handed ? Hand : (Action)Out);
            int first = UnityEngine.Random.Range(12, 20), second = UnityEngine.Random.Range(6, 10), answer = first * second;
            Card(string.Format(line, first, second), 250);
            var typed = Ui.Label(body, "", 96, true);
            typed.rectTransform.Strip(280, 130);
            Pressable erase = null;
            erase = Ui.Button(body, "", () => { typed.text = typed.text.Substring(0, typed.text.Length - 1); erase.Off = typed.text.Length == 0; }, false, Shapes.Erase);
            erase.GetComponent<RectTransform>().Pin(0.5f, 1, 250, 150, 274, -440 - 3 * 170);
            erase.Off = true;
            for (int key = 1; key <= 10; key++)
            {
                string digit = (key % 10).ToString();
                int column = key == 10 ? 1 : (key - 1) % 3, row = key == 10 ? 3 : (key - 1) / 3;
                Ui.Button(body, digit, () =>
                {
                    typed.text += digit;
                    erase.Off = false;
                    if (typed.text.Length < answer.ToString().Length) return;
                    if (typed.text != answer.ToString()) { Sound.Play(Sound.Kind.Wrong); Ask(Words.Say("grown.wrong") + " " + Words.Say("grown.ask")); return; }
                    passed = true;
                    if (Photos) App.Kept();
                    else if (Unlock && !Save.Learning.unlocked) Offer(Words.Say(Save.Course.Key("unlock.text"))); else Settings();
                }, false, null, 70).GetComponent<RectTransform>().Pin(0.5f, 1, 250, 150, (column - 1) * 274, -440 - row * 170);
            }
        }

        /* `again`: the shop couldn't say whether it was bought before. Buying is the way to get it back then, at no cost if it
           was, so there's one key, with no price on it; what it costs whoever hasn't bought it is in the text. */
        void Offer(string text, bool again = false)
        {
            if (!passed) return;
            /* from the settings it's back to them; a child who tapped something shut goes home */
            Fresh(settled ? Settings : (Action)Out);
            var course = Save.Course;
            var what = Ui.Label(body, Words.Say(course.Key("unlock.title")), 60, true);
            what.rectTransform.Strip(0, 90);
            what.enableAutoSizing = true; what.fontSizeMin = 40; what.fontSizeMax = 60;
            /* how far the child has come, for the grown-up deciding */
            Ui.Label(body, Words.Say("home.done", Save.Learning.DoneCount, course.Count), 40, false, TextAlignmentOptions.Center, Ui.Faint).rectTransform.Strip(88, 54);
            var card = Card(text, 400);
            card.transform.parent.GetComponent<RectTransform>().Strip(160, 400);
            if (Save.Learning.unlocked)
            {
                Ui.Button(body, Words.Say("ok"), App.Home, true).GetComponent<RectTransform>().Strip(600, 140);
                return;
            }
            if (Shop.Busy)
            {
                /* nothing to press until the shop has answered */
                card.text = Words.Say("unlock.asking");
                dots = Ui.Node(body, "dots").Strip(600, 140);
                for (int index = -1; index <= 1; index++) Ui.Picture(dots, "dot", Shapes.Disc, Ui.Ink).rectTransform.Pin(0.5f, 0.5f, 30, 30, index * 62);
                Beat();
                return;
            }
            Shop.Start();
            back = again;
            buy = Ui.Button(body, Sale(course), () => { Shop.Buy(course); Answered(); }, true);
            buy.GetComponent<RectTransform>().Strip(600, 140);
            if (!again) Ui.Button(body, Words.Say("unlock.restore"), () => { Shop.Restore(course); Answered(); }).GetComponent<RectTransform>().Strip(760, 130);
        }

        /* what the shop's own program said went wrong, for whoever tries the app before it's in the shop */
        void Trouble()
        {
            if (Shop.Trouble.Length == 0 || buy == null) return;
            Ui.Label(body, Shop.Trouble, 30, false, TextAlignmentOptions.Top, Ui.Faint).rectTransform.Strip(910, 120);
        }

        string Sale(Course course) => back ? Words.Say("unlock.back") : Words.Say("unlock.buy", Shop.Price(course)).Trim();

        /* What the shop said, or that it's still being asked. The page may have been left and opened again meanwhile, for
           the other cube too, which the answer isn't about. */
        void Answered()
        {
            var course = Save.Course;
            var answer = Shop.Asked == course ? Shop.Last : Shop.Answer.NotBought;
            /* with no price either, the shop isn't there at all */
            bool again = !Save.Learning.unlocked && answer == Shop.Answer.Unanswered && Shop.Price(course).Length > 0;
            if (again) Offer(Words.Say("unlock.again", Shop.Price(course)), true);
            else Offer(Words.Say(Save.Learning.unlocked ? course.Key("unlock.thanks") : answer == Shop.Answer.Waiting ? "unlock.waiting"
                : answer == Shop.Answer.Nothing ? "unlock.nothing" : answer == Shop.Answer.Failed || answer == Shop.Answer.Unanswered ? "unlock.none" : course.Key("unlock.text")));
            if (answer == Shop.Answer.Failed || answer == Shop.Answer.Unanswered) Trouble();
        }

        /* the three dots come forward one after another, slowly enough for a page at rest */
        void Beat()
        {
            for (int index = 0; index < dots.childCount; index++)
            {
                float part = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.5f - index * 0.9f);
                dots.GetChild(index).GetComponent<UnityEngine.UI.Image>().color = Color.Lerp(Ui.Faint, Ui.Ink, part);
                if (!Motion.Calm) dots.GetChild(index).localScale = Vector3.one * (0.75f + 0.35f * part);
            }
        }

        void Update()
        {
            if (dots) { if (!Shop.Busy) Answered(); else if (Motion.Seen) Beat(); }
            if (!buy || Time.unscaledTime < looked + 0.25f) return;
            looked = Time.unscaledTime;
            /* bought on another device, or approved, while the page is open; and a price that comes or changes meanwhile */
            if (Save.Learning.unlocked) { Answered(); return; }
            string sale = Sale(Save.Course);
            if (buy.Label.text != sale) buy.Label.text = sale;
        }

        void Settings()
        {
            if (!passed) return;
            Fresh(Out);
            settled = true;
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
            Row(Words.Say("settings.reset"), () => Sure(Words.Say(Save.Family.players.Count > 1 ? "settings.sure.one" : "settings.sure"), Words.Say("settings.yes"), () => { Save.Forget(); App.Home(); }));
            if (Save.Family.players.Count > 1)
                Row(Words.Say("settings.remove"), () => Sure(Words.Say("settings.gone"), Words.Say("settings.remove.yes"), () => { Save.Remove(); App.Become(Save.Player); }));
        }

        /* what can't be taken back is asked twice, and "no" is the big key */
        void Sure(string question, string yes, Action done)
        {
            Fresh(Settings);
            float down = 0;
            /* with more than one child, whose it is: their own sign */
            if (Save.Family.players.Count > 1) { WhoPage.Badge(body, Save.Player, 150).Pin(0.5f, 1, 150, 150, 0, -10); down = 190; }
            Card(question, 250).transform.parent.GetComponent<RectTransform>().Strip(down, 250);
            Ui.Button(body, Words.Say("settings.sure.no"), Settings, true).GetComponent<RectTransform>().Strip(down + 280, 130);
            Ui.Button(body, yes, done).GetComponent<RectTransform>().Strip(down + 430, 130);
        }

        /* What a grown-up who has never solved a cube needs to know to help: read once, a card a thing. */
        void Guide()
        {
            Fresh(Settings, "settings.guide");
            var window = Ui.Node(body, "guide").Fill();
            window.gameObject.AddComponent<UnityEngine.UI.RectMask2D>().softness = new Vector2Int(0, 40);
            window.gameObject.AddComponent<UnityEngine.UI.Image>().color = Color.clear;
            var content = Ui.Node(window, "content");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = Vector2.one; content.pivot = new Vector2(0.5f, 1);
            var scroll = window.gameObject.AddComponent<Scroller>();
            scroll.content = content; scroll.viewport = window; scroll.horizontal = false; scroll.scrollSensitivity = 40;
            float down = 20;
            foreach (var name in new[] { "time", "cube", "help", "mess", "days", "wrong", "read", "share" })
            {
                var about = Ui.Label(content, Words.Say("guide." + name + ".title"), 44, true, TextAlignmentOptions.Left);
                about.rectTransform.Strip(down, 60, true, 64);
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
