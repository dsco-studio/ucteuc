using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Oyun sahnesi. Kurallar (Durum) dokunusta aninda cozulur; goruntu ayni sirayla (bilet) oynatir.
    public class PVOyun : MonoBehaviour, IPointerDownHandler
    {
        public const float ILK = 1.75f, ADIM = 1.72f, SER = 1.22f, ONX = 2.12f, YUVAZ = -.90f, KiyiX = 4.65f, SiraZ = -4.80f; const int Gorunen = 11;
        public int n; public Durum S; public Bolum B; public PVHud Hud; public bool Bitti, Kaybetti, yardimli; public int binen, enUzunSeri; Transform kok; float ppu;
        class Olay { public Sefer s; public bool korna, hazir; }
        class IsG { public int no; public float yan, z; public List<PVKediG> kuyruk = new List<PVKediG>(); public Transform turnike; public PVEtiket turnikeY, fazla; public List<Transform> bulut = new List<Transform>(); public List<Olay> olay = new List<Olay>(); public bool sis; public int turnikeN; }
        class Halat { public PVVapurG a, b; public Transform[] t; }
        class Bag { public PVKediG a, b; public Transform k; public int isk; public float vur; }   // kardes kediler: aralarinda kalp
        readonly List<Bag> bag = new List<Bag>();
        readonly List<IsG> isk = new List<IsG>(); List<PVVapurG>[] serit, gor;   // gor: seritte fiziksel olarak duranlar (kalkis sirasi bekleyenler dahil)
        PVVapurG[] yuva; readonly List<Transform> ponton = new List<Transform>(); readonly List<Halat> halat = new List<Halat>(); readonly List<PVEtiket> seritY = new List<PVEtiket>();
        int bilet, siraBilet, aktif; PVVapurG sonKalkan; PVVapurG.Yol halka; Sefer batan; PVVapurG batanG; bool kilit; public int secim;   // secim: 0 yok, 1 duduk, 4 balik kovasi
        public bool Gece => PVBolumler.GeceMi(n); public bool Bos => aktif == 0; public bool Hazir => !Bitti && !Kaybetti && !kilit && PVApp.I.ModalRoot.childCount == 0;
        int H2 => isk.Count / 2; float SonZ => ILK + (H2 - 1) * ADIM; float UstZ => SonZ + 1.75f;

        public static PVOyun Kur(Transform ust, int n)
        {
            var im = PVUI.Img(ust, "px", Vector2.zero, Vector2.zero, Color.clear, null, true); im.name = "Oyun"; PVUI.Doldur(im.rectTransform); var o = im.gameObject.AddComponent<PVOyun>(); o.n = n; o.B = PVBolumler.Al(n); o.S = new Durum(o.B); o.Yap(); return o;
        }
        void Yap()
        {
            kok = PVDunya.I.Temizle(); if (Gece) PVDunya.I.Gece(); else PVDunya.I.Isik(false); int N = B.iskele.Length;
            for (int i = 0; i < N; i++) isk.Add(new IsG { no = i, yan = i < N / 2 ? 1 : -1, z = ILK + (i < N / 2 ? i : N - 1 - i) * ADIM, sis = B.iskele[i].sis, turnikeN = B.iskele[i].turnike });
            Hud = PVHud.Kur(this); Cevre(); foreach (var q in isk) IskeleKur(q); YuvaKur(); SiraKur(); Kadraj(); Hud.Bitir();
            halka = PVVapurG.Yol.Yap(1.12f, new Vector3(SER, 0, 0), new Vector3(SER, 0, UstZ), new Vector3(-SER, 0, UstZ), new Vector3(-SER, 0, 0));
            StartCoroutine(Giris());
        }
        IEnumerator Giris()
        {   // sahne acilisi: siradaki vapurlar asagidan yanasir
            if (PVSave.reduceMotion) yield break; var l = new List<KeyValuePair<PVVapurG, Vector3>>(); for (int i = 0; i < serit.Length; i++) for (int j = 0; j < serit[i].Count; j++) { var g = serit[i][j]; l.Add(new KeyValuePair<PVVapurG, Vector3>(g, g.transform.localPosition)); g.transform.localPosition += new Vector3(0, 0, -5 - i * .8f - j * .4f); }
            foreach (var k in l) if (k.Key != null) k.Key.Kay(k.Value, .62f); yield return null;
        }

        // ---- kurulum ----
        void Cevre()
        {
            float alt = ILK - .95f, ust = UstZ + 16; var kiyi = new List<PVDunya.Kutu>(); var daire = new List<Vector3>(); var r = new System.Random(n * 7 + 3); float R(float a, float b) => a + (float)r.NextDouble() * (b - a);
            foreach (float s in new[] { 1f, -1f })
            {
                var g = PVModel.Koy(kok, "rihtim", new Vector3(s * (KiyiX + 2.7f), .25f, (alt + ust) / 2), s > 0 ? 0 : 180); g.transform.localScale = new Vector3(1, 1, ust - alt); var g2 = PVModel.Koy(kok, "rihtim", new Vector3(s * (KiyiX + 7.6f), .249f, (alt + ust) / 2), s > 0 ? 0 : 180); g2.transform.localScale = new Vector3(1, 1, ust - alt - .002f);
                kiyi.Add(new PVDunya.Kutu(s > 0 ? KiyiX : -KiyiX - 14, alt, s > 0 ? KiyiX + 14 : -KiyiX, ust));
                // yalilar ve agaclar: kuyruklarin gerisinde; dar ekranda yalnizca ust kiyida gorunur
                for (int i = 0; i < 9; i++) { float z = alt + .6f + i * 1.9f; bool yukari = z > SonZ + 1.3f; float x = yukari ? KiyiX + 1.35f + R(0, .25f) : 7.9f + R(0, .3f); if (r.Next(4) > 0 || yukari) { var y = PVModel.Koy(kok, "yali" + (1 + r.Next(5)), new Vector3(s * x, .30f, z), 0, yukari ? .95f : 1.05f); } else Agac(new Vector3(s * x, .30f, z), r, 1.1f); if (r.Next(3) > 0) Agac(new Vector3(s * (x + 1.55f), .30f, z + R(-.4f, .5f)), r, R(.95f, 1.25f)); }
                PVModel.Koy(kok, "cali" + (1 + r.Next(3)), new Vector3(s * (KiyiX + .62f), .30f, UstZ - .35f), r.Next(360), .8f); PVModel.Koy(kok, "baba", new Vector3(s * (KiyiX + .16f), .28f, UstZ + .2f), 0, .8f);
                var ky = new Vector3(s * (KiyiX - .15f), -.03f, alt - .18f); PVModel.Koy(kok, "kaya" + (1 + r.Next(2)), ky, r.Next(360), 1.1f); daire.Add(new Vector3(ky.x, ky.z, .45f));
            }
            if (H2 >= 3) { var k = new Vector3(0, 0, ILK + (H2 - 1) * ADIM * .62f); PVModel.Koy(kok, "kiz_kulesi", k, 0, .8f); var b = PVModel.Koy(kok, "bayrak", k + new Vector3(0, 1.58f, .04f), 0, .8f); b.gameObject.AddComponent<PVBayrak>(); daire.Add(new Vector3(k.x, k.z, .50f)); }
            else if (H2 == 2) { PVModel.Koy(kok, "kaya1", new Vector3(0, -.03f, ILK + 1.5f), 20, .8f); daire.Add(new Vector3(0, ILK + 1.5f, .3f)); PVMarti.Koy(kok, new Vector3(0, .10f, ILK + 1.5f), 1.15f, true, 200); }
            var sm = PVModel.Koy(kok, "samandira", new Vector3(0, 0, .95f), 0, .85f); sm.gameObject.AddComponent<PVYuz>(); if (H2 >= 2) { var s2 = PVModel.Koy(kok, "samandira", new Vector3(0, 0, SonZ + .55f), 0, .7f); s2.gameObject.AddComponent<PVYuz>(); }
            foreach (var q in isk) kiyi.Add(new PVDunya.Kutu(q.yan > 0 ? ONX + .1f : -KiyiX, q.z - .5f, q.yan > 0 ? KiyiX : -ONX - .1f, q.z + .5f)); PVDunya.I.Kiyi(kiyi, daire, Rect.MinMaxRect(-9, -14, 9, UstZ + 8));
            if (Gece) { foreach (var q in isk) PVFener.Koy(kok, new Vector3(q.yan * (ONX + .13f), .28f, q.z + .44f)); foreach (float s in new[] { 1f, -1f }) PVFener.Koy(kok, new Vector3(s * (KiyiX - .28f), .28f, UstZ + .5f)); }
            PVMarti.Koy(kok, new Vector3(-9, 3, 4), 1.1f, false); if (H2 > 2) PVMarti.Koy(kok, new Vector3(-9, 3, 2), 1.0f, false);
        }
        static readonly string[] agac = { "cinar", "cinar2", "erguvan", "selvi", "cinar" };
        void Agac(Vector3 p, System.Random r, float o) { var a = PVModel.Koy(kok, agac[r.Next(agac.Length)], p, r.Next(360), o, PVModel.Malzeme(Color.white, null, 0, .012f)); }

        Vector3 KediYer(IsG q, int idx, int mutlak) => new Vector3(q.yan * (ONX + .44f + idx * .40f), .305f, q.z + (mutlak % 2 == 0 ? -.18f : .23f));
        void IskeleKur(IsG q)
        {
            PVModel.Koy(kok, "iskele", new Vector3(q.yan * ONX, 0, q.z), q.yan > 0 ? 0 : 180); var k = B.iskele[q.no].kuyruk;
            for (int j = 0; j < k.Length; j++) { var g = PVKediG.Koy(kok, KediYer(q, j, j), k[j].renk, k[j].tur, 28 * q.yan + UnityEngine.Random.Range(-9f, 9f)); g.mutlak = j; q.kuyruk.Add(g); }
            for (int j = 0; j + 1 < k.Length; j++) if (k[j].tur == 3) bag.Add(new Bag { a = q.kuyruk[j], b = q.kuyruk[j + 1], isk = q.no, k = PVModel.Koy(kok, "kalp", q.kuyruk[j].transform.localPosition, 0, 1).transform });
            if (q.turnikeN > 0) { q.turnike = PVModel.Koy(kok, "turnike", new Vector3(q.yan * (ONX + .06f), .30f, q.z)).transform; q.turnikeY = PVEtiket.Yap(Hud.Etiket, "ui_can", PVRenk.Lacivert, .62f, 40); q.turnikeY.Yaz(q.turnikeN.ToString()); q.turnikeY.Bagla(q.turnike, new Vector3(0, .55f, 0)); }
            q.fazla = PVEtiket.Yap(Hud.Etiket, "ui_hap", PVRenk.Lacivert, .46f, 30, 1.7f); KuyrukGor(q); if (q.kuyruk.Count > 0 && q.kuyruk[0].gizli) StartCoroutine(PVAnim.Delay(.5f, () => { if (q.kuyruk.Count > 0) q.kuyruk[0].Ac(); }));
        }
        void KuyrukGor(IsG q)
        {
            for (int j = 0; j < q.kuyruk.Count; j++) { var g = q.kuyruk[j]; bool ac = j < Gorunen + 1; if (g.gameObject.activeSelf != ac) g.gameObject.SetActive(ac); if (ac) g.Gorun(!q.sis || j < 2); }
            if (q.sis)
            {   // sis: ikinciden sonrasi bulutun altinda
                int ark = Mathf.Max(0, q.kuyruk.Count - 2), say = ark == 0 ? 0 : Mathf.Clamp(Mathf.CeilToInt(ark * .40f / .78f), 1, 6);
                while (q.bulut.Count < say) { int i = q.bulut.Count; var b = PVModel.Koy(kok, "bulut" + (1 + i % 2), new Vector3(q.yan * (ONX + 1.42f + i * .80f), .42f, q.z + (i % 2 == 0 ? -.03f : .06f)), i * 70, 1.0f).transform; b.gameObject.AddComponent<PVYuz>().gen = .03f; q.bulut.Add(b); }
                while (q.bulut.Count > say) { var b = q.bulut[q.bulut.Count - 1]; q.bulut.RemoveAt(q.bulut.Count - 1); for (int i = 0; i < 5; i++) PVEfekt.Hava(b.position + new Vector3(UnityEngine.Random.Range(-.4f, .4f), .1f, UnityEngine.Random.Range(-.3f, .3f)), new Vector3(q.yan * .6f, .5f, 0), PVEfekt.Goz.Duman, .5f, .9f, .6f, new Color(1, 1, 1, .8f)); Destroy(b.gameObject); }
            }
            FazlaYaz(q);
        }
        void FazlaYaz(IsG q)
        {
            if (q.fazla == null || ppu <= 0) return; float yarim = PVSutun.W / 2f / ppu; int gor = Mathf.Max(0, Mathf.FloorToInt((yarim - .05f - (ONX + .44f)) / .40f + .55f)); int f = q.kuyruk.Count - gor; q.fazla.gameObject.SetActive(f > 0 && !q.sis); if (f > 0) q.fazla.Yaz("+" + f); q.fazla.Bagla(null, new Vector3(q.yan * (yarim - .46f), .30f, q.z - .62f));
        }
        float YuvaPay => Mathf.Min(1.74f, 9.45f / S.yuva.Length); float YuvaOlcek => Mathf.Min(1, YuvaPay / 1.58f);
        Vector3 YuvaYer(int y, float boy) => new Vector3((y - (S.yuva.Length - 1) / 2f) * YuvaPay, 0, YUVAZ - boy / 2 * YuvaOlcek);
        void YuvaKur()
        {
            int Y = S.yuva.Length; if (yuva == null) yuva = new PVVapurG[Y]; else Array.Resize(ref yuva, Y);
            for (int k = 0; k <= Y; k++)
            {
                var p = new Vector3((k - Y / 2f) * YuvaPay, 0, YUVAZ - 1.5f); if (k < ponton.Count) StartCoroutine(Kaydir(ponton[k], p, YuvaOlcek)); else { var t = PVModel.Koy(kok, "ponton", p, 0, YuvaOlcek).transform; PVModel.Koy(t, "baba", new Vector3(0, 0, 1.36f)); ponton.Add(t); if (k > B.yuva) StartCoroutine(Belir(t, YuvaOlcek)); }
            }
            for (int k = 0; k < Y; k++) if (yuva[k] != null && !yuva[k].ziplayan) { yuva[k].Kay(YuvaYer(k, yuva[k].Boy)); yuva[k].transform.localScale = Vector3.one * YuvaOlcek; }
        }
        IEnumerator Kaydir(Transform t, Vector3 p, float o) { var a = t.localPosition; float o0 = t.localScale.x; yield return PVAnim.Run(.35f, k => { t.localPosition = Vector3.Lerp(a, p, PVAnim.OutCubic(k)); t.localScale = Vector3.one * Mathf.Lerp(o0, o, k); }); }
        IEnumerator Belir(Transform t, float o) { t.localScale = Vector3.zero; yield return PVTime.Wait(.15f); PVEfekt.Sicrama(t.position, 1.1f); PVAudio.Suya(); yield return PVAnim.Run(.4f, k => t.localScale = Vector3.one * o * Mathf.LerpUnclamped(.2f, 1, PVAnim.OutBack(k))); }

        float SiraPay => Mathf.Min(2.15f, 9.7f / S.serit.Length);
        Vector3 SiraYer(int s, PVVapurG g) { float z = SiraZ; foreach (var o in gor[s]) { if (o == g) break; z -= o.Boy + .24f; } return new Vector3((s - (S.serit.Length - 1) / 2f) * SiraPay, 0, z - g.Boy / 2); }
        void SiraKur()
        {
            serit = new List<PVVapurG>[S.serit.Length]; gor = new List<PVVapurG>[S.serit.Length]; var h = new Dictionary<int, PVVapurG>();
            for (int s = 0; s < serit.Length; s++)
            {
                serit[s] = new List<PVVapurG>(); gor[s] = new List<PVVapurG>(); for (int j = 0; j < S.serit[s].Length; j++) { var v = S.serit[s][j]; var g = PVVapurG.Koy(kok, v, Vector3.zero, v.ortulu); serit[s].Add(g); gor[s].Add(g); g.transform.localPosition = SiraYer(s, g); g.etiket = PVEtiket.Yap(Hud.Etiket, "ui_can", PVRenk.Lacivert, .50f, 34); g.EtiketYaz(); if (v.halat > 0) { if (h.TryGetValue(v.halat, out var o)) HalatKur(o, g); else h[v.halat] = g; } }
                seritY.Add(PVEtiket.Yap(Hud.Etiket, "ui_hap", PVRenk.Lacivert, .46f, 30, 1.7f));
            }
            OnleriAc();
        }
        void OnleriAc() { for (int s = 0; s < serit.Length; s++) for (int j = 0; j < serit[s].Count; j++) { var g = serit[s][j]; if (j == 0 && g.ortulu && gor[s][0] == g) g.OrtuAc(); g.Soluk(j > 0 && secim != 1); if (g.etiket != null) g.etiket.Goster(j == 0 || secim == 1); } SeritYaz(); }
        void SeritYaz()
        {
            if (ppu <= 0) return; float altPx = Hud.AltPx + 30 * Hud.Olcek; for (int s = 0; s < serit.Length; s++)
            {
                int gizli = 0; float x = (s - (serit.Length - 1) / 2f) * SiraPay; for (int j = 0; j < serit[s].Count; j++) { var p = PVDunya.I.Kam.WorldToScreenPoint(SiraYer(s, serit[s][j])); if (p.y < altPx) gizli++; }
                var e = seritY[s]; e.gameObject.SetActive(gizli > 0 && secim != 1); e.Yaz("+" + gizli); e.Bagla(null, PVDunya.I.Zemin(new Vector2(Screen.width / 2f + x * ppu, altPx), 0));
            }
        }
        void HalatKur(PVVapurG a, PVVapurG b) { var h = new Halat { a = a, b = b, t = new Transform[13] }; for (int i = 0; i < 13; i++) h.t[i] = PVModel.Koy(kok, i % 2 == 0 ? "topcuk2" : "topcuk", Vector3.zero, 0, 1.15f, null, false).transform; halat.Add(h); }
        void BagKes(Bag b) { bag.Remove(b); if (b.k == null) return; var p = b.k.position; PVEfekt.Kalp(p, PVRenk.H("FF6B9A")); PVEfekt.Pirilti(p, 4, PVRenk.H("FFD0DE"), .4f); Destroy(b.k.gameObject); }
        void BagKare()
        {   // kalp iki kardesin ortasinda, baslarinin ustunde suzulur; biri binince ya da ayrilinca patlar
            for (int i = bag.Count - 1; i >= 0; i--)
            {
                var b = bag[i]; if (b.a == null || b.b == null || b.a.bindi || b.b.bindi) { BagKes(b); continue; }
                bool ac = b.a.gameObject.activeSelf && b.b.gameObject.activeSelf && b.a.Gorunuyor && b.b.Gorunuyor; if (b.k.gameObject.activeSelf != ac) b.k.gameObject.SetActive(ac); if (!ac) continue;
                b.vur = Mathf.Max(0, b.vur - PVTime.Dt); float t = PVTime.T * 2.2f + i, s = b.vur > 0 ? Mathf.Sin(b.vur * 40) * b.vur : 0;
                b.k.position = (b.a.transform.position + b.b.transform.position) / 2 + new Vector3(s * .16f, (PVSave.renkKoru ? 1.36f : .92f) + .03f * Mathf.Sin(t), -.07f); b.k.localRotation = Quaternion.Euler(PVDunya.Egim, 0, s * 26) * Quaternion.Euler(0, Mathf.Sin(t * .6f) * 20, 0);   // yuzu kameraya donuk
                 b.k.localScale = Vector3.one * (1 + .06f * Mathf.Sin(t * 1.7f) + b.vur * .5f);
            }
        }
        // kendi renklerinden vapur gecti ama tek yer vardi: kalp titrer, kardesler binmez
        IEnumerator DarC(PVVapurG g, PVVapurG.Yol y, int i)
        {
            var q = isk[i]; float h = UYeri(y, q); while (g != null && g.yolda && g.u < h - .3f) yield return null; if (q.kuyruk.Count == 0) yield break;
            foreach (var b in bag) if (b.a == q.kuyruk[0]) { b.vur = .7f; b.a.Hopla(.12f); b.b.Hopla(.12f); PVAudio.Play("sfx_kilit", .35f); }
        }
        void HalatKes(PVVapurG g) { for (int i = halat.Count - 1; i >= 0; i--) if (halat[i].a == g || halat[i].b == g) { foreach (var t in halat[i].t) { PVEfekt.Hava(t.position, new Vector3(UnityEngine.Random.Range(-1f, 1f), 2, 0), PVEfekt.Goz.Nokta, .14f, .02f, .4f, Color.white, 1); Destroy(t.gameObject); } halat.RemoveAt(i); } }

        public void Kadraj()
        {
            float W = PVSutun.W, H = Screen.height, sin = Mathf.Sin(PVDunya.Egim * Mathf.Deg2Rad); float ust = UstZ + .95f, enBoy = 0; for (int s = 0; s < serit.Length; s++) if (serit[s].Count > 0) enBoy = Mathf.Max(enBoy, serit[s][0].Boy); float alt = SiraZ - Mathf.Max(3.1f, enBoy) - .15f;
            float bosPx = H - Hud.UstPx - Hud.AltPx; if (genis <= 0) genis = Genislik; ppu = Mathf.Min(W / genis, bosPx / ((ust - alt) * sin)); float artan = bosPx - (ust - alt) * sin * ppu; ustBos = Mathf.Min(artan * .34f, 190 * Hud.Olcek); PVDunya.I.Yerlestir(ppu, new Vector2(Screen.width / 2f, H - Hud.UstPx - ustBos + kay), new Vector3(0, 0, ust)); PVEtiket.Ppu = ppu; foreach (var q in isk) FazlaYaz(q); SeritYaz(); boyut = new Vector2Int(Screen.width, Screen.height);
        }
        // sahne eni: vapur seritleri ve baglama yerleri sigacak kadar; az seritli bolumde kamera yaklasir (kediler buyur), yer eklenince yumusakca acilir
        float genis; float Genislik => Mathf.Clamp(2 * Mathf.Max((S.serit.Length - 1) / 2f * SiraPay + .95f, (S.yuva.Length - 1) / 2f * YuvaPay + .92f), 8.8f, 9.75f);
        // duduk (herhangi bir vapuru kaldir) seciminde sahne yukari kayar: siradaki ilk uc sira gorunsun, dugmelerin altinda kalmasin
        float kay, ustBos;
        float KayHedef()
        {
            if (secim != 1 || ppu <= 0) return 0; float en = 0; foreach (var l in serit) { float t = 0; for (int j = 0; j < l.Count && j < 3; j++) t += l[j].Boy + .24f; en = Mathf.Max(en, t); }
            float k = Mathf.Sin(PVDunya.Egim * Mathf.Deg2Rad) * ppu, ust = UstZ + .95f; return Mathf.Clamp((ust - SiraZ + en + .1f) * k + ustBos - (Screen.height - Hud.UstPx - Hud.AltPx + 34 * Hud.Olcek), 0, ((ust - SiraZ) * k + ustBos) * .86f);
        }
        void Kaydir() { float h = KayHedef(); if (Mathf.Abs(kay - h) < .5f) { if (kay == h) return; kay = h; } else kay = Mathf.Lerp(kay, h, 1 - Mathf.Exp(-11 * PVTime.Dt)); Kadraj(); }
        Vector2Int boyut; void Update() { Kaydir(); if (boyut.x != Screen.width || boyut.y != Screen.height) { Hud.Yerles(); Kadraj(); } else if (genis > 0 && Mathf.Abs(genis - Genislik) > .002f) { genis = Mathf.MoveTowards(genis, Genislik, PVTime.Dt * 2.6f); Kadraj(); } }
        void LateUpdate()
        {
            BagKare();
            foreach (var h in halat)
            {
                if (h.a == null || h.b == null) continue; Vector3 a = h.a.transform.position, b = h.b.transform.position; if (a.x > b.x) { var c = a; a = b; b = c; } a += new Vector3(.70f, .42f, .25f); b += new Vector3(-.70f, .42f, .25f);
                for (int i = 0; i < h.t.Length; i++) { float k = i / (h.t.Length - 1f); h.t[i].position = Vector3.Lerp(a, b, k) + new Vector3(0, -.34f * 4 * k * (1 - k) + .03f * Mathf.Sin(PVTime.T * 2 + i * .5f), 0); }
            }
        }

        // ---- dokunus ----
        public void OnPointerDown(PointerEventData e) { Dokun(e.position); }
        PVVapurG Bul(Vector2 px, out int s, out int j, out int y)
        {
            s = j = y = -1; var p = PVDunya.I.Zemin(px, .45f); for (int i = 0; i < yuva.Length; i++) if (yuva[i] != null && !yuva[i].bekliyor && yuva[i].Icinde(p)) { y = i; return yuva[i]; }
            for (int i = 0; i < serit.Length; i++) for (int k = 0; k < serit[i].Count; k++) if (serit[i][k].Icinde(p)) { s = i; j = k; return serit[i][k]; } return null;
        }
        void Dokun(Vector2 px)
        {
            if (!Hazir) return; var g = Bul(px, out int s, out int j, out int y); if (g == null || g.bekliyor) return;
            if (secim == 1) { if (s >= 0) { int a = s, b = j; SecimBitir(true); Kaldir(a, b, true); } return; }
            if (secim == 4) { if (y >= 0 || j == 0) { SecimBitir(true); StartCoroutine(Kova(g, s, y)); } else Olmaz(g); return; }
            if (s >= 0) { if (j == 0 && !g.ortulu) Kaldir(s, 0, false); else { Olmaz(serit[s][j]); } } else YuvadanKaldir(y);
        }
        void Olmaz(PVVapurG g) { g.Titre(); PVAudio.Kilit(); PVHaptics.Play(PVHaptics.Kind.Error); }
        public bool Kaldir(int s, int sira, bool zorla)
        {
            if (!zorla && !S.SeritHazir(s, out _)) { Olmaz(serit[s][0]); PVToast.Show(PVLoc.T("h.halat")); return false; }
            var l = S.SeritKaldir(s, zorla, sira); if (l.Count == 0) return false; PVHaptics.Play(PVHaptics.Kind.Light);
            foreach (var r in l) { int k = r.seritNo == s ? sira : 0; var g = serit[r.seritNo][k]; serit[r.seritNo].RemoveAt(k); HalatKes(g); Yola(g, r); }
            OnleriAc(); Hud.Oynandi(); return true;
        }
        void SeritIlerle(int s) { for (int j = 0; j < gor[s].Count; j++) gor[s][j].Kay(SiraYer(s, gor[s][j]), .34f + j * .05f); OnleriAc(); }
        public bool YuvadanKaldir(int y)
        {
            var g = yuva[y]; if (S.yuva[y] == null || g == null) return false; if (S.Dene(-1, y, out _, out _) == 0) { Olmaz(g); PVToast.Show(PVLoc.T("h.yolcuyok")); return false; }
            var r = S.YuvaKaldir(y); if (r == null) return false; g.bekliyor = true; Yola(g, r); Hud.Oynandi(); return true;
        }
        void Yola(PVVapurG g, Sefer r)
        {
            g.bekliyor = true; g.Soluk(false); if (g.ortulu) g.OrtuAc(); if (g.etiket != null) g.etiket.Goster(true); foreach (var u in r.ugrak) isk[u.iskele].olay.Add(new Olay { s = r }); foreach (int i in r.etki) isk[i].olay.Add(new Olay { s = r, korna = true }); if (r.battiMi) batan = r; aktif++; StartCoroutine(SeferC(g, r, bilet++));
        }

        // ---- sefer goruntusu ----
        float UYeri(PVVapurG.Yol y, IsG q)
        {   // yol uzerinde iskelenin hizasi
            float en = 1e9f, u = 0; var h = new Vector3(q.yan * SER, 0, q.z); for (int i = 0; i < y.n.Count; i++) { float d = (y.n[i] - h).sqrMagnitude; if (d < en) { en = d; u = i * .08f; } } return u;
        }
        IEnumerator SeferC(PVVapurG g, Sefer r, int b)
        {
            int say() { int t = 0; foreach (var x in yolda) if (x != null && x.yolda) t++; return t; }
            while (siraBilet != b || say() >= 5 || (sonKalkan != null && (sonKalkan.kalkista || (sonKalkan.yolda && sonKalkan.u < (sonKalkan.Boy + g.Boy) / 2 + .35f)))) yield return null;
            var on = sonKalkan; sonKalkan = g; g.kalkista = g.ziplayan = true; siraBilet++; if (r.yuvaNo >= 0 && yuva[r.yuvaNo] == g) yuva[r.yuvaNo] = null; if (r.seritNo >= 0) { gor[r.seritNo].Remove(g); SeritIlerle(r.seritNo); }
            PVVapurG.Yol y = halka; g.ayrik = 1e9f; if (r.doldu) { var son = r.ugrak.Count > 0 ? isk[r.ugrak[r.ugrak.Count - 1].iskele] : null; if (son == null || son.yan > 0) g.ayrik = UstZ + .7f; y = son == null || son.yan > 0 ? PVVapurG.Yol.Yap(1.12f, new Vector3(SER, 0, 0), new Vector3(SER, 0, UstZ + 1), new Vector3(SER, 0, UstZ + 13)) : PVVapurG.Yol.Yap(1.12f, new Vector3(SER, 0, 0), new Vector3(SER, 0, UstZ), new Vector3(-SER, 0, UstZ), new Vector3(-SER, 0, 0), new Vector3(-12.5f, 0, 0)); }
            yield return g.Zipla(new Vector3(SER, 0, 0), 0); g.YolaKoy(y, on); g.kalkista = false; yolda.Add(g); foreach (int d in r.dar) StartCoroutine(DarC(g, y, d));
            foreach (var u in r.ugrak)
            {
                var q = isk[u.iskele]; g.dur = UYeri(y, q); while (g.u < g.dur - .12f) yield return null; while (!(q.olay.Count > 0 && q.olay[0].s == r && !q.olay[0].korna)) yield return null;
                yield return Bindir(g, q, u.alinan); q.olay.RemoveAt(0); KornaIsle(q);
                if (u.doldu) { yield return Doldu(g, r); g.dur = y.boy; }
            }
            if (r.doldu)
            {
                if (r.ugrak.Count == 0) g.dur = y.boy; while (g.u < y.boy - .3f) { if (!g.gorundu && g.u > y.boy - 9) { g.gorundu = true; if (g.etiket != null) Destroy(g.etiket.gameObject); } yield return null; } yolda.Remove(g); Destroy(g.gameObject);
            }
            else
            {
                g.dur = halka.boy; while (g.u < halka.boy - .15f) yield return null; yolda.Remove(g);
                if (r.battiMi || Kaybetti) { g.yolda = false; batanG = g; if (r.battiMi) { yield return Batti(g); aktif--; yield break; } }
                int yv = r.donusYuva; while (yuva[yv] != null) yield return null; yuva[yv] = g; yield return g.Zipla(YuvaYer(yv, g.Boy), 0, YuvaOlcek); g.bekliyor = false;
            }
            aktif--; if (S.Kazandi && aktif == 0 && !Bitti) StartCoroutine(Kazandi()); else if (aktif == 0) TikandiMi();
        }
        readonly List<PVVapurG> yolda = new List<PVVapurG>();

        IEnumerator Bindir(PVVapurG g, IsG q, int adet)
        {
            int kalan = adet; float son = 0;
            for (int i = 0; i < adet; i++)
            {
                var k = q.kuyruk[0]; q.kuyruk.RemoveAt(0); if (k.gizli) { k.Ac(); yield return PVTime.Wait(.14f); } var kol = g.YeniKoltuk(k.renk); int sira = binen++; int si = i; StartCoroutine(k.Bin(g, kol, () => { kalan--; g.EtiketYaz(); PVAudio.Bindi(si); StartCoroutine(PVAnim.Punch(g.Ic, .05f, .16f)); if (UnityEngine.Random.value < .25f) PVEfekt.Kalp(g.Ic.TransformPoint(kol) + Vector3.up * .5f, PVRenk.H("FF6B9A"), 1); Hud.KediYaz(); })); son = .3f;
                KuyrukIlerle(q, .05f); yield return PVTime.Wait(PVSave.reduceMotion ? .05f : .085f);
            }
            while (kalan > 0) yield return null;
        }
        void KuyrukIlerle(IsG q, float gec)
        {
            for (int j = 0; j < q.kuyruk.Count && j < Gorunen + 1; j++) { var k = q.kuyruk[j]; if (!k.gameObject.activeSelf) { k.gameObject.SetActive(true); k.Tasi(KediYer(q, j + 1, k.mutlak)); } k.Ilerle(KediYer(q, j, k.mutlak), gec + j * .025f); }
            KuyrukGor(q); if (q.kuyruk.Count > 0 && q.kuyruk[0].gizli) { var o = q.kuyruk[0]; StartCoroutine(PVAnim.Delay(.22f, () => { if (o != null && q.kuyruk.Count > 0 && q.kuyruk[0] == o) o.Ac(); })); }
        }
        int seri; IEnumerator Doldu(PVVapurG g, Sefer r)
        {
            PVAudio.Duduk(); PVHaptics.Play(PVHaptics.Kind.Success); if (g.etiket != null) g.etiket.Tamam(); foreach (var k in g.Ic.GetComponentsInChildren<PVKediG>()) k.Sevin(); PVEfekt.Konfeti(g.transform.position + Vector3.up * 1.1f, 22, .8f); PVEfekt.Pirilti(g.transform.position + Vector3.up * .8f, 6, PVRenk.H("FFF2A8")); for (int i = 0; i < 3; i++) PVEfekt.Duman(g.Ic.TransformPoint(new Vector3(0, 1.3f, g.Boy / 2 - .98f)), 1.7f);
            Hud.VapurGitti(); foreach (int i in r.etki) { foreach (var o in isk[i].olay) if (o.s == r && o.korna) o.hazir = true; KornaIsle(isk[i]); } yield return PVAnim.Run(.22f, k => g.Ic.localScale = Vector3.one * (1 + .07f * Mathf.Sin(k * Mathf.PI))); g.Ic.localScale = Vector3.one;
        }
        void KornaIsle(IsG q)
        {
            while (q.olay.Count > 0 && q.olay[0].korna && q.olay[0].hazir)
            {
                var r = q.olay[0].s; q.olay.RemoveAt(0);
                if (r.acilan.Contains(q.no) && q.turnike != null)
                {
                    q.turnikeN--; q.turnikeY.Yaz(q.turnikeN.ToString()); StartCoroutine(PVAnim.Punch(q.turnikeY.transform, .35f, .35f)); PVEfekt.Pirilti(q.turnike.position + Vector3.up * .5f, 3, Color.white, .35f);
                    if (q.turnikeN <= 0) { var t = q.turnike; q.turnike = null; Destroy(q.turnikeY.gameObject); StartCoroutine(TurnikeUc(t)); }
                }
                if (r.uyanan.Contains(q.no) && q.kuyruk.Count > 0) q.kuyruk[0].Uyandir();
                if (r.ayrilan.Contains(q.no) && q.kuyruk.Count > 0) for (int i = bag.Count - 1; i >= 0; i--) if (bag[i].a == q.kuyruk[0]) BagKes(bag[i]);
            }
        }
        IEnumerator TurnikeUc(Transform t) { PVAudio.Tin(1.2f); Vector3 a = t.position; PVEfekt.Pirilti(a + Vector3.up * .4f, 8, PVRenk.H("FFE066"), .5f); yield return PVAnim.Run(.45f, k => { t.position = a + new Vector3(0, k * 1.6f, 0); t.Rotate(0, 620 * PVTime.Dt, 0); t.localScale = Vector3.one * (1 - k * k); }); Destroy(t.gameObject); }

        // hamle kalmadiysa (one uykucular ya da turnikeler dizildiyse) kaptan duduk calar
        void TikandiMi()
        {
            if (S.kaybetti || S.Kazandi) return; bool var = false; foreach (var v in S.serit) { } for (int s = 0; s < S.serit.Length; s++) if (S.Ust(s) != null) var = true; if (var) return; for (int y = 0; y < S.yuva.Length; y++) if (S.yuva[y] != null && S.Dene(-1, y, out _, out _) > 0) return;
            var r = S.KaptanDuduk(); foreach (int i in r.etki) isk[i].olay.Add(new Olay { s = r, korna = true, hazir = true }); PVAudio.Duduk(); PVToast.Show(PVLoc.T("h.kaptan")); foreach (int i in r.etki) KornaIsle(isk[i]);
        }

        // ---- son ----
        IEnumerator Kazandi()
        {
            Bitti = true; Hud.Kapat(); PVAudio.Win(); for (int i = 0; i < 3; i++) { PVEfekt.Konfeti(new Vector3(i == 1 ? 0 : i == 0 ? -3 : 3, 1.2f, SonZ * .5f + i), 34, 1.15f); PVHaptics.Play(PVHaptics.Kind.Medium); yield return PVTime.Wait(.22f); } yield return PVTime.Wait(.35f); PVPaneller.Kazandin(this);
        }
        IEnumerator Batti(PVVapurG g)
        {
            Kaybetti = true; Hud.Uyar(true); g.Titre(); PVAudio.Fail(); PVHaptics.Play(PVHaptics.Kind.Error); foreach (var v in yuva) if (v != null) v.Titre(); for (int i = 0; i < 3; i++) { PVEfekt.Hava(g.transform.position + Vector3.up * 1.5f, new Vector3((i - 1) * .7f, 1.6f, 0), PVEfekt.Goz.Damla, .22f, .1f, .8f, PVRenk.H("8FD3FF"), .5f); yield return PVTime.Wait(.22f); } yield return PVTime.Wait(.45f); PVPaneller.Kaybettin(this);
        }
        public bool DevamOlur => S.yuva.Length < 8; public int Sefer => bilet;
        public void Devam()   // bir bagalama yeri daha: batan vapur oraya gecer
        {
            if (!Kaybetti || batan == null) return; yardimli = true; S.Devam(batan); Kaybetti = false; Hud.Uyar(false); YuvaKur(); var g = batanG; int yv = batan.donusYuva; batan = null; batanG = null; StartCoroutine(DevamC(g, yv));
        }
        IEnumerator DevamC(PVVapurG g, int yv) { aktif++; yield return PVTime.Wait(.35f); yuva[yv] = g; yield return g.Zipla(YuvaYer(yv, g.Boy), 0, YuvaOlcek); g.bekliyor = false; aktif--; }

        // ---- yardimcilar: 0 duduk, 1 ek iskele, 2 lodos, 3 balik kovasi ----
        public void Yardimci(int i)
        {
            if (!Hazir) return; if (secim != 0) { bool ayni = secim == i + 1; SecimBitir(false); if (ayni) return; } if (PVSave.level < PVSave.YardimciBolum[i] && n < PVSave.YardimciBolum[i]) { PVAudio.Kilit(); PVToast.Show(PVLoc.F("y.kilit", PVSave.YardimciBolum[i])); return; }
            if (PVSave.Yardimci(i) <= 0) { PVPaneller.YardimciAl(this, i); return; }
            if (i == 1) { if (S.yuva.Length >= 7) { PVToast.Show(PVLoc.T("y.enCok")); return; } yardimli = true; PVSave.Yardimci(1, -1); PVSave.Save(); StartCoroutine(EkIskele()); }
            else if (i == 2) { int kal = 0; foreach (var l in serit) kal += l.Count; if (kal < 2) { PVToast.Show(PVLoc.T("y.bos")); return; } yardimli = true; PVSave.Yardimci(2, -1); PVSave.Save(); StartCoroutine(Lodos()); }
            else { secim = i + 1; Hud.Secim(PVLoc.T("y.sec" + i), i); OnleriAc(); }
            Hud.YardimciYaz();
        }
        public void SecimBitir(bool kullan) { int i = secim - 1; secim = 0; if (kullan) { yardimli = true; PVSave.Yardimci(i, -1); PVSave.Save(); } Hud.Secim(null, -1); Hud.YardimciYaz(); OnleriAc(); }
        IEnumerator EkIskele() { S.YuvaEkle(); YuvaKur(); PVAudio.Insa(); yield return null; }
        IEnumerator Lodos()
        {
            kilit = true; PVAudio.Zipla(); S.Karistir(new System.Random(Environment.TickCount)); var id = new Dictionary<int, PVVapurG>(); foreach (var l in serit) foreach (var g in l) id[g.V.id] = g; while (halat.Count > 0) HalatKes(halat[0].a);
            for (int s = 0; s < serit.Length; s++) { serit[s].Clear(); gor[s].RemoveAll(x => !x.bekliyor); for (int j = S.seritBas[s]; j < S.serit[s].Length; j++) { serit[s].Add(id[S.serit[s][j].id]); gor[s].Add(id[S.serit[s][j].id]); } }
            for (int i = 0; i < 26; i++) PVEfekt.Hava(new Vector3(UnityEngine.Random.Range(-6f, -3f), .6f, UnityEngine.Random.Range(-12f, -4f)), new Vector3(UnityEngine.Random.Range(8f, 13f), .4f, UnityEngine.Random.Range(-1f, 1f)), PVEfekt.Goz.Duman, .35f, .9f, .8f, new Color(1, 1, 1, .5f));
            for (int s = 0; s < serit.Length; s++) for (int j = 0; j < serit[s].Count; j++) StartCoroutine(Savrul(serit[s][j], SiraYer(s, serit[s][j]), j * .04f)); yield return PVTime.Wait(.62f + 7 * .04f); for (int s = 0; s < serit.Length; s++) SeritIlerle(s); PVAudio.Suya(); kilit = false;
        }
        IEnumerator Savrul(PVVapurG g, Vector3 h, float gec) { yield return PVTime.Wait(gec); var a = g.transform.localPosition; g.ziplayan = true; float d = UnityEngine.Random.value < .5f ? 360 : -360; yield return PVAnim.Run(.62f, k => { float e = PVAnim.InOutCubic(k); g.transform.localPosition = Vector3.Lerp(a, h, e) + Vector3.up * Mathf.Sin(k * Mathf.PI) * .9f; g.transform.localRotation = Quaternion.Euler(0, d * e, 0); }); g.transform.localRotation = Quaternion.identity; g.transform.localPosition = h; g.ziplayan = false; PVEfekt.Sicrama(g.transform.position, .5f); }
        IEnumerator Kova(PVVapurG g, int s, int y)
        {
            kilit = true; while (aktif > 0) yield return null; var cik = new List<KeyValuePair<int, int>>(); var r = S.Doldur(s, y, cik); if (r == null) { kilit = false; yield break; }
            if (s >= 0) { serit[s].Remove(g); HalatKes(g); } if (g.etiket != null) g.etiket.Goster(true); g.Soluk(false); g.bekliyor = true; PVAudio.Coin(); for (int i = 0; i < 12; i++) PVEfekt.Hava(g.transform.position + new Vector3(UnityEngine.Random.Range(-.5f, .5f), 1.8f, UnityEngine.Random.Range(-.8f, .8f)), new Vector3(0, -1, 0), PVEfekt.Goz.Balik, .3f, .2f, .5f, PVRenk.H("9FD8FF"), .4f, 200);
            int kalan = cik.Count, sr = 0; var etk = new HashSet<int>();
            foreach (var c in cik)
            {
                var q = isk[c.Key]; var k = q.kuyruk[c.Value]; q.kuyruk.RemoveAt(c.Value); etk.Add(c.Key); if (!k.gameObject.activeSelf) k.gameObject.SetActive(true); k.Gorun(true); if (k.gizli) k.Ac(); if (k.uyuyor) k.Uyandir(); int si = sr++; binen++; var kol = g.YeniKoltuk(k.renk); StartCoroutine(k.Bin(g, kol, () => { kalan--; g.EtiketYaz(); PVAudio.Bindi(si); Hud.KediYaz(); }, .62f, 2.6f)); yield return PVTime.Wait(.09f);
            }
            while (kalan > 0) yield return null; foreach (int i in etk) { var q = isk[i]; for (int j = 0; j < q.kuyruk.Count; j++) q.kuyruk[j].mutlak = (q.kuyruk.Count > 0 ? q.kuyruk[0].mutlak : 0) + j; KuyrukIlerle(q, 0); }
            aktif++; foreach (int i in r.etki) isk[i].olay.Add(new Olay { s = r, korna = true }); yield return Doldu(g, r); int b = bilet++; kilit = false; StartCoroutine(SeferC(g, r, b));
        }

        // ---- test ----
        public void TestSec(int s) { if (secim == 1) { SecimBitir(true); Kaldir(s, serit[s].Count > 1 ? 1 : 0, true); } else if (secim == 4) { SecimBitir(true); StartCoroutine(Kova(serit[s][0], s, -1)); } }
        public string Denetle()
        {   // goruntu = kurallar mi
            string t = ""; for (int i = 0; i < isk.Count; i++) { int k = S.B.iskele[i].kuyruk.Length - S.bas[i]; if (isk[i].kuyruk.Count != k) t += " isk" + i + ":" + isk[i].kuyruk.Count + "/" + k; if (isk[i].olay.Count > 0) t += " olay" + i; if (isk[i].turnikeN != S.turnike[i] && S.turnike[i] > 0) t += " turnike" + i; }
            for (int i = 0; i < serit.Length; i++) if (serit[i].Count != S.serit[i].Length - S.seritBas[i]) t += " serit" + i; for (int i = 0; i < yuva.Length; i++) if ((yuva[i] == null) != (S.yuva[i] == null)) t += " yuva" + i; return t;
        }
        public IEnumerator BotHamle(int h) { while (!Hazir) { if (Bitti || Kaybetti) yield break; yield return null; } if (h >= 0) Kaldir(h, 0, false); else { while (yuva[-1 - h] == null || yuva[-1 - h].bekliyor) yield return null; YuvadanKaldir(-1 - h); } }
        public Vector3 SeritNokta(int s) => serit[s].Count > 0 ? serit[s][0].transform.position : Vector3.zero; public Vector3 YuvaNokta(int y) => yuva[y] != null ? yuva[y].transform.position : YuvaYer(y, 3);
        public int SeritSayi(int s) => serit[s].Count; public PVVapurG SeritOn(int s) => serit[s].Count > 0 ? serit[s][0] : null; public bool YuvadaVar(int y) => yuva[y] != null && !yuva[y].bekliyor;
    }

    public class PVBayrak : MonoBehaviour { void Update() { float t = PVTime.T; transform.localRotation = Quaternion.Euler(0, Mathf.Sin(t * 1.7f) * 16 - 12, Mathf.Sin(t * 3.1f) * 4); } }
}
