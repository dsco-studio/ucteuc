using System.Collections.Generic;
using UnityEngine;

namespace PatiVapuru
{
    // Ses efektleri (havuzlu), liman ambiyansi ve iki muzik.
    public class PVAudio : MonoBehaviour
    {
        static PVAudio I;
        readonly List<AudioSource> pool = new List<AudioSource>();
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource amb;
        // muzik: ekrana gore parca, aralarinda capraz gecis
        readonly AudioSource[] mus = new AudioSource[2];
        readonly float[] musW = { 1f, 0f };
        static readonly string[] Tracks = { "mus_menu", "mus_game", "mus_gece", "mus_game2" };   // 0 menu, 1 ve 3 oyun (sefer sefer degisir), 2 gece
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
            I = go.AddComponent<PVAudio>();
            for (int i = 0; i < 14; i++)
            {
                var s = go.AddComponent<AudioSource>();
                s.playOnAwake = false;
                I.pool.Add(s);
            }
            I.amb = go.AddComponent<AudioSource>();
            I.amb.loop = true;
            I.amb.playOnAwake = false;
            I.amb.volume = 0f;
            I.amb.clip = Resources.Load<AudioClip>("Audio/amb_liman");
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
            if (I == null || !PVSave.sfx) return;
            var c = I.Clip(name);
            if (c == null) return;
            if (PVDebugTour.VideoMode) Debug.Log("VSES|" + name + "|" + volume.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + pitch.ToString(System.Globalization.CultureInfo.InvariantCulture));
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
            if (I.amb.clip != null && PVSave.sfx && !I.amb.isPlaying) I.amb.Play();
            var m = I.mus[I.cur];
            if (m.clip != null && PVSave.music && !m.isPlaying) m.Play();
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
            duckTimer -= PVTime.Dt;
            duck = Mathf.MoveTowards(duck, duckTimer > 0 ? 0.25f : 1f, PVTime.Dt * 1.5f);
            float dt = PVTime.Dt;
            float mt = PVSave.music ? 0.30f * duck : 0f;
            musVol = Mathf.MoveTowards(musVol, mt, dt * 0.4f);
            var a = mus[cur];
            int nx = 1 - cur;
            if (PVSave.music && a.clip != null)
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
                if (musVol <= 0.001f && !PVSave.music && mus[i].isPlaying) mus[i].Pause();
            }
            float target = PVSave.sfx ? (PVSave.music ? 0.16f : 0.34f) : 0f;
            amb.volume = Mathf.MoveTowards(amb.volume, target, PVTime.Dt * 0.5f);
            if (amb.volume <= 0.001f && !PVSave.sfx && amb.isPlaying) amb.Pause();
            if (PVSave.sfx && !amb.isPlaying && amb.clip != null) amb.Play();
        }

        // ---- oyunun sesleri ----
        static float sonMiyav; static float T => PVTime.T;
        public static void Tap() => Play("sfx_tik", 0.7f);
        public static void Kilit() => Play("sfx_kilit", 0.8f, 0.02f);
        public static void Zipla() => Play("sfx_zipla" + Random.Range(1, 3), 0.42f, 0.06f);
        public static void Suya() => Play("sfx_suya" + Random.Range(1, 3), 0.5f, 0.07f);
        public static void Duduk() => Play("sfx_duduk" + Random.Range(1, 3), 0.55f, 0.03f);
        public static void Bindi(int sira) { Play("sfx_pat", 0.75f, 0.01f, 1f + Mathf.Min(sira, 9) * 0.075f); if (T - sonMiyav > 0.55f && Random.value < 0.5f) { sonMiyav = T; Play("sfx_mir" + Random.Range(1, 5), 0.38f, 0.08f); } }
        public static void Miyav(float v = 0.55f) { if (T - sonMiyav < 0.18f) return; sonMiyav = T; Play("sfx_miyav" + Random.Range(1, 5), v, 0.08f); }
        public static void Tin(float p = 1) => Play("sfx_tin", 0.6f, 0f, p);
        public static void Win() { Duck(3f); Play("sfx_kazan", 0.95f, 0f); }
        public static void Fail() { Duck(2f); Play("sfx_uzgun", 0.9f, 0f); }
        public static void Coin() => Play("sfx_balik", 0.6f, 0.06f);
        public static void Odul() => Play("sfx_tin", 0.7f, 0.02f, 1.12f);
        public static void Insa() => Play("sfx_insa", 0.9f, 0f);
    }
}
