using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Ana ekran: Kedi Sahili. Alti mahalle, her birinde balikla kurulan bes yapi; kediler meydanda dolasir.
    public class PVEv : MonoBehaviour, IPointerDownHandler
    {
        int m; Transform kok; Text balikY; RectTransform ust, alt, baslik; Transform etiketler; readonly List<PVTakip> fiyat = new List<PVTakip>(); readonly Transform[] arsa = new Transform[5]; readonly Transform[] yapi = new Transform[5]; readonly List<PVGezgin> kedi = new List<PVGezgin>(); bool mesgul; PVKediG kaptan; Transform vapur; Vector2Int boyut;
        // yapi yerleri: x, z, yaricap (kediler icine girmez)
        public static readonly Vector3[] Yer = { new Vector3(-3.75f, 1.75f, 1.35f), new Vector3(0f, 2.75f, 1.35f), new Vector3(3.75f, 1.75f, 1.35f), new Vector3(-3.7f, -2f, 1.35f), new Vector3(3.7f, -2f, 1.35f) }; public const float YapiOlcek = 1.3f;
        public const float Taban = .36f;

        public static PVEv Kur(Transform t) { var im = PVUI.Img(t, "px", Vector2.zero, Vector2.zero, Color.clear, null, true); im.name = "Ev"; PVUI.Doldur(im.rectTransform); var e = im.gameObject.AddComponent<PVEv>(); e.Yap(); return e; }
        static int SonAcik() { for (int i = 0; i < PVSave.MahalleSay; i++) if (!PVSave.MahalleBitti(i)) return i; return PVSave.MahalleSay - 1; }
        void Yap()
        {
            m = Mathf.Min(PVSave.mahalle, SonAcik()); etiketler = PVUI.Doldur(PVUI.Kutu(transform, "Etiketler", Vector2.zero, Vector2.zero)); ust = PVUI.Kutu(transform, "Ust", PVUI.Ust, Vector2.zero, Vector2.zero); alt = PVUI.Kutu(transform, "Alt", PVUI.Alt, Vector2.zero, Vector2.zero);
            PVUI.Yuv(ust, "lacivert", "s_ayar", 116, new Vector2(-456, -80), PVPaneller.Ayarlar);
            if (PVSave.level >= 5) defterR = PVGunluk.Rozet(PVUI.Yuv(ust, "lacivert", "s_defter", 116, new Vector2(456, -216), PVGunluk.Defter)); if (PVSave.GeceAcik) geceR = PVGunluk.Rozet(PVUI.Yuv(ust, "lacivert", "s_ay", 116, new Vector2(-456, -216), PVGunluk.Gece));
            var b = PVUI.Img(ust, "ui_hap", new Vector2(372, -80), new Vector2(300, 92), null, null, true); b.name = "Balik"; PVUI.Tikla(b.gameObject, () => PVPaneller.Dukkan()); PVUI.Ikon(b.transform, "ic_balik", 96, new Vector2(-112, 4)); balikY = PVUI.Sigdir(PVUI.Txt(b.transform, "", 42, PVRenk.Lacivert, new Vector2(4, 3), new Vector2(136, 60)), 22); var ar = PVUI.Img(b.transform, "yb_yesil", new Vector2(110, 0), new Vector2(72, 72)); PVUI.Ikon(ar.transform, "s_arti", 38, new Vector2(0, 1));
            var oy = PVUI.Btn(alt, "kirmizi", "", 80, new Vector2(0, 178), new Vector2(560, 206), () => PVApp.I.Oyna(PVSave.level)); oy.name = "Oyna"; PVUI.Sigdir(PVUI.Txt(oy, PVLoc.T("oyna"), 84, Color.white, new Vector2(0, 34), new Vector2(480, 100)), 40); int z = PVBolumler.Zorluk(PVSave.level); PVUI.Sigdir(PVUI.Txt(oy, PVLoc.F("bolum", PVSave.level) + (z == 0 ? "" : "  •  " + PVLoc.T(z == 1 ? "zor" : "cokzor")), 38, PVRenk.H("FFE3A0"), new Vector2(0, -44), new Vector2(480, 52)), 22);
            PVUI.Yuv(alt, "sari", "ic_dukkan", 146, new Vector2(-396, 170), () => PVPaneller.Dukkan(), null, .82f); var ra = PVUI.Yuv(alt, "krem", "ic_reklamsiz", 146, new Vector2(396, 170), PVPaneller.ReklamsizOner, null, .76f); ra.name = "ReklamsizD"; reklamsiz = ra.gameObject;
            Yerles(); Sahne(); Yenile();
        }
        GameObject reklamsiz, geceR, defterR; Transform sandik; PVTakip sandikE;
        void Yerles() { float sf = PVApp.I.Tuval.scaleFactor; if (sf <= 0) sf = 1; ust.anchoredPosition = new Vector2(0, -(Screen.height - Screen.safeArea.yMax) / sf); alt.anchoredPosition = new Vector2(0, Screen.safeArea.yMin / sf); boyut = new Vector2Int(Screen.width, Screen.height); PVDunya.I.EvKadraj(Screen.safeArea.yMin + 560 * sf, sf); }
        public void Yenile()
        {
            if (balikY == null) return; if (geceR != null) geceR.SetActive(!PVSave.GeceBitti); if (defterR != null) defterR.SetActive(PVGunluk.MuhurHazir); balikY.text = PVPaneller.Sayi(PVSave.balik); reklamsiz.SetActive(!PVSave.noAds); foreach (var f in fiyat) if (f != null) f.Yeter(PVSave.balik);
        }
        void Baslik()
        {
            if (baslik != null) Destroy(baslik.gameObject); var t = PVUI.Img(ust, "ui_tabela", new Vector2(0, -222), new Vector2(470, 128)); t.name = "Mahalle"; baslik = t.rectTransform; for (int i = -1; i <= 1; i += 2) { var c = PVUI.Img(baslik, "ui_zincir", new Vector2(i * 150, 84), new Vector2(30, 74)); c.name = "Kemer"; }
            PVUI.Sigdir(PVUI.Txt(baslik, PVLoc.T("mh." + m), 48, Color.white, new Vector2(0, 19), new Vector2(390, 62)), 24); for (int i = 0; i < 5; i++) PVUI.Img(baslik, i < PVSave.YapiSayisi(m) ? "ui_nokta_dolu" : "ui_nokta", new Vector2((i - 2) * 46, -31), new Vector2(34, 34));
            if (m > 0) PVUI.Yuv(baslik, "krem", "s_geri", 92, new Vector2(-300, 0), () => Git(m - 1)); if (m < PVSave.MahalleSay - 1) PVUI.Yuv(baslik, PVSave.MahalleBitti(m) ? "krem" : "gri", PVSave.MahalleBitti(m) ? "s_ok" : "s_kilit", 92, new Vector2(300, 0), () => { if (PVSave.MahalleBitti(m)) Git(m + 1); else PVToast.Show(PVLoc.F("mh.once", PVLoc.T("mh." + m))); });
        }
        void Git(int k) { if (mesgul) return; m = PVSave.mahalle = k; PVSave.Save(); Sahne(); Yenile(); }

        // ---- sahne ----
        void Sahne()
        {
            StopAllCoroutines(); mesgul = false; kok = PVDunya.I.Temizle(); PVDunya.I.Isik(m == 3); foreach (var f in fiyat) if (f != null) Destroy(f.gameObject); fiyat.Clear(); kedi.Clear(); PVEtiket.Ppu = PVDunya.I.EvPpu; Baslik();
            PVModel.Koy(kok, "meydan" + m, Vector3.zero); PVModel.Koy(kok, "yamac" + m, new Vector3(0, 0, 5.0f)); var kiyi = new List<PVDunya.Kutu> { new PVDunya.Kutu(-7.4f, -4.4f, 7.4f, 30), new PVDunya.Kutu(1.7f, -6.7f, 2.9f, -4.4f) }; PVModel.Koy(kok, "iskele", new Vector3(2.3f, .02f, -6.95f), -90);
            var kayalar = new List<Vector3> { new Vector3(-6.4f, -5.0f, .55f), new Vector3(6.7f, -4.9f, .5f), new Vector3(-4.9f, -5.1f, .35f) }; for (int i = 0; i < 3; i++) PVModel.Koy(kok, "kaya" + (1 + i % 2), new Vector3(kayalar[i].x, -.02f, kayalar[i].y), i * 80, 1.25f - i * .15f); PVDunya.I.Kiyi(kiyi, kayalar, Rect.MinMaxRect(-10, -16, 10, 6));
            for (int i = 0; i < 5; i++) { arsa[i] = yapi[i] = null; if (PVSave.YapiVar(m, i)) YapiKoy(i); else ArsaKoy(i); }
            var g = new GameObject("KaptanVapuru"); vapur = g.transform; vapur.SetParent(kok, false); vapur.localPosition = new Vector3(.55f, 0, -7.6f); vapur.localRotation = Quaternion.Euler(0, 0, 0); var gv = new GameObject("Govde").transform; gv.SetParent(vapur, false); PVModel.Koy(gv, "vapur6", Vector3.zero, 0, 1.25f, PVModel.Malzeme(PVPalet.Renk[new[] { 0, 4, 6, 5, 3, 1 }[m]])); gv.gameObject.AddComponent<PVYuz>(); for (int i = 0; i < 4; i++) { var y = PVKediG.Koy(gv, new Vector3((i % 2 == 0 ? -.275f : .275f) * 1.25f, .85f, (-Boy6 / 2 + .61f + i / 2 * .5f) * 1.25f), (i * 2 + m) % 9, 0, 0, .7f); y.bindi = true; }
            PVModel.Koy(kok, "samandira", new Vector3(-3.4f, 0, -7.4f)).gameObject.AddComponent<PVYuz>(); PVMarti.Koy(kok, new Vector3(5.6f, Taban, -4.0f), 1.3f, true, 160); PVMarti.Koy(kok, new Vector3(-9, 3, 4), 1.3f, false); PVMarti.Koy(kok, new Vector3(-9, 3, 2), 1.2f, false);
            // gunluk hediye: iskeleye yanasan balikci sandigi
            if (sandikE != null) Destroy(sandikE.gameObject); sandikE = null; sandik = null; if (PVSave.SandikVar) { sandik = new GameObject("Sandik").transform; sandik.SetParent(kok, false); sandik.localPosition = new Vector3(-2.15f, -.06f, -6.25f); PVModel.Koy(sandik, "sandik", Vector3.zero, -14, 1.12f); sandik.gameObject.AddComponent<PVYuz>().gen = .05f; sandikE = PVTakip.Hediye(etiketler, PVLoc.T("sandik.al"), SandikAc); sandikE.Bagla(new Vector3(-2.15f, 1.02f, -6.25f)); }
            // kaptan: meydanin onunde
            kaptan = PVKediG.Koy(kok, new Vector3(-.9f, Taban, -3.35f), 0, 0, 14, 1.28f); kaptan.taban0 = Taban; kaptan.KaptanYap(); int kac = Mathf.Min(13, 4 + PVSave.YapiSayisi(m) * 2); for (int i = 0; i < kac; i++) KediEkle(i);
            StartCoroutine(KaptanC());
        }
        void SandikAc() { if (mesgul || PVApp.I.ModalRoot.childCount > 0) return; PVGunluk.Sandik(() => { if (sandikE != null) Destroy(sandikE.gameObject); sandikE = null; if (sandik == null) return; var s = sandik; sandik = null; PVEfekt.Pirilti(s.position + Vector3.up * .5f, 10, PVRenk.H("FFF2A8"), .8f); PVEfekt.Sicrama(s.position, 1.2f); StartCoroutine(PVAnim.Run(.35f, k => { if (s != null) s.localScale = Vector3.one * (1 - k); })); }); }
        const float Boy6 = 3.12f;
        void KediEkle(int i) { var p = PVGezgin.Bos(); var k = PVKediG.Koy(kok, new Vector3(p.x, Taban, p.y), (i * 4 + m * 2) % 9, 0, UnityEngine.Random.Range(-30f, 30f), .84f); k.taban0 = Taban; kedi.Add(k.gameObject.AddComponent<PVGezgin>()); }
        IEnumerator KaptanC() { while (true) { yield return PVTime.Wait(UnityEngine.Random.Range(3f, 6f)); if (kaptan != null) kaptan.Hopla(.3f); } }
        void YapiKoy(int i) { yapi[i] = PVModel.Koy(kok, "yapi_" + m + "_" + i, new Vector3(Yer[i].x, Taban, Yer[i].y), 0, YapiOlcek).transform; PVCanli.Bagla(yapi[i], m, i); }
        void ArsaKoy(int i)
        {
            arsa[i] = PVModel.Koy(kok, "arsa", new Vector3(Yer[i].x, Taban, Yer[i].y), 0, 1.2f).transform; int f = PVSave.YapiFiyat(m, i), k = i; var t = PVTakip.Fiyat(etiketler, "yapi_" + m + "_" + i, f, () => Kur(k)); t.Bagla(new Vector3(Yer[i].x, Taban + 1.15f, Yer[i].y)); fiyat.Add(t); t.no = i;
        }
        void Kur(int i)
        {
            if (mesgul) return; int f = PVSave.YapiFiyat(m, i); if (PVSave.balik < f) { PVAudio.Kilit(); PVToast.Show(PVLoc.F("ev.eksik", PVPaneller.Sayi(f - PVSave.balik))); return; }
            mesgul = true; PVSave.balik -= f; PVOlay.Harcadi(f, "building_" + m + "_" + i); PVSave.YapiYap(m, i); Yenile(); Baslik(); StartCoroutine(KurC(i));
        }
        IEnumerator KurC(int i)
        {
            var et = fiyat.Find(x => x != null && x.no == i); if (et != null) { fiyat.Remove(et); Destroy(et.gameObject); } var p = new Vector3(Yer[i].x, Taban, Yer[i].y); PVAudio.Insa(); for (int j = 0; j < 3; j++) { for (int q = 0; q < 6; q++) PVEfekt.Hava(p + new Vector3(UnityEngine.Random.Range(-.9f, .9f), .2f, UnityEngine.Random.Range(-.8f, .6f)), new Vector3(UnityEngine.Random.Range(-.8f, .8f), 1.1f, -.3f), PVEfekt.Goz.Duman, .6f, 1.5f, .8f, new Color(1, .98f, .93f, .9f)); PVHaptics.Play(PVHaptics.Kind.Medium); if (arsa[i] != null) StartCoroutine(PVAnim.Punch(arsa[i], .14f, .2f)); yield return PVTime.Wait(.24f); }
            if (arsa[i] != null) Destroy(arsa[i].gameObject); arsa[i] = null; YapiKoy(i); var t = yapi[i]; PVEfekt.Konfeti(p + Vector3.up * 1.2f, 46, 1); PVEfekt.Pirilti(p + Vector3.up * .8f, 10, PVRenk.H("FFF2A8"), 1.1f); PVHaptics.Play(PVHaptics.Kind.Success); foreach (var k in kedi) if (k != null && UnityEngine.Random.value < .7f) k.Sevin();
            yield return PVAnim.Run(PVSave.reduceMotion ? .15f : .55f, k => { if (t != null) t.localScale = YapiOlcek * new Vector3(1 + .2f * (1 - k), Mathf.LerpUnclamped(.05f, 1, PVAnim.OutBack(k, 2.6f)), 1 + .2f * (1 - k)); }); KediEkle(kedi.Count); KediEkle(kedi.Count); PVAudio.Miyav(); mesgul = false;
            if (PVSave.MahalleBitti(m)) { int bu = m; yield return PVTime.Wait(.7f); PVPaneller.MahalleBitti(bu, () => { if (bu < PVSave.MahalleSay - 1) Git(bu + 1); else Yenile(); }); Yenile(); }
        }
        public void OnPointerDown(PointerEventData e)
        {   // kediye dokununca ziplar ve miyavlar; arsaya dokununca kurar
            var p = PVDunya.I.Zemin(e.position, Taban + .35f); float en = .62f; PVGezgin s = null; foreach (var k in kedi) { if (k == null) continue; float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(k.transform.position.x, k.transform.position.z)); if (d < en) { en = d; s = k; } }
            if (s != null) { s.Sevin(); PVAudio.Miyav(); PVEfekt.Kalp(s.transform.position + Vector3.up * .8f, PVRenk.H("FF6B9A"), 3); return; } if (kaptan != null && Vector3.Distance(p, kaptan.transform.position) < 1f) { kaptan.Hopla(.35f); PVAudio.Miyav(); PVEfekt.Kalp(kaptan.transform.position + Vector3.up * 1.2f, PVRenk.H("FF6B9A"), 3); return; }
            for (int i = 0; i < 5; i++) if (arsa[i] != null && Vector2.Distance(new Vector2(p.x, p.z), new Vector2(Yer[i].x, Yer[i].y)) < 1f) { Kur(i); return; }
            if (sandik != null) { var z = PVDunya.I.Zemin(e.position, .25f); if (Mathf.Abs(z.x - sandik.position.x) < .85f && Mathf.Abs(z.z - sandik.position.z) < .75f) { PVAudio.Tap(); SandikAc(); return; } }
            if (vapur != null && Mathf.Abs(p.x - vapur.position.x) < 1 && Mathf.Abs(p.z - vapur.position.z) < 2) { PVAudio.Duduk(); PVEfekt.Duman(vapur.position + new Vector3(0, 1.8f, .7f), 1.8f); }
        }
        float dum; void Update() { if (boyut.x != Screen.width || boyut.y != Screen.height) Yerles(); dum -= PVTime.Dt; if (dum < 0 && vapur != null) { dum = .5f; PVEfekt.Duman(vapur.position + new Vector3(0, 1.62f, (Boy6 / 2 - .98f) * 1.25f), .9f); } }
        public void TestKur(int i) => Kur(i); public void TestMahalle(int k) { mesgul = false; Git(k); }
    }

    // sahnedeki noktayi izleyen, sabit boylu arayuz karti (fiyat etiketi)
    public class PVTakip : MonoBehaviour
    {
        Vector3 nokta; RectTransform rt; public int no; int fiyat; Image zemin; Text yazi; float f;
        public static PVTakip Fiyat(Transform ust, string gorsel, int n, Action a)
        {
            var im = PVUI.Img(ust, "ui_fiyat", Vector2.zero, new Vector2(176, 190), null, Vector2.zero, true); im.name = "FiyatEtiketi"; var t = im.gameObject.AddComponent<PVTakip>(); t.rt = im.rectTransform; t.zemin = im; t.fiyat = n; PVUI.Tikla(im.gameObject, a, false); PVUI.Ikon(im.transform, gorsel, 122, new Vector2(0, 32)); t.f = UnityEngine.Random.value * 6;
            var k = PVUI.Kutu(im.transform, "Fiyat", new Vector2(0, -38), new Vector2(160, 50)); t.yazi = PVUI.Txt(k, PVPaneller.Sayi(n), 32, PVRenk.Lacivert, Vector2.zero, new Vector2(100, 50)); PVUI.Sira(k, 4, 0, 150, PVUI.Ikon(k, "ic_balik", 48), t.yazi); return t;
        }
        // yesil "AL" etiketi (balikci sandigi)
        public static PVTakip Hediye(Transform ust, string yazi, Action a)
        {
            var b = PVUI.Btn(ust, "yesil", yazi, 34, Vector2.zero, new Vector2(170, 88), a, null, Vector2.zero); b.name = "SandikEtiketi"; var t = b.gameObject.AddComponent<PVTakip>(); t.rt = b; t.yeter = true; t.f = 1; return t;
        }
        public void Yeter(int balik) { bool v = balik >= fiyat; zemin.sprite = PVArt.Get(v ? "ui_fiyat_yesil" : "ui_fiyat"); yazi.color = v ? Color.white : PVRenk.Lacivert; var a = yazi; yeter = v; } bool yeter;
        public void Bagla(Vector3 p) { nokta = p; Koy(); }
        void Koy() { var sf = PVApp.I.Tuval.scaleFactor; if (sf <= 0) return; Vector2 p = PVDunya.I.Kam.WorldToScreenPoint(nokta); rt.anchoredPosition = PVSutun.Yer(p, sf) + new Vector2(0, yeter && !PVSave.reduceMotion ? Mathf.Abs(Mathf.Sin(PVTime.T * 2.6f + f)) * 12 : 0); }
        void LateUpdate() => Koy();
    }

    // meydanda dolasan kedi
    public class PVGezgin : MonoBehaviour
    {
        PVKediG k; float bekle; Vector2 hedef; bool yuru; void Awake() { k = GetComponent<PVKediG>(); bekle = UnityEngine.Random.Range(.5f, 5f); }
        static bool Uygun(Vector2 p) { foreach (var y in PVEv.Yer) if (Vector2.Distance(p, new Vector2(y.x, y.y)) < y.z + .35f) return false; if (Vector2.Distance(p, new Vector2(-.9f, -3.35f)) < 1f) return false; return true; }
        public static Vector2 Bos() { for (int i = 0; i < 60; i++) { var p = new Vector2(UnityEngine.Random.Range(-4.9f, 4.9f), UnityEngine.Random.Range(-3.6f, 3.6f)); if (Uygun(p)) return p; } return new Vector2(0, 0); }
        public void Sevin() { if (!yuru) k.Hopla(.45f); }
        void Update()
        {
            if (yuru) return; bekle -= PVTime.Dt; if (bekle > 0) return; bekle = UnityEngine.Random.Range(1.6f, 6f); if (UnityEngine.Random.value < .25f) { k.Hopla(.2f); return; }
            Vector2 a = new Vector2(transform.localPosition.x, transform.localPosition.z); for (int i = 0; i < 12; i++) { var h = Bos(); if (Vector2.Distance(a, h) > 4.2f) continue; bool acik = true; for (float t = .1f; t < 1; t += .1f) if (!Uygun(Vector2.Lerp(a, h, t))) { acik = false; break; } if (acik) { hedef = h; StartCoroutine(Yuru()); return; } }
        }
        IEnumerator Yuru()
        {
            yuru = true; var t = transform; Vector3 a = t.localPosition, h = new Vector3(hedef.x, PVEv.Taban, hedef.y); float d = Vector3.Distance(a, h); int n = Mathf.Max(1, Mathf.RoundToInt(d / .42f)); float yon = Mathf.Atan2(a.x - h.x, a.z - h.z) * Mathf.Rad2Deg; var q0 = t.localRotation; var q1 = Quaternion.Euler(0, Mathf.Clamp(Mathf.DeltaAngle(0, yon), -78, 78), 0);
            for (int i = 0; i < n; i++) { Vector3 p0 = Vector3.Lerp(a, h, (float)i / n), p1 = Vector3.Lerp(a, h, (i + 1f) / n); yield return PVAnim.Run(.24f, k => { t.localPosition = Vector3.Lerp(p0, p1, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * .13f; t.localRotation = Quaternion.Slerp(t.localRotation, q1, .2f); }); yield return PVTime.Wait(.03f); }
            q0 = t.localRotation; q1 = Quaternion.Euler(0, UnityEngine.Random.Range(-28f, 28f), 0); yield return PVAnim.Run(.3f, k => t.localRotation = Quaternion.Slerp(q0, q1, k)); yuru = false;
        }
    }

    // yapilarin kucuk hareketleri (fener isigi, su, salincak, tramvay...)
    public class PVCanli : MonoBehaviour
    {
        int tur; float t; Transform ek; Vector3 ilk;
        public static void Bagla(Transform y, int m, int i)
        {
            string a = m + "_" + i; int tur = a == "1_2" ? 1 : a == "2_4" ? 2 : a == "4_0" ? 3 : a == "0_1" || a == "3_0" ? 4 : a == "0_3" || a == "3_3" ? 5 : a == "2_2" || a == "4_1" ? 6 : a == "5_0" ? 7 : 0; if (tur == 0) return; var c = y.gameObject.AddComponent<PVCanli>(); c.tur = tur; c.ilk = y.localPosition;
            if (tur == 6) y.GetComponent<MeshRenderer>().sharedMaterial = PVModel.Malzeme(Color.white, null, 0, .010f); if (tur == 2) { c.ek = PVModel.Koy(y, "salincak_ip", new Vector3(0, 1.45f, 0)).transform; }
        }
        void Update()
        {
            t -= PVTime.Dt; if (tur == 2 && ek != null) ek.localRotation = Quaternion.Euler(Mathf.Sin(PVTime.T * 1.9f) * (PVSave.reduceMotion ? 4 : 17), 0, 0); if (t > 0) return; var p = transform.position;
            if (tur == 1) { t = .10f; PVEfekt.Hava(p + new Vector3(UnityEngine.Random.Range(-.06f, .06f), 1.55f, 0), new Vector3(UnityEngine.Random.Range(-.9f, .9f), 1.7f, UnityEngine.Random.Range(-.7f, .7f)), PVEfekt.Goz.Damla, .13f, .08f, .75f, new Color(.85f, .96f, 1, .9f), .45f); }
            else if (tur == 3) { t = .7f; PVEfekt.Pirilti(p + new Vector3(0, 2.8f, -.1f), 1, PVRenk.H("FFE88A"), .25f); }
            else if (tur == 4) { t = 1.2f; PVEfekt.Pirilti(p + new Vector3(0, 2.5f, -.2f), 1, PVRenk.H("FFF0A8"), .4f); }
            else if (tur == 5) { t = .55f; PVEfekt.Duman(p + new Vector3(-.4f, .85f, -.2f), .5f); }
            else if (tur == 7) { t = .8f; PVEfekt.Duman(p + new Vector3(0, .62f, -.73f), .28f); }   // kiyi minderleri: caydanlik buhari
            else t = 9;
        }
    }
}
