using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace UcteUc
{
    // Oyun tahtasi (dunya uzayi): katmanli karolar + 7 yuvali raf + yan tezgah. Kurallar UUGame'de (Core/UURules.cs).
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
        public Vector3 HintPos() { int i = G == null ? -1 : G.Hint(); return i >= 0 ? BoardPos(G.tiles[i]) : Vector3.zero; }

        enum Where { Board, Shelf, Side, Gone }
        sealed class View
        {
            public int idx; public Transform tr; public SpriteRenderer baseSR, sideSR, itemSR;
            public Vector3 target; public float scale = 1f, targetScale = 1f; public Where where; public bool free; public float shade = 1f;
            public bool hidden;   // cuvalli karo: ustu acilana kadar icindeki esya gorunmez
            public SpriteRenderer obSR, ekSR; public readonly List<SpriteRenderer> pip = new List<SpriteRenderer>(); public bool obAcik;   // engel gorseli, kose rozeti (anahtar / altin), vitrin sayaci
        }

        const float ViewHalf = 10f;
        Camera cam;
        Transform tileRoot;
        SpriteRenderer shelfBg, bg;
        readonly List<SpriteRenderer> slots = new List<SpriteRenderer>();
        View[] views = new View[0];
        string[] itemNames = new string[0];
        float tileSize = 1.6f, slotSize = 1.2f, shelfY, sideY;
        Vector2 origin;
        System.Random rng = new System.Random(1);
        static readonly Color TileFace = new Color(1f, 0.973f, 0.91f), TileSide = new Color(0.77f, 0.63f, 0.44f);
        static readonly Color ShelfWood = new Color(0.47f, 0.31f, 0.17f), SlotWood = new Color(0.36f, 0.23f, 0.12f);
        static readonly Color[] Fallback = { Hex(0xE5484D), Hex(0x3E63DD), Hex(0x30A46C), Hex(0xF5A524), Hex(0x8E4EC6), Hex(0x12A594), Hex(0xE93D82), Hex(0x978365),
                                             Hex(0x0091FF), Hex(0x99D52A), Hex(0xF76808), Hex(0x6E56CF), Hex(0x00A2C7), Hex(0xD6409F), Hex(0x46A758), Hex(0xAD7F58) };
        static Color Hex(int v) => new Color(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f);

        public static UUBoard Create(Transform parent, Camera cam)
        {
            var go = new GameObject("Tahta");
            go.transform.SetParent(parent, false);
            var b = go.AddComponent<UUBoard>();
            I = b; b.cam = cam; b.Build();
            return b;
        }

        SpriteRenderer SR(string n, int order, Transform parent)
        {
            var go = new GameObject(n);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order; sr.sharedMaterial = UUArt.SpriteMat;
            return sr;
        }

        void Build()
        {
            bg = SR("Zemin", -100, transform);
            if (Resources.Load<Texture2D>("Art/bg_tezgah") != null) bg.sprite = UUArt.Get("bg_tezgah");
            tileRoot = new GameObject("Karolar").transform; tileRoot.SetParent(transform, false);
            shelfBg = SR("Raf", -50, transform);
            shelfBg.sprite = UUArt.Get("ui_raf", 70f); shelfBg.drawMode = SpriteDrawMode.Sliced; shelfBg.color = Color.white;
            for (int i = 0; i < 8; i++)
            {
                var s = SR("Yuva", -40, transform);
                s.sprite = UUArt.Get("ui_yuva"); s.color = Color.white;
                slots.Add(s);
            }
            FitCamera();
        }

        public float ViewH => cam.orthographicSize * 2f;
        public float ViewW => ViewH * UUSutun.Oran;
        public float ViewTop => cam.transform.position.y + cam.orthographicSize;

        public void FitCamera()
        {
            cam.orthographic = true; cam.orthographicSize = ViewHalf;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.backgroundColor = new Color(0.02f, 0.19f, 0.25f);
            if (bg.sprite != null) { var bs = bg.sprite.bounds.size; bg.transform.localScale = Vector3.one * Mathf.Max(ViewW / bs.x, ViewH / bs.y); }
            Layout();
        }

        int lastW, lastH;
        void LateUpdate()
        {
            if (Screen.width != lastW || Screen.height != lastH) { lastW = Screen.width; lastH = Screen.height; FitCamera(); }
        }

        // yerlesim: ust HUD (~%17) | tahta | yan tezgah | raf | guclendirici cubugu (~%16)
        void Layout()
        {
            float vw = ViewW, vh = ViewH;
            int cap = G != null ? G.capacity : 7;
            slotSize = Mathf.Min(vw * 0.94f / (cap + 0.35f), 1.5f);
            shelfY = -ViewHalf + vh * 0.205f;
            sideY = shelfY + slotSize * 1.12f;
            float sw = slotSize * cap + slotSize * 0.3f;
            float rk = Mathf.Max(0.35f, slotSize * 0.55f); shelfBg.transform.localScale = Vector3.one * rk; shelfBg.size = new Vector2(sw + slotSize * 0.16f, slotSize * 1.42f) / rk; shelfBg.transform.position = new Vector3(0, shelfY - slotSize * 0.02f, 0);
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].enabled = i < cap && shelfBg.enabled;
                slots[i].transform.localScale = Vector3.one * (slotSize * 0.93f / 1.6f);
                slots[i].transform.position = SlotPos(i, cap);
            }
            if (G == null) return;
            int maxX = 0, maxY = 0, maxZ = 0;
            foreach (var t in G.tiles) { maxX = Mathf.Max(maxX, t.x + 2); maxY = Mathf.Max(maxY, t.y + 2); maxZ = Mathf.Max(maxZ, t.z); }
            float top = ViewHalf - vh * (Musteri != null ? 0.198f : 0.125f), bottom = sideY + slotSize * 0.62f;
            float areaW = vw * 0.90f, areaH = top - bottom;
            tileSize = Mathf.Min(areaW / (maxX * 0.5f), areaH / (maxY * 0.5f + maxZ * 0.07f), 2.1f);
            origin = new Vector2(-maxX * 0.25f * tileSize, (top + bottom) * 0.5f - (maxY * 0.5f + maxZ * 0.07f) * 0.5f * tileSize);
            foreach (var v in views) Style(v);
            Retarget();
        }

        Vector3 SlotPos(int i, int cap) => new Vector3((i - (cap - 1) * 0.5f) * slotSize, shelfY, 0);
        Vector3 BoardPos(UUTile t) => new Vector3(origin.x + (t.x + 1) * 0.5f * tileSize, origin.y + (t.y + 1) * 0.5f * tileSize + t.z * 0.07f * tileSize, 0);

        void Style(View v)
        {
            float s = 1f;      // yerel olcek 1 = tileSize
            v.baseSR.transform.localScale = Vector3.one * (tileSize * 0.965f / 2.56f) * s;          // karo.png 256x280, 100 PPU
            v.baseSR.transform.localPosition = new Vector3(0, -tileSize * 0.045f, 0);
            v.sideSR.transform.localScale = Vector3.one * (tileSize * 0.965f / 2.48f);
            v.sideSR.transform.localPosition = new Vector3(tileSize * 0.02f, -tileSize * 0.09f, 0);
            var sp = v.itemSR.sprite;
            if (sp != null)
            {
                float m = Mathf.Max(sp.bounds.size.x, sp.bounds.size.y);
                v.itemSR.transform.localScale = Vector3.one * (tileSize * 0.72f / Mathf.Max(0.01f, m));
                v.itemSR.transform.localPosition = new Vector3(0, tileSize * 0.035f, 0);
            }
            if (v.obSR != null)
            {
                bool ip = G.tiles[v.idx].ob == UUOb.Ip; v.obSR.transform.localScale = Vector3.one * (tileSize * (ip ? 1.30f : 0.95f) / Mathf.Max(0.01f, v.obSR.sprite.bounds.size.x));
                v.obSR.transform.localPosition = ip ? new Vector3(tileSize * 0.5f, tileSize * 0.05f, 0) : new Vector3(0, tileSize * 0.03f, 0);
                for (int k = 0; k < v.pip.Count; k++) { v.pip[k].transform.localScale = Vector3.one * (tileSize * 0.15f / Mathf.Max(0.01f, v.pip[k].sprite.bounds.size.x)); v.pip[k].transform.localPosition = new Vector3((k - (v.pip.Count - 1) * 0.5f) * tileSize * 0.17f, -tileSize * 0.33f, 0); }
            }
            if (v.ekSR != null) { v.ekSR.transform.localScale = Vector3.one * (tileSize * 0.40f / Mathf.Max(0.01f, v.ekSR.sprite.bounds.size.x)); v.ekSR.transform.localPosition = new Vector3(tileSize * 0.32f, tileSize * 0.36f, 0); }
        }

        // ---------------- bolum yukleme ----------------
        public void LoadLevel(int number) => LoadDef(number, UULevels.Get(number));
        public void LoadDaily(LevelDef d) => LoadDef(0, d);
        public void Restart() => LoadDef(LevelNumber, IsDaily ? Def : UULevels.Get(LevelNumber));
        public void NextLevel(int number, Action done) { LoadLevel(number); done?.Invoke(); }

        void LoadDef(int number, LevelDef def)
        {
            StopAllCoroutines();
            foreach (var v in views) if (v.tr != null) Destroy(v.tr.gameObject);
            Def = def; LevelNumber = number;
            var lv = new UULevel { number = def.level.number, capacity = def.level.capacity, band = def.level.band, tiles = (UUTile[])def.level.tiles.Clone() };
            G = new UUGame(lv); Musteri = UUMusteri.Kur(number, IsDaily, lv); tutorialToast = 0;
            Won = false; UsedBoosters = false; Continues = 0; Combo = 0; Strokes = 0; WaterByAd = 0; WaterBought = 0;
            rng = new System.Random(number * 17 + 3);
            int kinds = 0; foreach (var t in G.tiles) kinds = Mathf.Max(kinds, t.kind + 1);
            itemNames = UULevels.ItemsFor(number, kinds);
            views = new View[G.tiles.Length];
            for (int i = 0; i < views.Length; i++) views[i] = MakeView(i);
            // ENGEL: cuvalli karolar (30. bolumden sonra). Ustu kapali karolarin bir kismi cuval icinde baslar; kural degismez,
            // yalnizca bilgi gizlenir (bolumler yine cozulebilir). Oran 30. bolumde %10, 150. bolumde %40.
            float sackFrac = number >= SackLevel ? Mathf.Lerp(0.10f, 0.40f, Mathf.InverseLerp(SackLevel, 150, number)) : number <= 0 ? 0.2f : 0f;
            if (sackFrac > 0f)
                for (int i = 0; i < views.Length; i++)
                {
                    uint h = (uint)(number * 73856093) ^ (uint)(i * 19349663); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
                    if (!G.IsFree(i) && (h % 1000) < sackFrac * 1000f) { views[i].hidden = true; SetItem(views[i]); }
                }
            Layout();
            foreach (var v in views) { v.tr.position = v.target + new Vector3(0, 0.6f + G.tiles[v.idx].z * 0.25f, 0); v.scale = 0.2f; }
            SetVisible(true);
            RefreshFree(true);
            Changed?.Invoke();
        }

        View MakeView(int i)
        {
            var go = new GameObject("Karo" + i); go.transform.SetParent(tileRoot, false);
            var v = new View { idx = i, tr = go.transform, where = Where.Board };
            v.sideSR = SR("Kenar", 0, go.transform); v.baseSR = SR("Yuz", 1, go.transform); v.itemSR = SR("Esya", 2, go.transform);
            v.baseSR.sprite = UUArt.Get("karo"); v.sideSR.sprite = UUArt.Get("karo_golge");
            SetItem(v);
            var t = G.tiles[i];
            if (t.ob == UUOb.Kilit || t.ob == UUOb.Vitrin || t.ob == UUOb.Ip && t.p > i)
            {
                v.obSR = SR("Engel", 3, go.transform); v.obSR.sprite = UUArt.Get(t.ob == UUOb.Kilit ? "ob_zincir" : t.ob == UUOb.Vitrin ? "ob_vitrin" : "ob_ip");
                if (t.ob == UUOb.Vitrin) for (int k = 0; k < t.p; k++) { var q = SR("Sayac", 4, go.transform); q.sprite = UUArt.Get("ob_altin"); v.pip.Add(q); }
            }
            bool anahtar = G.IsKey(i); if (anahtar || t.ob == UUOb.Altin) { v.ekSR = SR("Rozet", 5, go.transform); v.ekSR.sprite = UUArt.Get(anahtar ? "ob_anahtar" : "ob_altin"); }
            return v;
        }

        // ---------------- engeller ----------------
        public UUMusteri Musteri { get; private set; }     // bu bolumun musterisi (yoksa null)
        public string EsyaAdi(int kind) => kind >= 0 && kind < itemNames.Length ? itemNames[kind] : null;
        public event Action<int> CoinGift;                 // altin karo / musteri bahsisi
        int tutorialToast;
        void EngelGuncelle(bool instant)
        {
            foreach (var v in views)
            {
                if (v.ekSR != null && v.where != Where.Board && v.where != Where.Gone && G.tiles[v.idx].ob != UUOb.Altin) v.ekSR.enabled = false;
                if (v.obSR == null) continue; var t = G.tiles[v.idx]; bool kapali = t.ob == UUOb.Ip ? G.alive[v.idx] && G.alive[t.p] : G.Blocked(v.idx);
                if (t.ob == UUOb.Vitrin) { int kalan = Mathf.Max(0, t.p - G.matches); for (int k = 0; k < v.pip.Count; k++) v.pip[k].enabled = kapali && k < kalan; if (kapali && kalan < v.pip.Count) for (int k = 0; k < kalan; k++) v.pip[k].transform.localPosition = new Vector3((k - (kalan - 1) * 0.5f) * tileSize * 0.17f, -tileSize * 0.33f, 0); }
                if (kapali == v.obSR.enabled && !(instant && !kapali)) continue;
                if (!kapali && !instant && v.obSR.enabled) { StartCoroutine(EngelAc(v)); if (UUFx.I != null) UUFx.I.Sparkles(v.tr.position, new Color(1f, 0.88f, 0.5f), 10, tileSize * 0.7f); UUAudio.Play(t.ob == UUOb.Ip ? "sfx_select" : t.ob == UUOb.Vitrin ? "sfx_cam" : "sfx_zincir", 0.6f, 0.03f, t.ob == UUOb.Ip ? 1.25f : 1f); v.scale = 1.15f; }
                else v.obSR.enabled = kapali;
            }
        }
        IEnumerator EngelAc(View v)
        {
            var sr = v.obSR; var kop = new GameObject("EngelAcilis").AddComponent<SpriteRenderer>(); kop.transform.SetParent(transform, false); kop.sprite = sr.sprite; kop.sharedMaterial = UUArt.SpriteMat; kop.sortingOrder = 25000; kop.transform.position = sr.transform.position; float o = sr.transform.lossyScale.x; sr.enabled = false; var p0 = kop.transform.position;
            yield return UUAnim.Run(0.42f, t => { if (kop == null) return; kop.transform.localScale = Vector3.one * o * (1f + 0.35f * t); kop.transform.position = p0 + new Vector3(0, -tileSize * 0.5f * t * t, 0); kop.transform.localRotation = Quaternion.Euler(0, 0, 14f * t); kop.color = new Color(1, 1, 1, 1f - t); });
            if (kop != null) Destroy(kop.gameObject);
        }
        // kapali karoya dokununca: neden alinamadigini soyle, gerekli karoyu goster
        void EngelAnlat(int i)
        {
            var t = G.tiles[i]; if (G.Covered(i) || !G.Blocked(i)) return;
            if (t.ob == UUOb.Kilit) { UUToast.Show(UULoc.T("ob.kilit"), 2f); StartCoroutine(UUAnim.Punch(views[t.p].tr, 0.22f, 0.5f)); }
            else if (t.ob == UUOb.Vitrin) UUToast.Show(UULoc.F("ob.vitrin", Mathf.Max(1, t.p - G.matches)), 2f);
            else if (t.ob == UUOb.Ip) { UUToast.Show(UULoc.T("ob.ip"), 2f); StartCoroutine(Wobble(views[t.p])); }
        }
        void AltinBak(int[] m)
        {
            if (m == null) return; foreach (int i in m) if (G.tiles[i].ob == UUOb.Altin) { UUSave.coins += AltinAkce; UUSave.Save(); UUToast.Show(UULoc.F("ob.altin", AltinAkce), 1.6f); CoinGift?.Invoke(AltinAkce); }
            if (Musteri != null && !IsDead(m) && Musteri.Eslesti(G.tiles[m[0]].kind)) MusteriMemnun();
        }
        static bool IsDead(int[] m) => m.Length == 0;
        public const int AltinAkce = 8;
        // memnun musteri raf ustune bir tepsi daha koyar: bu bolumde 8. yuva + bahsis
        void MusteriMemnun() { G.SetCapacity(8); UUSave.coins += UUMusteri.Bahsis; UUSave.Save(); Layout(); CoinGift?.Invoke(UUMusteri.Bahsis); if (UUFx.I != null) UUFx.I.Sparkles(new Vector3(0, shelfY, 0), new Color(1f, 0.85f, 0.4f), 18, slotSize * 2f); }

        public const int SackLevel = 30;
        static readonly Color SackFace = new Color(0.95f, 0.88f, 0.76f);

        void SetItem(View v)
        {
            if (v.hidden)
            {   // cuval: lacivert karo + soru isareti
                v.itemSR.sprite = UUArt.Get("ob_cuval"); v.itemSR.color = Color.white; v.itemSR.transform.localRotation = Quaternion.identity;
                Style(v); Shade(v);
                return;
            }
            int kind = G.tiles[v.idx].kind;
            string name = kind < itemNames.Length ? itemNames[kind] : null;
            var tex = name != null ? Resources.Load<Texture2D>("Art/" + name) : null;
            if (tex != null) { v.itemSR.sprite = UUArt.Get(name); v.itemSR.color = Color.white; v.itemSR.transform.localRotation = Quaternion.identity; }
            else
            {   // gorsel henuz yok: tur basina renk + bicim (daire / kare / dondurulmus kare)
                v.itemSR.sprite = (kind / Fallback.Length + kind) % 3 == 0 ? UUArt.Circle : UUArt.Round;
                v.itemSR.transform.localRotation = Quaternion.Euler(0, 0, kind % 3 == 2 ? 45 : 0);
                v.itemSR.color = Fallback[kind % Fallback.Length];
            }
            Style(v); Shade(v);
        }

        void Shade(View v)
        {
            float k = v.shade;
            var item = v.itemSR.color; float a = item.a;
            if (v.hidden)
            {
                v.baseSR.color = Golge(k, SackFace); v.sideSR.color = new Color(1f, 1f, 1f, 0.85f); v.itemSR.color = Golge(k, Color.white); if (v.ekSR != null) v.ekSR.color = Golge(Mathf.Max(k, 0.85f), Color.white); if (v.obSR != null) v.obSR.color = Golge(Mathf.Max(k, 0.8f), Color.white);
                return;
            }
            v.baseSR.color = Golge(k, G != null && G.tiles[v.idx].ob == UUOb.Altin ? GoldFace : Color.white);
            v.sideSR.color = new Color(1f, 1f, 1f, 0.85f); if (v.ekSR != null) v.ekSR.color = Golge(Mathf.Max(k, 0.85f), Color.white); if (v.obSR != null) v.obSR.color = Golge(Mathf.Max(k, 0.8f), Color.white);
            var basec = G != null && Resources.Load<Texture2D>("Art/" + (G.tiles[v.idx].kind < itemNames.Length ? itemNames[G.tiles[v.idx].kind] : "-")) != null ? Color.white : Fallback[G.tiles[v.idx].kind % Fallback.Length];
            var ic = Golge(k, basec); ic.a = a; v.itemSR.color = ic;
        }
        // kapali karolar griye degil, masa ortusunun mavisine dogru koyulasir; derinlik arttikca daha koyu
        static Color Golge(float k, Color c) => new Color(c.r * k, c.g * Mathf.Lerp(0.09f, 1f, k), c.b * Mathf.Lerp(0.18f, 1f, k), 1f);
        static readonly Color GoldFace = new Color(1f, 0.86f, 0.50f);

        void Order(View v, int baseOrder)
        {
            v.sideSR.sortingOrder = baseOrder; v.baseSR.sortingOrder = baseOrder + 1; v.itemSR.sortingOrder = baseOrder + 2;
            if (v.obSR != null) v.obSR.sortingOrder = baseOrder + 6; foreach (var q in v.pip) q.sortingOrder = baseOrder + 7; if (v.ekSR != null) v.ekSR.sortingOrder = baseOrder + 7;
        }

        void RefreshFree(bool instant = false)
        {
            foreach (var v in views)
            {
                if (v.where != Where.Board) continue;
                v.free = G.IsFree(v.idx);
                if (v.hidden && v.free)
                {   // ustu acildi: cuval acilir, esya gorunur
                    v.hidden = false; SetItem(v);
                    if (!instant) { v.scale = 1.18f; UUAudio.Play("sfx_cuval", 0.45f, 0.06f); }
                }
                float want = v.free ? 1f : !G.Covered(v.idx) ? 0.92f : Derinlik(v.idx) == 1 ? 0.70f : 0.50f;
                if (Mathf.Abs(want - v.shade) > 0.001f) { v.shade = want; Shade(v); }
            }
            EngelGuncelle(instant);
        }

        // ustunde kac kat var (1 = tek kat)
        int Derinlik(int i) { int z = G.tiles[i].z, en = 0; for (int j = 0; j < G.tiles.Length; j++) if (G.alive[j] && G.tiles[j].z > z && Mathf.Abs(G.tiles[j].x - G.tiles[i].x) < 2 && Mathf.Abs(G.tiles[j].y - G.tiles[i].y) < 2) en = Mathf.Max(en, G.tiles[j].z - z); return en; }

        void Retarget()
        {
            if (G == null) return;
            foreach (var v in views)
            {
                if (v.where != Where.Board) continue;
                var t = G.tiles[v.idx];
                v.target = BoardPos(t); v.targetScale = 1f;
                Order(v, t.z * 1000 + (60 - t.y) * 8 + (t.x % 2) * 3);
            }
            for (int k = 0; k < G.shelf.Count; k++)
            {
                var v = views[G.shelf[k]];
                if (v.hidden) { v.hidden = false; SetItem(v); }
                v.target = SlotPos(k, G.capacity); v.targetScale = slotSize * 0.97f / tileSize; Order(v, 20000 + k * 4);
            }
            for (int k = 0; k < G.side.Count; k++)
            {
                var v = views[G.side[k]];
                if (v.hidden) { v.hidden = false; SetItem(v); }
                v.target = new Vector3((k - (G.side.Count - 1) * 0.5f) * slotSize * 0.95f, sideY, 0); v.targetScale = slotSize * 0.8f / tileSize; Order(v, 19000 + k * 4);
            }
        }

        public void SetVisible(bool vis)
        {
            tileRoot.gameObject.SetActive(vis); bg.enabled = vis;
            shelfBg.enabled = vis;
            for (int i = 0; i < slots.Count; i++) slots[i].enabled = vis && i < (G != null ? G.capacity : 7);
        }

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
            if (G == null) return;
            float dt = Mathf.Min(0.05f, UUTime.Dt), k = 1f - Mathf.Exp(-dt * 16f);
            foreach (var v in views)
            {
                if (v.where == Where.Gone || v.tr == null) continue;
                v.tr.position = Vector3.Lerp(v.tr.position, v.target, k);
                v.scale = Mathf.Lerp(v.scale, v.targetScale, k);
                v.tr.localScale = Vector3.one * v.scale;
            }
            var p = Pointer.current;
            if (p == null || InputLocked || Won || G.lost || !tileRoot.gameObject.activeSelf) return;
            if (!p.press.wasPressedThisFrame) return;
            Vector2 sp = p.position.ReadValue();
            if (OverUI(sp)) return;
            Vector3 w = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, 10f)); w.z = 0;
            if (TapFilter != null && !TapFilter(w)) return;
            // yan tezgah
            foreach (int si in G.side)
                if (Mathf.Abs(w.x - views[si].target.x) < slotSize * 0.45f && Mathf.Abs(w.y - views[si].target.y) < slotSize * 0.45f) { TapSide(si); return; }
            int best = -1, bestZ = -1; bool blockedHit = false;
            for (int i = 0; i < views.Length; i++)
            {
                var v = views[i];
                if (v.where != Where.Board) continue;
                var c = BoardPos(G.tiles[i]);
                if (Mathf.Abs(w.x - c.x) > tileSize * 0.5f || Mathf.Abs(w.y - c.y) > tileSize * 0.5f) continue;
                if (G.tiles[i].z > bestZ) { bestZ = G.tiles[i].z; best = i; blockedHit = !v.free; }
            }
            if (best < 0) return;
            if (blockedHit) { UUAudio.Error(); StartCoroutine(Wobble(views[best])); EngelAnlat(best); return; }
            Tap(best);
        }

        void Tap(int i)
        {
            var r = G.Pick(i, out var matched);
            if (r == UUPick.Blocked) { UUAudio.Error(); return; }
            views[i].where = Where.Shelf; views[i].shade = 1f; Shade(views[i]);
            if (G.pair >= 0) { var es = views[G.pair]; es.where = Where.Shelf; es.shade = 1f; Shade(es); }
            UUAudio.Tap(); UUHaptics.Play(UUHaptics.Kind.Light);
            if (Strokes++ == 0) FirstStroke?.Invoke();
            Musteri?.Hamle(); After(r, matched);
        }

        void TapSide(int i)
        {
            var r = G.PickSide(i, out var matched);
            if (r == UUPick.Blocked) { UUAudio.Error(); return; }
            views[i].where = Where.Shelf; UUAudio.Tap();
            After(r, matched);
        }

        void After(UUPick r, int[] matched)
        {
            AltinBak(matched); AltinBak(G.pairMatched); RefreshFree(); Retarget(); var iki = G.pairMatched;
            if (matched != null && matched.Length > 0) { Combo++; StartCoroutine(MatchCo(matched, r == UUPick.Won)); } if (iki != null) { Combo++; StartCoroutine(MatchCo(iki, r == UUPick.Won)); } if (matched == null && iki == null) Combo = 0;
            if (r == UUPick.Lost) StartCoroutine(LostCo());
            Changed?.Invoke();
        }

        IEnumerator MatchCo(int[] m, bool won)
        {
            // uclu: ortadaki yuvada bulusur, buyur, kaybolur
            Vector3 mid = Vector3.zero; foreach (int i in m) { views[i].where = Where.Gone; mid += views[i].target; }
            mid /= m.Length;
            var start = new Vector3[m.Length]; for (int a = 0; a < m.Length; a++) start[a] = views[m[a]].tr.position;
            float s0 = slotSize * 0.97f / tileSize;
            yield return UUAnim.Run(0.16f, t => { for (int a = 0; a < m.Length; a++) { var v = views[m[a]]; v.tr.position = Vector3.Lerp(start[a], v.target, UUAnim.OutCubic(t)); v.tr.localScale = Vector3.one * Mathf.Lerp(v.scale, s0, t); } });
            { int k0 = G.tiles[m[0]].kind; if (k0 < itemNames.Length) { UUOrders.OnMatch(itemNames[k0]); if (UUHafta.OnMatch(itemNames[k0])) UUToast.Show(UULoc.T("hf.toast"), 2.2f); } }
            UUAudio.Play("sfx_found", 0.75f, 0.03f, 1f + Mathf.Min(Combo, 8) * 0.04f);
            UUHaptics.Play(UUHaptics.Kind.Medium);
            if (UUFx.I != null) UUFx.I.Sparkles(mid, new Color(1f, 0.9f, 0.5f), 12, slotSize * 0.9f);
            if (Combo >= 2) UUCombo.Show(Combo, mid + new Vector3(0, slotSize, 0), cam);
            yield return UUAnim.Run(0.2f, t =>
            {
                for (int a = 0; a < m.Length; a++)
                {
                    var v = views[m[a]];
                    v.tr.position = Vector3.Lerp(v.target, mid, UUAnim.InCubic(t));
                    v.tr.localScale = Vector3.one * s0 * (t < 0.4f ? 1f + t * 0.6f : Mathf.Lerp(1.24f, 0f, (t - 0.4f) / 0.6f));
                }
            });
            foreach (int i in m) if (views[i].tr != null) views[i].tr.gameObject.SetActive(false);
            if (won || G.Won) Win();
        }

        void Win()
        {
            if (Won) return;
            Won = true;
            if (UUFx.I != null) UUFx.I.Confetti(new Vector3(0, 2, 0), ViewW * 0.9f);
            StartCoroutine(UUAnim.Delay(0.45f, () => LevelWon?.Invoke()));
        }

        IEnumerator LostCo()
        {
            UUHaptics.Play(UUHaptics.Kind.Error);
            yield return UUTime.Wait(0.55f);
            if (G.lost) { UUAudio.Fail(); MovesRanOut?.Invoke(); }
        }

        IEnumerator Wobble(View v)
        {
            var q = v.tr;
            yield return UUAnim.Run(0.22f, t => { if (q != null) q.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * Mathf.PI * 4f) * 5f * (1f - t)); });
            if (q != null) q.localRotation = Quaternion.identity;
        }

        // ---------------- guclendiriciler ----------------
        public bool CanUndo => G != null && !Won && G.shelf.Count > 0;
        public bool UseUndo()
        {
            if (G == null || Won) return false;
            int i = G.Undo();
            if (i < 0) return false;
            views[i].where = Where.Board; if (G.pair >= 0) views[G.pair].where = Where.Board; UsedBoosters = true; Combo = 0; foreach (var v in views) if (v.ekSR != null && v.where == Where.Board) v.ekSR.enabled = true;
            UUAudio.Select(); RefreshFree(); Retarget(); Changed?.Invoke();
            return true;
        }

        public bool UseShuffle()
        {
            if (G == null || Won || G.aliveCount < 2) return false;
            UUGen.Shuffle(G, rng); UsedBoosters = true;
            foreach (var v in views) if (v.where == Where.Board) { SetItem(v); v.scale = 0.75f; }
            UUAudio.Play("sfx_shuffle", 0.7f); RefreshFree(true); Changed?.Invoke();
            return true;
        }

        // Miknatis: bir ucluyu tamamlar. Donus: silinen karo sayisi.
        public int UseMagnet()
        {
            if (G == null || Won) return 0;
            var got = G.Magnet();
            if (got == null || got.Length == 0) return 0;
            UsedBoosters = true; UUAudio.Magnet(); AltinBak(got);
            foreach (int i in got) { views[i].where = Where.Shelf; views[i].shade = 1f; Shade(views[i]); views[i].target = new Vector3(0, sideY + slotSize, 0); Order(views[i], 30000); }
            RefreshFree(); Retarget();
            foreach (int i in got) views[i].target = new Vector3(0, sideY + slotSize, 0);
            Combo++; StartCoroutine(MatchCo(got, G.Won));
            Changed?.Invoke();
            return got.Length;
        }

        public bool CanSide => G != null && !Won && G.shelf.Count > 0 && G.side.Count == 0;
        public bool UseSide(bool asContinue = false)
        {
            if (G == null || Won || G.shelf.Count == 0) return false;
            var moved = G.MoveToSide();
            foreach (int i in moved) views[i].where = Where.Side;
            if (asContinue) Continues++; else UsedBoosters = true;
            UUAudio.Select(); Retarget(); Changed?.Invoke();
            return true;
        }

        // Bereket: bu bolumde raf 8 yuva.
        public void UseExtraSlot() { if (G == null) return; G.SetCapacity(8); UsedBoosters = true; Layout(); Changed?.Invoke(); }

        // Cirak: bolum basinda n ucluyu temizler.
        public void UseApprentice(int n) { StartCoroutine(ApprenticeCo(n)); }
        IEnumerator ApprenticeCo(int n)
        {
            InputLocked = true;
            for (int k = 0; k < n && !Won && G.aliveCount > 0; k++) { UseMagnet(); yield return UUTime.Wait(0.5f); }
            InputLocked = false;
        }

        public int ShowHint()
        {
            if (G == null || Won) return -1;
            int i = G.Hint();
            if (i >= 0) StartCoroutine(UUAnim.Punch(views[i].tr, 0.18f, 0.4f));
            return i;
        }
        public bool HasMagnetTargets => G != null && !Won && (G.aliveCount > 0 || G.shelf.Count > 0);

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
        public void DebugWin() { if (G == null || Won) return; foreach (var v in views) { v.where = Where.Gone; if (v.tr != null) v.tr.gameObject.SetActive(false); } Win(); }
        public void DebugShowcase(float frac = 0.5f)
        {
            int moves = Mathf.RoundToInt(G.tiles.Length * frac);
            for (int n = 0; n < moves && !Won && !G.lost; n++) { int i = UUOyuncuBot.Choose(G, rng, 0); if (i < 0) break; Tap(i); }
        }
        // yalniz ekran turu (magaza gorseli): rafa iki cift ve bir tek koyar; ciftlerin ucuncusu tezgahta acikta kalir
        public void DebugRaf(int cift = 2)
        {
            var kullanilan = new HashSet<int>();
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
            for (int n = 0; n < 60 && !G.lost && !Won; n++)
            {   // rafi bilerek doldur: rafta esi olmayan acik karolari al
                int pick = -1;
                for (int i = 0; i < views.Length && pick < 0; i++) if (views[i].where == Where.Board && views[i].free && G.CountInShelf(G.tiles[i].kind) == 0) pick = i;
                if (pick < 0) for (int i = 0; i < views.Length && pick < 0; i++) if (views[i].where == Where.Board && views[i].free && G.CountInShelf(G.tiles[i].kind) < 2) pick = i;
                if (pick < 0) break;
                Tap(pick);
            }
        }
    }
}
