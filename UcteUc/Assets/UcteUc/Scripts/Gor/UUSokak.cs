using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // Bolum ekraninin cevresi: kaldirim, sergi ortusu, tenteler, fenerler, dukkana ozgu esyalar, gelip gecen torna insanlar, guvercinler, musteri.
    // Yerler UUDuzen'den gelir (ekran birimi). Dukkan degisince renkler ve esyalar degisir.
    public class UUSokak : MonoBehaviour
    {
        // zemin, desen gucu, kenar, motif, cizgi, tente x3, sol buyuk/kucuk, sag buyuk/kucuk esya
        public sealed class Tema { public string z, k, m, c; public float g; public string[] t, e; public Tema(string z, float g, string k, string m, string c, string t1, string t2, string t3, params string[] e) { this.z = z; this.g = g; this.k = k; this.m = m; this.c = c; t = new[] { t1, t2, t3 }; this.e = e; } }
        public static readonly Tema[] Temalar =
        {
            new Tema("0E6B4F", .30f, "B3262E", "FFF1D8", "F2C14E", "D8402F", "1F9A8E", "F6B73C", "semaver", "bardak_cay", "sepet_limon", "ibrik"),             // cay
            new Tema("0B6B74", .30f, "B01F3F", "FFF1D8", "F2C14E", "E5533F", "1F9A8E", "F6B73C", "seker_kavanoz", "lokum_kutu", "sepet_nar", "seker_kavanoz2"), // lokum
            new Tema("1B559F", .28f, "102C66", "CFEBFF", "F2C14E", "2E6FD0", "1FA0C9", "F6B73C", "nazar_buyuk", "nazar_kucuk", "testi_mavi", "nazar_kucuk"),    // nazar
            new Tema("7E3F20", .30f, "1F625C", "FFDDB0", "F2B45A", "D9793A", "1F9A8E", "A8432E", "kazan", "ibrik", "ibrik", "tas_bakir"),                      // bakir
            new Tema("8F331C", .30f, "4F6B1E", "FFE3A8", "F6B73C", "E0701C", "6F9A2E", "C8321E", "cuval_k", "cuval_s", "cuval_y", "cuval_t"),                  // baharat
            new Tema("1B66AE", .26f, "EEF4F2", "1C4FA3", "1FA0B4", "2E6FD0", "1FA0B4", "D8402F", "vazo_cini", "tabak_cini", "testi_mavi", "tabak_cini"),       // cini
            new Tema("5E3C28", .30f, "B06E2A", "FFF1D8", "F2C78A", "8A5A2E", "1F7A6E", "D8402F", "degirmen", "cezve", "cuval_kahve", "cezve"),                 // kahve
            new Tema("8F2030", .32f, "1D2F63", "F3D08A", "F2C14E", "B3262E", "2E5FB8", "E8A33A", "kilim_rulo", "yumak", "kilim_rulo", "yumak"),                // hali
            new Tema("44307C", .28f, "7A1F5A", "FFE9A8", "F5CF5A", "6E3FB0", "E8B44C", "C2185B", "sandik_altin", "yuzuk_kutu", "sandik_altin", "yuzuk_kutu"),  // kuyum
            new Tema("1F5566", .28f, "7A4A24", "F3E4C2", "E8B44C", "2A6E80", "B5762E", "D8402F", "saat_ayak", "saat_masa", "saat_masa", "saat_masa"),          // saat
            new Tema("50632F", .28f, "7A3020", "F3E4C2", "E0B45A", "6B7A48", "8A3A2A", "D9A566", "kitap_yigin", "kitap_acik", "kitap_yigin", "kitap_acik"),    // sahaf
            new Tema("2F8353", .26f, "CF4676", "FFF1F5", "FFD75A", "E8608A", "8E4EC6", "3FA56A", "saksi_lale", "saksi_kucuk", "saksi_gul", "saksi_kucuk"),     // cicek
            new Tema("A9642A", .28f, "7A2A1C", "FFF1D0", "FFD98A", "D9792E", "F2C14E", "B3262E", "ekmek_sepet", "simit_yigin", "ekmek_sepet", "simit_yigin"),  // firin
            new Tema("513B69", .28f, "8C5A2B", "F3DDB0", "E8B44C", "7A4B8C", "1F7A6E", "B5762E", "gramofon", "lamba", "sandik_altin", "vazo_cini"),            // antika
            new Tema("1C7FBE", .24f, "D94A2B", "FFF6E3", "FFD23F", "D8402F", "2E9BE6", "F5C542", "tahta_at", "topac", "top_renkli", "topac"),                  // oyuncak
            new Tema("77345E", .28f, "1F7A7A", "FFE3B0", "F2C14E", "8E2F5E", "1F8A8A", "E8A33A", "kilim_rulo", "ibrik", "cuval_m", "testi"),                   // kervan
        };
        static readonly string[] Yedek = { "cuval_k", "ibrik", "sepet_nar", "testi" };          // modeli henuz olmayan esya yerine

        Transform kTente, kEsya, kKisi, kKus, kFener; MeshRenderer ortu, sacU, sacA; Material mOrtu; int dukkan = -1; float karoEn = 8, slotW = 1.2f; int kap = 7; bool kurulu;
        static readonly int O1 = Shader.PropertyToID("uO1"), O2 = Shader.PropertyToID("uO2"), O3 = Shader.PropertyToID("uO3"), O4 = Shader.PropertyToID("uO4"), OL = Shader.PropertyToID("uOl");
        static bool Az => UUSave.reduceMotion; static float R(float a, float b) => Random.Range(a, b);

        public static UUSokak Kur(Transform ust) { var g = new GameObject("Sokak"); g.transform.SetParent(ust, false); var s = g.AddComponent<UUSokak>(); s.Hazirla(); return s; }
        Transform Alt(string ad) { var g = new GameObject(ad); g.transform.SetParent(transform, false); return g.transform; }
        void Hazirla()
        {
            // zemin ve ortu en son cizilir: karolarin altinda kalan pikseller bosuna boyanmaz
            var mk = UUModel.Ozel(Color.white); mk.renderQueue = 2060; UUModel.Koy(transform, "kaldirim", new Vector3(0, -.02f, 0), 0, 1, mk, false);
            mOrtu = new Material(UUModel.Golgelendirici("UUOrtu")) { name = "Ortu", renderQueue = 2050 }; mOrtu.SetTexture("tLale", UUModel.Doku("lale")); mOrtu.SetTexture("tDam", UUModel.Doku("dam")); ortu = UUModel.Koy(transform, "ortu", Vector3.zero, 0, 1, mOrtu, false);
            var ms = UUModel.Ozel(Color.white); ms.renderQueue = 2055; sacU = UUModel.Koy(transform, "sacak", Vector3.zero, 0, 1, ms, false); sacA = UUModel.Koy(transform, "sacak", Vector3.zero, 180, 1, ms, false);
            kTente = Alt("Tenteler"); kEsya = Alt("Esyalar"); kKisi = Alt("Insanlar"); kKus = Alt("Guvercinler"); kFener = Alt("Fenerler"); foreach (var ad in new[] { "fener_m", "fener_k" }) UUModel.Koy(kFener, ad, Vector3.zero, 20, 1);
            foreach (var ad in Modeller) { var k = new Kisi { r = UUModel.Koy(kKisi, ad, Vector3.zero), ad = ad }; k.t = k.r.transform; k.t.gameObject.SetActive(false); kisiler.Add(k); }
            for (int i = 0; i < 7; i++) { var k = new Kus { r = UUModel.Koy(kKus, "guvercin", Vector3.zero), i = i, faz = R(0, 9) }; k.t = k.r.transform; k.f = k.r.GetComponent<MeshFilter>(); kuslar.Add(k); }
        }

        // ---------------- yerlesim ----------------
        static void Temizle(Transform t) { for (int i = t.childCount - 1; i >= 0; i--) { var c = t.GetChild(i); c.gameObject.SetActive(false); Destroy(c.gameObject); } }
        public void Yerlestir(float karoEn, float slotW, int kap)
        {
            this.karoEn = karoEn; this.slotW = slotW; this.kap = kap; kurulu = true; float zU = UUDunya.Ekr(0, UUDuzen.OrtuUst).z, zA = UUDunya.Ekr(0, UUDuzen.OrtuAlt).z; float en = Mathf.Min(UUDuzen.VW * .985f * UUDunya.Derin(new Vector3(0, 0, zA)) / UUDunya.Uzak, karoEn + 1.9f);
            ortu.transform.localPosition = new Vector3(0, 0, (zU + zA) * .5f); ortu.transform.localScale = new Vector3(en, 1, zU - zA); float serit = .78f, hucre = serit / 1.42f * Screen.height / 20f; mOrtu.SetVector(OL, new Vector4(en, (zU - zA) * UUDunya.SE, serit, Mathf.Clamp(Mathf.Log(128f / Mathf.Max(8, hucre), 2), 0, 4)));
            sacU.transform.localPosition = new Vector3(0, .0f, zU - .02f); sacA.transform.localPosition = new Vector3(0, .0f, zA + .02f); sacU.transform.localScale = sacA.transform.localScale = new Vector3(en, 1, 1);
            Kur_(); foreach (var k in kisiler) if (k.t.gameObject.activeSelf) k.y = Serit(k.serit); foreach (var k in kuslar) KusYeri(k, true);
        }
        float Serit(int s) { float b = UUDuzen.EtekY - UUDuzen.OrtuUst, on = UUDuzen.OrtuUst + .38f; return s == 0 ? on : s == 1 ? on + Mathf.Clamp(b - 1.35f, .26f, .60f) : on + Mathf.Clamp(b - 1.35f, .26f, .60f) * .5f; }
        void Kur_()
        {
            if (dukkan < 0) return; var tm = Temalar[dukkan]; Temizle(kTente); Temizle(kEsya); float vw = UUDuzen.VW;
            // tenteler: etek cizgisi HUD'un altina gelir
            float zT = UUDunya.Ekr(0, UUDuzen.EtekY, 1.52f).z + 1.32f; int n = Mathf.Max(3, Mathf.CeilToInt(vw * 1.12f / 3.55f)); if (n % 2 == 0) n++; for (int i = 0; i < n; i++) UUModel.Koy(kTente, "tente", new Vector3((i - (n - 1) / 2) * 3.55f, 0, zT), 0, 1, UUModel.Malzeme(UUModel.H(tm.t[i % 3])));
            var f0 = kFener.GetChild(0); var f1 = kFener.GetChild(1); float fo = UUDuzen.EtekY - UUDuzen.OrtuUst < 1.5f ? .74f : .92f, fx = vw * .5f - .52f * fo; f0.localPosition = UUDunya.Ekr(-fx, UUDuzen.EtekY - .30f * fo, 3.1f); f1.localPosition = UUDunya.Ekr(fx, UUDuzen.EtekY - .42f * fo, 3.1f); f0.localScale = f1.localScale = Vector3.one * fo;
            // rafin altindaki serit: iki yanda dukkanin esyalari (24 Ara'dan beri orada ahsap tezgah var: serit dar, esya cizilmez)
            bool serit = UUDuzen.EsyaBoy > .30f; float o = serit ? Mathf.Clamp(UUDuzen.EsyaBoy / 1.28f, .50f, 1.02f) : 0f, y = UUDuzen.EsyaY - .10f; var ust = new[] { (0, -vw * .5f + .62f * o, .02f, 8f, 1f), (1, -vw * .5f + 1.62f * o, -.12f, 24f, .86f), (2, vw * .5f - .62f * o, .02f, -12f, 1f), (3, vw * .5f - 1.62f * o, -.12f, -30f, .86f) };
            if (serit) foreach (var (i, x, dy, a, k) in ust) Esya(tm.e[i], x, y + dy * o, a, o * k); if (serit && vw > 11.5f) { Esya(tm.e[1], -vw * .5f + 2.7f * o, y - .05f, 50, o * .8f); Esya(tm.e[3], vw * .5f - 2.7f * o, y - .05f, -60, o * .8f); }
            // genis ekranda serginin iki yani da dolu olsun
            float yan = vw * .5f - (karoEn * .5f + 1.1f); if (yan > .75f) for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 4; j++) { float yy = Mathf.Lerp(UUDuzen.OrtuAlt + 1.2f, UUDuzen.OrtuUst - .6f, j / 3f); Esya(tm.e[(j + (s > 0 ? 2 : 0)) % 4], s * (vw * .5f - yan * .52f), yy, s * (20 + j * 40), Mathf.Min(1.05f, yan * .85f)); }
        }
        void Esya(string ad, float x, float y, float aci, float o) { if (Resources.Load<TextAsset>("Model/" + ad) == null) ad = Yedek[Mathf.Abs(ad.GetHashCode()) % Yedek.Length]; UUModel.Koy(kEsya, ad, UUDunya.Ekr(x, y), aci, o); }

        // ---------------- bolum ----------------
        public void Bolum(int no, bool gunluk, UUMusteri m)
        {
            int d = gunluk || no <= 0 ? UUSave.Today % Temalar.Length : UULevels.ShopOf(no); if (d != dukkan) { dukkan = d; var tm = Temalar[d]; var z = UUModel.H(tm.z); z.a = tm.g; mOrtu.SetColor(O1, z); mOrtu.SetColor(O2, UUModel.H(tm.k)); mOrtu.SetColor(O3, UUModel.H(tm.m)); mOrtu.SetColor(O4, UUModel.H(tm.c)); if (kurulu) Kur_(); }
            musteri = null; mus = m; foreach (var k in kisiler) k.t.gameObject.SetActive(false); bosSure = 0; yonGenel = Random.value < .5f ? 1 : -1; dalga = 0; float vw = UUDuzen.VW;
            if (m != null)
            {   // musterili bolum: musteri solda, baloncugu ortada; seyredenler yalniz sagda ve yerinde durur
                musteri = kisiler.Find(k => k.ad == Yuz[m.yuz % Yuz.Length]); Dogur(musteri, 2, 1, -vw * .5f - 1.2f); musteri.musteri = true; musteri.hiz = 2.3f; float x0 = -vw * .5f + MusteriX + .7f + 540 * UUDuzen.PX + .55f; hedefSay = 0;
                for (float x = Mathf.Max(x0, vw * .5f - 1.0f - Aralik * 2); x < vw * .5f - .75f; x += Aralik) { var k = Bos(); if (k == null) break; Dogur(k, 1, -1, x); k.sabit = true; k.dur = 1; }
            }
            else { hedefSay = Mathf.Clamp(Mathf.RoundToInt((vw + 1) / 2.15f), 4, 7); float ara = (vw + 1.2f) / hedefSay; for (int i = 0; i < hedefSay; i++) { var k = Bos(); if (k != null) Dogur(k, i % 2, yonGenel, -vw * .5f - .3f + (i + .5f) * ara + R(-.12f, .12f)); } }
            foreach (var k in kuslar) KusYeri(k, true);
        }

        // ---------------- insanlar ----------------
        static readonly string[] Modeller = { "k_simitci", "k_hanim", "k_dede", "k_cocuk", "k_turist", "k_hamal", "k_hanim2", "k_firinci", "k_kaptan", "k_muzisyen" };
        public static readonly string[] Yuz = { "k_hanim", "k_turist", "k_firinci", "k_cocuk", "k_kaptan", "k_muzisyen" };      // musteri yuzu -> bebek
        sealed class Kisi { public Transform t; public MeshRenderer r; public string ad; public int serit, yon = 1; public float x, y, hiz, faz, dur, sonraki, aci, sev, zip, bekle, egik; public bool musteri, gidiyor, vardi, sabit; }
        readonly List<Kisi> kisiler = new List<Kisi>(); Kisi musteri; UUMusteri mus; float bosSure, coskun; int hedefSay = 5, yonGenel = 1, dalga; const float Aralik = 1.42f, MusteriX = 1.28f;
        const float Bakis = 44f;                                         // yururken yuzleri de gorunsun: tam yandan degil, hafif bize donuk
        Kisi Bos() { var l = kisiler.FindAll(k => !k.t.gameObject.activeSelf && k != musteri); return l.Count == 0 ? null : l[Random.Range(0, l.Count)]; }
        void Dogur(Kisi k, int serit, int yon, float x) { k.serit = serit; k.yon = yon; k.x = x; k.y = Serit(serit) + R(-.04f, .04f); k.hiz = R(.62f, 1.0f) * (k.ad == "k_dede" ? .7f : k.ad == "k_cocuk" ? 1.25f : 1); k.faz = R(0, 6); k.dur = 0; k.sonraki = R(1.5f, 6f); k.sev = 0; k.zip = 0; k.musteri = k.gidiyor = k.vardi = k.sabit = false; k.egik = 0; k.aci = -Bakis * yon; k.t.gameObject.SetActive(true); Koy(k); }
        void Koy(Kisi k)
        {
            float o = k.musteri ? 1.10f : 1f; bool yur = k.dur <= 0 && k.sev <= 0; float roll = 0, hop = 0, ez = 1; if (k.sev > 0) { float s = Mathf.Abs(Mathf.Sin(k.faz * 1.15f)); hop = s * (Az ? .06f : .42f); ez = 1 + (s - .4f) * .12f; roll = Az ? 0 : Mathf.Sin(k.faz * 1.15f) * 9f; } else if (yur) { roll = Mathf.Sin(k.faz) * (Az ? 2 : 7.5f); hop = Mathf.Abs(Mathf.Sin(k.faz)) * .07f; } else { roll = Mathf.Sin(k.faz * .23f) * 1.6f; ez = 1 + Mathf.Sin(k.faz * .31f) * .012f; }
            var p = UUDunya.Ekr(k.x, k.y); p.y = hop; k.t.localPosition = p; k.t.localRotation = Quaternion.Euler(k.egik, k.aci, 0) * Quaternion.Euler(0, 0, roll); k.t.localScale = new Vector3(o / Mathf.Sqrt(ez), o * ez, o / Mathf.Sqrt(ez));
        }
        void Yuru(Kisi k, float dt)
        {
            float sinir = UUDuzen.VW * .5f + 1.15f, hedefAci = -Bakis * k.yon; k.faz += dt * (k.sev > 0 ? 9.5f : k.dur > 0 ? 6 : 4.6f + k.hiz * 5.2f);
            if (k.sev > 0) { k.sev -= dt; hedefAci = Mathf.Sin(k.faz * .5f) * 16; }
            else if (k.musteri && !k.gidiyor)
            {
                float xh = -UUDuzen.VW * .5f + MusteriX; if (k.x < xh - .02f) { k.x = Mathf.Min(xh, k.x + k.hiz * dt); k.dur = 0; } else { k.vardi = true; k.dur = 1; hedefAci = -20 + Mathf.Sin(k.faz * .11f) * 10; }
            }
            else if (k.sabit) { k.dur = 1; hedefAci = 12 + Mathf.Sin(k.faz * .13f + k.x) * 22; }
            else if (k.dur > 0) { k.dur -= dt; hedefAci = -k.yon * 14 + Mathf.Sin(k.faz * .17f) * 20; }
            else
            {
                // tek sira: herkes ayni yone gider, ondekine Aralik kadar yaklasinca durup bekler; boylece kimse kimsenin icinden gecmez
                float on = 99; foreach (var b in kisiler) if (b != k && b.t.gameObject.activeSelf) { float d = (b.x - k.x) * k.yon; if (d > 0 && d < on) on = d; } bool dar = on < Aralik && !k.gidiyor;
                if (dar) { k.dur = R(.25f, .5f); } else { k.x += k.yon * k.hiz * Mathf.Clamp01((on - Aralik) * 3f + .35f) * dt; k.sonraki -= dt; }
                if (k.sonraki <= 0 && !k.gidiyor && Mathf.Abs(k.x) < sinir - 1.8f) { k.dur = R(1.2f, 3.0f); k.sonraki = R(5f, 11f); if (k.ad == "k_muzisyen" || Random.value < .12f) UUEfekt.Nota(k.t.localPosition + Vector3.up * 1.7f, 1f); }
                if (k.x * k.yon > sinir) { k.t.gameObject.SetActive(false); if (k.musteri) { k.musteri = false; if (musteri == k) musteri = null; } return; }
            }
            k.egik = Mathf.Lerp(k.egik, k.gidiyor && mus != null && mus.hal == UUMusteri.Hal.Gitti && k.musteri ? 12 : 0, 1 - Mathf.Exp(-dt * 5)); k.aci = Mathf.LerpAngle(k.aci, hedefAci, 1 - Mathf.Exp(-dt * 7)); Koy(k);
        }
        // musteri baloncugunun baglanacagi yer (ekran pikseli); musteri yoksa false
        public bool MusteriNoktasi(out Vector2 px) { px = default; if (musteri == null || !musteri.t.gameObject.activeSelf || !musteri.vardi) return false; px = UUDunya.I.Kam.WorldToScreenPoint(UUDunya.Ekr(musteri.x + .52f, musteri.y) + Vector3.up * 1.15f); return true; }
        public void MusteriSevindi() { if (musteri == null) return; musteri.sev = 1.5f; UUEfekt.Kalp(musteri.t.localPosition + Vector3.up * 1.9f, 6, 1.25f); }
        public void MusteriGitti() { if (musteri == null) return; musteri.gidiyor = true; musteri.dur = 0; musteri.yon = -1; musteri.hiz = 1.5f; }
        public void MusteriDondu() { if (mus == null) return; if (musteri == null) { musteri = kisiler.Find(k => k.ad == Yuz[mus.yuz % Yuz.Length]); Dogur(musteri, 2, 1, -UUDuzen.VW * .5f - 1.2f); musteri.musteri = true; musteri.hiz = 2.6f; } else { musteri.gidiyor = false; musteri.yon = 1; musteri.hiz = 2.6f; } }

        // ---------------- tepkiler ----------------
        public void Sevin(int kombo)
        {
            int n = 0; foreach (var k in kisiler) if (k.t.gameObject.activeSelf && k.sev <= 0 && !k.gidiyor && (kombo >= 3 || Random.value < .55f)) { k.sev = R(.55f, .95f) + Mathf.Min(kombo, 5) * .08f; k.faz = 0; n++; }
            if (coskun <= 0) { coskun = Az ? 14 : 5.5f; int u = kombo >= 3 ? 7 : 3; foreach (var k in kuslar) if (u-- > 0) Havalan(k); }
        }
        public void Kutla() { foreach (var k in kisiler) if (k.t.gameObject.activeSelf) { k.sev = R(2.6f, 3.4f); k.faz = R(0, 1); if (Random.value < .5f) UUEfekt.Kalp(k.t.localPosition + Vector3.up * 1.8f, 2, 1.1f); } foreach (var k in kuslar) Havalan(k); }
        public void Uzul() { foreach (var k in kisiler) if (k.t.gameObject.activeSelf && !k.musteri) { k.dur = R(1.6f, 2.4f); } }

        // ---------------- guvercinler ----------------
        sealed class Kus { public Transform t; public MeshRenderer r; public MeshFilter f; public int i; public Vector3 a, b; public float faz, ucus = -1, T, aci, hedefAci, bekle, yuk, adim; }
        readonly List<Kus> kuslar = new List<Kus>(); static Mesh mKon, mUcA, mUcB;
        Vector3 KusNoktasi(Kus k)
        {
            float vw = UUDuzen.VW; if (k.i < 5) return UUDunya.Ekr(R(-vw * .44f, vw * .44f), UUDuzen.OrtuUst + R(-.10f, .22f), .04f); bool sig = UUDuzen.EsyaBoy > .62f; return sig ? UUDunya.Ekr(R(-1.15f, 1.15f), UUDuzen.EsyaY + R(-.18f, .12f)) : UUDunya.Ekr(R(-vw * .4f, vw * .4f), UUDuzen.OrtuUst + R(.0f, .25f), .04f);
        }
        void KusYeri(Kus k, bool hemen) { k.b = KusNoktasi(k); if (hemen) { k.ucus = -1; k.a = k.b; k.t.localPosition = k.b; k.aci = k.hedefAci = R(0, 360); k.bekle = R(.5f, 5f); Kanat(k, 0); } }
        void Kanat(Kus k, int d) { if (mKon == null) { mKon = UUModel.Al("guvercin"); mUcA = UUModel.Al("guvercin_a"); mUcB = UUModel.Al("guvercin_b"); } k.f.sharedMesh = d == 0 ? mKon : d == 1 ? mUcA : mUcB; }
        void Havalan(Kus k) { if (k.ucus >= 0) return; k.a = k.t.localPosition; k.b = KusNoktasi(k); k.T = Mathf.Clamp(Vector3.Distance(k.a, k.b) * .16f, .9f, 1.7f); k.ucus = 0; k.yuk = R(2.2f, 3.6f); k.bekle = R(0, .22f); if (Random.value < .5f) UUEfekt.Tuyler(k.a, 2); }
        void KusYuru(Kus k, float dt)
        {
            k.faz += dt; if (k.ucus >= 0)
            {
                if (k.bekle > 0) { k.bekle -= dt; return; } k.ucus += dt / k.T; float t = Mathf.Clamp01(k.ucus), e = t * t * (3 - 2 * t); var d = k.b - k.a; var p = Vector3.Lerp(k.a, k.b, e); p.y += k.yuk * Mathf.Sin(Mathf.PI * Mathf.Pow(t, .8f)); k.t.localPosition = p; if (d.sqrMagnitude > .01f) k.aci = Mathf.LerpAngle(k.aci, Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg, 1 - Mathf.Exp(-dt * 10));
                k.t.localRotation = Quaternion.Euler(t < .7f ? 16 : -22, k.aci, Mathf.Sin(k.faz * 7) * 7); k.t.localScale = Vector3.one * 1.05f; Kanat(k, Mathf.Repeat(k.faz * 9.5f, 1) < .5f ? 1 : 2); if (t >= 1) { k.ucus = -1; k.t.localPosition = k.b; k.bekle = R(1, 4); k.hedefAci = k.aci; Kanat(k, 0); } return;
            }
            // yem yer, arada iki adim atar
            k.bekle -= dt; float yem = 0; if (k.bekle > 0) { float c = Mathf.Repeat(k.faz * .55f + k.i * .37f, 1); if (c < .42f) yem = Mathf.Max(0, Mathf.Sin(c / .42f * Mathf.PI * 3)) * 34; } else if (k.adim <= 0) { k.adim = R(.5f, 1.1f); k.hedefAci = k.aci + R(-120, 120); }
            if (k.adim > 0) { k.adim -= dt; k.aci = Mathf.LerpAngle(k.aci, k.hedefAci, 1 - Mathf.Exp(-dt * 6)); float r = k.aci * Mathf.Deg2Rad; var y = k.t.localPosition + new Vector3(-Mathf.Sin(r), 0, -Mathf.Cos(r)) * (.34f * dt); var s = UUDunya.Ekrana(y); bool ust = k.i < 5 || UUDuzen.EsyaBoy <= .62f; float y0 = ust ? UUDuzen.OrtuUst - .12f : UUDuzen.EsyaY - .22f, y1 = ust ? UUDuzen.OrtuUst + .28f : UUDuzen.EsyaY + .18f, xs = ust ? UUDuzen.VW * .46f : 1.3f; if (s.y > y0 && s.y < y1 && Mathf.Abs(s.x) < xs) k.t.localPosition = y; else k.hedefAci = k.aci + 160; if (k.adim <= 0) k.bekle = R(1.5f, 5.5f); }
            float bob = k.adim > 0 ? Mathf.Abs(Mathf.Sin(k.faz * 13)) * 5 : 0; k.t.localRotation = Quaternion.Euler(0, k.aci, 0) * Quaternion.Euler(-(yem + bob), 0, 0); k.t.localScale = Vector3.one;
        }

        void Update()
        {
            float dt = Mathf.Min(.05f, UUTime.Dt), t = UUTime.T; if (coskun > 0) coskun -= dt; foreach (var k in kisiler) if (k.t.gameObject.activeSelf) Yuru(k, dt); foreach (var k in kuslar) KusYuru(k, dt);
            // yeni gelen: arkada yer acildikca; ara sira sokak bosalir ve akis yon degistirir
            int say = 0; float enGeri = 99; foreach (var k in kisiler) if (k.t.gameObject.activeSelf && !k.musteri) { say++; enGeri = Mathf.Min(enGeri, k.x * yonGenel); } bosSure += dt; if (hedefSay > 0 && dalga >= 14) { if (say == 0) { dalga = 0; yonGenel = -yonGenel; } } else if (say < hedefSay && bosSure > .4f && enGeri > -(UUDuzen.VW * .5f + 1.05f) + Aralik + .1f) { bosSure = R(-1.6f, 0); var k = Bos(); if (k != null) { dalga++; Dogur(k, dalga % 2, yonGenel, -yonGenel * (UUDuzen.VW * .5f + 1.05f)); } }
            if (!Az) { kFener.GetChild(0).localRotation = Quaternion.Euler(Mathf.Sin(t * .9f) * 3, 20, Mathf.Sin(t * 1.15f) * 4.5f); kFener.GetChild(1).localRotation = Quaternion.Euler(Mathf.Sin(t * .8f + 1) * 3, 20, Mathf.Sin(t * 1.05f + 2) * 4.5f); }
        }
    }
}
