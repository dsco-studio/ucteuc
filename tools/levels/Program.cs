using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using System.Threading.Tasks; using PatiVapuru;
// Bolum uretici: levels.dll <son> <cikti.txt> <rapor.txt> [ilk] [tohum]
// Gece Seferi havuzu (gece.txt): 50-79, 140-169, 300-329 araliklari tohum 1 ile (30'ar bolum, uc basamak)
static class Program
{
    public class Ayar { public int P, C, T, L; public double hedef; public int zor; public HashSet<string> oge = new HashSet<string>(); public int[] kap; public double pay; }
    static readonly (string ad, int bas)[] OGE = { ("semsiye", 10), ("ortu", 18), ("turnike", 28), ("halat", 40), ("uyku", 55), ("cift", 75), ("sis", 95), ("kardes", 130) };
    static double Ara(int n, params double[] nk) { for (int i = 0; i + 3 < nk.Length; i += 2) if (n <= nk[i + 2]) { double t = (n - nk[i]) / (nk[i + 2] - nk[i]); return nk[i + 1] + (nk[i + 3] - nk[i + 1]) * Math.Clamp(t, 0, 1); } return nk[nk.Length - 1]; }
    static Ayar AyarOf(int n, Random r)
    {
        var a = new Ayar();
        a.P = n <= 2 ? 2 : n <= 9 ? 4 : n <= 24 ? (r.Next(3) == 0 ? 4 : 6) : n <= 60 ? (r.Next(3) == 0 ? 8 : 6) : n <= 130 ? (r.Next(3) == 0 ? 6 : 8) : (r.Next(3) == 0 ? 10 : 8);
        a.C = n <= 2 ? 2 : n <= 5 ? 3 : (int)Math.Round(Ara(n, 6, 4, 12, 4.3, 30, 5.2, 80, 6.2, 180, 7.2, 300, 8)); a.C = Math.Clamp(a.C + (n > 12 ? r.Next(3) - 1 : 0), 2, 9);
        a.T = (int)Ara(n, 1, 8, 2, 12, 3, 18, 6, 28, 10, 38, 20, 48, 40, 58, 80, 72, 150, 84, 300, 100); if (n > 12) a.T = (int)(a.T * (0.88 + r.NextDouble() * 0.26));
        a.L = n <= 2 ? 2 : n <= 14 ? 3 : n <= 50 ? 3 + r.Next(2) : 4 + (r.Next(3) == 0 ? 1 : 0);
        a.kap = n <= 5 ? new[] { 4 } : n <= 14 ? new[] { 4, 4, 6 } : n <= 50 ? new[] { 4, 6, 6 } : new[] { 4, 6, 6, 8 };
        a.hedef = n <= 3 ? 1 : n <= 5 ? 0.95 : Ara(n, 6, 0.85, 12, 0.66, 20, 0.56, 60, 0.36, 120, 0.26, 200, 0.21, 300, 0.17);
        if (n >= 14 && n % 10 == 9) { a.zor = 2; a.hedef *= 0.45; a.T = (int)(a.T * 1.12); } else if (n >= 14 && n % 5 == 4) { a.zor = 1; a.hedef *= 0.68; } else if (n > 14 && n % 10 == 0) a.hedef = Math.Min(0.8, a.hedef * 1.9);
        a.pay = n <= 5 ? 0.25 : 0.14;
        var acik = OGE.Where(o => n > o.bas).Select(o => o.ad).ToList(); var yeni = OGE.Where(o => o.bas == n || o.bas + 1 == n).Select(o => o.ad).FirstOrDefault();
        if (yeni != null) { a.oge.Add(yeni); a.zor = 0; a.hedef = Math.Max(a.hedef, OGE.Any(o => o.bas == n) ? 0.8 : 0.55); a.T = (int)(a.T * 0.8); }
        else if (acik.Count > 0) { int k = r.Next(100) < 22 ? 0 : r.Next(100) < 55 ? 1 : r.Next(100) < 75 ? 2 : 3; while (a.oge.Count < Math.Min(k, acik.Count)) a.oge.Add(acik[acik.Count > 3 && r.Next(3) == 0 ? acik.Count - 1 - r.Next(2) : r.Next(acik.Count)]); }
        return a;
    }
    class V { public int renk, renk2 = -1, kap; public double anahtar; }
    static Bolum Kur(Ayar a, double karisik, Random r)
    {
        // 1) vapurlar cozum sirasinda
        var vs = new List<V>(); int t = 0; var pal = Enumerable.Range(0, 9).ToList(); 
        // ilk bolumlerde iyi ayrisan renkler
        var sira = a.C <= 4 ? new List<int> { 0, 4, 2, 3 } : pal.OrderBy(_ => r.Next()).ToList(); var renk = sira.Take(a.C).ToList();
        while (t < a.T || renk.Any(c => !vs.Any(v => v.renk == c || v.renk2 == c)))
        {
            var v = new V { kap = a.kap[r.Next(a.kap.Length)] }; var eksik = renk.Where(c => !vs.Any(x => x.renk == c)).ToList(); v.renk = eksik.Count > 0 && r.Next(2) == 0 ? eksik[r.Next(eksik.Count)] : renk[r.Next(renk.Count)];
            if (vs.Count > 0 && vs[vs.Count - 1].renk == v.renk && r.Next(4) != 0) continue;
            if (a.oge.Contains("cift") && r.Next(4) == 0) { v.renk2 = renk[r.Next(renk.Count)]; if (v.renk2 == v.renk) v.renk2 = -1; }
            vs.Add(v); t += v.kap; if (vs.Count > 40) break;
        }
        // 2) kuyruklar: cozum sirasiyla eklenir
        var q = new List<Kedi>[a.P]; for (int i = 0; i < a.P; i++) q[i] = new List<Kedi>();
        foreach (var v in vs)
        {
            var par = new List<int>(); foreach (var (c, m) in v.renk2 < 0 ? new[] { (v.renk, v.kap) } : new[] { (v.renk, v.kap / 2), (v.renk2, v.kap / 2) })
            {
                int kal = m; while (kal > 0)
                {
                    int p = Math.Min(kal, 1 + r.Next(3) + (r.Next(4) == 0 ? 1 : 0)); int en = 0; double iyi = 1e9; for (int i = 0; i < a.P; i++) { double s = q[i].Count + r.NextDouble() * 5; if (s < iyi) { iyi = s; en = i; } }
                    for (int k = 0; k < p; k++) q[en].Add(new Kedi(c)); kal -= p;
                }
            }
        }
        // 3) kuyruklarda komsu obek degisimi
        int deg = (int)(karisik * a.P * 0.35); for (int k = 0; k < deg; k++) { var l = q[r.Next(a.P)]; if (l.Count < 4) continue; int i = r.Next(l.Count - 2); var x = l[i]; l[i] = l[i + 1]; l[i + 1] = x; }
        // 4) seritler
        for (int i = 0; i < vs.Count; i++) { double u = Math.Sqrt(-2 * Math.Log(1 - r.NextDouble())) * Math.Cos(2 * Math.PI * r.NextDouble()); vs[i].anahtar = i + u * karisik; }
        var sr = vs.OrderBy(v => v.anahtar).ToList(); var ser = new List<Vapur>[a.L]; for (int i = 0; i < a.L; i++) ser[i] = new List<Vapur>(); var son = new List<Vapur>[a.L]; short id = 0; int o = 0;
        while (o < sr.Count) { foreach (int l in Enumerable.Range(0, a.L).OrderBy(_ => r.Next())) { if (o >= sr.Count) break; var v = sr[o++]; ser[l].Add(new Vapur { renk = (byte)v.renk, renk2 = (byte)Math.Max(0, v.renk2), cift = v.renk2 >= 0, kap = (byte)v.kap, id = id++ }); } }
        // 5) ogeler
        var b = new Bolum { zorluk = a.zor };
        if (a.oge.Contains("ortu")) for (int l = 0; l < a.L; l++) for (int j = 1; j < ser[l].Count; j++) if (!ser[l][j].cift && r.Next(100) < 34) ser[l][j].ortulu = true;
        if (a.oge.Contains("halat")) { byte h = 1; int ist = 1 + r.Next(2) + (vs.Count > 12 ? 1 : 0); for (int k = 0; k < 20 && h <= ist; k++) { int l = r.Next(a.L - 1), j = r.Next(Math.Min(ser[l].Count, ser[l + 1].Count)); if (ser[l][j].halat != 0 || ser[l + 1][j].halat != 0 || (j == 0 && r.Next(3) != 0)) continue; ser[l][j].halat = ser[l + 1][j].halat = h++; } }
        b.serit = ser.Select(x => x.ToArray()).ToArray();
        if (a.oge.Contains("semsiye")) for (int i = 0; i < a.P; i++) for (int j = 1; j < q[i].Count; j++) if (r.Next(100) < 24) q[i][j] = new Kedi(q[i][j].renk, 1);
        if (a.oge.Contains("uyku")) for (int i = 0; i < a.P; i++) for (int j = 0; j < q[i].Count; j++) if (q[i][j].tur == 0 && r.Next(100) < (j == 0 ? 25 : 9)) q[i][j] = new Kedi(q[i][j].renk, 2);
        if (a.oge.Contains("kardes"))   // ayni renkten, yan yana iki siradan kedi: birlikte biner
            for (int i = 0; i < a.P; i++) for (int j = 0; j + 1 < q[i].Count; j++) if (q[i][j].tur == 0 && q[i][j + 1].tur == 0 && q[i][j].renk == q[i][j + 1].renk && r.Next(100) < 38) { q[i][j] = new Kedi(q[i][j].renk, 3); q[i][j + 1] = new Kedi(q[i][j + 1].renk, 4); j++; }
        b.iskele = q.Select(x => new Iskele { kuyruk = x.ToArray() }).ToArray();
        if (a.oge.Contains("turnike")) { int m = 1 + r.Next(Math.Max(1, a.P / 4)) + (a.P > 6 ? 1 : 0); foreach (int i in Enumerable.Range(0, a.P).OrderBy(_ => r.Next()).Take(m)) b.iskele[i].turnike = 1 + r.Next(Math.Max(2, vs.Count / 3)); }
        if (a.oge.Contains("sis")) { int m = 1 + r.Next(Math.Max(1, a.P / 3)); foreach (int i in Enumerable.Range(0, a.P).OrderBy(_ => r.Next()).Take(m)) if (b.iskele[i].kuyruk.Length > 3) b.iskele[i].sis = true; }
        return b;
    }
    static bool Uygun(Bolum b, Ayar a)
    {
        if (b.iskele.Any(i => i.kuyruk.Length < 2 || i.kuyruk.Length > 16)) return false; if (b.serit.Any(s => s.Length == 0)) return false;
        foreach (var i in b.iskele) { int u = 1; for (int j = 1; j < i.kuyruk.Length; j++) { u = i.kuyruk[j].renk == i.kuyruk[j - 1].renk ? u + 1 : 1; if (u > 6) return false; } }
        if (a.oge.Contains("kardes") && b.iskele.Sum(i => i.kuyruk.Count(k => k.tur == 3)) < 3) return false;
        return true;
    }
    static void Main(string[] ar)
    {
        int N = int.Parse(ar[0]), ilk = ar.Length > 3 ? int.Parse(ar[3]) : 1, tohum = ar.Length > 4 ? int.Parse(ar[4]) : 0; var sonuc = new Bolum[N + 1]; var rap = new string[N + 1]; var t0 = DateTime.Now;
        Parallel.For(ilk, N + 1, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, n =>
        {
            var r = new Random(7919 * n + 13 + tohum * 1000003); var a = AyarOf(n, r); Bolum en = null; double enF = 9, enO = 0; int coz = 0; double kar = n <= 3 ? 0.4 : 2.5, alt = 0, ust = 14;
            for (int d = 0; d < 260 && enF > 0.03; d++)
            {
                double k = Math.Max(0, kar + (r.NextDouble() - 0.5) * 2.5); var b = Kur(a, k, r); if (!Uygun(b, a)) continue;
                double o = Cozucu.Oran(b, 24, d); if (Math.Abs(o - a.hedef) < enF + 0.12) o = (o * 24 + Cozucu.Oran(b, 96, d + 500) * 96) / 120;
                double f = Math.Abs(o - a.hedef); if (f < enF) { var y = Cozucu.Coz(new Durum(b), 6000); if (y != null) { enF = f; en = b; enO = o; coz = y.Count; } }
                kar += (o > a.hedef ? 1 : -1) * 0.35; kar = Math.Clamp(kar, 0, 16);
            }
            sonuc[n] = en; rap[n] = en == null ? n + " YOK" : $"{n}\tzor{a.zor}\thedef {a.hedef:0.00}\toran {enO:0.00}\tkedi {en.KediSayisi}\tvapur {en.VapurSayisi}\tiskele {a.P}\trenk {a.C}\tserit {a.L}\thamle {coz}\t{string.Join("+", a.oge)}";
        });
        File.WriteAllLines(ar[1], Enumerable.Range(ilk, N + 1 - ilk).Select(n => n == 2 && tohum == 0 ? "0;5;eeaa,aaee;e4/a4" : sonuc[n]?.Yaz() ?? "YOK")); File.WriteAllLines(ar[2], rap.Skip(ilk)); Console.WriteLine($"{N} bolum, {(DateTime.Now - t0).TotalSeconds:0} sn, yok: {rap.Skip(ilk).Count(x => x.Contains("YOK"))}");
    }
}
