using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* Who plays on this device: up to six children, each with their own progress. A child is a number, which is also a
       colour of the cube for their badge: nobody types a name, so there's none to keep. What a grown-up paid for belongs
       to the device, and opens that course's lessons for all of them. */
    [Serializable]
    public sealed class Family
    {
        public const int Most = 6;
        public List<int> players = new List<int> { 0 };
        /* the one playing */
        public int now;
        /* the courses bought, by number (Course.Number) */
        public List<int> paid = new List<int>();
        /* from before there was more than one course: the cube's was bought */
        public bool unlocked;

        public bool Paid(Course course) => paid.Contains(course.Number);

        public Family Mended()
        {
            players = (players ?? new List<int>()).Where(player => player >= 0 && player < Most).Distinct().ToList();
            if (players.Count == 0) players.Add(0);
            if (!players.Contains(now)) now = players[0];
            paid = (paid ?? new List<int>()).Where(course => course >= 0 && course < Course.All.Length).Distinct().ToList();
            if (unlocked && !paid.Contains(0)) paid.Add(0);
            unlocked = false;
            return this;
        }
    }

    /* Progress, in one file a child on the device. */
    public static class Save
    {
        static string Folder => Application.persistentDataPath;
        /* the first child's file is the one from before there could be more */
        static string PathOf(int player) => Path.Combine(Folder, player == 0 ? "progress.json" : $"progress.{player}.json");
        static string FamilyPath => Path.Combine(Folder, "family.json");
        static Progress progress;
        static Family family;
        public static Progress Progress => progress ?? (progress = Read(Player));
        public static Family Family => family ?? (family = ReadFamily());
        /* the course the child is on, and what they've done of it */
        public static Course Course => Progress.Course;
        public static Learning Learning => Progress.Now;
        public static int Player => Family.now;
        public static int Today => (int)(DateTime.Now.Date - new DateTime(2026, 1, 1)).TotalDays + skipped;
        /* a lesson that takes days, played by the app itself */
        static int skipped;
        public static void SkipDay() { if (App.Auto) skipped++; }

        /* blue, green, orange, yellow, white, red: red comes last, as it's the nearest to the pink that means "do this" */
        static readonly int[] badges = { 5, 2, 1, 0, 3, 4 };
        public static Color Badge(int player) => CubeView.Palette[badges[player % badges.Length]];
        /* what shows on that colour */
        public static Color BadgeInk(int player) => badges[player % badges.Length] == 0 || badges[player % badges.Length] == 3 ? Ui.Dark : Color.white;

        static Family ReadFamily()
        {
            try { if (File.Exists(FamilyPath)) return (JsonUtility.FromJson<Family>(File.ReadAllText(FamilyPath)) ?? new Family()).Mended(); }
            catch (Exception error) { Debug.LogWarning("[Cubewise] the family can't be read: " + error.Message); }
            return new Family();
        }

        static Progress Read(int player)
        {
            var read = new Progress();
            try { if (File.Exists(PathOf(player))) read = (JsonUtility.FromJson<Progress>(File.ReadAllText(PathOf(player))) ?? new Progress()).Mended(); }
            catch (Exception error) { Debug.LogWarning("[Cubewise] progress can't be read: " + error.Message); }
            /* paid for by one, open for all; and one who paid before there was a family brings it along */
            Bought(read);
            foreach (var course in Course.All) read.Of(course).unlocked |= Family.Paid(course);
            return read;
        }

        /* another child's progress, to show how far they are: not the one playing */
        public static Progress Of(int player) => player == Player ? Progress : Read(player);

        /* written beside and moved over, so a phone that dies halfway leaves the old one */
        static void Keep(string path, string text)
        {
            try
            {
                File.WriteAllText(path + ".new", text);
                if (File.Exists(path)) File.Replace(path + ".new", path, null); else File.Move(path + ".new", path);
            }
            catch (Exception error) { Debug.LogWarning("[Cubewise] can't be saved: " + error.Message); }
        }

        /* what a child's progress says was bought, the family keeps */
        static void Bought(Progress progress)
        {
            var bought = Course.All.Where(course => progress.Of(course).unlocked && !Family.Paid(course)).ToArray();
            if (bought.Length == 0) return;
            foreach (var course in bought) Family.paid.Add(course.Number);
            Keep(FamilyPath, JsonUtility.ToJson(Family));
        }

        public static void Write()
        {
            Bought(Progress);
            Keep(PathOf(Player), JsonUtility.ToJson(Progress));
        }

        /* another course to learn: the child goes on with it where they left it */
        public static void Take(Course course)
        {
            Progress.course = course.Number;
            Write();
        }

        /* another child takes the phone */
        public static void Choose(int player)
        {
            if (!Family.players.Contains(player) || player == Player) return;
            Write();
            Family.now = player;
            progress = null;
            Keep(FamilyPath, JsonUtility.ToJson(Family));
        }

        /* one more child, who starts from the beginning and plays now; -1 if there's no room */
        public static int Add()
        {
            int player = Enumerable.Range(0, Family.Most).Cast<int?>().FirstOrDefault(number => !Family.players.Contains(number.Value)) ?? -1;
            if (player < 0) return -1;
            Write();
            /* whoever had this number before is long gone */
            try { File.Delete(PathOf(player)); } catch (Exception) { }
            Family.players.Add(player);
            Family.now = player;
            progress = null;
            Keep(FamilyPath, JsonUtility.ToJson(Family));
            Write();
            return player;
        }

        /* the one playing leaves, with all they did; the first of the others plays on. Never the last one. */
        public static void Remove()
        {
            if (Family.players.Count < 2) return;
            try { File.Delete(PathOf(Player)); } catch (Exception) { }
            Family.players.Remove(Player);
            Family.now = Family.players[0];
            progress = null;
            Keep(FamilyPath, JsonUtility.ToJson(Family));
        }

        /* everything learnt, but not what a grown-up paid for */
        public static void Forget()
        {
            var old = Progress;
            progress = new Progress { quiet = old.quiet, shapes = old.shapes, theme = old.theme, look = old.look, sky = old.sky, gentle = old.gentle, still = old.still,
                aloud = old.aloud, left = old.left, course = old.course };
            foreach (var course in Course.All) progress.Of(course).unlocked = old.Of(course).unlocked;
            Write();
        }
    }

    /* One purchase a course, each opening that course's lessons. TODO: no store is connected yet. Each needs a product in
       App Store Connect (and later Google Play) and Unity's purchasing package; until then a development build opens a
       course for free, and a release build says the shop can't be reached. */
    public static class Shop
    {
        public static string Price(Course course) => Debug.isDebugBuild ? "(test)" : "";

        public static void Buy(Course course, Action<bool> finished) => finished(Debug.isDebugBuild && Open(course));
        public static void Restore(Course course, Action<bool> finished) => finished(Save.Progress.Of(course).unlocked);

        static bool Open(Course course)
        {
            Save.Progress.Of(course).unlocked = true;
            Save.Write();
            return true;
        }
    }
}
