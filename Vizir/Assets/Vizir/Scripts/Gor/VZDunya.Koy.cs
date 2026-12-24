using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    // Kovan Koyu ekrani: ayni 60 derece bakis, asagi dogru kaydirilan bahce. On bes arsa iki sutunda; kurulan ev yerinden ziplayarak cikar.
    public partial class VZDunya
    {
        Transform koyK, koyCanli; MeshRenderer koyYer; Material koyCim; class Dilim { public VZYigin y = new VZYigin(); public MeshRenderer r; } readonly List<Dilim> dilim = new List<Dilim>(); readonly int[] evParca = new int[15]; readonly Matrix4x4[] evMat = new Matrix4x4[15]; float koyZ, koySat; readonly List<VZKoylu> koyKoylu = new List<VZKoylu>(); readonly List<Vector3> koyBaca = new List<Vector3>(); int koySurum = -1; string koyIz; float koyDuman;
        public const float KoySol = 238f;
        // arsanin tuval duzenindeki yeri: x piksel, y asagi dogru piksel (kaydirilmamis)
        public static Vector2 KoyYer(int b, float sat) => new Vector2(b % 2 == 0 ? -KoySol : KoySol, -(b / 2 * sat + (b % 2) * sat * .5f));
        static Vector3 KoyDunya(Vector2 p, float h = 0) => new Vector3(p.x / PX, h, p.y / PX / SE);
        public Vector3 KoyArsa(int b, float h = 0) => KoyDunya(KoyYer(b, koySat), h);
        public void KoyAc(float sat) { koySat = sat; Goster(Bakis.Koy); }
        public float KoyKay { set => koyZ = -value / PX / SE; }          // kaydirma (piksel)
        public void KoyKamera() => KameraKoy();
        void KameraKoy() { var b = Tuval; Kam.fieldOfView = 2 * Mathf.Atan(b.y * .5f / PX / Uzak) * Mathf.Rad2Deg; Kam.nearClipPlane = Uzak - 14; Kam.farClipPlane = Uzak + 16; kamT.SetPositionAndRotation(KamYer + new Vector3(0, 0, koyZ) + sarsinti, Quaternion.Euler(60, 0, 0)); }
        void KoyGoster()
        {
            if (koyK == null) { koyK = VZModel.Bos("KoyBahce", transform); koyCim = VZModel.Malzeme("VZCimen"); koyYer = VZModel.Koy(koyK, "Cimen", VZModel.Orgu("duzlem_y"), koyCim, false); koyCanli = VZModel.Bos("Canli", koyK); for (int i = 0; i < 5; i++) { var d = new Dilim(); d.r = VZModel.Koy(koyK, "Dilim" + i, d.y.Orgu, VZModel.NesneCift); dilim.Add(d); } }
            koyK.gameObject.SetActive(true); Isik(EvT, false); GunesYon(new Vector3(-.48f, .78f, -.16f)); Kam.backgroundColor = VZRenk.H(EvT.c2); koyCim.SetColor("uRenk1", VZRenk.H(EvT.c1)); koyCim.SetColor("uRenk2", VZRenk.H(EvT.c2)); koyCim.SetColor("uRenk3", VZRenk.H(EvT.c3)); koyYer.transform.localScale = new Vector3(80, 1, 110); koyYer.transform.localPosition = new Vector3(0, 0, -16);
            string iz = string.Join("", VZSave.ev) + Surum + "|" + koySat; if (iz != koyIz) { koyIz = iz; KoyBahceKur(); } KameraKoy();
        }
        int DilimNo(float z) => Mathf.Clamp(Mathf.FloorToInt(-z / 8.4f + .35f), 0, dilim.Count - 1);
        VZYigin D(float z) => dilim[DilimNo(z)].y;
        void KoyBahceKur()
        {
            foreach (var d in dilim) d.y.Temizle(); foreach (var k in koyKoylu) if (k != null) Destroy(k.gameObject); koyKoylu.Clear(); koyBaca.Clear(); rs = new System.Random(12); koySurum = Surum; float yar = Tuval.x / 2 + 60; float son = -(7 * koySat + koySat * .5f); var arsa = new List<Vector2>();
            for (int b = 0; b < 15; b++) KoyEvi(b); for (int b = 0; b < 15; b++) arsa.Add(KoyYer(b, koySat));
            // evleri baglayan tas yol
            for (int b = 0; b < 14; b++) { Vector2 a = arsa[b] + new Vector2(0, -92), c = arsa[b + 1] + new Vector2(0, -92); for (int j = 1; j < 8; j++) { float t = j / 8f; var q = Vector2.Lerp(a, c, t) + new Vector2(Mathf.Sin(t * Mathf.PI) * (b % 2 == 0 ? 36 : -36), 0); var p = KoyDunya(q); D(p.z).Ekle("basamak", VZModel.Dik(p, R(0, 360), Vector3.one * R(.46f, .58f), 0)); } }
            bool Bos(Vector2 q, float r) { foreach (var a in arsa) if (Mathf.Abs(q.x - a.x) < 170 + r && q.y > a.y - 190 - r && q.y < a.y + 200 + r) return false; for (int b = 0; b < 14; b++) { Vector2 a = arsa[b] + new Vector2(0, -92), c = arsa[b + 1] + new Vector2(0, -92); float t = Mathf.Clamp01(Vector2.Dot(q - a, c - a) / (c - a).sqrMagnitude); if ((q - Vector2.Lerp(a, c, t)).magnitude < 74 + r) return false; } return true; }
            string[] ag = { "agac_yesil", "agac_kiraz", "agac_ihlamur", "agac_selvi", "agac_portakal", "agac_akasya", "agac_palmiye", "agac_kestane" };
            for (int i = 0, k = 0; i < 300 && k < 26; i++) { var q = new Vector2(R(-yar, yar), R(son - 420, 420)); if (!Bos(q, -30) || q.y > 260 && Mathf.Abs(q.x) < 200) continue; k++; var p = KoyDunya(q); bool a = R(0, 1) < .5f; D(p.z).Ekle(a ? ag[(int)R(0, 7.99f)] : R(0, 1) < .5f ? "cali_yesil" : "cali_acik", VZModel.Dik(p, R(0, 360), Vector3.one * (a ? R(.80f, 1.0f) : R(.7f, .95f)), .30f)); arsa.Add(q + new Vector2(0, a ? 60 : 0)); }
            for (int yon = -1; yon <= 1; yon += 2) for (float y = 500; y > son - 500; y -= R(150, 230)) { var p = KoyDunya(new Vector2(yon * (yar - R(0, 34)), y)); D(p.z).Ekle(R(0, 1) < .4f ? ag[(int)R(0, 7.99f)] : "cali_koyu", VZModel.Dik(p, R(0, 360), Vector3.one * R(.8f, 1.05f), .30f)); }
            for (int i = 0; i < 260; i++) { var q = new Vector2(R(-yar, yar), R(son - 520, 560)); if (!Bos(q, -70)) continue; int b = Mathf.Clamp(Mathf.RoundToInt(-q.y / (koySat * .5f)), 0, 14); var p = KoyDunya(q); KoyCicek("k_" + VZLevels.Cicek[b], p, R(.15f, .23f)); }
            for (int i = 0; i < 380; i++) { var q = new Vector2(R(-yar, yar), R(son - 520, 560)); if (!Bos(q, -80)) continue; var p = KoyDunya(q); D(p.z).Ekle(i % 3 == 0 ? "ot2" : "ot", VZModel.Dik(p, R(0, 360), Vector3.one * R(.85f, 1.35f), .22f), null, -1); }
            foreach (var d in dilim) d.y.Yukle(); string[] kim = { "ari_postaci", "ari_bahcivan", "ari_balci", "ari_bebek", "ari_nine", "ari_kralice" }; for (int i = 0; i < 6; i++) { int b = Mathf.Min(14, i * 2 + i % 2); var p = KoyArsa(b) + new Vector3(b % 2 == 0 ? 1.7f : -1.7f, .9f, -.5f); var k = VZKoylu.Kur(koyCanli, kim[i], i == 3 ? .30f : .40f, p, 1 + i * .8f); k.Ari.Yatik = 33; int bb = b; k.Kapi = () => { var l = new List<int>(); for (int j = 0; j < 15; j++) if (VZSave.ev[j] > 0 && Mathf.Abs(j - bb) < 4) l.Add(j); if (l.Count == 0) return p; return KoyArsa(l[UnityEngine.Random.Range(0, l.Count)]) + new Vector3(0, .54f, -.78f); }; k.Gez = () => p + new Vector3(UnityEngine.Random.Range(-1.6f, 1.6f), UnityEngine.Random.Range(-.2f, .9f), UnityEngine.Random.Range(-2f, 2f)); koyKoylu.Add(k); }
        }
        void KoyCicek(string ad, Vector3 p, float s) { bool yonlu = ad == "k_menekse" || ad == "k_akasya" || ad == "k_kestane" || ad == "k_lavanta"; D(p.z).Ekle(ad, Matrix4x4.TRS(p + new Vector3(0, R(.08f, .22f), 0), Quaternion.Euler(R(-30, -8), 0, R(-10, 10)) * Quaternion.Euler(0, yonlu ? R(-14, 14) : R(0, 360), 0), Vector3.one * s), null, .9f); }
        void KoyEvi(int b)
        {
            var q = KoyYer(b, koySat); var p = KoyDunya(q); int kat = VZSave.ev[b]; string ad = kat > 0 ? "ev_" + b : "arsa"; float s = kat > 0 ? 1.12f : 1.02f; evMat[b] = VZModel.Dik(p, b % 2 == 0 ? -7 : 7, Vector3.one * s, .30f); evParca[b] = D(p.z).Ekle(ad, evMat[b]); string c = "k_" + VZLevels.Cicek[b]; if (kat > 0) { int n = kat > 1 ? 18 : 7; for (int i = 0; i < n; i++) { float a = Mathf.Lerp(-206, 26, i / (n - 1f)) * Mathf.Deg2Rad; KoyCicek(c, p + new Vector3(Mathf.Cos(a) * 1.42f, 0, Mathf.Sin(a) * 1.30f), R(.20f, .27f)); } if (kat > 1) for (int y = -1; y <= 1; y += 2) D(p.z).Ekle("fener", VZModel.Dik(p + new Vector3(y * 1.12f, 0, -1.02f), y < 0 ? 180 : 0, Vector3.one * .72f, .32f)); }
            if (b == 0 && kat > 0) koyBaca.Add(p + new Vector3(-.5f, 1.8f, .95f)); else if (b == 6 && kat > 0) koyBaca.Add(p + new Vector3(.5f, 2.0f, .95f));
        }
        // ev kuruldu / suslendi: bahce yeniden kurulur, yeni ev yerden ziplayarak buyur
        public void KoyKuruldu(int b) { koyIz = null; KoyGoster(); VZApp.I.StartCoroutine(Buyu(b)); }
        IEnumerator Buyu(int b)
        {
            var p = KoyArsa(b); var y = D(p.z); int pr = evParca[b]; var m = evMat[b]; VZEfekt.Tac(p + Vector3.up * .5f, 1.6f, 22, VZRenk.H("FFFFFF"), VZRenk.H("FFD75A"), VZRenk.H("FF9EC4")); for (int i = 0; i < 9; i++) VZEfekt.Duman(p + new Vector3(UnityEngine.Random.Range(-1f, 1f), .2f, UnityEngine.Random.Range(-1f, .4f)), 1.2f); foreach (var k in koyKoylu) if (k != null && (k.Yuva - p).magnitude < 7) k.Sevin(3f); Sars(.05f, .3f);
            if (!VZSave.reduceMotion) yield return VZAnim.Run(.62f, t => { if (Simdi != Bakis.Koy) return; float e = VZAnim.OutBack(t, 2.2f), x = Mathf.LerpUnclamped(1.25f, 1, e), h = Mathf.Max(.02f, e); y.Degis(pr, m * Matrix4x4.Scale(new Vector3(x * Mathf.Clamp01(t * 4), h, x * Mathf.Clamp01(t * 4)))); y.Yukle(); }); y.Degis(pr, m); y.Yukle(); VZEfekt.Pirilti(p + new Vector3(0, 1.6f, .3f), VZRenk.H("FFE27A"), 16, 1.4f);
        }
        public void KoyDokun(int b) { var p = KoyArsa(b); if (VZSave.ev[b] > 0) { VZEfekt.Tac(p + new Vector3(0, 1.4f, .4f), 1.1f, 6, VZRenk.H("FFFFFF"), VZRenk.H("FFD75A")); VZApp.I.StartCoroutine(Sek(b)); } foreach (var k in koyKoylu) if (k != null && (k.Yuva - p).magnitude < 3.4f) k.Sevin(1.4f); }
        IEnumerator Sek(int b) { var y = D(KoyArsa(b).z); int pr = evParca[b]; var m = evMat[b]; if (VZSave.reduceMotion) yield break; yield return VZAnim.Run(.42f, t => { if (Simdi != Bakis.Koy) return; float q = Mathf.Sin(t * Mathf.PI * 2.5f) * (1 - t) * .12f; y.Degis(pr, m * Matrix4x4.Scale(new Vector3(1 + q * .6f, 1 - q, 1 + q * .6f))); y.Yukle(); }); }
        void KoyAdim(float dt) { if (koySurum != Surum) { koyIz = null; KoyGoster(); } KameraKoy(); if (VZSave.reduceMotion) return; koyDuman -= dt; if (koyDuman <= 0) { koyDuman = .55f; foreach (var p in koyBaca) if (Mathf.Abs(p.z - koyZ) < 14) VZEfekt.Duman(p, .9f); } }
    }
}
