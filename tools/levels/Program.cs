// Vizir bolum ureticisi (Unity'siz). Kullanim: dotnet out/levels.dll <dil> <kac> <cikti> <rapor> [ilk] [son]
// Her bolum: kelime zinciri (son harf = ilk harf) altigen alana dosenir -> cozum kesin var; cicekler zincirin uzerine konur.
// Ucus siniri, "insan botu"nun kazanma oranina gore secilir (hedef oran bolumle birlikte duser).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vizir;

static class Program
{
    static VZSozluk kabul, yaygin, bilinen;
    static List<string> secme; static Dictionary<char, List<string>> bas;
    static bool siki; static double hedefT; static int tekrarSiniri;   // duzeltme kipi: 400 oyunla olcer, hedefT'ye yakin olani alir, usta oyuncunun gecebildigini de arar
    static char[] torba; static bool gun; static HashSet<string> gizliler;  // gun: gunun mektubu bolumleri (cozumde en az 6 harfli bir gizli kelime)

    class Ayar { public int w, h, kelime, kisa, uzun, cicek, gonca, mum, bosluk, joker, zambak, gece; public bool kovan; public double hedef; }

    static Ayar AyarOf(int n)
    {
        var a = new Ayar();
        double t = Math.Min(1, (n - 1) / 220.0);
        // alan
        if (n <= 3) { a.w = 4; a.h = 5; } else if (n <= 12) { a.w = 5; a.h = 6; } else if (n <= 40) { a.w = 6; a.h = 7; }
        else if (n <= 110) { a.w = 6; a.h = 8; } else { a.w = 7; a.h = 9; }
        a.kelime = n == 1 ? 2 : n <= 3 ? 3 : n <= 10 ? 4 : n <= 25 ? 5 : n <= 60 ? 6 : n <= 130 ? 7 : 8;
        a.kisa = n <= 3 ? 3 : 4; a.uzun = n <= 10 ? 5 : n <= 60 ? 6 : 7;
        a.cicek = n == 1 ? 2 : n == 2 ? 3 : n <= 5 ? 4 : n <= 12 ? 5 : n <= 30 ? 6 : n <= 60 ? 7 : n <= 120 ? 8 : 9;
        bool zor = n % 10 == 0 && n > 5, mola = n % 10 == 1 && n > 10;
        if (zor) a.cicek += 1; if (mola) a.cicek -= 1;
        // yeni ogeler: mum 9, gonca 21, joker 36, kovan 56 (tanitim bolumunde tek basina)
        if (n >= 9) a.mum = n == 9 ? 3 : (n % 3 == 0 || n > 70) ? 3 + (int)(4 * t) : (n % 3 == 1 ? 2 : 0);
        if (n >= 21) a.gonca = n == 21 ? 2 : n % 2 == 1 ? 1 + (int)(2.4 * t) : (n > 90 ? 1 : 0);
        if (n >= 36) a.joker = n == 36 ? 2 : n % 4 == 0 ? 1 : 0;
        if (n >= 56) a.kovan = n == 56 || n % 3 == 2 || (n > 140 && n % 3 == 0);
        // zambak 81 (kelime uzerinde biter), aksamsefasi 141 (yalniz 2., 4., 6. ucusta acik)
        if (n >= 81) a.zambak = n == 81 ? 2 : n % 3 == 0 ? (n > 180 ? 2 : 1) : (n > 320 && n % 3 == 1 ? 1 : 0);
        if (n >= 141) a.gece = n == 141 ? 2 : n % 4 == 1 ? (n > 220 ? 2 : 1) : (n > 360 && n % 4 == 2 ? 1 : 0);
        if (n == 81) { a.gonca = 0; a.joker = 0; a.kovan = false; } if (n == 141) { a.gonca = 0; a.joker = 0; a.kovan = false; a.zambak = 0; }
        a.bosluk = n <= 3 ? 0 : n <= 12 ? 2 : n <= 40 ? 4 : n <= 110 ? 5 : 8;
        a.hedef = n == 1 ? 1 : n <= 3 ? 0.95 : n <= 6 ? 0.8 : n <= 12 ? 0.62 : n <= 25 ? 0.5 : n <= 60 ? 0.4 : n <= 120 ? 0.32 : 0.26;
        if (zor) a.hedef *= 0.5; if (mola) a.hedef = Math.Min(0.7, a.hedef * 1.5);
        return a;
    }

    static VZLevel Uret(int n, Random r, Dictionary<string, int> yakin)
    {
        var a = AyarOf(n); if (gun) { a.hedef = 0.6; a.uzun = 7; } int N = a.w * a.h;
        for (int deneme = 0; deneme < 4000; deneme++)
        {
            // alan sekli: kenarlardan bosluk (baglantili kalmali)
            var cell = new VZCell[N]; for (int i = 0; i < N; i++) cell[i] = VZCell.Normal;
            var kenar = Enumerable.Range(0, N).Where(i => i % a.w == 0 || i % a.w == a.w - 1 || i / a.w == 0 || i / a.w == a.h - 1).OrderBy(_ => r.Next()).ToList();
            bool simetrik = n > 12 && r.Next(3) > 0; int k = 0;
            foreach (int i in kenar)
            {
                if (k >= a.bosluk) break; if (cell[i] == VZCell.Yok) continue;
                cell[i] = VZCell.Yok; k++;
                if (simetrik) { int y = a.h - 1 - i / a.w; int j = y * a.w + i % a.w; if (cell[j] != VZCell.Yok) { cell[j] = VZCell.Yok; k++; } }
            }
            if (n > 40 && r.Next(3) == 0) { int c = a.w / 2 + (a.h / 2) * a.w; cell[c] = VZCell.Yok; }
            if (!Bagli(cell, a.w, a.h)) continue;
            // zincir
            var harf = new char[N]; var yol = new List<int[]>(); var kul = new HashSet<string>();
            var dolu = new bool[N]; int start = -1;
            for (int d = 0; d < 40 && start < 0; d++) { int s = r.Next(N); if (cell[s] != VZCell.Yok) start = s; }
            string ilk = secme[r.Next(secme.Count)]; if (ilk.Length < a.kisa || ilk.Length > a.uzun) continue;
            harf[start] = ilk[0]; dolu[start] = true; int son = start; bool ok = true;
            for (int q = 0; q < a.kelime && ok; q++)
            {
                char b = VZHarf.Bas(harf[son]); ok = false;
                if (!bas.TryGetValue(b, out var liste)) break;
                int azamiD = siki ? 300 : 60;
                for (int d = 0; d < azamiD; d++)
                {
                    string w = q == 0 ? ilk : liste[r.Next(liste.Count)];
                    if (w.Length < a.kisa || w.Length > a.uzun || kul.Contains(w)) { if (q == 0) break; continue; }
                    if (yakin.TryGetValue(w, out int en) && n - en < 45 && d < azamiD - 4) continue;
                    char sh = VZHarf.Bas(w[w.Length - 1]); if (q < a.kelime - 1 && (!bas.ContainsKey(sh) || bas[sh].Count < 25)) continue;
                    var p = Dose(w, son, harf, dolu, cell, a.w, a.h, r); if (p == null) continue;
                    kul.Add(w); yol.Add(p); son = p[p.Length - 1]; ok = true; break;
                }
            }
            if (!ok) continue; if (siki && kul.Count(yakin.ContainsKey) > tekrarSiniri + deneme / 1500) continue;     // yakin bolumlerde gecen kelimeyi tekrar etme
            // cicekler: her kelimede en az bir hedef; sonuncusu son kelimede
            var ozel = new VZOzel[N]; var adaylar = new List<int>(); int kalan = a.cicek, kg = a.gonca;
            if (a.kovan) ozel[son] = VZOzel.Kovan;
            foreach (var p in yol.OrderBy(_ => r.Next()))
            {
                if (kg > 0 && p.Length >= 5) { int c = p[1 + r.Next(p.Length - 1)]; if (ozel[c] == VZOzel.Yok) { ozel[c] = VZOzel.Gonca; kg--; kalan--; } }
                if (kalan <= 0) break;
            }
            if (kg > 0) continue;
            // zambak: bir ucusun son gozu (kovan degilse); aksamsefasi: 2., 4., 6. kelimenin ic gozu
            int kz = a.zambak, ke = a.gece;
            foreach (var p in yol.OrderBy(_ => r.Next())) { if (kz <= 0 || kalan <= 0) break; int c = p[p.Length - 1]; if (ozel[c] == VZOzel.Yok) { ozel[c] = VZOzel.Zambak; kz--; kalan--; } }
            for (int q = 1; q < yol.Count && ke > 0 && kalan > 0; q += 2) { var ic = yol[q].Skip(1).Where(c => ozel[c] == VZOzel.Yok).OrderBy(_ => r.Next()).ToList(); if (ic.Count == 0 || r.Next(3) == 0 && q + 2 < yol.Count) continue; ozel[ic[0]] = VZOzel.Gece; ke--; kalan--; }
            if (kz > 0 || ke > 0) continue;
            foreach (var p in Enumerable.Reverse(yol)) { if (kalan <= 0) break; if (p.Skip(1).Any(c => VZLevel.CicekMi(ozel[c]))) continue; var s = p.Skip(1).Where(c => ozel[c] == VZOzel.Yok).ToList(); if (s.Count == 0) continue; int c2 = s[r.Next(s.Count)]; ozel[c2] = VZOzel.Cicek; kalan--; }
            // kalanlar: birbirinden uzak goz sec
            var hepsi = yol.SelectMany(p => p.Skip(1)).Where(c => ozel[c] == VZOzel.Yok).ToList();
            while (kalan > 0 && hepsi.Count > 0)
            {
                int en = -1; double ep = -1;
                foreach (int c in hepsi) { double m = 99; for (int i = 0; i < N; i++) if (VZLevel.CicekMi(ozel[i])) m = Math.Min(m, Uzak(i, c, a.w)); m += r.NextDouble() * 1.5; if (m > ep) { ep = m; en = c; } }
                ozel[en] = VZOzel.Cicek; hepsi.Remove(en); kalan--;
            }
            if (kalan > 0) continue;
            // son kelimede cicek yoksa par anlamsiz olur
            if (!a.kovan && !yol[yol.Count - 1].Skip(1).Any(c => ozel[c] != VZOzel.Yok)) continue;
            for (int i = 0; i < N; i++) if (cell[i] != VZCell.Yok && harf[i] == 0) harf[i] = torba[r.Next(torba.Length)];
            // joker: zincirde olmayan goze (kolaylik) — cozumu bozmaz
            var bosta = Enumerable.Range(0, N).Where(i => cell[i] != VZCell.Yok && !dolu[i]).OrderBy(_ => r.Next()).ToList();
            foreach (int i in bosta.Take(a.joker)) harf[i] = '*';
            var L = new VZLevel { id = n, w = a.w, h = a.h, start = start, harf = harf, cell = cell, ozel = ozel, limit = a.kelime + 3, par = a.kelime, cozum = yol };
            // mum: zincirin daha onceki kelimesine komsu gozler (cozumde zamani gelince acilmis olur)
            if (a.mum > 0)
            {
                var sira = new int[N]; for (int i = 0; i < N; i++) sira[i] = 99; sira[start] = -1; for (int q = 0; q < yol.Count; q++) foreach (int c in yol[q].Skip(1)) sira[c] = q;
                int m = a.mum;
                foreach (int c in Enumerable.Range(0, N).OrderBy(_ => r.Next()))
                {
                    if (m == 0) break; if (cell[c] != VZCell.Normal || c == start || harf[c] == '*' || ozel[c] == VZOzel.Gonca || ozel[c] == VZOzel.Kovan || ozel[c] == VZOzel.Zambak || ozel[c] == VZOzel.Gece) continue;
                    bool acilir = false, dogar = false;
                    for (int kk = 0; kk < 6; kk++) { int b = VZState.Komsu(a.w, a.h, c, kk); if (b < 0) continue; if (sira[b] < sira[c] && sira[b] >= 0) acilir = true; if (b == start) dogar = true; }
                    if (!acilir || dogar && n < 15) continue; cell[c] = VZCell.Mum; m--;
                }
            }
            // cozumu kurallarla oynat
            var st = new VZState(L); bool iyi = true;
            foreach (var p in yol) { if (p.Skip(1).Any(c => !st.Gecilir(c)) || st.Denetle(p, kabul, out string w) != VZHata.Yok) { iyi = false; break; } st.Uc(p, w); }
            if (!iyi || !st.Kazandi) continue;
            // uygunsuz kelime taramasi: baslangictan degil, tum alanda
            if (Kotu(L)) continue;
            // isin aramasi: yaygin kelimelerle daha kisa cozum
            var best = new VZState(L).Coz(yaygin, n < 40 ? 24 : 34, a.kelime);
            if (best != null && best.Count < yol.Count) L.cozum = best;
            L.par = L.cozum.Count; if (gun && !L.cozum.Any(p => p.Length >= 6 && p.All(c => harf[c] != '*') && gizliler.Contains(new string(p.Select((c, i) => i == 0 ? VZHarf.Bas(harf[c]) : harf[c]).ToArray())) && !yakin.ContainsKey("#" + new string(p.Select(c => harf[c]).ToArray())))) continue;
            if (n > 5 && L.par < Math.Max(3, a.kelime - 3)) continue;
            // insan botu: hangi sinirda hedef oran?
            int D = n <= 6 ? 60 : 90; var ucuslar = new int[D];
            for (int i = 0; i < D; i++) ucuslar[i] = Bot(L, new Random(n * 1000 + i), L.par + 7);
            int lim = -1; double fark = 9;
            for (int e = (n <= 60 ? 1 : (n % 10 == 0 ? 0 : 1)); e <= 6; e++)
            {
                double o = ucuslar.Count(u => u <= L.par + e) / (double)D;
                if (Math.Abs(o - a.hedef) < fark) { fark = Math.Abs(o - a.hedef); lim = L.par + e; }
            }
            double oran = ucuslar.Count(u => u <= lim) / (double)D;
            if (n > 3 && oran < 0.035) continue;
            if (siki)
            {
                // siki: once 90 oyunla ele, sonra 400 oyunla olc; hedefin ustune cikmaz (en cok +0,03), altina biraz inebilir
                double kabaEn = 9; for (int e = (n <= 60 ? 1 : (n % 10 == 0 ? 0 : 1)); e <= 6; e++) kabaEn = Math.Min(kabaEn, Math.Abs(ucuslar.Count(u => u <= L.par + e) / (double)D - hedefT)); if (kabaEn > 0.12) continue;
                int Q = 400, iyiLim = -1; var u2 = new int[Q]; for (int i = 0; i < Q; i++) u2[i] = Bot(L, new Random(n * 7919 + i * 31 + 5), L.par + 7); double f2 = 9;
                for (int e = (n <= 60 ? 1 : (n % 10 == 0 ? 0 : 1)); e <= 6; e++) { double o = u2.Count(u => u <= L.par + e) / (double)Q, f = o > hedefT ? (o - hedefT) * 2 : hedefT - o; if (f < f2) { f2 = f; iyiLim = L.par + e; } }
                if (f2 > 0.06 + Math.Max(0, deneme - 1500) * 0.00004) continue; lim = iyiLim; ucuslar = u2; D = Q; oran = u2.Count(u => u <= lim) / (double)Q;
                L.limit = lim; if (Usta(L, 100) < 0.35) continue;       // yalniz sansla gecilen bolum olmasin
            }
            else if (n > 3 && fark > 0.13 + deneme * 0.004) continue;
            if (n <= 3) { lim = L.par + 3; while (lim < L.par + 7 && ucuslar.Count(u => u <= lim) < D * 0.9) lim++; if (ucuslar.Count(u => u <= lim) < D * 0.85) continue; oran = ucuslar.Count(u => u <= lim) / (double)D; }
            L.limit = lim;
            foreach (var p in L.cozum) yakin[new string(p.Select((c, i) => harf[c]).ToArray())] = n;
            if (gun) { var g = L.cozum.Where(p => p.All(c => harf[c] != '*') && gizliler.Contains(new string(p.Select((c, i) => i == 0 ? VZHarf.Bas(harf[c]) : harf[c]).ToArray())) && !yakin.ContainsKey("#" + new string(p.Select(c => harf[c]).ToArray()))).OrderByDescending(p => p.Length).First(); yakin["#" + new string(g.Select(c => harf[c]).ToArray())] = n; L.gizli = new string(g.Select((c, i) => i == 0 ? VZHarf.Bas(harf[c]) : harf[c]).ToArray()); }
            L.oran = oran; return L;
        }
        return null;
    }
    static bool Bagli(VZCell[] c, int w, int h)
    {
        int s = Array.FindIndex(c, x => x != VZCell.Yok), say = 0; var g = new bool[c.Length]; var q = new Queue<int>(); q.Enqueue(s); g[s] = true;
        while (q.Count > 0) { int i = q.Dequeue(); say++; for (int k = 0; k < 6; k++) { int n = VZState.Komsu(w, h, i, k); if (n >= 0 && !g[n] && c[n] != VZCell.Yok) { g[n] = true; q.Enqueue(n); } } }
        return say == c.Count(x => x != VZCell.Yok);
    }
    static int Uzak(int a, int b, int w)
    {
        int ra = a / w, qa = a % w - (ra - (ra & 1)) / 2, rb = b / w, qb = b % w - (rb - (rb & 1)) / 2; int dx = qa - qb, dy = ra - rb;
        return (Math.Abs(dx) + Math.Abs(dy) + Math.Abs(dx + dy)) / 2;
    }
    static int[] Dose(string w, int bas, char[] harf, bool[] dolu, VZCell[] cell, int W, int H, Random r)
    {
        var p = new int[w.Length]; p[0] = bas;
        if (!Adim(1)) return null;
        for (int i = 1; i < p.Length; i++) { harf[p[i]] = w[i]; dolu[p[i]] = true; }
        return p;
        bool Adim(int k)
        {
            if (k == w.Length)
            {
                // kelimenin sonunda en az iki bos komsu kalsin
                int bos = 0; for (int j = 0; j < 6; j++) { int n = VZState.Komsu(W, H, p[k - 1], j); if (n >= 0 && cell[n] != VZCell.Yok && !dolu[n] && Array.IndexOf(p, n, 0, k) < 0) bos++; }
                return bos >= 1;
            }
            int s = r.Next(6), yon = r.Next(2) == 0 ? 1 : 5;
            for (int j = 0; j < 6; j++)
            {
                int n = VZState.Komsu(W, H, p[k - 1], (s + j * yon) % 6);
                if (n < 0 || cell[n] == VZCell.Yok || dolu[n] || Array.IndexOf(p, n, 0, k) >= 0) continue;
                p[k] = n; if (Adim(k + 1)) return true;
            }
            return false;
        }
    }
    static List<string> kotu;
    static bool Kotu(VZLevel L)
    {
        foreach (var w in kotu)
            for (int i = 0; i < L.N; i++) if (L.cell[i] != VZCell.Yok && L.harf[i] == w[0] && Iz(L, w, 1, i, 1L << i)) return true;
        return false;
    }
    static bool Iz(VZLevel L, string w, int k, int i, long g)
    {
        if (k == w.Length) return true;
        for (int j = 0; j < 6; j++) { int n = VZState.Komsu(L.w, L.h, i, j); if (n >= 0 && L.cell[n] != VZCell.Yok && (g >> n & 1) == 0 && L.harf[n] == w[k] && Iz(L, w, k + 1, n, g | 1L << n)) return true; }
        return false;
    }
    // siradan oyuncu: bildigi kelimelerden, cogu zaman kisa olanlari gorur; cicek alani ve cicege yaklasani tercih eder; tikaninca 1 kez geri alir
    static int Bot(VZLevel L, Random r, int azami, int ipucu = 0)
    {
        var s = new VZState(L); int geri = 3; for (int i = 0; i < ipucu && i < L.cozum.Count - 1; i++) s.Uc(L.cozum[i], s.Kelime(L.cozum[i], kabul));   // ipucu: ilk ucuslari cozumden oynar
        while (!s.Kazandi && s.ucus < azami)
        {
            var ks = s.Kelimeler(bilinen, 3000, 7);
            if (ks.Count == 0) { if (geri-- > 0 && s.gecmis.Count > 0) { s.Geri(); continue; } return 99; }
            int[] en = null; double ep = -1e9;
            foreach (var y in ks)
            {
                if (r.NextDouble() > (y.Length <= 4 ? 0.55 : y.Length == 5 ? 0.42 : 0.28)) continue;   // gozden kacan kelimeler
                int c = 0; foreach (int i in y) if (VZLevel.CicekMi(s.ozel[i])) c++;
                int son = y[y.Length - 1]; double yakinlik = 99; for (int i = 0; i < L.N; i++) if (VZLevel.CicekMi(s.ozel[i]) && Array.IndexOf(y, i) < 0) yakinlik = Math.Min(yakinlik, Uzak(son, i, L.w));
                if (yakinlik == 99) yakinlik = 0;
                int cikis = 0; for (int k = 0; k < 6; k++) { int n = VZState.Komsu(L.w, L.h, son, k); if (s.Gecilir(n) && Array.IndexOf(y, n) < 0) cikis++; }
                double p = c * 10 - yakinlik * 2.2 + Math.Min(2, cikis) * 1.5 + r.NextDouble() * 5; if (p > ep) { ep = p; en = y; }
            }
            if (en == null) en = ks[r.Next(ks.Count)];
            s.Uc(en, s.Kelime(en, bilinen));
        }
        return s.Kazandi ? s.ucus : 99;
    }

    // usta oyuncu: bildigi kelimelerin %85'ini gorur, en iyi 14 secenegi bir ucus sonrasina bakarak tartar, 3 geri alma
    static double Usta(VZLevel L, int N) { int k = 0; for (int i = 0; i < N; i++) if (UstaOyna(L, new Random(L.id * 104729 + i * 17 + 3)) <= L.limit) k++; return k / (double)N; }
    static double Puan(VZLevel L, VZState s, int[] y, Random r)
    {
        int c = 0; foreach (int i in y) if (VZLevel.CicekMi(s.ozel[i])) c++;
        int son = y[y.Length - 1]; double yk = 99; for (int i = 0; i < L.N; i++) if (VZLevel.CicekMi(s.ozel[i]) && Array.IndexOf(y, i) < 0) yk = Math.Min(yk, Uzak(son, i, L.w)); if (yk == 99) yk = 0;
        int cikis = 0; for (int k = 0; k < 6; k++) { int n = VZState.Komsu(L.w, L.h, son, k); if (s.Gecilir(n) && Array.IndexOf(y, n) < 0) cikis++; }
        return c * 10 - yk * 2.2 + Math.Min(3, cikis) * 1.5 + r.NextDouble() * 2;
    }
    static int UstaOyna(VZLevel L, Random r)
    {
        var s = new VZState(L); int geri = 3;
        while (!s.Kazandi && s.ucus < L.limit)
        {
            var ks = s.Kelimeler(bilinen, 3000, 8); if (ks.Count == 0) { if (geri-- > 0 && s.gecmis.Count > 0) { s.Geri(); continue; } return 99; }
            var aday = ks.Where(_ => r.NextDouble() < 0.85).Select(y => (p: Puan(L, s, y, r), y)).OrderByDescending(q => q.p).Take(14).ToList(); if (aday.Count == 0) { s.Uc(ks[0], s.Kelime(ks[0], bilinen)); continue; }
            int[] en = null; double ep = -1e9;
            foreach (var (p, y) in aday)
            {
                var t = s.Kopya(); t.Uc(y, t.Kelime(y, bilinen)); double q; if (t.Kazandi) q = 1e6; else { var k2 = t.Kelimeler(bilinen, 400, 7); q = k2.Count == 0 ? -500 : p + 0.9 * k2.Max(z => Puan(L, t, z, r)) + Math.Min(12, k2.Count) * 0.4; }
                if (q > ep) { ep = q; en = y; }
            }
            s.Uc(en, s.Kelime(en, bilinen));
        }
        return s.Kazandi ? s.ucus : 99;
    }

    // gunun mektuplari icin: dotnet levels.dll <dil> -3 <gun_eski.txt> <gun_yeni.txt> <rapor.txt>: yalniz uc degerler (0,65'ten kolay ya da yalniz sansla gecilen) degisir; gizli kelimeler tekrarlanmaz
    static void DuzeltGun(string eski, string yeni, string rapor, int dilTohum)
    {
        siki = true; gun = true; tekrarSiniri = 99; hedefT = 0.42; var ham = File.ReadAllLines(eski).Where(x => x.Trim().Length > 0).ToArray(); var ls = ham.Select(x => VZLevel.Oku(x.Trim())).ToList(); var rep = new StringBuilder(); int say = 0;
        double Oran(VZLevel L) { int k = 0; for (int i = 0; i < 400; i++) if (Bot(L, new Random(L.id * 7919 + i * 31 + 17), L.limit) <= L.limit) k++; return k / 400.0; }
        for (int q = 0; q < ls.Count; q++)
        {
            var L = ls[q]; double o = Oran(L); if (o <= 0.65 && (o >= 0.06 || o >= 0.03 && Usta(L, 100) >= 0.25)) continue; var yakin = new Dictionary<string, int>();
            foreach (var M in ls) if (M.id != L.id) { if (!string.IsNullOrEmpty(M.gizli)) foreach (var p in M.cozum) { var w = new string(p.Select((c, i) => i == 0 ? VZHarf.Bas(M.harf[c]) : M.harf[c]).ToArray()); if (w == M.gizli) yakin["#" + new string(p.Select(c => M.harf[c]).ToArray())] = 1; } if (Math.Abs(M.id - L.id) < 20) foreach (var p in M.cozum) yakin[new string(p.Select(c => M.harf[c]).ToArray())] = 999; }
            int m = 44 + L.id * 7 % 40; VZLevel Y = null; for (int t = 0; t < 6 && Y == null; t++) Y = Uret(m, new Random(700000 + L.id * 7919 + t * 13 + dilTohum), yakin); if (Y == null) { rep.AppendLine(L.id + "\tDEGISMEDI\t" + o.ToString("0.00")); continue; }
            if (ls.Any(M => M.id != L.id && M.gizli == Y.gizli)) { rep.AppendLine(L.id + "\tGIZLI TEKRAR\t" + Y.gizli); continue; }
            Y.id = L.id; double o2 = Oran(Y); ls[q] = Y; ham[q] = Y.Yaz(); say++; rep.AppendLine(L.id + "\teski " + o.ToString("0.00") + "\tyeni " + o2.ToString("0.00") + "\tgizli " + L.gizli + " -> " + Y.gizli);
        }
        File.WriteAllLines(yeni, ham); File.WriteAllText(rapor, rep.ToString()); Console.WriteLine(say + " gunluk yeniden uretildi");
    }
    // duzeltme: dotnet levels.dll <dil> -1 <eski.txt> <yeni.txt> <rapor.txt> [ilk] [son]
    // Hedef orandan (AyarOf.hedef; 22 Ara'da onaylanan egri) belirgin kolay kalan ya da yalniz sansla gecilen bolumleri tek tek yeniden uretir; digerleri aynen kalir
    static void Duzelt(string eski, string yeni, string rapor, int ilk, int son, int dilTohum)
    {
        siki = true; tekrarSiniri = dilTohum == 11 ? 3 : dilTohum == 7 ? 1 : 0; var ls = File.ReadAllLines(eski).Where(x => x.Trim().Length > 0).Select(x => VZLevel.Oku(x.Trim())).ToList(); var rep = new StringBuilder(); var ham = File.ReadAllLines(eski).Where(x => x.Trim().Length > 0).ToArray();
        double Oran(VZLevel L) { int k = 0; for (int i = 0; i < 400; i++) if (Bot(L, new Random(L.id * 7919 + i * 31 + 17), L.limit) <= L.limit) k++; return k / 400.0; }
        int say = 0;
        for (int q = 0; q < ls.Count; q++)
        {
            var L = ls[q]; int n = L.id; if (n <= 10 || n < ilk || n > son) continue; double h = AyarOf(n).hedef, o = Oran(L), us = -1; if (n % 10 == 1) h = Math.Min(h, n <= 30 ? 0.62 : 0.45);   // mola bolumu de cok kolay olmasin
            bool kolay = o > h + (n % 10 == 0 ? 0.05 : 0.08), sans = false; if (!kolay && o < 0.06) { us = Usta(L, 100); sans = us < 0.25; }
            if (!kolay && !sans) continue; hedefT = kolay ? h * 0.92 : Math.Max(0.09, h * 0.6);
            var yakin = new Dictionary<string, int>(); foreach (var M in ls) if (M.id != n && Math.Abs(M.id - n) < 45) foreach (var p in M.cozum) yakin[new string(p.Select(c => M.harf[c]).ToArray())] = n;
            VZLevel Y = null; for (int t = 0; t < 6 && Y == null; t++) Y = Uret(n, new Random(n * 7919 + 900000 + t * 13 + dilTohum), yakin); if (Y == null) { rep.AppendLine(n + "\tDEGISMEDI\t" + o.ToString("0.00")); continue; }
            double o2 = Oran(Y); ls[q] = Y; ham[q] = Y.Yaz(); say++;
            var s = n + "\t" + (kolay ? "kolay" : "sans") + "\thedef " + h.ToString("0.00") + "\teski " + o.ToString("0.00") + "\tyeni " + o2.ToString("0.00") + "\tusta " + Usta(Y, 100).ToString("0.00") + "\tpar " + Y.par + "\tsinir " + Y.limit + "\t" + string.Join(" ", Y.cozum.Select(p => new string(p.Select(c => Y.harf[c]).ToArray())));
            rep.AppendLine(s); File.WriteAllText(rapor, rep.ToString()); File.WriteAllLines(yeni, ham);
        }
        File.WriteAllLines(yeni, ham); File.WriteAllText(rapor, rep.ToString()); Console.WriteLine(say + " bolum yeniden uretildi");
    }

    // olcum: dotnet levels.dll <dil> 0 <bolumler.txt> <cikti.csv> <oyun sayisi> [ilk] [son]
    // sutunlar: bolum, par, sinir, cicek, kazanma orani (sinirda), sinir-1'de, sinir+1'de, tikanan (hic bitiremeyen) orani, usta oyuncunun kazanma orani
    static void Olc(string yol, string cikti, int N, int ilk, int son)
    {
        var sb = new StringBuilder(); var ci = System.Globalization.CultureInfo.InvariantCulture;
        foreach (var satir in File.ReadAllLines(yol))
        {
            if (satir.Trim().Length == 0) continue; var L = VZLevel.Oku(satir.Trim()); if (L.id < ilk || L.id > son) continue; var u = new int[N];
            for (int i = 0; i < N; i++) u[i] = Bot(L, new Random(L.id * 7919 + i * 31 + 17), L.limit + 3);
            double O(int lim) => u.Count(x => x <= lim) / (double)N; int c = L.ozel.Count(VZLevel.CicekMi);
            sb.AppendLine(string.Join(",", new[] { L.id.ToString(), L.par.ToString(), L.limit.ToString(), c.ToString(), O(L.limit).ToString("0.0000", ci), O(L.limit - 1).ToString("0.0000", ci), O(L.limit + 1).ToString("0.0000", ci), (u.Count(x => x == 99) / (double)N).ToString("0.0000", ci), Usta(L, Math.Max(30, N / 4)).ToString("0.0000", ci) }));
            File.WriteAllText(cikti, sb.ToString());
        }
    }

    // dogrulama: dotnet levels.dll <dil> -2 <bolumler.txt>: kayitli cozum kurallarla kazanir mi, sinir yeter mi, uygunsuz kelime var mi, 45 bolum icinde tekrar eden kelime kac tane
    static void Dogrula(string yol)
    {
        var ls = File.ReadAllLines(yol).Where(x => x.Trim().Length > 0).Select(x => VZLevel.Oku(x.Trim())).ToList(); int hata = 0, tekrar = 0, top = 0; var son = new Dictionary<string, int>();
        foreach (var L in ls)
        {
            var st = new VZState(L); string neden = null;
            foreach (var p in L.cozum) { if (p.Skip(1).Any(c => !st.Gecilir(c))) { neden = "yol kapali"; break; } var h = st.Denetle(p, kabul, out string w); if (h != VZHata.Yok) { neden = h + " " + w; break; } st.Uc(p, w); }
            if (neden == null && !st.Kazandi) neden = "bitmiyor"; if (neden == null && L.cozum.Count > L.limit) neden = "sinir az"; if (neden == null && Kotu(L)) neden = "uygunsuz kelime";
            if (neden != null) { hata++; Console.WriteLine("HATA " + L.id + " " + neden); }
            foreach (var p in L.cozum) { var w = new string(p.Select(c => L.harf[c]).ToArray()); top++; if (son.TryGetValue(w, out int e) && L.id - e < 45) tekrar++; son[w] = L.id; }
        }
        Console.WriteLine($"{ls.Count} bolum, hata {hata}; cozum kelimesi {top}, 45 bolum icinde tekrar {tekrar}");
    }

    static void Main(string[] a)
    {
        string dil = a[0]; int kac = int.Parse(a[1]); VZDil.Kod = dil;
        string kok = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "/../../../";
        kabul = new VZSozluk(File.ReadAllLines(kok + "Vizir/Assets/Vizir/Resources/Words/" + dil + ".txt"));
        var y = File.ReadAllLines(kok + "tools/kelime/" + dil + "_yaygin.txt").Select(s => s.Split(' ')).ToList();
        yaygin = new VZSozluk(y.Select(s => s[0]));
        bilinen = new VZSozluk(y.Where((s, i) => i < 3200 || s[2] == "1").Select(s => s[0]));
        secme = y.Where(s => s[2] == "1").Select(s => s[0]).Where(w => w.Length >= 3 && w.Length <= 8).ToList();
        if (dil == "en") secme = secme.Union(y.Where(s => double.Parse(s[1], System.Globalization.CultureInfo.InvariantCulture) >= 4.45 && s[0].Length >= 4 && s[0].Length <= 7).Select(s => s[0])).ToList();
        bas = secme.GroupBy(w => w[0]).ToDictionary(g => g.Key, g => g.ToList());
        kotu = File.ReadAllLines(kok + "tools/kelime/" + dil + "_kotu.txt").Where(w => w.Length >= 3).ToList();
        // dolgu harfleri: secme kelimelerin harf sikligi
        torba = string.Concat(secme).ToCharArray(); gizliler = new HashSet<string>(File.ReadAllText(kok + "tools/kelime/" + dil + "_secme.txt").Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length >= 6 && w.Length <= 8 && kabul.Has(w))); foreach (var yk in new[] { "GOOGLE", "TWITTER", "YOUTUBE", "NETFLIX", "DISNEY", "MICROSOFT", "SAMSUNG", "RUSSIAN", "AMERICAN", "BRITISH", "ENGLISH", "GERMAN", "FRENCH", "CHINESE", "ISRAEL", "CHICAGO", "FLORIDA", "TEXAS", "MICHAEL", "GEORGE", "SOLDIER", "KILLER", "MURDER", "TERROR", "WEAPON", "AMERICA", "LONDON", "ENGLAND", "FRANCE", "GERMANY", "FACEBOOK", "CANADA", "EUROPE", "AFRICA" }) { gizliler.Remove(yk); secme.Remove(yk); if (bas.TryGetValue(yk[0], out var bl)) bl.Remove(yk); }
        if (a.Length > 1 && a[1] == "-2") { Dogrula(a[2]); return; }
        if (a.Length > 1 && a[1] == "-4")    // ipucu etkisi: dotnet levels.dll <dil> -4 <bolumler.txt> <oyun>
        {
            var hepsi = File.ReadAllLines(a[2]).Where(x => x.Trim().Length > 0).Select(x => VZLevel.Oku(x.Trim())).Where(L => L.id > 10).ToList(); int No = int.Parse(a[3]);
            for (int k = 0; k <= 4; k++) { double t = 0; foreach (var L in hepsi) { int w = 0; for (int i = 0; i < No; i++) if (Bot(L, new Random(L.id * 977 + i * 13 + 1), L.limit, k) <= L.limit) w++; t += w / (double)No; } Console.WriteLine($"{dil}: {k} ipucuyla ortalama gecme {t / hepsi.Count:0.000}"); }
            return;
        }
        if (a.Length > 1 && a[1] == "-3") { DuzeltGun(a[2], a[3], a[4], dil == "tr" ? 0 : dil == "en" ? 5 : dil == "de" ? 7 : 11); return; }
        if (a.Length > 1 && a[1] == "-1") { Duzelt(a[2], a[3], a[4], a.Length > 5 ? int.Parse(a[5]) : 1, a.Length > 6 ? int.Parse(a[6]) : 99999, dil == "tr" ? 0 : dil == "en" ? 5 : dil == "de" ? 7 : 11); return; }
        if (a.Length > 1 && a[1] == "0") { Olc(a[2], a[3], int.Parse(a[4]), a.Length > 5 ? int.Parse(a[5]) : 1, a.Length > 6 ? int.Parse(a[6]) : 99999); return; }
        gun = a.Length > 4 && a[4] == "gun"; int kay = gun ? 1 : 0, ilk = a.Length > 4 + kay ? int.Parse(a[4 + kay]) : 1, son = a.Length > 5 + kay ? int.Parse(a[5 + kay]) : kac;
        var sonuc = new List<VZLevel>(); var rapor = new StringBuilder(); var yakin = new Dictionary<string, int>();
        var saat = System.Diagnostics.Stopwatch.StartNew();
        for (int n = ilk; n <= son; n++)
        {
            int m = gun ? 44 + n * 7 % 40 : n; VZLevel L = null; for (int t = 0; t < 5 && L == null; t++) L = Uret(m, new Random((gun ? 500000 : 0) + n * 7919 + t * 13 + (dil == "tr" ? 0 : 5)), yakin); if (gun && L != null) L.id = n;
            if (L == null) { Console.WriteLine("URETILEMEDI " + n); continue; }
            sonuc.Add(L); var s = n + "\tpar " + L.par + "\tsinir " + L.limit + "\toran " + L.oran.ToString("0.00") + "\t" + string.Join(" ", L.cozum.Select(p => new string(p.Select(c => L.harf[c]).ToArray())));
            rapor.AppendLine(s); if (n % 10 == 0 || son - ilk < 25) Console.WriteLine(saat.Elapsed.TotalSeconds.ToString("0") + "s " + s);
        }
        File.WriteAllLines(a[2], sonuc.Select(l => l.Yaz())); File.WriteAllText(a[3], rapor.ToString());
    }
}
