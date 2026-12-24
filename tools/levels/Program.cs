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
        if (a.Length > 0 && a[0] == "sertlestir") { Sertlestir(a[1], a[2], a[3], int.Parse(a[4]), int.Parse(a[5])); return; }
        if (a.Length > 0 && a[0] == "onar") { Onar(a[1], a[2], a[3], a[4]); return; }
        if (a.Length > 0 && a[0] == "tohum") { Tohum(a[1]); return; }
        if (a.Length > 0 && a[0] == "olccihaz") { OlcCihaz(a[1], int.Parse(a[2])); return; }
        if (a.Length > 0 && a[0] == "olc") { Olc(a[1], int.Parse(a[2]), a[3], a.Length > 4 ? int.Parse(a[4]) : 1, a.Length > 5 ? int.Parse(a[5]) : 9999); return; }
        int count = a.Length > 0 ? int.Parse(a[0]) : 150; string outp = a.Length > 1 ? a[1] : "levels.json"; int first = a.Length > 3 ? int.Parse(a[3]) : 1;
        var sb = new StringBuilder("["); var rep = new StringBuilder("bolum karo tur katman acik hedef | dikkatli orta dikkatsiz | bant\n");
        int[] bands = new int[4];
        for (int n = first; n <= count; n++)
        {
            double want = Hedef(n); var best = Uret(n, want, out double bw, out string bestInfo); double[] bestW = null;
            if (best == null) throw new Exception("uretilemedi: " + n);
            bestW = new[] { Rate(best, 0.02, n, 200), bw, Rate(best, 0.18, n + 13, 200) }; best.number = n; best.band = Etiket(n, bw); bands[best.band]++;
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
    // ---- olcum: hazir bolumler. dotnet levels.dll olc <levels.json> <oyun sayisi> <cikti.csv> [ilk] [son]
    // Sutunlar: bolum, karo, tur, bant, dikkatli, orta, dikkatsiz (musterisiz), orta + musteri, dikkatli + musteri (3'e bolunen bolumlerde siparis yetisirse 8. goz)
    public static List<UULevel> Oku(string yol)
    {
        var l = new List<UULevel>(); using var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(yol));
        foreach (var e in d.RootElement.EnumerateArray())
        {
            var lv = new UULevel { number = e.GetProperty("n").GetInt32(), capacity = e.GetProperty("c").GetInt32(), band = e.GetProperty("b").GetInt32() };
            lv.tiles = e.GetProperty("t").EnumerateArray().Select(q => new UUTile(q[0].GetInt32(), q[1].GetInt32(), q[2].GetInt32(), q[3].GetInt32())).ToArray();
            if (e.TryGetProperty("o", out var o)) { var v = o.EnumerateArray().Select(q => q.GetInt32()).ToArray(); for (int i = 0; i + 2 < v.Length; i += 3) { lv.tiles[v[i]].ob = (byte)v[i + 1]; lv.tiles[v[i]].p = (short)v[i + 2]; } }
            l.Add(lv);
        }
        return l;
    }
    static void Olc(string yol, int N, string cikti, int ilk, int son)
    {
        var sb = new StringBuilder();
        foreach (var lv in Oku(yol))
        {
            if (lv.number < ilk || lv.number > son) continue; int n = lv.number;
            double d = Rate(lv, 0.02, n, N), o = Rate(lv, 0.08, n + 7, N), z = Rate(lv, 0.18, n + 13, N), m = Musteri.Var(n) ? Musteri.Rate(lv, 0.08, n + 21, N) : o, dm = Musteri.Var(n) ? Musteri.Rate(lv, 0.02, n + 22, N) : d;
            sb.Append($"{n},{lv.tiles.Length},{lv.tiles.Select(t => t.kind).Distinct().Count()},{lv.band},{d:0.0000},{o:0.0000},{z:0.0000},{m:0.0000},{dm:0.0000}\n".Replace("NaN", "0"));
        }
        File.WriteAllText(cikti, sb.ToString());
    }
    // Cihazda uretilen tezgahlar (UULevels.Usta ve UULevels.GetDaily ile ayni sayilar): tohumlari botla secer
    // dotnet levels.dll tohum <tohum.txt> [usta|gun]      -> 300 Usta tohumu (hedef: son bolumlerin dalgasi) + 400 gunluk tohum (hedef 0,50, musteri dahil)
    // dotnet levels.dll olccihaz <tohum.txt> <oyun>       -> secilen tohumlari baska oyunlarla yeniden olcer
    const int UstaTakim = 52, GunTakim = 36; const double GunHedef = 0.50;
    static int GunAnahtari(int i) { var t = new DateTime(2026, 12, 25).AddDays(i); return t.Year * 10000 + t.Month * 100 + t.Day; }
    static UULevel CihazUsta(int i, int tohum) { var lv = UUGen.Cihaz(tohum, UstaTakim + i % 3, 0.95); if (lv != null) lv.number = 501 + i; return lv; }
    static double UstaOran(UULevel lv, int N, int ek) => Musteri.Var(lv.number) ? Musteri.Rate(lv, 0.08, lv.number + ek, N) : Rate(lv, 0.08, lv.number + ek, N);
    static void Tohum(string cikti)
    {
        var u = new int[300]; var g = new int[400]; int bitti = 0; var kilit = new object(); var sec = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 2 };
        int Ara(double want, int taban, Func<int, UULevel> kur, Func<UULevel, int, int, double> oran)
        {
            double en = 9; int sonuc = 0;
            for (int k = 0; k < 900 && en > 0.035; k++)
            {
                var lv = kur(taban + k); if (lv == null) continue; double q = oran(lv, 40, 3); if (Math.Abs(q - want) > Math.Min(0.14, en + 0.08)) continue;
                q = oran(lv, 300, 5); if (q < 0.045) continue; if (Math.Abs(q - want) < en) { en = Math.Abs(q - want); sonuc = taban + k; }
            }
            lock (kilit) { if (++bitti % 20 == 0) { Console.WriteLine(bitti + " tohum"); Console.Out.Flush(); } } return sonuc;
        }
        System.Threading.Tasks.Parallel.For(0, 400, sec, i => { int key = GunAnahtari(i); g[i] = Ara(GunHedef, 5000000 + i * 1000, t => UUGen.Cihaz(t, GunTakim, 0.8), (lv, N, ek) => Musteri.Rate(lv, 0.08, i + ek, N, out _, key)); });
        System.Threading.Tasks.Parallel.For(0, 300, sec, i => u[i] = Ara(Hedef(501 + i), 1000000 + i * 1000, t => CihazUsta(i, t), UstaOran));
        if (u.Contains(0) || g.Contains(0)) Console.WriteLine("BOS TOHUM VAR"); File.WriteAllText(cikti, string.Join(" ", u) + "\n" + string.Join(" ", g) + "\n"); Console.WriteLine("bitti");
    }
    static void OlcCihaz(string yol, int N)
    {
        var sat = File.ReadAllLines(yol); var u = sat[0].Split(' ').Select(int.Parse).ToArray(); var g = sat[1].Split(' ').Select(int.Parse).ToArray(); var a = new double[u.Length]; var b = new double[g.Length];
        System.Threading.Tasks.Parallel.For(0, u.Length, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 2 }, i => a[i] = UstaOran(CihazUsta(i, u[i]), N, 41));
        System.Threading.Tasks.Parallel.For(0, g.Length, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 2 }, i => b[i] = Musteri.Rate(UUGen.Cihaz(g[i], GunTakim, 0.8), 0.08, i + 41, N, out _, GunAnahtari(i)));
        Console.WriteLine($"Usta 501-800: ort {a.Average():0.000}, en zor {a.Min():0.00}, en kolay {a.Max():0.00} | gunun bulmacasi 400 gun: ort {b.Average():0.000}, en zor {b.Min():0.00}, en kolay {b.Max():0.00}");
    }
    // Orta oyuncunun (bot, dikkatsizlik 0,08) hedef kazanma orani.
    // 21 Ara 2026 (kullanici): "oyun cok kolay, 5-10 kat zor olmali; ilk 10 bolum 2 dk surdu". 23 Ara: ilk 5 bolum yumusatildi.
    // 24 Ara 2026 (kullanici): "cok kolay olmasin": 150'den sonra egri yavas yavas sertlesir; musterili bolumlerde oran 8. goz kazanilmis sayilarak olculur
    static double Hedef(int n)
    {
        int ph = (n - 1) % 6; bool hardDay = n % 10 == 0, late = n > 60, uc = n > 150, son = n > 300;     // dalga: 3 normal, 2 zor, 1 normal; her 10. bolum cok zor
        return n == 1 ? 1.0 : n == 2 ? 0.98 : n == 3 ? 0.96 : n == 4 ? 0.92 : n == 5 ? 0.86 : n == 6 ? 0.70 : n <= 9 ? 0.60
             : hardDay ? (son ? 0.08 : uc ? 0.09 : late ? 0.10 : 0.15) : (ph == 3 || ph == 4) ? (son ? 0.17 : uc ? 0.19 : late ? 0.22 : 0.30) : (son ? 0.32 : uc ? 0.36 : late ? 0.40 : 0.50);
    }
    // Oyunda gorunen etiket (0 kolay, 1 orta, 2 ZOR, 3 COK ZOR). 24 Ara 2026: dalganin yerine gore verilir; boylece "zor" yazan bolum komsularindan gercekten zordur
    static int Etiket(int n, double oran) => n < 10 ? (oran >= 0.60 ? 0 : 1) : n % 10 == 0 ? 3 : (n - 1) % 6 == 3 || (n - 1) % 6 == 4 ? 2 : 1;
    static bool titiz;   // onarma kipi: 800 oyunla olcer; hedefe -0,03/+0,025 yakin ve dikkatli oyuncunun da gecebildigi tezgahi arar
    static UULevel Uret(int n, double want, out double bw, out string bestInfo)
    {
        bool hardDay = n % 10 == 0, mus = Musteri.Var(n); double prog = Math.Min(1.0, (n - 1) / 140.0); bool cz = n > 90 && hardDay;
        int kilit = n == 16 ? 1 : n > 16 && n % 4 == 0 ? 1 + (n > 120 ? 1 : 0) + (n > 300 ? 1 : 0) : cz ? 1 : 0;                  // 16 kilit, 22 altin karo, 41 vitrin, 61 ip
        int vitrin = n == 41 ? 1 : n > 41 && n % 4 == 2 ? 1 + (n > 160 ? 1 : 0) + (n > 340 ? 1 : 0) : cz && n % 20 == 0 ? 1 : 0;
        int ip = n == 61 ? 1 : n > 61 && n % 4 == 1 ? 1 + (n > 200 ? 1 : 0) + (n > 400 ? 1 : 0) : cz && n % 20 == 10 ? 1 : 0;
        bool altin = n == 22 || n > 22 && n % 3 == 1;
        UULevel best = null; double bestErr = 9; bw = 0; bestInfo = "";
        double Olc(UULevel lv, int N) => mus ? Musteri.Rate(lv, 0.08, n + 7, N) : Rate(lv, 0.08, n + 7, N);
        double prog0 = prog;
        for (int attempt = 0, tur = 0; attempt < (titiz ? 3000 : 220) && bestErr > 0.03 || best == null && tur < 3; attempt++)
        {
            if (attempt == (titiz ? 3000 : 220)) { attempt = 0; if (++tur == 3) break; prog = Math.Min(1, prog0 + 0.35 * tur); }     // musterili "cok zor" bolumler (30, 60...): tezgah buyutulur
            var rng = new Random(n * 1000 + attempt + (mus || n > 150 ? 500000 : 0) + tur * 100000 + (titiz ? 7000000 : 0)); if (titiz) prog = Math.Min(1, prog0 + (mus && n < 150 ? 0.35 : 0.1) * rng.NextDouble());
            double taban = mus ? want * 0.55 : want;                        // musteri 8. gozu verir: ayni orana varmak icin tezgah daha zor kurulur
            double hard = Math.Max(0, Math.Min(1, (1 - taban) * 1.6 + (attempt % 12) * 0.06 - 0.2));
            int layers = n == 1 ? 1 : n == 2 ? 2 : n <= 5 ? 3 : Math.Min(5, 3 + (int)Math.Round(prog * 1.5 + hard * 1.0));
            int groups = n == 1 ? 5 : n == 2 ? 8 : n == 3 ? 10 : n == 4 ? 11 : n == 5 ? 13 : n < 10 ? 14 + (n - 4) * 2 + rng.Next(2) : (int)Math.Round(24 + prog * 22 + hard * 6 + rng.Next(3));
            int kinds = n <= 2 ? 3 + n : Math.Min(16, Math.Max(6, (int)Math.Round(groups * (0.40 + 0.30 * hard))));
            int maxOpen = n <= 2 ? 1 : hard < 0.25 ? 2 : 3;
            double spread = n <= 2 ? 0.15 : 0.25 + 0.6 * hard;
            int tiles = groups * 3, cols = 3;
            while (Cap(cols, layers) < tiles && cols < 7) cols++;
            if (Cap(cols, layers) < tiles) { layers++; if (Cap(cols, layers) < tiles) continue; }
            var lay = UUGen.Layout(tiles, layers, cols, rng); if (lay == null) continue;
            var lv = UUGen.Assign(lay, kinds, maxOpen, spread, rng); if (lv == null) continue; lv.number = n;
            if (kilit + ip + vitrin > 0 || altin) if (!UUGen.Obstacles(lv, kilit, ip, vitrin, altin, rng)) continue;
            double kaba = Olc(lv, 60); if (Math.Abs(kaba - want) > Math.Min(0.20 + 0.06 * tur, bestErr + 0.06)) continue;   // hizli eleme
            double orta = Olc(lv, 400), err = Math.Abs(orta - want);
            if (titiz)
            {
                if (orta > want + 0.04 || orta < want - 0.045) continue; orta = mus ? Musteri.Rate(lv, 0.08, n + 21, 800) : Rate(lv, 0.08, n + 31, 800); err = Math.Abs(orta - want); if (orta > want + 0.025 || orta < want - 0.03) continue;
                if ((mus ? Musteri.Rate(lv, 0.02, n + 22, 400) : Rate(lv, 0.02, n + 23, 400)) < Math.Max(0.08, want * 0.6)) continue;
            }
            if (Rate(lv, 0.02, n, 60) <= 0) continue;                       // dikkatli oyuncu (guclendiricisiz) de bitirebilmeli
            if (err < bestErr) { bestErr = err; best = lv; bw = orta; bestInfo = $"{tiles} {kinds} {layers} {maxOpen} k{kilit}i{ip}v{vitrin}{(mus ? "m" : "")}"; }
        }
        return best;
    }
    // dotnet levels.dll sertlestir <eski.json> <cikti.json> <rapor.txt> <ilk> <son>: musterili bolumler ile 150'den sonrasi yeniden uretilir, gerisi aynen kalir
    static void Sertlestir(string eski, string cikti, string rapor, int ilk, int son)
    {
        var sb = new StringBuilder(); var rep = new StringBuilder(); int yeni = 0;
        foreach (var e in Oku(eski))
        {
            int n = e.number; if (n < ilk || n > son) continue; var lv = e; double want = Hedef(n), bw; string info; bool uret = Musteri.Var(n) || n > 150;
            if (uret) { lv = Uret(n, want, out bw, out info); if (lv == null) throw new Exception("uretilemedi " + n); yeni++;  }
            else { bw = Rate(lv, 0.08, n + 7, 400); info = $"{lv.tiles.Length} {lv.tiles.Select(t => t.kind).Distinct().Count()} {lv.tiles.Max(t => t.z) + 1} 3 aynen"; }
            lv.band = Etiket(n, bw);
            rep.Append($"{n,3} {info} {want:0.00} | {Rate(lv, 0.02, n, 400):0.00} {bw:0.00} {Rate(lv, 0.18, n + 13, 400):0.00} | {lv.band}\n");
            sb.Append(Satir(lv)); File.WriteAllText(cikti, sb.ToString()); File.WriteAllText(rapor, rep.ToString());
        }
        Console.WriteLine($"{ilk}-{son}: {yeni} bolum yeniden uretildi");
    }
    // dotnet levels.dll onar <eski.json> <cikti.json> <rapor.txt> <bolum,bolum,...>: yalniz sayilan bolumleri titiz kipte yeniden uretir; dosyanin kalani aynen kalir
    static void Onar(string eski, string cikti, string rapor, string liste)
    {
        titiz = true; var say = liste.Split(',').Select(int.Parse).ToList(); var rep = new StringBuilder(); var sb = new StringBuilder();
        foreach (var e in Oku(eski))
        {
            int n = e.number; if (!say.Contains(n)) continue; double want = Hedef(n); var lv = Uret(n, want, out double bw, out string info); if (lv == null) { Console.WriteLine("uretilemedi " + n); continue; }
            lv.number = n; lv.band = Etiket(n, bw); rep.Append($"{n,3} {info} {want:0.00} | {Rate(lv, 0.02, n, 400):0.00} {bw:0.00} {Rate(lv, 0.18, n + 13, 400):0.00} | {lv.band}\n"); sb.Append(Satir(lv)); File.WriteAllText(cikti, sb.ToString()); File.WriteAllText(rapor, rep.ToString());
        }
    }
    static string Satir(UULevel b)
    {
        var sb = new StringBuilder("{\"n\":").Append(b.number).Append(",\"c\":").Append(b.capacity).Append(",\"b\":").Append(b.band).Append(",\"t\":[").Append(string.Join(",", b.tiles.Select(t => $"[{t.x},{t.y},{t.z},{t.kind}]"))).Append("]");
        var ob = new List<string>(); for (int i = 0; i < b.tiles.Length; i++) if (b.tiles[i].ob != 0) ob.Add(i + "," + b.tiles[i].ob + "," + b.tiles[i].p); if (ob.Count > 0) sb.Append(",\"o\":[").Append(string.Join(",", ob)).Append("]"); return sb.Append("}\n").ToString();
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

// Oyundaki musterinin (Game/UUMusteri.cs) Unity'siz esi: istek yetisirse raf 8 goz olur. Bot istenen turu one alir.
static class Musteri
{
    public static bool Var(int n) => n >= 12 && n % 3 == 0;
    public static bool Kur(int n, UULevel lv, out int kind, out int sabir, int gun = 0)      // gun: gunun bulmacasinda tarih (yyyyaagg)
    {
        kind = -1; sabir = 0; var rng = new Random((gun > 0 ? gun : n) * 91 + 5); int hedef = 1 + rng.Next(3);
        for (int deneme = 0; deneme < 6; deneme++)
        {
            var g = new UUGame(lv); int say = 0, hamle = 0, son = -1, sonH = 0;
            for (int k = 0; k < 60; k++)
            {
                int i = UUOyuncuBot.Choose(g, rng, 0); if (i < 0) break; var r = g.Pick(i, out var m); hamle++;
                if (m != null || g.pairMatched != null) { say++; son = g.tiles[(m ?? g.pairMatched)[0]].kind; sonH = hamle; if (say >= hedef) break; }
                if (r == UUPick.Lost || r == UUPick.Won || r == UUPick.Blocked) break;
            }
            if (son >= 0) { kind = son; sabir = sonH + (n < 60 || gun > 0 ? 7 : 5); return true; }
        }
        return false;
    }
    public static double Rate(UULevel lv, double careless, int seed, int N) => Rate(lv, careless, seed, N, out _);
    public static double Rate(UULevel lv, double careless, int seed, int N, out double yetisti, int gun = 0)
    {
        var rng = new Random(seed * 77 + 1); int win = 0, y = 0; bool var_ = Kur(lv.number, lv, out int mk, out int sab, gun);
        for (int q = 0; q < N; q++)
        {
            var g = new UUGame(lv); int s = var_ ? sab : -1; bool memnun = false;
            for (int guard = 0; guard < 10000; guard++)
            {
                int i = Sec(g, rng, careless, var_ && !memnun && s > 0 ? mk : -1); if (i < 0) { if (g.Won) win++; break; }
                var r = g.Pick(i, out var m); if (!memnun) s--;
                if (!memnun && var_ && s >= 0 && (m != null && g.tiles[m[0]].kind == mk || g.pairMatched != null && g.tiles[g.pairMatched[0]].kind == mk)) { memnun = true; y++; g.SetCapacity(8); }
                if (r == UUPick.Won) { win++; break; }
                if (r == UUPick.Lost && g.lost || r == UUPick.Blocked) break;
            }
        }
        yetisti = y / (double)N; return win / (double)N;
    }
    static int Sec(UUGame g, Random rng, double careless, int istek)
    {
        if (istek < 0 || rng.NextDouble() < careless) return UUOyuncuBot.Choose(g, rng, istek < 0 ? careless : 1);
        int sh = g.CountInShelf(istek), best = -1; for (int i = 0; i < g.tiles.Length; i++) if (g.tiles[i].kind == istek && g.IsFree(i)) { best = i; if (g.capacity - g.shelf.Count > 1 || sh == 2) return i; }
        return UUOyuncuBot.Choose(g, rng, 0);
    }
}
