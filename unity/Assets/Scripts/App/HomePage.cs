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
    /* The way in. The cube on top is the child's progress: grey at first, and each finished lesson gives it the colours of
       the pieces they can now put right. Under it which cube they're learning, then the lessons, one path from the first
       to the last, and at the bottom, where a thumb is, the one thing to do next. */
    public sealed class HomePage : Page
    {
        TextMeshProUGUI done;
        RectTransform go, now;
        Scroller scroll;
        float nextDown;

        public override void Build()
        {
            var course = Save.Course;
            var progress = Save.Learning;
            int next = Enumerable.Range(0, course.Count).FirstOrDefault(lesson => !progress.lessons[lesson].done);
            bool master = progress.Finished;

            var cube = CubeView.Add(Root);
            ((RectTransform)cube.transform).Pin(0.5f, 1, 900, 560, 0, -40);
            cube.Spinning = true;
            cube.View = 25.5f;
            cube.Show(course.Puzzle.Solved);
            cube.Only(Learnt(course, progress));
            cube.GetComponent<RawImage>().raycastTarget = false;
            Courses(course);

            var name = Ui.Label(Root, Words.Say("app.name"), 68, true, TextAlignmentOptions.Left);
            name.rectTransform.Strip(18, 124, true, 56);
            name.characterSpacing = -2;
            /* the name is its own in every language, some longer: it stops short of the round keys and is written smaller if it must be */
            int keys = Save.Family.players.Count > 1 ? 3 : 2;
            name.rectTransform.offsetMax = new Vector2(-(40 + keys * (124 + 22)), name.rectTransform.offsetMax.y);
            name.enableAutoSizing = true; name.fontSizeMin = 40; name.fontSizeMax = 68;
            name.textWrappingMode = TextWrappingModes.NoWrap;
            var grown = Ui.Round(Root, Shapes.Gear, () => App.Grown(false));
            grown.GetComponent<RectTransform>().Pin(1, 1, 124, 124, -40, -18);
            var look = Ui.Round(Root, Shapes.Palette, App.Look);
            look.GetComponent<RectTransform>().Pin(1, 1, 124, 124, -40 - 124 - 22, -18);
            /* on a shared phone: whose progress this is, and the way to someone else's */
            if (Save.Family.players.Count > 1)
            {
                var who = Ui.Round(Root, Shapes.Cube, App.Who);
                who.GetComponent<RectTransform>().Pin(1, 1, 124, 124, -40 - 2 * (124 + 22), -18);
                who.Face.color = Save.Badge(Save.Player);
                who.Icon.color = Save.BadgeInk(Save.Player);
            }

            string far = master ? Words.Say(course.Key("home.master")) : progress.DoneCount == 0 ? Words.Say("home.grey")
                : next != course.Whole || progress.solved == 0 ? Words.Say("home.done", progress.DoneCount, course.Count)
                : progress.WholeCounts(Save.Today) || progress.WholeLearnt ? Words.Say("home.whole", progress.solved, Learning.WholeGoes)
                : Words.Say("home.tomorrow", progress.solved, Learning.WholeGoes);
            done = Ui.Label(Root, far, 42, false, TextAlignmentOptions.Center, Ui.Faint);
            done.rectTransform.Strip(704, 56);

            /* from the bottom up: the other two places to go, the next thing to do, and a warm-up if one is due */
            float up = 28;
            Dock(up);
            up += 132 + 26;
            if (!master)
            {
                var record = progress.lessons[next];
                go = Ui.Button(Root, Words.Say(record.card > 0 || next > 0 ? "home.go" : "home.start"), () => Open(next), true, null, 60, 52).GetComponent<RectTransform>();
                go.Strip(up, 152, false);
                Motion.Arrive(go, 0.12f);
                up += 152 + 20;
            }
            else
            {
                var proud = Ui.Button(Root, Words.Say("home.certificate"), App.Done, false, Shapes.Star, 54, 52);
                proud.Icon.color = Ui.Gold;
                proud.GetComponent<RectTransform>().Strip(up, 140, false);
                Motion.Arrive(proud.GetComponent<RectTransform>(), 0.12f);
                up += 140 + 20;
            }
            int due = progress.Due(Save.Today);
            if (due >= 0)
            {
                var warm = Ui.Button(Root, Words.Say("home.warmup", Words.Say(course.Key("lesson", due))), () => App.Lesson(due, true), false, Shapes.ArrowRound);
                warm.GetComponent<RectTransform>().Strip(up, 124, false);
                Motion.Arrive(warm.GetComponent<RectTransform>(), 0.18f);
                up += 124 + 16;
            }
            Path(course, 772, up, next);
        }

        /* Which cube: one key a course, on a bar of glass, the one being learnt white. None is pink: changing cube is
           never the thing to do next. Each keeps its own progress, so changing loses nothing. */
        void Courses(Course now)
        {
            var bar = Ui.Sheet(Root, "courses", 50, true).Pin(0.5f, 1, 200 * Course.All.Length + 16, 104, 0, -594);
            for (int index = 0; index < Course.All.Length; index++)
            {
                var course = Course.All[index];
                bool chosen = course == now;
                var place = Ui.Node(bar, Words.Say(course.Key("course.name"))).Pin(0, 0.5f, 196, 84, 10 + index * 200, 0);
                /* the one being learnt sits in a soft hollow of the glass */
                if (chosen) Ui.Picture(place, "chosen", Shapes.Box(42), Ui.Ink.Faded(0.08f)).rectTransform.Fill(0, 0, 0, 0);
                var hit = place.gameObject.AddComponent<Image>();
                hit.color = Color.clear;
                var key = place.gameObject.AddComponent<Pressable>();
                key.Face = hit; key.Flat = true;
                key.Pressed = () => { if (Save.Course == course) return; Feel.Play(Feel.Kind.Pick); Save.Take(course); App.Home(); };
                var ink = chosen ? Ui.Ink : Ui.Faint;
                Ui.Picture(place, "icon", Shapes.Cube, ink).rectTransform.Pin(0, 0.5f, 44, 44, 26);
                var label = Ui.Label(place, Words.Say(course.Key("course.name")), 42, chosen, TextAlignmentOptions.Left, ink);
                label.rectTransform.Fill(80, 0, 12, 0);
                label.enableAutoSizing = true; label.fontSizeMin = 28; label.fontSizeMax = 42;
                label.textWrappingMode = TextWrappingModes.NoWrap;
            }
        }

        /* the two other places, side by side on one bar of glass */
        void Dock(float up)
        {
            var bar = Ui.Sheet(Root, "dock", 64, true).Strip(up, 132, false);
            /* always there and always open, cube or no cube, paid or not: the day a cube comes, no grown-up has to be asked */
            Place(bar, 0, Words.Say("home.mycube"), Shapes.Cube, App.Real);
            Place(bar, 1, Words.Say("home.play"), Shapes.Play, () => App.Play());
            Ui.Picture(bar, "line", Shapes.Round, Ui.Ink.Faded(0.1f)).rectTransform.Pin(0.5f, 0.5f, 4, 64);
        }

        static void Place(RectTransform bar, int half, string text, Sprite icon, Action pressed)
        {
            var root = Ui.Node(bar, text);
            root.anchorMin = new Vector2(half * 0.5f, 0); root.anchorMax = new Vector2(half * 0.5f + 0.5f, 1);
            root.offsetMin = root.offsetMax = Vector2.zero;
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            var button = root.gameObject.AddComponent<Pressable>();
            button.Face = hit; button.Flat = true; button.Pressed = pressed;
            Ui.Picture(root, "icon", icon, Ui.Ink).rectTransform.Pin(0, 0.5f, 52, 52, 44);
            var label = Ui.Label(root, text, 44, true, TextAlignmentOptions.Left);
            label.rectTransform.Fill(112, 0, 20, 0);
            label.enableAutoSizing = true; label.fontSizeMin = 30; label.fontSizeMax = 44;
        }

        static void Open(int lesson)
        {
            if (Save.Learning.Paid(lesson)) App.Lesson(lesson);
            else App.Grown(true);
        }

        /* the stickers of what's learnt so far */
        static IEnumerable<int> Learnt(Course course, Learning progress)
        {
            bool Done(int lesson) => progress.lessons[lesson].done;
            var puzzle = course.Puzzle;
            /* the 2x2: one white corner, the white side, the yellow corners' sides, then the yellow top */
            if (!puzzle.Middles)
                return Enumerable.Range(0, puzzle.Count).Where(index =>
                {
                    var place = puzzle.PlaceOf(index);
                    if (place.Y == -1) return Done(2) || Done(1) && place.Equals(new Place(-1, -1, 1));
                    return index < puzzle.Face ? Done(4) : Done(3);
                });
            return Enumerable.Range(0, puzzle.Count).Where(index =>
            {
                var place = puzzle.PlaceOf(index);
                if (place.Stickers == 1) return Done(0);
                if (place.Y == -1) return place.Stickers == 2 ? Done(2) || Done(1) && index / 9 == (int)Side.Down : Done(3);
                if (place.Y == 0) return Done(4);
                if (place.Stickers == 2) return Done(index < 9 ? 5 : 6);
                return Done(index < 9 ? 8 : 7);
            });
        }

        /* The lessons as one winding path: done ones ticked, the next one pink, the rest waiting quietly. */
        void Path(Course course, float top, float bottom, int next)
        {
            var learning = Save.Learning;
            const float apart = 300, first = 110;
            var window = Ui.Node(Root, "lessons").Fill(0, bottom, 0, top);
            /* the path slips softly under what's above and below it */
            window.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 56);
            var grab = window.gameObject.AddComponent<Image>();
            grab.color = Color.clear;
            var content = Ui.Node(window, "content");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = Vector2.one; content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = new Vector2(0, course.Total * apart + 60);
            scroll = window.gameObject.AddComponent<Scroller>();
            scroll.content = content; scroll.viewport = window; scroll.horizontal = false; scroll.scrollSensitivity = 40;
            scroll.decelerationRate = 0.96f;
            Vector2 At(int lesson) => new Vector2(Mathf.Sin(lesson * 1.05f + 0.4f) * 230, -first - lesson * apart);

            var path = course.Path;
            int nextPlace = Array.IndexOf(path, next);
            for (int index = 0; index < path.Length; index++)
            {
                int lesson = path[index];
                var record = learning.lessons[lesson];
                bool reached = learning.Reached(lesson), paid = learning.Paid(lesson), open = reached && paid, here = lesson == next && !record.done;
                if (index + 1 < path.Length)
                    for (int dot = 0; dot < 2; dot++)
                    {
                        /* below the lesson's name, on the way to the next */
                        var between = Vector2.Lerp(At(index), At(index + 1), 0.6f + dot * 0.1f);
                        Ui.Picture(content, "dot", Shapes.Disc, record.done ? Ui.GoodInk.Faded(0.6f) : Ui.Dim).rectTransform.Pin(0.5f, 1, 22, 22, between.x, between.y + 11);
                    }
                var place = Ui.Node(content, "lesson " + lesson).Pin(0.5f, 1, 500, 240, At(index).x, At(index).y + 86);
                if (here) now = place;
                if (here && !Motion.Calm) Halo(place);
                var button = Ui.Button(place, "", () =>
                {
                    if (!learning.Paid(lesson)) App.Grown(true);
                    else if (learning.Reached(lesson)) App.Lesson(lesson);
                    else First(next);
                }, here, null, 50, 76);
                button.GetComponent<RectTransform>().Pin(0.5f, 1, 152, 164);
                if (record.done) button.Tint(Ui.Good, Ui.GoodDark, Color.white);
                else if (!here) button.Tint(open ? Ui.Plain : Ui.Quiet, open ? Ui.PlainDark : Ui.QuietDark, Ui.Ink);
                var ink = record.done || here ? Color.white : open ? Ui.Ink : Ui.Faint;
                var face = button.Face.transform;
                if (record.done) Ui.Picture(face, "tick", Shapes.Tick, ink).rectTransform.Pin(0.5f, 0.5f, 84, 84);
                /* a lock is only on what a grown-up opens: a lesson not reached yet just waits, its number faint */
                else if (!paid) Ui.Picture(face, "lock", Shapes.Lock, ink.Faded(0.8f)).rectTransform.Pin(0.5f, 0.5f, 64, 64);
                else if (lesson == course.RealCube) Ui.Picture(face, "star", Shapes.Star, ink).rectTransform.Pin(0.5f, 0.5f, 80, 80);
                else Ui.Label(face, (lesson + 1).ToString(), 72, true, TextAlignmentOptions.Center, ink);
                var title = Ui.Label(place, Words.Say(course.Key("lesson", lesson)), 42, true, TextAlignmentOptions.Top, open ? Ui.Ink : Ui.Faint);
                title.rectTransform.Fill(0, 0, 0, 176);
                title.textWrappingMode = TextWrappingModes.NoWrap;
                /* a longer name in another language is written a little smaller, not over the edge */
                title.enableAutoSizing = true; title.fontSizeMin = 30; title.fontSizeMax = 42;
                /* beside the first lesson that's shut, so nobody meets the lock by surprise: no price, only who opens it */
                if (lesson == course.Free && !paid)
                {
                    bool leftwards = At(index).x > 0;
                    var note = Ui.Label(place, Words.Say("home.shut"), 34, false, leftwards ? TextAlignmentOptions.Right : TextAlignmentOptions.Left, Ui.Faint);
                    note.rectTransform.Pin(0.5f, 1, 330, 150, leftwards ? -270 : 270, -6);
                }
                if (Mathf.Abs(index - nextPlace) < 4) Motion.Arrive(place, 0.05f * Mathf.Abs(index - nextPlace));
            }
            /* the next one in sight, with the one before above it */
            nextDown = Mathf.Max(0, nextPlace * apart - 190);
            content.anchoredPosition = new Vector2(0, nextDown);
        }

        /* A lesson that can't be had yet was tapped: a key that does nothing looks broken, so it says which one comes
           first, and that one nods. */
        void First(int next)
        {
            done.text = Words.Say("home.first", Words.Say(Save.Course.Key("lesson", next)));
            Motion.Pop(done.rectTransform, 0.08f);
            scroll.To(nextDown);
            if (now) Motion.Pop(now, 0.2f);
            if (go) Motion.Pop(go, 0.06f);
        }

        /* a ring that spreads from the lesson that's next, again and again: here */
        void Halo(RectTransform place)
        {
            var ring = Ui.Picture(place, "halo", Shapes.Ring, Ui.Pink).rectTransform.Pin(0.5f, 1, 170, 170, 0, 6);
            ring.pivot = new Vector2(0.5f, 0.5f);
            ring.anchoredPosition = new Vector2(0, -79);
            StartCoroutine(Spread(ring.GetComponent<Image>()));
        }

        IEnumerator Spread(Image ring)
        {
            while (ring)
            {
                float part = Mathf.Repeat(Time.time * 0.6f, 1);
                ring.rectTransform.localScale = Vector3.one * (0.95f + 0.45f * part);
                ring.color = Ui.Pink.Faded(0.5f * (1 - part) * Mathf.Clamp01(part * 8));
                do yield return null; while (!Motion.Seen);
            }
        }
    }
}
