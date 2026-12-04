using System;
using System.Collections.Generic;
using System.Linq;

namespace BloomBounce.Core
{
    public enum FirstTry { Open, Recorded, Unavailable }
    [Serializable] public class Progress
    {
        public string id;
        public int revision, hint;
        public List<string> moves = new List<string>();
        public FirstTry firstTry;
        public int gardenRating;
        public PlayMetrics attempt = new PlayMetrics();
    }
    [Serializable] public class SaveData
    {
        public int schema = 1, active;
        public long cloudSequence;
        public bool reducedMotion, sound = true;
        public int settingsVersion;
        public bool gardenReminders;
        public int reminderHour = 18;
        public bool music = true, voice = true, vibration = true;
        public bool masteryEnabled;
        public int journalVersion;
        public List<string> cards = new List<string>(), unopenedCards = new List<string>();
        public List<string> earned = new List<string>();
        public List<Progress> progress = new List<Progress>();
    }
    public sealed class Campaign
    {
        public readonly Level[] levels;
        public SaveData data;
        public Level Board => levels[data.active];
        // The constructor normalizes progress into catalog order, including old saves.
        public Progress Current => data.progress[data.active];
        public GameState State => Rules.Replay(Board, Current.moves);
        public bool IsCompleted(int index) => index >= 0 && index < levels.Length && data.earned.Contains(levels[index].id);
        // A saved completion remains replayable, including saves from the old unrestricted picker.
        // New gardens unlock in order; future attempts are retained but cannot bypass that order.
        public bool IsUnlocked(int index) => index >= 0 && index < levels.Length &&
            (IsCompleted(index) || NextUnfinished < 0 || index <= NextUnfinished);
        public int NextUnfinished => Array.FindIndex(levels, level => !data.earned.Contains(level.id));
        public int? GardenIQ
        {
            get
            {
                var results = data.progress.Where(p => p.firstTry == FirstTry.Recorded);
                return results.Any() ? PuzzleMastery.Round(results.Average(p => p.gardenRating)) : (int?)null;
            }
        }
        public Campaign(Level[] levels, SaveData saved = null)
        {
            this.levels = levels;
            if (levels == null || levels.Length == 0 || levels.Select(b => b.id).Distinct().Count() != levels.Length) throw new ArgumentException("Invalid level catalog.");
            foreach (var level in levels) { var errors = Rules.Validate(level); if (errors.Count > 0) throw new ArgumentException(level.id + ": " + string.Join(" ", errors)); }
            bool existing = saved != null && saved.schema == 1;
            data = existing ? saved : new SaveData { masteryEnabled = true };
            bool migrate = existing && data.journalVersion < 1;
            var knownFriends = new HashSet<string>(levels.SelectMany(b => b.pets.Select(p => Pet.GardenName(p.id, b.number))));
            data.cards = (data.cards ?? new List<string>()).Where(knownFriends.Contains).Distinct().ToList();
            data.unopenedCards = (data.unopenedCards ?? new List<string>()).Where(data.cards.Contains).Distinct().ToList();
            // Existing players keep their sound preference and their entire campaign.
            if (data.settingsVersion < 1)
            {
                data.music = data.voice = data.sound;
                data.vibration = true;
                data.settingsVersion = 1;
            }
            if (data.settingsVersion < 2) { data.gardenReminders = false; data.reminderHour = 18; data.settingsVersion = 2; }
            data.reminderHour = GardenReminderPlan.ValidHour(data.reminderHour);
            data.active = Math.Max(0, Math.Min(levels.Length - 1, data.active));
            data.earned = (data.earned ?? new List<string>()).Where(id => levels.Any(b => b.id == id)).Distinct().ToList();
            var old = data.progress ?? new List<Progress>(); data.progress = new List<Progress>();
            foreach (var b in levels)
            {
                var p = old.FirstOrDefault(v => v != null && v.id == b.id);
                bool missingHistory = p != null && !migrate && (p.attempt == null ||
                    (p.firstTry == FirstTry.Open && p.attempt.moves < (p.moves?.Count ?? 0)));
                if (p != null && (missingHistory || (p.attempt != null && !p.attempt.IsValid) ||
                    !Enum.IsDefined(typeof(FirstTry), p.firstTry) || p.gardenRating < 0 || p.gardenRating > 100))
                {
                    // Exclude damaged history before a revision migration can reset its counters.
                    p.firstTry = FirstTry.Unavailable;
                    p.gardenRating = 0;
                    p.attempt = new PlayMetrics();
                }
                var replay = p != null && p.revision == b.revision ? Rules.Replay(b, p.moves) : null;
                if (replay == null)
                {
                    var fresh = new Progress { id = b.id, revision = b.revision };
                    if (p != null)
                    {
                        fresh.firstTry = p.firstTry == FirstTry.Open && (p.moves?.Count > 0 || p.attempt?.moves > 0 || p.attempt?.hints > 0)
                            ? FirstTry.Unavailable : p.firstTry;
                        fresh.gardenRating = p.gardenRating;
                    }
                    p = fresh;
                    replay = Rules.Initial(b);
                }
                p.attempt = p.attempt ?? new PlayMetrics();
                p.hint = Math.Max(0, Math.Min(3, p.hint)); data.progress.Add(p);
                if (replay.outcome == "won" && !data.earned.Contains(b.id)) data.earned.Add(b.id);
                if (migrate)
                {
                    var owners = data.earned.Contains(b.id) ? b.pets.Select(pet => pet.id) : replay.saved;
                    foreach (var id in owners) AwardCard(b, id, false);
                    p.attempt = new PlayMetrics();
                    if (p.moves.Count > 0 || p.hint != 0) p.firstTry = FirstTry.Unavailable;
                }
            }
            // A previous build allowed retries without recording which run came first.
            // Even its first unfinished unlocked level may already have been restarted.
            if (migrate)
                for (int i = 0; i < levels.Length; i++)
                    if (IsUnlocked(i)) data.progress[i].firstTry = FirstTry.Unavailable;
            data.journalVersion = 1;
        }
        void AwardCard(Level board, string id, bool reveal)
        {
            string name = Pet.GardenName(id, board.number);
            if (data.cards.Contains(name)) return;
            data.cards.Add(name);
            if (reveal) data.unopenedCards.Add(name);
        }
        public bool Select(int index)
        {
            if (!IsUnlocked(index)) return false;
            data.active = index;
            // Completion is permanent; the board is only the current attempt.
            // Choosing a completed level always starts a fresh replay, even after an unfinished replay.
            if (IsCompleted(index)) Retry();
            return true;
        }
        public bool StartChallenge(int index)
        {
            if (!Select(index)) return false;
            // Opening an untouched challenge is the player's first play of that garden.
            if (!IsCompleted(index) && (Current.moves.Count > 0 || Current.attempt.moves > 0 || Current.hint != 0 || Current.attempt.hints > 0))
                Retry();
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
            if (!IsUnlocked(data.active)) return null;
            var s = State; var next = Rules.Step(Board, s, id);
            if (ReferenceEquals(next, s)) return null;
            Current.moves.Add(id); Current.hint = 0;
            foreach (string owner in next.saved.Except(s.saved)) AwardCard(Board, owner, true);
            if (!data.masteryEnabled && Current.firstTry == FirstTry.Open) Current.firstTry = FirstTry.Unavailable;
            if (Current.firstTry == FirstTry.Open) Current.attempt.moves++;
            if (next.outcome != "playing") RecordFirstTry(next);
            if (next.outcome == "won" && !data.earned.Contains(Board.id)) data.earned.Add(Board.id);
            return next;
        }
        public void Undo()
        {
            if (Current.moves.Count > 0)
            {
                Current.moves.RemoveAt(Current.moves.Count - 1);
                if (data.masteryEnabled && Current.firstTry == FirstTry.Open) Current.attempt.undos++;
            }
            Current.hint = 0;
        }
        public void Retry()
        {
            if (Current.firstTry == FirstTry.Open)
            {
                if (Current.attempt.moves > 0 || Current.attempt.hints > 0) RecordFirstTry(State);
                else Current.firstTry = FirstTry.Unavailable;
            }
            Current.moves.Clear();
            Current.hint = 0;
        }
        void RecordFirstTry(GameState result)
        {
            if (!data.masteryEnabled || Current.firstTry != FirstTry.Open || Board.optimalMoves <= 0) return;
            var quality = new PuzzleMastery(Board.optimalMoves, Current.attempt);
            Current.gardenRating = PuzzleMastery.Round(quality.Score * result.saved.Count / (double)Board.pets.Length);
            Current.firstTry = FirstTry.Recorded;
        }
        public void SetMasteryEnabled(bool enabled)
        {
            if (data.masteryEnabled == enabled) return;
            data.masteryEnabled = enabled;
            if (!enabled)
                foreach (var p in data.progress.Where(p => p.firstTry == FirstTry.Open && (p.attempt.seconds > 0 || p.attempt.hints > 0 || p.attempt.moves > 0)))
                    p.firstTry = FirstTry.Unavailable;
        }
        public void RevealHint()
        {
            if (!data.masteryEnabled && Current.firstTry == FirstTry.Open) Current.firstTry = FirstTry.Unavailable;
            if (data.masteryEnabled && Current.firstTry == FirstTry.Open && Current.hint != 3) Current.attempt.hints++;
            Current.hint = 3;
        }
        public void CountActiveTime(double seconds)
        {
            if (!data.masteryEnabled || Current.firstTry != FirstTry.Open || seconds <= 0 ||
                double.IsNaN(seconds) || double.IsInfinity(seconds)) return;
            Current.attempt.seconds = Math.Min(double.MaxValue, Current.attempt.seconds + seconds);
        }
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
