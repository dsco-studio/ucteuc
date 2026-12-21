# Üçte Üç — Proje durumu

## Kararlar (21 Ara 2026)
- Ad: TR "Üçte Üç: Çarşı Eşleştirme", EN "Triple Bazaar: Tile Match". Karakter Hayri Usta, para Akçe.
- İlk sürüm 150 bölüm / 8 dükkân (Çay Ocağı, Lokumcu, Nazarcı, Bakırcılar, Baharatçı, Çinici, Kahveci, Halıcı); kalan 7 dükkân ilk güncellemede.
- Depo herkese açık (diğer oyunlar gibi; Actions süresi sınırsız).
- Sayaç yok, can yok, raf 7 (en çok 8). Geçiş reklamı 20. bölümden sonra.

## Yapılacaklar
- [x] 1a. Depo + Pırıl Halı'dan çatal + ad değişimi + tip denetimi
- [ ] 1b. Halı oyununa özgü kodun sökülmesi, boş oyunun WebGL'de açılması (derle.yml için UNITY secret'ları gerekir)
- [~] 2. Çekirdek: `Core/UURules.cs` HAZIR (kurallar, raf, Geri Al, Yan Tezgâh, Mıknatıs, Karıştır, ipucu); kalan: tahta görünümü, HUD, animasyonlar
- [~] 3. Bölüm fabrikası: üretici + bot + 150 bölüm HAZIR (`tools/levels`); kalan: engeller, kolay sürümler, ayrı DFS çözücü
- [ ] 4. Güçlendiriciler (Geri Al, Karıştır, Mıknatıs, Yan Tezgâh, Çırak, Bereket) ve engeller
- [ ] 5. Meta (çarşı haritası, albüm, günlük ödül, seri) + ekonomi simülasyonu
- [ ] 6. Görsel/ses (kredi onaylı), 4 dil metin
- [ ] 7. Platform: AdMob/Firebase/Meta/IAP kimlikleri, TestFlight, Play kapalı test (Android kurulumu 2. aşamadan hemen sonra)
- [ ] 8. Mağaza, site, oynanabilir reklam, Google Ads
- Kullanıcıda: TÜRKPATENT 9./41. sınıf kontrolü; `ucteuc-ios` deposu; GitHub secret'ları; Apple/Play/AdMob/Firebase/Meta kayıtları.

## Değişiklik günlüğü

### 2026-12-21 12:10 — Bulut oturumu: kural çekirdeği ve bölüm fabrikası
- `Core/UURules.cs` (Unity'siz): `UUGame` (örtülme, 7'li raf, eşleşme, Geri Al, Yan Tezgâh, Mıknatıs, kapasite), `UUOyuncuBot` (insan modeli + ipucu), `UUGen` (yerleşim, geriye doğru tür dağıtımı, çözülebilir Karıştır).
- `tools/levels/Program.cs` + `derle.sh` (NuGet'siz Roslyn): `dotnet out/levels.dll 150 <json> <rapor>`; `dotnet out/levels.dll test` öz sınama (300/300 tutarlı).
- 150 bölüm üretildi → `Resources/Levels/levels.json` (alanlar n, c kapasite, b bant, t [x,y,z,tür]). Bantlar: kolay 93, orta 42, zor 14, çok zor 1 civarı; ayrıntı `tools/levels/rapor.txt` (3 oyuncu tipinin kazanma oranı).
- Zorluk dalgası: 1–4 öğretici, 5–9 çok kolay, sonra 3 kolay / 2 orta / 1 kolay, her 10. bölüm zor (30'dan önce %60, sonra %45 hedef).
- Tür numaraları henüz dükkân eşya setine bağlanmadı (0..15 indis).

### 2026-12-21 11:50 — Bulut oturumu: depo kuruldu, iskelet çatallandı
- `dsco-studio/ucteuc` (herkese açık) açıldı. `dedemindeposu/PirilHali` → `UcteUc/` kopyalandı; halıya özgü görseller (Carpets, Obj, Shop, cust_, node_, pamuk_, bg_ …) ve Marka klasörü alınmadı.
- Ad değişimi: `PH*` → `UU*`, `PirilHali` → `UcteUc`, paket `com.dsco.ucteuc`, kayıt öneki `uu1_`, IAP kimlikleri `com.dsco.ucteuc.{noads,master,akce_small,akce_medium,akce_large}`.
- AdMob kimlikleri Google TEST kimliklerine çevrildi; Meta kimlikleri boşaltıldı; Pırıl Halı'nın Firebase dosyaları silindi.
- Tip denetimi (ios + editor) hatasız. Oyun kodu hâlâ halı oyunu: sıradaki iş çekirdeğin değiştirilmesi.
