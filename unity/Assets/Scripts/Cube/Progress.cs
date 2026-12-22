using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* What a child has done in one course, and what was bought of it. Days are whole days since some fixed day, given by
       the caller, so that tests choose them. */
    [Serializable]
    public sealed class Learning
    {
        [Serializable]
        public sealed class Record
        {
            /* the card they're on, goes won alone on it, whether the lesson was ever finished */
            public int card, won;
            public bool done;
            /* for warm-ups: the day it was last done alone, and how many times in a row since */
            public int day, strength;
        }

        public Record[] lessons = Array.Empty<Record>();
        /* bought: its lessons after the free ones are open */
        public bool unlocked;
        /* the child's own cube of this kind, as last painted */
        public string painted = "";
        /* whole cubes solved alone, the day of the last one, and how many of them that day */
        public int solved, solvedDay, solvedThatDay;
        /* the quickest whole cube against the clock, in seconds; 0 if there's none yet */
        public int best;

        [NonSerialized] Course course;
        public Course Course => course;

        /* Solving it twice in one sitting doesn't mean knowing it next week. So it takes five, at most two of them in a day,
           which makes three days; and for the last two there's no Undo, as on a real cube. */
        public const int WholeGoes = 5, WholeGoesADay = 2, WholeGoesWithoutUndo = 2;

        static readonly int[] daysBetween = { 1, 3, 7, 16, 35 };

        public Learning(Course course) => Mended(course);
        /* as read from a file, until it's mended */
        public Learning() { }

        public bool Reached(int lesson) => lesson == 0 || lesson == course.RealCube || lessons[lesson - 1].done;
        public bool Paid(int lesson) => unlocked || lesson < course.Free || lesson == course.RealCube;
        public int DoneCount => lessons.Take(course.Count).Count(record => record.done);
        public bool Finished => DoneCount == course.Count;
        /* stages finished, one after the other */
        public int Learnt => lessons.Skip(1).Take(course.Stages.Length).TakeWhile(record => record.done).Count();

        public bool WholeLearnt => solved >= WholeGoes;
        /* whether a whole cube solved alone today would count */
        public bool WholeCounts(int today) => !WholeLearnt && (solvedDay != today || solvedThatDay < WholeGoesADay);
        public bool WholeWithUndo => solved < WholeGoes - WholeGoesWithoutUndo;
        public void SolvedWhole(int today)
        {
            if (!WholeCounts(today)) return;
            solvedThatDay = solvedDay == today ? solvedThatDay + 1 : 1;
            solvedDay = today;
            solved++;
        }

        /* A whole cube solved against the clock, once the lessons are done. As with every go, one with help doesn't count:
           only a time made alone can be the best. True if this one is. */
        public bool Timed(int seconds, bool helped)
        {
            if (helped || seconds <= 0 || best > 0 && seconds >= best) return false;
            best = seconds;
            return true;
        }

        /* practised: whether a go alone was part of it. A finished lesson can be opened at any part (Lessons.Parts), and one
           opened at its last card and closed again is no practice: its warm-up still comes when it was due. */
        public void Finish(int lesson, int today, bool practised = true)
        {
            var record = lessons[lesson];
            record.card = record.won = 0;
            if (!record.done) { record.done = true; record.strength = 0; record.day = today; }
            else if (practised) record.day = today;
        }

        /* the finished lesson longest overdue for a warm-up, or -1: what isn't used is forgotten, and a little later each time */
        public int Due(int today)
        {
            int due = -1, longest = -1;
            for (int lesson = 1; lesson < course.Count; lesson++)
            {
                var record = lessons[lesson];
                int over = today - record.day - daysBetween[Math.Min(record.strength, daysBetween.Length - 1)];
                if (record.done && Paid(lesson) && over >= 0 && over > longest) { due = lesson; longest = over; }
            }
            return due;
        }

        public void WarmedUp(int lesson, bool alone, int today)
        {
            lessons[lesson].strength = alone ? lessons[lesson].strength + 1 : 0;
            lessons[lesson].day = today;
        }

        /* a saved one may be older than the app, or damaged */
        public Learning Mended(Course course)
        {
            this.course = course;
            if (lessons == null) lessons = Array.Empty<Record>();
            /* one from before a lesson was added keeps the others */
            if (lessons.Length != course.Total) Array.Resize(ref lessons, course.Total);
            for (int lesson = 0; lesson < lessons.Length; lesson++) if (lessons[lesson] == null) lessons[lesson] = new Record();
            painted = painted ?? "";
            return this;
        }
    }

    /* What a child has done, kept on the device and nowhere else: each course's learning, which one they're on, and how
       they like the app. */
    [Serializable]
    public sealed class Progress
    {
        /* one a course, in the order of Course.All */
        public Learning[] courses = Array.Empty<Learning>();
        /* the one they're on now */
        public int course;

        public bool quiet;
        /* a sign on each colour, for a child who can't tell some of them apart */
        public bool shapes;
        /* How the app looks and feels, as the child likes it. Day or night: 0 as the phone is, 1 day, 2 night. The cube:
           0 black with tiles, 1 white with tiles, 2 no stickers. The colour behind: 0 aqua, 1 lilac, 2 peach. Turns that
           take their time, and no taps to feel. */
        public int theme, look, sky;
        public bool gentle, still;
        /* every line read out as it comes, for a child who reads slowly; and the finger that shows a turn is a left hand */
        public bool aloud, left;

        /* From before there was more than one course: the cube's learning was kept here, and is moved into its own. */
        public Learning.Record[] lessons;
        public bool unlocked;
        public string painted;
        public int solved, solvedDay, solvedThatDay, best;

        public Progress() => Mended();

        public Course Course => Course.All[course];
        public Learning Now => courses[course];
        public Learning Of(Course which) => courses[which.Number];

        /* a saved one may be older than the app, or damaged */
        public Progress Mended()
        {
            if (courses == null) courses = Array.Empty<Learning>();
            if (courses.Length != Course.All.Length) Array.Resize(ref courses, Course.All.Length);
            if (lessons != null && lessons.Length > 0)
            {
                courses[0] = new Learning(Course.Three) { lessons = lessons, unlocked = unlocked, painted = painted, solved = solved, solvedDay = solvedDay, solvedThatDay = solvedThatDay, best = best };
                lessons = Array.Empty<Learning.Record>();
                unlocked = false; painted = ""; solved = solvedDay = solvedThatDay = best = 0;
            }
            for (int number = 0; number < courses.Length; number++) courses[number] = (courses[number] ?? new Learning(Course.All[number])).Mended(Course.All[number]);
            if (course < 0 || course >= courses.Length) course = 0;
            return this;
        }
    }
}
