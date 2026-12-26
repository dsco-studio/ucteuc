using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MisafirGeliyor
{
    // Oyun tahtasi. Dokunusta kural hemen cozulur (MGDurum); goruntu olaylari zaman cizgisine dizip arkadan oynatir, oyuncu beklemez.
    public class MGOyun : MonoBehaviour
    {
        public int n; public MGBolum B; public MGDurum S; public MGHud Hud; public MGYigin Y; public MGOda Oda; public bool Hazir, Kaybetti, Bitti, Durdu; readonly MGToplu T = new MGToplu(); readonly List<MGSonuc> olay = new List<MGSonuc>(); public int Hamle => S.hamle; public int DevamSay; System.Random rast; public bool Bos => uc.Count == 0 && is_ == 0 && Hazir;
        float Zaman; int is_;      // Zaman: tahta saati; is_: suren sahneler

        // ---- sepetler ----
        public sealed class Sepet { public int yer, tip, adet; public string model; public Color ton; public float x, gelT, hazirT, bitT = 1e9f, sonInis, zip; public int inen, planli; public readonly List<(int tip, int renk, Matrix4x4 m, float t)> ic = new List<(int, int, Matrix4x4, float)>(); public Vector3 Kay; public bool gitti; }
        public Sepet[] sep; readonly List<Sepet> cikan = new List<Sepet>();
        // ---- dolap ----
        sealed class Goz { public int yuva = -1, tip, renk; public float varis, bosT, zip; public bool gorunur; } readonly List<Goz> goz = new List<Goz>(); int bavul;
        // ---- ucanlar ----
        sealed class Ucan { public int tip, renk; public Vector3 p0, p1, c; public Quaternion q0, q1; public float s0, s1, bas, son; public Action var; public bool kay, basladi; public Action baslar; }
        readonly List<Ucan> uc = new List<Ucan>(); struct Parca { public string ad; public Color ton; public Vector3 p, v, w; public Quaternion q; public float s, t, omur; } readonly List<Parca> parca = new List<Parca>();
        static readonly string[] Kap = { "sepet_hasir", "kasa", "koli" }; static readonly string[] KapTon = { "E8503A", "3C7DD9", "2F9E8F", "F6B432", "8E5BB5", "F2709C", "F28C38", "49B8C9" };

        public static MGOyun Kur(Transform ust, int n)
        {
            var rt = MGUI.Doldur(MGUI.Kutu(ust, "Oyun", Vector2.zero, Vector2.zero)); var o = rt.gameObject.AddComponent<MGOyun>(); o.n = n; o.Yap(); return o;
        }
        void Yap()
        {
            B = MGBolumler.Al(n); S = new MGDurum(B); rast = new System.Random(n * 7 + 1); var kok = MGDunya.I.Temizle(); MGDunya.I.Isik(0); Oda = MGOda.Kur(kok, B.oda, B.palet); Y = new MGYigin(S);
            for (int i = 0; i < S.Goz; i++) goz.Add(new Goz()); bavul = Mathf.Max(0, 6 - B.goz);
            sep = new Sepet[B.acik]; for (int k = 0; k < B.acik; k++) if (S.sepet[k] >= 0) { sep[k] = YeniSepet(k, S.sepet[k], .15f + k * .10f); }
            // dokunma yuzeyi (arayuzun en altinda)
            var im = MGUI.Img(transform, "px", Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0), null, true); MGUI.Doldur(im.rectTransform); im.name = "Dokunma"; im.gameObject.AddComponent<MGDokunma>().O = this;
            Hud = MGHud.Kur(this); Hud.Bitir(); Kadraj();
            // giris: esyalar odaya dokulur
            if (!MGSave.reduceMotion) { var s = new List<int>(); for (int i = 0; i < B.N; i++) s.Add(i); s.Sort((a, b) => Y.e[a].p.y.CompareTo(Y.e[b].p.y)); for (int i = 0; i < s.Count; i++) { var e = Y.e[s[i]]; e.gir = 0; e.girBek = .10f + .75f * i / s.Count + (float)rast.NextDouble() * .10f; } StartCoroutine(Giris(.10f + .75f + .10f + .42f)); } else Hazir = true;
        }
        IEnumerator Giris(float s) { yield return MGTime.Wait(.35f); for (int i = 0; i < 6; i++) { MGAudio.Dokul(i); MGDunya.I.Sars(.05f, .16f); yield return MGTime.Wait(.13f); } yield return MGTime.Wait(Mathf.Max(0, s - .35f - .78f)); Hazir = true; Hud.Basla(); }
        int ew, eh; void Kadraj() { ew = Screen.width; eh = Screen.height; MGDunya.I.OdaKadraj(Hud.UstPx, Hud.AltPx); Hud.Yerles(); }

        Sepet YeniSepet(int k, int sira, float gec) { int t = B.sTip[sira]; var e = MGEsya.Al(t); return new Sepet { yer = k, tip = t, adet = B.sAdet[sira], model = Kap[e.kap], ton = MGRenk.H(KapTon[(t * 5 + 3) % KapTon.Length]).linear, x = MGDuzen.SepetX(k, B.acik), gelT = Zaman + gec, hazirT = Zaman + gec + .34f }; }

        // ---------------- dokunma ----------------
        public int BasiliYuva { get; private set; } = -1;
        public void Bas(Vector2 px) { if (!Hazir || Durdu || S.kazandi || S.kaybetti) return; Isaretle(Y.Bul(MGDunya.I, px)); }
        void Isaretle(int i) { if (i == BasiliYuva) return; if (BasiliYuva >= 0) Y.e[BasiliYuva].isiH = 0; BasiliYuva = i; if (i >= 0 && S.Serbest(i)) Y.e[i].isiH = 1; }
        public void Birak(bool iptal) { int i = BasiliYuva; Isaretle(-1); if (iptal || i < 0 || !Hazir || Durdu) return; Dokun(i); }
        public bool Dokun(int i)
        {
            if (S.kazandi || S.kaybetti || S.gitti[i]) return false; Hud.IpucuKapat(); if (!S.Serbest(i)) { Kilitli(i); return false; }
            if (!S.Konabilir(i)) { Y.e[i].sal = .35f; MGAudio.Olmaz(); MGHaptics.Play(MGHaptics.Kind.Error); Oda.DolapVur(.10f); MGToast.Show(MGLoc.T("dolap.dolu"), 1.4f); return false; }
            Oynat(o => S.Dokun(i, o)); Hud.Oynandi(i); return true;
        }
        void Kilitli(int i) { MGAudio.Olmaz(); MGHaptics.Play(MGHaptics.Kind.Light); Y.e[i].sal = .30f; foreach (int u in B.ust[i]) if (!S.gitti[u]) StartCoroutine(Yan(u)); }
        IEnumerator Yan(int u) { Y.e[u].isiH = 1; yield return MGTime.Wait(.22f); if (u != BasiliYuva) Y.e[u].isiH = 0; }

        // ---------------- olaylar -> goruntu ----------------
        bool Oynat(Func<List<MGSonuc>, bool> f)
        {
            olay.Clear(); if (!f(olay)) return false; float bas = Zaman; int k = 0; foreach (var o in olay)
            {
                switch (o.tur)
                {
                    case MGSonucTur.Sepete: { var e = Y.e[o.yuva]; var s = sep[o.yer]; Y.Al(o.yuva); SepeteUcur(e.tip, e.renk, e.m, 1, s, o.sira, bas + k * .07f, k == 0 ? .44f : .48f); k++; break; }
                    case MGSonucTur.Dolaba: { var e = Y.e[o.yuva]; Y.Al(o.yuva); DolabaUcur(o.yuva, e.tip, e.renk, e.m, o.goz, bas + k * .07f); k++; break; }
                    case MGSonucTur.SepetDoldu: { var s = sep[o.yer]; s.bitT = Mathf.Max(s.sonInis + .16f, Zaman); cikan.Add(s); sep[o.yer] = null; sonCikis = Mathf.Max(sonCikis, s.bitT + .55f); break; }
                    case MGSonucTur.SepetGeldi: { float t = Zaman; foreach (var c in cikan) if (c.yer == o.yer) t = Mathf.Max(t, c.bitT + .30f); sep[o.yer] = YeniSepet(o.yer, o.sira, t - Zaman); Hud.Etiket(sep[o.yer]); break; }
                    case MGSonucTur.DolaptanSepete: { var g = goz[o.goz]; var s = sep[o.yer]; float t = Mathf.Max(Mathf.Max(bas, g.varis + .05f), s.hazirT - .10f) + o.sira * .06f; var m = GozMatris(o.goz, g.tip); int tip = g.tip, renk = g.renk; g.yuva = -1; g.bosT = t; var gg = g; SepeteUcur(tip, renk, m, .8f, s, o.sira, t, .46f, () => { gg.gorunur = false; MGAudio.Dolaptan(); }); break; }
                    case MGSonucTur.HaliAltinaKoy: { var g = goz[o.goz]; float t = Mathf.Max(bas + o.goz * .05f, g.varis); var m = GozMatris(o.goz, g.tip); var gg = g; g.yuva = -1; g.bosT = t; uc.Add(new Ucan { tip = g.tip, renk = g.renk, p0 = m.GetPosition(), p1 = HaliUc, c = (m.GetPosition() + HaliUc) / 2 + Vector3.up * 5, q0 = m.rotation, q1 = Quaternion.Euler(0, 80, 0) * m.rotation, s0 = m.lossyScale.x, s1 = .35f, bas = t, son = t + .55f, baslar = () => gg.gorunur = false, var = () => { MGEfekt.Toz(HaliUc, 3); MGAudio.Pat(.5f); } }); break; }
                    case MGSonucTur.HalidanSepete: { var s = sep[o.yer]; float t = Mathf.Max(bas, s.hazirT - .10f) + o.sira * .06f; SepeteUcur(S.tip[o.yuva], S.renk[o.yuva], Matrix4x4.TRS(HaliUc, Quaternion.identity, Vector3.one * .4f), .4f, s, o.sira, t, .50f, () => MGEfekt.Toz(HaliUc, 2)); break; }
                    case MGSonucTur.Bedava: { Y.Al(o.yuva); break; }
                    case MGSonucTur.TozAlindi: { MGEfekt.Toz(Y.e[o.yuva].orta, 5); MGAudio.Pat(.5f); break; }
                    case MGSonucTur.Kazandi: { StartCoroutine(Kazan()); break; }
                    case MGSonucTur.Kaybetti: { StartCoroutine(Patla()); break; }
                }
            }
            Y.Karart(false); Y.Harita(false); Hud.Yaz(); return true;
        }
        float sonCikis; static readonly Vector3 HaliUc = new Vector3(-3.5f, .10f, -4.9f);

        // sepet ici yerlesim: iki sira; esyalar yuzunu kameraya doner
        static readonly Vector2[] icYer = { new Vector2(-.70f, .16f), new Vector2(.06f, .24f), new Vector2(.74f, .10f), new Vector2(-.36f, -.24f), new Vector2(.42f, -.26f), new Vector2(.02f, -.06f) };
        Matrix4x4 IcMatris(Sepet s, int tip, int sira) { var v = Vitrin(tip); float o = Mathf.Min(.78f, 1.18f / Mathf.Max(v.boy.x, v.boy.y * .9f)); if (s.adet > 4) o *= .92f; var y = icYer[sira % 6]; int h = (sira * 37 + tip * 11) % 17 - 8; var q = Quaternion.Euler(h * .8f, h * 3.2f, h * 1.6f) * Quaternion.Euler(MGEsya.Al(tip).vit); return Matrix4x4.TRS(new Vector3(y.x * 1.02f, .30f + (sira / 3) * .34f + v.boy.y * o * .5f, y.y) - q * v.o.Orta * o, q, Vector3.one * o); }
        void SepeteUcur(int tip, int renk, Matrix4x4 m, float s0, Sepet s, int sira, float bas, float sure, Action baslar = null)
        {
            var i = IcMatris(s, tip, sira); var k = new Vector3(s.x, 0, MGDuzen.SepetZ); float son = Mathf.Max(bas + sure, s.hazirT + .10f + sira * .05f); Vector3 p0 = m.GetPosition(), p1 = i.GetPosition() + k; s.planli++; s.sonInis = Mathf.Max(s.sonInis, son);
            uc.Add(new Ucan { tip = tip, renk = renk, p0 = p0, p1 = p1, c = new Vector3(Mathf.Lerp(p0.x, p1.x, .62f), Mathf.Max(p0.y, p1.y) + 6.2f, Mathf.Lerp(p0.z, p1.z, .70f)), q0 = m.rotation, q1 = i.rotation, s0 = m.lossyScale.x, s1 = i.lossyScale.x, bas = bas, son = son, baslar = baslar, var = () => { s.ic.Add((tip, renk, i, Zaman)); s.inen++; s.zip = 1; MGAudio.Sepete(s.inen, s.adet); MGHaptics.Play(MGHaptics.Kind.Light); MGEfekt.Kivilcim(p1 + Vector3.up * .8f, 5); Hud.EtiketYaz(s); } });
        }
        void DolabaUcur(int yuva, int tip, int renk, Matrix4x4 m, int g, float bas)
        {
            while (goz.Count <= g) goz.Add(new Goz()); var x = goz[g]; var h = GozMatris(g, tip); float son = Mathf.Max(bas + .46f, x.bosT + .12f); x.yuva = yuva; x.tip = tip; x.renk = renk; x.varis = son; Vector3 p0 = m.GetPosition(), p1 = h.GetPosition();
            uc.Add(new Ucan { tip = tip, renk = renk, p0 = p0, p1 = p1, c = new Vector3(Mathf.Lerp(p0.x, p1.x, .5f), Mathf.Max(p0.y, p1.y) + 2.4f, Mathf.Lerp(p0.z, p1.z, .35f) - .8f), q0 = m.rotation, q1 = h.rotation, s0 = m.lossyScale.x, s1 = h.lossyScale.x, bas = bas, son = son, var = () => { x.gorunur = true; x.zip = 1; Oda.DolapVur(.05f + .02f * S.DolapDolu); MGAudio.Dolaba(S.DolapDolu, S.Goz); MGHaptics.Play(MGHaptics.Kind.Medium); MGEfekt.Toz(p1, 2); Hud.Yaz(); } });
        }

        // vitrin durusu: donmus kutunun olculeri
        public struct Vit { public MGOrgu o; public Vector3 lo, boy; } static readonly Dictionary<int, Vit> vit = new Dictionary<int, Vit>();
        public static Vit Vitrin(int tip) { if (vit.TryGetValue(tip, out var v)) return v; var e = MGEsya.Al(tip); v.o = MGModel.Orgu(e.ad); var q = Quaternion.Euler(e.vit); Vector3 lo = Vector3.one * 1e9f, hi = -lo; foreach (var p in v.o.P) { var w = q * (p - v.o.Orta); lo = Vector3.Min(lo, w); hi = Vector3.Max(hi, w); } v.lo = lo; v.boy = hi - lo; return vit[tip] = v; }
        Matrix4x4 GozMatris(int g, int tip) { var v = Vitrin(tip); float o = Mathf.Min(.86f, Mathf.Min(1.38f / v.boy.x, 1.92f / (v.boy.y + v.boy.z * .55f))); var q = Quaternion.Euler(MGEsya.Al(tip).vit); var p = MGDuzen.Goz(g) + new Vector3(0, -v.lo.y * o, 0); return Matrix4x4.TRS(p - q * v.o.Orta * o, q, Vector3.one * o); }

        // ---------------- her kare ----------------
        void Update()
        {
            if (Screen.width != ew || Screen.height != eh) Kadraj(); float dt = Mathf.Min(MGTime.Dt, .05f); Zaman += dt; Y.Guncelle(dt); MGYukseklik.Guncelle(dt); T.Basla(); Y.Ciz(T);
            for (int i = 0; i < uc.Count; i++)
            {
                var u = uc[i]; if (Zaman < u.bas) { if (u.baslar == null) T.Ekle(MGEsya.Al(u.tip).ad, Matrix4x4.TRS(u.p0, u.q0, Vector3.one * u.s0), MGEsya.Al(u.tip).Ton(u.renk), Vector4.zero); continue; } if (!u.basladi) { u.basladi = true; u.baslar?.Invoke(); }
                float k = Mathf.Clamp01((Zaman - u.bas) / Mathf.Max(.01f, u.son - u.bas)); if (k >= 1) { uc.RemoveAt(i--); u.var?.Invoke(); continue; } float e = k < .5f ? 1.75f * k * k + .125f * k * 1f : 1 - 1.75f * (1 - k) * (1 - k) - .125f * (1 - k); e = Mathf.Clamp01(e); Vector3 p = (1 - e) * (1 - e) * u.p0 + 2 * e * (1 - e) * u.c + e * e * u.p1; float s = Mathf.Lerp(u.s0, u.s1, Mathf.Clamp01(e * 1.15f - .1f)) * (1 + .10f * Mathf.Sin(e * Mathf.PI));
                T.Ekle(MGEsya.Al(u.tip).ad, Matrix4x4.TRS(p, Quaternion.Slerp(u.q0, u.q1, Mathf.Clamp01(e * 1.25f)), Vector3.one * s), MGEsya.Al(u.tip).Ton(u.renk), new Vector4(0, .10f * Mathf.Sin(e * Mathf.PI), 0, 0));
            }
            for (int k = 0; k < sep.Length; k++) if (sep[k] != null) SepetCiz(sep[k], dt); for (int i = cikan.Count - 1; i >= 0; i--) { SepetCiz(cikan[i], dt); if (cikan[i].gitti) cikan.RemoveAt(i); }
            for (int g = 0; g < goz.Count; g++) { var x = goz[g]; if (!x.gorunur) continue; x.zip = Mathf.MoveTowards(x.zip, 0, dt * 3.4f); var m = GozMatris(g, x.tip); float z = 1 + .16f * Mathf.Sin(x.zip * Mathf.PI) * x.zip; T.Ekle(MGEsya.Al(x.tip).ad, Matrix4x4.Translate(Oda.DolapKay + new Vector3(0, .10f * Mathf.Sin(x.zip * Mathf.PI), 0)) * m * Matrix4x4.Scale(Vector3.one * z), MGEsya.Al(x.tip).Ton(x.renk), Vector4.zero); }
            for (int i = 0; i < bavul; i++) T.Ekle("valiz", Matrix4x4.TRS(MGDuzen.Goz(5 - i) + Oda.DolapKay + new Vector3(0, .52f, .05f), Quaternion.Euler(0, i == 0 ? 8 : -10, 0), Vector3.one * .74f), Color.white, Vector4.zero);
            for (int i = parca.Count - 1; i >= 0; i--) { var p = parca[i]; p.t += dt; if (p.t > p.omur) { parca.RemoveAt(i); continue; } p.v += new Vector3(0, -15, 0) * dt; p.p += p.v * dt; p.q = Quaternion.Euler(p.w * dt) * p.q; parca[i] = p; T.Ekle(p.ad, Matrix4x4.TRS(p.p, p.q, Vector3.one * p.s), p.ton, Vector4.zero); }
            int d = S.DolapDolu, bos = S.Goz - d; Oda.Uyari(S.kaybetti || S.kazandi ? 0 : bos <= 0 ? 1 : bos == 1 ? .45f : 0); T.Ciz();
        }
        void SepetCiz(Sepet s, float dt)
        {
            Vector3 k = Vector3.zero; float a = 0; if (Zaman < s.gelT) { s.Kay = new Vector3(30, 0, 0); return; } float g = Mathf.Clamp01((Zaman - s.gelT) / .34f); if (g < 1) { float e = MGAnim.OutBack(g, 1.25f); k.z = -(1 - e) * 5.5f; k.y = Mathf.Sin(g * Mathf.PI) * .35f; }
            if (Zaman > s.bitT) { float c = (Zaman - s.bitT) / .52f; if (c >= 1) { s.gitti = true; s.Kay = new Vector3(30, 0, 0); return; } if (s.zip != 2) { s.zip = 2; Doldu(s); } k.y += Mathf.Sin(Mathf.Clamp01(c / .5f) * Mathf.PI) * .9f; a = Mathf.Sin(Mathf.Clamp01(c / .5f) * Mathf.PI * 2) * 5; if (c > .42f) { float q = (c - .42f) / .58f; k.z -= q * q * 6.5f; } }
            float z = s.zip < 1.5f ? s.zip = Mathf.MoveTowards(s.zip, 0, dt * 3.6f) : 0; float ez = Mathf.Sin(z * Mathf.PI) * z * .10f; s.Kay = k; var m = Matrix4x4.TRS(new Vector3(s.x, 0, MGDuzen.SepetZ) + k, Quaternion.Euler(0, 0, a), new Vector3(1 + ez, 1 - ez, 1 + ez) * .98f); T.Ekle(s.model, m, s.ton, Vector4.zero);
            foreach (var (tip, renk, i, t) in s.ic) { float v = Mathf.Clamp01((Zaman - t) / .22f); var im = i; if (v < 1) im = Matrix4x4.Translate(new Vector3(0, -.10f * Mathf.Sin(v * Mathf.PI), 0)) * i; T.Ekle(MGEsya.Al(tip).ad, m * im, MGEsya.Al(tip).Ton(renk), Vector4.zero); }
        }
        void Doldu(Sepet s) { MGAudio.SepetTamam(); MGHaptics.Play(MGHaptics.Kind.Success); var p = new Vector3(s.x, 1.6f, MGDuzen.SepetZ); MGEfekt.Konfeti(p, 16, .8f); MGEfekt.Kivilcim(p, 10); Hud.Doldu(s); }

        // ---------------- son ----------------
        IEnumerator Kazan()
        {
            is_++; Bitti = true; Hud.Kapan(); while (uc.Count > 0 || cikan.Count > 0) yield return null; yield return MGTime.Wait(.12f); MGAudio.Win(); for (int i = 0; i < 7; i++) { for (int k = 0; k < 4; k++) MGEfekt.Pirilti(new Vector3((float)rast.NextDouble() * 8.6f - 4.3f, .3f, -5.5f + i * 1.7f), 2, new Color(1, .96f, .78f, 1)); yield return MGTime.Wait(.05f); }
            is_--; yield return MGMisafirG.Gel(this); MGApp.I.BolumKazanildi(this);
        }
        IEnumerator Patla()
        {
            is_++; Kaybetti = true; while (uc.Count > 0) yield return null; MGAudio.Gicirti(); for (float t = 0; t < .85f; t += MGTime.Dt) { Oda.Uyari(1); Oda.DolapVur(.05f + t * .16f); yield return null; } MGAudio.Patlama(); MGHaptics.Play(MGHaptics.Kind.Error); MGDunya.I.Sars(.34f, .55f); var or = new Vector3(MGDuzen.DolapX, 2.6f, MGDuzen.DolapZ + .3f); MGEfekt.Toz(or, 14, 2.2f);
            for (int g = 0; g < goz.Count; g++) { var x = goz[g]; if (!x.gorunur) continue; x.gorunur = false; var m = GozMatris(g, x.tip); Firlat(MGEsya.Al(x.tip).ad, MGEsya.Al(x.tip).Ton(x.renk), m.GetPosition(), m.lossyScale.x); } for (int i = 0; i < 16; i++) { int t = B.tip[rast.Next(B.N)]; Firlat(MGEsya.Al(t).ad, MGEsya.Al(t).Ton(i), or + new Vector3((float)rast.NextDouble() * 4 - 2, (float)rast.NextDouble() * 3 - 1.4f, 0), .7f); }
            MGAudio.Fail(); Hud.Saskin(); yield return MGTime.Wait(1.15f); is_--; MGPaneller.Kaybettin(this);
        }
        void Firlat(string ad, Color c, Vector3 p, float s) { float R(float a, float b) => a + (float)rast.NextDouble() * (b - a); parca.Add(new Parca { ad = ad, ton = c, p = p, q = Quaternion.Euler(R(0, 360), R(0, 360), 0), v = new Vector3(R(-4.6f, 6.2f), R(4.5f, 10f), R(-11f, -4f)), w = new Vector3(R(-420, 420), R(-420, 420), R(-420, 420)), s = s, omur = 2.4f }); }
        // devam: dolaptakiler halinin altina supurulur
        public void Devam() { Kaybetti = false; DevamSay++; HaliAltiYap(true); }

        // ---------------- guclendiriciler ----------------
        public bool Guc(int i)
        {
            if (!Hazir || S.kazandi || S.kaybetti || is_ > 0) return false; switch (i) { case 0: return TerlikYap(); case 1: return HaliAltiYap(false); case 2: return SupurgeYap(); default: return AnneYap(); }
        }
        bool TerlikYap() { if (S.kalan < 4) return false; StartCoroutine(Terlik()); return true; }
        IEnumerator Terlik()
        {
            is_++; Hazir = false; MGAudio.Vin(); Vector3 a = new Vector3(6.5f, 3, -12), b = new Vector3(0, 1.4f, -.6f); for (float t = 0; t < 1; t += MGTime.Dt / .42f) { float e = t; var p = Vector3.Lerp(a, b, e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * 3.4f; T2.Ekle("anne_terligi", Matrix4x4.TRS(p, Quaternion.Euler(t * 900, t * 260, 0), Vector3.one * 1.9f), MGRenk.H("E8412F").linear, Vector4.zero); yield return null; }
            MGAudio.Sap(); MGHaptics.Play(MGHaptics.Kind.Medium); MGDunya.I.Sars(.26f, .4f); MGEfekt.Toz(b, 14, 2.4f); var k = S.Karistir(rast); if (k != null) { Y.Karistir(k); for (int i = 0; i < Y.e.Length; i++) { var e = Y.e[i]; if (!e.var) continue; e.gir = .30f + (float)rast.NextDouble() * .15f; } }
            Y.Karart(false); yield return MGTime.Wait(.55f); Hazir = true; is_--; Hud.Yaz();
        }
        readonly MGToplu T2 = new MGToplu(); void LateUpdate() { T2.Ciz(); T2.Basla(); }
        bool HaliAltiYap(bool devam) { if (S.DolapDolu == 0) return false; Oynat(o => S.HaliAlti(o)); MGAudio.Supur(); return true; }
        bool SupurgeYap() { int k = S.SupurgeSepeti(); if (k < 0) return false; StartCoroutine(Supurge(k)); return true; }
        IEnumerator Supurge(int k)
        {
            is_++; Hazir = false; MGAudio.Supurge(); var a = new Vector3(8, .2f, -2.5f); var b = new Vector3(3.1f, .2f, -2.2f); Matrix4x4 M(Vector3 p, float w) => Matrix4x4.TRS(p, Quaternion.Euler(0, 35 + Mathf.Sin(Zaman * 9) * 5 * w, 0), Vector3.one * 1.5f); var c = MGRenk.H("E8503A").linear; for (float t = 0; t < 1; t += MGTime.Dt / .35f) { T2.Ekle("supurge", M(Vector3.Lerp(a, b, MGAnim.OutBack(t)), 0), c, Vector4.zero); yield return null; }
            Oynat(o => S.Supur(k, o)); Y.Dusur(); Y.Harita(false); for (float t = 0; t < .9f; t += MGTime.Dt) { T2.Ekle("supurge", M(b + new Vector3(Mathf.Sin(t * 40) * .04f, 0, 0), 1), c, Vector4.zero); if (UnityEngine.Random.value < .5f) MGEfekt.Toz(b + new Vector3(-1.6f, .1f, -.6f), 1, .5f); yield return null; } for (float t = 0; t < 1; t += MGTime.Dt / .3f) { T2.Ekle("supurge", M(Vector3.Lerp(b, a, t * t), 0), c, Vector4.zero); yield return null; }
            is_--; if (!S.kazandi) Hazir = true;
        }
        bool AnneYap() { int i = S.Ipucu(); if (i < 0) return false; Hud.Ipucu(i); return true; }

        // test
        public IEnumerator BotHamle(int i) { while (!Hazir || is_ > 0) yield return null; Dokun(i); }
    }

    // butun ekrani kaplayan dokunma yuzeyi
    public class MGDokunma : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public MGOyun O; int pid = -99; Vector2 ilk; public void OnPointerDown(PointerEventData e) { if (pid != -99) return; pid = e.pointerId; ilk = e.position; O.Bas(e.position); }
        public void OnDrag(PointerEventData e) { if (e.pointerId == pid) O.Bas(e.position); }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId != pid) return; pid = -99; O.Birak(false); }
        void OnDisable() { pid = -99; }
    }
}
