using System;
using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    // Bolum sahnesi: arici cercevesi, arkasinda koyun sokagi, onunde cit ve cicek tarhi. Hareketsiz her sey tek orgude toplanir.
    public partial class VZDunya
    {
        // yerlesim: tuval pikseli, tuval ortasina gore
        public struct Duzen { public Vector2 tahta; public float W, D, ust, levha, hapUst, hapAlt, hapEn, gucUst; public int tohum, bolge; public bool gece; public bool Ayni(Duzen o) => (tahta - o.tahta).sqrMagnitude < 1 && Mathf.Abs(W - o.W) + Mathf.Abs(D - o.D) + Mathf.Abs(ust - o.ust) + Mathf.Abs(hapUst - o.hapUst) + Mathf.Abs(levha - o.levha) < 2 && tohum == o.tohum && bolge == o.bolge && gece == o.gece; }
        Transform bolumK, canliK; VZYigin yB = new VZYigin(), yB2 = new VZYigin(); readonly List<Vector3> isik = new List<Vector3>(); float isikT; MeshRenderer yBR, yerR; Material cimM; Duzen dz; bool dzVar; Vector2 dzTuval;
        public VZTahtaG Tahta { get; private set; } public VZAriG Vizir { get; private set; } readonly List<VZKoylu> koylu = new List<VZKoylu>(); readonly List<(Vector3 yer, Vector3 kapi, float s)> evler = new List<(Vector3, Vector3, float)>(); readonly List<Vector3> baca = new List<Vector3>(); readonly List<VZKelebek> kelebek = new List<VZKelebek>();
        float dumanT, dusT, bocekT;

        void BolumHazirla()
        {
            if (bolumK != null) return; bolumK = VZModel.Bos("Bolum", transform); cimM = VZModel.Malzeme("VZCimen"); yerR = VZModel.Koy(bolumK, "Cimen", VZModel.Orgu("duzlem_y"), cimM, false); yBR = VZModel.Koy(bolumK, "Bahce", yB.Orgu, VZModel.NesneCift); VZModel.Koy(bolumK, "Ot", yB2.Orgu, VZModel.NesneCift, false); canliK = VZModel.Bos("Canli", bolumK);
        }
        // yeni oyun: tahta ve ari bastan kurulur
        public VZTahtaG BolumAc() { BolumHazirla(); if (Tahta != null) Destroy(Tahta.gameObject); if (Vizir != null) Destroy(Vizir.gameObject); Tahta = VZTahtaG.Kur(bolumK); Vizir = VZAriG.Kur(bolumK, "ari", .2f); dzVar = false; Goster(Bakis.Bolum); return Tahta; }
        static VZKalip Esnet(string ad, float dx, float dz) { var k = VZModel.Kalip(ad); var v = (VZUc[])k.v.Clone(); for (int i = 0; i < v.Length; i++) { v[i].x += v[i].x > 0 ? dx : -dx; v[i].z += v[i].z > 0 ? dz : -dz; } return new VZKalip { v = v, ix = k.ix, lo = k.lo, hi = k.hi }; }

        System.Random rs; float R(float a, float b) => a + (float)rs.NextDouble() * (b - a);
        Matrix4x4 Dik(float x, float y, float s, float aci = 0, float yat = .32f) => VZModel.Dik(Zemin(x, y), aci, new Vector3(s, s, s), yat);
        public void BolumKur(Duzen d)
        {
            BolumHazirla(); if (dzVar && dz.Ayni(d) && (dzTuval - Tuval).sqrMagnitude < .5f) return; dz = d; dzVar = true; dzTuval = Tuval; rs = new System.Random(d.tohum * 7919 + 17); var t = d.gece ? Gece : Temalar[d.bolge % Temalar.Length]; Isik(t, d.gece); Kam.backgroundColor = VZRenk.H(t.c2);
            yerR.transform.localScale = new Vector3(70, 1, 70); cimM.SetColor("uRenk1", VZRenk.H(t.c1)); cimM.SetColor("uRenk2", VZRenk.H(t.c2)); cimM.SetColor("uRenk3", VZRenk.H(t.c3));
            foreach (var k in koylu) if (k != null) Destroy(k.gameObject); koylu.Clear(); foreach (var k in kelebek) if (k != null) Destroy(k.gameObject); kelebek.Clear(); evler.Clear(); baca.Clear(); yB.Temizle(); yB2.Temizle(); isik.Clear(); var b = Tuval; float yarX = b.x / 2, yarY = b.y / 2, sol = -yarX - 40, sag = yarX + 40;
            float cw = d.W / PX, cd = d.D / PX / SE; var o = Zemin(d.tahta, .3f); float cUst = d.tahta.y + d.D / 2, cAlt = d.tahta.y - d.D / 2;
            yB.EkleK(Esnet("cerceve", (cw - 8) / 2, (cd - 8) / 2), Matrix4x4.Translate(new Vector3(o.x, .02f, o.z)));
            string cic = d.gece ? "k_unutmabeni" : "k_" + VZLevels.Cicek[d.bolge % VZLevels.Cicek.Length]; var ev = new List<Rect>();

            // ---- sokak: evler, tas yol, agaclar ----
            // ortadaki evlerin catisi durum levhasinin altinda biter, yandakiler levhanin yanindan yukselebilir; en uzun evler kenarda, en kisasi ortada durur
            float z = Mathf.Max(60, d.ust - cUst), s = Mathf.Clamp((z - 6) / 340f, .54f, 1.22f); int n = Mathf.Max(3, Mathf.FloorToInt(b.x / (2.26f * PX * s) + .35f)); float ara = b.x / n; if (n == 3) ara = Mathf.Min(ara, 2.5f * PX * s); float yYol = cUst + 30 * s + 14, yEv = yYol + 112 * s;
            var liste = Sirala(Sokak(n, d.bolge)); for (int i = 0; i < n; i++)
            {
                string ad = liste[i].ad; float x = (i - (n - 1) / 2f) * ara, a = -x / yarX * 9, ts = Tepe(ad), izin = d.ust + Mathf.Lerp(4, 92, Mathf.InverseLerp(d.levha - 30, d.levha + 60, Mathf.Abs(x))), es = Mathf.Clamp((izin - yEv + .95f * PX * s) / (PX * (ts + .95f)), s * .80f, s * 1.10f), y = yEv - (s - es) * .95f * PX; if (ad == "arsa") { es = s * .92f; y = yEv; }
                yB.Ekle(ad, Dik(x, y, es, a, .30f)); var yer = Zemin(x, y); var kp = yer + new Vector3(0, .42f, -.78f) * es; if (ad != "arsa" && ad != "ev_balci") evler.Add((yer, kp, es)); ev.Add(new Rect(x - 108 * s, y - 100 * s, 216 * s, 190 * s));
                if (ad == "ev_0") baca.Add(yer + new Vector3(-.45f, 1.6f, .85f) * es); else if (ad == "ev_vizir") baca.Add(yer + new Vector3(-.5f, 1.85f, .80f) * es); else if (ad == "ev_6") baca.Add(yer + new Vector3(.45f, 1.8f, .85f) * es);
                if (liste[i].sus) Susle(x, y, es, "k_" + VZLevels.Cicek[int.Parse(ad.Substring(3))]);
            }
            for (float x = sol + 30; x < sag; x += R(66, 84) * Mathf.Max(.8f, s)) yB.Ekle("basamak", Dik(x, yYol + Mathf.Sin(x * .012f) * 9, R(.50f, .64f) * Mathf.Max(.75f, s), R(0, 360), 0));
            // evlerin arasi ve arkasi
            for (int i = 0; i <= n; i++)
            {
                float x = (i - n / 2f) * ara + R(-10, 10); float y = yEv + R(56, 76) * s; bool kenar = i == 0 || i == n; if (y > yarY + 60) continue; string m = kenar || (i & 1) == 0 ? (R(0, 1) < .5f ? t.a1 : t.a2) : t.cali; bool ag = m.StartsWith("agac"); if (!ag) y -= 22 * s; if (y > d.ust - 40 && !kenar && ag) { m = t.cali; ag = false; } yB.Ekle(m, Dik(x, y + (ag ? 58 * s : 0), ag ? R(.98f, 1.12f) * s : R(.72f, .86f) * s, R(-40, 40), .30f)); if (!ag) Caliya(x, y, .8f * s, cic, 3);
            }
            for (float y = yEv + 215 * s; y < yarY + 150; y += 128) for (float x = sol + R(0, 90); x < sag; x += R(170, 260)) { bool ag = R(0, 1) < .42f; string m = ag ? (R(0, 1) < .6f ? t.a1 : t.a2) : t.cali; yB.Ekle(m, Dik(x, y + R(-24, 24), ag ? R(.92f, 1.10f) : R(.74f, .95f), R(-40, 40), .30f)); if (!ag) Caliya(x, y, .85f, cic, 2); }
            // ---- genis pencerede cercevenin iki yani ----
            float bos = yarX - d.W / 2; if (bos > 46) for (int yon = -1; yon <= 1; yon += 2) for (float dx = 0; dx < bos - 30; dx += 190) for (float y = cUst - 70 - (dx > 0 ? R(0, 60) : 0); y > cAlt - 20; y -= dx > 0 ? R(150, 230) : R(105, 150))
            {
                float gen = Mathf.Min(190, bos - dx), x = yon * (d.W / 2 + 34 + dx + R(.25f, .75f) * Mathf.Max(0, gen - 40)), r = R(0, 1); if (gen > 120 && r < .30f) yB.Ekle(R(0, 1) < .5f ? t.a1 : t.a2, Dik(x, y, R(.8f, 1.0f), R(-40, 40), .30f)); else if (r < .62f) { yB.Ekle(t.cali, Dik(x, y, R(.56f, .84f), R(-40, 40), .30f)); Caliya(x, y, .65f, cic, 2); } else Demet(x, y, cic, 4, .24f);
            }
            // ---- on bahce: hapin iki yaninda esyalar, cit, cicek tarhi ----
            float yE = (d.hapUst + d.hapAlt) / 2 - 8, xE = Mathf.Min(yarX - 44, d.hapEn / 2 + 44); if (cAlt - d.hapAlt > 70)
            {
                yB.Ekle("mantar", Dik(-xE, yE, .74f, 0, .34f)); yB.Ekle("mantar", Dik(-xE + 54, yE - 34, .50f, 40, .34f)); yB.Ekle("bal_kavanoz", Dik(xE - 6, yE + 2, .66f, 0, .34f)); yB.Ekle("bal_kavanoz", Dik(xE - 66, yE - 26, .50f, 30, .34f)); yB.Ekle("ugur", Dik(-xE + 128, yE - 8, .60f, 60, 0));
            }
            float yC = (d.hapAlt + d.gucUst) / 2 - 16, cs = .92f; int nc = Mathf.CeilToInt(b.x / (3.02f * PX * cs)) + 1; for (int i = 0; i < nc; i++) yB.Ekle("cit", Dik((i - (nc - 1) / 2f) * 3.02f * PX * cs, yC, cs, 0, .34f));
            for (int i = 0; i < 54 * b.x / 1080; i++) { float x = R(sol, sag), y = yC - R(46, 150); Cicek(i % 5 == 4 ? "k_papatya" : cic, x, y, R(.21f, .31f), R(.12f, .34f)); }
            for (int yon = -1; yon <= 1; yon += 2) { yB.Ekle(t.cali, Dik(yon * (yarX - 24), yC - 96, .92f, yon * 30, .30f)); Caliya(yon * (yarX - 24), yC - 96, .9f, cic, 3); yB.Ekle(t.cali, Dik(yon * (yarX - 8), -yarY + 40, .98f, yon * 70, .30f)); Caliya(yon * (yarX - 8), -yarY + 40, 1f, cic, 3); }
            // ---- cimen: ot obekleri, serpme cicek, tas ----
            bool Dolu(float x, float y) { if (Mathf.Abs(x - d.tahta.x) < d.W / 2 + 6 && y < cUst + 8 && y > cAlt - 8) return true; if (Mathf.Abs(y - yYol) < 34 * s) return true; foreach (var r in ev) if (r.Contains(new Vector2(x, y))) return true; return false; }
            int ot = Mathf.RoundToInt(250 * b.x / 1080 * b.y / 2340); for (int i = 0; i < ot; i++) { float x = R(sol, sag), y = R(-yarY - 30, yarY + 40); if (!Dolu(x, y)) yB2.Ekle(i % 3 == 0 ? "ot2" : "ot", Dik(x, y, R(.85f, 1.35f), R(0, 360), .22f), null, -1); }
            for (int i = 0; i < 46; i++) { float x = R(sol, sag), y = R(-yarY - 10, yarY + 20); if (!Dolu(x, y) && Mathf.Abs(y - yYol) > 60 * s) Cicek(i % 3 == 0 ? "k_papatya" : cic, x, y, R(.13f, .20f), R(.06f, .14f)); }
            for (int i = 0; i < 5 + t.tas * 16; i++) { float x = R(sol, sag), y = R(-yarY, yarY); if (!Dolu(x, y)) yB.Ekle("tas", Dik(x, y, R(.40f, .85f), R(0, 360), .1f)); }
            if (t.dus != null) for (int i = 0; i < 70; i++) { float x = R(sol, sag), y = R(-yarY, yarY); if (!Dolu(x, y)) yB2.Ekle("yer_yaprak", Dik(x, y, R(.30f, .46f), R(0, 360), 0), VZRenk.H(t.dus)); }
            // ---- gece: dort fener ----
            if (d.gece) for (int i = 0; i < 4; i++) { int yon = i % 2 == 0 ? -1 : 1; float x = yon * (yarX - (i < 2 ? 74 : 30)), y = i < 2 ? yYol + 66 * s : (d.hapUst + d.hapAlt) / 2 - 92, fs = i < 2 ? 1.0f * s : .95f; yB.Ekle("fener", Dik(x, y, fs, yon < 0 ? 0 : 180, .32f)); var p = Zemin(x, y) + new Vector3(-yon * .33f, 1.04f, .33f) * fs; isik.Add(p); Fener(i, Zemin(yon * Mathf.Min(yarX - 90, d.W / 2 - 60), i < 2 ? cUst - 40 : cAlt + 60) + new Vector3(0, 1.5f, 0), 1.9f); }
            yB.Yukle(); yB2.Yukle();

            // ---- canlilar ----
            string[] kim = { "ari_postaci", "ari_bahcivan", "ari_bebek", "ari_balci", "ari_kralice", "ari_nine" }; int m0 = s < .62f ? 3 : 5, kay = d.gece ? 0 : d.bolge; float ks = Mathf.Clamp(.385f * s, .27f, .46f); for (int i = 0; i < m0; i++)
            {
                string ad = kim[(i + kay) % kim.Length]; float x = (i - (m0 - 1) / 2f) * (b.x - 170 * s) / (m0 - 1), y = yYol - 10 * s + (i & 1) * 16 * s, h = .50f * s + (i % 3) * .16f; var p = Zemin(x, y + 52 * s, h); float kk = ks * (ad == "ari_bebek" ? .74f : 1); var k = VZKoylu.Kur(canliK, ad, kk, p, 1.2f + i * 1.1f); k.Kat = s; k.Ari.Yatik = 33; koylu.Add(k);
                k.Kapi = () => { if (evler.Count == 0) return p; var e = evler[UnityEngine.Random.Range(0, evler.Count)]; return e.kapi + new Vector3(0, .12f, 0); }; k.Gez = () => Zemin(UnityEngine.Random.Range(-yarX + 80, yarX - 80), yYol + UnityEngine.Random.Range(40, 210) * s, UnityEngine.Random.Range(.6f, 1.5f) * s);
            }
            string[] kr = { "FFFFFF", "FFB0D0", "9FD0FF" }; for (int i = 0; i < 2; i++) kelebek.Add(VZKelebek.Kur(canliK, VZRenk.H(kr[(i + d.bolge) % 3]), i == 0 ? Zemin(-yarX * .5f, yC - 70, .5f) : Zemin(yarX * .4f, yEv + 40 * s, 1.4f), .30f)); dumanT = 0; dusT = 1;
        }
        // evin cevresi suslendi (kat 2): cicek kumeleri + iki fener
        void Susle(float x, float y, float s, string c) { for (int i = 0; i < 9; i++) { float a = Mathf.Lerp(-200, 20, i / 8f) * Mathf.Deg2Rad; Cicek(c, x + Mathf.Cos(a) * 128 * s, y + Mathf.Sin(a) * 92 * s, R(.20f, .28f) * s, .2f); } yB.Ekle("fener", Dik(x - 92 * s, y - 62 * s, .62f * s, 180, .32f)); }
        void Cicek(string ad, float x, float y, float s, float h) { var p = Zemin(x, y); bool yonlu = ad == "k_menekse" || ad == "k_akasya" || ad == "k_kestane" || ad == "k_lavanta"; yB.Ekle(ad, Matrix4x4.TRS(p + new Vector3(0, h, 0), Quaternion.Euler(R(-30, -8), 0, R(-10, 10)) * Quaternion.Euler(0, yonlu ? R(-14, 14) : R(0, 360), 0), new Vector3(s, s, s)), null, .9f); }
        void Demet(float x, float y, string c, int n, float s) { for (int i = 0; i < n; i++) Cicek(c, x + R(-34, 34), y + R(-26, 26), s * R(.8f, 1.15f), R(.10f, .28f)); yB2.Ekle("ot", Dik(x, y, 1.2f, R(0, 360), .2f), null, -1); }
        // calinin ustune bolgenin cicekleri
        void Caliya(float x, float y, float s, string c, int n) { var p = Zemin(x, y); for (int i = 0; i < n; i++) { float a = R(-2.9f, -.2f), r = R(.18f, .50f) * s; yB.Ekle(c, Matrix4x4.TRS(p + new Vector3(Mathf.Cos(a) * r * 1.1f, (.68f - r * .5f) * s, Mathf.Sin(a) * r * .8f + .20f * s), Quaternion.Euler(R(-46, -18), 0, R(-20, 20)), Vector3.one * R(.15f, .21f)), null, .5f); } }

        // Sokaktaki yapilar: oyuncunun kurdugu evlerden bolgeye en yakin olanlar; yer kalirsa Vizir'in evi, postane, bal tezgahi ve siradaki bos arsa
        List<(string ad, bool sus)> Sokak(int n, int bolge)
        {
            var kur = new List<int>(); for (int i = 0; i < VZSave.ev.Length; i++) if (VZSave.ev[i] > 0) kur.Add(i); kur.Sort((a, c) => Mathf.Abs(a - bolge).CompareTo(Mathf.Abs(c - bolge))); int bosArsa = kur.Count < 15 ? 1 : 0; if (kur.Count > n - bosArsa && kur.Count >= n) kur.RemoveRange(n, kur.Count - n); else if (kur.Count > n) kur.RemoveRange(n, kur.Count - n); kur.Sort();
            var l = new List<(string, bool)>(); foreach (int i in kur) l.Add(("ev_" + i, VZSave.ev[i] > 1)); string[] dolgu = { "ev_vizir", "arsa", "ev_posta", "ev_balci", "agac_yesil", "ev_vizir" }; int k = 0; while (l.Count < n) { string d = dolgu[k++ % dolgu.Length]; if (d == "arsa" && kur.Count >= 15) continue; if (l.Count % 2 == 0) l.Add((d, false)); else l.Insert(0, (d, false)); } return l;
        }

        // modelin ekrandaki tepesi (taban noktasindan, dunya birimi; .30 geri yatik)
        static readonly Dictionary<string, float> tepe = new Dictionary<string, float>();
        static float Tepe(string ad) { if (tepe.TryGetValue(ad, out float t)) return t; var k = VZModel.Kalip(ad); t = 0; if (k != null) foreach (var u in k.v) t = Mathf.Max(t, u.z * SE + u.y * (CE + .30f * SE)); return tepe[ad] = t; }
        static List<(string ad, bool sus)> Sirala(List<(string ad, bool sus)> l) { l.Sort((p, q) => Tepe(q.ad).CompareTo(Tepe(p.ad))); var r = new (string, bool)[l.Count]; for (int i = 0, a = 0, b = l.Count - 1; i < l.Count; i++) r[(i & 1) == 0 ? a++ : b--] = l[i]; return new List<(string ad, bool sus)>(r); }

        // kelime olunca koyluler sevinir
        public void KoySevin(float s = 1.6f) { foreach (var k in koylu) if (k != null) k.Sevin(s); }
        public void Kutla(Vector3 p) { VZEfekt.Kutla(p + new Vector3(0, .6f, 0), 6, 60); Sars(.05f, .35f); KoySevin(3.5f); }

        void BolumAdim(float dt)
        {
            if (VZSave.reduceMotion) return; dumanT -= dt; if (dumanT <= 0) { dumanT = .55f; foreach (var p in baca) VZEfekt.Duman(p, .8f); } var b = Tuval; dusT -= dt;
            if (dusT <= 0) { dusT = T.dus != null ? .55f : 1.9f; var p = Zemin(UnityEngine.Random.Range(-b.x / 2, b.x / 2), b.y / 2 + 40, 3); var c = T.dus != null ? VZRenk.H(T.dus) : new Color(1, 1, 1, .85f); VZEfekt.At(p, new Vector3(UnityEngine.Random.Range(.1f, .5f), -.42f, -1.1f), VZEfekt.Goz.Tac, .26f, .20f, 6.5f, c, 0, UnityEngine.Random.Range(-70, 70), 0, .7f, false, 0, .1f); }
            if (GeceMi) { isikT -= dt; if (isikT <= 0) { isikT = .45f; foreach (var p in isik) VZEfekt.At(p + new Vector3(0, .05f, -.1f), Vector3.zero, VZEfekt.Goz.Toz, 1.5f, 1.65f, 1.35f, new Color(1, .70f, .30f, .34f), 0, 0, 0, 0, false, 1); } bocekT -= dt; if (bocekT <= 0) { bocekT = .32f; var p = Zemin(UnityEngine.Random.Range(-b.x / 2, b.x / 2), UnityEngine.Random.Range(-b.y / 2, b.y / 2), UnityEngine.Random.Range(.4f, 1.8f)); VZEfekt.At(p, new Vector3(UnityEngine.Random.Range(-.25f, .25f), .12f, UnityEngine.Random.Range(-.2f, .2f)), VZEfekt.Goz.Bocek, .42f, .42f, UnityEngine.Random.Range(2.5f, 4.5f), VZRenk.H("E8FF7A"), 0, 0, 0, .5f, false, .9f); } }
        }
    }

    // cicekten cicege konan kelebek
    public class VZKelebek : MonoBehaviour
    {
        Material m; Vector3 yuva, a, b; float t, sure = 1, bekle, faz, s; Transform k;
        public static VZKelebek Kur(Transform ust, Color c, Vector3 yer, float s) { var t = VZModel.Bos("Kelebek", ust); var x = t.gameObject.AddComponent<VZKelebek>(); x.m = VZModel.Malzeme("VZNesne"); x.m.SetColor("uTon", c); x.m.SetFloat("_Cull", 0); x.k = VZModel.Koy(t, "Govde", VZModel.Orgu("kelebek"), x.m).transform; x.yuva = x.a = x.b = yer; x.s = s; x.faz = UnityEngine.Random.value * 9; x.bekle = 1; return x; }
        void OnDestroy() { if (m != null) Destroy(m); }
        void Update()
        {
            float dt = VZTime.Dt; if (VZSave.reduceMotion) { transform.position = yuva; k.localScale = Vector3.one * s; return; } bool uc = t < 1; if (uc) { t += dt / sure; if (t >= 1) { t = 1; bekle = UnityEngine.Random.Range(.8f, 2.6f); a = b; } } else { bekle -= dt; if (bekle <= 0) { a = b; b = yuva + new Vector3(UnityEngine.Random.Range(-2.6f, 2.6f), UnityEngine.Random.Range(-.2f, .5f), UnityEngine.Random.Range(-.9f, .9f)); sure = Vector3.Distance(a, b) / 1.3f + .3f; t = 0; } }
            float e = VZAnim.InOutCubic(t), T = VZTime.T + faz; var p = Vector3.Lerp(a, b, e) + (uc ? new Vector3(Mathf.Sin(T * 5) * .12f, Mathf.Sin(e * Mathf.PI) * .7f + Mathf.Sin(T * 9) * .08f, 0) : Vector3.zero); var d = p - transform.position; transform.position = p; if (d.sqrMagnitude > 1e-6f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(-20, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0), dt * 5); float kan = Mathf.Abs(Mathf.Sin(T * (uc ? 13 : 2.2f))); k.localScale = new Vector3(s * (.25f + .75f * kan), s, s);
        }
    }
}
