using UnityEngine;

namespace UcteUc
{
    // Eski arayuz: pencereler buradan cagirir, is UUEfekt'te yapilir (2.0). Konumlar ekran duzlemindedir (birim: ekran 20 birim yuksek, orta 0,0).
    public class UUFx
    {
        public static UUFx I { get; private set; }
        public static void Create(Transform parent) { I = new UUFx(); }
        public void Sparkles(Vector3 pos, Color tint, int count = 10, float radius = 0.6f) { if (UUDunya.I != null) UUEfekt.Pirilti(UUDunya.I.EkranNoktasi(pos.x, pos.y), tint, count, radius); }
        public void Confetti(Vector3 center, float width, int count = 70) { if (UUDunya.I != null) UUEfekt.Konfeti(UUDunya.I.EkranNoktasi(center.x, center.y), width, count); }
    }
}
