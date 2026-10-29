using System;
using System.Collections.Generic;
using System.Linq;

namespace BloomBounce.Core
{
    [Serializable] public class Progress
    {
        public string id;
        public int revision, hint;
        public List<string> moves = new List<string>();
    }
    [Serializable] public class SaveData
    {
        public int schema = 1, active;
        public bool reducedMotion, sound = true;
        public int settingsVersion;
        public bool music = true, voice = true, vibration = true;
        public List<string> earned = new List<string>();
        public List<Progress> progress = new List<Progress>();
    }
    public sealed class Campaign
    {
        public readonly Level[] levels;
        public SaveData data;
        public Level Board => levels[data.active];
        public Progress Current => data.progress.First(p => p.id == Board.id);
        public GameState State => Rules.Replay(Board, Current.moves);
        public bool IsCompleted(int index) => index >= 0 && index < levels.Length && data.earned.Contains(levels[index].id);
        public int NextUnfinished => Array.FindIndex(levels, level => !data.earned.Contains(level.id));
        public Campaign(Level[] levels, SaveData saved = null)
        {
            this.levels = levels;
            if (levels == null || levels.Length == 0 || levels.Select(b => b.id).Distinct().Count() != levels.Length) throw new ArgumentException("Invalid level catalog.");
            foreach (var level in levels) { var errors = Rules.Validate(level); if (errors.Count > 0) throw new ArgumentException(level.id + ": " + string.Join(" ", errors)); }
            data = saved != null && saved.schema == 1 ? saved : new SaveData();
            // Existing players keep their sound preference and their entire campaign.
            if (data.settingsVersion < 1)
            {
                data.music = data.voice = data.sound;
                data.vibration = true;
                data.settingsVersion = 1;
            }
            data.active = Math.Max(0, Math.Min(levels.Length - 1, data.active));
            data.earned = (data.earned ?? new List<string>()).Where(id => levels.Any(b => b.id == id)).Distinct().ToList();
            var old = data.progress ?? new List<Progress>(); data.progress = new List<Progress>();
            foreach (var b in levels)
            {
                var p = old.FirstOrDefault(v => v != null && v.id == b.id && v.revision == b.revision);
                if (p == null || Rules.Replay(b, p.moves) == null) p = new Progress { id = b.id, revision = b.revision };
                p.hint = Math.Max(0, Math.Min(3, p.hint)); data.progress.Add(p);
                if (Rules.Replay(b, p.moves).outcome == "won" && !data.earned.Contains(b.id)) data.earned.Add(b.id);
            }
        }
        public bool Select(int index)
        {
            if (index < 0 || index >= levels.Length) return false;
            data.active = index;
            // Completion is permanent; the board is only the current attempt.
            // Choosing a completed level always starts a fresh replay, even after an unfinished replay.
            if (IsCompleted(index)) Retry();
            return true;
        }
        public void ResumeOnLaunch()
        {
            // The win is saved before its animation. This also covers closing during the celebration.
            int next = NextUnfinished;
            Select(next >= 0 ? next : data.active);
        }
        public GameState Play(string id)
        {
            var s = State; var next = Rules.Step(Board, s, id);
            if (ReferenceEquals(next, s)) return null;
            Current.moves.Add(id); Current.hint = 0;
            if (next.outcome == "won" && !data.earned.Contains(Board.id)) data.earned.Add(Board.id);
            return next;
        }
        public void Undo() { if (Current.moves.Count > 0) Current.moves.RemoveAt(Current.moves.Count - 1); Current.hint = 0; }
        public void Retry() { Current.moves.Clear(); Current.hint = 0; }
        public string RouteFeedback()
        {
            var solver = new Solver(Board);
            if (solver.Solve(State).count > 0) return "A route home still exists.";
            int lastGood = 0;
            for (int i = 0; i < Current.moves.Count; i++) if (solver.Solve(Rules.Replay(Board, Current.moves.Take(i))).count > 0) lastGood = i;
            int undo = Current.moves.Count - lastGood;
            return "No route remains after bloom " + Current.moves[lastGood] + ". Undo " + undo + (undo == 1 ? " bloom" : " blooms") + " to try another plan.";
        }
    }
}
