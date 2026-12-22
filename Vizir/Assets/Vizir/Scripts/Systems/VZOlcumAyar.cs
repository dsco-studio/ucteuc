namespace Vizir
{
    // Reklam olcumu kimlikleri (gizli degil; uygulamanin icine gomulur). Cay Ocagi 2.0.1 ile ayni duzen.
    // Meta: developers.facebook.com -> "Vizir" uygulamasi -> Ayarlar > Temel (Uygulama Kimligi) ve Gelismis (Istemci Belirteci).
    // App Secret (Uygulama Gizli Anahtari) ASLA buraya yazilmaz. Bos birakilirsa Facebook SDK baslamaz (Firebase calisir).
    // Firebase: Editor/Olcum/GoogleService-Info.plist (iOS) ve Editor/Olcum/google-services.json (Android).
    public static class VZOlcumAyar
    {
        public const string FacebookAppId = "1169674026054574";
        public const string FacebookClientToken = "cccad3d18c13ec28dbd74a4955ed8e8a";
        public static bool FacebookVar => FacebookAppId.Length > 0 && FacebookClientToken.Length > 0;
    }
}
