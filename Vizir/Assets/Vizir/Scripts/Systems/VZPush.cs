using System;
using System.Runtime.InteropServices;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

namespace Vizir
{
    // Aksam hatirlatmasi (yerel bildirim, saat 20:00). Yalnizca oyuncu Ayarlar'dan acarsa calisir.
    // Ayarlar'dan acilip kapatilir. Bildirim cihazda zamanlanir; veri toplanmaz.
    public static class VZPush
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void _COPushRequest();
        [DllImport("__Internal")] static extern void _COPushSchedule(double seconds, string title, string body);
        [DllImport("__Internal")] static extern void _COPushCancel();
#elif UNITY_ANDROID && !UNITY_EDITOR
        // v1.2 Android: Unity Mobile Notifications paketi (com.unity.mobile.notifications)
        const string Channel = "vizir_hatirlat";
        static bool channelReady;
        static void EnsureChannel()
        {
            if (channelReady) return;
            channelReady = true;
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(Channel, VZLoc.T("ad"), VZLoc.T("ayar.hatirlat"), Importance.Default));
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
        static void _COPushSchedule(double seconds, string title, string body) { Debug.Log("Vizir hatirlatma (editor): " + Mathf.RoundToInt((float)(seconds / 60)) + " dk sonra: " + body); }
        static void _COPushCancel() { }
#endif
        public const int Hour = 20;

        public static void OnSettingChanged(bool on)
        {
            if (on) { _COPushRequest(); Reschedule(); }
            else _COPushCancel();
        }

        // yarin 20:00
        public static void Reschedule()
        {
            if (!VZSave.remind) { _COPushCancel(); return; }
            var now = DateTime.Now; var at = now.Date.AddHours(Hour).AddDays(1);
            _COPushSchedule((at - now).TotalSeconds, VZLoc.T("ad"), VZLoc.T("hatirlat.metin"));
        }
    }

    // iCloud anahtar-deger yedegi: VZSave tum ilerlemeyi JSON olarak yazar; acilista iCloud'daki kayit daha ilerideyse o alinir.
    public static class VZCloud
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
