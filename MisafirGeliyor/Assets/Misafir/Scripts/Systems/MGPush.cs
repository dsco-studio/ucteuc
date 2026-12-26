using System;
using System.Runtime.InteropServices;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

namespace MisafirGeliyor
{
    // Aksam hatirlatmasi (yerel bildirim, saat 20:00). Yalnizca oyuncu Ayarlar'dan acarsa calisir.
    // Ayarlar'dan acilip kapatilir. Bildirim cihazda zamanlanir; veri toplanmaz.
    public static class MGPush
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void _COPushRequest();
        [DllImport("__Internal")] static extern void _COPushSchedule(int slot, double seconds, string title, string body);
        [DllImport("__Internal")] static extern void _COPushCancel();
#elif UNITY_ANDROID && !UNITY_EDITOR
        // v1.2 Android: Unity Mobile Notifications paketi (com.unity.mobile.notifications)
        const string Channel = "misafir_hatirlat";
        static bool channelReady;
        static void EnsureChannel()
        {
            if (channelReady) return;
            channelReady = true;
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(Channel, MGLoc.T("ad"), MGLoc.T("ayar.hatirlat"), Importance.Default));
        }
        static void _COPushRequest()
        {
            EnsureChannel();
            // Android 13+: bildirim izni (diger surumlerde hemen "izinli" doner)
            if (AndroidNotificationCenter.UserPermissionToPost != PermissionStatus.Allowed) new PermissionRequest();
        }
        static void _COPushSchedule(int slot, double seconds, string title, string body)
        {
            EnsureChannel();
            if (slot == 0) AndroidNotificationCenter.CancelAllScheduledNotifications();
            var n = new AndroidNotification { Title = title, Text = body, FireTime = DateTime.Now.AddSeconds(seconds) };
            AndroidNotificationCenter.SendNotification(n, Channel);
        }
        static void _COPushCancel()
        {
            AndroidNotificationCenter.CancelAllScheduledNotifications();
        }
#else
        static void _COPushRequest() { }
        static void _COPushSchedule(int slot, double seconds, string title, string body) { Debug.Log("MisafirGeliyor hatirlatma (editor): " + slot + " " + Mathf.RoundToInt((float)(seconds / 60)) + " dk sonra: " + body); }
        static void _COPushCancel() { }
#endif
        public const int Hour = 20;

        public static void Toggle(bool on)
        {
            if (on) { _COPushRequest(); Reschedule(); }
            else _COPushCancel();
        }

        // yarin 20:00
        public static void Reschedule()
        {
            if (!MGSave.remind) { _COPushCancel(); return; }
            // yarin aksam; donmezse 3. ve 7. gun birer kez daha (sonra susar)
            var now = DateTime.Now; var at = now.Date.AddHours(Hour).AddDays(1);
            _COPushSchedule(0, (at - now).TotalSeconds, MGLoc.T("ad"), MGLoc.T("hatirlat.1"));
            _COPushSchedule(1, (at.AddDays(2) - now).TotalSeconds, MGLoc.T("ad"), MGLoc.T("hatirlat.2"));
            _COPushSchedule(2, (at.AddDays(6) - now).TotalSeconds, MGLoc.T("ad"), MGLoc.F("hatirlat.3", MGSave.level));
        }
    }

    // iCloud anahtar-deger yedegi: MGSave tum ilerlemeyi JSON olarak yazar; acilista iCloud'daki kayit daha ilerideyse o alinir.
    public static class MGCloud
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
