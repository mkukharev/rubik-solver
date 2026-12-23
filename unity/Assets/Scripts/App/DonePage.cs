using System;
using System.Collections;
using Cubewise.Cube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Cubewise
{
    /* The end of the lessons: a certificate to show a grown-up, and what a child who can solve the cube might do next.
       Nothing here leads out of the app or costs anything. The first picture kept has the phone ask about its photos,
       which is a grown-up's to answer: that one goes by the sum (App.Photos), and comes back here to be kept. */
    public sealed class DonePage : Page
    {
        /* a grown-up has said so: the picture is kept as soon as the page is still */
        public bool Keeps;

        public override void Build()
        {
            TopBar(Words.Say("done.title"), App.Home);
            var course = Save.Course;
            var progress = Save.Learning;

            var paper = Ui.Sheet(Root, "certificate", 64).Strip(170, 800);
            /* a gold line just inside the edge, as certificates have */
            Ui.Picture(paper, "line", Shapes.Box(52), Ui.Gold).rectTransform.Fill(18, 18, 18, 18);
            Ui.Picture(paper, "inside", Shapes.Box(46), Ui.Card).rectTransform.Fill(25, 25, 25, 25);
            for (int star = -1; star <= 1; star++)
                Ui.Picture(paper, "star", Shapes.Star, Ui.Gold).rectTransform.Pin(0.5f, 1, star == 0 ? 96 : 72, star == 0 ? 96 : 72, star * 110, star == 0 ? -52 : -70);
            var can = Ui.Label(paper, Words.Say(course.Key("done.can")), 66, true);
            can.rectTransform.Strip(160, 90);
            can.enableAutoSizing = true; can.fontSizeMin = 44; can.fontSizeMax = 66;
            var cube = CubeView.Add(paper);
            ((RectTransform)cube.transform).Pin(0.5f, 1, 760, 380, 0, -236);
            cube.Spinning = true;
            cube.View = 25.5f;
            cube.Show(course.Puzzle.Solved);
            cube.GetComponent<RawImage>().raycastTarget = false;
            Ui.Label(paper, Words.Say("done.alone"), 52, true, TextAlignmentOptions.Center, Ui.Faint).rectTransform.Strip(112, 70, false);
            /* since the day of the last whole cube that counted */
            if (progress.solved > 0)
                Ui.Label(paper, Words.Say("done.when", Words.Day(new DateTime(2026, 1, 1).AddDays(progress.solvedDay))), 36, false, TextAlignmentOptions.Center, Ui.Faint)
                    .rectTransform.Strip(54, 50, false);
            Motion.Arrive(paper, 0.05f, 0.9f);

            /* to show a grandparent, or to print: a picture of it with the phone's photos */
            Pressable keep = null;
            keep = Ui.Button(Root, Words.Say("done.keep"), () => { if (Keep.Asks) App.Photos(); else StartCoroutine(Keeping(paper, keep)); }, false, Shapes.Star, 42);
            keep.Icon.color = Ui.Gold;
            keep.GetComponent<RectTransform>().Strip(996, 112, true, 200);
            if (Keeps) StartCoroutine(Keeping(paper, keep, 1.2f));

            Ui.Label(Root, Words.Say("done.next"), 46, true, TextAlignmentOptions.Left).rectTransform.Strip(1132, 64, true, 64);
            float down = 1204;
            var fun = Ui.Button(Root, Words.Say("next.fun"), () => App.Play(false, true), false, Shapes.Play, 40);
            fun.GetComponent<RectTransform>().Strip(down, 108);
            fun.Label.alignment = TextAlignmentOptions.Left;
            down += 120;
            /* against the clock: only now, when solving it is no longer the hard part */
            var time = Ui.Button(Root, progress.best > 0 ? Words.Say("next.best", PlayPage.Clock(progress.best)) : Words.Say("next.time"), () => App.Play(true, true), false, Shapes.Clock, 40);
            time.GetComponent<RectTransform>().Strip(down, 108);
            time.Label.alignment = TextAlignmentOptions.Left;
            down += 124;
            /* the other cube is a lesson away: that one's a key, and goes straight there */
            var other = course == Course.Three ? Course.Two : Course.Three;
            foreach (var (line, sign) in new[] { (Words.Say("next.teach"), Shapes.Tick), (Words.Say(course == Course.Three ? "next.two" : "next.three"), Shapes.Cube), (Words.Say("next.club"), Shapes.Star) })
            {
                if (sign == Shapes.Cube)
                {
                    var key = Ui.Button(Root, line, () => { Save.Take(other); App.Home(); }, false, Shapes.Cube, 38);
                    key.GetComponent<RectTransform>().Strip(down, 100);
                    key.Label.alignment = TextAlignmentOptions.Left;
                    key.Label.enableAutoSizing = true; key.Label.fontSizeMin = 28; key.Label.fontSizeMax = 38;
                    Motion.Arrive(key.GetComponent<RectTransform>(), 0.1f + (down - 1200) / 2400f, 0.94f);
                    down += 112;
                    continue;
                }
                var row = Ui.Sheet(Root, "next", 40).Strip(down, 100);
                Ui.Picture(row, "sign", sign, Ui.Faint).rectTransform.Pin(0, 0.5f, 52, 52, 40);
                var label = Ui.Label(row, line, 38, false, TextAlignmentOptions.Left);
                label.rectTransform.Fill(116, 6, 30, 6);
                label.enableAutoSizing = true; label.fontSizeMin = 28; label.fontSizeMax = 38;
                Motion.Arrive(row, 0.1f + (down - 1200) / 2400f, 0.94f);
                down += 112;
            }
        }

        /* The certificate as it is on the screen, with a little of the page round it, goes to the phone's photos. */
        IEnumerator Keeping(RectTransform paper, Pressable key, float wait = 0)
        {
            key.Off = true;
            if (wait > 0) yield return new WaitForSecondsRealtime(wait);
            /* a page nobody touches isn't drawn in every frame: this one has to be */
            Motion.Quick();
            yield return null;
            yield return new WaitForEndOfFrame();
            var corners = new Vector3[4];
            paper.GetWorldCorners(corners);
            int margin = Mathf.RoundToInt((corners[2].x - corners[0].x) * 0.02f);
            int left = Mathf.Clamp(Mathf.RoundToInt(corners[0].x) - margin, 0, Screen.width - 1), low = Mathf.Clamp(Mathf.RoundToInt(corners[0].y) - margin, 0, Screen.height - 1);
            int wide = Mathf.Min(Screen.width - left, Mathf.RoundToInt(corners[2].x - corners[0].x) + 2 * margin), tall = Mathf.Min(Screen.height - low, Mathf.RoundToInt(corners[2].y - corners[0].y) + 2 * margin);
            /* straight off the screen, now that the frame is drawn */
            var cut = new Texture2D(wide, tall, TextureFormat.RGB24, false);
            cut.ReadPixels(new Rect(left, low, wide, tall), 0, 0);
            cut.Apply();
            var png = cut.EncodeToPNG();
            Destroy(cut);
            /* a development build leaves it beside the progress too, to be looked at */
            if (Debug.isDebugBuild) System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, "certificate.png"), png);
            bool kept = false;
            yield return Keep.Picture(png, worked => kept = worked);
            if (kept) Sound.Play(Sound.Kind.Right);
            key.Label.text = Words.Say(kept ? "done.kept" : "done.nokeep");
            key.Off = false;
            /* once is enough: the key stays, green, to say it's done */
            if (kept) { key.Pressed = null; key.Tint(Ui.Good, Ui.GoodDark, Color.white); }
        }
    }
}
