using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BloomBounce.Core;
using UnityEditor;
using UnityEngine;
using Point = BloomBounce.Core.Point;

namespace BloomBounce.Editor
{
    public static class NativeVerification
    {
        [Serializable] class Oracle { public int rulesVersion, revision; public Case[] cases; public ExpectedSolution[] solutions; }
        [Serializable] class Case { public int level; public string[] moves; public string bud, hash; public bool changed; }
        [Serializable] class ExpectedSolution { public int level, min; public long count; public string[] path; }
        [Serializable] class Report { public bool passed; public string unityVersion, checkedUtc; public int levels, comparedInputs, comparedTransitions; public string[] checks; }
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static string Position(Point p) => p == null ? "" : p.Key;
        static string List(IEnumerable<string> values) => string.Join(",", values.OrderBy(v => v, StringComparer.Ordinal));
        static string Pets(IEnumerable<Pet> pets) => string.Join(";", pets.OrderBy(p => p.id, StringComparer.Ordinal).Select(p => p.id + ":" + p.Key));
        static string Bad(IEnumerable<Failure> values) => string.Join(";", values.Select(v => string.Join("~", v.id, v.x, v.y, v.phase, v.reason)));
        static string Signature(GameState s) => string.Join("|", Pets(s.pets), List(s.used), List(s.watered), List(s.saved), List(s.sunk), s.outcome, s.reason, Bad(s.bad),
            string.Join(";", s.events.Select(e => string.Join("~", e.type ?? "", e.phase ?? "", e.id ?? "", Position(e.from), Position(e.to), e.x.ToString(), e.y.ToString()))),
            string.Join(";", s.frames.Select(f => string.Join("^", f.phase, Pets(f.pets), List(f.saved), List(f.sunk), Bad(f.bad)))));
        static string Hash(string value) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "").ToLowerInvariant(); }
        static Level Clone(Level b) => JsonUtility.FromJson<Level>(JsonUtility.ToJson(b));

        [MenuItem("Bloom Bounce/2. Verify native gameplay")]
        public static void RunAll()
        {
            var levels = JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Levels").text).levels;
            var oracle = JsonUtility.FromJson<Oracle>(File.ReadAllText("Assets/Editor/Fixtures/reference.json"));
            Require(oracle.rulesVersion == 7 && oracle.revision == 4, "Rules v7 requires a freshly exported reference fixture. Regenerate it when the full testing pass is approved.");
            Require(levels.Length == 24, "All twenty-four levels.");
            int changed = 0, checkedInputs = 0;
            Directory.CreateDirectory("Logs");
            var replayCache = new Dictionary<string, GameState>();
            foreach (var test in oracle.cases)
            {
                var b = levels[test.level - 1];
                string historyKey = test.level + "|" + string.Join(",", test.moves);
                GameState before;
                if (!replayCache.TryGetValue(historyKey, out before)) { before = Rules.Replay(b, test.moves); replayCache[historyKey] = before; }
                Require(before != null, "Oracle history replays.");
                if (++checkedInputs % 2000 == 0) File.WriteAllText("Logs/native-verification-progress.txt", checkedInputs + " / " + oracle.cases.Length);
                string immutable = Signature(before); var after = Rules.Step(b, before, test.bud);
                Require(Signature(before) == immutable, "Input state must not mutate.");
                Require(!ReferenceEquals(after, before) == test.changed, "Usability matches browser.");
                Require(Hash(Signature(after)) == test.hash, "Browser parity failed: level " + test.level + " / " + string.Join(",", test.moves) + " / " + test.bud);
                if (test.changed) changed++;
                var reversed = before.Clone(); reversed.pets.Reverse();
                Require(Rules.Key(Rules.Step(b, reversed, test.bud)) == Rules.Key(after), "Friend ordering must not affect movement.");
            }
            foreach (var expected in oracle.solutions)
            {
                var b = levels[expected.level - 1]; Require(Rules.Validate(b).Count == 0, "Validate authored board.");
                var solution = new Solver(b).Solve(Rules.Initial(b));
                Require(solution.count == expected.count && solution.min == expected.min, "All winning routes match browser.");
                Require(b.optimalMoves == solution.min, "Mastery uses the verified shortest route.");
                Require(Rules.Replay(b, expected.path).outcome == "won", "Reference solution wins.");
                if (b.ponds.Length > 0)
                {
                    foreach (int i in Enumerable.Range(0, b.ponds.Length)) { var v = Clone(b); v.ponds[i].waters = null; Require(new Solver(v).Solve(Rules.Initial(v)).count == 0, "Each pond water link required."); }
                    var v2 = Clone(b); v2.ponds = new Pond[0]; v2.lilies = new Point[0]; Require(new Solver(v2).Solve(Rules.Initial(v2)).count == 0, "Pond is required.");
                }
                if (b.rocks.Length > 0) { var v = Clone(b); v.rocks = new Point[0]; Require(new Solver(v).Solve(Rules.Initial(v)).count == 0, "Rock required."); }
                if (b.lilies.Length > 0) { var v = Clone(b); v.lilies = new Point[0]; Require(new Solver(v).Solve(Rules.Initial(v)).count == 0, "Lily required."); }
                if (b.currents.Length > 0) { var v = Clone(b); v.currents = new Current[0]; Require(new Solver(v).Solve(Rules.Initial(v)).count == 0, "Current required."); }
            }
            var campaign = new Campaign(levels);
            foreach (var expected in oracle.solutions)
            {
                campaign.Select(expected.level - 1); foreach (string bud in expected.path) campaign.Play(bud);
                Require(campaign.State.outcome == "won", "Campaign win.");
                campaign.Undo(); Require(campaign.data.earned.Contains(campaign.Board.id), "Undo retains charm.");
                campaign.Play(expected.path.Last()); Require(campaign.data.earned.Count(id => id == campaign.Board.id) == 1, "Reward is idempotent.");
            }
            Require(campaign.data.earned.Count == levels.Length, "Complete collection.");
            var legacy = JsonUtility.FromJson<SaveData>("{\"schema\":1,\"sound\":false,\"active\":2}");
            var migrated = new Campaign(levels, legacy);
            Require(!migrated.data.sound && !migrated.data.music && !migrated.data.voice && migrated.data.vibration && migrated.data.active == 2, "Legacy sound preference migrates without resetting the level.");
            campaign.data.music = false; campaign.data.voice = false; campaign.data.vibration = false;
            var settingsRoundTrip = new Campaign(levels, JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(campaign.data)));
            Require(!settingsRoundTrip.data.music && !settingsRoundTrip.data.voice && !settingsRoundTrip.data.vibration && settingsRoundTrip.data.sound && settingsRoundTrip.data.earned.Count == levels.Length, "Independent preferences survive JSON round-trip with all charms.");
            var saved = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(campaign.data)); saved.progress[0].moves = new List<string> { "invalid" };
            var restored = new Campaign(levels, saved); Require(restored.data.earned.Count == levels.Length && restored.data.progress[0].moves.Count == 0 && restored.State.outcome == "won", "Isolate corrupt level history, retain other history and charms.");
            restored.Retry(); Require(restored.data.earned.Count == levels.Length && restored.Current.moves.Count == 0, "Retry retains collection.");
            saved = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(campaign.data)); saved.progress[0].revision--; Require(new Campaign(levels, saved).data.progress[0].moves.Count == 0, "Reset incompatible puzzle revision.");
            string folder = Path.Combine("Logs", "save-test-" + Guid.NewGuid().ToString("N"));
            var store = new SaveStore(folder); Require(store.Write(campaign.data), "Write first save slot.");
            campaign.Select(0); campaign.Retry(); Require(store.Write(campaign.data), "Write alternate save slot.");
            Require(new Campaign(levels, new SaveStore(folder).Load()).Current.moves.Count == 0, "Restore latest save.");
            File.WriteAllText(Path.Combine(folder, "progress-0.json"), "interrupted write");
            var fallback = new Campaign(levels, new SaveStore(folder).Load()); Require(fallback.data.active == levels.Length - 1 && fallback.State.outcome == "won", "Recover previous complete slot after corruption.");
            VerifyResumeAndReplay(levels, oracle.solutions);
            foreach (string name in new[] { "pip", "nori", "pip-home", "nori-home", "rock", "pond", "lily", "bud", "flower", "thirsty" }) Require(ArtBank.Get(name).width == 512, "Decode " + name);
            if (!Application.isPlaying)
            {
                var previousTexture = ArtBank.Get("pip");
                UnityEngine.Object.DestroyImmediate(previousTexture);
                Require(ArtBank.Get("pip") != null && ArtBank.Get("pip").width == 512, "Recreate textures destroyed when leaving Play mode.");
            }
            TargetedRules();
            Directory.CreateDirectory("Logs");
            var report = new Report { passed = true, unityVersion = Application.unityVersion, checkedUtc = DateTime.UtcNow.ToString("O"), levels = levels.Length, comparedInputs = oracle.cases.Length, comparedTransitions = changed, checks = new[] { "Browser state, events and phase parity", "Input immutability", "Simultaneous order independence", "All solutions and required mechanics", "Campaign, undo, retry and rewards", "Save reload and interrupted-write recovery", "Finish 1–3 and reopen at 4; replay starts fresh and retains completion; unfinished attempts resume; all-complete launch stays playable", "Malformed history and revision migration", "Wrong-home and current regression", "Ten decoded art textures" } };
            File.WriteAllText("Logs/native-verification.json", JsonUtility.ToJson(report, true)); Debug.Log("BLOOM VERIFY PASSED: " + oracle.cases.Length + " inputs, " + changed + " transitions, 24 levels.");
        }
        static void VerifyResumeAndReplay(Level[] levels, ExpectedSolution[] solutions)
        {
            string folder = Path.Combine("Logs", "resume-test-" + Guid.NewGuid().ToString("N"));
            var journey = new Campaign(levels);
            var store = new SaveStore(folder);
            for (int i = 0; i < 3; i++)
            {
                journey.Select(i);
                foreach (string bud in solutions.First(s => s.level == i + 1).path)
                {
                    journey.Play(bud);
                    Require(store.Write(journey.data), "Every committed move is durable.");
                }
            }
            Require(journey.data.active == 2 && journey.State.outcome == "won", "Fixture closes before the next-level animation.");
            var reopened = new Campaign(levels, new SaveStore(folder).Load()); reopened.ResumeOnLaunch();
            Require(reopened.data.active == 3 && reopened.State.outcome == "playing" && reopened.Current.moves.Count == 0, "After completing 1–3, reopen directly at level 4.");
            Require(reopened.data.earned.Count == 3 && Enumerable.Range(0, 3).All(reopened.IsCompleted), "Completed-level records survive reopening.");
            string firstFourthMove = solutions.First(s => s.level == 4).path[0];
            reopened.Play(firstFourthMove);
            store = new SaveStore(folder); store.Load(); Require(store.Write(reopened.data), "Save an unfinished level 4.");
            var unfinished = new Campaign(levels, new SaveStore(folder).Load()); unfinished.ResumeOnLaunch();
            Require(unfinished.data.active == 3 && unfinished.Current.moves.SequenceEqual(new[] { firstFourthMove }), "Unfinished level resumes its saved move history.");
            unfinished.Select(0);
            Require(unfinished.Current.moves.Count == 0 && unfinished.Current.hint == 0 && unfinished.State.outcome == "playing" && unfinished.data.earned.Count == 3, "Completed level selection starts fresh without clearing its completion.");
            unfinished.Play(solutions.First(s => s.level == 1).path[0]); unfinished.Current.hint = 2;
            unfinished.Select(0);
            Require(unfinished.Current.moves.Count == 0 && unfinished.Current.hint == 0 && unfinished.IsCompleted(0), "Selecting the same completed level restarts even an unfinished replay.");
            Require(store.Write(unfinished.data), "Save while replaying an old completed level.");
            var afterReplay = new Campaign(levels, new SaveStore(folder).Load()); afterReplay.ResumeOnLaunch();
            Require(afterReplay.data.active == 3 && afterReplay.Current.moves.SequenceEqual(new[] { firstFourthMove }) && afterReplay.data.earned.Count == 3, "Closing an old replay resumes the main journey with completion and partial progress intact.");
            var allDone = new Campaign(levels);
            foreach (var solution in solutions)
            {
                allDone.Select(solution.level - 1);
                foreach (var bud in solution.path) allDone.Play(bud);
            }
            allDone.ResumeOnLaunch();
            Require(allDone.NextUnfinished == -1 && allDone.data.earned.Count == levels.Length && allDone.data.active == levels.Length - 1 && allDone.State.outcome == "playing" && allDone.Current.moves.Count == 0, "All-complete launch offers a fresh final-level replay, never beyond the catalog.");
        }
        static void TargetedRules()
        {
            var b = new Level { size = 5, buds = new[] { new Bud { id = "A", x = 1, y = 2 } }, pets = new[] { new Pet { id = "Pip", x = 2, y = 2, home = new Point(4, 0) }, new Pet { id = "Nori", x = 4, y = 4, home = new Point(3, 2) } }, rocks = new Point[0], ponds = new Pond[0], lilies = new Point[0], currents = new Current[0] };
            var s = Rules.Initial(b); s.saved.Add("Nori"); var n = Rules.Step(b, s, "A"); Require(n.outcome == "failed" && n.reason.Contains("cannot enter Nori"), "Completed homes reject visitors.");
            b.pets[1].home = new Point(3, 1); b.currents = new[] { new Current { x = 3, y = 2, dir = "up" } }; n = Rules.Step(b, Rules.Initial(b), "A"); Require(n.bad.Any(v => v.phase == "drift"), "Current rejects foreign home.");
            b.pets = new[] { b.pets[0] }; b.currents = new[] { new Current { x = 3, y = 2, dir = "up" }, new Current { x = 3, y = 1, dir = "right" } }; n = Rules.Step(b, Rules.Initial(b), "A"); Require(Point.Same(n.pets[0], new Point(3, 1)), "Only one current step per turn.");
        }
    }
}
