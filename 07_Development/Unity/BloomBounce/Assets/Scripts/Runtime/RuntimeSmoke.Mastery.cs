#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class RuntimeSmoke
    {
        IEnumerator RunMastery()
        {
            float deadline = Time.realtimeSinceStartup + 12;
            while (!game.Ready && Time.realtimeSinceStartup < deadline) { game.Intro?.FinishForBackground(); yield return null; }
            Require(game.Ready && game.Campaign.GardenIQ == null, "Fresh rating is empty.");
            void Tap(string id) { var b = game.Root.Q<Button>(id); Require(b != null && b.enabledInHierarchy, id); Submit(b); }
            bool Owns(string name) => game.Campaign.data.cards.Contains(name);
            PreviewSize(390, 844); yield return Settle();
            Require(Screen.width == 390 && Screen.height == 844, "Homecoming starts in a phone-sized viewport.");
            Tap("open-album");
            Require(game.Root.Query<Button>(className:"binder-slot").ToList().Count == 0, "Album conceals all unearned characters.");
            Tap("close-dialog"); Tap("settings-button"); Tap("mastery-button");
            Require(game.Root.Q("mastery-dialog") != null, "Settings opens the rating.");
            Tap("close-dialog"); Tap("info-button"); Tap("info-garden-iq");
            Require(game.Root.Q("mastery-dialog") != null, "Level information opens the rating.");
            Tap("close-dialog"); Tap("garden-iq");
            Require(game.Root.Q<Label>("mastery-score").text == "—", "Header opens the first-try explanation.");
            double t = game.Campaign.Current.attempt.seconds;
            yield return Settle(); Require(t == game.Campaign.Current.attempt.seconds, "Reading excludes thinking time.");
            Tap("close-dialog"); yield return Settle();
            Require(game.Campaign.Current.attempt.seconds > t, "Active board counts time.");
            game.Campaign.data.reducedMotion = true;
            var path = new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
            Tap("hint"); Tap("hint"); Tap("bud-" + path[0]); Tap("undo");
            foreach (var move in path) Tap("bud-" + move);
            yield return Settle();
            Require(Owns("Pip") && game.Root.Q("reward-card-dialog") != null && game.Campaign.GardenIQ == 93, "First win reveals Pip and records first-try rating.");
            var keep = game.Root.Q<Button>("keep-card");
            var picked = game.Root.panel.Pick(keep.worldBound.center);
            Require(picked == keep || keep.Contains(picked), "Keep card is reachable on the homecoming screen.");
            yield return Capture("pip-homecoming");
            yield return ReopenFromDisk(); yield return Settle();
            Require(game.Root.Q("keep-card") != null && game.Campaign.data.unopenedCards.Count == 1, "Unacknowledged card survives closing the app.");
            Tap("keep-card"); Tap("open-album");
            Require(game.Root.Q("card-nori") == null && game.Root.Q("card-mallow") == null, "A one-card album conceals upcoming friends.");
            Tap("card-pip");
            Submit(game.Root.Q<Button>(className:"card-in-hand"));
            Require(game.Root.Query<Label>().ToList().Any(l => l.text == "Home notes"), "Physical card turns over.");
            Tap("close-dialog"); game.SelectLevel(0);
            foreach (var move in path) Tap("bud-" + move);
            Require(game.Campaign.GardenIQ == 93 && game.Campaign.data.unopenedCards.Count == 0, "Perfect replay cannot replace rating or award Pip twice.");
            checks.Add("Fresh header and empty album, paused reading time, one counted hint/undo, first-try 93, disk-backed reveal, card back and replay immunity.");
            for (int i = 1; i < game.Campaign.levels.Length; i++)
            {
                game.SelectLevel(i);
                if (game.Campaign.Board.number == 13)
                {
                    // This authored route gets Mallow home while Pip still needs a way back.
                    game.Campaign.data.reducedMotion = false;
                    foreach (var move in new[] { "L", "I", "P", "O", "N" })
                    {
                        Tap("bud-" + move);
                        float until = Time.realtimeSinceStartup + 10;
                        while (game.Busy && Time.realtimeSinceStartup < until) yield return null;
                        Require(!game.Busy, "Animated turn finishes for " + move);
                    }
                    deadline = Time.realtimeSinceStartup + 5;
                    while (game.Root.Q("reward-card-dialog") == null && Time.realtimeSinceStartup < deadline) yield return null;
                    var face = game.Root.Q<Button>(className:"card-in-hand");
                    Require(face != null && game.Campaign.State.outcome == "playing" && !game.Campaign.IsCompleted(i) &&
                        game.Campaign.State.saved.Count == 1 && Owns("Mallow"), "Mallow's animated reward opens before Pip arrives.");
                    bool turned = false;
                    deadline = Time.realtimeSinceStartup + 3;
                    while (Time.realtimeSinceStartup < deadline)
                    {
                        yield return null;
                        float width = face.resolvedStyle.scale.value.x;
                        if (width > 0 && width < .9f) turned = true;
                        if (turned && width > .99f && face.Q<Label>(className:"card-name").text == "Mallow") break;
                    }
                    Require(turned && face.Q<Label>(className:"card-name").text == "Mallow", "Card visibly flips to Mallow's illustrated front.");
                    yield return Capture("mallow-first-arrival");
                    Tap("keep-card"); Tap("retry"); game.Campaign.data.reducedMotion = true;
                    Require(game.Campaign.Current.firstTry == FirstTry.Recorded && game.Campaign.Current.gardenRating == 50, "Restart banks half credit for one of two friends home.");
                    checks.Add("Level 13: Mallow reached home with Pip still on the board; the reward animated, and restarting locked 50 for that garden.");
                }
                foreach (var move in new Solver(game.Campaign.Board).Solve(game.Campaign.State).path)
                {
                    Tap("bud-" + move);
                    if (game.Campaign.data.unopenedCards.Count > 0)
                    {
                        yield return Settle();
                        Require(game.Root.Q("reward-card-dialog") != null, "A first home opens its card.");
                        Tap("keep-card");
                    }
                }
                Require(game.Campaign.State.outcome == "won", "First run solved " + (i+1));
                if (i == 12) Require(game.Campaign.Current.gardenRating == 50 && game.Campaign.data.unopenedCards.Count == 0, "Finishing the replay preserves 50 and awards no duplicate.");
                if (i == 1) Require(game.Campaign.GardenIQ == 97, "Equal weighting of 93 and 100.");
            }
            Tap("open-album");
            Require(Owns("Pip") && Owns("Nori") && Owns("Mallow") && game.Root.Query<Button>(className:"binder-slot").ToList().Count == 3, "All three distinct cards collected.");
            foreach (var size in new[] { new Vector2Int(360,640), new Vector2Int(390,844), new Vector2Int(430,932) })
            {
                PreviewSize(size.x,size.y); yield return Settle();
                Require(Screen.width == size.x && Screen.height == size.y, "Applied preview " + size);
                var cards = game.Root.Query<Button>(className:"binder-slot").ToList();
                Require(cards.All(c => c.worldBound.width > 100 && c.worldBound.xMax <= game.Root.worldBound.xMax), "Cards fit " + size);
                yield return Capture("friend-album-" + size.x);
                Tap("card-mallow"); yield return Capture("mallow-card-" + size.x);
                Tap("close-dialog"); Tap("garden-iq"); yield return Capture("garden-iq-" + size.x);
                Tap("close-dialog"); Tap("open-album");
            }
            checks.Add("Home arrivals, chapter-two identity, all 24 gardens, equal weighting, album and rating at three portrait sizes.");
        }
    }
}
#endif
