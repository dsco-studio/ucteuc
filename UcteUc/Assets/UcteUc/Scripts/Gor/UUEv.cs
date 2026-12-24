using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // Ana sayfanin dunyasi (2.0): ayni oyuncak carsinin tamami. Sokak iki yaninda 16 dukkan (acilanlar tenteli ve esyali, sirasi gelmeyenler kepenkli),
    // ustunden kemerler, bayrak ve fener ipleri gecer; insanlar gezinir, guvercinler yem yer. Onde Hayri Usta el sallar.
    // Kamera oyuncunun bulundugu dukkana bakar; carsida ilerledikce sokakta da yukari cikilir.
    public class UUEv : MonoBehaviour
    {
        public static readonly Vector3 GunYonu = new Vector3(-.50f, .78f, -.34f);
        const float Egim = 38f, Fov = 24f, Uzak = 37f, Sira = 3.35f, Yan = 2.32f, SokakYari = .86f;
        static bool Az => UUSave.reduceMotion; static float R(float a, float b) => Random.Range(a, b);
        Transform dukkanlar, sus, onde, kolT, basT; readonly List<Yolcu> yolcular = new List<Yolcu>(); readonly List<Kus> kuslar = new List<Kus>(); readonly List<Transform> ipler = new List<Transform>(); Transform isaret; int kurulan = -1, durak = -1; bool genis; Shader esG; Vector3 kamYer; Quaternion kamDon; float selam = 1.2f, zipla;

        public static UUEv Kur(Transform ust) { var g = new GameObject("Ev"); g.transform.SetParent(ust, false); var s = g.AddComponent<UUEv>(); s.Hazirla(); return s; }
        Transform Alt(string ad) { var g = new GameObject(ad); g.transform.SetParent(transform, false); return g.transform; }
        void Hazirla()
        {
            esG = UUModel.Golgelendirici("UUEsya"); var mk = UUModel.Ozel(Color.white, -.14f); mk.renderQueue = 2060; for (int i = 0; i < 3; i++) UUModel.Koy(transform, "kaldirim", new Vector3(0, -.02f, -4 + i * 26.4f), i == 1 ? 180 : 0, 1, mk, false);
            dukkanlar = Alt("Dukkanlar"); sus = Alt("Sus"); onde = Alt("Usta"); isaret = UUModel.Koy(transform, "isaret", Vector3.zero, 0, .62f).transform;
            var mu = UUModel.Ozel(Color.white, .07f); var u = UUModel.Koy(onde, "usta", Vector3.zero, 0, 1, mu, false); u.receiveShadows = true; kolT = UUModel.Koy(onde, "usta_kol", new Vector3(.40f, .80f, -.03f), 0, 1, mu, false).transform;
            foreach (var ad in new[] { "k_hanim", "k_simitci", "k_cocuk", "k_dede", "k_hamal", "k_turist", "k_hanim2", "k_firinci", "k_kaptan", "k_muzisyen" }) { var y = new Yolcu { t = UUModel.Koy(Alt2, ad, Vector3.zero).transform, ad = ad }; y.t.gameObject.SetActive(false); yolcular.Add(y); }
            for (int i = 0; i < 5; i++) { var r = UUModel.Koy(Alt2, "guvercin", Vector3.zero); kuslar.Add(new Kus { t = r.transform, f = r.GetComponent<MeshFilter>(), i = i }); }
        }
        Transform canli; Transform Alt2 { get { if (canli == null) canli = Alt("Canlilar"); return canli; } }

        static int Durak => Mathf.Clamp(UUJourney.CurrentStop, 0, 15);
        float SiraZ(int s) => s * Sira;
        // dukkanlar sirayla: 0 sol, 1 sag, 2 sol ...
        public void Yenile() { Dukkanlar(); if (UUDunya.I != null && UUDunya.I.Simdi == UUDunya.Bakis.Ev) UUDunya.I.Git(UUDunya.Bakis.Ev); }
        void Dukkanlar()
        {
            bool g = UUSutun.Oran > .58f; if (durak == Durak && genis == g && kurulan >= 0) return; durak = Durak; genis = g; kurulan = 1; for (int i = dukkanlar.childCount - 1; i >= 0; i--) Destroy(dukkanlar.GetChild(i).gameObject); for (int i = sus.childCount - 1; i >= 0; i--) Destroy(sus.GetChild(i).gameObject); ipler.Clear();
            int s0 = durak / 2; for (int s = Mathf.Max(-1, s0 - 2); s <= s0 + 6; s++) for (int y = 0; y < 2; y++)
            {
                int i = s * 2 + y; int sag = y == 0 ? -1 : 1; var p = new Vector3(sag * Yan, 0, SiraZ(s)); if (i > 15 || i < 0) { Dolgu(p, sag, i); continue; }
                bool acik = i <= durak; var tm = UUSokak.Temalar[i]; var k = UUModel.Koy(dukkanlar, acik ? "dukkan" : "dukkan_kapali", p, sag * 15f, 1, acik ? UUModel.Malzeme(UUModel.H(tm.t[0])) : UUModel.Malzeme(UUModel.H("E9DCC4"))).transform; Tabela(k, i, acik);
                if (acik) { bool yakin = s <= s0 + 1; for (int q = 0; q < 3; q++) if (yakin || q == 1) Esya(k, tm.e[q == 0 ? 1 : q == 1 ? 0 : 3], new Vector3(-.72f + q * .72f, .72f, -.54f), q * 23 - 20, .50f); if (s <= s0) { Esya(k, tm.e[2], new Vector3(-sag * 1.02f, 0, -1.34f), 25 * sag, .72f); } }
            }
            // kemerler ve ipler
            for (int s = Mathf.Max(-1, s0 - 2); s <= s0 + 6; s++) { if ((s & 1) == 0) { var ip = UUModel.Koy(sus, "ip_fener", new Vector3(0, .25f, SiraZ(s) + .1f), 0, 1.02f).transform; ipler.Add(ip); } if (((s % 3) + 3) % 3 == 2) UUModel.Koy(sus, "kemer", new Vector3(0, 0, SiraZ(s) + Sira * .5f), 0, .94f); }
            var ip0 = new Vector3((durak % 2 == 0 ? -1 : 1) * Yan, 3.55f, SiraZ(durak / 2) + .5f); isaret.localPosition = ip0; isaretY = ip0.y; if (g) for (int s = Mathf.Max(-1, s0 - 2); s <= s0 + 6; s++) for (int sag = -1; sag <= 1; sag += 2) Dolgu(new Vector3(sag * (Yan + 2.75f), 0, SiraZ(s) + Sira * .45f), sag, s * 3 + sag + 40);
            foreach (var y in yolcular) y.t.gameObject.SetActive(false); int n = 0; foreach (var y in yolcular) { if (n >= 7) break; Dogur(y, (n + .5f) / 7f + (n % 2 == 0 ? .01f : -.01f), n % 2 == 0 ? 1 : -1); n++; } foreach (var k in kuslar) { k.b = KusYeri(); k.t.localPosition = k.b; k.aci = R(0, 360); }
        }
        float isaretY;
        // carsinin basinda / sonunda ve genis ekranda yanlarda: bos gecit yerine esya yiginlari
        static readonly string[] Yigin = { "cuval_k", "cuval_s", "sepet_nar", "testi", "sepet_port", "cuval_y", "kilim_rulo", "saksi_gul", "sepet_limon", "saksi_lale", "kazan", "cuval_m" };
        void Dolgu(Vector3 p, int sag, int i) { int h = (i * 7 + 90) % Yigin.Length; UUModel.Koy(dukkanlar, Yigin[h], p + new Vector3(-.55f, 0, -.35f), h * 31, 1.15f); UUModel.Koy(dukkanlar, Yigin[(h + 5) % 12], p + new Vector3(.55f, 0, .1f), h * 57, 1.1f); UUModel.Koy(dukkanlar, Yigin[(h + 3) % 12], p + new Vector3(-.05f, 0, .85f), h * 19, 1.2f); }
        void Esya(Transform k, string ad, Vector3 p, float a, float o) { if (Resources.Load<TextAsset>("Model/" + ad) == null) return; UUModel.Koy(k, ad, p, a, o); }
        readonly Dictionary<int, Material> tabelaM = new Dictionary<int, Material>();
        void Tabela(Transform k, int i, bool acik)
        {
            string ad = UULevels.ItemName(i, 0); int kod = acik ? i : i + 100; if (!tabelaM.TryGetValue(kod, out var m)) { m = new Material(esG) { enableInstancing = false, name = "Tabela" }; m.SetTexture("tEs", Resources.Load<Texture2D>("Art/" + ad)); var kb = Resources.Load<Texture2D>("Kabart/" + ad); if (kb != null) m.SetTexture("tKb", kb); m.SetVector("uKab", new Vector4(.10f, .45f, .6f, 0)); m.SetVector("_Ek", new Vector4(acik ? 0 : .95f, 0, 0, 0)); tabelaM[kod] = m; }
            var r = UUModel.KoyDon(k, "izgara", new Vector3(0, 2.72f, .56f) + Quaternion.Euler(-52, 0, 0) * new Vector3(0, .062f, 0), Quaternion.Euler(-52, 0, 0), new Vector3(.62f, .62f, .62f), m, false);
        }

        public void Kamera(Camera k, out Vector3 yer, out Quaternion don)
        {
            Dukkanlar(); float oran = UUSutun.Oran; k.fieldOfView = Fov; k.nearClipPlane = 9; k.farClipPlane = 66; k.backgroundColor = UUModel.H("8F7148"); don = Quaternion.Euler(Egim, 0, 0); float uz = Uzak * Mathf.Clamp(Mathf.Lerp(1, .80f, (oran - .5f) / .25f), .80f, 1f); var hedef = new Vector3(0, 1.0f, SiraZ(durak / 2) + 2.1f * (uz / Uzak)); yer = hedef - don * Vector3.forward * uz; kamYer = yer; kamDon = don;
            // Usta kameranin onunde: beli dukkan levhasinin arkasinda, basi logonun altinda kalir
            float ch = oran > .6f ? 1920f : 1080f / oran, D = 15.5f, bir = 2 * D * Mathf.Tan(Fov * .5f * Mathf.Deg2Rad) / ch, boy = Mathf.Min(610, ch * .285f), alt = 664 + UUKenar.Alt * ch; float o = boy * bir / 1.92f; onde.localScale = Vector3.one * o; onde.rotation = don * Quaternion.Euler(-6, 0, 0); ustaYer = yer + don * new Vector3(0, (alt - ch * .5f) * bir, D); onde.position = ustaYer;
        }
        Vector3 ustaYer;

        // ---------------- yuruyenler ----------------
        sealed class Yolcu { public Transform t; public string ad; public float x, z, hiz, faz, dur, sonraki, aci, sev; public int yon; }
        float bos;
        float Z0 => SiraZ(durak / 2) - 5.2f; float Z1 => SiraZ(durak / 2) + 14.5f;
        const float Aralik = 2.7f;                                   // ayni seritte ard arda yuruyenler (ustten bakista ust uste binmesin)
        void Dogur(Yolcu y, float oran, int yon = 0) { y.yon = yon != 0 ? yon : Random.value < .5f ? 1 : -1; y.x = -y.yon * R(.46f, .54f); y.z = Mathf.Lerp(Z0, Z1, oran); y.hiz = R(.55f, .95f) * (y.ad == "k_dede" ? .7f : 1); y.faz = R(0, 6); y.sonraki = R(1, 6); y.dur = 0; y.aci = y.yon > 0 ? 180 : 0; y.t.gameObject.SetActive(true); }
        void Yuru(Yolcu y, float dt)
        {
            float h = y.yon > 0 ? 180 : 0; y.faz += dt * (y.sev > 0 ? 9 : y.dur > 0 ? 5 : 5 + y.hiz * 5); if (y.sev > 0) { y.sev -= dt; h = Mathf.Sin(y.faz * .4f) * 18; }
            else if (y.dur > 0) { y.dur -= dt; h = (y.x > 0 ? 34 : -34) + Mathf.Sin(y.faz * .16f) * 16; }
            else
            {
                float on = 99; foreach (var b in yolcular) if (b != y && b.t.gameObject.activeSelf && b.yon == y.yon) { float u = (b.z - y.z) * y.yon; if (u > 0 && u < on) on = u; }
                if (on < Aralik) y.dur = R(.3f, .6f); else { y.z += y.yon * y.hiz * Mathf.Clamp01((on - Aralik) * 2f + .35f) * dt; y.sonraki -= dt; } if (y.sonraki <= 0) { y.dur = R(1.6f, 4f); y.sonraki = R(5, 11); if (y.ad == "k_muzisyen") UUEfekt.Nota(y.t.localPosition + Vector3.up * 1.7f, 1f); }
                if (y.z * y.yon > (y.yon > 0 ? Z1 : -Z0)) { y.t.gameObject.SetActive(false); return; }
            }
            bool yur = y.dur <= 0 && y.sev <= 0; float hop = y.sev > 0 ? Mathf.Abs(Mathf.Sin(y.faz * 1.1f)) * .4f : yur ? Mathf.Abs(Mathf.Sin(y.faz)) * .06f : 0, roll = Az ? 0 : Mathf.Sin(y.faz) * (yur ? 7 : 1.4f); y.aci = Mathf.LerpAngle(y.aci, h, 1 - Mathf.Exp(-dt * 6)); y.t.localPosition = new Vector3(y.x, hop, y.z); y.t.localRotation = Quaternion.Euler(0, y.aci, 0) * Quaternion.Euler(0, 0, roll);
        }
        sealed class Kus { public Transform t; public MeshFilter f; public int i; public Vector3 a, b; public float faz, ucus = -1, aci, bekle; }
        Vector3 KusYeri() => new Vector3(R(-SokakYari, SokakYari), 0, SiraZ(durak / 2) + R(-1.5f, 7f));

        // ustaya dokununca ziplar (UUHome cagirir)
        public void Selam() { zipla = .55f; selam = 2.4f; foreach (var y in yolcular) if (y.t.gameObject.activeSelf && Random.value < .5f) y.sev = R(.6f, 1.2f); foreach (var k in kuslar) if (k.ucus < 0) { k.a = k.t.localPosition; k.b = KusYeri(); k.ucus = 0; } }
        void Update()
        {
            float dt = Mathf.Min(.05f, UUTime.Dt), t = UUTime.T; int say = 0; foreach (var y in yolcular) if (y.t.gameObject.activeSelf) { Yuru(y, dt); say++; }
            bos += dt; if (say < 7 && bos > 1.1f) { bos = R(-1, 0); int yon = Random.value < .5f ? 1 : -1; float zb = yon > 0 ? Z0 : Z1; bool acik = true; foreach (var y in yolcular) if (y.t.gameObject.activeSelf && y.yon == yon && Mathf.Abs(y.z - zb) < Aralik) acik = false; var l = acik ? yolcular.FindAll(q => !q.t.gameObject.activeSelf) : null; if (l != null && l.Count > 0) { var y = l[Random.Range(0, l.Count)]; Dogur(y, 0, yon); y.z = zb; } }
            // usta: hafif sallanir, arada el sallar
            selam -= dt; if (selam < -5.5f) selam = 2.2f; float el = selam > 0 ? Mathf.SmoothStep(0, 1, Mathf.Min(selam, 2.2f - Mathf.Min(selam, 2.2f)) * 5 + .0f) : 0; float s = Az ? 0 : 1; zipla = Mathf.Max(0, zipla - dt); float zz = zipla > 0 ? Mathf.Sin(zipla / .55f * Mathf.PI) : 0;
            kolT.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-24 + Mathf.Sin(t * 1.3f) * 3 * s, 4 + Mathf.Sin(t * 9.5f) * 17 * Mathf.Max(s, .4f), Mathf.Clamp01(selam > 0 ? 1 : 0) * Mathf.Clamp01(selam * 4) * Mathf.Clamp01((2.4f - selam) * 5)));
            onde.position = ustaYer + kamDon * new Vector3(0, zz * .22f * onde.localScale.y, 0); onde.rotation = kamDon * Quaternion.Euler(-6 + Mathf.Sin(t * 1.1f) * 1.2f * s, Mathf.Sin(t * .7f) * 4f * s, Mathf.Sin(t * 1.6f) * 1.6f * s); float n = 1 + Mathf.Sin(t * 2.1f) * .010f * s + zz * .05f; var o = onde.localScale.x; onde.GetChild(0).localScale = new Vector3(1 / Mathf.Sqrt(n), n, 1 / Mathf.Sqrt(n));
            isaret.localPosition = new Vector3(isaret.localPosition.x, isaretY + (Az ? 0 : Mathf.Abs(Mathf.Sin(t * 2.4f)) * .22f), isaret.localPosition.z); isaret.localRotation = Quaternion.Euler(-12, Mathf.Sin(t * 1.2f) * 24, 0); for (int i = 0; i < ipler.Count; i++) if (ipler[i] != null) ipler[i].localRotation = Quaternion.Euler(Mathf.Sin(t * 1.1f + i) * 5 * s, 0, 0);
            foreach (var k in kuslar)
            {
                k.faz += dt; if (k.ucus >= 0) { k.ucus += dt / 1.4f; float q = Mathf.Clamp01(k.ucus), e = q * q * (3 - 2 * q); var p = Vector3.Lerp(k.a, k.b, e); p.y = 3.2f * Mathf.Sin(q * Mathf.PI); var d = k.b - k.a; k.aci = Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg; k.t.localPosition = p; k.t.localRotation = Quaternion.Euler(8, k.aci, Mathf.Sin(k.faz * 7) * 6); k.f.sharedMesh = UUModel.Al(Mathf.Repeat(k.faz * 9, 1) < .5f ? "guvercin_a" : "guvercin_b"); if (q >= 1) { k.ucus = -1; k.f.sharedMesh = UUModel.Al("guvercin"); k.bekle = R(5, 16); } continue; }
                k.bekle -= dt; if (k.bekle < 0 && k.bekle > -dt * 1.5f && !Az) { k.a = k.t.localPosition; k.b = KusYeri(); k.ucus = 0; continue; } float c = Mathf.Repeat(k.faz * .5f + k.i * .37f, 1); k.t.localRotation = Quaternion.Euler(0, k.aci, 0) * Quaternion.Euler(c < .4f ? -Mathf.Max(0, Mathf.Sin(c / .4f * Mathf.PI * 3)) * 32 : 0, 0, 0);
            }
        }
    }
}
