# Misafir Geliyor! — proje durumu

Depo: `dsco-studio/ucteuc`, dal `misafir` (derleme çıktıları `misafir-webgl`, `misafir-ios-xcode`, `misafir-android`).

## Yapılacaklar
- [ ] Oynanır ilk web derlemesi ve düzeltmeler
- [ ] Eşya sayısı 16 → 60+, oda türleri (çocuk, yatak, mutfak, banyo, balkon)
- [ ] Apartman (ana sayfa), daire olayları, ikram, Altın Günü
- [ ] Özel öğeler: halı altı, kurabiye kutusu, tozlu eşya, bağlı eşya, kilitli bavul
- [ ] Ses ve müzik
- [ ] 400 bölüm, ekonomi ölçümü
- [ ] Açılış resmi, simge, mağaza görselleri, tanıtım videosu
- [ ] Apple/Google/AdMob/Firebase kayıtları (kullanıcı onayıyla)

## Değişiklik günlüğü

**26 Aralık 2026, 15:55 (bulut oturumu)**
- İlk web derlemesi (çalışma 51947079574) açıldı ve oda, arayüz, ışık doğru çizildi; yığın ve sepetler görünmüyordu: `GraphicsSettings.m_InstancingStripping` 0 → 2 (örneklemeli çizim çeşitleri derlemede atılıyordu). Atlas dikey yönü Unity için çevrildi (`cevir_mg.py`).
- Eşya türü 16 → 70 (`tools/art3/mg_esya2.py` mutfak + çocuk, `mg_esya3.py` banyo + yatak + balkon + salon, `mg_esya4.py`), yeni sepet `legen`; `esya_tablo.py` altı odaya göre dağıtıldı.
- Yığın fiziği: her eşyanın okunan yüzünü kameraya çeviren hafif tork (`yigin.py`); okunmaz eşya 469/3510 → 26/3522.
- Bölümler dairelere göre: `uret.py` `DB` (25 daire, 400 bölüm), her bölüm dairenin başka odası, son bölüm salon.
- Dokuz yeni karakter (`mg_kisi2.py`): baba, dede, nine, kız, komşu (bigudili), genç, gelin, damat, bebek.
- Ses: 22 efekt (`tools/ses/efekt.py`) + 3 müzik (`tools/ses/muzik.py`), hepsi kodla; kredi harcanmadı.
### 26 Aralık 2026, 15:25 (bulut oturumu)
Oyun fikri seçildi (kullanıcı: "Misafir Geliyor!"). Görsel dil, 3B model kiti, 16 eşya, 4 misafir + Anne, oda, arayüz takımı, logo, kurallar, fizikle yığın üreten bölüm üreticisi, Unity projesi (Pati Vapuru altyapısından) kuruldu. Kredi harcanmadı.
