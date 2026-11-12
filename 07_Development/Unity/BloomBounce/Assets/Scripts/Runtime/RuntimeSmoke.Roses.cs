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
        IEnumerator RunRosePersistence()
        {
            game.Campaign.data.earned.RemoveAll(id => game.Campaign.levels.Skip(20).Any(b => b.id == id));
            PrepareLevelForChecks(20); game.Retry(); game.Campaign.data.reducedMotion = true;
            PreviewSize(390, 844); yield return Settle();
            var route = new Solver(game.Campaign.Board).Solve(game.Campaign.State).path.ToArray();
            string roseId = route.First(id => game.Campaign.Board.buds.First(b => b.id == id).echo);
            foreach (string move in route)
            {
                if (move == roseId) break;
                game.PlayBud(move); yield return null; yield return null;
            }
            Require(game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == 0, "An unused rose is visibly closed.");
            yield return Capture("rose-closed");
            game.Campaign.data.reducedMotion = false; game.PlayBud(roseId);
            yield return new WaitForSecondsRealtime(.15f);
            var view = game.Root.Q("bud-" + roseId).Q<RoseBloom>();
            Require(view.Unfurled > 0 && view.Unfurled < .5f, "First opening travels from bud toward half-open.");
            yield return WaitForTurn(); yield return Capture("rose-half-open");
            Require(game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == .5f, "First action leaves a persistent half-open flower.");
            string halfState = Rules.Key(game.Campaign.State);
            game.SendMessage("OnApplicationPause", true); yield return ReopenFromDisk(); yield return Settle();
            Require(game.Campaign.Board.number == 21 && Rules.Key(game.Campaign.State) == halfState && game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == .5f, "Cold reopen restores the half-open rose and exact board state.");
            game.Undo(); yield return Settle();
            Require(game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == 0, "Undo first opening restores the bud.");
            game.Campaign.data.reducedMotion = true; game.PlayBud(roseId); yield return Settle();
            Require(Rules.Key(game.Campaign.State) == halfState && game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == .5f, "Reduced motion keeps the same half-open result.");
            int first = System.Array.IndexOf(route, roseId);
            for (int i = first + 1; i < route.Length && route[i] != roseId; i++)
            {
                game.PlayBud(route[i]); yield return null; yield return null;
            }
            game.Hint(); yield return null;
            Require(game.Root.Q<Label>("status").text == "Open rose " + roseId + " fully next.", "Hint names the actual rose and its next opening stage.");
            string beforeFull = Rules.Key(game.Campaign.State);
            game.Campaign.data.reducedMotion = false; game.PlayBud(roseId);
            yield return new WaitForSecondsRealtime(.12f);
            view = game.Root.Q("bud-" + roseId).Q<RoseBloom>();
            Require(view.Unfurled >= .5f && view.Unfurled < 1, "Second opening starts halfway, never from a closed bud.");
            game.Undo(); yield return Settle();
            Require(!game.Busy && Rules.Key(game.Campaign.State) == beforeFull && game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == .5f, "Undo during the second animation restores the half-open stage.");
            game.PlayBud(roseId); yield return WaitForTurn(); yield return Capture("rose-fully-open");
            Require(game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == 1, "Second opening leaves a fully open rose.");
            game.Retry(); yield return Settle();
            Require(game.Root.Q("bud-" + roseId).Q<RoseBloom>().Unfurled == 0, "Retry returns the rose to its original bud.");

            game.Campaign.data.reducedMotion = true; bool occupiedHalf = false;
            foreach (string move in route)
            {
                game.PlayBud(move); yield return null; yield return null;
                foreach (var covered in game.Root.Query<OccupiedBud>().ToList())
                    if (covered.Art is RoseBloom rose && rose.Stage == 1)
                    {
                        Require(rose.Unfurled == .5f, "A rose peeking beside a standing friend retains half-open petals.");
                        occupiedHalf = true; yield return Capture("rose-half-open-occupied");
                    }
            }
            Require(occupiedHalf && game.Campaign.State.outcome == "won", "A real winning route includes a half-open rose occupied by a friend.");
            checks.Add("Rose closed/half/full screenshots; animation continuity; cold save restore; first/second-step Undo; reduced motion; exact next-stage hint; Retry; half-open occupied rose along a winning route.");
        }
    }
}
#endif
