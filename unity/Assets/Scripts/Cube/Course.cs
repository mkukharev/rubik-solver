using System;
using System.Linq;

namespace Cubewise.Cube
{
    /* One cube, and the lessons that teach it. A course has as many lessons as its method has stages, and no more: meeting
       the cube, a lesson a stage, then the whole cube alone. One more, not one of them, is for a real cube in the hand:
       always open, and free. About a third of a course is free (Maxim, 21 Dec 2026), and each is bought on its own. */
    public sealed class Course
    {
        public static readonly Course Three = new Course(0, "", Puzzle.Three,
            Stage.Daisy, Stage.WhiteCross, Stage.WhiteCorners, Stage.MiddleEdges, Stage.YellowCross, Stage.YellowEdges, Stage.YellowCorners, Stage.LastTwist);
        public static readonly Course Two = new Course(1, "two", Puzzle.Two, Stage.FirstCorner, Stage.WhiteSide, Stage.CornerPlaces, Stage.CornerTwist);
        /* in the order they're kept in, which never changes */
        public static readonly Course[] All = { Three, Two };

        public readonly int Number;
        public readonly Puzzle Puzzle;
        /* its method's stages, in the order they're taught and done */
        public readonly Stage[] Stages;
        readonly string name;

        Course(int number, string name, Puzzle puzzle, params Stage[] stages)
        {
            Number = number; this.name = name; Puzzle = puzzle; Stages = stages;
        }

        /* the lessons that are taught, the last of them the whole cube; the real cube's comes after them all */
        public int Count => Stages.Length + 2;
        public int Whole => Count - 1;
        public int RealCube => Count;
        /* every lesson, the real cube's too */
        public int Total => Count + 1;
        /* the lessons before this one are free: three of the cube's ten */
        public int Free => (int)Math.Round(Count * 0.3);
        /* the order they're met in: the real cube's comes straight after the first, where a child with a cube wants it */
        public int[] Path => new[] { 0, RealCube }.Concat(Enumerable.Range(1, Count - 1)).ToArray();

        public Stage? StageOf(int lesson) => lesson >= 1 && lesson <= Stages.Length ? Stages[lesson - 1] : (Stage?)null;
        public int LessonOf(Stage stage) => Array.IndexOf(Stages, stage) + 1;
        /* how far along the method a stage is: 0 for the first */
        public int Index(Stage stage) => Array.IndexOf(Stages, stage);
        public Stage? Before(Stage stage) => Index(stage) > 0 ? Stages[Index(stage) - 1] : (Stage?)null;
        public Stage First => Stages[0];
        public Stage Last => Stages[Stages.Length - 1];

        /* A line of the text that's this course's own: the cube's are as they always were (lesson.3), another's have its
           name after the first word (lesson.two.3). */
        public string Key(string key) => name.Length == 0 ? key : key.Insert(key.IndexOf('.') + 1, name + ".");
        public string Key(string key, int lesson) => Key(key + "." + lesson);
        /* what a card or a step says, for the line of that kind: first.hold is card.first.hold, two.first.hold is
           card.two.first.hold */
        public string Own(string say) => name.Length == 0 ? say : name + "." + say;

        public static Course Of(Puzzle puzzle) => All.First(course => course.Puzzle == puzzle);
        public static Course Of(Stage stage) => All.First(course => course.Stages.Contains(stage));
    }
}
