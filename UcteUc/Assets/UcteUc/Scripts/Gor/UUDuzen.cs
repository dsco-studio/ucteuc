using UnityEngine;

namespace UcteUc
{
    // 2.0: bolum ekraninin dikey paylasimi. Arayuz (piksel, 1080 genis tuval) ve dunya (birim, ekran 20 birim yuksek) ayni sayilari buradan okur.
    // Ustten: HUD (tentenin ustunde) | tente etegi | sokak | sergi ortusu + karolar | yan tezgah | raf | alt tezgah (dort renkli blok, arayuzde cizilir).
    // Once karolar olabildigince buyuk olsun diye yer ayrilir; artan yer sokaga gider.
    public static class UUDuzen
    {
        public static float CH = 2340, CW = 1080, PX = 20f / 2340f, VW = 9.23f;
        public static float HudY = 84;                                   // HUD satirinin ortasi: ekranin ustunden piksel
        public static float EtekY, KaroUst, KaroAlt, OrtuUst, OrtuAlt, RafY, YanY, EsyaY, EsyaBoy, Slot = 1.2f;   // ekran birimi
        public static float TezgahUst = 365;                             // alt tezgahin ust kenari: ekranin altindan piksel
        public static float GucBoy = 206, GucAlt = 22;                   // guclendirici blogu: yuzunun boyu ve ekranin altina uzakligi (piksel)
        public static int Surum;
        static int imza;

        public static float GucX(int i, int n = 4) { float ara = Mathf.Min(CW * .2333f, 286f); return (i - (n - 1) * .5f) * ara; }      // piksel, ortadan
        public static float GucOrta => GucAlt + GucBoy * .60f;                                                                          // piksel, ekranin altindan: blok parcasinin ortasi

        // sutun, satir: karolarin en ve boy (karo birimi)
        public static void Hesapla(int cap, bool musteri, float sutun, float satir)
        {
            float oran = UUSutun.Oran; CH = oran > .6f ? 1920f : 1080f / Mathf.Max(.2f, oran); PX = 20f / CH; VW = 20f * oran; CW = VW / PX; float u = UUKenar.Ust * CH, a = UUKenar.Alt * CH;
            bool dar = u > 36, kisa = CH < 2050; HudY = u + (dar ? 66 : kisa ? 74 : 84); float etek = HudY + (dar || kisa ? 64 : 78); Slot = Mathf.Min(VW * .94f / (cap + .35f), kisa ? 1.30f : 1.5f); float sl = Slot / PX; GucBoy = Mathf.Min(kisa ? 172 : 206, CW * .191f); GucAlt = a * .55f + (kisa ? 12 : 20);
            TezgahUst = GucAlt + GucBoy * 1.13f + (kisa ? 58 : 66); float guc = TezgahUst, raf = sl * 1.46f, yan = sl * .92f, pay = 66; float gerek = VW * .905f / Mathf.Max(1, sutun) * satir / PX;
            // once karolar; sonra insanlarin boyu sigana dek sokak; artan yer sokaga ve rafin altindaki esyalara. Yer darsa karolar en cok %4 kuculup sokaga yer acar.
            float bos = CH - etek - pay - yan - raf - guc - gerek; bool genis = oran > .66f; float skA = genis ? (musteri ? 214 : 182) : musteri ? 158 : kisa ? 108 : 118, esA = kisa ? 6 : 10,   // tablette karolar zaten iri: insanlar tam gorunsun
                skO = musteri ? 236 : 204, skU = musteri ? 360 : 340, esU = 14, sk = skA, es = esA;
            float eksik = skO + esA - bos; if (eksik > 0) bos += Mathf.Min(gerek * .04f, eksik);
            if (bos > skA + esA) { float f = bos - skA - esA, once = Mathf.Min(f, skO - skA); sk += once; f -= once; sk = Mathf.Min(skU, sk + f); es = Mathf.Min(esU, esA + f * .45f); }
            EtekY = 10 - etek * PX; OrtuUst = 10 - (etek + sk) * PX; KaroUst = OrtuUst - pay * PX; RafY = -10 + (guc + es + raf * .5f) * PX; YanY = RafY + (raf * .5f + yan * .5f) * PX; KaroAlt = RafY + (raf * .5f + yan) * PX; OrtuAlt = RafY + raf * .40f * PX; EsyaY = -10 + (guc + es * .5f) * PX; EsyaBoy = es * PX;
            int im = (CH, CW, u, a, cap, musteri, sutun, satir).GetHashCode(); if (im != imza) { imza = im; Surum++; }
        }
    }
}
