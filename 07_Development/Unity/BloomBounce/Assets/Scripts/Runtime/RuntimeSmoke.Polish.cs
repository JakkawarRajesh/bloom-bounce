#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;
namespace BloomBounce
{
    public sealed partial class RuntimeSmoke
    {
        void CheckBoardLabels()
        {
            CheckOccupiedBuds();
            CheckGardenFeatures();
            CheckCompanionArt();
            var board = game.Root.Q("garden");
            Require(board.Query<Label>(className: "pet-name").ToList().Count == 0 &&
                board.Query<Label>(className: "tile-name").ToList().Count == 0 &&
                board.Query<Label>(className: "feature-name").ToList().Count == 0 &&
                board.Query<Label>(className: "bud-state").ToList().Count == 0, "No bottom name/state captions.");
            foreach (var pet in board.Query(className: "pet").ToList())
            {
                var face = pet.Q<PetFace>();
                Require(face.worldBound.height >= pet.worldBound.height * .9f, "Character fills its freed caption space.");
                foreach (var label in board.Query<Label>().ToList().Where(v => !pet.Contains(v) && v.resolvedStyle.visibility == Visibility.Visible && v.resolvedStyle.display != DisplayStyle.None))
                    Require(!face.worldBound.Overlaps(label.worldBound), "Text '" + label.text + "' never overlaps " + face.name + " in level " + game.Campaign.Board.number);
            }
            foreach (var home in board.Query<Image>(className: "home-image").ToList())
                Require(home.worldBound.height >= home.parent.worldBound.height * .9f, "Home fills its freed caption space.");
            foreach (var bud in game.Campaign.Board.buds.Where(b => b.bell))
            {
                var node=board.Q("bud-"+bud.id);var pot=node.Q<HoneyPot>();
                Require(pot!=null && !node.ClassListContains("bell-bud"),"Every pull piece uses honey-pot art.");
                Require(!bud.thirsty && (game.Busy || pot.Spent==Rules.Spent(game.Campaign.State,bud)),"Pot lid/spill state follows the puzzle; pots never need water.");
            }
            foreach (var leaf in game.Campaign.Board.plates)
            {
                var bud = game.Campaign.Board.buds.FirstOrDefault(v => Point.Same(v, leaf));
                if (bud == null) continue;
                var tile = board.Q("tile-" + leaf.x + "-" + leaf.y);
                var button = board.Q<Button>("bud-" + bud.id);
                Require(tile.Query(className: "leaf-badge").ToList().Count == 0 && tile.Q<GardenGlyph>() == null, "Shared switch has no duplicated background art or badge.");
                Require(button.Query(className: "leaf-badge").ToList().Count <= 1, "Shared flower/switch has at most one number badge.");
            }
        }
        string CheckNextHint(Solver verifier)
        {
            var button = game.Root.Q<Button>("hint");
            Require(string.IsNullOrEmpty(button.text) && button.Q<GardenIcon>() != null && button.tooltip == "Show the next move", "Hint uses a named lightbulb icon, not a text-only button.");
            string before = Rules.Key(game.Campaign.State); int moves = game.Campaign.Current.moves.Count;
            Submit(button);
            var targets = game.Root.Q("garden").Query<Button>(className: "hinted").ToList();
            Require(targets.Count == 1, "Hint identifies exactly one flower.");
            string expected = targets[0].name.Substring(4);
            Require(Rules.Usable(game.Campaign.Board, game.Campaign.State, expected) && verifier.Solve(Rules.Step(game.Campaign.Board, game.Campaign.State, expected)).count > 0, "The hinted move is legal and independently verified to retain a winning route.");
            var piece = game.Campaign.Board.buds.First(b => b.id == expected);
            string instruction = piece.bell ? "Open pot " + expected + " next." : piece.echo ? "Open rose " + expected + (game.Campaign.State.used.Count(id => id == expected) == 0 ? " halfway next." : " fully next.") : "Bloom " + expected + " next.";
            Require(game.Root.Q<Label>("status").text == instruction, "The first hint names the next legal bloom.");
            Require(game.Root.Q<Button>("bud-" + expected).ClassListContains("hinted") && game.Root.Q("garden").Query<Button>(className: "hinted").ToList().Count == 1, "Exactly the suggested flower is highlighted.");
            Submit(button);
            Require(game.Root.Q<Label>("status").text == instruction && before == Rules.Key(game.Campaign.State) && moves == game.Campaign.Current.moves.Count, "Repeated hints preserve the move and never autoplay.");
            return expected;
        }
        void CheckPicker()
        {
            var picker = game.Root.Q<LevelDropdown>("level-picker");
            var list = game.Root.Q<ScrollView>("level-options");
            Require(list.horizontalScrollerVisibility == ScrollerVisibility.Hidden && list.horizontalScroller.highValue <= .5f, "Level list has no horizontal overflow.");
            Require(list.contentContainer.worldBound.width <= list.contentViewport.worldBound.width + 1, "List content stays within its viewport.");
            Require(picker.worldBound.xMin >= 0 && picker.worldBound.xMax <= game.Root.worldBound.xMax, "Picker fits phone width.");
            foreach (var row in list.Query<Button>(className: "level-option").ToList())
            {
                Require(row.worldBound.height >= 44, "Level row touch target.");
                var title = row.Q<Label>(className: "option-title");
                if (title == null) continue;
                Require(title.text.Length <= 14, "Short level name.");
                Require(title.worldBound.xMin >= list.contentViewport.worldBound.xMin && title.worldBound.xMax <= list.contentViewport.worldBound.xMax, "Level title stays inside dropdown width.");
                var measured = title.MeasureTextSize(title.text, title.contentRect.width, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined);
                Require(measured.y <= title.contentRect.height + 1, "Full short name is readable.");
            }
        }
        IEnumerator RunPolish()
        {
            var introChecks = RunIntro(); while (introChecks.MoveNext()) yield return introChecks.Current;
            game.Campaign.data.reducedMotion = true; game.Campaign.data.sound = false;
            foreach (var size in new[] {new Vector2Int(360,640),new Vector2Int(390,844),new Vector2Int(430,932)})
            {
                PreviewSize(size.x,size.y); yield return Settle();
                game.ShowLevelPicker(); yield return Settle(); Submit(game.Root.Q<Button>("level-picker-toggle")); yield return Settle();
                CheckPicker(); var picker = game.Root.Q<LevelDropdown>("level-picker");
                var before = JsonUtility.ToJson(game.Campaign.data);
                Require(!picker.Choose(23) && picker.SelectedIndex == 0, "Locked row cannot be selected programmatically.");
                Require(!game.Root.Q<Button>("level-option-24").enabledInHierarchy, "Unreached level visibly disabled.");
                game.SelectLevel(23); game.StartFriendChallenge(23);
                Require(JsonUtility.ToJson(game.Campaign.data) == before, "UI and direct challenge entry cannot bypass locks.");
                yield return Capture("locked-levels-"+size.x);
                var list = game.Root.Q<ScrollView>("level-options"); list.scrollOffset = new Vector2(100,200); yield return Settle();
                Require(Mathf.Abs(list.scrollOffset.x) < .5f, "Dragging the dropdown cannot pan horizontally.");
                game.CloseOverlay();
            }
            game.ShowChallengeEntry(); yield return Settle();
            game.Root.Q<TextField>("challenge-input").value = FriendChallenges.Code(game.Campaign.levels[23]);
            Submit(game.Root.Q<Button>("preview-challenge")); yield return Settle();
            Require(game.Root.Q<Label>("challenge-feedback").text.Contains("locked") && game.Root.Q("play-challenge") == null, "Valid future friend code explains its lock."); game.CloseOverlay();
            foreach (string move in new Solver(game.Campaign.Board).Solve(game.Campaign.State).path) { game.PlayBud(move); yield return null; }
            game.ShowLevelPicker(); yield return Settle();
            Require(game.Campaign.IsUnlocked(1) && !game.Campaign.IsUnlocked(2), "Winning opens level two only.");
            game.Root.Q<LevelDropdown>("level-picker").Choose(1); Submit(game.Root.Q<Button>("play-selected-level")); yield return Settle();
            Require(game.Campaign.Board.number == 2, "Unlocked level starts from the picker.");
            yield return ReopenFromDisk();
            Require(game.Campaign.Board.number == 2 && game.Campaign.data.earned.Count == 1 && !game.Campaign.IsUnlocked(2), "Unlock state survives a cold reopen.");
            game.ShowLevelPicker(); yield return Settle(); game.Root.Q<LevelDropdown>("level-picker").Choose(0); Submit(game.Root.Q<Button>("play-selected-level")); yield return Settle();
            Require(game.Campaign.Current.moves.Count == 0 && game.Campaign.State.outcome == "playing" && game.Campaign.IsCompleted(0), "Completed replay starts fresh.");
            checks.Add("Fresh locks at three phone sizes, no horizontal list pan/clipped titles, friend-code lock, real completion unlock, disk reopen and fresh replay.");
            // From here, completed-level fixtures allow inspection of every garden without a production bypass.
            foreach (var size in new[] {new Vector2Int(360,640),new Vector2Int(390,844),new Vector2Int(430,932)})
            {
                PreviewSize(size.x,size.y); yield return Settle();
                for (int index=0;index<game.Campaign.levels.Length;index++)
                {
                    PrepareLevelForChecks(index); game.Retry(); yield return Settle(); Layout(); CheckBoardLabels();
                    if (size.x == 360 && new[] {6,10,16,17,20,23}.Contains(index)) yield return Capture("clean-board-level-"+(index+1));
                    var verifier = new Solver(game.Campaign.Board); verifier.Solve(game.Campaign.State);
                    int maxBlooms = game.Campaign.Board.buds.Sum(bud => Rules.Charges(bud));
                    for (int step = 0; step < maxBlooms && game.Campaign.State.outcome == "playing"; step++)
                    {
                        string move = CheckNextHint(verifier); yield return null; yield return null; Layout(); CheckBoardLabels();
                        if (size.x == 360 && game.Campaign.Current.moves.Count == 0 && new[] {0,12,20,23}.Contains(index)) yield return Capture("hint-level-" + (index+1));
                        game.PlayBud(move); yield return null; yield return null; CheckBoardLabels();
                        Require(game.Root.Q("garden").Query<Button>(className: "hinted").ToList().Count == 0, "Taking a move clears the old hint highlight.");
                    }
                    Require(game.Campaign.State.outcome == "won", "Following only the hint suggestions completes the garden.");
                }
            }
            checks.Add("All 24 solved routes at 360x640, 390x844 and 430x932: larger caption-free artwork, compact terrain markers clear, one shared-switch badge, layout and touch targets preserved.");
            checks.Add("Lightbulb hint icon has a full touch target; first and repeated taps name and highlight a winning next bloom on every step of all 24 routes, never autoplay, and clear after moving, at three phone sizes.");
            Debug.Log("BLOOM UI STATIC ROUTES PASSED");
            PreviewSize(360,640); yield return Settle();
            foreach (int index in new[] {0,10,16,17,23})
            {
                Debug.Log("BLOOM UI ANIMATING LEVEL " + (index + 1));
                PrepareLevelForChecks(index); game.Retry(); game.Campaign.data.reducedMotion = false; yield return Settle();
                var route = new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
                foreach (string move in route)
                {
                    game.PlayBud(move);
                    float deadline = Time.realtimeSinceStartup+4;
                    int paintedFrames = 0;
                    do
                    {
                        yield return null;
                        // A phase may rebuild the UI earlier in this coroutine update. Those
                        // new elements have no geometry until the panel's later layout pass.
                        // EndOfFrame does not run in batch mode, so inspect only laid-out frames.
                        var garden = game.Root.Q("garden");
                        if (garden.Query<PetFace>().ToList().Any(face => !(face.worldBound.height > 0)) ||
                            garden.Query<Image>(className: "home-image").ToList().Any(home => !(home.worldBound.height > 0))) continue;
                        CheckBoardLabels(); paintedFrames++;
                        if (paintedFrames == 24 && move == route[0]) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(output, "clean-jump-level-" + (index+1) + ".png"));
                    } while (game.Busy && Time.realtimeSinceStartup < deadline);
                    Require(paintedFrames >= 4, "Animated turn inspected across laid-out frames.");
                    yield return null; yield return null; CheckBoardLabels();
                    Require(!game.Busy,"Animated turn settles.");
                }
                game.Campaign.data.reducedMotion = true;
            }
            foreach (string friend in new[] {"Pip","Nori"})
            {
                PrepareLevelForChecks(friend == "Pip" ? 0 : 2); game.Retry();
                foreach (string move in InvalidLandingPath(game.Campaign.Board,friend)) {game.PlayBud(move);yield return null;yield return null;CheckBoardLabels();}
                Require(game.Root.Q<PetFace>("face-"+friend.ToLowerInvariant()).Sad,"Failed landing retains sad face without text overlap.");
                yield return Capture("clean-failed-"+friend);
            }
            checks.Add("Animated routes across ordinary, current, shared-switch and final gardens plus invalid Pip/Nori landings have no text crossing character art.");
        }
    }
}
#endif
