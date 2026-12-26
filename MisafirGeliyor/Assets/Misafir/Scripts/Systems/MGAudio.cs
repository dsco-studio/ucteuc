using System.Collections.Generic;
using UnityEngine;

namespace MisafirGeliyor
{
    // Ses efektleri (havuzlu), ev ambiyansi ve muzikler.
    public class MGAudio : MonoBehaviour
    {
        static MGAudio I;
        readonly List<AudioSource> pool = new List<AudioSource>();
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource amb;
        // muzik: ekrana gore parca, aralarinda capraz gecis
        readonly AudioSource[] mus = new AudioSource[2];
        readonly float[] musW = { 1f, 0f };
        static readonly string[] Tracks = { "mus_ev", "mus_oyun1", "mus_oyun2" };   // 0 ev, 1-2 oyun (bolumden bolume degisir)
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
            I = go.AddComponent<MGAudio>();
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
            I.amb.clip = Resources.Load<AudioClip>("Audio/amb_ev");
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
            if (I == null || !MGSave.sfx) return;
            var c = I.Clip(name);
            if (c == null) return;
            if (MGDebugTour.VideoMode) Debug.Log("VSES|" + name + "|" + volume.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + pitch.ToString(System.Globalization.CultureInfo.InvariantCulture));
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
            if (I.amb.clip != null && MGSave.sfx && !I.amb.isPlaying) I.amb.Play();
            var m = I.mus[I.cur];
            if (m.clip != null && MGSave.music && !m.isPlaying) m.Play();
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
            duckTimer -= MGTime.Dt;
            duck = Mathf.MoveTowards(duck, duckTimer > 0 ? 0.25f : 1f, MGTime.Dt * 1.5f);
            float dt = MGTime.Dt;
            float mt = MGSave.music ? 0.30f * duck : 0f;
            musVol = Mathf.MoveTowards(musVol, mt, dt * 0.4f);
            var a = mus[cur];
            int nx = 1 - cur;
            if (MGSave.music && a.clip != null)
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
                if (musVol <= 0.001f && !MGSave.music && mus[i].isPlaying) mus[i].Pause();
            }
            float target = MGSave.sfx ? (MGSave.music ? 0.16f : 0.34f) : 0f;
            amb.volume = Mathf.MoveTowards(amb.volume, target, MGTime.Dt * 0.5f);
            if (amb.volume <= 0.001f && !MGSave.sfx && amb.isPlaying) amb.Pause();
            if (MGSave.sfx && !amb.isPlaying && amb.clip != null) amb.Play();
        }

        // ---- oyunun sesleri ----
        static float T => MGTime.T; static float sonIn;
        public static void Tap() => Play("sfx_tik", 0.7f);
        public static void Olmaz() => Play("sfx_olmaz", 0.6f, 0.03f);
        public static void Dokul(int i) => Play("sfx_pat", 0.55f, 0.12f, 0.75f + i * 0.05f);
        public static void Pat(float v) => Play("sfx_pat", v, 0.08f);
        public static void Sepete(int k, int n) { sonIn = T; Play("sfx_sepet", 0.75f, 0.01f, 1f + Mathf.Min(k - 1, 6) * 0.09f); }
        public static void Dolaba(int d, int g) => Play("sfx_dolap", 0.75f, 0.03f, 1.05f - 0.05f * d);
        public static void Dolaptan() => Play("sfx_vin", 0.35f, 0.08f, 1.2f);
        public static void SepetTamam() => Play("sfx_tamam", 0.8f, 0.01f);
        public static void Gicirti() => Play("sfx_gicirti", 0.8f, 0f);
        public static void Patlama() { Duck(2f); Play("sfx_patlama", 1f, 0f); }
        public static void Vin() => Play("sfx_vin", 0.7f, 0.02f);
        public static void Sap() => Play("sfx_sap", 0.95f, 0f);
        public static void Supur() => Play("sfx_supur", 0.7f, 0.02f);
        public static void Supurge() => Play("sfx_supurge", 0.7f, 0f);
        public static void Zil() => Play("sfx_zil", 0.8f, 0f);
        public static void KapiSes() => Play("sfx_kapi", 0.7f, 0.02f);
        public static void Hop() => Play("sfx_hop", 0.45f, 0.08f);
        public static void Konus(int k) => Play("sfx_konus" + (1 + Mathf.Abs(k) % 3), 0.6f, 0.05f);
        public static void Win() { Duck(3f); Play("sfx_kazan", 0.9f, 0f); }
        public static void Fail() { Duck(2f); Play("sfx_uzgun", 0.8f, 0f); }
        public static void Coin() => Play("sfx_altin", 0.6f, 0.05f);
        public static void Odul() => Play("sfx_tamam", 0.8f, 0.02f, 1.12f);
    }
}
