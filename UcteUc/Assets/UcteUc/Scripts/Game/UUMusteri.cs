using UnityEngine;

namespace UcteUc
{
    // Bolumun musterisi: tezgahta belirli bir esyanin uclusunu ister, sabri biter ve gider. Yetistirirsen bahsis + bu bolumde 8. raf yuvasi.
    // 12. bolumden sonra her uc bolumde bir (ve gunun bulmacasinda). Istedigi esya, dikkatli botun ilk ucluleri arasindan secilir: yetistirmek hep mumkun.
    public sealed class UUMusteri
    {
        public const int IlkBolum = 12, Bahsis = 12;
        public int kind, sabir, sabirIlk, yuz; public bool cagrildi; public const int CagriHamle = 7; public enum Hal { Bekliyor, Memnun, Gitti } public Hal hal;

        public static bool Var(int n, bool gunluk) => gunluk || n >= IlkBolum && n % 3 == 0;
        public static UUMusteri Kur(int n, bool gunluk, UULevel lv)
        {
            if (!Var(n, gunluk)) return null; int tohum = gunluk ? UUSave.Today : n; var rng = new System.Random(tohum * 91 + 5); UUGame g = null; int hedef = 1 + rng.Next(3), say = 0, hamle = 0;
            for (int deneme = 0; deneme < 6; deneme++)
            {
                g = new UUGame(new UULevel { capacity = lv.capacity, tiles = (UUTile[])lv.tiles.Clone() }); say = hamle = 0; int son = -1, sonH = 0;
                for (int k = 0; k < 60; k++)
                {
                    int i = UUOyuncuBot.Choose(g, rng, 0); if (i < 0) break; var r = g.Pick(i, out var m); hamle++;
                    if (m != null || g.pairMatched != null) { say++; son = g.tiles[(m ?? g.pairMatched)[0]].kind; sonH = hamle; if (say >= hedef) break; }
                    if (r == UUPick.Lost || r == UUPick.Won || r == UUPick.Blocked) break;
                }
                if (son >= 0) { int sab = sonH + (n < 60 || gunluk ? 7 : 5); return new UUMusteri { kind = son, sabir = sab, sabirIlk = sab, yuz = (tohum / 3) % 6 }; }
            }
            return null;
        }
        public void Hamle() { if (hal == Hal.Memnun) return; sabir--; if (sabir <= 0) hal = Hal.Gitti; }   // son hamlede yetisen uclu sayilir (sabir 0)
        public void GeriCagir() { cagrildi = true; hal = Hal.Bekliyor; sabir = CagriHamle; }
        public bool Eslesti(int k) { if (hal == Hal.Memnun || k != kind || hal == Hal.Gitti && sabir < 0) return false; hal = Hal.Memnun; return true; }
    }
}
