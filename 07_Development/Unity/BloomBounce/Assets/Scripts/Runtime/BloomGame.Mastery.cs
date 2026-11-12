using BloomBounce.Core;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class BloomGame
    {
        string RatingLabel => Campaign.GardenIQ?.ToString() ?? "—";

        public void ShowMastery()
        {
            if (!Ready) return;
            if (Busy) FinishTurn();
            var body = Dialog("Garden IQ", "mastery-dialog");
            var hero = Box("mastery-summary", body);
            Text("Bloom Bounce puzzle rating · 0–100", "guide-title", hero);
            Text(RatingLabel, "mastery-number", hero).name = "mastery-score";
            if (!Campaign.GardenIQ.HasValue)
                Text("Your first recorded garden sets your number.", "guide-copy", hero);
            Text("How your rating works", "guide-title album-progress", body);
            Text("Your first try in each garden counts once. Bringing friends home in fewer moves, with fewer hints and undos, raises your rating. Only time spent solving counts.", "guide-copy", body);
            Text("A win, a loss, or restarting after a move or hint seals that first try. An unfinished route earns credit for the friends already home. Replays are for practice.", "guide-copy album-progress", body);
            Text("Garden IQ describes your play here. A personal IQ score requires a standardized test.", "guide-copy", body);
            bool enabled = Campaign.data.masteryEnabled;
            Button(enabled ? "Pause rating" : "Enable rating", () => {
                Campaign.SetMasteryEnabled(!enabled); Save(); UpdateControls(); ShowMastery();
            }, body, "action settings-action").name = "mastery-tracking";
            if (!enabled) Text("Rating is paused. Enable it before starting a new garden.", "guide-copy", body);
            else if (Campaign.Current.firstTry == FirstTry.Unavailable) Text("This garden is practice. A new garden can count.", "guide-copy", body);
        }
    }
}
