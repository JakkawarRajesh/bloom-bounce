using System;
using System.Collections.Generic;

namespace BloomBounce.Core
{
    public sealed class GardenReminder
    {
        public int id, levelNumber;
        public DateTime when;
        public string title, body;
    }
    public static class GardenReminderPlan
    {
        public const int FirstId = 72101, SecondId = 72102;
        public static readonly int[] Hours = { 9, 13, 18, 20 };
        public static int ValidHour(int hour) => Array.IndexOf(Hours, hour) >= 0 ? hour : 18;
        public static List<GardenReminder> Create(Campaign campaign, DateTime now)
        {
            var result = new List<GardenReminder>();
            if (campaign == null || !campaign.data.gardenReminders || campaign.NextUnfinished < 0) return result;
            var level = campaign.levels[campaign.NextUnfinished];
            var first = now.Date.AddDays(1).AddHours(ValidHour(campaign.data.reminderHour));
            // Never nudge immediately after a session, or repeatedly on the same day.
            if (first < now.AddHours(24)) first = first.AddDays(1);
            result.Add(new GardenReminder { id = FirstId, levelNumber = level.number, when = first,
                title = "A little garden break?",
                body = "Pip saved you a spot in Level " + level.number + ". Ready for a little bloom?" });
            result.Add(new GardenReminder { id = SecondId, levelNumber = level.number, when = first.AddDays(2),
                title = "Your next garden is waiting",
                body = "Level " + level.number + " is ready whenever you are. One little puzzle, at your pace." });
            return result;
        }
    }
}
