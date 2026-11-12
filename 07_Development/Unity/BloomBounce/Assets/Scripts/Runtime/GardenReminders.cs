using System;
using System.Collections;
using BloomBounce.Core;
using UnityEngine;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif

namespace BloomBounce
{
    // Only these two IDs belong to this feature. Never cancel another feature's notifications.
    public sealed class GardenReminders
    {
        const string Channel = "bloom_garden_gentle_v1";
        string consumedTap, initialTap;
        public bool Requesting { get; private set; }
        public static bool Supported
        {
            get {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
                return true;
#else
                return false;
#endif
            }
        }
        public bool Allowed
        {
            get {
                try {
#if UNITY_ANDROID && !UNITY_EDITOR
                    return AndroidNotificationCenter.UserPermissionToPost == PermissionStatus.Allowed &&
                        AndroidNotificationCenter.GetNotificationChannel(Channel).Importance != Importance.None;
#elif UNITY_IOS && !UNITY_EDITOR
                    var status = iOSNotificationCenter.GetNotificationSettings().AuthorizationStatus;
                    return status == AuthorizationStatus.Authorized || status == AuthorizationStatus.Provisional;
#else
                    return false;
#endif
                } catch (Exception) { return false; }
            }
        }
        public GardenReminders()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try {
                AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel {
                    Id = Channel, Name = "Garden reminders", Description = "A gentle invitation to your next unfinished garden.",
                    Importance = Importance.Low, EnableVibration = false, EnableLights = false, CanShowBadge = false
                });
            } catch (Exception ex) { Debug.LogWarning("Garden reminders unavailable: " + ex.Message); }
#endif
            initialTap = ReadTap();
            Cancel();
        }
        public IEnumerator RequestPermission(Action<bool> completed)
        {
            if (Requesting) yield break;
            Requesting = true;
            bool granted = false;
            try {
#if UNITY_ANDROID && !UNITY_EDITOR
                var request = new PermissionRequest();
                while (request.Status == PermissionStatus.RequestPending) yield return null;
                granted = request.Status == PermissionStatus.Allowed;
#elif UNITY_IOS && !UNITY_EDITOR
                using (var request = new AuthorizationRequest(AuthorizationOption.Alert, false)) {
                    while (!request.IsFinished) yield return null;
                    granted = request.Granted;
                }
#else
                yield return null;
#endif
            } finally { Requesting = false; }
            completed(granted && Allowed);
        }
        public void Cancel()
        {
            try {
#if UNITY_ANDROID && !UNITY_EDITOR
                AndroidNotificationCenter.CancelNotification(GardenReminderPlan.FirstId);
                AndroidNotificationCenter.CancelNotification(GardenReminderPlan.SecondId);
#elif UNITY_IOS && !UNITY_EDITOR
                foreach (int id in new[] { GardenReminderPlan.FirstId, GardenReminderPlan.SecondId }) {
                    iOSNotificationCenter.RemoveScheduledNotification("bloom-" + id);
                    iOSNotificationCenter.RemoveDeliveredNotification("bloom-" + id);
                }
#endif
            } catch (Exception ex) { Debug.LogWarning("Could not clear garden reminders: " + ex.Message); }
        }
        public void Schedule(Campaign campaign)
        {
            Cancel();
            if (Requesting || !Allowed) return;
            try {
                foreach (var item in GardenReminderPlan.Create(campaign, DateTime.Now)) {
#if UNITY_ANDROID && !UNITY_EDITOR
                    var notification = new AndroidNotification {
                        Title = item.title, Text = item.body, FireTime = item.when, SmallIcon = "bloom_reminder",
                        IntentData = "garden:" + item.levelNumber + ":" + item.when.Ticks, ShouldAutoCancel = true, ShowInForeground = false
                    };
                    AndroidNotificationCenter.SendNotificationWithExplicitID(notification, Channel, item.id);
#elif UNITY_IOS && !UNITY_EDITOR
                    iOSNotificationCenter.ScheduleNotification(new iOSNotification {
                        Identifier = "bloom-" + item.id, Title = item.title, Body = item.body,
                        ShowInForeground = false, SoundType = NotificationSoundType.None, ThreadIdentifier = "bloom-garden", Data = "garden:" + item.levelNumber,
                        Trigger = new iOSNotificationCalendarTrigger {
                            Year = item.when.Year, Month = item.when.Month, Day = item.when.Day,
                            Hour = item.when.Hour, Minute = 0, Second = 0, Repeats = false
                        }
                    });
#endif
                }
            } catch (Exception ex) { Debug.LogWarning("Could not schedule garden reminders: " + ex.Message); }
        }
        string ReadTap()
        {
            try {
#if UNITY_ANDROID && !UNITY_EDITOR
                return AndroidNotificationCenter.GetLastNotificationIntent()?.Notification.IntentData;
#elif UNITY_IOS && !UNITY_EDITOR
                return iOSNotificationCenter.GetLastRespondedNotification()?.Data;
#else
                return null;
#endif
            } catch (Exception) { return null; }
        }
        public bool TakeOpenedNotification()
        {
            string data = ReadTap() ?? initialTap;
            initialTap = null;
            if (string.IsNullOrEmpty(data) || !data.StartsWith("garden:", StringComparison.Ordinal) || data == consumedTap) return false;
            consumedTap = data; return true;
        }
        public void OpenPhoneSettings()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidNotificationCenter.OpenNotificationSettings(Channel);
#elif UNITY_IOS && !UNITY_EDITOR
            Application.OpenURL("app-settings:");
#endif
        }
    }
}
