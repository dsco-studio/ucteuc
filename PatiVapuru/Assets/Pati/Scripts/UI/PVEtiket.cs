using UnityEngine;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Sahnedeki bir noktaya bagli kucuk arayuz etiketi (kalan koltuk, turnike sayisi, +N, fiyat). Boy dunya birimi.
    public class PVEtiket : MonoBehaviour
    {
        public static float Ppu = 100; RectTransform rt; Text t; Image im; Transform hedef; Vector3 nokta; float boy, en, vurgu; string son; bool goster = true; CanvasGroup g; public Vector2 kayma;
        public static PVEtiket Yap(Transform ust, string gorsel, Color yazi, float boy, int punto, float en = 1)
        {
            var r = PVUI.Kutu(ust, "Etiket", Vector2.zero, Vector2.zero, new Vector2(100 * en, 100)); var e = r.gameObject.AddComponent<PVEtiket>(); e.rt = r; e.boy = boy; e.en = en; e.im = r.gameObject.AddComponent<Image>(); e.im.sprite = PVArt.Get(gorsel); e.im.raycastTarget = false; if (e.im.sprite != null && e.im.sprite.border.sqrMagnitude > 0) { e.im.type = Image.Type.Sliced; e.im.pixelsPerUnitMultiplier = .9f; }
            e.t = PVUI.Txt(r, "", 58, yazi, new Vector2(0, 2), new Vector2(100 * en, 100)); e.t.horizontalOverflow = HorizontalWrapMode.Overflow; e.g = PVUI.Grup(r.gameObject); e.g.blocksRaycasts = false; r.localScale = Vector3.zero; return e;
        }
        public Text Yazi => t; public Image Zemin => im;
        public void Yaz(string s) { if (son == s) return; bool ilk = son == null; son = s; t.text = s; if (!ilk) vurgu = 1; }
        public void Bagla(Transform h, Vector3 p) { hedef = h; nokta = p; }
        public void Goster(bool v) => goster = v;
        public void Tamam() { im.color = PVRenk.H("7EDB6A"); t.text = ""; var i = PVUI.Ikon(rt, "s_tik", 66, new Vector2(0, 2), Color.white); vurgu = 1.6f; }
        void LateUpdate()
        {
            float h = goster ? 1 : 0, dt = PVTime.Dt; g.alpha = Mathf.MoveTowards(g.alpha, h, dt * 7); vurgu = Mathf.MoveTowards(vurgu, 0, dt * 4.5f); var c = PVApp.I.Tuval; float sf = c.scaleFactor; if (sf <= 0) return;
            Vector3 p = PVDunya.I.Kam.WorldToScreenPoint(hedef != null ? hedef.TransformPoint(nokta) : nokta); rt.anchoredPosition = new Vector2(p.x, p.y) / sf + kayma; rt.localScale = Vector3.one * (boy * Ppu / sf / 100 * (1 + .28f * Mathf.Sin(Mathf.Clamp01(vurgu) * Mathf.PI)));
        }
    }
}
