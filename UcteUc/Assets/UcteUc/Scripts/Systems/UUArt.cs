using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // Resources/Art altindaki PNG'lerden sprite uretir (ice aktarma ayarina bagli kalmadan).
    public static class UUArt
    {
        public const float PPU = 100f;
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        static Font uiFont, boldFont;

        // name: "glass", "ui_round" ... border: 9 dilim kenari (piksel)
        public static Sprite Get(string name, float border = 0f, Vector2? pivot = null, float ppu = PPU)
        {
            string key = name + "|" + border + "|" + ppu + "|" + (pivot.HasValue ? pivot.Value.ToString() : "c");
            if (cache.TryGetValue(key, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>("Art/" + name);
            if (tex == null)
            {
                Debug.LogWarning("Ucte Uc: gorsel bulunamadi: Art/" + name);
                tex = Texture2D.whiteTexture;
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var b = new Vector4(border, border, border, border);
            s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot ?? new Vector2(0.5f, 0.5f), ppu, 0,
                              SpriteMeshType.FullRect, b);
            s.name = name;
            cache[key] = s;
            return s;
        }

        // kenarlari farkli 9 dilim (sol, alt, sag, ust; piksel)
        public static Sprite Get4(string name, Vector4 kenar)
        {
            string key = name + "|4|" + kenar; if (cache.TryGetValue(key, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>("Art/" + name); if (tex == null) { Debug.LogWarning("Ucte Uc: gorsel bulunamadi: Art/" + name); tex = Texture2D.whiteTexture; }
            tex.wrapMode = TextureWrapMode.Clamp; s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), PPU, 0, SpriteMeshType.FullRect, kenar); s.name = name; cache[key] = s; return s;
        }

        // isiklandirmadan bagimsiz sprite malzemesi (2D isiklar oyunda kullanilmiyor)
        static Material spriteMat;
        public static Material SpriteMat
        {
            get
            {
                if (spriteMat == null)
                {
                    // Resources'taki malzeme (derlemede shader'in dahil olmasini garanti eder)
                    var m = Resources.Load<Material>("UU_SpriteUnlit");
                    if (m != null) spriteMat = m;
                    else
                    {
                        var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                        if (sh == null) sh = Shader.Find("Sprites/Default");
                        spriteMat = new Material(sh) { name = "UU_SpriteUnlit" };
                    }
                }
                return spriteMat;
            }
        }

        public static Sprite Round => Get("ui_round", 48f);
        public static Sprite Btn3D => Get("ui_btn", 60f);
        // boyali ahsap blok (tools/art/arayuz): boyanabilir yuz + ahsap yan. Alt kenar dilimi yan kalinligi kadar genis.
        public static Sprite BlokYuz => Get4("ab_yuz", new Vector4(60, 87, 60, 60));
        public static Sprite BlokYan => Get4("ab_yan", new Vector4(90, 126, 90, 81));
        public static Sprite BtnCircle => Get("ui_btn_circle");
        public static Sprite Ring => Get("ui_ring");
        public static Sprite CardBg => Get("ui_card2", 60f);          // simetrik kart (eskisi ui_card yamuk 9 dilim veriyordu)
        public static Sprite CardBorder => Get("ui_card_border2", 60f);
        // 2.0 arayuz takimi 3 (yapay zeka): ceviz cerceveli parsomen pencere, seritler, harita dugumleri
        public static Sprite Panel => Get("ui_panel", 70f);
        public static Sprite RibbonRed => Get("ui_ribbon_red");
        public static Sprite RibbonGreen => Get("ui_ribbon_green");
        public static Sprite Divider => Get("ui_divider");
        public static Sprite Node(string kind) => Get("node_" + kind);
        public static Sprite PillBorder => Get("ui_pill_border", 60f);
        public static Sprite Pill => Get("ui_pill", 63f);
        public static Sprite Shadow => Get("ui_shadow", 60f);
        public static Sprite Circle => Get("ui_circle");
        public static Sprite Px => Get("px");
        public static Sprite Icon(string n) => Get("ic_" + n);

        // v2.0: yapay zeka ile cizilen renkli ikonlar (tools/art2/yerlestir.py). Bunlar renklendirilmez,
        // istenen rengin yalnizca saydamligi kullanilir. Listede olmayanlar eski beyaz (renklendirilen) simgelerdir.
        static readonly System.Collections.Generic.HashSet<string> colorIcons = new System.Collections.Generic.HashSet<string>
        {   // tools/art/ikon_kes.py ile ayni liste: tum ikonlar renkli (boyanmaz)
            "settings", "restart", "close", "check", "home", "play", "lock", "star", "coin", "coins", "purse", "key",
            "undo", "shuffle", "magnet", "side", "hint", "gift", "daily", "book", "map", "trophy", "stats", "shop",
            "music", "sound_on", "sound_off", "vibrate", "globe", "eye", "question", "share", "video", "adfilm", "pin", "lantern",
            "chest", "collection", "sparkle2", "coin_base", "apprentice", "slot", "crown", "flag", "flame", "bell", "medal", "hourglass",
            "help", "moves", "motion", "hintarrow",
        };
        public static bool IsColorIcon(string n) => colorIcons.Contains(n);

        public static Font UIFont
        {
            get
            {
                if (uiFont == null) uiFont = Resources.Load<Font>("Fonts/Signika-SemiBold") ?? Builtin();
                return uiFont;
            }
        }

        public static Font BoldFont
        {
            get
            {
                if (boldFont == null) boldFont = Resources.Load<Font>("Fonts/Rowdies-Bold") ?? Builtin();
                return boldFont;
            }
        }

        static Font Builtin() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    // Renk paleti (arayuz) - Ucte Uc 2.0: boyali ahsap oyuncak (krem, ahsap, logonun turkuazi, gunes sarisi, nar kirmizisi). Lacivert kalkti (Serkan 24 Ara 22:59).
    public static class UUColors
    {
        public static readonly Color Cream = Hex("FFF6E3");
        public static readonly Color CreamDark = Hex("EBD9B4");
        public static readonly Color Ink = Hex("4A2614");
        public static readonly Color InkSoft = Hex("8A6A50");
        public static readonly Color Tea = Hex("C8383E");
        public static readonly Color TeaDark = Hex("962632");
        public static readonly Color Gold = Hex("F2B43C");
        public static readonly Color GoldDark = Hex("B8801E");
        public static readonly Color Green = Hex("2EA068");
        public static readonly Color GreenDark = Hex("1E764C");
        public static readonly Color Night = Hex("0E5459");
        public static readonly Color NightPanel = Hex("14767A");
        public static readonly Color Wood = Hex("C08A4C");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        public static Color A(Color c, float a) { c.a = a; return c; }
    }
}
