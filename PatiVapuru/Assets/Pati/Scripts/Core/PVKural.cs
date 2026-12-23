using System;
using System.Collections.Generic;
using System.Text;

namespace PatiVapuru
{
    // Pati Vapuru kurallari (Unity'siz; bolum uretici ve oyun ayni kodu kullanir).
    // Bogaz halkasi: vapur sirayla butun iskelelerden gecer (0 = sag alt ... sag ust, sol ust ... sol alt), her iskelede kuyrugun ONUNDEKI
    // kendi renginden kedileri alir. Dolunca duduk calip gider; dolmadan tur biterse baglama yerine doner. Yer yoksa bolum kaybedilir.
    // Her hamle aninda ve kesin cozulur (gercek zamanli bir etken yok); goruntu bu sonucu oynatir.
    public struct Kedi
    {
        public byte renk; public byte tur;      // tur: 0 normal, 1 semsiyeli (rengi one gelince gorunur), 2 uykucu (one geldiyse duduk sesiyle uyanir), 3 kardes (ilk) + 4 kardes (ikinci): ayrilmazlar, vapurda ikisine birden yer yoksa binmezler
        public Kedi(int r, int t = 0) { renk = (byte)r; tur = (byte)t; }
    }
    public class Vapur
    {
        public byte renk, renk2; public byte kap, dolu, dolu2; public bool ortulu, cift; public byte halat; public short id;
        // cift: iki renkli vapur; kap koltugun yarisi renk, yarisi renk2
        public int Yer(int r) => cift ? ((r == renk ? kap / 2 - dolu : 0) + (r == renk2 && renk2 != renk ? kap / 2 - dolu2 : 0)) : (r == renk ? kap - dolu : 0);
        public bool Tam => dolu + dolu2 >= kap;
        public int Bos => kap - dolu - dolu2;
        public void Bindir(int r) { if (cift && r == renk2) dolu2++; else dolu++; }
        public Vapur Kopya() => (Vapur)MemberwiseClone();
    }
    public class Iskele { public Kedi[] kuyruk; public int turnike; public bool sis; }
    public class Bolum
    {
        public Iskele[] iskele; public Vapur[][] serit; public int yuva = 5; public int zorluk;   // zorluk: 0 normal, 1 zor, 2 cok zor
        public int KediSayisi { get { int t = 0; foreach (var i in iskele) t += i.kuyruk.Length; return t; } }
        public int VapurSayisi { get { int t = 0; foreach (var s in serit) t += s.Length; return t; } }

        // metin: zorluk;yuva;iskele,iskele..;serit/serit..   kedi: a-j normal, A-J semsiyeli, zX uykucu, yXX kardes cifti. iskele oneki: #3: turnike, ~ sis. vapur: a6  ortulu A6  cift ab6  halat a6!1
        public string Yaz()
        {
            var s = new StringBuilder(); s.Append(zorluk).Append(';').Append(yuva).Append(';');
            for (int i = 0; i < iskele.Length; i++)
            {
                if (i > 0) s.Append(','); var k = iskele[i]; if (k.turnike > 0) s.Append('#').Append(k.turnike).Append(':'); if (k.sis) s.Append('~');
                foreach (var c in k.kuyruk) { if (c.tur == 2) s.Append('z'); if (c.tur == 3) s.Append('y'); s.Append((char)((c.tur == 1 ? 'A' : 'a') + c.renk)); }
            }
            s.Append(';');
            for (int i = 0; i < serit.Length; i++)
            {
                if (i > 0) s.Append('/');
                for (int j = 0; j < serit[i].Length; j++) { var v = serit[i][j]; if (j > 0) s.Append(' '); s.Append((char)((v.ortulu ? 'A' : 'a') + v.renk)); if (v.cift) s.Append((char)('a' + v.renk2)); s.Append(v.kap); if (v.halat > 0) s.Append('!').Append(v.halat); }
            }
            return s.ToString();
        }
        public static Bolum Oku(string t)
        {
            var p = t.Trim().Split(';'); var b = new Bolum { zorluk = int.Parse(p[0]), yuva = int.Parse(p[1]) }; var ik = p[2].Split(','); b.iskele = new Iskele[ik.Length];
            for (int i = 0; i < ik.Length; i++)
            {
                var k = new Iskele(); string s = ik[i]; int o = 0; if (s.Length > 0 && s[0] == '#') { int c = s.IndexOf(':'); k.turnike = int.Parse(s.Substring(1, c - 1)); o = c + 1; } if (o < s.Length && s[o] == '~') { k.sis = true; o++; }
                var l = new List<Kedi>(); for (; o < s.Length; o++) { if (s[o] == 'z') { o++; l.Add(new Kedi(s[o] - 'a', 2)); } else if (s[o] == 'y') { o++; l.Add(new Kedi(s[o] - 'a', 3)); o++; l.Add(new Kedi(s[o] - 'a', 4)); } else if (s[o] < 'a') l.Add(new Kedi(s[o] - 'A', 1)); else l.Add(new Kedi(s[o] - 'a')); }
                k.kuyruk = l.ToArray(); b.iskele[i] = k;
            }
            var sr = p[3].Split('/'); b.serit = new Vapur[sr.Length][]; short id = 0;
            for (int i = 0; i < sr.Length; i++)
            {
                var vs = sr[i].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); b.serit[i] = new Vapur[vs.Length];
                for (int j = 0; j < vs.Length; j++)
                {
                    string s = vs[j]; var v = new Vapur { id = id++ }; v.ortulu = s[0] < 'a'; v.renk = (byte)(s[0] - (v.ortulu ? 'A' : 'a')); int o = 1; if (s[1] >= 'a') { v.cift = true; v.renk2 = (byte)(s[1] - 'a'); o = 2; }
                    int u = s.IndexOf('!'); v.kap = byte.Parse(u < 0 ? s.Substring(o) : s.Substring(o, u - o)); if (u >= 0) v.halat = byte.Parse(s.Substring(u + 1)); b.serit[i][j] = v;
                }
            }
            return b;
        }
    }

    // Bir vapurun turunun kaydi: goruntu bunu sirayla oynatir.
    public struct Ugrak { public int iskele, alinan; public bool doldu; }   // alinan: bu iskelede binen kedi
    public class Sefer
    {
        public Vapur vapur; public int seritNo = -1, yuvaNo = -1; public List<Ugrak> ugrak = new List<Ugrak>(); public bool doldu, battiMi; public int donusYuva = -1;
        public int Toplam { get { int t = 0; foreach (var u in ugrak) t += u.alinan; return t; } }
        public List<int> uyanan = new List<int>(), acilan = new List<int>(), etki = new List<int>(), dar = new List<int>(), ayrilan = new List<int>();   // etki: bu seferin dudugunden etkilenen iskeleler; dar: tek yer kaldigi icin binmeyen kardesler; ayrilan: kaptan duduguyle ayri oturmaya razi olanlar
    }

    public class Durum
    {
        public Bolum B; public int[] bas; public int[] turnike; public bool[] uyanik; public int[] seritBas; public Vapur[] yuva; public int kalkan; public bool kaybetti;
        public Vapur[][] serit;      // karistirma icin kopya
        public Durum(Bolum b)
        {
            B = b; int n = b.iskele.Length; bas = new int[n]; turnike = new int[n]; uyanik = new bool[n]; for (int i = 0; i < n; i++) turnike[i] = b.iskele[i].turnike;
            seritBas = new int[b.serit.Length]; yuva = new Vapur[b.yuva]; serit = new Vapur[b.serit.Length][];
            for (int i = 0; i < serit.Length; i++) { serit[i] = new Vapur[b.serit[i].Length]; for (int j = 0; j < serit[i].Length; j++) serit[i][j] = b.serit[i][j].Kopya(); }
        }
        Durum() { }
        public Durum Kopya()
        {
            var d = new Durum { B = B, bas = (int[])bas.Clone(), turnike = (int[])turnike.Clone(), uyanik = (bool[])uyanik.Clone(), seritBas = (int[])seritBas.Clone(), kalkan = kalkan, kaybetti = kaybetti, yuva = new Vapur[yuva.Length], serit = serit };
            for (int i = 0; i < yuva.Length; i++) d.yuva[i] = yuva[i]?.Kopya(); return d;
        }
        public Vapur Ust(int s) => seritBas[s] < serit[s].Length ? serit[s][seritBas[s]] : null;
        public int KalanKedi { get { int t = 0; for (int i = 0; i < bas.Length; i++) t += B.iskele[i].kuyruk.Length - bas[i]; return t; } }
        public bool Kazandi => KalanKedi == 0 && !kaybetti;
        public int BosYuva { get { int t = 0; foreach (var y in yuva) if (y == null) t++; return t; } }
        public bool OnVar(int i, out Kedi k) { var q = B.iskele[i].kuyruk; if (bas[i] < q.Length) { k = q[bas[i]]; return true; } k = default; return false; }
        public bool Binebilir(int i, int renk) => turnike[i] == 0 && OnVar(i, out var k) && k.renk == renk && (k.tur != 2 || uyanik[i]);

        // halatli es: ayni halat numarali diger vapur baska bir seridin de basindaysa birlikte kalkarlar
        public bool SeritHazir(int s, out int es)
        {
            es = -1; var v = Ust(s); if (v == null || kaybetti) return false; if (v.halat == 0) return true;
            for (int i = 0; i < serit.Length; i++) if (i != s) { var u = Ust(i); if (u != null && u.halat == v.halat) { es = i; return true; } }
            // es daha once kalkmis olamaz (birlikte kalkarlar); listede hic yoksa serbest
            for (int i = 0; i < serit.Length; i++) for (int j = seritBas[i]; j < serit[i].Length; j++) if (serit[i][j] != v && serit[i][j].halat == v.halat) return false;
            return true;
        }

        // seritten kaldir: halatliysa iki sefer dondurur
        public List<Sefer> SeritKaldir(int s, bool zorla = false, int sira = 0)
        {
            var l = new List<Sefer>(2); int es = -1; if (!zorla && !SeritHazir(s, out es)) return l;
            l.Add(Yurut(Cek(s, sira), s, -1)); if (es >= 0 && !kaybetti) l.Add(Yurut(Cek(es, 0), es, -1)); return l;
        }
        Vapur Cek(int s, int sira)
        {
            int i = seritBas[s] + sira; var v = serit[s][i].Kopya();
            if (sira > 0) { serit = (Vapur[][])serit.Clone(); serit[s] = (Vapur[])serit[s].Clone(); for (int j = i; j > seritBas[s]; j--) serit[s][j] = serit[s][j - 1]; serit[s][seritBas[s]] = v; }
            seritBas[s]++; v.ortulu = false; v.halat = 0; return v;
        }
        public Sefer YuvaKaldir(int y) { var v = yuva[y]; if (v == null || kaybetti) return null; yuva[y] = null; return Yurut(v, -1, y); }

        Sefer Yurut(Vapur v, int s, int y)
        {
            var r = new Sefer { vapur = v, seritNo = s, yuvaNo = y };
            for (int i = 0; i < bas.Length && !r.doldu; i++)
            {
                int n = 0; while (!v.Tam && OnVar(i, out var k) && v.Yer(k.renk) > 0 && Binebilir(i, k.renk))
                {
                    int a = k.tur == 3 ? 2 : 1; if (v.Yer(k.renk) < a) { r.dar.Add(i); break; }   // kardesler: ikisine birden yer yok
                    for (int q = 0; q < a; q++) v.Bindir(k.renk); bas[i] += a; uyanik[i] = false; n += a;
                }
                if (n > 0) { if (v.Tam) { r.doldu = true; } r.ugrak.Add(new Ugrak { iskele = i, alinan = n, doldu = r.doldu }); }
            }
            if (r.doldu) Kalkis(r);
            else
            {
                for (int i = 0; i < yuva.Length; i++) if (yuva[i] == null) { yuva[i] = v; r.donusYuva = i; break; }
                if (r.donusYuva < 0) { r.battiMi = true; kaybetti = true; }
            }
            return r;
        }

        void Kalkis(Sefer r)   // dolu vapur dudugu: turnikeler bir azalir, ondeki uykucular uyanir
        {
            kalkan++;
            for (int i = 0; i < bas.Length; i++)
            {
                bool et = false; if (turnike[i] > 0) { turnike[i]--; r.acilan.Add(i); et = true; }
                if (OnVar(i, out var k) && k.tur == 2 && !uyanik[i] && turnike[i] == 0) { uyanik[i] = true; r.uyanan.Add(i); et = true; }
                if (et) r.etki.Add(i);
            }
        }

        public Sefer KaptanDuduk()
        {
            var r = new Sefer(); Kalkis(r); kalkan--;
            for (int i = 0; i < bas.Length; i++) if (turnike[i] == 0 && OnVar(i, out var k) && k.tur == 3) { KuyruklariAyir(); Ayir(i, bas[i]); r.ayrilan.Add(i); if (!r.etki.Contains(i)) r.etki.Add(i); }   // baska hamle yok: ondeki kardesler ayri oturur
            return r;
        }
        // kardes ciftini cozer (mut: ciftten biri)
        void Ayir(int i, int mut) { var q = (Kedi[])B.iskele[i].kuyruk.Clone(); B.iskele[i].kuyruk = q; int a = q[mut].tur == 4 ? mut - 1 : mut; q[a].tur = 0; if (a + 1 < q.Length) q[a + 1].tur = 0; }
        // ---- yardimcilar ----
        public void Devam(Sefer batan) { if (!kaybetti) return; YuvaEkle(); yuva[yuva.Length - 1] = batan.vapur; batan.donusYuva = yuva.Length - 1; batan.battiMi = false; kaybetti = false; }
        void KuyruklariAyir() { if (kuyrukKopya) return; kuyrukKopya = true; var b = new Bolum { serit = B.serit, yuva = B.yuva, zorluk = B.zorluk, iskele = new Iskele[B.iskele.Length] }; for (int i = 0; i < b.iskele.Length; i++) b.iskele[i] = new Iskele { kuyruk = B.iskele[i].kuyruk, sis = B.iskele[i].sis, turnike = B.iskele[i].turnike }; B = b; }
        bool kuyrukKopya;
        // balik kovasi: secilen vapurun bos koltuklarini kuyrugun neresinde olursa olsun kendi renginden kedilerle doldurur. donen: (iskele, onden kacinci) - siralar tek tek cikarilirken gecerlidir
        public Sefer Doldur(int serit_, int yuva_, List<KeyValuePair<int, int>> cikan)
        {
            Vapur v; if (yuva_ >= 0) { v = yuva[yuva_]; if (v == null) return null; yuva[yuva_] = null; } else { if (Ust(serit_) == null) return null; v = Cek(serit_, 0); }
            KuyruklariAyir(); var r = new Sefer { vapur = v, seritNo = serit_, yuvaNo = yuva_, doldu = true };
            for (int d = 0; d < 64 && !v.Tam; d++) for (int i = 0; i < bas.Length && !v.Tam; i++)
                {
                    int mut = bas[i] + d - cikanSay(cikan, i); if (mut < bas[i]) continue; var q = B.iskele[i].kuyruk; if (mut >= q.Length) continue; var k = q[mut]; if (v.Yer(k.renk) <= 0) continue;
                    if (k.tur >= 3) { Ayir(i, mut); q = B.iskele[i].kuyruk; } v.Bindir(k.renk); cikan.Add(new KeyValuePair<int, int>(i, mut - bas[i])); var y = new Kedi[q.Length - 1]; Array.Copy(q, y, mut); Array.Copy(q, mut + 1, y, mut, q.Length - mut - 1); B.iskele[i].kuyruk = y; if (mut == bas[i]) uyanik[i] = false;
                }
            Kalkis(r); return r;
        }
        static int cikanSay(List<KeyValuePair<int, int>> l, int i) { int t = 0; foreach (var x in l) if (x.Key == i) t++; return t; }
        // lodos: siradaki vapurlari yeniden dizer; denenen dizilislerden ise yarayani secer
        public void Karistir(Random r)
        {
            var hep = new List<Vapur>(); for (int i = 0; i < serit.Length; i++) for (int j = seritBas[i]; j < serit[i].Length; j++) { var v = serit[i][j].Kopya(); v.halat = 0; hep.Add(v); }
            Vapur[][] en = null; double enP = -1e9; for (int t = 0; t < 40; t++)
            {
                for (int i = hep.Count - 1; i > 0; i--) { int j = r.Next(i + 1); var x = hep[i]; hep[i] = hep[j]; hep[j] = x; }
                var y = new Vapur[serit.Length][]; int o = 0; for (int i = 0; i < y.Length; i++) { y[i] = new Vapur[serit[i].Length - seritBas[i]]; for (int j = 0; j < y[i].Length; j++) y[i][j] = hep[o++]; }
                var d = Kopya(); d.serit = y; d.seritBas = new int[y.Length]; double p = 0; for (int i = 0; i < y.Length; i++) if (y[i].Length > 0) { int n = d.Dene(i, -1, out bool dol, out bool bat); p += n + (dol ? 5 : 0) - (bat ? 4 : 0); } if (p > enP) { enP = p; en = y; }
            }
            serit = en; seritBas = new int[en.Length];
        }

        // simulasyon: bu hamle kac kedi alir, dolar mi
        public int Dene(int serit_, int yuva_, out bool dolar, out bool batar)
        {
            var d = Kopya(); int t = 0; dolar = batar = false;
            if (yuva_ >= 0) { var r = d.YuvaKaldir(yuva_); if (r == null) return 0; dolar = r.doldu; batar = r.battiMi; return r.Toplam; }
            foreach (var r in d.SeritKaldir(serit_)) { t += r.Toplam; dolar |= r.doldu; batar |= r.battiMi; }
            return t;
        }
        public void YuvaEkle() { Array.Resize(ref yuva, yuva.Length + 1); }
    }

    // Hamle: i >= 0 serit, i < 0 yuva (-1-i)
    public static class Cozucu
    {
        static string Anahtar(Durum d)
        {
            var s = new StringBuilder(64); foreach (var b in d.bas) s.Append((char)(b + 33)); s.Append('|'); foreach (var b in d.seritBas) s.Append((char)(b + 33)); s.Append('|');
            var l = new List<string>(); foreach (var y in d.yuva) if (y != null) l.Add(y.id + "." + y.dolu + "." + y.dolu2); l.Sort(StringComparer.Ordinal); foreach (var x in l) s.Append(x).Append(' '); foreach (var u in d.uyanik) s.Append(u ? '1' : '0'); return s.ToString();
        }
        public static List<int> Hamleler(Durum d)
        {
            var l = new List<int>(); for (int y = 0; y < d.yuva.Length; y++) if (d.yuva[y] != null) l.Add(-1 - y); for (int s = 0; s < d.serit.Length; s++) if (d.SeritHazir(s, out int es) && (es < 0 || es > s)) l.Add(s); return l;
        }
        public static void Oyna(Durum d, int h) { if (h < 0) d.YuvaKaldir(-1 - h); else d.SeritKaldir(h); }

        // derinlik oncelikli arama; hamleleri sezgiyle siralar. butce: en cok dugum
        public static List<int> Coz(Durum bas, int butce = 20000, Random r = null)
        {
            var yol = new List<int>(); var gor = new HashSet<string>(); int n = 0;
            bool Ara(Durum d)
            {
                if (d.Kazandi) return true; if (d.kaybetti || n++ > butce || !gor.Add(Anahtar(d))) return false;
                var ad = new List<KeyValuePair<double, int>>(); var dl = new Dictionary<int, Durum>();
                foreach (int h in Hamleler(d))
                {
                    int on = d.KalanKedi; var e = d.Kopya(); Oyna(e, h); if (e.kaybetti) continue; int al = on - e.KalanKedi; if (h < 0 && al == 0) continue;
                    double p = al + (e.kalkan - d.kalkan) * 6 - (d.BosYuva - e.BosYuva) * 3 + (r != null ? r.NextDouble() * 2 : 0); ad.Add(new KeyValuePair<double, int>(-p, h)); dl[h] = e;
                }
                ad.Sort((a, b) => a.Key.CompareTo(b.Key));
                foreach (var a in ad) { yol.Add(a.Value); if (Ara(dl[a.Value])) return true; yol.RemoveAt(yol.Count - 1); if (n > butce) return false; }
                return false;
            }
            return Ara(bas.Kopya()) ? yol : null;
        }

        // insan benzeri oyuncu: gordugu en iyi hamleyi oynar, ara sira yanilir; bir adim ileriyi kismen gorur
        public static bool InsanOyna(Durum bas, Random r, double dikkat, out int kalan, out int enDolu)
        {
            var d = bas.Kopya(); int tur = 0; enDolu = 0;
            while (!d.Kazandi && !d.kaybetti && tur++ < 400)
            {
                double en = -1e9; int sec = int.MinValue; int on = d.KalanKedi;
                foreach (int h in Hamleler(d))
                {
                    var e = d.Kopya(); Oyna(e, h); int al = on - e.KalanKedi; double p;
                    if (h < 0 && al == 0) continue;
                    if (e.kaybetti) p = -100; else
                    {
                        p = al + (e.kalkan - d.kalkan) * 5 - Math.Max(0, d.BosYuva - e.BosYuva) * (2 + 6.0 / (1 + e.BosYuva));
                        if (r.NextDouble() < dikkat) { double iyi = -9; int on2 = e.KalanKedi; foreach (int h2 in Hamleler(e)) { var f = e.Kopya(); Oyna(f, h2); if (f.kaybetti) continue; double q = on2 - f.KalanKedi + (f.kalkan - e.kalkan) * 5 - Math.Max(0, e.BosYuva - f.BosYuva) * 3; if (q > iyi) iyi = q; } p += iyi * 0.6; }
                    }
                    p += (r.NextDouble() + r.NextDouble() - 1) * 5; if (p > en) { en = p; sec = h; }
                }
                if (sec == int.MinValue) break; Oyna(d, sec); enDolu = Math.Max(enDolu, d.yuva.Length - d.BosYuva);
            }
            kalan = d.KalanKedi; return d.Kazandi;
        }
        public static double Oran(Bolum b, int n, int tohum, double dikkat = 0.5) { int k = 0; var d = new Durum(b); for (int i = 0; i < n; i++) if (InsanOyna(d, new Random(tohum * 1000 + i), dikkat, out _, out _)) k++; return k / (double)n; }
    }
}
