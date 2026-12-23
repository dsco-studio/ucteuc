using System;
using System.Collections.Generic;
using System.Text;

namespace Vizir
{
    // Oyunun kurallari (Unity'siz; tools/levels ureticisi de ayni dosyayi kullanir).
    //  - Ari bir harfin ustunde durur. Yeni kelime O HARFLE baslar, komsu altigenlerden gecer (en az 3 harf).
    //  - Gecilen gozler bal dolar, bir daha kullanilamaz. Ari kelimenin son harfinde kalir.
    //  - Amac: ucus (kelime) hakki bitmeden butun cicekleri ziyaret etmek (kovan varsa son kelime kovanda bitmeli).
    public enum VZCell : byte { Yok, Normal, Mum }
    public enum VZOzel : byte { Yok, Cicek, Gonca, Kovan, Zambak, Gece }   // Zambak: kelime uzerinde bitmeli; Gece (aksamsefasi): yalniz cift siradaki ucuslarda (2., 4., 6.) acik

    public static class VZHarf
    {
        // Turkcede hicbir kelime "Ğ" ile baslamaz: Ğ'de duran ari G ile ucar
        public static char Bas(char c) => c == 'Ğ' ? 'G' : c;
    }

    // sirali kelime dizisi: ikili arama ile kelime / onek sorgusu
    public class VZSozluk
    {
        readonly string[] w;
        readonly HashSet<string> set;
        public int Count => w.Length;
        public string this[int i] => w[i];
        public VZSozluk(IEnumerable<string> words)
        {
            set = new HashSet<string>(StringComparer.Ordinal);
            foreach (var x in words) { var s = x.Trim(); if (s.Length >= 3) set.Add(s); }
            w = new string[set.Count]; set.CopyTo(w); Array.Sort(w, StringComparer.Ordinal);
        }
        public bool Has(string s) => set.Contains(s);
        // onekle baslayan ilk kelimenin yeri (yoksa -1). lo: daha kisa onekin sonucu (hizlandirma)
        public int Prefix(StringBuilder p, int lo = 0)
        {
            int hi = w.Length;
            if (lo < 0) return -1;
            while (lo < hi)
            {
                int m = (lo + hi) >> 1;
                if (Cmp(w[m], p) < 0) lo = m + 1; else hi = m;
            }
            return lo < w.Length && Starts(w[lo], p) ? lo : -1;
        }
        static int Cmp(string a, StringBuilder p)
        {
            int n = Math.Min(a.Length, p.Length);
            for (int i = 0; i < n; i++) { int d = a[i] - p[i]; if (d != 0) return d; }
            return a.Length < p.Length ? -1 : 0;
        }
        static bool Starts(string a, StringBuilder p)
        {
            if (a.Length < p.Length) return false;
            for (int i = 0; i < p.Length; i++) if (a[i] != p[i]) return false;
            return true;
        }
    }

    public class VZLevel
    {
        public int id, w, h, start, limit, par; public double oran; public string gizli;   // gizli: Gunun Mektubu'nun kelimesi
        public char[] harf;            // '*' = joker
        public VZCell[] cell;
        public VZOzel[] ozel;
        public List<int[]> cozum = new List<int[]>();   // her kelimenin goz listesi (ilk goz = arinin yeri)
        public int N => w * h;

        const string B64 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz-_";
        // satir: id|w|h|harfler|turler|baslangic|sinir|par|cozum
        // turler: . yok, - normal, f cicek, b gonca, z zambak, g gece cicegi, k kovan, m mumlu, x mumlu cicek
        public static bool CicekMi(VZOzel o) => o == VZOzel.Cicek || o == VZOzel.Gonca || o == VZOzel.Zambak || o == VZOzel.Gece;
        public string Yaz()
        {
            var t = new StringBuilder(); var l = new StringBuilder();
            for (int i = 0; i < N; i++)
            {
                l.Append(cell[i] == VZCell.Yok ? '.' : harf[i]);
                t.Append(cell[i] == VZCell.Yok ? '.' : cell[i] == VZCell.Mum ? (ozel[i] == VZOzel.Cicek ? 'x' : 'm')
                    : ozel[i] == VZOzel.Cicek ? 'f' : ozel[i] == VZOzel.Gonca ? 'b' : ozel[i] == VZOzel.Zambak ? 'z' : ozel[i] == VZOzel.Gece ? 'g' : ozel[i] == VZOzel.Kovan ? 'k' : '-');
            }
            var c = new StringBuilder();
            foreach (var p in cozum) { if (c.Length > 0) c.Append(','); foreach (int i in p) c.Append(B64[i]); }
            return id + "|" + w + "|" + h + "|" + l + "|" + t + "|" + start + "|" + limit + "|" + par + "|" + c + (gizli != null ? "|" + gizli : "");
        }
        public static VZLevel Oku(string s)
        {
            var a = s.Split('|');
            var v = new VZLevel { id = int.Parse(a[0]), w = int.Parse(a[1]), h = int.Parse(a[2]), start = int.Parse(a[5]), limit = int.Parse(a[6]), par = int.Parse(a[7]) };
            v.harf = a[3].ToCharArray(); v.cell = new VZCell[v.N]; v.ozel = new VZOzel[v.N];
            for (int i = 0; i < v.N; i++)
            {
                char t = a[4][i];
                v.cell[i] = t == '.' ? VZCell.Yok : t == 'm' || t == 'x' ? VZCell.Mum : VZCell.Normal;
                v.ozel[i] = t == 'f' || t == 'x' ? VZOzel.Cicek : t == 'b' ? VZOzel.Gonca : t == 'z' ? VZOzel.Zambak : t == 'g' ? VZOzel.Gece : t == 'k' ? VZOzel.Kovan : VZOzel.Yok;
            }
            foreach (var p in a[8].Split(',')) { if (p.Length == 0) continue; var r = new int[p.Length]; for (int i = 0; i < p.Length; i++) r[i] = B64.IndexOf(p[i]); v.cozum.Add(r); }
            if (a.Length > 9 && a[9].Length > 0) v.gizli = a[9]; return v;
        }
    }

    public enum VZHata { Yok, Kisa, SozlukteYok, Tekrar, GoncaKisa, KovanErken, ZambakKon, GeceKapali }

    public class VZHamle { public int[] yol; public string kelime; public int eskiAri; public List<int> cicek = new List<int>(), mum = new List<int>(); public List<int> joker = new List<int>(); public bool kanat; public int jokerGoz = -1; public char eskiHarf; }

    public class VZState
    {
        public readonly VZLevel L;
        public readonly char[] harf;
        public readonly bool[] dolu;       // bal dolu (kullanildi)
        public readonly bool[] kapali;     // mumla kapali
        public readonly VZOzel[] ozel;     // kalan cicekler
        public int ari, ucus, kalanCicek;
        public int sinir;
        public readonly List<VZHamle> gecmis = new List<VZHamle>();
        public readonly HashSet<string> kullanilan = new HashSet<string>();
        public readonly bool kovanli;

        public VZState(VZLevel l)
        {
            L = l; harf = (char[])l.harf.Clone(); dolu = new bool[l.N]; kapali = new bool[l.N]; ozel = (VZOzel[])l.ozel.Clone();
            ari = l.start; dolu[ari] = true; sinir = l.limit;
            for (int i = 0; i < l.N; i++) { kapali[i] = l.cell[i] == VZCell.Mum; if (VZLevel.CicekMi(ozel[i])) kalanCicek++; if (ozel[i] == VZOzel.Kovan) kovanli = true; }
        }
        VZState(VZState o)
        {
            L = o.L; harf = (char[])o.harf.Clone(); dolu = (bool[])o.dolu.Clone(); kapali = (bool[])o.kapali.Clone(); ozel = (VZOzel[])o.ozel.Clone();
            ari = o.ari; ucus = o.ucus; kalanCicek = o.kalanCicek; sinir = o.sinir; kovanli = o.kovanli; kullanilan = new HashSet<string>(o.kullanilan);
        }
        public VZState Kopya() => new VZState(this);

        public bool Kazandi => kalanCicek == 0 && (!kovanli || L.ozel[ari] == VZOzel.Kovan);
        public int Kalan => sinir - ucus;
        public bool Bitti => !Kazandi && Kalan <= 0;

        // sivri tepeli altigen, tek satirlar yarim goz sagda
        static readonly int[,] D0 = { { 1, 0 }, { -1, 0 }, { 0, -1 }, { -1, -1 }, { 0, 1 }, { -1, 1 } };
        static readonly int[,] D1 = { { 1, 0 }, { -1, 0 }, { 1, -1 }, { 0, -1 }, { 1, 1 }, { 0, 1 } };
        public static int Komsu(int w, int h, int i, int k)
        {
            int x = i % w, y = i / w; var d = (y & 1) == 0 ? D0 : D1;
            int nx = x + d[k, 0], ny = y + d[k, 1];
            return nx < 0 || ny < 0 || nx >= w || ny >= h ? -1 : ny * w + nx;
        }
        public bool GeceAcik => (ucus & 1) == 1;   // siradaki ucus 2., 4., 6. ... ise aksamsefasi acik
        public bool KomsuMu(int a, int b) { for (int k = 0; k < 6; k++) if (Komsu(L.w, L.h, a, k) == b) return true; return false; }
        public bool Gecilir(int i) => i >= 0 && L.cell[i] != VZCell.Yok && !dolu[i] && !kapali[i];
        // kovan, butun cicekler toplanmadan yolun icinden gecilemez
        public char BasHarf => VZHarf.Bas(harf[ari]);

        // yoldan kelimeyi cozer (joker '*' icin en iyi eslesme); bos = sozlukte yok
        public string Kelime(IList<int> yol, VZSozluk d)
        {
            var sb = new StringBuilder();
            string best = null; bool jokerli = false;
            for (int i = 1; i < yol.Count; i++) if (harf[yol[i]] == '*') jokerli = true;
            if (!jokerli) { for (int i = 0; i < yol.Count; i++) sb.Append(i == 0 ? BasHarf : harf[yol[i]]); return d.Has(sb.ToString()) ? sb.ToString() : null; }
            Ara(yol, 0, sb, d, 0, ref best);
            return best;
        }
        void Ara(IList<int> yol, int k, StringBuilder sb, VZSozluk d, int lo, ref string best)
        {
            if (best != null) return;
            if (k == yol.Count) { var s = sb.ToString(); if (d.Has(s) && !kullanilan.Contains(s)) best = s; return; }
            char c = k == 0 ? BasHarf : harf[yol[k]];
            if (c != '*')
            {
                sb.Append(c); int p = d.Prefix(sb, lo); if (p >= 0) Ara(yol, k + 1, sb, d, p, ref best); sb.Length--; return;
            }
            foreach (char j in VZDil.Harfler)
            {
                sb.Append(j); int p = d.Prefix(sb, lo); if (p >= 0) Ara(yol, k + 1, sb, d, p, ref best); sb.Length--; if (best != null) return;
            }
        }

        public string Ham(IList<int> yol) { var sb = new StringBuilder(); for (int i = 0; i < yol.Count; i++) sb.Append(i == 0 ? BasHarf : harf[yol[i]]); return sb.ToString(); }

        public VZHata Denetle(IList<int> yol, VZSozluk d, out string kelime)
        {
            kelime = null;
            if (yol.Count < 3) return VZHata.Kisa;
            kelime = Kelime(yol, d);
            if (kelime == null) return VZHata.SozlukteYok;
            if (kullanilan.Contains(kelime)) return VZHata.Tekrar;
            int cic = 0; int kov = -1;
            for (int i = 1; i < yol.Count; i++)
            {
                if (ozel[yol[i]] == VZOzel.Gonca && yol.Count < 5) return VZHata.GoncaKisa;
                if (ozel[yol[i]] == VZOzel.Zambak && i != yol.Count - 1) return VZHata.ZambakKon;
                if (ozel[yol[i]] == VZOzel.Gece && !GeceAcik) return VZHata.GeceKapali;
                if (VZLevel.CicekMi(ozel[yol[i]])) cic++;
                if (ozel[yol[i]] == VZOzel.Kovan) kov = i;
            }
            if (kov >= 0 && (kov != yol.Count - 1 || cic != kalanCicek)) return VZHata.KovanErken;
            return VZHata.Yok;
        }

        public VZHamle Uc(IList<int> yol, string kelime)
        {
            var h = new VZHamle { yol = new int[yol.Count], kelime = kelime, eskiAri = ari };
            for (int i = 0; i < yol.Count; i++) h.yol[i] = yol[i];
            for (int i = 1; i < yol.Count; i++)
            {
                int c = yol[i];
                if (harf[c] == '*') { h.joker.Add(c); harf[c] = kelime[i]; }
                dolu[c] = true;
                if (VZLevel.CicekMi(ozel[c])) { h.cicek.Add(c); ozel[c] = VZOzel.Yok; kalanCicek--; }
                for (int k = 0; k < 6; k++) { int n = Komsu(L.w, L.h, c, k); if (n >= 0 && kapali[n]) { kapali[n] = false; h.mum.Add(n); } }
            }
            ari = yol[yol.Count - 1]; ucus++; kullanilan.Add(kelime); gecmis.Add(h);
            return h;
        }
        // kanat: ari bos bir goze ucus harcamadan konar
        public VZHamle Kanat(int hedef)
        {
            var h = new VZHamle { yol = new[] { ari, hedef }, eskiAri = ari, kanat = true };
            if (harf[hedef] == '*') return null;
            dolu[hedef] = true;
            if (VZLevel.CicekMi(ozel[hedef])) { h.cicek.Add(hedef); ozel[hedef] = VZOzel.Yok; kalanCicek--; }
            for (int k = 0; k < 6; k++) { int n = Komsu(L.w, L.h, hedef, k); if (n >= 0 && kapali[n]) { kapali[n] = false; h.mum.Add(n); } }
            ari = hedef; gecmis.Add(h); return h;
        }
        public VZHamle Joker(int hedef)
        {
            var h = new VZHamle { yol = new[] { hedef }, eskiAri = ari, jokerGoz = hedef, eskiHarf = harf[hedef] };
            harf[hedef] = '*'; gecmis.Add(h); return h;
        }
        // geri al: joker yerlestirme geri alinmaz sayilmaz, o da geri doner
        public VZHamle Geri()
        {
            if (gecmis.Count == 0) return null;
            var h = gecmis[gecmis.Count - 1]; gecmis.RemoveAt(gecmis.Count - 1);
            if (h.jokerGoz >= 0) { harf[h.jokerGoz] = h.eskiHarf; return h; }
            for (int i = 1; i < h.yol.Length; i++) dolu[h.yol[i]] = false;
            foreach (int c in h.cicek) { ozel[c] = L.ozel[c]; kalanCicek++; }
            foreach (int c in h.mum) kapali[c] = true;
            foreach (int c in h.joker) harf[c] = '*';
            ari = h.eskiAri; if (!h.kanat) { ucus--; kullanilan.Remove(h.kelime); }
            return h;
        }

        // ---- kelime arama ----
        public List<int[]> Kelimeler(VZSozluk d, int azami = 100000, int enUzun = 10)
        {
            var res = new List<int[]>(); var yol = new List<int> { ari }; var sb = new StringBuilder(); sb.Append(BasHarf);
            var gez = new bool[L.N]; gez[ari] = true;
            int p = d.Prefix(sb); if (p >= 0) Dal(d, p, yol, sb, gez, res, azami, enUzun);
            return res;
        }
        void Dal(VZSozluk d, int lo, List<int> yol, StringBuilder sb, bool[] gez, List<int[]> res, int azami, int enUzun)
        {
            if (res.Count >= azami) return;
            if (yol.Count >= 3 && d.Has(sb.ToString()) && Denetle(yol, d, out _) == VZHata.Yok) res.Add(yol.ToArray());
            if (yol.Count >= enUzun) return;
            int son = yol[yol.Count - 1];
            for (int k = 0; k < 6; k++)
            {
                int n = Komsu(L.w, L.h, son, k);
                if (n < 0 || gez[n] || !Gecilir(n)) continue;
                if (ozel[son] == VZOzel.Kovan || ozel[son] == VZOzel.Zambak) continue;
                gez[n] = true; yol.Add(n);
                if (harf[n] != '*') { sb.Append(harf[n]); int p = d.Prefix(sb, lo); if (p >= 0) Dal(d, p, yol, sb, gez, res, azami, enUzun); sb.Length--; }
                else foreach (char j in VZDil.Harfler) { sb.Append(j); int p = d.Prefix(sb, lo); if (p >= 0) Dal(d, p, yol, sb, gez, res, azami, enUzun); sb.Length--; }
                yol.RemoveAt(yol.Count - 1); gez[n] = false;
            }
        }
        public bool KelimeVar(VZSozluk d) => Kelimeler(d, 1).Count > 0;

        int UzaklikPuani()   // kalan ciceklere toplam altigen uzakligi (isin aramasi degerlendirmesi)
        {
            int t = 0, ax, ay; Eksen(ari, out ax, out ay);
            for (int i = 0; i < L.N; i++)
                if (VZLevel.CicekMi(ozel[i]))
                {
                    Eksen(i, out int bx, out int by); int dx = bx - ax, dy = by - ay;
                    t += (Math.Abs(dx) + Math.Abs(dy) + Math.Abs(dx + dy)) / 2;
                    int acik = 0; for (int k = 0; k < 6; k++) if (Gecilir(Komsu(L.w, L.h, i, k))) acik++;
                    if (acik == 0) t += 30; else if (acik == 1) t += 4;
                }
            return t;
        }
        void Eksen(int i, out int q, out int r) { r = i / L.w; q = i % L.w - (r - (r & 1)) / 2; }

        // isin aramasi: verilen sozlukle en az ucusla bitiren yol (null = bulunamadi)
        public List<int[]> Coz(VZSozluk d, int isin, int enFazlaUcus, int dalKelime = 60)
        {
            var kume = new List<Dugum> { new Dugum { s = Kopya() } };
            if (Kazandi) return new List<int[]>();
            for (int adim = 0; adim < enFazlaUcus; adim++)
            {
                var yeni = new List<Dugum>();
                foreach (var u in kume)
                {
                    var ks = u.s.Kelimeler(d, 4000);
                    var aday = new List<Dugum>();
                    var gorulen = new HashSet<long>();
                    foreach (var y in ks)
                    {
                        int c = 0; foreach (int i in y) if (VZLevel.CicekMi(u.s.ozel[i])) c++;
                        long imza = y[y.Length - 1] * 1000003L; foreach (int i in y) imza ^= (i + 1L) * (i + 77L) * 2654435761L;
                        if (!gorulen.Add(imza)) continue;
                        aday.Add(new Dugum { yol = y, puan = -100 * c + y.Length });
                    }
                    aday.Sort((a, b) => a.puan.CompareTo(b.puan));
                    int say = 0;
                    foreach (var a in aday)
                    {
                        if (say++ >= dalKelime) break;
                        var s2 = u.s.Kopya(); s2.Uc(a.yol, s2.Kelime(a.yol, d));
                        var n = new Dugum { s = s2, onceki = u, yol = a.yol };
                        if (s2.Kazandi) { var r = new List<int[]>(); for (var q = n; q.onceki != null; q = q.onceki) r.Insert(0, q.yol); return r; }
                        n.puan = s2.kalanCicek * 14 + s2.UzaklikPuani() + a.yol.Length * 0.3;
                        yeni.Add(n);
                    }
                }
                if (yeni.Count == 0) return null;
                yeni.Sort((a, b) => a.puan.CompareTo(b.puan));
                if (yeni.Count > isin) yeni.RemoveRange(isin, yeni.Count - isin);
                kume = yeni;
            }
            return null;
        }
        class Dugum { public VZState s; public Dugum onceki; public int[] yol; public double puan; }

        // yildiz: par ve alti 3, sinirin yarisina kadar 2
        public static int Yildiz(int ucus, int par, int limit) => ucus <= par ? 3 : ucus <= par + Math.Max(1, (limit - par) / 2) ? 2 : 1;
    }

    public static class VZDil
    {
        public const string TR = "AEİKLRNIMTSUYDÜOBŞÇZGHPCVÖFĞJ";
        public const string EN = "EARIOTNSLCUDPMHGBFYWKVXZJQ";
        public static string Kod = "tr";
        public const string DE = "ENIRSTAHDULCGMOBWFKZPVÜÄÖJYXQ";
        public const string ES = "AEOSRNIDLCTUMPBGVYQHFZJÑXKWÜ";
        public static string Harfler => Kod == "tr" ? TR : Kod == "de" ? DE : Kod == "es" ? ES : EN;
    }
}
