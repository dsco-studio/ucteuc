using System.Collections.Generic;

namespace UcteUc
{
    // v2.0 metinleri (elle yazilir; UULoc.cs uretilmis dosya oldugu icin ona dokunulmaz).
    // Dil sirasi UULoc.Langs ile ayni: tr, en, de, az. Eksik dil -> Ingilizce.
    public static class UULoc2
    {
        // v2.0 Ucte Uc: tum metinler UULoc tablosunda (tools/loc/uu_metinler.py); burasi yalnizca eski cagrilar icin kopru
        static readonly Dictionary<string, string[]> t = new Dictionary<string, string[]>();

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return UULoc.T(key);
            int i = UULoc.Idx;
            return i < v.Length && !string.IsNullOrEmpty(v[i]) ? v[i] : v[1];
        }

        public static string F(string key, params object[] args) => string.Format(T(key), args);
    }
}
