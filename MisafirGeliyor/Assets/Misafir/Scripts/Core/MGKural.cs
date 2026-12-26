using System;
using System.Collections.Generic;

namespace MisafirGeliyor
{
    // Kurallar (Unity'siz; bolum ureticisi de bu dosyayi kullanir).
    // Yuva: yigindaki bir yer (konum, donus, ustundekiler). Yuvanin icindeki esya: tip + renk. Ustunde kimse kalmayan yuva serbesttir.
    // Serbest esyaya dokun: tipi acik sepetlerden birinde isteniyorsa oraya, yoksa dolaba gider. Sepet dolunca siradaki gelir ve dolaptakileri kendi alir.
    // Dolap dolu, serbestlerden hicbiri sepete uymuyor ve bedava hamle de yoksa dolap patlar. Dolu dolaba yeni esya konmaz (hamle reddedilir, ceza yok).
    public enum MGOzel : byte { Yok = 0, Toz = 1, Bagli = 2, Kutu = 3, Hali = 4, Anahtar = 5, Valiz = 6 }

    public sealed class MGBolum
    {
        public int no, zorluk, oda, palet, goz = 6, acik = 3, misafir;
        public float[] poz;             // yuva basina 7: x y z qx qy qz qw
        public int[][] ust;             // yuva -> dogrudan ustundeki yuvalar
        public byte[] tip, renk, ozel;  // yuva basina
        public short[] bag;             // Bagli: es yuva
        public byte[] sTip, sAdet;      // sepet sirasi
        public int N => tip.Length; public int S => sTip.Length;

        // ---- ikili bicim (Resources/Levels/bolumler.bytes) ----
        public void Yaz(System.IO.BinaryWriter w)
        {
            w.Write((byte)zorluk); w.Write((byte)oda); w.Write((byte)palet); w.Write((byte)goz); w.Write((byte)acik); w.Write((byte)misafir); w.Write((byte)N); w.Write((byte)S);
            for (int i = 0; i < N; i++)
            {
                w.Write(tip[i]); w.Write((byte)(renk[i] | (ozel[i] << 4))); w.Write((short)bag[i]); for (int k = 0; k < 3; k++) w.Write((short)Math.Round(poz[i * 7 + k] * 2048)); for (int k = 3; k < 7; k++) w.Write((short)Math.Round(poz[i * 7 + k] * 32000));
                w.Write((byte)ust[i].Length); foreach (int u in ust[i]) w.Write((byte)u);
            }
            for (int i = 0; i < S; i++) { w.Write(sTip[i]); w.Write(sAdet[i]); }
        }
        public static MGBolum Oku(System.IO.BinaryReader r, int no)
        {
            var b = new MGBolum { no = no, zorluk = r.ReadByte(), oda = r.ReadByte(), palet = r.ReadByte(), goz = r.ReadByte(), acik = r.ReadByte(), misafir = r.ReadByte() }; int n = r.ReadByte(), s = r.ReadByte();
            b.poz = new float[n * 7]; b.ust = new int[n][]; b.tip = new byte[n]; b.renk = new byte[n]; b.ozel = new byte[n]; b.bag = new short[n]; b.sTip = new byte[s]; b.sAdet = new byte[s];
            for (int i = 0; i < n; i++)
            {
                b.tip[i] = r.ReadByte(); int ro = r.ReadByte(); b.renk[i] = (byte)(ro & 15); b.ozel[i] = (byte)(ro >> 4); b.bag[i] = r.ReadInt16(); for (int k = 0; k < 3; k++) b.poz[i * 7 + k] = r.ReadInt16() / 2048f; for (int k = 3; k < 7; k++) b.poz[i * 7 + k] = r.ReadInt16() / 32000f;
                int m = r.ReadByte(); b.ust[i] = new int[m]; for (int k = 0; k < m; k++) b.ust[i][k] = r.ReadByte();
            }
            for (int i = 0; i < s; i++) { b.sTip[i] = r.ReadByte(); b.sAdet[i] = r.ReadByte(); }
            return b;
        }
        public static bool Bedava(byte ozel) => ozel >= (byte)MGOzel.Kutu;
    }

    public enum MGSonucTur : byte { Sepete, Dolaba, SepetDoldu, SepetGeldi, DolaptanSepete, HaliAltinaKoy, HalidanSepete, Bedava, TozAlindi, Kazandi, Kaybetti }
    // yuva: esya; yer: acik sepet yeri (0..2); goz: dolap gozu; sira: sepetteki kacinci
    public struct MGSonuc { public MGSonucTur tur; public int yuva, yer, goz, sira; }

    public sealed class MGDurum
    {
        public readonly MGBolum B; public readonly bool[] gitti; public readonly int[] engel; public byte[] tip, renk; public bool[] toz; readonly int[][] alt;
        public int[] dolap; public readonly List<int> hali = new List<int>(); public readonly int[] sepet; public readonly int[] dolu; public int sirada, hamle, enDolu, biten, kalan; public bool kazandi, kaybetti;
        public MGDurum(MGBolum b)
        {
            B = b; int n = b.N; gitti = new bool[n]; engel = new int[n]; tip = (byte[])b.tip.Clone(); renk = (byte[])b.renk.Clone(); toz = new bool[n]; alt = new int[n][]; var L = new List<int>[n]; for (int i = 0; i < n; i++) L[i] = new List<int>();
            for (int i = 0; i < n; i++) { engel[i] = b.ust[i].Length; foreach (int u in b.ust[i]) L[u].Add(i); toz[i] = b.ozel[i] == (byte)MGOzel.Toz; if (!MGBolum.Bedava(b.ozel[i])) kalan++; } for (int i = 0; i < n; i++) alt[i] = L[i].ToArray();
            dolap = new int[b.goz]; for (int i = 0; i < dolap.Length; i++) dolap[i] = -1; sepet = new int[b.acik]; dolu = new int[b.acik]; for (int i = 0; i < b.acik; i++) sepet[i] = sirada < b.S ? sirada++ : -1;
        }
        MGDurum(MGDurum o)
        {
            B = o.B; gitti = (bool[])o.gitti.Clone(); engel = (int[])o.engel.Clone(); tip = o.tip; renk = o.renk; toz = (bool[])o.toz.Clone(); alt = o.alt; dolap = (int[])o.dolap.Clone(); hali.AddRange(o.hali); sepet = (int[])o.sepet.Clone(); dolu = (int[])o.dolu.Clone(); sirada = o.sirada; hamle = o.hamle; enDolu = o.enDolu; biten = o.biten; kalan = o.kalan; kazandi = o.kazandi; kaybetti = o.kaybetti;
        }
        public MGDurum Kopya() => new MGDurum(this);
        public int[] Alt(int i) => alt[i];
        public int Goz => dolap.Length; public int DolapDolu { get { int t = 0; foreach (int d in dolap) if (d >= 0) t++; return t; } }
        int BosGoz() { for (int i = 0; i < dolap.Length; i++) if (dolap[i] < 0) return i; return -1; }
        public void GozEkle(int n) { int e = dolap.Length; Array.Resize(ref dolap, e + n); for (int i = e; i < e + n; i++) dolap[i] = -1; }

        // bagli esyalarda ikisi de serbest olmali
        public bool Serbest(int i) => !gitti[i] && engel[i] == 0 && (B.ozel[i] != (byte)MGOzel.Bagli || engel[B.bag[i]] == 0);
        public bool BedavaMi(int i) => MGBolum.Bedava(B.ozel[i]);
        // tipi isteyen acik sepet: en dolusu
        public int SepetBul(byte t) { int en = -1; for (int k = 0; k < sepet.Length; k++) if (sepet[k] >= 0 && B.sTip[sepet[k]] == t && dolu[k] < B.sAdet[sepet[k]] && (en < 0 || dolu[k] > dolu[en])) en = k; return en; }
        // dokununca bir ilerleme olur mu (sepete gider, bedava ya da tozu alinir)
        public bool Uyar(int i) => Serbest(i) && (BedavaMi(i) || toz[i] || SepetBul(tip[i]) >= 0 && (B.ozel[i] != (byte)MGOzel.Bagli || Sigar(i)));
        bool Sigar(int i) { int a = SepetBul(tip[i]), g = 0; if (B.ozel[i] != (byte)MGOzel.Bagli) return a >= 0 || BosGoz() >= 0; int e = B.bag[i]; foreach (int d in dolap) if (d < 0) g++; int yer = 0; if (a >= 0) yer = B.sAdet[sepet[a]] - dolu[a]; if (tip[i] == tip[e]) return Math.Min(2, yer) + g >= 2; int b = SepetBul(tip[e]); return (a >= 0 ? 1 : 0) + (b >= 0 ? 1 : 0) + g >= 2; }
        public bool Konabilir(int i) => Serbest(i) && (BedavaMi(i) || toz[i] || Sigar(i));

        // true: hamle yapildi
        public bool Dokun(int i, List<MGSonuc> o)
        {
            if (kazandi || kaybetti || !Konabilir(i)) return false; hamle++;
            if (BedavaMi(i)) { Cikar(i); o?.Add(new MGSonuc { tur = MGSonucTur.Bedava, yuva = i }); }
            else if (toz[i]) { toz[i] = false; o?.Add(new MGSonuc { tur = MGSonucTur.TozAlindi, yuva = i }); }
            else { int e = B.ozel[i] == (byte)MGOzel.Bagli ? B.bag[i] : -1; Cikar(i); if (e >= 0) Cikar(e); Koy(i, o); if (e >= 0) Koy(e, o); }
            Bak(o); return true;
        }
        void Cikar(int i) { gitti[i] = true; if (!BedavaMi(i)) kalan--; foreach (int a in alt[i]) engel[a]--; }
        void Koy(int i, List<MGSonuc> o)
        {
            int k = SepetBul(tip[i]); if (k >= 0) { dolu[k]++; o?.Add(new MGSonuc { tur = MGSonucTur.Sepete, yuva = i, yer = k, sira = dolu[k] - 1 }); Doldu(k, o); return; }
            int g = BosGoz(); if (g < 0) { GozEkle(1); g = dolap.Length - 1; }      // Sigar() bunu engeller; guvenlik
            dolap[g] = i; enDolu = Math.Max(enDolu, DolapDolu); o?.Add(new MGSonuc { tur = MGSonucTur.Dolaba, yuva = i, goz = g });
        }
        void Doldu(int k, List<MGSonuc> o)
        {
            while (sepet[k] >= 0 && dolu[k] >= B.sAdet[sepet[k]])
            {
                biten++; o?.Add(new MGSonuc { tur = MGSonucTur.SepetDoldu, yer = k, sira = sepet[k] }); sepet[k] = sirada < B.S ? sirada++ : -1; dolu[k] = 0; if (sepet[k] < 0) return; o?.Add(new MGSonuc { tur = MGSonucTur.SepetGeldi, yer = k, sira = sepet[k] }); int t = B.sTip[sepet[k]], a = B.sAdet[sepet[k]];
                for (int g = 0; g < dolap.Length && dolu[k] < a; g++) if (dolap[g] >= 0 && tip[dolap[g]] == t) { int y = dolap[g]; dolap[g] = -1; dolu[k]++; o?.Add(new MGSonuc { tur = MGSonucTur.DolaptanSepete, yuva = y, yer = k, goz = g, sira = dolu[k] - 1 }); }
                for (int h = 0; h < hali.Count && dolu[k] < a; h++) if (tip[hali[h]] == t) { int y = hali[h]; hali.RemoveAt(h--); dolu[k]++; o?.Add(new MGSonuc { tur = MGSonucTur.HalidanSepete, yuva = y, yer = k, sira = dolu[k] - 1 }); }
            }
        }
        void Bak(List<MGSonuc> o)
        {
            if (biten >= B.S && kalan == 0) { kazandi = true; o?.Add(new MGSonuc { tur = MGSonucTur.Kazandi }); return; }
            if (BosGoz() >= 0) return; for (int i = 0; i < gitti.Length; i++) if (Konabilir(i)) return; kaybetti = true; o?.Add(new MGSonuc { tur = MGSonucTur.Kaybetti });
        }

        // ---- guclendiriciler ----
        // Hali alti: dolaptakilerin hepsi halinin altina; sepetleri gelince kendileri cikar
        public bool HaliAlti(List<MGSonuc> o) { if (DolapDolu == 0) return false; for (int g = 0; g < dolap.Length; g++) if (dolap[g] >= 0) { hali.Add(dolap[g]); o?.Add(new MGSonuc { tur = MGSonucTur.HaliAltinaKoy, yuva = dolap[g], goz = g }); dolap[g] = -1; } kaybetti = false; return true; }
        // Supurge: verilen acik sepetin eksiklerini her yerden (yigin, dolap) toplar
        public int SupurgeSepeti() { int en = -1, ek = -1; for (int k = 0; k < sepet.Length; k++) if (sepet[k] >= 0) { int e = B.sAdet[sepet[k]] - dolu[k]; if (e > ek && Varmi(B.sTip[sepet[k]], e)) { ek = e; en = k; } } return en; }
        bool Varmi(byte t, int e) { int s = 0; for (int i = 0; i < gitti.Length; i++) if (!gitti[i] && !BedavaMi(i) && tip[i] == t) s++; return s >= e; }
        public bool Supur(int k, List<MGSonuc> o)
        {
            if (k < 0 || sepet[k] < 0) return false; byte t = B.sTip[sepet[k]]; int sp = sepet[k]; kaybetti = false;
            // once kolay alinanlar: serbestler, sonra az engelliler
            while (sepet[k] == sp) { int en = -1; for (int i = 0; i < gitti.Length; i++) if (!gitti[i] && !BedavaMi(i) && tip[i] == t && (en < 0 || engel[i] < engel[en])) en = i; if (en < 0) break; toz[en] = false; Cikar(en); dolu[k]++; o?.Add(new MGSonuc { tur = MGSonucTur.Sepete, yuva = en, yer = k, sira = dolu[k] - 1 }); Doldu(k, o); }
            Bak(o); return true;
        }
        // Terlik: yigindaki esyalarin yerleri karisir; serbest yerlere sepetlerin istedikleri gelir. Donen: yuva -> eski yuva
        public int[] Karistir(Random r)
        {
            var y = new List<int>(); for (int i = 0; i < gitti.Length; i++) if (!gitti[i] && !BedavaMi(i) && B.ozel[i] != (byte)MGOzel.Bagli) y.Add(i); if (y.Count < 2) return null;
            var kay = new List<int>(y); for (int i = kay.Count - 1; i > 0; i--) { int j = r.Next(i + 1); (kay[i], kay[j]) = (kay[j], kay[i]); }
            var ihtiyac = new int[256]; for (int k = 0; k < sepet.Length; k++) if (sepet[k] >= 0) ihtiyac[B.sTip[sepet[k]]] += B.sAdet[sepet[k]] - dolu[k];
            // serbest yerler once
            y.Sort((a, b) => engel[a] != engel[b] ? engel[a].CompareTo(engel[b]) : a.CompareTo(b)); var on = new List<int>(); var ark = new List<int>(); foreach (int s in kay) if (ihtiyac[tip[s]] > 0) { ihtiyac[tip[s]]--; on.Add(s); } else ark.Add(s); on.AddRange(ark);
            // tamamen siralanmis gorunmesin: ilk istenenler serbest yerlere rastgele dagilir
            int sr = 0; foreach (int s in y) if (engel[s] == 0) sr++; for (int i = Math.Min(sr, on.Count) - 1; i > 0; i--) { int j = r.Next(i + 1); (on[i], on[j]) = (on[j], on[i]); }
            var e = new int[gitti.Length]; for (int i = 0; i < e.Length; i++) e[i] = i; var tt = tip; var rr = renk; var zz = toz; tip = (byte[])tt.Clone(); renk = (byte[])rr.Clone(); toz = (bool[])zz.Clone(); for (int i = 0; i < y.Count; i++) { e[y[i]] = on[i]; tip[y[i]] = tt[on[i]]; renk[y[i]] = rr[on[i]]; toz[y[i]] = zz[on[i]]; }
            kaybetti = false; return e;
        }

        // ---- ipucu: hemen sepete gidecek bir esya; yoksa aranan esyaya giden en kisa yolun ilk adimi ----
        public int Ipucu()
        {
            int en = -1, epu = int.MaxValue; for (int i = 0; i < gitti.Length; i++) if (Konabilir(i) && Uyar(i)) { int p = BedavaMi(i) ? 5 : toz[i] ? 6 : 0; if (p < epu) { epu = p; en = i; } } if (en >= 0 && epu == 0) return en;
            int bn = en; float em = 1e9f; en = -1; for (int i = 0; i < gitti.Length; i++) if (!gitti[i] && !BedavaMi(i) && SepetBul(tip[i]) >= 0) { var z = Zincir(i); float m = 0; foreach (int q in z) m += BedavaMi(q) ? .2f : 1f; if (m < em) { foreach (int q in z) if (Konabilir(q)) { em = m; en = q; break; } } }
            if (en >= 0) return en; if (bn >= 0) return bn; for (int i = 0; i < gitti.Length; i++) if (Konabilir(i)) return i; return -1;
        }
        // i'yi serbest birakmak icin kaldirilmasi gerekenler (kendisi haric)
        public List<int> Zincir(int i) { var g = new HashSet<int>(); var y = new Stack<int>(); y.Push(i); while (y.Count > 0) { int q = y.Pop(); foreach (int u in B.ust[q]) if (!gitti[u] && g.Add(u)) y.Push(u); } return new List<int>(g); }
    }
}
