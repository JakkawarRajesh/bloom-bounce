using System;
using System.IO;
using System.Linq;
using BloomBounce.Core;
using UnityEditor;
using UnityEngine;
using Point = BloomBounce.Core.Point;
namespace BloomBounce.Editor
{
    public static class ExpansionVerification
    {
        static void Need(bool b, string text) { if (!b) throw new InvalidOperationException(text); }
        static Level Copy(Level b) => JsonUtility.FromJson<Level>(JsonUtility.ToJson(b));
        static Level Empty() => new Level { size = 6, buds = new Bud[0], pets = new[] { new Pet { id = "Pip", x = 0, y = 2, home = new Point(5, 5) }, new Pet { id = "Nori", x = 2, y = 1, home = new Point(0, 5) } }, rocks = new Point[0], ponds = new Pond[0], lilies = new Point[0], currents = new Current[0], gates = new Link[0], plates = new Link[0] };
        [MenuItem("Bloom Bounce/Verify chapter two")]
        public static void RunAll()
        {
            var levels = JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Levels").text).levels;
            Need(levels.Length == 24, "Full catalog");
            foreach (var b in levels.Skip(12))
            {
                Need(Rules.Validate(b).Count == 0, "Valid chapter two board");
                var c = Copy(b); foreach (var bud in c.buds) bud.bell = false;
                Need(new Solver(c).Solve(Rules.Initial(c)).count == 0, "Pull required at " + b.number);
                if (b.number >= 17) { c = Copy(b); c.plates = new Link[0]; Need(new Solver(c).Solve(Rules.Initial(c)).count == 0, "Leaf/gate required at " + b.number); }
                if (b.number >= 21) { c = Copy(b); foreach (var bud in c.buds) bud.echo = false; Need(new Solver(c).Solve(Rules.Initial(c)).count == 0, "Echo required at " + b.number); }
            }
            var prior = new Campaign(levels.Take(12).ToArray());
            for (int i = 0; i < 12; i++) { prior.Select(i); foreach (var id in new Solver(prior.Board).Solve(prior.State).path) prior.Play(id); }
            var restored = new Campaign(levels, JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(prior.data))); restored.ResumeOnLaunch();
            Need(restored.Board.number == 13 && restored.data.earned.Count == 12 && restored.Current.moves.Count == 0, "An old completed save opens the new chapter at 13.");
            Need(restored.data.progress.Take(12).All(p => p.revision == 4), "Original puzzle revisions preserved.");
            restored.Select(0); Need(restored.State.outcome == "playing" && restored.Current.moves.Count == 0 && restored.IsCompleted(0), "Old replays remain fresh.");
            int index; string error; var code = FriendChallenges.Code(levels[23]);
            Need(FriendChallenges.TryRead(code, levels, out index, out error) && index == 23, "New challenge code targets 24.");
            Need(!FriendChallenges.TryRead(code, levels.Take(12).ToArray(), out index, out error), "Old catalogs reject absent challenge levels.");
            foreach (var changed in levels.Where(b => new[] {17,21,22,23,24}.Contains(b.number)))
            {
                var previous = Copy(changed); previous.revision = 1;
                Need(changed.revision == 2 && !FriendChallenges.TryRead(FriendChallenges.Code(previous), levels, out index, out error), "Old water-gated challenge is rejected at " + changed.number);
                var save = new SaveData { active = changed.number - 1 };
                save.earned.Add(changed.id);
                save.progress.Add(new BloomBounce.Core.Progress { id = changed.id, revision = 1, hint = 2, moves = new System.Collections.Generic.List<string> {"A"} });
                var migrated = new Campaign(levels, save);
                Need(migrated.Current.revision == 2 && migrated.Current.moves.Count == 0 && migrated.Current.hint == 0 && migrated.IsCompleted(changed.number - 1), "Revised garden resets only the attempt and retains earned completion at " + changed.number);
                Need(!changed.buds.Any(v => v.bell && v.thirsty) && changed.ponds.All(p => changed.buds.Any(v => v.id == p.waters && Rules.NeedsWater(v))), "Only flowers receive water at " + changed.number);
            }

            var b0 = Empty(); b0.buds = new[] { new Bud { id = "A", x = 2, y = 2, bell = true } };
            var s = Rules.Step(b0, Rules.Initial(b0), "A");
            Need(s.pets[0].x == 1 && s.pets[0].y == 2 && Point.Same(s.pets[1], b0.pets[1]), "Bell pulls range two; adjacent friend stays.");
            b0.rocks = new[] { new Point(1, 2) }; s = Rules.Step(b0, Rules.Initial(b0), "A");
            Need(s.pets[0].x == 0 && s.used.Count == 1 && s.events.Any(e => e.type == "stop"), "Rock stops pull but spends bell.");

            b0 = Empty(); b0.pets = new[] { new Pet { id = "Pip", x = 2, y = 2, home = new Point(3, 3) } };
            b0.buds = new[] { new Bud { id = "A", x = 1, y = 2, echo = true }, new Bud { id = "B", x = 4, y = 2 }, new Bud { id = "C", x = 3, y = 1 } };
            s = Rules.Step(b0, Rules.Initial(b0), "A"); Need(!Rules.Spent(s, b0.buds[0]), "Half-open rose retains its final opening step.");
            s = Rules.Replay(b0, new[] { "A", "B", "A", "C" });
            Need(s != null && s.outcome == "won" && s.used.Count(v => v == "A") == 2, "Echo replay accepts more moves than buds and second bloom works.");
            var landing = Empty(); landing.pets = new[] { new Pet { id = "Pip", x = 2, y = 2, home = new Point(5, 5) } };
            landing.buds = new[] { new Bud { id = "A", x = 1, y = 2, echo = true }, new Bud { id = "B", x = 3, y = 2 } };
            var pre = Rules.Initial(landing); pre.used.Add("A"); s = Rules.Step(landing, pre, "B");
            Need(s.bad.Count == 0 && s.pets[0].x == 1, "Once-used echo is a safe landing.");
            pre.used.Add("A"); s = Rules.Step(landing, pre, "B"); Need(s.bad.Any(v => v.reason.Contains("open flower")), "Twice-used echo blocks landing.");

            b0 = Empty(); b0.pets[0].x = 2; b0.pets[0].y = 2; b0.pets[1].x = 1; b0.pets[1].y = 3;
            b0.buds = new[] { new Bud { id = "A", x = 1, y = 2 } };
            b0.gates = new[] { new Link { x = 3, y = 1, link = "1" } }; b0.plates = new[] { new Link { x = 1, y = 4, link = "1" } };
            b0.currents = new[] { new Current { x = 3, y = 2, dir = "up" } };
            s = Rules.Step(b0, Rules.Initial(b0), "A");
            Need(Point.Same(s.pets[0], new Point(3, 1)) && Point.Same(s.pets[1], b0.plates[0]), "Push arrival on leaf opens the next drift phase.");
            b0.pets[0].x = 3; b0.pets[1].y = 4; b0.buds[0].y = 3;
            s = Rules.Step(b0, Rules.Initial(b0), "A");
            Need(s.pets[0].y == 2 && s.events.Any(e => e.type == "gate-stop" && e.phase == "drift"), "Leaving leaf closes gate before drift.");
            var replay = Rules.Replay(b0, new[] { "A" }); Need(Rules.Key(replay) == Rules.Key(s), "Gate state derives from replay, not hidden state.");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/expansion-verification.txt", "PASSED\n" + DateTime.UtcNow.ToString("O") + "\n24 levels; required mechanics; old-save resume at 13; challenge compatibility; bell range/rock stop; echo recharge/landing/replay; gate phase timing.");
            Debug.Log("BLOOM EXPANSION PASSED");
        }
    }
}
