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
        void CheckDialogBounds()
        {
            var safe = game.Root.Q("safe-area");
            var bounds = safe.LocalToWorld(safe.contentRect);
            var dialog = game.Root.Q(className: "dialog");
            var rect = dialog.worldBound;
            Require(rect.xMin >= bounds.xMin + 15 && rect.xMax <= bounds.xMax - 15 &&
                    rect.yMin >= bounds.yMin + 15 && rect.yMax <= bounds.yMax - 15,
                "Dialog and its controls fit inside the safe area: " + dialog.parent.name + " " + rect + " in " + bounds);
            var close = dialog.parent.name == "sign-in-dialog" ? dialog.Q<Button>("play-as-guest") : dialog.Q<Button>("close-dialog");
            var hit = game.Root.panel.Pick(close.worldBound.center);
            Require(hit == close || close.Contains(hit), "The dialog's exit action is reachable.");
            var scroll = dialog.Q<ScrollView>();
            var viewport = scroll.contentViewport.worldBound;
            var wide = scroll.contentContainer.Children().Where(child => child.worldBound.width > 0 &&
                (child.worldBound.xMin < viewport.xMin - 1 || child.worldBound.xMax > viewport.xMax + 1));
            Require(!wide.Any(), "Dialog content fits horizontally in " + dialog.parent.name + " " + viewport +
                ": " + string.Join(", ", wide.Select(child => child.name + " " + child.worldBound)));
        }

        IEnumerator RunPortraitAudit()
        {
            float deadline = Time.realtimeSinceStartup + 12;
            while (!game.Ready && Time.realtimeSinceStartup < deadline) { game.Intro?.FinishForBackground(); yield return null; }
            Require(game.Ready, "Game is ready for the portrait audit.");
            game.Campaign.data.reducedMotion = true;
            var route = new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
            foreach (string move in route) game.PlayBud(move);
            yield return Settle();
            Require(game.Campaign.data.cards.Contains("Pip"), "Earn a real card before checking the binder.");

            foreach (var size in new[] { new Vector2Int(320,568), new Vector2Int(360,640), new Vector2Int(390,844), new Vector2Int(430,932) })
            {
                PreviewSize(size.x, size.y); yield return Settle();
                Require(Screen.width == size.x && Screen.height == size.y, "Actual Game view matches " + size + "; received " + Screen.width + "x" + Screen.height);
                game.LayoutWithinSafeArea(new Rect(3, 20, size.x - 8, size.y - 58));
                for (int index = 0; index < game.Campaign.levels.Length; index++)
                {
                    PrepareLevelForChecks(index);
                    yield return Settle();
                    Layout(); CheckBoardLabels(); CheckType();
                    var level = game.Root.Q<Button>("level-heading");
                    var number = level.Q<Label>("level-number");
                    var arrow = level.Q<GardenIcon>();
                    Require(arrow.worldBound.xMin >= number.worldBound.xMax && arrow.worldBound.xMax <= level.worldBound.xMax + 1,
                        "Level chooser arrow clears the number and stays in the tap target.");
                    var header = game.Root.Q("game-header");
                    Require(Mathf.Abs(header.worldBound.center.x - number.worldBound.center.x) <= 1, "Level number centered.");
                    var pill = game.Root.Q(className: "collection-pill");
                    var flower = pill.Q<Image>();
                    var count = pill.Q<Label>();
                    Require(Mathf.Abs(flower.worldBound.center.y - count.worldBound.center.y) <= 1 &&
                        count.worldBound.xMin >= flower.worldBound.xMax, "Charm icon and text align.");
                }
                if (size.x == 360 || size.x == 390) yield return Capture("audit-board-" + size.x);
                Submit(game.Root.Q<Button>("settings-button")); yield return Settle();
                // Exercise an inset change while the dialog is already open.
                game.LayoutWithinSafeArea(new Rect(5, 30, size.x - 12, size.y - 88)); yield return Settle();
                CheckDialogBounds();
                var settings = game.Root.Q(className: "dialog");
                var scroll = settings.Q<ScrollView>();
                var state = settings.Q<Label>(className: "switch-state");
                Require(Contrast(state.resolvedStyle.color, settings.resolvedStyle.backgroundColor) >= 4.5f,
                    "On/Off labels remain readable.");
                Require(scroll.verticalScroller.highValue > 1 && scroll.verticalScroller.resolvedStyle.display == DisplayStyle.Flex,
                    "Overflowing settings shows the scroll indicator.");
                if (size.x == 360) yield return Capture("audit-settings-top");
                var credit = settings.Q("developer-credit");
                scroll.ScrollTo(credit); yield return Settle();
                Require(scroll.contentViewport.worldBound.yMax >= credit.worldBound.yMax - 1 &&
                    credit.worldBound.yMin >= scroll.contentViewport.worldBound.yMin - 1, "Last settings row can be read.");
                if (size.x == 360) yield return Capture("audit-settings-end");
                game.CloseOverlay();

                if (size.x == 320) PrepareLevelForChecks(1); // Replay also shows Continue journey.
                Submit(game.Root.Q<Button>("level-heading")); yield return Settle();
                Submit(game.Root.Q<Button>("level-picker-toggle")); yield return Settle();
                if (size.x == 320) yield return Capture("audit-picker-320");
                CheckDialogBounds(); CheckPicker();
                var pickerScroll = game.Root.Q<ScrollView>(className: "dialog-scroll");
                var lastAction = game.Root.Q<Button>("continue-journey") ?? game.Root.Q<Button>("level-share");
                Require(pickerScroll.horizontalScroller.highValue <= 1 && pickerScroll.verticalScroller.highValue <= 1 &&
                    lastAction.worldBound.yMax <= pickerScroll.contentViewport.worldBound.yMax + 1,
                    "Only the choices scroll; the last action fits. Outer range " + pickerScroll.horizontalScroller.highValue +
                    " x " + pickerScroll.verticalScroller.highValue + ", list height " + game.Root.Q("level-options").layout.height);
                game.CloseOverlay();
                foreach (string shortcut in new[] { "open-album", "garden-iq", "info-button" })
                {
                    Submit(game.Root.Q<Button>(shortcut)); yield return Settle(); CheckDialogBounds();
                    if (shortcut == "open-album")
                    {
                        Submit(game.Root.Q<Button>("card-pip")); yield return Settle(); CheckDialogBounds();
                        var face = game.Root.Q<Button>(className: "card-in-hand");
                        Submit(face); yield return Settle();
                        Require(face.Query<Label>().ToList().Any(label => label.text == "Home notes"), "Earned card flips.");
                    }
                    game.CloseOverlay();
                }
                game.ShowFriends(); yield return Settle(); CheckDialogBounds(); game.CloseOverlay();
                game.ShowReminders(); yield return Settle(); CheckDialogBounds(); game.CloseOverlay();
                checks.Add("24 boards, clear charm and level controls, touch and text bounds, settings scroll to last row, level list, earned card, rating and info, with changing simulated insets at " + size.x + "x" + size.y);
            }
        }
    }
}
#endif
