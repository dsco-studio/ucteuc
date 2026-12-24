using UnityEngine;

namespace UcteUc
{
    // 2.0: bolum ekraninin dikey paylasimi. Arayuz (piksel, 1080 genis tuval) ve dunya (birim, ekran 20 birim yuksek) ayni sayilari buradan okur.
    // Ustten: HUD (tentenin ustunde) | tente etegi | sokak | sergi ortusu + karolar | yan tezgah | raf | esyalar | guclendirici karolari.
    // Once karolar olabildigince buyuk olsun diye yer ayrilir; artan yer sokaga ve raf altindaki esyalara dagitilir.
    public static class UUDuzen
    {
        public static float CH = 2340, CW = 1080, PX = 20f / 2340f, VW = 9.23f;
        public static float HudY = 84;                                   // HUD satirinin ortasi: ekranin ustunden piksel
        public static float EtekY, KaroUst, KaroAlt, OrtuUst, OrtuAlt, RafY, YanY, EsyaY, EsyaBoy, Slot = 1.2f;   // ekran birimi
        public static float GucBoy = 176, GucAlt = 22;                   // guclendirici karosu: kenari ve ekranin altina uzakligi (piksel)
        public static int Surum;
        static int imza;

        public static float GucX(int i, int n = 4) { float ara = Mathf.Min(CW * .227f, 262f); return (i - (n - 1) * .5f) * ara; }      // piksel, ortadan
        public static float GucOrta => GucAlt + GucBoy * .62f;                                                                          // piksel, ekranin altindan: karonun ust yuzunun ortasi

        // sutun, satir: karolarin en ve boy (karo birimi)
        public static void Hesapla(int cap, bool musteri, float sutun, float satir)
        {
            float oran = UUSutun.Oran; CH = oran > .6f ? 1920f : 1080f / Mathf.Max(.2f, oran); PX = 20f / CH; VW = 20f * oran; CW = VW / PX; float u = UUKenar.Ust * CH, a = UUKenar.Alt * CH;
            HudY = u + (u > 36 ? 70 : 84); float etek = HudY + 78; Slot = Mathf.Min(VW * .94f / (cap + .35f), CH < 2050 ? 1.34f : 1.5f); float sl = Slot / PX; GucBoy = Mathf.Min(176, CW * .165f); GucAlt = a + 18;
            float guc = GucAlt + GucBoy * 1.13f, raf = sl * 1.46f, yan = sl * .92f, pay = 66; float gerek = VW * .905f / Mathf.Max(1, sutun) * satir / PX;
            float bos = CH - etek - pay - yan - raf - guc - gerek; float skA = musteri ? 158 : 118, esA = 50, skU = musteri ? 330 : 300, esU = 178, sk = skA, es = esA; if (bos > skA + esA) { float f = bos - skA - esA; sk = Mathf.Min(skU, skA + f * .60f); es = Mathf.Min(esU, esA + f * .40f); }
            EtekY = 10 - etek * PX; OrtuUst = 10 - (etek + sk) * PX; KaroUst = OrtuUst - pay * PX; RafY = -10 + (guc + es + raf * .5f) * PX; YanY = RafY + (raf * .5f + yan * .5f) * PX; KaroAlt = RafY + (raf * .5f + yan) * PX; OrtuAlt = RafY + raf * .40f * PX; EsyaY = -10 + (guc + es * .5f) * PX; EsyaBoy = es * PX;
            int im = (CH, CW, u, a, cap, musteri, sutun, satir).GetHashCode(); if (im != imza) { imza = im; Surum++; }
        }
    }
}
