using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubewise.Cube
{
    /* What the coach would do next: a turn of a step, or a turn back if the child has lost the way. */
    public sealed class Hint
    {
        public Step Step;
        public Turn Turn;
        /* how many of the step's turns are done already */
        public int Done;
        public bool GoBack;
        /* the cube only has to be held another way before the step can go on: the turn isn't one of its own */
        public bool Hold => !GoBack && Turn.WholeCube && !Step.Turns[Done].WholeCube;
    }

    /* Follows a child who turns the cube as they like, through one stage or the whole cube, and can always say what's next.
       It keeps the last place from which everything before was still right (the anchor) and every sensible way on from it.
       A move breaks finished pieces halfway through, so while the child is somewhere along one of those ways, the coach
       goes on along it; anywhere else with the stages before still done it looks afresh; and if neither, they're lost,
       and it goes back turn by turn. Holding the cube another way never counts as a mistake. */
    public sealed class Coach
    {
        /* the cube before a turn (held the one chosen way), and as it's held to make the turn; the turn; and the step just
           before that says to hold it so, if there is one */
        sealed class Mark
        {
            public CubeState State, Held;
            public Step Step, Hold;
            public int Done;
            public Turn Turn;
        }
        sealed class Way { public readonly List<Mark> Marks = new List<Mark>(); public CubeState End; }

        readonly Stage? only, until;
        readonly List<(Turn turn, CubeState before)> history = new List<(Turn, CubeState)>();
        readonly List<Way> ways = new List<Way>();
        Stage anchorStage;
        const int FarAstray = 15;
        int astray;

        public CubeState State { get; private set; }
        public bool CanUndo => history.Count > 0;
        public bool Lost => !Finished && Along() == null;
        public Stage Stage => only ?? anchorStage;
        public readonly Course Course;
        public bool Finished => only.HasValue ? Teacher.Done(State, only.Value) : until.HasValue ? Teacher.Done(State, until.Value) : State.IsSolved;

        /* one stage only, or the whole cube if stage is null, as far as the end of until if that's given */
        public Coach(CubeState start, Stage? stage, Stage? until = null)
        {
            this.until = until;
            Course = Course.Of(start.Puzzle);
            State = start;
            only = stage;
            Anchor();
        }

        void Anchor()
        {
            anchorStage = only ?? Teacher.Current(State);
            ways.Clear();
            astray = 0;
            foreach (var option in Teacher.Options(State, anchorStage))
            {
                var way = new Way();
                var state = State;
                Step hold = null;
                foreach (var step in option)
                {
                    for (int done = 0; done < step.Turns.Count; done++)
                    {
                        var turn = step.Turns[done];
                        if (turn.WholeCube) hold = step;
                        else
                        {
                            way.Marks.Add(new Mark { State = state.Canonical(), Held = state, Step = step, Hold = done == 0 ? hold : null, Done = done, Turn = turn });
                            /* a half turn may be made either way round, so halfway the other way counts too */
                            if (done + 1 < step.Turns.Count && step.Turns[done + 1].Equals(turn) && (done == 0 || !step.Turns[done - 1].Equals(turn)))
                            {
                                var other = state.After(turn.Back);
                                way.Marks.Add(new Mark { State = other.Canonical(), Held = other, Step = step, Done = done + 1, Turn = turn.Back });
                            }
                        }
                        state = state.After(turn);
                    }
                    if (hold != step) hold = null;
                }
                way.End = state.Canonical();
                ways.Add(way);
            }
        }

        /* where the child is along a way, the one with the least left to do */
        Mark Along()
        {
            var now = State.Canonical();
            Mark best = null;
            int least = int.MaxValue;
            foreach (var way in ways)
                for (int index = way.Marks.Count - 1; index >= 0; index--)
                    if (way.Marks[index].State.Equals(now))
                    {
                        if (way.Marks.Count - index < least) { best = way.Marks[index]; least = way.Marks.Count - index; }
                        break;
                    }
            return best;
        }

        public void Make(Turn turn)
        {
            /* turning straight back is taking it back */
            if (history.Count > 0 && history[history.Count - 1].turn.Back.Equals(turn)) { Undo(); return; }
            history.Add((turn, State));
            State = State.After(turn);
            if (!turn.WholeCube) astray++;
            Look();
        }

        void Look()
        {
            var now = State.Canonical();
            if (Finished || history.Count == 0 || ways.Any(way => way.End.Equals(now))) { Anchor(); return; }
            if (Along() != null) { astray = 0; return; }
            bool stagesBefore = only.HasValue ? !(Course.Before(only.Value) is Stage before) || Teacher.Done(State, before)
                : Course.Index(Teacher.Current(State)) >= Course.Index(anchorStage);
            /* solving the whole cube, a child who has gone on for long after losing the way starts again from here, however
               early that is: nobody turns back twenty turns */
            if (stagesBefore || (!only.HasValue && astray > FarAstray)) Anchor();
        }

        /* takes back the last turn, and says the turn that does it */
        public Turn Undo()
        {
            var (turn, before) = history[history.Count - 1];
            history.RemoveAt(history.Count - 1);
            State = before;
            if (!turn.WholeCube && astray > 0) astray--;
            Look();
            return turn.Back;
        }

        /* null once finished */
        public Hint Next()
        {
            if (Finished) return null;
            var mark = Along();
            if (mark == null)
            {
                if (history.Count == 0) throw new InvalidOperationException($"no way on from {State}");
                return new Hint { GoBack = true, Turn = history[history.Count - 1].turn.Back };
            }
            /* how far round the whole cube has to go to be held as the way goes on */
            int quarters = 0;
            while (quarters < 4 && !State.After(new Turn('y', quarters)).Equals(mark.Held)) quarters++;
            if (quarters == 0 || quarters == 4) return new Hint { Step = mark.Step, Turn = mark.Turn, Done = mark.Done };
            var holding = Turn.Times('y', quarters);
            /* a hold may take two turns of the whole cube: with one of them made, one is left */
            return new Hint { Step = mark.Hold ?? mark.Step, Turn = holding[0], Done = mark.Hold != null ? Math.Max(0, mark.Hold.Turns.Count - holding.Count) : mark.Done };
        }
    }
}
