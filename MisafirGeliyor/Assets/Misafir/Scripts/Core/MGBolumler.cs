using System.IO;
using UnityEngine;

namespace MisafirGeliyor
{
    // Bolumler: Resources/Levels/bolumler.bytes (tools/art3/uret.py + tools/levels). Liste bitince son bolumler renkleri ve sepet sirasi ayni kalarak yeniden dagitilir.
    public static class MGBolumler
    {
        static byte[] v; static byte[] V => v ?? (v = Resources.Load<TextAsset>("Levels/bolumler").bytes); public static int Sayi => System.BitConverter.ToInt32(V, 4);
        static int No(int n) { if (n <= Sayi) return n; int bas = Sayi / 2, say = Sayi - bas; int k = n - Sayi - 1; int no = bas + (int)((k * 37L + 11) % say); return Mathf.Clamp(no - no % 10 + (n - 1) % 10 + 1, bas, Sayi); }
        public static MGBolum Al(int n) { int no = No(n), o = System.BitConverter.ToInt32(V, 8 + (no - 1) * 4); using (var r = new BinaryReader(new MemoryStream(V, o, V.Length - o))) { var b = MGBolum.Oku(r, n); if (n > Sayi) { var c = new System.Random(n); int ek = c.Next(7); for (int i = 0; i < b.N; i++) b.renk[i] = (byte)((b.renk[i] + ek) % 12); b.palet = n % MGOda.Paletler.Length; } return b; } }
        public static int Zorluk(int n) => V[System.BitConverter.ToInt32(V, 8 + (No(n) - 1) * 4)];
        public static int Misafir(int n) { int o = System.BitConverter.ToInt32(V, 8 + (No(n) - 1) * 4), z = V[o]; return z == 1 ? 0 : z == 2 ? 1 : 1 + (V[o + 5] + n) % (MGMisafirG.Kisiler.Length - 1); }
    }
}
