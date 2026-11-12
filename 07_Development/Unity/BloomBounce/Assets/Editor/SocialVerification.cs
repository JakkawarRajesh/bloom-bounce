using System;
using System.IO;
using System.Linq;
using BloomBounce.Core;
using UnityEditor;
using UnityEngine;

namespace BloomBounce.Editor
{
    public static class SocialVerification
    {
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        [MenuItem("Bloom Bounce/7. Verify challenges and reminders")]
        public static void RunAll()
        {
            var levels = JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Levels").text).levels;
            int index; string error;
            foreach (var level in levels) {
                string code = FriendChallenges.Code(level);
                Require(FriendChallenges.TryRead(code, levels, out index, out error) && levels[index].id == level.id, "Every garden code round-trips.");
                Require(FriendChallenges.TryRead("  " + code.ToLowerInvariant() + "  ", levels, out index, out error), "Pasted lowercase codes work.");
                string damaged = code.Substring(0, code.Length - 1) + (code.EndsWith("0") ? "1" : "0");
                Require(!FriendChallenges.TryRead(damaged, levels, out index, out error), "Typo rejected.");
                string changedRevision = code.Replace("-" + level.revision + "-", "-" + (level.revision + 1) + "-");
                Require(!FriendChallenges.TryRead(changedRevision, levels, out index, out error), "Different board revision rejected.");
            }
            foreach (string bad in new[] { null, "", " ", "BB1-999-4-ABCDEF", "https://anything.example", "BB2-01-4-ABCDEF", new string('A', 200) })
                Require(!FriendChallenges.TryRead(bad, levels, out index, out error), "Malformed or unsupported code rejected.");
            var game = new Campaign(levels);
            game.data.earned.Add(levels[0].id);
            game.Select(1);
            var path = new Solver(levels[1]).Solve(game.State).path;
            game.Play(path[0]);
            string otherMoves = JsonUtility.ToJson(game.Current);
            game.StartChallenge(0);
            Require(game.Current.moves.Count == 0 && game.State.outcome == "playing" && game.data.earned.Contains(levels[0].id), "Replay challenge resets the board but retains charm.");
            Require(JsonUtility.ToJson(game.data.progress[1]) == otherMoves, "Challenge preserves other attempts.");
            game.StartChallenge(1);
            Require(game.Current.moves.Count == 0 && game.Current.hint == 0, "Unfinished challenge begins fresh.");
            int active = game.data.active;
            Require(!game.StartChallenge(-1) && !game.StartChallenge(levels.Length) && game.data.active == active, "Invalid challenge cannot change progress.");

            var legacy = new Campaign(levels, JsonUtility.FromJson<SaveData>("{\"schema\":1,\"settingsVersion\":1,\"active\":2,\"music\":false}"));
            Require(!legacy.data.gardenReminders && legacy.data.reminderHour == 18 && !legacy.data.music && legacy.data.active == 2, "Older saves migrate with reminders off.");
            Require(GardenReminderPlan.Create(legacy, DateTime.Now).Count == 0, "Opt-in required.");
            legacy.data.gardenReminders = true;
            foreach (var now in new[] { new DateTime(2026, 12, 31, 23, 59, 0), new DateTime(2026, 11, 1, 5, 0, 0), new DateTime(2026, 11, 1, 18, 30, 0) })
                foreach (int hour in GardenReminderPlan.Hours) {
                    legacy.data.reminderHour = hour;
                    var reminders = GardenReminderPlan.Create(legacy, now);
                    Require(reminders.Count == 2 && reminders.Select(r => r.id).Distinct().Count() == 2, "Two unique one-shot reminders.");
                    Require(reminders[0].when >= now.AddHours(24) && reminders[1].when == reminders[0].when.AddDays(2), "No immediate reminder, no daily spam.");
                    Require(reminders.All(r => r.when.Hour == hour && r.levelNumber == 1), "Preferred daytime and actual unfinished level.");
                }
            legacy.data.earned.AddRange(levels.Take(3).Select(b => b.id));
            Require(GardenReminderPlan.Create(legacy, DateTime.Now).All(r => r.levelNumber == 4), "Completing 1-3 suggests 4.");
            legacy.data.reminderHour = 3;
            Require(GardenReminderPlan.Create(legacy, DateTime.Now).All(r => r.when.Hour == 18), "Damaged time preference falls back to evening.");
            legacy.data.earned = levels.Select(b => b.id).ToList();
            Require(GardenReminderPlan.Create(legacy, DateTime.Now).Count == 0, "All-complete campaign does not get unfinished-level reminders.");
            var reloaded = new Campaign(levels, JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(legacy.data)));
            Require(reloaded.data.gardenReminders && reloaded.data.reminderHour == 18 && reloaded.data.earned.Count == levels.Length, "Settings survive save migration and restore.");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/social-verification.txt", "PASSED\n" + DateTime.UtcNow.ToString("O") + "\n24 codes, typo/version rejection, fresh challenge attempts, save migration, two-reminder cap, daytime selection, next unfinished garden, all-complete pause.\nNative device delivery/share sheet must also be tested on phones.");
            Debug.Log("BLOOM SOCIAL CHECKS PASSED");
        }
    }
}
