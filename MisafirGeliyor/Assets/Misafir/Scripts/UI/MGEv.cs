using UnityEngine;
using UnityEngine.UI;

namespace MisafirGeliyor
{
    // Ana sayfa (gecici: derli toplu oda ve Anne). Apartman sahnesi bunun yerine gelecek.
    public class MGEv : MonoBehaviour
    {
        Text altin; int ew, eh; RectTransform ust, alt; float Olcek => MGApp.I.Tuval.scaleFactor; MGMisafirG anne;
        public static MGEv Kur(Transform ust) { var rt = MGUI.Doldur(MGUI.Kutu(ust, "Ev", Vector2.zero, Vector2.zero)); var e = rt.gameObject.AddComponent<MGEv>(); e.Yap(); return e; }
        void Yap()
        {
            var kok = MGDunya.I.Temizle(); MGDunya.I.Isik(0); MGOda.Kur(kok, 0, (MGSave.level - 1) / 10 % 4); anne = MGMisafirG.Koy(kok, "anne", new Vector3(0, 0, -1.2f), 0); anne.transform.localScale = Vector3.one * 1.7f;
            ust = MGUI.Kutu(transform, "Ust", MGUI.Ust, Vector2.zero, Vector2.zero); alt = MGUI.Kutu(transform, "Alt", MGUI.Alt, Vector2.zero, Vector2.zero); var c = MGUI.Img(ust, "ui_hap_krem", new Vector2(-350, -92), new Vector2(330, 118), null, null, true); c.name = "Altin"; MGUI.Tikla(c.gameObject, () => MGPaneller.Dukkan()); altin = MGPaneller.Fiyat(c.transform, MGSave.altin, 44, new Vector2(0, 2), MGRenk.Lacivert, 280); MGUI.Yuv(ust, "krem", "s_ayar", 142, new Vector2(450, -92), MGPaneller.Ayarlar, null, .44f);
            var b = MGUI.Btn(alt, MGBolumler.Zorluk(MGSave.level) > 0 ? "kirmizi" : "yesil", "", 70, new Vector2(0, 250), new Vector2(660, 236), () => MGApp.I.Oyna(MGSave.level)); b.name = "Dugme:Oyna"; MGUI.Sigdir(MGUI.Txt(b, MGLoc.T("oyna"), 78, Color.white, new Vector2(0, 34), new Vector2(560, 96)), 40); MGUI.Sigdir(MGUI.Txt(b, MGLoc.F("bolum", MGSave.level), 40, new Color(1, 1, 1, .92f), new Vector2(0, -38), new Vector2(560, 56), false), 24); Kadraj();
        }
        void Kadraj() { ew = Screen.width; eh = Screen.height; float su = Screen.height - Screen.safeArea.yMax, sa = Screen.safeArea.yMin; MGDunya.I.OdaKadraj(su + 180 * Olcek, sa + 380 * Olcek); ust.anchoredPosition = new Vector2(0, -su / Olcek); alt.anchoredPosition = new Vector2(0, sa / Olcek); }
        public void Yenile() { altin.text = MGPaneller.Sayi(MGSave.altin); }
        float t; void Update() { if (Screen.width != ew || Screen.height != eh) Kadraj(); t -= MGTime.Dt; if (t < 0) { t = 2.6f; anne.Salla(7); } }
    }
}
