using System;
using System.Collections;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class BloomGame
    {
        GardenReminders reminders;
        void ReminderForeground()
        {
            if (reminders == null) return;
            bool opened = reminders.TakeOpenedNotification();
            reminders.Cancel();
            if (opened && Ready && Campaign.NextUnfinished >= 0) SelectLevel(Campaign.NextUnfinished);
        }
        public void ShowFriends(int levelIndex = -1)
        {
            if (!Ready) return;
            if (Busy) FinishTurn();
            if (levelIndex < 0 || levelIndex >= Campaign.levels.Length) levelIndex = Campaign.data.active;
            if (!Campaign.IsUnlocked(levelIndex)) return;
            var level = Campaign.levels[levelIndex];
            var dialog = Dialog("Play with friends", "friends-dialog");
            Text("A little challenge to brighten someone's day.", "dialog-subtitle", dialog);
            var preview = Box("social-preview", dialog);
            Picture("pip", "guide-art", preview);
            var copy = Box("guide-content", preview);
            Text("Level " + level.number + " · " + LevelGuide.ShortName(level), "guide-title", copy);
            Text("Can your friend bring everyone home?", "guide-copy", copy);
            Text(FriendChallenges.Code(level), "challenge-code", dialog).name = "challenge-code";
            var feedback = Text("", "social-feedback", dialog); feedback.name = "share-feedback";
            string invitation = CompanionLook.Text(level,FriendChallenges.Invitation(level, Campaign.IsCompleted(levelIndex)).Replace(level.name, LevelGuide.DisplayName(level)));
            Button("Share challenge", () => feedback.text = FriendShare.Share(invitation), dialog, "action primary settings-action").name = "share-challenge";
            Button("Copy invitation", () => { GUIUtility.systemCopyBuffer = invitation; feedback.text = "Copied. Paste the invitation into a message."; }, dialog, "action settings-action").name = "copy-challenge";
            Text("Your friend needs Bloom Bounce installed. Share through WhatsApp or any app you choose.", "settings-note", dialog);
            Button("Enter a code", ShowChallengeEntry, dialog, "action settings-action").name = "enter-challenge";
            Button("Challenge by player ID", ShowCloudFriends, dialog, "action settings-action");
        }
        public void ShowChallengeEntry()
        {
            if (!Ready) return;
            var dialog = Dialog("A friend's challenge", "challenge-entry-dialog");
            Text("Enter the code your friend sent you.", "dialog-subtitle", dialog);
            var field = new TextField("Challenge code") { name = "challenge-input", maxLength = 80 };
            field.AddToClassList("challenge-input"); dialog.Add(field);
            var feedback = Text("Example format: BB1-04-4-ABCDEF", "social-feedback", dialog); feedback.name = "challenge-feedback";
            Button("Preview challenge", () => {
                int index; string error;
                if (!FriendChallenges.TryRead(field.value, Campaign.levels, out index, out error)) { feedback.text = error; return; }
                if (!Campaign.IsUnlocked(index)) { feedback.text = "Level " + (index + 1) + " is locked. Finish level " + (Campaign.NextUnfinished + 1) + " to continue your journey first."; return; }
                ShowChallengePreview(index);
            }, dialog, "action primary settings-action").name = "preview-challenge";
        }
        void ShowChallengePreview(int index)
        {
            if (!Campaign.IsUnlocked(index)) return;
            var level = Campaign.levels[index];
            var dialog = Dialog("Challenge accepted?", "challenge-preview-dialog");
            Text("Level " + level.number + " · " + LevelGuide.ShortName(level), "guide-title", dialog);
            Text(LevelGuide.FocusText(level), "guide-copy", dialog);
            Text("Start a fresh attempt at this level. Any unfinished moves for this level will be replaced. Your other levels and collected charms stay saved.", "settings-note", dialog);
            Button("Play level " + level.number, () => StartFriendChallenge(index), dialog, "action primary settings-action").name = "play-challenge";
            Button("Keep my current game", CloseOverlay, dialog, "action settings-action").name = "cancel-challenge";
        }
        public void StartFriendChallenge(int index)
        {
            if (!Ready || !Campaign.IsUnlocked(index)) return;
            CancelTurn(); Campaign.StartChallenge(index); CloseOverlay(); Mount();
            message = "A friend's challenge! Bring everyone home, at your own pace.";
            UpdateControls(); Save();
        }
        public void ShowReminders() { ShowRemindersMessage(null); }
        void ShowRemindersMessage(string result)
        {
            if (!Ready) return;
            if (Busy) FinishTurn();
            var dialog = Dialog("Garden reminders", "reminders-dialog");
            Text("A tiny hello from Pip, when you have time.", "dialog-subtitle", dialog);
            var sample = Box("social-preview", dialog);
            Picture("pip", "guide-art", sample);
            var copy = Box("guide-content", sample);
            int nextGarden = Campaign.NextUnfinished;
            Text("A little garden break?", "guide-title", copy);
            Text(nextGarden >= 0 ? "Pip saved you a spot in Level " + Campaign.levels[nextGarden].number + ". Ready for a little bloom?" :
                "Every garden is complete! We'll pause reminders until there is a new garden.", "guide-copy", copy);
            Text("Off by default. At most two quiet reminders while you're away, never sooner than 24 hours after playing. Coming back clears the old reminders.", "settings-note", dialog);
            var hours = new System.Collections.Generic.List<string> { "Morning · 9 AM", "Afternoon · 1 PM", "Evening · 6 PM", "Evening · 8 PM" };
            var time = new DropdownField("Around", hours, Array.IndexOf(GardenReminderPlan.Hours, GardenReminderPlan.ValidHour(Campaign.data.reminderHour)));
            time.name = "reminder-time"; time.AddToClassList("reminder-picker"); dialog.Add(time);
            time.RegisterValueChangedCallback(_ => { Campaign.data.reminderHour = GardenReminderPlan.Hours[time.index]; reminders?.Cancel(); Save(); });
            string stateText = !GardenReminders.Supported ? "Phone notifications are available in the Android or iOS app." :
                Campaign.data.gardenReminders ? (reminders.Allowed ? "Reminders are on." : "Reminders are enabled here, but blocked in your phone settings.") : "Reminders are off.";
            Text(result ?? stateText, "social-feedback", dialog).name = "reminder-status";
            var enable = Button(Campaign.data.gardenReminders ? "Turn off reminders" : "Enable reminders", () => {}, dialog, "action primary settings-action");
            enable.name = "enable-reminders";
            enable.clicked += () => {
                if (Campaign.data.gardenReminders) { Campaign.data.gardenReminders = false; reminders.Cancel(); Save(); ShowRemindersMessage("Reminders are off. Come back whenever you like."); }
                else { enable.SetEnabled(false); StartCoroutine(EnableReminders(dialog)); }
            };
            enable.SetEnabled(GardenReminders.Supported && !reminders.Requesting);
            if (GardenReminders.Supported)
                Button("Phone notification settings", () => reminders.OpenPhoneSettings(), dialog, "action settings-action").name = "phone-notification-settings";
        }
        IEnumerator EnableReminders(VisualElement origin)
        {
            yield return reminders.RequestPermission(granted => {
                if (Campaign == null) return;
                Campaign.data.gardenReminders = granted; Save();
                if (origin.panel != null) ShowRemindersMessage(granted ? "All set. Pip will send a gentle hello when you're away." : "No problem. Reminders stay off. You can allow them later in your phone settings.");
            });
        }
    }
}
