using System;
using System.Collections.Generic;
using UnityEngine;

namespace PatiVapuru
{
    // Bolumler: Resources/Levels/bolumler.txt (tools/levels). Liste bitince son bolumler renk ve kiyi degistirilerek surer.
    public static class PVBolumler
    {
        static string[] sat; static string[] Sat => sat ?? (sat = Resources.Load<TextAsset>("Levels/bolumler").text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries));
        public static int Sayi => Sat.Length;
        // Gece Seferi: her gun bir bolum (gece.txt: 3 basamak x 30); numarasi GeceTaban + sira
        public const int GeceTaban = 100000, GeceBas = 12; static string[] gece; static string[] GeceSat => gece ?? (gece = Resources.Load<TextAsset>("Levels/gece").text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries));
        public static bool GeceMi(int n) => n >= GeceTaban; public static int GeceNo() { int b = PVSave.level < 60 ? 0 : PVSave.level < 160 ? 1 : 2; return GeceTaban + b * 30 + (PVSave.Bugun * 11 + 4) % 30; }
        public static Bolum Al(int n)
        {
            if (GeceMi(n)) return Bolum.Oku(GeceSat[(n - GeceTaban) % GeceSat.Length]);
            if (n <= Sat.Length) return Bolum.Oku(Sat[n - 1]); int bas = Sat.Length / 3, say = Sat.Length - bas; int k = n - Sat.Length - 1; int no = bas + (int)((k * 7919L + 31) % say); no = no - no % 10 + (n - 1) % 10; no = Mathf.Clamp(no, bas, Sat.Length - 1);
            var b = Bolum.Oku(Sat[no]); var r = new System.Random(n * 131 + 7); var renk = new int[9]; for (int i = 0; i < 9; i++) renk[i] = i; for (int i = 8; i > 0; i--) { int j = r.Next(i + 1); int x = renk[i]; renk[i] = renk[j]; renk[j] = x; }
            foreach (var i in b.iskele) for (int j = 0; j < i.kuyruk.Length; j++) i.kuyruk[j].renk = (byte)renk[i.kuyruk[j].renk]; foreach (var s in b.serit) foreach (var v in s) { v.renk = (byte)renk[v.renk]; if (v.cift) v.renk2 = (byte)renk[v.renk2]; } return b;
        }
        public static int Zorluk(int n) => GeceMi(n) ? Al(n).zorluk : n <= Sat.Length ? Sat[n - 1][0] - '0' : Al(n).zorluk;
        // ilk kez gorulen oge (tanitim karti): bolum -> oge anahtari
        public static readonly KeyValuePair<int, string>[] Oge = { new KeyValuePair<int, string>(10, "semsiye"), new KeyValuePair<int, string>(18, "ortu"), new KeyValuePair<int, string>(28, "turnike"), new KeyValuePair<int, string>(40, "halat"), new KeyValuePair<int, string>(55, "uyku"), new KeyValuePair<int, string>(75, "cift"), new KeyValuePair<int, string>(95, "sis"), new KeyValuePair<int, string>(130, "kardes") };
    }
}
