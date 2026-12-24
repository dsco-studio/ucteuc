using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Vizir
{
    // Ekranlar arasi gecis: petek gozleri kenardan ortaya kapanir, yeni ekran kurulur, ortadan disa acilir. Sahne kurulurken takilma gorunmez.
    [RequireComponent(typeof(CanvasRenderer))]
    public class VZGecis : MaskableGraphic
    {
        static VZGecis I; float ac; bool kapaniyor, mesgul; const float R0 = 104;
        public static void Kur(RectTransform ust) { var r = VZUI.Doldur(VZUI.Kutu(ust, "Gecis", Vector2.zero, Vector2.zero)); r.gameObject.AddComponent<CanvasRenderer>(); I = r.gameObject.AddComponent<VZGecis>(); I.raycastTarget = false; I.enabled = false; }
        static bool Aninda => I == null || VZSave.reduceMotion || VZDebugTour.Wanted || VZDebugTour.BotWanted;
        public static void Yap(Action a) { if (Aninda) { a(); return; } if (I.mesgul) return; I.StartCoroutine(I.Gec(a)); }
        IEnumerator Gec(Action a)
        {
            mesgul = true; enabled = true; raycastTarget = true; kapaniyor = true; VZAudio.Play("sfx_ucus", .35f, .05f, .9f); yield return VZAnim.Run(.30f, t => { ac = t; SetVerticesDirty(); }); ac = 1; SetVerticesDirty(); yield return null;
            try { a(); } catch (Exception e) { Debug.LogException(e); } yield return null; yield return null; kapaniyor = false; raycastTarget = false; mesgul = false; yield return VZAnim.Run(.36f, t => { ac = 1 - t; SetVerticesDirty(); }); ac = 0; enabled = false;
        }
        static readonly Color32[] ton = { VZRenk.H("F7B53A"), VZRenk.H("F2A628"), VZRenk.H("FFC860"), VZRenk.H("EFA01E") }; static readonly Color32 kenar = VZRenk.H("B4660A");
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); if (ac <= 0) return; var r = rectTransform.rect; float w = R0 * 1.7320508f, h = R0 * 1.5f; int nx = Mathf.CeilToInt(r.width / w / 2) + 1, ny = Mathf.CeilToInt(r.height / h / 2) + 1; float dm = Mathf.Sqrt(r.width * r.width + r.height * r.height) / 2;
            for (int y = -ny; y <= ny; y++) for (int x = -nx; x <= nx; x++)
            {
                var c = r.center + new Vector2((x + ((y & 1) != 0 ? .5f : 0)) * w, y * h); float u = Mathf.Clamp01((c - r.center).magnitude / dm), g = kapaniyor ? (1 - u) : u; float s = kapaniyor ? VZAnim.OutCubic(Mathf.Clamp01((ac * 1.55f - g * .55f))) : 1 - VZAnim.InCubic(Mathf.Clamp01(((1 - ac) * 1.55f - g * .55f))); if (s <= 0) continue; s *= 1.035f; int o = vh.currentVertCount; var k = ton[((x * 7 + y * 13) % 4 + 4) % 4];
                for (int j = 0; j < 6; j++) { float a = Mathf.PI / 6 + j * Mathf.PI / 3; var e = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * R0 * s; vh.AddVert(c + e, kenar, Vector2.zero); vh.AddVert(c + e * .93f, k, Vector2.zero); }
                for (int j = 0; j < 6; j++) { int p = o + 2 * j, q = o + 2 * ((j + 1) % 6); vh.AddTriangle(p, q, q + 1); vh.AddTriangle(p, q + 1, p + 1); } for (int j = 1; j < 5; j++) vh.AddTriangle(o + 1, o + 2 * j + 1, o + 2 * (j + 1) + 1);
            }
        }
    }
}
