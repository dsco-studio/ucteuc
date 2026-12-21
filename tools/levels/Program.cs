using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UcteUc;

// Kullanim: dotnet run -c Release -- <adet> <cikti.json> [rapor.txt]
// Her bolum: geriye dogru uretilir (cozum garantili), bot 3 oyuncu tipiyle 200'er kez oynar, zorluk bandi yazilir.
class P
{
    static void Main(string[] a)
    {
        if (a.Length > 0 && a[0] == "test") { Test(); return; }
        int count = a.Length > 0 ? int.Parse(a[0]) : 150; string outp = a.Length > 1 ? a[1] : "levels.json";
        var sb = new StringBuilder("["); var rep = new StringBuilder("bolum karo tur katman acik hedef | dikkatli orta dikkatsiz | bant\n");
        int[] bands = new int[4];
        for (int n = 1; n <= count; n++)
        {
            // dalga: 3 kolay, 2 zor, 1 kolay; her 10. bolum "zor bolum"
            int ph = (n - 1) % 6; bool hardDay = n % 10 == 0;
            double want = n <= 4 ? 1.0 : n < 10 ? 0.93 : hardDay ? (n < 30 ? 0.60 : 0.45) : (ph == 3 || ph == 4) ? (n < 20 ? 0.80 : 0.70) : 0.90;      // orta oyuncunun hedef kazanma orani
            double prog = Math.Min(1.0, (n - 1) / 140.0);
            UULevel best = null; double bestErr = 9, bw = 0; double[] bestW = null; string bestInfo = "";
            for (int attempt = 0; attempt < 60 && bestErr > 0.05; attempt++)
            {
                var rng = new Random(n * 1000 + attempt);
                double hard = Math.Max(0, Math.Min(1, (1 - want) * 1.6 + (attempt % 12) * 0.06 - 0.2));
                int layers = n <= 2 ? 1 : n <= 6 ? 2 : Math.Min(5, 2 + (int)Math.Round(prog * 2 + hard * 1.5));
                int groups = n <= 2 ? 4 + n : n < 10 ? 6 + n / 2 + rng.Next(2) : (int)Math.Round(9 + prog * 12 + hard * 6 + rng.Next(3));
                int kinds = n <= 2 ? 3 + n : Math.Min(16, Math.Max(5, (int)Math.Round(groups * (0.45 + 0.35 * hard))));
                int maxOpen = n <= 4 ? 1 : hard < 0.25 ? 2 : 3;
                double spread = n <= 4 ? 0.15 : 0.25 + 0.6 * hard;
                int tiles = groups * 3, cols = 3;
                while (Cap(cols, layers) < tiles && cols < 7) cols++;
                if (Cap(cols, layers) < tiles) { layers++; if (Cap(cols, layers) < tiles) continue; }
                var lay = UUGen.Layout(tiles, layers, cols, rng); if (lay == null) continue;
                var lv = UUGen.Assign(lay, kinds, maxOpen, spread, rng); if (lv == null) continue;
                var w = new[] { Rate(lv, 0.02, n), Rate(lv, 0.08, n + 7), Rate(lv, 0.18, n + 13) };
                double err = Math.Abs(w[1] - want);
                if (err < bestErr) { bestErr = err; best = lv; bestW = w; bw = w[1]; bestInfo = $"{tiles} {kinds} {layers} {maxOpen}"; }
            }
            if (best == null) throw new Exception("uretilemedi: " + n);
            best.number = n; best.band = bw >= 0.85 ? 0 : bw >= 0.65 ? 1 : bw >= 0.40 ? 2 : 3; bands[best.band]++;
            rep.Append($"{n,3} {bestInfo} {want:0.00} | {bestW[0]:0.00} {bestW[1]:0.00} {bestW[2]:0.00} | {best.band}\n");
            if (n > 1) sb.Append(',');
            sb.Append("{\"n\":").Append(n).Append(",\"c\":").Append(best.capacity).Append(",\"b\":").Append(best.band).Append(",\"t\":[")
              .Append(string.Join(",", best.tiles.Select(t => $"[{t.x},{t.y},{t.z},{t.kind}]"))).Append("]}\n");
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
    static double Rate(UULevel lv, double careless, int seed)
    {
        var rng = new Random(seed * 77 + 1); int win = 0; const int N = 200;
        for (int i = 0; i < N; i++) if (UUOyuncuBot.Play(lv, rng, careless)) win++;
        return win / (double)N;
    }
}
