using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UcteUc;

// Kullanim: dotnet out/levels.dll <son> <cikti.json> [rapor.txt] [ilk]   (parcalar birlestir.py ile birlesir)
// Her bolum: geriye dogru uretilir (cozum garantili), bot 3 oyuncu tipiyle 200'er kez oynar, zorluk bandi yazilir.
class P
{
    static void Main(string[] a)
    {
        if (a.Length > 0 && a[0] == "test") { Test(); return; }
        int count = a.Length > 0 ? int.Parse(a[0]) : 150; string outp = a.Length > 1 ? a[1] : "levels.json"; int first = a.Length > 3 ? int.Parse(a[3]) : 1;
        var sb = new StringBuilder("["); var rep = new StringBuilder("bolum karo tur katman acik hedef | dikkatli orta dikkatsiz | bant\n");
        int[] bands = new int[4];
        for (int n = first; n <= count; n++)
        {
            // dalga: 3 kolay, 2 zor, 1 kolay; her 10. bolum "zor bolum"
            int ph = (n - 1) % 6; bool hardDay = n % 10 == 0;
            // 21 Ara 2026 (kullanici): "oyun cok kolay, 5-10 kat zor olmali; ilk 10 bolum 2 dk surdu". Hedefler ve boyutlar buyutuldu:
            // 1 ogretici, 2-3 isinma, 4'ten itibaren kalabalik ve cok turlu tezgahlar; orta botun kazanma orani %50'nin altinda.
            bool late = n > 60;
            // 23 Ara 2026: ilk 5 bolum yumusatildi (asil zorluk 6. bolumde baslar); 16 kilit, 22 altin karo, 41 vitrin, 61 ip
            double want = n == 1 ? 1.0 : n == 2 ? 0.98 : n == 3 ? 0.96 : n == 4 ? 0.92 : n == 5 ? 0.86 : n == 6 ? 0.70 : n <= 9 ? 0.60
                        : hardDay ? (late ? 0.10 : 0.15) : (ph == 3 || ph == 4) ? (late ? 0.22 : 0.30) : (late ? 0.40 : 0.50);      // orta oyuncunun hedef kazanma orani
            double prog = Math.Min(1.0, (n - 1) / 140.0);
            bool cz = n > 90 && hardDay;
            int kilit = n == 16 ? 1 : n > 16 && n % 4 == 0 ? 1 + (n > 120 ? 1 : 0) + (n > 300 ? 1 : 0) : cz ? 1 : 0;
            int vitrin = n == 41 ? 1 : n > 41 && n % 4 == 2 ? 1 + (n > 160 ? 1 : 0) + (n > 340 ? 1 : 0) : cz && n % 20 == 0 ? 1 : 0;
            int ip = n == 61 ? 1 : n > 61 && n % 4 == 1 ? 1 + (n > 200 ? 1 : 0) + (n > 400 ? 1 : 0) : cz && n % 20 == 10 ? 1 : 0;
            bool altin = n == 22 || n > 22 && n % 3 == 1;
            UULevel best = null; double bestErr = 9, bw = 0; double[] bestW = null; string bestInfo = "";
            for (int attempt = 0; attempt < 160 && bestErr > 0.05; attempt++)
            {
                var rng = new Random(n * 1000 + attempt);
                double hard = Math.Max(0, Math.Min(1, (1 - want) * 1.6 + (attempt % 12) * 0.06 - 0.2));
                int layers = n == 1 ? 1 : n == 2 ? 2 : n <= 5 ? 3 : Math.Min(5, 3 + (int)Math.Round(prog * 1.5 + hard * 1.0));
                int groups = n == 1 ? 5 : n == 2 ? 8 : n == 3 ? 10 : n == 4 ? 11 : n == 5 ? 13 : n < 10 ? 14 + (n - 4) * 2 + rng.Next(2) : (int)Math.Round(24 + prog * 22 + hard * 6 + rng.Next(3));
                int kinds = n <= 2 ? 3 + n : Math.Min(16, Math.Max(6, (int)Math.Round(groups * (0.40 + 0.30 * hard))));
                int maxOpen = n <= 2 ? 1 : hard < 0.25 ? 2 : 3;
                double spread = n <= 2 ? 0.15 : 0.25 + 0.6 * hard;
                int tiles = groups * 3, cols = 3;
                while (Cap(cols, layers) < tiles && cols < 7) cols++;
                if (Cap(cols, layers) < tiles) { layers++; if (Cap(cols, layers) < tiles) continue; }
                var lay = UUGen.Layout(tiles, layers, cols, rng); if (lay == null) continue;
                var lv = UUGen.Assign(lay, kinds, maxOpen, spread, rng); if (lv == null) continue;
                if (kilit + ip + vitrin > 0 || altin) if (!UUGen.Obstacles(lv, kilit, ip, vitrin, altin, rng)) continue;
                double kaba = Rate(lv, 0.08, n + 7, 50); if (Math.Abs(kaba - want) > Math.Min(0.22, bestErr + 0.06)) continue;   // hizli eleme
                double orta = Rate(lv, 0.08, n + 7, 200), err = Math.Abs(orta - want);
                if (err < bestErr) { bestErr = err; best = lv; bw = orta; bestInfo = $"{tiles} {kinds} {layers} {maxOpen} k{kilit}i{ip}v{vitrin}"; }
            }
            if (best == null) throw new Exception("uretilemedi: " + n);
            bestW = new[] { Rate(best, 0.02, n, 200), bw, Rate(best, 0.18, n + 13, 200) }; best.number = n; best.band = bw >= 0.60 ? 0 : bw >= 0.40 ? 1 : bw >= 0.22 ? 2 : 3; bands[best.band]++;
            rep.Append($"{n,3} {bestInfo} {want:0.00} | {bestW[0]:0.00} {bestW[1]:0.00} {bestW[2]:0.00} | {best.band}\n");
            if (n > first) sb.Append(',');
            sb.Append("{\"n\":").Append(n).Append(",\"c\":").Append(best.capacity).Append(",\"b\":").Append(best.band).Append(",\"t\":[")
              .Append(string.Join(",", best.tiles.Select(t => $"[{t.x},{t.y},{t.z},{t.kind}]"))).Append("]");
            var ob = new List<string>(); for (int i = 0; i < best.tiles.Length; i++) if (best.tiles[i].ob != 0) ob.Add(i + "," + best.tiles[i].ob + "," + best.tiles[i].p); if (ob.Count > 0) sb.Append(",\"o\":[").Append(string.Join(",", ob)).Append("]"); sb.Append("}\n");
        }
        sb.Append("]"); File.WriteAllText(outp, sb.ToString());
        rep.Append($"bantlar: kolay {bands[0]}, orta {bands[1]}, zor {bands[2]}, cok zor {bands[3]}\n");
        if (a.Length > 2) File.WriteAllText(a[2], rep.ToString());
        Console.Write(rep.ToString().Split('\n').Reverse().Skip(1).First() + "\n");
        // karistirma sinamasi: her bolumde yari yolda karistir, sonra dikkatli bot cozmeye devam edebilmeli (cokme/bozulma olmamali)
        Console.WriteLine("tamam: " + count + " bolum -> " + outp);
    }
    // Oz sinama: karistir + geri al + yan tezgah + miknatis sonrasi oyun tutarli ve kazanilabilir kaliyor mu?
    static void Test()
    {
        int ok = 0, total = 0, shufWin = 0;
        for (int seed = 1; seed <= 300; seed++)
        {
            var rng = new Random(seed); int groups = 8 + seed % 14;
            var lay = UUGen.Layout(groups * 3, 4, 6, rng); var lv = UUGen.Assign(lay, 6 + seed % 8, 3, 0.6, rng);
            if (lv == null) continue; total++;
            var g = new UUGame(lv); bool bad = false;
            for (int step = 0; step < 400 && !g.Won && !g.lost; step++)
            {
                if (step == 6) { int before = g.aliveCount; UUGen.Shuffle(g, rng); if (g.aliveCount != before) bad = true; }
                if (step == 9) { int a0 = g.aliveCount, s0 = g.shelf.Count; int u = g.Undo(); if (u >= 0 && (g.aliveCount != a0 + 1 || g.shelf.Count != s0 - 1 || !g.IsFree(u))) bad = true; }
                if (step == 14 && g.shelf.Count >= 3) g.MoveToSide();
                if (step == 20) g.Magnet();
                int i = UUOyuncuBot.Choose(g, rng, 0);
                if (i == -1) break;
                if (i == -2) { if (g.PickSide(g.side[0], out _) == UUPick.Blocked) break; continue; }
                g.Pick(i, out _);
            }
            // sayim tutarliligi: kalan her turun (tahta + raf + yan tezgah) adedi 3'un kati olmali
            var cnt = new Dictionary<int, int>();
            for (int i = 0; i < g.tiles.Length; i++) if (g.alive[i]) { cnt.TryGetValue(g.tiles[i].kind, out int c); cnt[g.tiles[i].kind] = c + 1; }
            foreach (int s in g.shelf.Concat(g.side)) { cnt.TryGetValue(g.tiles[s].kind, out int c); cnt[g.tiles[s].kind] = c + 1; }
            if (cnt.Values.Any(v => v % 3 != 0)) bad = true;
            if (!bad) ok++; if (g.Won) shufWin++;
        }
        Console.WriteLine($"oz sinama: {ok}/{total} tutarli, {shufWin} kazanildi");
    }
    static int Cap(int cols, int layers) { int s = 0; for (int z = 0; z < layers; z++) s += Math.Max(0, cols - z) * Math.Max(0, cols + 1 - z); return s; }
    static double Rate(UULevel lv, double careless, int seed, int N)
    {
        var rng = new Random(seed * 77 + 1); int win = 0;
        for (int i = 0; i < N; i++) if (UUOyuncuBot.Play(lv, rng, careless)) win++;
        return win / (double)N;
    }
}
