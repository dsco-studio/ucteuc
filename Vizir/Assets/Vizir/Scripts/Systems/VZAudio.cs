using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    // Ses efektleri (havuzlu) ve bahce ambiyansi.
    public class VZAudio : MonoBehaviour
    {
        static VZAudio I;
        readonly List<AudioSource> pool = new List<AudioSource>();
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource amb;
        // muzik: ekrana gore parca, aralarinda capraz gecis
        readonly AudioSource[] mus = new AudioSource[2];
        readonly float[] musW = { 1f, 0f };
        static readonly string[] Tracks = { "mus_menu", "mus_game", "mus_gece" };   // 0 menu, 1 oyun, 2 ek parca
        const float XFade = 1.6f;
        int cur;                             // calan kaynak
        readonly int[] parca = { 0, 1 };     // kaynaklara yuklu parcalar
        int istenen;                         // calmasi istenen parca
        float musVol;
        bool xfading;
        float duck = 1f;          // kazanma muzigi calarken muzik kisilir
        int next;

        public static void Create(Transform parent)
        {
            var go = new GameObject("Ses");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<VZAudio>();
            for (int i = 0; i < 10; i++)
            {
                var s = go.AddComponent<AudioSource>();
                s.playOnAwake = false;
                I.pool.Add(s);
            }
            I.amb = go.AddComponent<AudioSource>();
            I.amb.loop = true;
            I.amb.playOnAwake = false;
            I.amb.volume = 0f;
            // v1.2: bahce ambiyansi kaldirildi (kullanici istegi) -> amb kaynagi bos kalir
            for (int i = 0; i < 2; i++)
            {
                var m = go.AddComponent<AudioSource>();
                m.loop = true;
                m.playOnAwake = false;
                m.volume = 0f;
                m.clip = Resources.Load<AudioClip>("Audio/" + Tracks[i]);
                I.mus[i] = m;
            }
            ApplyAmbience();
        }

        AudioClip Clip(string name)
        {
            if (!clips.TryGetValue(name, out var c))
            {
                c = Resources.Load<AudioClip>("Audio/" + name);
                clips[name] = c;
            }
            return c;
        }

        public static void Play(string name, float volume = 1f, float pitchJitter = 0.04f, float pitch = 1f)
        {
            if (I == null || !VZSave.sfx) return;
            var c = I.Clip(name);
            if (c == null) return;
            if (VZDebugTour.VideoMode) Debug.Log("VSES|" + name + "|" + volume.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + pitch.ToString(System.Globalization.CultureInfo.InvariantCulture));
            var s = I.pool[I.next];
            I.next = (I.next + 1) % I.pool.Count;
            s.pitch = pitch * (1f + Random.Range(-pitchJitter, pitchJitter));
            s.volume = volume;
            s.clip = c;
            s.Play();
        }

        public static void ApplyAmbience()
        {
            if (I == null) return;
            if (I.amb.clip != null && false && !I.amb.isPlaying) I.amb.Play();
            var m = I.mus[I.cur];
            if (m.clip != null && VZSave.music && !m.isPlaying) m.Play();
        }

        // gelistirme: siradaki parcaya gecisi hemen baslat
        public static void DebugNextTrack()
        {
            if (I == null) return;
            I.istenen = (I.istenen + 1) % Tracks.Length;
        }

        public static void SetGameMusic(bool game) => SetMusic(game ? 1 : 0);
        public static void SetMusic(int k) { if (I != null) I.istenen = Mathf.Clamp(k, 0, Tracks.Length - 1); }

        public static string NowPlaying => I == null ? "" : Tracks[I.parca[I.cur]] + (I.xfading ? " -> " + Tracks[I.parca[1 - I.cur]] : "");

        public static void Duck(float seconds)
        {
            if (I != null) I.duckTimer = seconds;
        }
        float duckTimer;

        void Update()
        {
            if (amb == null) return;
            // muzik: kazanma sesinde kisa sureligine kisilir
            duckTimer -= VZTime.Dt;
            duck = Mathf.MoveTowards(duck, duckTimer > 0 ? 0.25f : 1f, VZTime.Dt * 1.5f);
            float dt = VZTime.Dt;
            float mt = VZSave.music ? 0.30f * duck : 0f;
            musVol = Mathf.MoveTowards(musVol, mt, dt * 0.4f);
            var a = mus[cur];
            int nx = 1 - cur;
            if (VZSave.music && a.clip != null)
            {
                if (!a.isPlaying) a.Play();
                if (xfading && !mus[nx].isPlaying) mus[nx].Play();
                // v2.0: menude menu parcasi, oyunda oyun parcasi (yumusak gecis)
                if (!xfading && istenen != parca[cur])
                {
                    if (parca[nx] != istenen) { parca[nx] = istenen; mus[nx].clip = Resources.Load<AudioClip>("Audio/" + Tracks[istenen]); }
                    if (mus[nx].clip == null) { istenen = parca[cur]; return; }
                    xfading = true;
                    mus[nx].time = 0f;
                    mus[nx].Play();
                }
                if (xfading)
                {
                    musW[cur] = Mathf.Max(0f, musW[cur] - dt / XFade);
                    musW[nx] = Mathf.Min(1f, musW[nx] + dt / XFade);
                    if (musW[cur] <= 0f)
                    {
                        a.Stop();
                        cur = nx;
                        xfading = false;
                    }
                }
            }
            for (int i = 0; i < 2; i++)
            {
                mus[i].volume = musVol * musW[i];
                if (musVol <= 0.001f && !VZSave.music && mus[i].isPlaying) mus[i].Pause();
            }
            float target = false ? (VZSave.music ? 0.22f : 0.5f) : 0f;
            amb.volume = Mathf.MoveTowards(amb.volume, target, VZTime.Dt * 0.5f);
            if (amb.volume <= 0.001f && !false && amb.isPlaying) amb.Pause();
            if (false && !amb.isPlaying && amb.clip != null) amb.Play();
        }

        public static void Tap() => Play("sfx_tap", 0.6f);
        // harf secme: yol uzadikca perde yukselir
        static readonly float[] Perde = { 1f, 1.122f, 1.26f, 1.335f, 1.498f, 1.682f, 1.888f, 2f, 2.245f, 2.52f };
        public static void Harf(int k) => Play("sfx_harf", 0.6f, 0f, Perde[Mathf.Clamp(k, 0, Perde.Length - 1)]);
        public static void Error() => Play("sfx_hata", 0.6f, 0f);
        public static void Win() { Duck(3.5f); Play("sfx_kazan", 0.9f, 0f); }
        public static void Fail() { Duck(2f); Play("sfx_kaybet", 0.8f, 0f); }
        public static void Coin() => Play("sfx_bal", 0.7f, 0.08f);
        public static void Odul() => Play("sfx_odul", 0.8f, 0.03f);
    }
}
