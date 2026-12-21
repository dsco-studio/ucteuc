using System;
using System.Collections.Generic;

namespace UcteUc
{
    // Ucte Uc kural cekirdegi. UnityEngine KULLANMAZ: ayni dosya oyunda, tools/levels uretici/cozucu/botunda calisir.
    // Karo: (x, y) yarim-hucre biriminde sol-alt kose, 2x2 yer kaplar; z = katman. Ustteki karo, |dx|<2 ve |dy|<2 ise alttakini orter.
    public struct UUTile
    {
        public int x, y, z, kind;
        public UUTile(int x, int y, int z, int kind) { this.x = x; this.y = y; this.z = z; this.kind = kind; }
    }

    public sealed class UULevel
    {
        public int number;
        public int capacity = 7;
        public int band;            // 0 kolay, 1 orta, 2 zor, 3 cok zor (bot olcumu)
        public UUTile[] tiles;
    }

    public enum UUPick { Ok, Matched, Won, Lost, Blocked }

    public sealed class UUGame
    {
        public readonly UUTile[] tiles;
        public readonly bool[] alive;
        public readonly List<int> shelf = new List<int>();     // karo indisleri; ayni turler yan yana
        public readonly List<int> side = new List<int>();      // Yan Tezgah'a ayrilan karolar
        public int capacity;
        public int aliveCount;
        public int peakShelf;
        public bool lost;
        readonly List<int>[] coveredBy;                         // karo -> onu orten karolar
        readonly List<int[]> history = new List<int[]>();       // geri al: {karo, eslesme oldu mu(0/1), e1, e2, e3}

        public UUGame(UULevel level)
        {
            tiles = level.tiles; capacity = level.capacity;
            alive = new bool[tiles.Length]; aliveCount = tiles.Length;
            coveredBy = new List<int>[tiles.Length];
            for (int i = 0; i < tiles.Length; i++) { alive[i] = true; coveredBy[i] = new List<int>(); }
            for (int i = 0; i < tiles.Length; i++)
                for (int j = 0; j < tiles.Length; j++)
                    if (tiles[j].z > tiles[i].z && Math.Abs(tiles[j].x - tiles[i].x) < 2 && Math.Abs(tiles[j].y - tiles[i].y) < 2)
                        coveredBy[i].Add(j);
        }

        public bool Won => aliveCount == 0 && shelf.Count == 0 && side.Count == 0;

        public bool IsFree(int i)
        {
            if (!alive[i]) return false;
            var c = coveredBy[i];
            for (int k = 0; k < c.Count; k++) if (alive[c[k]]) return false;
            return true;
        }

        public int CountInShelf(int kind)
        {
            int n = 0;
            for (int i = 0; i < shelf.Count; i++) if (tiles[shelf[i]].kind == kind) n++;
            return n;
        }

        // Karoyu rafa gonderir. matched: silinen 3 karo (yoksa null).
        public UUPick Pick(int i, out int[] matched)
        {
            matched = null;
            if (lost || !IsFree(i) || shelf.Count >= capacity) return UUPick.Blocked;
            alive[i] = false; aliveCount--;
            return Place(i, true, out matched);
        }

        // Yan Tezgah'taki karoyu rafa geri alir.
        public UUPick PickSide(int i, out int[] matched)
        {
            matched = null;
            if (lost || shelf.Count >= capacity || !side.Remove(i)) return UUPick.Blocked;
            return Place(i, false, out matched);
        }

        UUPick Place(int i, bool fromBoard, out int[] matched)
        {
            matched = null;
            int kind = tiles[i].kind, at = shelf.Count;
            for (int k = shelf.Count - 1; k >= 0; k--) if (tiles[shelf[k]].kind == kind) { at = k + 1; break; }
            shelf.Insert(at, i);
            if (shelf.Count > peakShelf) peakShelf = shelf.Count;
            if (CountInShelf(kind) >= 3)
            {
                matched = new int[3]; int m = 0;
                for (int k = shelf.Count - 1; k >= 0 && m < 3; k--) if (tiles[shelf[k]].kind == kind) { matched[m++] = shelf[k]; shelf.RemoveAt(k); }
                history.Add(new[] { i, 1, matched[0], matched[1], matched[2], fromBoard ? 1 : 0 });
                return Won ? UUPick.Won : UUPick.Matched;
            }
            history.Add(new[] { i, 0, 0, 0, 0, fromBoard ? 1 : 0 });
            if (shelf.Count >= capacity) { lost = true; return UUPick.Lost; }
            return UUPick.Ok;
        }

        // Geri Al: raftaki son konan karoyu tahtaya dondurur (son hamle eslesmeyse geri alinamaz). Donus: karo indisi ya da -1.
        public int Undo()
        {
            if (history.Count == 0) return -1;
            var h = history[history.Count - 1];
            if (h[1] == 1 || h[5] == 0 || !shelf.Contains(h[0])) return -1;
            history.RemoveAt(history.Count - 1);
            shelf.Remove(h[0]); alive[h[0]] = true; aliveCount++; lost = false;
            return h[0];
        }

        // Yan Tezgah: raftaki ilk 3 karoyu kenara ayirir.
        public int[] MoveToSide()
        {
            int n = Math.Min(3, shelf.Count); var moved = new int[n];
            for (int k = 0; k < n; k++) { moved[k] = shelf[0]; side.Add(shelf[0]); shelf.RemoveAt(0); }
            history.Clear(); lost = false;
            return moved;
        }

        // Miknatis: raftaki (yoksa tahtadaki) bir turun eksiklerini ortulu olsa da tahtadan ceker ve ucluyu siler.
        public int[] Magnet()
        {
            int kind = -1;
            for (int k = 0; k < shelf.Count && kind < 0; k++) kind = tiles[shelf[k]].kind;
            for (int i = 0; i < tiles.Length && kind < 0; i++) if (alive[i]) kind = tiles[i].kind;
            if (kind < 0) return null;
            var got = new List<int>();
            for (int k = shelf.Count - 1; k >= 0; k--) if (tiles[shelf[k]].kind == kind) { got.Add(shelf[k]); shelf.RemoveAt(k); }
            for (int k = side.Count - 1; k >= 0 && got.Count < 3; k--) if (tiles[side[k]].kind == kind) { got.Add(side[k]); side.RemoveAt(k); }
            for (int pass = 0; pass < 2 && got.Count < 3; pass++)          // once acik, sonra ortulu karolar
                for (int i = 0; i < tiles.Length && got.Count < 3; i++)
                    if (alive[i] && tiles[i].kind == kind && (pass == 1 || IsFree(i))) { alive[i] = false; aliveCount--; got.Add(i); }
            history.Clear(); lost = false;
            return got.ToArray();
        }

        // Bereket / devam: raf kapasitesini ayarlar (en cok 8).
        public void SetCapacity(int c) { capacity = Math.Min(8, c); if (shelf.Count < capacity) lost = false; }

        // Ipucu: su an alinmasi en mantikli acik karo (bot ile ayni sezgi, dikkatsizlik 0).
        public int Hint() => UUOyuncuBot.Choose(this, null, 0);
    }

    // Insan modeli bot: zorluk olcumu ve ipucu icin.
    public static class UUOyuncuBot
    {
        public static int Choose(UUGame g, Random rng, double careless)
        {
            var free = new List<int>();
            for (int i = 0; i < g.tiles.Length; i++) if (g.IsFree(i)) free.Add(i);
            if (free.Count == 0) return g.side.Count > 0 ? -2 : -1;
            if (rng != null && rng.NextDouble() < careless) return free[rng.Next(free.Count)];
            var freeByKind = new Dictionary<int, int>();
            foreach (int i in free) { freeByKind.TryGetValue(g.tiles[i].kind, out int c); freeByKind[g.tiles[i].kind] = c + 1; }
            int best = -1; double bestScore = double.NegativeInfinity;
            int room = g.capacity - g.shelf.Count;
            foreach (int i in free)
            {
                int kind = g.tiles[i].kind, inShelf = g.CountInShelf(kind), fk = freeByKind[kind];
                double s;
                if (inShelf == 2) s = 1000;                                   // ucluyu tamamlar
                else if (inShelf + fk >= 3) s = 500 + inShelf * 50;           // simdi acik karolarla tamamlanabilir
                else if (inShelf == 1) s = 100;                               // rafta esi var
                else s = room > 3 ? 10 : -200;                                // yeni tur: yer darsa kacin
                s += g.tiles[i].z * 2;                                        // ust katman alti acar
                if (rng != null) s += rng.NextDouble();
                if (s > bestScore) { bestScore = s; best = i; }
            }
            return best;
        }

        // Bir oyunu sonuna kadar oynar; kazandi mi?
        public static bool Play(UULevel level, Random rng, double careless)
        {
            var g = new UUGame(level);
            for (int guard = 0; guard < 10000; guard++)
            {
                int i = Choose(g, rng, careless);
                if (i < 0) return g.Won;
                var r = g.Pick(i, out _);
                if (r == UUPick.Won) return true;
                if (r == UUPick.Lost || r == UUPick.Blocked) return false;
            }
            return false;
        }
    }

    // Geriye dogru uretici: once gecerli bir kaldirma sirasi, sonra turler bu siraya raf tasmayacak sekilde dagitilir.
    public static class UUGen
    {
        // layout: kind alanlari yok sayilir. maxOpen: ayni anda rafta acik kalabilecek tur sayisi (1..3; buyudukce zor).
        // spread: 0..1, bir uclunun parcalarinin kaldirma sirasinda ne kadar araliga yayildigi (buyudukce zor).
        public static UULevel Assign(UUTile[] layout, int kinds, int maxOpen, double spread, Random rng, int capacity = 7)
        {
            int n = layout.Length;
            if (n % 3 != 0) throw new ArgumentException("karo sayisi 3'un kati olmali");
            var lv = new UULevel { capacity = capacity, tiles = (UUTile[])layout.Clone() };
            var g = new UUGame(lv);
            var order = new List<int>();
            while (order.Count < n)                                            // rastgele gecerli kaldirma sirasi
            {
                var free = new List<int>();
                for (int i = 0; i < n; i++) if (g.IsFree(i)) free.Add(i);
                int pick = free[rng.Next(free.Count)];
                g.alive[pick] = false; g.aliveCount--; order.Add(pick);
            }
            // tur dagitimi: her adimda acik (1 ya da 2 karosu gelmis) turlerden birini surdur ya da yeni tur ac
            int groups = n / 3; var kindOf = new int[n];
            var open = new List<int[]>();                                      // {tur, gelen adet}
            int started = 0, next = rng.Next(kinds), occupancy = 0;
            for (int step = 0; step < n; step++)
            {
                int remaining = n - step, need = 0;
                foreach (var o in open) need += 3 - o[1];
                bool mustContinue = started >= groups || need >= remaining || open.Count >= maxOpen || occupancy + 1 > capacity - 2;
                bool canStart = started < groups && !mustContinue;
                bool start = open.Count == 0 || (canStart && rng.NextDouble() < spread);
                if (start && started < groups)
                {
                    open.Add(new[] { next, 1 }); kindOf[order[step]] = next; started++; occupancy++;
                    next = (next + 1 + rng.Next(Math.Max(1, kinds - 1))) % kinds;
                }
                else
                {
                    int k = rng.NextDouble() < spread ? rng.Next(open.Count) : 0;   // spread dusukse en eski acik tur tamamlanir
                    var o = open[k]; kindOf[order[step]] = o[0]; o[1]++; occupancy++;
                    if (o[1] == 3) { open.RemoveAt(k); occupancy -= 3; }
                }
            }
            for (int i = 0; i < n; i++) lv.tiles[i].kind = kindOf[i];
            // dogrulama: uretim sirasiyla oynaninca kazanilmali
            var v = new UUGame(lv);
            foreach (int i in order) { var r = v.Pick(i, out _); if (r == UUPick.Lost || r == UUPick.Blocked) return null; }
            return v.Won ? lv : null;
        }

        // Karistir: kalan karolarin (tahta) turlerini yeniden dagitir; raf ve yan tezgahtaki yarim uclular korunarak cozulebilir kalir.
        public static bool Shuffle(UUGame g, Random rng)
        {
            var idx = new List<int>();
            for (int i = 0; i < g.tiles.Length; i++) if (g.alive[i]) idx.Add(i);
            if (idx.Count < 2) return false;
            var kinds = new List<int>(); foreach (int i in idx) kinds.Add(g.tiles[i].kind);
            // kaldirma sirasi
            var alive = (bool[])g.alive.Clone(); var order = new List<int>();
            while (order.Count < idx.Count)
            {
                var free = new List<int>();
                foreach (int i in idx) if (alive[i] && FreeIn(g, alive, i)) free.Add(i);
                int p = free[rng.Next(free.Count)]; alive[p] = false; order.Add(p);
            }
            // once raftaki/yan tezgahtaki yarim uclulari tamamlayan turler, sonra kalanlar uclu gruplar halinde
            var pending = new Dictionary<int, int>();
            foreach (int s in g.shelf) { pending.TryGetValue(g.tiles[s].kind, out int c); pending[g.tiles[s].kind] = c + 1; }
            foreach (int s in g.side) { pending.TryGetValue(g.tiles[s].kind, out int c); pending[g.tiles[s].kind] = c + 1; }
            var seq = new List<int>();
            foreach (var kv in pending) for (int c = kv.Value % 3; c != 0 && c < 3; c++) if (kinds.Remove(kv.Key)) seq.Add(kv.Key);
            kinds.Sort(); seq.AddRange(kinds);
            for (int k = 0; k < order.Count; k++) g.tiles[order[k]].kind = seq[k];
            return true;
        }

        static bool FreeIn(UUGame g, bool[] alive, int i)
        {
            for (int j = 0; j < g.tiles.Length; j++)
                if (alive[j] && g.tiles[j].z > g.tiles[i].z && Math.Abs(g.tiles[j].x - g.tiles[i].x) < 2 && Math.Abs(g.tiles[j].y - g.tiles[i].y) < 2) return false;
            return true;
        }

        // Yerlesim: katman katman, her katman bir oncekinin icine yarim hucre kayik oturur; sol-sag simetrik.
        public static UUTile[] Layout(int count, int layers, int cols, Random rng)
        {
            var set = new HashSet<long>(); var list = new List<UUTile>();
            int rows = cols + 1;
            for (int z = 0; z < layers; z++)
            {
                int inset = z;                                               // her katman yarim hucre iceri
                for (int r = 0; r < rows - z; r++)
                    for (int c = 0; c < cols - z; c++)
                        list.Add(new UUTile(c * 2 + inset, r * 2 + inset, z, 0));
            }
            // fazlaliklari simetrik ciftler halinde at (ust katmanlardan ve kenarlardan rastgele)
            int width = cols * 2;
            while (list.Count > count)
            {
                int i = rng.Next(list.Count); var t = list[i];
                if (list.Count - count == 1 || t.x * 2 + 2 == width) { if (t.x * 2 + 2 != width && list.Count - count == 1) { int m0 = list.FindIndex(q => q.x * 2 + 2 == width); if (m0 >= 0) i = m0; } list.RemoveAt(i); continue; }
                int mx = width - 2 - t.x;
                int m = list.FindIndex(q => q.z == t.z && q.y == t.y && q.x == mx);
                list.RemoveAt(i);
                if (m >= 0) list.RemoveAt(m > i ? m - 1 : m);
            }
            return list.Count == count ? list.ToArray() : null;
        }
    }
}
