// Bolum araci: dotnet out/levels.dll sec <ham.json> <bolumler.bytes> <rapor.txt> [deneme]   : sepet sirasi + zorluk ayari + dogrulama
//              dotnet out/levels.dll olc <bolumler.bytes> <oyun> <rapor.csv>                : insan botu kazanma orani
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text.Json; using System.Threading.Tasks; using MisafirGeliyor;
static class P
{
    sealed class Ham { public MGBolum b; public float[] gor; public List<(int a, float f)>[] gz; public float hedef; public int[] adet; }
    static Ham Coz(JsonElement j)
    {
        var y = j.GetProperty("y"); int n = y.GetArrayLength(); var b = new MGBolum { no = j.GetProperty("no").GetInt32(), zorluk = j.GetProperty("zorluk").GetInt32(), oda = j.GetProperty("oda").GetInt32(), palet = j.GetProperty("palet").GetInt32(), goz = j.GetProperty("goz").GetInt32(), acik = j.GetProperty("acik").GetInt32(), misafir = j.GetProperty("misafir").GetInt32(), poz = new float[n * 7], ust = new int[n][], tip = new byte[n], renk = new byte[n], ozel = new byte[n], bag = new short[n] };
        var h = new Ham { b = b, gor = new float[n], gz = new List<(int, float)>[n], hedef = j.GetProperty("hedef").GetSingle() }; int i = 0;
        foreach (var e in y.EnumerateArray()) { b.tip[i] = (byte)e.GetProperty("t").GetInt32(); b.renk[i] = (byte)e.GetProperty("r").GetInt32(); b.ozel[i] = (byte)e.GetProperty("o").GetInt32(); b.bag[i] = (short)e.GetProperty("b").GetInt32(); int k = 0; foreach (var q in e.GetProperty("p").EnumerateArray()) b.poz[i * 7 + k++] = q.GetSingle(); b.ust[i] = e.GetProperty("u").EnumerateArray().Select(q => q.GetInt32()).ToArray(); h.gor[i] = e.GetProperty("g").GetSingle(); h.gz[i] = e.GetProperty("z").EnumerateArray().Select(q => (q[0].GetInt32(), q[1].GetSingle())).ToList(); i++; }
        return h;
    }
    // her tipten kac tane varsa 3..6'lik sepetlere bol
    static List<(byte t, byte a)> Bol(MGBolum b, Random r, int enCok)
    {
        var say = new int[256]; for (int i = 0; i < b.N; i++) if (!MGBolum.Bedava(b.ozel[i])) say[b.tip[i]]++; var L = new List<(byte, byte)>();
        for (int t = 0; t < 256; t++) { int s = say[t]; while (s > 0) { int a; if (s <= enCok && (s < 6 || r.NextDouble() < .5)) a = s; else { a = 3 + r.Next(Math.Max(1, Math.Min(enCok, s - 3) - 2)); if (s - a < 3) a = s - 3; if (a > enCok) a = enCok; } L.Add(((byte)t, (byte)a)); s -= a; } }
        return L;
    }
    // sepet sirasi: h=0 ustte duranlar once (kolay), h=1 altta kalanlar once (zor)
    static void Sirala(MGBolum b, List<(byte t, byte a)> L, double h, Random r)
    {
        var der = new double[b.N]; double Derin(int i) { if (der[i] > 0) return der[i]; double m = 0; foreach (int u in b.ust[i]) m = Math.Max(m, Derin(u)); return der[i] = m + 1; } for (int i = 0; i < b.N; i++) Derin(i);
        var tip = new Dictionary<int, List<double>>(); for (int i = 0; i < b.N; i++) if (!MGBolum.Bedava(b.ozel[i])) { if (!tip.TryGetValue(b.tip[i], out var l)) tip[b.tip[i]] = l = new List<double>(); l.Add(der[i]); } foreach (var l in tip.Values) l.Sort();
        var kul = new Dictionary<int, int>(); var anahtar = new List<(double k, (byte, byte) s)>(); foreach (var s in L.OrderBy(_ => r.Next())) { kul.TryGetValue(s.t, out int bas); double ort = 0; for (int i = 0; i < s.a; i++) ort += tip[s.t][bas + i]; ort /= s.a; kul[s.t] = bas + s.a; anahtar.Add((ort * (1 - 2 * h) + r.NextDouble() * 1.6 + bas * .06, s)); }
        var son = anahtar.OrderBy(x => x.k).Select(x => x.s).ToList(); b.sTip = son.Select(x => x.Item1).ToArray(); b.sAdet = son.Select(x => x.Item2).ToArray();
    }
    // ---- insan botu: gorebildigini yapar, arada kacirir; takilinca aradigi esyanin ustunu acar ----
    static bool Oyna(Ham h, Random r, double dikkat)
    {
        var d = new MGDurum(h.b); int n = h.b.N; var gor = new float[n];
        while (!d.kazandi && !d.kaybetti)
        {
            for (int i = 0; i < n; i++) { if (d.gitti[i]) { gor[i] = 0; continue; } float g = 1; foreach (var (a, f) in h.gz[i]) if (!d.gitti[a]) g -= f; gor[i] = Math.Max(g, 0); }
            int en = -1; double ep = 0; for (int i = 0; i < n; i++) if (d.Konabilir(i) && d.Uyar(i) && gor[i] > .08 && r.NextDouble() < dikkat) { double p = gor[i] + r.NextDouble() * .5 + (d.BedavaMi(i) ? .1 : 0); if (p > ep) { ep = p; en = i; } }
            if (en < 0)
            {   // kaz: gorunen ve aranan bir esyanin ustundekilerden baslayarak
                double em = 1e9; int bos = d.Goz - d.DolapDolu; for (int i = 0; i < n; i++) if (!d.gitti[i] && !d.BedavaMi(i) && d.SepetBul(d.tip[i]) >= 0 && (gor[i] > .15 || r.NextDouble() < .10)) { var z = d.Zincir(i); double m = 0; foreach (int q in z) m += d.BedavaMi(q) ? .3 : 1; m += r.NextDouble() * 1.6 + (m > bos ? 4 : 0); if (m < em) { foreach (int q in z.OrderBy(_ => r.Next())) if (d.Konabilir(q)) { em = m; en = q; break; } if (z.Count == 0 && d.Konabilir(i)) { em = m; en = i; } } }
                if (en < 0) { var s = new List<int>(); for (int i = 0; i < n; i++) if (d.Konabilir(i)) s.Add(i); if (s.Count == 0) return false; en = s[r.Next(s.Count)]; }
            }
            if (!d.Dokun(en, null)) return false;
        }
        return d.kazandi;
    }
    static double Oran(Ham h, int kez, int tohum, double dikkat = .82) { int k = 0; for (int i = 0; i < kez; i++) if (Oyna(h, new Random(tohum + i * 7919), dikkat)) k++; return k / (double)kez; }
    // ---- cozucu: isin aramasi (hemen sepete gidenler hep alinir; dallanma yalniz kazilacak hedefte) ----
    static void Kapa(MGDurum d) { bool v = true; while (v && !d.kazandi && !d.kaybetti) { v = false; for (int i = 0; i < d.gitti.Length; i++) if (d.Konabilir(i) && d.Uyar(i) && d.Dokun(i, null)) { v = true; if (d.kazandi || d.kaybetti) return; } } }
    static bool Cozulur(MGBolum b, int isin = 40)
    {
        var L = new List<MGDurum>(); var d0 = new MGDurum(b); Kapa(d0); L.Add(d0);
        for (int adim = 0; adim < 200 && L.Count > 0; adim++)
        {
            foreach (var d in L) if (d.kazandi) return true; var Y = new List<MGDurum>();
            foreach (var d in L)
            {
                var aday = new List<(double m, int i)>(); int bos = d.Goz - d.DolapDolu; for (int i = 0; i < b.N; i++) if (!d.gitti[i] && !d.BedavaMi(i) && d.SepetBul(d.tip[i]) >= 0) { var z = d.Zincir(i); double m = 0; foreach (int q in z) m += d.BedavaMi(q) ? .1 : 1; if (m <= bos + 2) aday.Add((m, i)); }
                foreach (var (m, i) in aday.OrderBy(x => x.m).Take(7)) { var k = d.Kopya(); bool ok = true; while (!k.gitti[i] && ok && !k.kaybetti && !k.kazandi) { ok = false; if (k.Konabilir(i)) { ok = k.Dokun(i, null); break; } foreach (int q in k.Zincir(i)) if (k.Konabilir(q)) { ok = k.Dokun(q, null); break; } if (ok) Kapa(k); } if (k.kaybetti || !ok && !k.kazandi) continue; Kapa(k); if (!k.kaybetti) Y.Add(k); }
            }
            L = Y.GroupBy(k => { long z = 17; for (int i = 0; i < k.gitti.Length; i++) if (k.gitti[i]) z = z * 31 + i; return z; }).Select(g => g.First()).OrderByDescending(k => k.kazandi ? 1e6 : (k.gitti.Count(x => x) - k.DolapDolu * 2.2)).Take(isin).ToList();
        }
        return false;
    }
    static int Main(string[] a)
    {
        if (a[0] == "sec")
        {
            var H = new List<Ham>(); foreach (var j in JsonDocument.Parse(File.ReadAllText(a[1])).RootElement.EnumerateArray()) H.Add(Coz(j)); int den = a.Length > 4 ? int.Parse(a[4]) : 14; var sat = new string[H.Count]; bool kotu = false;
            Parallel.For(0, H.Count, new ParallelOptions { MaxDegreeOfParallelism = 2 }, x =>
            {
                var h = H[x]; var b = h.b; var r = new Random(b.no * 1000 + 7); byte[] et = null, ea = null; double ef = 9, eo = 0; int enCok = b.no <= 3 ? 3 : b.no <= 12 ? 4 : b.no <= 40 ? 5 : 6;
                double lo = 0, hi = 1; for (int k = 0; k < den; k++)
                {
                    double hh = k < 8 ? (lo + hi) / 2 : Math.Clamp((lo + hi) / 2 + (r.NextDouble() - .5) * .5, 0, 1); Sirala(b, Bol(b, r, enCok), hh, r); double o = Oran(h, 60, b.no * 13 + k); if (k < 8) { if (o > h.hedef) lo = hh; else hi = hh; if (hi - lo < .02) { lo = Math.Max(0, lo - .2); hi = Math.Min(1, hi + .2); } }
                    double f = Math.Abs(o - h.hedef); if (f < ef && Cozulur(b)) { ef = f; eo = o; et = b.sTip; ea = b.sAdet; if (f < .035 && k > 2) break; }
                }
                if (et == null) { for (int k = 0; k < 30 && et == null; k++) { Sirala(b, Bol(b, r, enCok), 0, r); if (Cozulur(b, 120)) { et = b.sTip; ea = b.sAdet; } } }
                if (et == null) { kotu = true; sat[x] = $"{b.no}\tCOZUMSUZ"; return; } b.sTip = et; b.sAdet = ea; double on = Oran(h, 200, 555); sat[x] = $"{b.no}\toda {b.oda}\tz{b.zorluk}\tN {b.N}\ttip {b.sTip.Distinct().Count()}\tsepet {b.S}\tgoz {b.goz}\thedef {h.hedef:0.00}\toran {on:0.00}\tserbest {Enumerable.Range(0, b.N).Count(i => b.ust[i].Length == 0)}";
            });
            File.WriteAllLines(a[3], sat); if (kotu) Console.WriteLine("DIKKAT: cozumsuz bolum var"); using (var f = File.Create(a[2])) using (var w = new BinaryWriter(f)) Dosya(w, H.Select(h => h.b).ToList());
            // gorunurluk (yalniz arac icin) yan dosyaya
            Console.WriteLine($"{H.Count} bolum, {new FileInfo(a[2]).Length / 1024} KB"); return kotu ? 1 : 0;
        }
        return 2;
    }
    static void Dosya(BinaryWriter w, List<MGBolum> L)
    {
        var P = L.Select(b => { var m = new MemoryStream(); var q = new BinaryWriter(m); b.Yaz(q); q.Flush(); return m.ToArray(); }).ToList(); w.Write((byte)'M'); w.Write((byte)'G'); w.Write((byte)'B'); w.Write((byte)'1'); w.Write(L.Count); int o = 8 + 4 * L.Count; foreach (var p in P) { w.Write(o); o += p.Length; } foreach (var p in P) w.Write(p);
        // geri oku ve karsilastir
        for (int i = 0; i < L.Count; i++) { var b = MGBolum.Oku(new BinaryReader(new MemoryStream(P[i])), L[i].no); if (b.N != L[i].N || !b.tip.SequenceEqual(L[i].tip) || !b.sTip.SequenceEqual(L[i].sTip) || Enumerable.Range(0, b.N).Any(k => !b.ust[k].SequenceEqual(L[i].ust[k]))) throw new Exception("yazim hatasi " + L[i].no); }
    }
}
