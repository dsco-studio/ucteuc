using UnityEngine;

namespace UcteUc
{
    // Siparis Defteri (Ucte Uc'e ozgu): Hayri Usta'nin musterileri belirli esyalardan takim ister.
    // Bolumlerde o esyanin her uclusu bir takim sayilir; dolan siparis teslim edilince Akce verir, yerine yenisi gelir.
    public static class UUOrders
    {
        public const int Slots = 3;
        const string P = "uu1_ord";

        public struct Order { public string item; public int need, have; public int Reward => need * 14; public bool Ready => have >= need; }

        static Order[] list;
        public static int Delivered { get => PlayerPrefs.GetInt(P + "N", 0); private set => PlayerPrefs.SetInt(P + "N", value); }

        public static Order[] All { get { Ensure(); return list; } }

        static void Ensure()
        {
            if (list != null) return;
            list = new Order[Slots];
            for (int i = 0; i < Slots; i++)
            {
                var p = PlayerPrefs.GetString(P + i, "").Split('|');
                int need = 0, have = 0;
                if (p.Length == 3 && int.TryParse(p[1], out need) && int.TryParse(p[2], out have) && need > 0 && Resources.Load<Texture2D>("Art/" + p[0]) != null)
                    list[i] = new Order { item = p[0], need = need, have = have };
                else { list[i] = Make(i); Store(i); }
            }
        }

        static void Store(int i) { PlayerPrefs.SetString(P + i, list[i].item + "|" + list[i].need + "|" + list[i].have); }

        // Yeni siparis: oyuncunun bulundugu dukkanin esyalarindan, defterde olmayan biri; 4-7 takim.
        static Order Make(int slot)
        {
            int shop = UULevels.ShopOf(UUSave.level);
            var rng = new System.Random(unchecked(System.Environment.TickCount * 31 + slot * 977 + Delivered * 13));
            string item = null;
            for (int t = 0; t < 40; t++)
            {
                string c = UULevels.ItemName(shop, rng.Next(UULevels.ItemsPerShop));
                bool used = false;
                for (int j = 0; j < Slots; j++) if (j != slot && list[j].item == c) used = true;
                if (!used) { item = c; break; }
            }
            return new Order { item = item ?? UULevels.ItemName(shop, slot), need = 4 + rng.Next(4), have = 0 };
        }

        // Tahtada bir uclu eslesti.
        public static void OnMatch(string item)
        {
            if (string.IsNullOrEmpty(item)) return;
            Ensure();
            for (int i = 0; i < Slots; i++)
                if (list[i].item == item && !list[i].Ready) { list[i].have++; Store(i); }
        }

        public static int ReadyCount() { Ensure(); int n = 0; foreach (var o in list) if (o.Ready) n++; return n; }

        // Teslim: odulu verir, yerine yeni siparis koyar. Verilen Akceyi dondurur.
        public static int Claim(int i)
        {
            Ensure();
            if (i < 0 || i >= Slots || !list[i].Ready) return 0;
            int r = list[i].Reward;
            UUSave.coins += r; UUSave.Save();
            Delivered = Delivered + 1;
            list[i] = Make(i); Store(i);
            PlayerPrefs.Save();
            return r;
        }

        public static void Reset()
        {
            for (int i = 0; i < Slots; i++) PlayerPrefs.DeleteKey(P + i);
            PlayerPrefs.DeleteKey(P + "N");
            list = null;
        }
    }
}
