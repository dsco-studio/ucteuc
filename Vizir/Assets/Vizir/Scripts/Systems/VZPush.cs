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
        [DllImport("__Internal")] static extern void _COPushSchedule(int slot, double seconds, string title, string body);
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
        static void _COPushSchedule(int slot, double seconds, string title, string body) { Debug.Log("Vizir hatirlatma (editor): " + slot + " " + Mathf.RoundToInt((float)(seconds / 60)) + " dk sonra: " + body); }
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
            // bugunun mektubu cozulmediyse bu aksam, cozulduyse yarin; donmezse 3. ve 7. gun birer kez daha (sonra susar)
            var now = DateTime.Now; var at = now.Date.AddHours(Hour); if (!VZSave.MektupAcik || VZSave.MektupBitti || at <= now.AddMinutes(30)) at = at.AddDays(1);
            _COPushSchedule(0, (at - now).TotalSeconds, VZLoc.T("ad"), Metin());
            _COPushSchedule(1, (at.AddDays(2) - now).TotalSeconds, VZLoc.T("hatirlat.b2"), VZLoc.T("hatirlat.ciy"));
            _COPushSchedule(2, (at.AddDays(6) - now).TotalSeconds, VZLoc.T("hatirlat.b3"), VZLoc.F("hatirlat.bolum", VZSave.level));
        }
        static string Metin() => VZSave.MektupSeri >= 2 ? VZLoc.F("hatirlat.seri", VZSave.MektupSeri) : VZLoc.T(VZSave.MektupAcik ? "hatirlat.mektup" : "hatirlat.metin");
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
