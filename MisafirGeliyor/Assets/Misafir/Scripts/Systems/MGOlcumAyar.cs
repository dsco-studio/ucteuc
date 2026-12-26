namespace MisafirGeliyor
{
    // Reklam olcumu kimlikleri (gizli degil; uygulamanin icine gomulur). Cay Ocagi 2.0.1 ile ayni duzen.
    // Meta: developers.facebook.com -> "MisafirGeliyor" uygulamasi -> Ayarlar > Temel (Uygulama Kimligi) ve Gelismis (Istemci Belirteci).
    // App Secret (Uygulama Gizli Anahtari) ASLA buraya yazilmaz. Bos birakilirsa Facebook SDK baslamaz (Firebase calisir).
    // Firebase: Editor/Olcum/GoogleService-Info.plist (iOS) ve Editor/Olcum/google-services.json (Android).
    public static class MGOlcumAyar
    {
        public const string FacebookAppId = "1806692324378089";
        public const string FacebookClientToken = "36bb8ecc8ef00f8c7c1654ba43b0db2e";
        public static bool FacebookVar => FacebookAppId.Length > 0 && FacebookClientToken.Length > 0;
    }
}
