using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.Purchasing;
using System.Collections.Generic;
using Unity.Services.Core;

namespace UcteUc
{
    // Reklamlar (Google AdMob): odullu reklam (oyuncu ister) + bolum arasi gecis reklami.
    // Gizlilik: Google UMP onay penceresi (AB/KVKK); iOS'ta izleme iznini (ATT) oyun kendisi sorar (AttAkisi).
    // "Reklamlari kaldir" satin alinirsa gecis reklami hic cikmaz; odullu reklam istege bagli kalir.
    // KIMLIKLER: gercek AdMob kimlikleri (iOS + Android), 22 Ara 2026. Test icin Google test kimliklerine donmek gerekmez; editorde reklam gosterilmez
    // (uygulama kimlikleri Editor/UUAdsSetup.cs ile GoogleMobileAdsSettings'e yazilir).
    public static class UUAds
    {
        public const string AndroidAppId = "ca-app-pub-3947173934640302~8905461062";   // AdMob (22 Ara 2026)
        public const string IosAppId = "ca-app-pub-3947173934640302~7146170182";       // AdMob (22 Ara 2026)
#if UNITY_IOS
        const string InterstitialId = "ca-app-pub-3947173934640302/8039101955";        // iOS Gecis
        const string RewardedId = "ca-app-pub-3947173934640302/7692965099";            // iOS Odullu
#else
        const string InterstitialId = "ca-app-pub-3947173934640302/9521052085";        // Android Gecis
        const string RewardedId = "ca-app-pub-3947173934640302/6936764110";            // Android Odullu
#endif
        // gecis reklami kurallari
        public const int FirstLevel = 10;           // bu bolumden once hic gecis reklami yok
        public const int EveryLevels = 3;           // en az 3 bolumde bir
        public const float MinGapSeconds = 120f;    // iki tam ekran reklam arasi en az 2 dk

        static bool started, ready;
        static InterstitialAd inter;
        static RewardedAd reward;
        static float lastFullscreen = -999f;
        static int levelsSince;
        static bool loadingInter, loadingReward;

        public static bool RewardedReady => ready && reward != null && reward.CanShowAd();
        public static bool PrivacyOptionsRequired =>
            started && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

        public static void Init()
        {
#if (UNITY_WEBGL || UNITY_STANDALONE) && !UNITY_EDITOR
            return;                                 // tarayici/masaustu onizlemesi: Google reklam SDK'si desteklemiyor
#endif
            if (started) return;
            started = true;
#if UNITY_EDITOR
            StartSdk();                             // editorde onay penceresi yok, yer tutucu reklamlar
#else
            var p = new ConsentRequestParameters();
            ConsentInformation.Update(p, (FormError err) =>
            {
                if (err != null) Debug.LogWarning("Ucte Uc UMP: " + err.Message);
                ConsentForm.LoadAndShowConsentFormIfRequired((FormError e2) =>
                {
                    if (e2 != null) Debug.LogWarning("Ucte Uc UMP form: " + e2.Message);
                    IzleIzni();
                });
            });
            if (AttSoruldu && ConsentInformation.CanRequestAds()) StartSdk();   // onceki oturumdan onay varsa hemen
#endif
        }

        // iOS izleme izni (ATT): Google onayindan sonra, reklam SDK'si baslamadan ONCE oyun kendisi sorar.
        // AdMob panelindeki IDFA mesajina bagli degildir (App Privacy'de "izleme var" beyani icin zorunlu).
#if UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int DD_ATTStatus();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void DD_ATTRequest();
        static bool AttSoruldu => DD_ATTStatus() != 0;
#else
        static bool AttSoruldu => true;
        static int DD_ATTStatus() => 3;
        static void DD_ATTRequest() { }
#endif
        static bool attBasladi;
        static void IzleIzni()
        {
            if (attBasladi) return;
            attBasladi = true;
            UUApp.I.StartCoroutine(AttAkisi());
        }

        static System.Collections.IEnumerator AttAkisi()
        {
            if (!AttSoruldu)
            {
                // pencere yalnizca uygulama etkinken cikar: onay formu kapanana ve oyun one gelene kadar bekle
                yield return new WaitForSecondsRealtime(0.6f);
                for (int deneme = 0; deneme < 3 && !AttSoruldu; deneme++)
                {
                    while (!Application.isFocused) yield return null;
                    DD_ATTRequest();
                    float t = 0;
                    while (!AttSoruldu && t < 20f) { t += Time.unscaledDeltaTime; yield return null; }
                }
            }
            if (ConsentInformation.CanRequestAds()) StartSdk();
        }

        static void StartSdk()
        {
            if (ready) return;
            ready = true;
            // aile dostu icerik: yalnizca "G" (herkese uygun) reklamlar
            MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.G });
            MobileAds.Initialize(status => M(() =>
            {
                if (!UUSave.noAds) LoadInterstitial();
                LoadRewarded();
            }));
        }

        // AdMob geri cagrilari Android'de Java is parcaciginda gelir; Unity API'si icin ana is parcacigina aktar
        static void M(Action a) => MobileAdsEventExecutor.ExecuteInUpdate(a);

        public static void ShowPrivacyOptions()
        {
            ConsentForm.ShowPrivacyOptionsForm((FormError e) => { if (e != null) Debug.LogWarning("Ucte Uc UMP: " + e.Message); });
        }

        // ---------------- gecis reklami ----------------

        static void LoadInterstitial()
        {
            if (loadingInter || UUSave.noAds || !ready) return;
            loadingInter = true;
            InterstitialAd.Load(InterstitialId, new AdRequest(), (InterstitialAd ad, LoadAdError err) => M(() =>
            {
                loadingInter = false;
                if (err != null || ad == null) { Debug.Log("Ucte Uc reklam (gecis) yuklenemedi: " + err); return; }
                inter?.Destroy();
                inter = ad;
            }));
        }

        // bolum kazanilinca (Sonraki bolum'e basinca) cagrilir. Reklam cikarsa kapaninca, cikmazsa hemen `then` calisir.
        public static void AfterLevel(int completedLevel, Action then)
        {
            levelsSince++;
            bool show = !UUSave.noAds && completedLevel >= FirstLevel && levelsSince >= EveryLevels &&
                        Time.realtimeSinceStartup - lastFullscreen >= MinGapSeconds &&
                        inter != null && inter.CanShowAd();
            if (!show) { if (inter == null) LoadInterstitial(); then?.Invoke(); return; }
            levelsSince = 0;
            var ad = inter;
            inter = null;
            bool done = false;
            Action finish = () =>
            {
                if (done) return;
                done = true;
                lastFullscreen = Time.realtimeSinceStartup;
                AudioListener.pause = false;
                ad.Destroy();
                UUSave.interCount++;
                UUSave.Save();
                LoadInterstitial();
                then?.Invoke();
                // her 4. gecis reklamindan sonra nazikce "reklamlari kaldir" oner
                if (UUSave.interCount % 4 == 0 && !UUSave.noAds) UUApp.I.OfferNoAds();
            };
            ad.OnAdFullScreenContentClosed += () => M(finish);
            ad.OnAdFullScreenContentFailed += (AdError e) => M(finish);
            AudioListener.pause = true;
            UUOlay.Gonder("inter_ad", "level", completedLevel);
            ad.Show();
        }

        // ---------------- odullu reklam ----------------

        static void LoadRewarded()
        {
            if (loadingReward || !ready) return;
            loadingReward = true;
            RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError err) => M(() =>
            {
                loadingReward = false;
                if (err != null || ad == null) { Debug.Log("Ucte Uc reklam (odullu) yuklenemedi: " + err); return; }
                reward?.Destroy();
                reward = ad;
            }));
        }

        // done(true) = oyuncu odulu hak etti
        // yer: hangi teklif izletti (olay kaydi icin)
        public static void ShowRewarded(Action<bool> done, string yer = "other")
        {
            if (!RewardedReady)
            {
                UUOlay.Gonder("reward_ad_none", "place", yer);
                UUToast.Show(UULoc.T("ad.notReady"), 2f);
                LoadRewarded();
                done?.Invoke(false);
                return;
            }
            var ad = reward;
            reward = null;
            bool earned = false, finished = false;
            Action finish = () =>
            {
                if (finished) return;
                finished = true;
                lastFullscreen = Time.realtimeSinceStartup;
                levelsSince = 0;                       // odullu izleyene hemen gecis reklami gosterme
                AudioListener.pause = false;
                ad.Destroy();
                LoadRewarded();
                UUOlay.Gonder("reward_ad", "place", yer, "earned", earned ? 1 : 0);
                done?.Invoke(earned);
            };
            ad.OnAdFullScreenContentClosed += () => M(finish);
            ad.OnAdFullScreenContentFailed += (AdError e) => M(finish);
            AudioListener.pause = true;
            ad.Show((Reward r) => { earned = true; });
        }

        // reklamlar kaldirildi: bellekteki gecis reklamini birak
        public static void OnNoAds()
        {
            inter?.Destroy();
            inter = null;
        }
    }

    // Magazalarda ayni kimlikle acilmali: com.dsco.ucteuc.noads
    // Satin alma: Unity IAP 5 (StoreController). Tek urun: "Reklamlari kaldir" (tuketilmeyen).
    public static class UUStore
    {
        public const string NoAdsId = "com.dsco.ucteuc.noads";
        // v2.0 urunleri (magazalarda ayni kimliklerle acilacak; fiyatlar Lokum Ustasi ile ayni)
        public const string MasterId = "com.dsco.ucteuc.master";        // tuketilmeyen: reklamsiz + 6000 seker + her guclendiriciden 3
        public const string SugarS = "com.dsco.ucteuc.akce_small";      // tuketilen: 2000 seker
        public const string SugarM = "com.dsco.ucteuc.akce_medium";     // 6500
        public const string SugarL = "com.dsco.ucteuc.akce_large";      // 20000
        public const int MasterCoins = 4000, MasterBoosters = 3;
        public static int CoinsOf(string id) => id == SugarS ? 1500 : id == SugarM ? 5000 : id == SugarL ? 15000 : 0;
        // magaza fiyati yuklenemezse gosterilecek (ABD dolari; TL fiyatlari magazada elle girilir)
        public static string FallbackPrice(string id) => id == NoAdsId ? "$2.99" : id == MasterId ? "$4.99" : id == SugarS ? "$0.99" : id == SugarM ? "$2.99" : id == SugarL ? "$6.99" : "";
        static StoreController sc;
        static bool initStarted, connected;
        static Action<bool> pending;      // satin alma sonucu bekleyen
        static Action<bool> restoreCb;    // geri yukleme sonucu bekleyen

        public static bool Ready => connected;

        public static async void Init()
        {
            if (initStarted) return;
            initStarted = true;
            try
            {
                await UnityServices.InitializeAsync();
                sc = UnityIAPServices.StoreController();
                sc.OnPurchasePending += OnPending;
                sc.OnPurchaseFailed += f => { UUOlay.Gonder("iap_fail", "reason", f.FailureReason.ToString()); Failed(f.FailureReason.ToString() + " " + f.Details); };
                sc.OnPurchaseConfirmed += o => Debug.Log("Ucte Uc IAP: satin alma onaylandi");
                sc.OnPurchaseDeferred += d => Debug.Log("Ucte Uc IAP: odeme bekliyor (ertelendi)");
                sc.OnProductsFetched += list => sc.FetchPurchases();
                sc.OnProductsFetchFailed += f => Debug.LogWarning("Ucte Uc IAP urun alinamadi: " + f.FailureReason);
                sc.OnPurchasesFetched += OnFetched;
                sc.OnPurchasesFetchFailed += f => { Debug.LogWarning("Ucte Uc IAP gecmis alinamadi: " + f.Message); FinishRestore(); };
                sc.OnStoreDisconnected += d => { connected = false; Debug.LogWarning("Ucte Uc IAP baglanti koptu: " + d.Message); };
                await sc.Connect();
                connected = true;
                sc.FetchProducts(new List<ProductDefinition>
                {
                    new ProductDefinition(NoAdsId, ProductType.NonConsumable),
                    new ProductDefinition(MasterId, ProductType.NonConsumable),
                    new ProductDefinition(SugarS, ProductType.Consumable),
                    new ProductDefinition(SugarM, ProductType.Consumable),
                    new ProductDefinition(SugarL, ProductType.Consumable),
                });
            }
            catch (Exception e)
            {
                connected = false;
                Debug.LogWarning("Ucte Uc IAP baslatilamadi: " + e.Message);
            }
        }

        static Product NoAdsProduct => sc != null ? sc.GetProductById(NoAdsId) : null;

        // magazadaki yerel fiyat ("₺89,99" gibi); bilinmiyorsa bos
        public static string NoAdsPrice
        {
            get
            {
                var p = NoAdsProduct;
                return p != null && p.availableToPurchase ? p.metadata.localizedPriceString : "";
            }
        }

        public static string Price(string id)
        {
            var p = sc != null ? sc.GetProductById(id) : null;
            return p != null && p.availableToPurchase ? p.metadata.localizedPriceString : FallbackPrice(id);
        }

        public static bool MasterOwned => PlayerPrefs.GetInt("uu1_master", 0) == 1;

        // v2.0: genel satin alma (seker paketleri, usta paketi)
        public static void Buy(string id, Action<bool> done)
        {
            if (id == NoAdsId) { BuyNoAds(done); return; }
            if (id == MasterId && MasterOwned) { done?.Invoke(true); return; }
            var p = sc != null ? sc.GetProductById(id) : null;
            if (!connected || p == null || !p.availableToPurchase) { UUToast.Show(UULoc.T("iap.unavailable"), 2f); done?.Invoke(false); return; }
            pending = done;
            UUOlay.Gonder("iap_start", "product", p.definition.id);
            sc.PurchaseProduct(p);
        }

        public static void BuyNoAds(Action<bool> done)
        {
            if (UUSave.noAds) { done?.Invoke(true); return; }
            var p = NoAdsProduct;
            if (!connected || p == null || !p.availableToPurchase) { UUToast.Show(UULoc.T("iap.unavailable"), 2f); done?.Invoke(false); return; }
            pending = done;
            UUOlay.Gonder("iap_start", "product", p.definition.id);
            sc.PurchaseProduct(p);
        }

        // Apple zorunlu tutar; Android'de de calisir
        public static void Restore(Action<bool> done)
        {
            if (!connected) { UUToast.Show(UULoc.T("iap.unavailable"), 2f); done?.Invoke(false); return; }
            restoreCb = done;
            sc.RestoreTransactions((ok, msg) =>
            {
                if (!ok) Debug.LogWarning("Ucte Uc IAP geri yukleme: " + msg);
                sc.FetchPurchases();   // sonuc OnFetched'de
            });
        }

        static bool HasNoAds(Order o)
        {
            if (o?.CartOrdered == null) return false;
            foreach (var it in o.CartOrdered.Items())
                if (it?.Product?.definition?.id == NoAdsId) return true;
            return false;
        }

        static bool Has(Order o, string id)
        {
            if (o?.CartOrdered == null) return false;
            foreach (var it in o.CartOrdered.Items())
                if (it?.Product?.definition?.id == id) return true;
            return false;
        }

        static void OnPending(PendingOrder order)
        {
            // v2.0: seker paketleri (her onayda bir kez verilir) ve usta paketi
            int coins = CoinsOf(SugarS) * (Has(order, SugarS) ? 1 : 0) + CoinsOf(SugarM) * (Has(order, SugarM) ? 1 : 0) + CoinsOf(SugarL) * (Has(order, SugarL) ? 1 : 0);
            bool master = Has(order, MasterId) && !MasterOwned;
            if (coins > 0 || master)
            {
                if (coins > 0) UUSave.coins += coins;
                if (master) GrantMaster();
                UUSave.Save();
                UUSave.PushCloud();
                UUToast.Show(UULoc.T("iap.done"), 2.4f);
                if (pending != null) { pending(true); pending = null; }
                if (UUApp.I != null) { UUApp.I.RefreshHome(); UUApp.I.Hud.AnimateCoinsTo(UUSave.coins); }
            }
            if (HasNoAds(order))
            {
                bool fresh = !UUSave.noAds;
                Grant();
                if (pending != null) { UUToast.Show(UULoc.T("iap.done"), 2.4f); pending(true); pending = null; }
                else if (fresh) UUToast.Show(UULoc.T("iap.done"), 2.4f);
                if (UUApp.I != null) UUApp.I.RefreshHome();
            }
            UUOlay.Gonder("iap_ok");
            sc.ConfirmPurchase(order);
        }

        // gecmis satin almalar: yeniden kurulum / baska cihaz / geri yukleme
        static void OnFetched(Orders orders)
        {
            foreach (var o in orders.ConfirmedOrders)
            {
                if (HasNoAds(o)) Grant();
                // geri yukleme: yalnizca sahiplik + reklamsiz (seker/guclendirici ilk satin almada verildi; yeniden kurulumda tekrar verilmez)
                if (Has(o, MasterId) && !MasterOwned) { GrantMaster(false); UUSave.Save(); }
            }
            FinishRestore();
        }

        static void FinishRestore()
        {
            if (restoreCb == null) return;
            bool has = UUSave.noAds || MasterOwned;
            UUToast.Show(UULoc.T(has ? "iap.restored" : "iap.none"), 2f);
            if (UUApp.I != null) UUApp.I.RefreshHome();
            var cb = restoreCb; restoreCb = null;
            cb(has);
        }

        // usta paketi: reklamsiz + seker + guclendiriciler (bir kez; owned listesinde "iap_master")
        static void GrantMaster(bool withGoods = true)
        {
            PlayerPrefs.SetInt("uu1_master", 1);
            if (withGoods)
            {
                UUSave.coins += MasterCoins;
                UUSave.bUndo += MasterBoosters; UUSave.bStrainer += MasterBoosters; UUSave.bGlass += MasterBoosters; UUSave.bHint += MasterBoosters;
                UUSave.bMoves3 += MasterBoosters; UUSave.bStartGlass += MasterBoosters;
            }
            Grant();
        }

        static void Grant()
        {
            if (UUSave.noAds) return;
            UUSave.noAds = true;
            UUSave.Save();
            UUSave.PushCloud();
            UUAds.OnNoAds();
        }

        static void Failed(string why)
        {
            Debug.Log("Ucte Uc IAP basarisiz: " + why);
            if (!why.StartsWith("UserCancelled")) UUToast.Show(UULoc.T("iap.fail"), 2f);
            pending?.Invoke(false);
            pending = null;
        }
    }
}
