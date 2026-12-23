using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    // Bolumler (Resources/Levels/<dil>.txt) ve sozlukler (Resources/Words/<dil>.txt kabul, <dil>_y.txt yaygin)
    public static class VZLevels
    {
        public const int BolgeBoy = 20;
        static readonly Dictionary<string, string[]> satir = new Dictionary<string, string[]>();
        static readonly Dictionary<string, VZSozluk> sozluk = new Dictionary<string, VZSozluk>();
        static string[] Satirlar { get { if (!satir.TryGetValue(VZSave.lang, out var s)) satir[VZSave.lang] = s = Resources.Load<TextAsset>("Levels/" + VZSave.lang).text.Trim().Split('\n'); return s; } }
        public static int Count => Satirlar.Length;
        // Gunun Mektubu: Resources/Levels/gun_<dil>.txt (120 gun, sonra basa sarar); bolum no = GunTaban + gun
        public const int GunTaban = 100000; public static int GunNo() => GunTaban + VZSave.Bugun;
        static readonly Dictionary<string, string[]> gun = new Dictionary<string, string[]>();
        static VZLevel Gun(int n) { if (!gun.TryGetValue(VZSave.lang, out var s)) gun[VZSave.lang] = s = Resources.Load<TextAsset>("Levels/gun_" + VZSave.lang).text.Trim().Split('\n'); var v = VZLevel.Oku(s[(n - GunTaban) % s.Length].Trim()); v.id = n; return v; }
        public static VZSozluk Kabul => Soz(VZSave.lang);
        public static VZSozluk Yaygin => Soz(VZSave.lang + "_y");
        static VZSozluk Soz(string ad) { if (!sozluk.TryGetValue(ad, out var d)) { sozluk[ad] = d = new VZSozluk(Resources.Load<TextAsset>("Words/" + ad).text.Split('\n')); } return d; }

        // 300'den sonrasi: ileri bolumlerin dikey aynasi, sinir = par (usta turu)
        public static VZLevel Get(int n)
        {
            if (n >= GunTaban) return Gun(n);
            var s = Satirlar;
            if (n <= s.Length) return VZLevel.Oku(s[n - 1].Trim());
            var v = VZLevel.Oku(s[s.Length - 180 + (n - s.Length - 1) % 180].Trim());
            v.id = n; bool ayna = ((n - s.Length - 1) / 180) % 2 == 0;
            if (ayna && v.h % 2 == 1) Aynala(v);
            v.limit = Mathf.Max(v.par, v.limit - 1);
            return v;
        }
        static void Aynala(VZLevel v)
        {
            int F(int i) => (v.h - 1 - i / v.w) * v.w + i % v.w;
            var h = new char[v.N]; var c = new VZCell[v.N]; var o = new VZOzel[v.N];
            for (int i = 0; i < v.N; i++) { h[F(i)] = v.harf[i]; c[F(i)] = v.cell[i]; o[F(i)] = v.ozel[i]; }
            v.harf = h; v.cell = c; v.ozel = o; v.start = F(v.start);
            foreach (var p in v.cozum) for (int i = 0; i < p.Length; i++) p[i] = F(p[i]);
        }

        public static readonly string[] Cicek = { "papatya", "lavanta", "ihlamur", "kekik", "aycicegi", "kestane", "akasya", "gelincik", "yonca", "peygamber", "kadife", "kiraz", "portakal", "menekse", "hibiskus" };
        static readonly int[] Zemin = { 1, 2, 4, 1, 3, 4, 2, 5, 1, 2, 3, 5, 4, 2, 5 };
        public static int Bolge(int n) => ((n - 1) / BolgeBoy) % Cicek.Length;
        public static int BolgeSayisi => Count / BolgeBoy;
        public static string CicekOf(int n) => "c_" + Cicek[Bolge(n)];
        public static string ZeminOf(int n) => "bg_" + Zemin[Bolge(n)];
        public static string BolgeAdi(int b) => VZLoc.T("bolge." + b % 25); public static string CicekAdi(int b) => "c_" + Cicek[b % Cicek.Length];
    }
}
