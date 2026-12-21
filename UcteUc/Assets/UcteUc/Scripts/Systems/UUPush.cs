using System;
using System.Runtime.InteropServices;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

namespace UcteUc
{
    // Gunun cayi hatirlatmasi (yerel bildirim, saat 20:00). Izin ilk gunluk cay bittiginde, oyuncuya sorularak istenir.
    // Ayarlar'dan acilip kapatilir. Bildirim cihazda zamanlanir; veri toplanmaz.
    public static class UUPush
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void _COPushRequest();
        [DllImport("__Internal")] static extern void _COPushSchedule(double seconds, string title, string body);
        [DllImport("__Internal")] static extern void _COPushCancel();
#elif UNITY_ANDROID && !UNITY_EDITOR
        // v1.2 Android: Unity Mobile Notifications paketi (com.unity.mobile.notifications)
        const string Channel = "gunun_cayi";
        static bool channelReady;
        static void EnsureChannel()
        {
            if (channelReady) return;
            channelReady = true;
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(Channel, UULoc.T("daily.title"), UULoc.T("push.body"), Importance.Default));
        }
        static void _COPushRequest()
        {
            EnsureChannel();
            // Android 13+: bildirim izni (diger surumlerde hemen "izinli" doner)
            if (AndroidNotificationCenter.UserPermissionToPost != PermissionStatus.Allowed) new PermissionRequest();
        }
        static void _COPushSchedule(double seconds, string title, string body)
        {
            EnsureChannel();
            AndroidNotificationCenter.CancelAllScheduledNotifications();
            var n = new AndroidNotification { Title = title, Text = body, FireTime = DateTime.Now.AddSeconds(seconds) };
            AndroidNotificationCenter.SendNotification(n, Channel);
        }
        static void _COPushCancel()
        {
            AndroidNotificationCenter.CancelAllScheduledNotifications();
        }
#else
        static void _COPushRequest() { }
        static void _COPushSchedule(double seconds, string title, string body) { Debug.Log("Ucte Uc hatirlatma (editor): " + Mathf.RoundToInt((float)(seconds / 60)) + " dk sonra: " + body); }
        static void _COPushCancel() { }
#endif
        public const int Hour = 20;

        public static void OnSettingChanged(bool on)
        {
            if (on) { _COPushRequest(); Reschedule(); }
            else _COPushCancel();
        }

        // bugunun cayi bittiyse yarin 20:00, bitmediyse bugun 20:00 (gectiyse yarin)
        public static void Reschedule()
        {
            if (!UUSave.remind) { _COPushCancel(); return; }
            var now = DateTime.Now;
            var at = now.Date.AddHours(Hour);
            if (UUSave.DailyDoneToday || at <= now.AddMinutes(5)) at = at.AddDays(1);
            int streak = UUSave.DailyStreakNow;
            string body = streak > 0 ? UULoc.F("push.bodyStreak", streak) : UULoc.T("push.body");
            _COPushSchedule((at - now).TotalSeconds, UULoc.T("push.title"), body);
        }

        // ilk gunluk cay bitince bir kez sorulur
        public static void AskOnce()
        {
            if (UUSave.remindAsked) return;
            UUSave.remindAsked = true;
            UUSave.Save();
            UUAsk.Show(UULoc.T("push.askT"), UULoc.T("push.askB"), UULoc.T("push.yes"), () =>
            {
                UUSave.remind = true;
                UUSave.Save();
                OnSettingChanged(true);
            });
        }
    }

    // iCloud anahtar-deger yedegi: UUSave tum ilerlemeyi JSON olarak yazar; acilista iCloud'daki kayit daha ilerideyse o alinir.
    public static class UUCloud
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void _COCloudSet(string json);
        [DllImport("__Internal")] static extern string _COCloudGet();
        public static void Push(string json) { try { _COCloudSet(json); } catch (Exception) { } }
        public static string Pull() { try { return _COCloudGet(); } catch (Exception) { return null; } }
#else
        public static void Push(string json) { }
        public static string Pull() => null;
#endif
    }
}
