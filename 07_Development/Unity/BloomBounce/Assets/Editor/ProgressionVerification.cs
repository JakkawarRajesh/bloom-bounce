using System;
using System.Linq;
using BloomBounce.Core;
using UnityEditor;
using UnityEngine;
namespace BloomBounce.Editor
{
    public static class ProgressionVerification
    {
        [MenuItem("Bloom Bounce/Verify sequential level access")]
        public static void RunAll()
        {
            var levels = JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Levels").text).levels;
            var game = new Campaign(levels);
            Check(game.IsUnlocked(0) && Enumerable.Range(1, levels.Length - 1).All(i => !game.IsUnlocked(i)), "New save starts with level one only.");
            for (int index = 0; index < levels.Length; index++)
            {
                string before = JsonUtility.ToJson(game.data);
                Check(!game.Select(-1) && !game.StartChallenge(levels.Length), "Invalid entry points rejected.");
                if (index + 1 < levels.Length) Check(!game.Select(index + 1) && !game.StartChallenge(index + 1), "Future selection and challenge are locked.");
                Check(before == JsonUtility.ToJson(game.data), "Rejected access never changes the current attempt.");
                Check(game.Select(index), "Reached level is selectable.");
                foreach (string bud in new Solver(game.Board).Solve(game.State).path) game.Play(bud);
                Check(game.IsCompleted(index), "Completion saved.");
                if (index + 1 < levels.Length) Check(game.IsUnlocked(index + 1), "Completion unlocks exactly the next garden.");
                if (index + 2 < levels.Length) Check(!game.IsUnlocked(index + 2), "Unplayed gardens beyond the next remain locked.");
                game = new Campaign(levels, JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(game.data)));
                game.ResumeOnLaunch();
                Check(game.data.active == Math.Min(index + 1, levels.Length - 1), "Saved completion resumes next garden.");
            }
            Check(game.StartChallenge(0) && game.Current.moves.Count == 0 && game.State.outcome == "playing" && game.data.earned.Count == levels.Length, "Completed challenge replays fresh and preserves charms.");
            var old = new Campaign(levels, new SaveData { active = 20, earned = new System.Collections.Generic.List<string> { levels[20].id } });
            Check(old.IsUnlocked(20) && !old.IsUnlocked(19) && !old.IsUnlocked(21), "Old nonsequential completions remain replayable without opening unearned neighbors.");
            old.ResumeOnLaunch(); Check(old.data.active == 0, "Legacy saves resume first unfinished garden.");
            CheckMastery(levels);
            System.IO.Directory.CreateDirectory("Logs");
            System.IO.File.WriteAllText("Logs/progression-verification.txt", "PASS: all 24 unlocks, blocked selection/challenge, unchanged attempts, reload, replay and legacy completion compatibility. " + DateTime.UtcNow.ToString("o"));
            Debug.Log("BLOOM PROGRESSION PASSED");
        }
        static void CheckMastery(Level[] levels)
        {
            var game = new Campaign(levels);
            var route = new Solver(game.Board).Solve(game.State).path;
            game.RevealHint(); game.RevealHint();
            game.Play(route[0]); game.Undo(); game.Undo();
            game.CountActiveTime(12);
            game = new Campaign(levels, JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(game.data)));
            foreach (var move in route) game.Play(move);
            Check(game.GardenIQ == 93 && game.Current.attempt.hints == 1 && game.Current.attempt.undos == 1, "A complete measured first run survives reload.");
            game.StartChallenge(0);
            foreach (var move in route) game.Play(move);
            Check(game.GardenIQ == 93 && game.data.cards.SequenceEqual(new[]{"Pip"}) && game.data.unopenedCards.Count == 1, "A replay cannot revise the rating or duplicate the card.");
            game.Select(1); game.Play(new Solver(game.Board).Solve(game.State).path[0]);
            game.Retry(); int? banked = game.GardenIQ;
            foreach (var move in new Solver(game.Board).Solve(game.State).path) game.Play(move);
            Check(banked == game.GardenIQ && game.Current.firstTry == FirstTry.Recorded, "Restart seals the original attempt.");
            var old = new SaveData { earned = { levels[0].id } };
            var migrated = new Campaign(levels, old);
            Check(migrated.data.cards.Contains("Pip") && migrated.data.unopenedCards.Count == 0 && migrated.GardenIQ == null &&
                migrated.data.progress[1].firstTry == FirstTry.Unavailable && migrated.data.progress[2].firstTry == FirstTry.Open, "Old completions restore cards without converting unknown replay data.");

            var pair = new Level {
                id="home-arrival", number=3, size=4, optimalMoves=2,
                pets=new[]{ new Pet{id="Nori",x=1,y=1,home=new Point(2,1)}, new Pet{id="Pip",x=1,y=3,home=new Point(2,3)} },
                buds=new[]{ new Bud{id="A",x=0,y=1}, new Bud{id="B",x=0,y=3} },
                rocks=new Point[0], ponds=new Pond[0], lilies=new Point[0], currents=new Current[0]
            };
            var partial = new Campaign(new[]{pair});
            Check(partial.Play("A").outcome == "playing" && partial.data.cards.SequenceEqual(new[]{"Nori"}) && !partial.IsCompleted(0), "A single homecoming earns the card immediately.");
            partial.Retry();
            Check(partial.GardenIQ == 50, "One of two friends home banks partial credit on restart.");
            partial.Play("A"); partial.Play("B");
            Check(partial.GardenIQ == 50 && partial.data.unopenedCards.SequenceEqual(new[]{"Nori","Pip"}), "Replay can award a new friend while keeping the original rating.");
            var loss = new Campaign(levels);
            foreach (var move in new[] { "B", "E", "C" }) loss.Play(move);
            Check(loss.State.outcome == "failed" && loss.GardenIQ == 0, "Level 1 loss before reaching home locks zero.");
            loss.Undo(); loss.Retry();
            foreach (var move in route) loss.Play(move);
            Check(loss.GardenIQ == 0 && loss.IsCompleted(0), "Undo, retry and a subsequent win preserve the first loss.");
            var slower = new Campaign(levels);
            slower.CountActiveTime(2 * PuzzleMastery.SecondsPerMove * slower.Board.optimalMoves);
            foreach (var move in route) slower.Play(move);
            Check(slower.GardenIQ == 95, "At twice the full-pace target a perfect route earns 95.");
            var invalidTime = new Campaign(levels);
            invalidTime.CountActiveTime(double.NaN); invalidTime.CountActiveTime(double.PositiveInfinity); invalidTime.CountActiveTime(-1);
            Check(invalidTime.Current.attempt.seconds == 0, "Invalid clock samples cannot poison a rating.");
            foreach (int shortest in new[] { 1, 3, 12, 20 })
            {
                int best = new PuzzleMastery(shortest, new PlayMetrics { moves = shortest }).Score;
                Check(best == 100, "Every verified route length has the same maximum rating.");
                for (int penalty = 1; penalty <= 100; penalty++)
                {
                    var run = new PlayMetrics { moves = shortest + penalty, undos = penalty, hints = penalty, seconds = shortest * 30.0 * penalty };
                    int score = new PuzzleMastery(shortest, run).Score;
                    Check(score >= 0 && score <= best, "More help and time never improve the score.");
                    best = score;
                }
            }
            foreach (var broken in new[] { new PlayMetrics { hints = -1 }, new PlayMetrics { undos = 2, moves = 1 }, new PlayMetrics { seconds = double.NaN } })
            {
                var damaged = new Campaign(levels); damaged.Current.attempt = broken;
                damaged = new Campaign(levels, damaged.data);
                Check(damaged.GardenIQ == null && damaged.Current.firstTry == FirstTry.Unavailable, "Corrupt metrics are excluded without granting another rated try.");
            }
            var badScore = new Campaign(levels); badScore.Current.firstTry = FirstTry.Recorded; badScore.Current.gardenRating = 180;
            Check(new Campaign(levels, badScore.data).GardenIQ == null, "Out-of-range stored score is not displayed or averaged.");
            var missingStats = new Campaign(levels); missingStats.Play(route[0]); missingStats.Current.attempt = null;
            missingStats = new Campaign(levels, missingStats.data);
            Check(missingStats.Current.firstTry == FirstTry.Unavailable && missingStats.Current.moves.Count == 1, "Missing statistics retain the board without inventing a new rated attempt.");
            var undercount = new Campaign(levels); undercount.Play(route[0]); undercount.Current.attempt.moves = 0;
            Check(new Campaign(levels, undercount.data).Current.firstTry == FirstTry.Unavailable, "Missing move counts cannot improve the rating.");
            var revised = new Campaign(levels); revised.Current.attempt.hints = -1; revised.Current.revision--;
            Check(new Campaign(levels, revised.data).Current.firstTry == FirstTry.Unavailable, "A level revision cannot erase corrupt statistics and grant a new first try.");
            var legacyRows = new SaveData { earned = { levels[0].id } };
            foreach (var level in levels) legacyRows.progress.Add(new BloomBounce.Core.Progress { id = level.id, revision = level.revision, attempt = null });
            var legacyFuture = new Campaign(levels, legacyRows);
            Check(legacyFuture.data.progress[1].firstTry == FirstTry.Unavailable && legacyFuture.data.progress[2].firstTry == FirstTry.Open,
                "Pre-rating saves with no metric fields keep never-reached future gardens eligible.");
        }
        static void Check(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
