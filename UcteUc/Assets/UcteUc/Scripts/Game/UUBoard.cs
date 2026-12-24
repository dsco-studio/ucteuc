using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace UcteUc
{
    // Oyun tahtasi (2.0, 3B): serginin ustunde katmanli karo bloklari + 7 gozlu ahsap raf + yan tezgah + dort guclendirici karosu.
    // Kurallar UUGame'de (Core/UURules.cs); burasi yalnizca gosterir: karolar UUKaroG ile topluca cizilir, her karonun kendi hareketi var.
    public class UUBoard : MonoBehaviour
    {
        public static UUBoard I { get; private set; }

        public LevelDef Def { get; private set; }
        public UUGame G { get; private set; }
        public object C => G;                             // (eski kod uyumu)
        public int LevelNumber { get; private set; }
        public bool IsDaily => UULevels.IsDaily(Def);
        public bool Won { get; private set; }
        public bool InputLocked;
        public bool TutorialMode;
        public bool UsedBoosters { get; private set; }
        public bool RafDoldu => G != null && G.lost && !Won;
        public int Continues { get; private set; }        // bu denemede kullanilan devam hakki
        public int Combo { get; private set; }
        public int Stars => Continues > 0 ? 1 : (UsedBoosters || (G != null && G.peakShelf >= 6)) ? 2 : 3;
        public float WaterFrac => Stars / 3f;             // (eski imza: UULevels.StarsFor)
        public Func<Vector2, bool> TapFilter;

        public event Action Changed;
        public event Action LevelWon;
        public event Action MovesRanOut;                  // raf doldu
        public event Action FirstStroke;                  // bu denemedeki ilk dokunus
        public int Strokes { get; private set; }          // bu denemedeki hamle sayisi
        public int WaterByAd { get; private set; }        // (eski adlar) reklamla / Akce ile alinan devam sayisi
        public int WaterBought { get; private set; }
        public float WaterPack => 3f;                     // devam: raftan 3 esya yan tezgaha
        public void AddWaterPack(bool byAd) { if (byAd) WaterByAd++; else WaterBought++; UseSide(true); }
        public Vector3 HintPos() { int i = G == null ? -1 : G.Hint(); return i >= 0 ? BoardPos(G.tiles[i]) + new Vector3(0, Yuk * ts, 0) : Vector3.zero; }

        // ---------------- olculer ----------------
        const float SE = UUDunya.SE, CE = UUDunya.CE, Yuk = .235f, KA = .105f, EsyaO = .76f;   // karo yuksekligi, katman basina ekran kaymasi, esya karesi (karo birimi)
        float ts = 1.2f, oz, slotW = 1.2f, yanO = 1f, rafO = 1f, gucO = 1f; Vector3 rafM, yanM; int kap = 7; readonly Vector3[] gucP = new Vector3[4];
        public float KaroBoy => ts; public float SlotBoy => slotW;

        // ---------------- karolarin gorunumu ----------------
        enum Where { Board, Shelf, Side, Gone }
        enum Har : byte { Izle, Ucus, Dusus, Karis, El }
        sealed class View
        {
            public int idx; public Where where; public bool free, hidden, gizli; public string ad; public Har har;
            public Vector3 p, hedef, a, eg, eg0; public float o = 1, hedefO = 1, o0 = 1, ez, ezV, kap, kapH, par, op, t, T = 1, bek, yuk, sal, yon; public float yay;
            public bool obVar; public int obTur;                          // cizilecek engel
        }
        struct Kopuk { public string ad; public Vector3 p, v; public float o, t, T, yon, don; public bool cam; }
        View[] views = new View[0]; int[] sira = new int[0]; string[] itemNames = new string[0]; readonly List<Kopuk> kopuk = new List<Kopuk>();
        readonly List<int> gorRaf = new List<int>(); readonly HashSet<int> birlesen = new HashSet<int>();      // raftaki gorunen sira (birlesmeyi bekleyenler dahil)
        System.Random rng = new System.Random(1); UUKaroG cizim; Camera cam; bool gorunur; UUKaroG.Grup gOrta, gBolme, gUc, gYan, gVit, gVitK, gIp, gIpK, gCam, gMik; UUKaroG.Grup[] gGuc;
        float rafSars, rafSarsT = 1, rafPar, yanT, yanH, girisKilit; public readonly bool[] GucVar = new bool[4]; public readonly float[] GucBas = new float[4]; readonly float[] gucEz = new float[4], gucEzV = new float[4];
        static readonly string[] GucAd = { "ic_undo", "ic_shuffle", "ic_magnet", "ic_side" };
        static bool Az => UUSave.reduceMotion;

        public static UUBoard Create(Transform parent, Camera cam)
        {
            var go = new GameObject("Tahta");
            go.transform.SetParent(parent, false);
            var b = go.AddComponent<UUBoard>();
            I = b; b.cam = cam; b.Build();
            return b;
        }
        void Build()
        {
            cizim = new UUKaroG(); gOrta = cizim.Model("raf_orta"); gBolme = cizim.Model("raf_bolme"); gUc = cizim.Model("raf_uc"); gYan = cizim.Model("yantez"); gVit = cizim.Model("vitrin", false); gVitK = cizim.Model("vitrin", false, -.42f); gIp = cizim.Model("ip", false); gIpK = cizim.Model("ip", false, -.42f); gCam = cizim.Cam(); gMik = cizim.Model("miknatis");
            gGuc = new UUKaroG.Grup[4]; for (int i = 0; i < 4; i++) gGuc[i] = cizim.Esya(GucAd[i]); FitCamera();
        }

        // ekran 20 birim yuksek (pencerelerin kagit yagmuru bu olcuyle calisir)
        public float ViewH => 20f;
        public float ViewW => 20f * UUSutun.Oran;
        public float ViewTop => 10f;

        int lastW, lastH; float lastU;
        public void FitCamera() => Layout();
        void Layout()
        {
            kap = G != null ? G.capacity : 7; int maxX = 14, maxY = 16, maxZ = 4;
            if (G != null) { maxX = maxY = maxZ = 0; foreach (var t in G.tiles) { maxX = Mathf.Max(maxX, t.x + 2); maxY = Mathf.Max(maxY, t.y + 2); maxZ = Mathf.Max(maxZ, t.z); } }
            float sat = maxY * .5f + maxZ * KA + .12f; UUDuzen.Hesapla(kap, Musteri != null, maxX * .5f, sat); float Uz = UUDunya.Uzak;
            rafM = UUDunya.Ekr(0, UUDuzen.RafY); slotW = UUDuzen.Slot * UUDunya.Derin(rafM) / Uz; yanM = UUDunya.Ekr(0, UUDuzen.YanY);
            // karolar: alt sira one, ust katmanin arka kenari yukariya sigacak buyukluk ve yer
            float ks = UUDuzen.KaroUst - UUDuzen.KaroAlt; ts = Mathf.Min(UUDuzen.VW * .9f / Mathf.Max(1, maxX * .5f), ks / sat, 2.1f); oz = 0;
            for (int it = 0; it < 8; it++)
            {
                float hu = .06f + maxZ * Yuk * ts; var on = new Vector3(0, 0, oz); var ar = new Vector3(0, hu + Yuk * ts, oz + ((maxY - 1) * .5f * ts + maxZ * KA * ts - hu * CE + .5f * ts) / SE); float Y0 = UUDunya.Ekrana(on).y, Y1 = UUDunya.Ekrana(ar).y, X = maxX * .25f * ts * Uz / UUDunya.Derin(on);
                float k = Mathf.Min(ks / Mathf.Max(.1f, Y1 - Y0), Mathf.Min(UUDuzen.VW * .4525f / Mathf.Max(.1f, X), 2.1f / ts)); ts *= k; oz += ((UUDuzen.KaroUst + UUDuzen.KaroAlt) * .5f - (Y0 + Y1) * .5f) / SE;
            }
            ox = -maxX * .25f; rafO = slotW * .86f / (.95f * ts); yanO = rafO * .84f;
            for (int i = 0; i < 4; i++) { float b = UUDuzen.GucBoy * UUDuzen.PX, X = UUDuzen.GucX(i) * UUDuzen.PX, Y = -10 + UUDuzen.GucOrta * UUDuzen.PX; var w = UUDunya.Ekr(X, Y, Yuk * b); float mz = UUDunya.Derin(w) / Uz; gucO = b * mz / .95f; w = UUDunya.Ekr(X, Y, Yuk * gucO); w.y = 0; gucP[i] = w; }
            if (UUDunya.I != null && UUDunya.I.Sokak != null) UUDunya.I.Sokak.Yerlestir(maxX * .5f * ts, slotW, kap);
            Retarget(); foreach (var v in views) if (v.where != Where.Gone && v.har == Har.Izle) { v.p = v.hedef; v.o = v.hedefO; }
        }
        float ox;

        Vector3 BoardPos(UUTile t) { float h = .06f + t.z * Yuk * ts; return new Vector3((ox + (t.x + 1) * .5f) * ts, h, oz + ((t.y + 1) * .5f * ts + t.z * KA * ts - h * CE) / SE); }
        Vector3 SlotPos(int i) => rafM + new Vector3((i - (kap - 1) * .5f) * slotW, .215f * slotW, 0);
        Vector3 YanPos(int k) => yanM + new Vector3((k - 1) * .97f * slotW * .86f, .175f * slotW * .86f, 0);

        // ---------------- bolum yukleme ----------------
        public void LoadLevel(int number) => LoadDef(number, UULevels.Get(number));
        public void LoadDaily(LevelDef d) => LoadDef(0, d);
        public void Restart() => LoadDef(LevelNumber, IsDaily ? Def : UULevels.Get(LevelNumber));
        public void NextLevel(int number, Action done) { LoadLevel(number); done?.Invoke(); }

        void LoadDef(int number, LevelDef def)
        {
            StopAllCoroutines(); kopuk.Clear(); gorRaf.Clear(); birlesen.Clear(); mikT = -1; UUEfekt.Temizle();
            Def = def; LevelNumber = number;
            var lv = new UULevel { number = def.level.number, capacity = def.level.capacity, band = def.level.band, tiles = (UUTile[])def.level.tiles.Clone() };
            G = new UUGame(lv); Musteri = UUMusteri.Kur(number, IsDaily, lv);
            Won = false; UsedBoosters = false; Continues = 0; Combo = 0; Strokes = 0; WaterByAd = 0; WaterBought = 0; yanT = yanH = 0; rafSars = 0; rafPar = 0;
            rng = new System.Random(number * 17 + 3);
            int kinds = 0; foreach (var t in G.tiles) kinds = Mathf.Max(kinds, t.kind + 1);
            itemNames = UULevels.ItemsFor(number, kinds); cizim.Birak(new HashSet<string>(itemNames));
            views = new View[G.tiles.Length]; sira = new int[views.Length];
            for (int i = 0; i < views.Length; i++) { views[i] = MakeView(i); sira[i] = i; }
            Array.Sort(sira, (a, b) => G.tiles[b].z.CompareTo(G.tiles[a].z));      // ustteki katman once cizilir (alttaki pikseller bosuna boyanmaz)
            // ENGEL: cuvalli karolar (30. bolumden sonra). Ustu kapali karolarin bir kismi cuval icinde baslar; kural degismez,
            // yalnizca bilgi gizlenir (bolumler yine cozulebilir). Oran 30. bolumde %10, 150. bolumde %40.
            float sackFrac = number >= SackLevel ? Mathf.Lerp(0.10f, 0.40f, Mathf.InverseLerp(SackLevel, 150, number)) : number <= 0 ? 0.2f : 0f;
            if (sackFrac > 0f)
                for (int i = 0; i < views.Length; i++)
                {
                    uint h = (uint)(number * 73856093) ^ (uint)(i * 19349663); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
                    if (!G.IsFree(i) && (h % 1000) < sackFrac * 1000f) { views[i].hidden = true; SetItem(views[i]); }
                }
            Layout(); SetVisible(true); if (UUDunya.I != null) UUDunya.I.Sokak.Bolum(number, IsDaily, Musteri);
            // sergi kurulur: karolar kat kat yukaridan iner
            int mz = 1, my = 1; foreach (var t in G.tiles) { mz = Mathf.Max(mz, t.z); my = Mathf.Max(my, t.y); }
            foreach (var v in views) { var t = G.tiles[v.idx]; v.har = Har.Dusus; v.t = 0; v.bek = (Az ? .1f : .42f) * t.z / mz + (Az ? 0 : .16f * t.y / my + .07f * (float)rng.NextDouble()) + UUGecis.Kalan; v.T = Az ? .18f : .34f; v.a = v.hedef + new Vector3(0, 5.2f, 0); v.p = v.a; v.gizli = true; v.eg = v.eg0 = new Vector3(0, ((float)rng.NextDouble() - .5f) * 26f, 0); }
            RefreshFree(true);
            Changed?.Invoke();
        }

        View MakeView(int i)
        {
            var v = new View { idx = i, where = Where.Board }; SetItem(v); var t = G.tiles[i];
            v.obTur = t.ob == UUOb.Kilit || t.ob == UUOb.Vitrin || t.ob == UUOb.Ip && t.p > i ? t.ob : 0; v.obVar = v.obTur != 0; return v;
        }
        void SetItem(View v) { int k = G.tiles[v.idx].kind; v.ad = v.hidden ? "ob_cuval" : k < itemNames.Length ? itemNames[k] : null; }

        // ---------------- engeller ----------------
        public UUMusteri Musteri { get; private set; }     // bu bolumun musterisi (yoksa null)
        public string EsyaAdi(int kind) => kind >= 0 && kind < itemNames.Length ? itemNames[kind] : null;
        public event Action<int> CoinGift;                 // altin karo / musteri bahsisi
        Vector3 Ustu(View v) => v.p + new Vector3(0, Yuk * ts * v.o, 0);
        void EngelGuncelle(bool instant)
        {
            foreach (var v in views)
            {
                if (v.obTur == 0) continue; var t = G.tiles[v.idx]; bool kapali = t.ob == UUOb.Ip ? G.alive[v.idx] && G.alive[t.p] : G.Blocked(v.idx); if (kapali == v.obVar) continue; bool acildi = v.obVar && !kapali; v.obVar = kapali; if (!acildi || instant) continue;
                var u = Ustu(v); if (t.ob == UUOb.Ip) u.x += .5f * ts; kopuk.Add(new Kopuk { ad = t.ob == UUOb.Kilit ? "ob_zincir" : t.ob == UUOb.Ip ? "ob_ip" : null, cam = t.ob == UUOb.Vitrin, p = u, v = new Vector3(0, 3.4f, -1.2f), o = ts, T = .55f, don = 40 });
                UUEfekt.Pirilti(u, UUModel.H("FFE08A"), 11, ts * .8f); UUAudio.Play(t.ob == UUOb.Ip ? "sfx_select" : t.ob == UUOb.Vitrin ? "sfx_cam" : "sfx_zincir", 0.6f, 0.03f, t.ob == UUOb.Ip ? 1.25f : 1f); v.ezV += 5f; v.par = Mathf.Max(v.par, .5f);
            }
        }
        // kapali karoya dokununca: neden alinamadigini soyle, gerekli karoyu goster
        void EngelAnlat(int i)
        {
            var t = G.tiles[i]; if (G.Covered(i) || !G.Blocked(i)) return;
            if (t.ob == UUOb.Kilit) { UUToast.Show(UULoc.T("ob.kilit"), 2f); Vurgu(views[t.p]); }
            else if (t.ob == UUOb.Vitrin) UUToast.Show(UULoc.F("ob.vitrin", Mathf.Max(1, t.p - G.matches)), 2f);
            else if (t.ob == UUOb.Ip) { UUToast.Show(UULoc.T("ob.ip"), 2f); views[t.p].sal = .34f; }
        }
        void Vurgu(View v) { v.ezV += 9f; v.par = .75f; UUEfekt.Pirilti(Ustu(v), UUModel.H("FFE08A"), 8, ts * .8f); }
        void AltinBak(int[] m)
        {
            if (m == null) return; foreach (int i in m) if (G.tiles[i].ob == UUOb.Altin) { UUSave.coins += AltinAkce; UUSave.Save(); UUToast.Show(UULoc.F("ob.altin", AltinAkce), 1.6f); CoinGift?.Invoke(AltinAkce); }
            if (Musteri != null && !IsDead(m) && Musteri.Eslesti(G.tiles[m[0]].kind)) MusteriMemnun();
        }
        static bool IsDead(int[] m) => m.Length == 0;
        public const int AltinAkce = 8;
        // memnun musteri raf ustune bir tepsi daha koyar: bu bolumde 8. yuva + bahsis
        void MusteriMemnun() { RafBuyut(); UUSave.coins += UUMusteri.Bahsis; UUSave.Save(); CoinGift?.Invoke(UUMusteri.Bahsis); if (UUDunya.I != null) UUDunya.I.Sokak.MusteriSevindi(); }
        void RafBuyut() { G.SetCapacity(8); Layout(); rafPar = 1; UUEfekt.Pirilti(rafM + Vector3.up * .5f, UUModel.H("FFD75A"), 20, slotW * 3f); }

        public const int SackLevel = 30;

        void RefreshFree(bool instant = false)
        {
            foreach (var v in views)
            {
                if (v.where != Where.Board) { v.kapH = 0; continue; }
                bool once = v.free; v.free = G.IsFree(v.idx);
                if (v.hidden && v.free)
                {   // ustu acildi: cuval acilir, esya gorunur
                    v.hidden = false; SetItem(v);
                    if (!instant) { v.ezV += 7f; v.par = .6f; UUEfekt.Toz(Ustu(v), ts, 5); UUAudio.Play("sfx_cuval", 0.45f, 0.06f); }
                }
                else if (!instant && v.free && !once) { v.ezV += 3.2f; v.par = Mathf.Max(v.par, .22f); }
                v.kapH = v.free ? 0f : !G.Covered(v.idx) ? .16f : Derinlik(v.idx) == 1 ? .92f : 1.32f; if (instant) v.kap = v.kapH;
            }
            EngelGuncelle(instant);
        }

        // ustunde kac kat var (1 = tek kat)
        int Derinlik(int i) { int z = G.tiles[i].z, en = 0; for (int j = 0; j < G.tiles.Length; j++) if (G.alive[j] && G.tiles[j].z > z && Mathf.Abs(G.tiles[j].x - G.tiles[i].x) < 2 && Mathf.Abs(G.tiles[j].y - G.tiles[i].y) < 2) en = Mathf.Max(en, G.tiles[j].z - z); return en; }

        void Retarget()
        {
            if (G == null) return;
            foreach (var v in views) if (v.where == Where.Board) { v.hedef = BoardPos(G.tiles[v.idx]); v.hedefO = 1f; }
            // raf: gorunen sira. Birlesmeyi bekleyen uclu yerinden kalkinca siradan duser, otekiler kayar.
            gorRaf.RemoveAll(i => !birlesen.Contains(i) && !G.shelf.Contains(i)); foreach (int i in G.shelf) if (!gorRaf.Contains(i)) RafaKoy(i);
            for (int k = 0; k < gorRaf.Count; k++) { var v = views[gorRaf[k]]; if (v.hidden) { v.hidden = false; SetItem(v); } v.hedef = SlotPos(Mathf.Min(k, kap - 1)); v.hedefO = rafO; }
            for (int k = 0; k < G.side.Count; k++) { var v = views[G.side[k]]; if (v.hidden) { v.hidden = false; SetItem(v); } v.hedef = YanPos(k + (G.side.Count == 1 ? 1 : 0)); v.hedefO = yanO; }
            yanH = G.side.Count > 0 ? 1 : 0;
        }
        void RafaKoy(int i) { int kind = G.tiles[i].kind, at = gorRaf.Count; for (int k = gorRaf.Count - 1; k >= 0; k--) if (!birlesen.Contains(gorRaf[k]) && G.tiles[gorRaf[k]].kind == kind) { at = k + 1; break; } gorRaf.Insert(at, i); }

        public void SetVisible(bool vis) { gorunur = vis; if (UUDunya.I != null && (UUDunya.I.Simdi == UUDunya.Bakis.Tahta) != vis) UUDunya.I.Git(vis ? UUDunya.Bakis.Tahta : UUDunya.Bakis.Ev); }

        // ---------------- hareket ----------------
        void Ucur(View v, float yukselik = 1.5f, float sure = 0)
        {
            v.a = v.p; v.o0 = v.o; v.eg0 = Vector3.zero; v.t = 0; v.bek = 0; float d = Vector3.Distance(v.p, v.hedef); v.T = sure > 0 ? sure : Az ? .16f : Mathf.Clamp(.24f + d * .011f, .25f, .37f); v.yuk = Az ? .3f : yukselik + d * .07f; v.yon = ((v.idx * 37) % 7 - 3) * 2.2f; v.har = Har.Ucus; v.gizli = false;
        }
        void Kondu(View v, bool sesli)
        {
            v.har = Har.Izle; v.p = v.hedef; v.o = v.hedefO; v.eg = Vector3.zero; v.ezV = Az ? -1.5f : -7.5f; if (v.where == Where.Shelf || v.where == Where.Side) { UUEfekt.Toz(v.p, slotW * .9f, 5); if (sesli) UUAudio.Play("sfx_tap", 0.30f, 0.06f, .72f); }
        }
        void Yurut(View v, float dt)
        {
            float m = Mathf.Exp(-dt * 9f); v.kap = Mathf.Lerp(v.kapH, v.kap, m); v.par = Mathf.Max(0, v.par - dt * 2.6f); if (v.sal > 0) v.sal = Mathf.Max(0, v.sal - dt);
            // yay gibi ezilme (konunca, acilinca, vurguda)
            v.ezV += (-v.ez * 520f - v.ezV * 17f) * dt; v.ez = Mathf.Clamp(v.ez + v.ezV * dt, -.42f, .42f);
            switch (v.har)
            {
                case Har.Izle: { float k = 1f - Mathf.Exp(-dt * 17f); v.p = Vector3.Lerp(v.p, v.hedef, k); v.o = Mathf.Lerp(v.o, v.hedefO, k); v.eg = Vector3.Lerp(v.eg, Vector3.zero, k); break; }
                case Har.Ucus:
                {
                    v.t += dt; float t = Mathf.Clamp01(v.t / v.T), e = t * t * (3 - 2 * t), y = Mathf.Lerp(v.a.y, v.hedef.y, t) + v.yuk * 4 * t * (1 - t); var d = v.hedef - v.a; var yat = new Vector3(d.x, 0, d.z); float eg = Mathf.Sin(t * Mathf.PI) * Mathf.Min(24f, 10f + yat.magnitude * 2.2f) * (Az ? 0 : 1); var n = yat.sqrMagnitude > .001f ? yat.normalized : Vector3.zero;
                    v.p = new Vector3(Mathf.Lerp(v.a.x, v.hedef.x, e), y, Mathf.Lerp(v.a.z, v.hedef.z, e)); v.o = Mathf.Lerp(v.o0, v.hedefO, e) * (1 + .10f * Mathf.Sin(t * Mathf.PI)); v.eg = new Vector3(n.z * eg, v.yon * Mathf.Sin(t * Mathf.PI), -n.x * eg); if (t >= 1) Kondu(v, true); break;
                }
                case Har.Dusus:
                {
                    if (v.bek > 0) { v.bek -= dt; break; } v.gizli = false; v.t += dt; float t = Mathf.Clamp01(v.t / v.T); v.p = Vector3.Lerp(v.a, v.hedef, t * t); v.eg = v.eg0 * (1 - t); v.o = v.hedefO;
                    if (t >= 1) { v.har = Har.Izle; v.p = v.hedef; v.eg = Vector3.zero; v.ezV = Az ? 0 : -5.5f; var q = G.tiles[v.idx]; if (q.z == 0 && v.idx % 3 == 0) UUEfekt.Toz(v.p, ts, 3); if (v.idx % 9 == 0) UUAudio.Play("sfx_tap", 0.16f, 0.12f, .62f); } break;
                }
                case Har.Karis:
                {
                    v.t += dt; float t = Mathf.Clamp01(v.t / v.T), s = Mathf.Sin(t * Mathf.PI), don = (Az ? 0 : 150f) * UUAnim.InOutCubic(t); var or = new Vector3(0, 0, (UUDunya.Ekr(0, (UUDuzen.KaroUst + UUDuzen.KaroAlt) * .5f)).z); var r = v.hedef - or; r.y = 0; r *= 1 - .52f * s; float a = (don - (t > .5f ? 150f * (Az ? 0 : 1) : 0)) * Mathf.Deg2Rad; if (t > .5f) a = (Az ? 0 : 150f) * Mathf.Deg2Rad * (UUAnim.InOutCubic(t) - 1f);
                    var q = new Vector3(r.x * Mathf.Cos(a) - r.z * SE * Mathf.Sin(a), 0, (r.x * Mathf.Sin(a) + r.z * SE * Mathf.Cos(a)) / SE); v.p = or + q + new Vector3(0, v.hedef.y + v.yuk * s, 0); v.o = v.hedefO * (1 - .10f * s); v.eg = new Vector3(0, 0, 0); if (t >= 1) { v.har = Har.Izle; v.ezV = Az ? 0 : -6f; } break;
                }
            }
        }

        void Ciz()
        {
            cizim.Basla(); float uy = 1 / SE;
            // raf ve yan tezgah
            {
                float sx = rafSars > 0 ? Mathf.Sin(rafSars * 58f) * .11f * Mathf.Clamp01(rafSars / rafSarsT) : 0; var k = rafM + new Vector3(sx, 0, 0); float b = 1 + .035f * Mathf.Sin(rafPar * Mathf.PI) * rafPar; var ol = new Vector3(slotW, slotW * b, slotW * b);
                for (int i = 0; i < kap; i++) gOrta.Ekle(Matrix4x4.TRS(k + new Vector3((i - (kap - 1) * .5f) * slotW, 0, 0), Quaternion.identity, ol)); for (int i = 1; i < kap; i++) gBolme.Ekle(Matrix4x4.TRS(k + new Vector3((i - kap * .5f) * slotW, .275f * slotW, 0), Quaternion.identity, ol));
                gUc.Ekle(Matrix4x4.TRS(k + new Vector3(kap * .5f * slotW, 0, 0), Quaternion.identity, ol)); gUc.Ekle(Matrix4x4.TRS(k - new Vector3(kap * .5f * slotW, 0, 0), Quaternion.Euler(0, 180, 0), ol));
                if (yanT > .004f) gYan.Ekle(Matrix4x4.TRS(yanM + YanKay, Quaternion.identity, Vector3.one * slotW * .86f));
            }
            for (int s = 0; s < sira.Length; s++)
            {
                var v = views[sira[s]]; if (v.where == Where.Gone || v.gizli) continue; var t = G.tiles[v.idx]; var p = v.p; if (v.where == Where.Shelf && rafSars > 0) p.x += Mathf.Sin(rafSars * 58f) * .11f * Mathf.Clamp01(rafSars / rafSarsT); if (v.where == Where.Side && v.har == Har.Izle) p += YanKay;
                float o = ts * v.o, en = o * (1 - v.ez * .42f), bo = o * (1 + v.ez); var q = Quaternion.Euler(v.eg.x, v.eg.y + (v.sal > 0 ? Mathf.Sin(v.sal * 46f) * 8f * v.sal * 2.2f : 0), v.eg.z); float par = Mathf.Clamp01(v.par) * .55f; bool cv = v.hidden;
                cizim.Blok.Ekle(Matrix4x4.TRS(p, q, new Vector3(en, bo, en)), new Vector4(v.kap, par, t.ob == UUOb.Altin && !cv ? 1 : 0, cv ? 1 : 0)); var u = p + q * new Vector3(0, (Yuk + .001f) * bo, 0);
                Kabart(v.ad, u, q, en * EsyaO, bo, uy, new Vector4(v.kap, par, v.op, v.har == Har.Ucus ? .35f : 0)); if (v.where != Where.Board && t.ob != UUOb.Altin) continue; float kk = v.kap * .55f;
                if (t.ob == UUOb.Altin) Kabart("ob_altin", u + q * new Vector3(.31f * en, .02f * bo, .33f * en * uy), q, en * .34f, bo * .6f, uy, new Vector4(kk, par, 0, 0)); else if (v.where == Where.Board && G.IsKey(v.idx)) Kabart("ob_anahtar", u + q * new Vector3(.29f * en, .03f * bo, .31f * en * uy), q, en * .46f, bo * .8f, uy, new Vector4(kk, par, 0, 0));
                if (!v.obVar || v.where != Where.Board) continue; bool koyu = v.kap > .5f;
                if (v.obTur == UUOb.Kilit) Kabart("ob_zincir", u + new Vector3(0, .055f * bo, 0), q, en * 1.0f, bo, uy, new Vector4(kk, par, 0, .15f));
                else if (v.obTur == UUOb.Vitrin) { var mm = Matrix4x4.TRS(p, q, new Vector3(o, o, o)); (koyu ? gVitK : gVit).Ekle(mm); gCam.Ekle(mm, new Vector4(0, par, 0, 0)); int kal = Mathf.Max(0, t.p - G.matches); for (int i = 0; i < kal; i++) Kabart("ob_altin", p + q * new Vector3((i - (kal - 1) * .5f) * .21f * o, .41f * o, -.34f * o * uy), q, o * .19f, o * .5f, uy, new Vector4(kk, 0, 0, 0)); }
                else if (v.obTur == UUOb.Ip) { (koyu ? gIpK : gIp).Ekle(Matrix4x4.TRS(p, q, new Vector3(o, o, o))); Kabart("ob_ip", u + new Vector3(.5f * o, .075f * o, .02f * o), q, o * .74f, o * 1.1f, uy, new Vector4(kk, par, 0, .2f)); }
            }
            foreach (var k in kopuk)
            {
                float t = k.t / k.T; if (k.cam) { var m = Matrix4x4.TRS(k.p, Quaternion.Euler(-30 * t, k.don * t, 0), Vector3.one * k.o * (1 - .75f * t * t)); gVit.Ekle(m); gCam.Ekle(m, new Vector4(0, .3f, t, 0)); } else Kabart(k.ad, k.p, Quaternion.Euler(0, k.don * t, 0), k.o * (1 + .25f * t), k.o, uy, new Vector4(0, .25f * (1 - t), t * t, .2f));
            }
            // guclendiriciler
            for (int i = 0; i < 4; i++) if (GucVar[i]) { float bo = gucO * (1 + gucEz[i]), en = gucO * (1 - gucEz[i] * .35f); var p = gucP[i] - new Vector3(0, .10f * gucO * GucBas[i], 0); cizim.Blok.Ekle(Matrix4x4.TRS(p, Quaternion.identity, new Vector3(en, bo, en)), Vector4.zero); var g = gGuc[i]; if (g != null) g.Ekle(Matrix4x4.TRS(p + new Vector3(0, (Yuk + .001f) * bo, .07f * en), Quaternion.identity, new Vector3(en * .76f, bo, en * .76f * uy)), new Vector4(0, 0, 0, 0)); }
            if (mikT >= 0) gMik.Ekle(Matrix4x4.TRS(mikP, mikQ, Vector3.one * mikO));
            cizim.Ciz(new Bounds(new Vector3(0, 2.5f, 0), new Vector3(UUDuzen.VW + 5, 9, 27)));
        }
        Vector3 YanKay => new Vector3((1 - UUAnim.OutBack(yanT, .9f)) * -(UUDuzen.VW * .5f + slotW * 2.2f), 0, 0);
        void Kabart(string ad, Vector3 u, Quaternion q, float en, float bo, float uy, Vector4 e) { var g = cizim.Esya(ad); if (g != null) g.Ekle(Matrix4x4.TRS(u, q, new Vector3(en, bo, en * uy)), e); }

        // ---------------- oyun dongusu ----------------
        static readonly List<RaycastResult> rayHits = new List<RaycastResult>();
        static bool OverUI(Vector2 sp)
        {
            var es = EventSystem.current;
            if (es == null) return false;
            var ped = new PointerEventData(es) { position = sp };
            rayHits.Clear(); es.RaycastAll(ped, rayHits);
            return rayHits.Count > 0;
        }

        void Update()
        {
            if (G == null || !gorunur) return;
            if (Screen.width != lastW || Screen.height != lastH || UUKenar.Ust != lastU) { lastW = Screen.width; lastH = Screen.height; lastU = UUKenar.Ust; Layout(); }
            float dt = Mathf.Min(0.05f, UUTime.Dt); int adim = dt > .021f ? 2 : 1; for (int a = 0; a < adim; a++) foreach (var v in views) if (v.where != Where.Gone) Yurut(v, dt / adim);
            for (int i = kopuk.Count - 1; i >= 0; i--) { var k = kopuk[i]; k.t += dt; if (k.t >= k.T) { kopuk.RemoveAt(i); continue; } k.v += new Vector3(0, -9f, 0) * dt; k.p += k.v * dt; kopuk[i] = k; }
            for (int i = 0; i < 4; i++) { gucEzV[i] += (-gucEz[i] * 420f - gucEzV[i] * 14f) * dt; gucEz[i] = Mathf.Clamp(gucEz[i] + gucEzV[i] * dt, -.35f, .35f); }
            yanT = Mathf.MoveTowards(yanT, yanH, dt / (Az ? .1f : .34f)); if (rafSars > 0) rafSars = Mathf.Max(0, rafSars - dt); rafPar = Mathf.Max(0, rafPar - dt * 1.6f); if (girisKilit > 0) girisKilit -= dt; Ciz();
            var p = Pointer.current;
            if (p == null || InputLocked || Won || G.lost || girisKilit > 0) return;
            if (!p.press.wasPressedThisFrame) return;
            Vector2 sp = p.position.ReadValue();
            if (OverUI(sp)) return;
            var isin = cam.ScreenPointToRay(sp);
            if (TapFilter != null) { float u = (.1f - isin.origin.y) / Mathf.Min(-.0001f, isin.direction.y); var w = isin.origin + isin.direction * u; if (!TapFilter(new Vector2(w.x, w.z))) return; }
            // isin en once hangi karoya carpiyor? (ust yuz, on yuz: gorunen neyse o)
            int best = -1; bool yan = false; float enY = 1e9f;
            foreach (int si in G.side) { var v = views[si]; float o = slotW * .43f; if (Kutu(isin, v.hedef + new Vector3(0, Yuk * ts * yanO * .5f, 0), new Vector3(o, Yuk * ts * yanO * .5f, o / SE), out float d) && d < enY) { enY = d; best = si; yan = true; } }
            var yari = new Vector3(.5f * ts, Yuk * .5f * ts, .5f * ts / SE);
            for (int i = 0; i < views.Length; i++) { var v = views[i]; if (v.where != Where.Board) continue; if (Kutu(isin, BoardPos(G.tiles[i]) + new Vector3(0, yari.y, 0), yari, out float d) && d < enY) { enY = d; best = i; yan = false; } }
            if (best < 0) return;
            if (yan) { TapSide(best); return; }
            if (!views[best].free) { UUAudio.Error(); views[best].sal = .34f; EngelAnlat(best); return; }
            Tap(best);
        }
        static bool Kutu(Ray r, Vector3 c, Vector3 y, out float t)
        {
            t = 0; float t0 = -1e9f, t1 = 1e9f; for (int k = 0; k < 3; k++) { float o = r.origin[k] - c[k], d = r.direction[k]; if (Mathf.Abs(d) < 1e-7f) { if (Mathf.Abs(o) > y[k]) return false; continue; } float a = (-y[k] - o) / d, b = (y[k] - o) / d; if (a > b) { float q = a; a = b; b = q; } if (a > t0) t0 = a; if (b < t1) t1 = b; if (t0 > t1) return false; } t = t0; return t1 > 0;
        }

        void Tap(int i)
        {
            var r = G.Pick(i, out var matched);
            if (r == UUPick.Blocked) { UUAudio.Error(); return; }
            RaftaYerlestir(i); if (G.pair >= 0) RaftaYerlestir(G.pair);
            UUAudio.Tap(); UUHaptics.Play(UUHaptics.Kind.Light);
            if (Strokes++ == 0) FirstStroke?.Invoke();
            Musteri?.Hamle(); After(r, matched);
        }
        void RaftaYerlestir(int i) { views[i].where = Where.Shelf; views[i].kapH = 0; views[i].kap = 0; if (!gorRaf.Contains(i)) RafaKoy(i); ucacak.Add(i); }
        readonly List<int> ucacak = new List<int>();

        void TapSide(int i)
        {
            var r = G.PickSide(i, out var matched);
            if (r == UUPick.Blocked) { UUAudio.Error(); return; }
            RaftaYerlestir(i); UUAudio.Tap();
            After(r, matched);
        }

        void After(UUPick r, int[] matched)
        {
            var iki = G.pairMatched; if (matched != null) foreach (int i in matched) birlesen.Add(i); if (iki != null) foreach (int i in iki) birlesen.Add(i);
            AltinBak(matched); AltinBak(iki); RefreshFree(); Retarget(); foreach (int i in ucacak) Ucur(views[i]); ucacak.Clear();
            if (matched != null && matched.Length > 0) { Combo++; StartCoroutine(MatchCo(matched, r == UUPick.Won, Combo)); } if (iki != null) { Combo++; StartCoroutine(MatchCo(iki, r == UUPick.Won, Combo)); } if (matched == null && iki == null) Combo = 0;
            if (r == UUPick.Lost) StartCoroutine(LostCo());
            Changed?.Invoke();
        }

        IEnumerator MatchCo(int[] m, bool won, int kombo, bool rafta = true)
        {
            // uclu: rafta yan yana gelir, birlikte sicrar, havada bulusur, talas ve pirilti sacar
            if (rafta) { float b = 0; while (b < .75f) { bool ucan = false; foreach (int i in m) if (views[i].har == Har.Ucus) ucan = true; if (!ucan) break; b += UUTime.Dt; yield return null; } yield return UUTime.Wait(Az ? .02f : .045f); }
            { int k0 = G.tiles[m[0]].kind; if (k0 < itemNames.Length) { UUOrders.OnMatch(itemNames[k0]); if (UUHafta.OnMatch(itemNames[k0])) UUToast.Show(UULoc.T("hf.toast"), 2.2f); } }
            Vector3 mid = Vector3.zero; bool altin = false; foreach (int i in m) { mid += views[i].hedef; altin |= G.tiles[i].ob == UUOb.Altin; } mid /= m.Length; float s = slotW; var tepe = mid + new Vector3(0, (rafta ? 1.15f : .2f) * s, .15f * s); int n = m.Length;
            var a = new Vector3[n]; var o = new float[n]; var sirali = new List<int>(m); sirali.Sort((x, y) => views[x].hedef.x.CompareTo(views[y].hedef.x));
            for (int k = 0; k < n; k++) { var v = views[sirali[k]]; v.har = Har.El; a[k] = v.p; o[k] = v.o; birlesen.Remove(sirali[k]); } gorRaf.RemoveAll(i => Array.IndexOf(m, i) >= 0); Retarget();
            UUAudio.Play("sfx_found", 0.75f, 0.03f, 1f + Mathf.Min(kombo, 8) * 0.04f); UUHaptics.Play(UUHaptics.Kind.Medium);
            yield return UUAnim.Run(Az ? .06f : .15f, t => { float e = UUAnim.OutCubic(t); for (int k = 0; k < n; k++) { var v = views[sirali[k]]; float x = k - (n - 1) * .5f; v.p = Vector3.Lerp(a[k], tepe + new Vector3(x * .98f * s, 0, 0), e); v.o = Mathf.Lerp(o[k], rafO * 1.10f, e); v.eg = new Vector3(-14f * e, 0, -x * 9f * e); } });
            var b0 = new Vector3[n]; for (int k = 0; k < n; k++) b0[k] = views[sirali[k]].p;
            yield return UUAnim.Run(Az ? .05f : .12f, t => { float e = UUAnim.InCubic(t); for (int k = 0; k < n; k++) { var v = views[sirali[k]]; float x = k - (n - 1) * .5f; v.p = Vector3.Lerp(b0[k], tepe + new Vector3(x * .06f, x * x * .05f, 0), e); v.o = rafO * Mathf.Lerp(1.10f, .62f, e); v.eg = new Vector3(-14f, x * 50f * e, -x * (9f + 20f * e)); v.par = 1.4f * e; } });
            foreach (int i in m) views[i].where = Where.Gone; UUEfekt.Uclu(tepe, s, kombo, altin); if (UUDunya.I != null) { if (kombo >= 3) UUDunya.I.Sars(.05f * Mathf.Min(kombo, 6)); UUDunya.I.Sokak.Sevin(kombo); }
            if (kombo >= 2) UUCombo.Show(kombo, tepe + new Vector3(0, .6f, .5f) * s, cam);
            if (won || G.Won) Win();
        }

        void Win()
        {
            if (Won) return;
            Won = true; kopuk.Clear();
            if (UUDunya.I != null) { UUDunya.I.Sokak.Kutla(); UUEfekt.Konfeti(UUDunya.I.EkranNoktasi(0, -7.5f), ViewW * .8f, 90); }
            StartCoroutine(UUAnim.Delay(Az ? .5f : .95f, () => LevelWon?.Invoke()));
        }

        IEnumerator LostCo()
        {
            float b = 0; while (b < .6f) { bool ucan = false; foreach (var v in views) if (v.har == Har.Ucus) ucan = true; if (!ucan) break; b += UUTime.Dt; yield return null; }
            UUHaptics.Play(UUHaptics.Kind.Error); if (!Az) { rafSars = rafSarsT = .55f; for (int k = 0; k < gorRaf.Count; k++) views[gorRaf[k]].ezV += 6f + k * .8f; } foreach (int i in gorRaf) views[i].kapH = .35f; if (UUDunya.I != null) UUDunya.I.Sokak.Uzul();
            yield return UUTime.Wait(0.62f);
            if (G.lost) { UUAudio.Fail(); MovesRanOut?.Invoke(); }
        }

        // ---------------- guclendiriciler ----------------
        public bool CanUndo => G != null && !Won && G.shelf.Count > 0;
        public bool UseUndo()
        {
            if (G == null || Won) return false;
            int i = G.Undo();
            if (i < 0) return false;
            UsedBoosters = true; Combo = 0; Geri(i); if (G.pair >= 0) Geri(G.pair); foreach (int k in gorRaf) views[k].kapH = 0;
            UUAudio.Select(); RefreshFree(); Retarget(); Ucur(views[i], 1.2f); if (G.pair >= 0) Ucur(views[G.pair], 1.2f); foreach (var v in views) if (v.obTur != 0 && G.tiles[v.idx].ob == UUOb.Ip) v.obVar = G.alive[v.idx] && G.alive[G.tiles[v.idx].p]; Changed?.Invoke();
            return true;
        }
        void Geri(int i) { views[i].where = Where.Board; gorRaf.Remove(i); birlesen.Remove(i); }

        public bool UseShuffle()
        {
            if (G == null || Won || G.aliveCount < 2 || girisKilit > 0) return false;
            UUGen.Shuffle(G, rng); UsedBoosters = true; StartCoroutine(KaristirCo()); UUAudio.Play("sfx_shuffle", 0.7f); RefreshFree(true); Changed?.Invoke();
            return true;
        }
        IEnumerator KaristirCo()
        {   // karolar havalanir, serginin ortasinda doner, esyalar tepede degisir, yerlerine iner
            float T = Az ? .26f : .72f; girisKilit = T * .92f; foreach (var v in views) if (v.where == Where.Board) { v.har = Har.Karis; v.t = 0; v.T = T; v.yuk = Az ? .3f : 1.1f + G.tiles[v.idx].z * .35f; v.gizli = false; }
            yield return UUTime.Wait(T * .48f); foreach (var v in views) if (v.where == Where.Board) { SetItem(v); v.par = .5f; }
        }

        // Miknatis: bir ucluyu tamamlar. Donus: silinen karo sayisi.
        float mikT = -1, mikO; Vector3 mikP; Quaternion mikQ = Quaternion.identity;
        public int UseMagnet()
        {
            if (G == null || Won) return 0;
            var got = G.Magnet();
            if (got == null || got.Length == 0) return 0;
            UsedBoosters = true; UUAudio.Magnet(); AltinBak(got);
            foreach (int i in got) { var v = views[i]; v.where = Where.Shelf; v.kapH = 0; if (v.hidden) { v.hidden = false; SetItem(v); } gorRaf.Remove(i); v.har = Har.El; v.gizli = false; }
            foreach (int k in gorRaf) views[k].kapH = 0;
            RefreshFree(); Retarget(); Combo++; StartCoroutine(MiknatisCo(got, G.Won, Combo));
            Changed?.Invoke();
            return got.Length;
        }
        IEnumerator MiknatisCo(int[] m, bool won, int kombo)
        {
            // nal miknatis serginin ustune gelir, karolar kivrilarak uclarina kosar, sonra uclu orada birlesir
            float Y = Mathf.Lerp(UUDuzen.KaroAlt, UUDuzen.KaroUst, .42f); var orta = UUDunya.Ekr(0, Y, 3.0f); var bas = UUDunya.Ekr(UUDuzen.VW * .75f, Y + 1.5f, 4.2f); mikT = 0; mikO = 1.35f; mikP = bas; mikQ = Quaternion.Euler(-24, 180, 0); int n = m.Length; var a = new Vector3[n]; var o = new float[n];
            yield return UUAnim.Run(Az ? .08f : .20f, t => { mikP = Vector3.Lerp(bas, orta, UUAnim.OutCubic(t)); mikQ = Quaternion.Euler(-24, 180, Mathf.Lerp(40, 0, t)); });
            for (int k = 0; k < n; k++) { a[k] = views[m[k]].p; o[k] = views[m[k]].o; views[m[k]].kapH = 0; } var uc = orta + new Vector3(0, -.35f, -1.25f);
            yield return UUAnim.Run(Az ? .16f : .36f, t =>
            {
                mikP = orta + new Vector3(Mathf.Sin(t * 40f) * .035f, 0, 0); for (int k = 0; k < n; k++) { var v = views[m[k]]; float g = Mathf.Clamp01(t * 1.25f - k * .11f), e = g * g * (3 - 2 * g); var h = uc + new Vector3((k - (n - 1) * .5f) * slotW * .98f, 0, 0); var p = Vector3.Lerp(a[k], h, e); p.y += 1.1f * Mathf.Sin(g * Mathf.PI); p += Vector3.Cross(Vector3.up, h - a[k]).normalized * Mathf.Sin(g * Mathf.PI) * (k % 2 == 0 ? .7f : -.7f); v.p = p; v.o = Mathf.Lerp(o[k], rafO * 1.05f, e); v.eg = new Vector3(-10 * e, Mathf.Sin(g * Mathf.PI) * 22f, 0); }
            });
            foreach (int i in m) views[i].hedef = uc + new Vector3(0, 0, 0); for (int k = 0; k < n; k++) views[m[k]].hedef = uc + new Vector3((k - (n - 1) * .5f) * slotW * .98f, 0, 0); StartCoroutine(MatchCo(m, won, kombo, false)); yield return UUTime.Wait(Az ? .1f : .26f);
            var s0 = mikP; yield return UUAnim.Run(Az ? .08f : .22f, t => { mikP = Vector3.Lerp(s0, bas + new Vector3(-UUDuzen.VW * 1.6f, 0, 0), UUAnim.InCubic(t)); mikO = 1.35f * (1 - .3f * t); }); mikT = -1;
        }

        public bool CanSide => G != null && !Won && G.shelf.Count > 0 && G.side.Count == 0;
        public bool UseSide(bool asContinue = false)
        {
            if (G == null || Won || G.shelf.Count == 0) return false;
            var moved = G.MoveToSide(); foreach (int i in moved) { views[i].where = Where.Side; gorRaf.Remove(i); birlesen.Remove(i); } foreach (int k in gorRaf) views[k].kapH = 0;
            if (asContinue) Continues++; else UsedBoosters = true; foreach (int i in moved) views[i].kapH = 0;
            UUAudio.Select(); Retarget(); foreach (int i in moved) { Ucur(views[i], 1.1f, Az ? .2f : .42f); } Changed?.Invoke();
            return true;
        }

        // Bereket: bu bolumde raf 8 yuva.
        public void UseExtraSlot() { if (G == null) return; UsedBoosters = true; RafBuyut(); Changed?.Invoke(); }

        // Cirak: bolum basinda n ucluyu temizler.
        public void UseApprentice(int n) { StartCoroutine(ApprenticeCo(n)); }
        IEnumerator ApprenticeCo(int n)
        {
            InputLocked = true; yield return UUTime.Wait(Az ? .3f : .9f);
            for (int k = 0; k < n && !Won && G.aliveCount > 0; k++) { UseMagnet(); yield return UUTime.Wait(Az ? .6f : 1.05f); }
            InputLocked = false;
        }

        public int ShowHint()
        {
            if (G == null || Won) return -1;
            int i = G.Hint();
            if (i >= 0) Vurgu(views[i]);
            return i;
        }
        public bool HasMagnetTargets => G != null && !Won && (G.aliveCount > 0 || G.shelf.Count > 0);
        public void GucZipla(int i) { if (i >= 0 && i < 4) gucEzV[i] = -5.5f; }

        // ---------------- eski kodla uyum / test ----------------
        public void AddSuperStrokes(int n) { }
        public void Coach(int mech) { }

        public IEnumerator VideoPlay(int maxMoves, float gap)
        {
            for (int n = 0; n < maxMoves && !Won && !G.lost; n++)
            {
                int i = UUOyuncuBot.Choose(G, rng, 0);
                if (i == -2) TapSide(G.side[0]); else if (i >= 0) Tap(i); else break;
                yield return UUTime.Wait(gap);
            }
        }
        public void DebugAutoSolve() { StartCoroutine(VideoPlay(999, 0.14f)); }
        public void DebugWin() { if (G == null || Won) return; foreach (var v in views) v.where = Where.Gone; gorRaf.Clear(); birlesen.Clear(); Win(); }
        public void DebugShowcase(float frac = 0.5f)
        {
            Yerlestir(); int moves = Mathf.RoundToInt(G.tiles.Length * frac);
            for (int n = 0; n < moves && !Won && !G.lost; n++) { int i = UUOyuncuBot.Choose(G, rng, 0); if (i < 0) break; Tap(i); }
        }
        // deneme: kurulus animasyonunu atla
        public void Yerlestir() { foreach (var v in views) if (v.har == Har.Dusus) { v.har = Har.Izle; v.p = v.hedef; v.gizli = false; v.eg = Vector3.zero; v.ez = v.ezV = 0; } }
        // yalniz ekran turu (magaza gorseli): rafa iki cift ve bir tek koyar; ciftlerin ucuncusu tezgahta acikta kalir
        public void DebugRaf(int cift = 2)
        {
            Yerlestir(); var kullanilan = new HashSet<int>();
            for (int t = 0; t <= cift; t++)
            {
                var say = new Dictionary<int, List<int>>(); for (int i = 0; i < views.Length; i++) if (views[i].where == Where.Board && views[i].free && !views[i].hidden && G.tiles[i].ob == 0 && !kullanilan.Contains(G.tiles[i].kind)) { if (!say.TryGetValue(G.tiles[i].kind, out var l)) say[G.tiles[i].kind] = l = new List<int>(); l.Add(i); }
                int en = -1; foreach (var kv in say) if (en < 0 || kv.Value.Count > say[en].Count) en = kv.Key; if (en < 0) return; kullanilan.Add(en); int al = t < cift ? Mathf.Min(2, say[en].Count) : 1; for (int k = 0; k < al; k++) Tap(say[en][k]);
            }
        }
        // yalniz ekran turu: musteriyi memnun et / gonder
        public void DebugMusteri(bool memnun) { if (Musteri == null) return; if (memnun) { Musteri.hal = UUMusteri.Hal.Memnun; MusteriMemnun(); } else { Musteri.sabir = 0; Musteri.hal = UUMusteri.Hal.Gitti; } Changed?.Invoke(); }
        public void DebugEmptyWater()
        {
            Yerlestir();
            for (int n = 0; n < 60 && !G.lost && !Won; n++)
            {   // rafi bilerek doldur: rafta esi olmayan acik karolari al
                int pick = -1;
                for (int i = 0; i < views.Length && pick < 0; i++) if (views[i].where == Where.Board && views[i].free && G.CountInShelf(G.tiles[i].kind) == 0) pick = i;
                if (pick < 0) for (int i = 0; i < views.Length && pick < 0; i++) if (views[i].where == Where.Board && views[i].free && G.CountInShelf(G.tiles[i].kind) < 2) pick = i;
                if (pick < 0) break;
                Tap(pick);
            }
        }
        public string DebugDurum() { int ucan = 0, el = 0; foreach (var v in views) { if (v.har == Har.Ucus) ucan++; if (v.har == Har.El && v.where != Where.Gone) el++; } return "bolum " + LevelNumber + " kalan " + (G != null ? G.aliveCount : -1) + " raf " + (G != null ? G.shelf.Count : -1) + "/" + kap + " gorunenRaf " + gorRaf.Count + " bekleyen " + birlesen.Count + " ucan " + ucan + " el " + el + " kombo " + Combo + " karo " + ts.ToString("0.000") + " yuva " + slotW.ToString("0.000") + " kazandi " + Won + " kaybetti " + (G != null && G.lost); }
        // deneme: gercek dokunus yolu (ekran pikseli)
        public int DebugIsin(Vector2 sp) { var isin = cam.ScreenPointToRay(sp); int best = -1; float en = 1e9f; var yari = new Vector3(.5f * ts, Yuk * .5f * ts, .5f * ts / SE); for (int i = 0; i < views.Length; i++) if (views[i].where == Where.Board && Kutu(isin, BoardPos(G.tiles[i]) + new Vector3(0, yari.y, 0), yari, out float d) && d < en) { en = d; best = i; } return best; }
        public Vector2 DebugEkran(int i) => cam.WorldToScreenPoint(BoardPos(G.tiles[i]) + new Vector3(0, Yuk * ts, 0));
        public bool DebugAcik(int i) => views[i].free;
    }
}
