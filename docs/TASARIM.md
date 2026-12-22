# Ekipman Arıza Risk Değerlendirme ve Bakım Takip Sistemi — Tasarım Dokümanı

## 1. Amaç

Bir işletmedeki ekipmanların (makine, cihaz, araç vb.) arızalarının kaydedilmesi,
periyodik bakımlarının planlanıp takip edilmesi ve her ekipman için **arıza riskinin
hesaplanması** amacıyla geliştirilen bir masaüstü otomasyon sistemidir. Sistem, geçmiş
arıza ve bakım verilerinden öğrenen bir **yapay zeka modülü** ile ekipmanların yakın
gelecekte arıza yapma olasılığını tahmin eder.

## 2. Teknolojiler

| Alan | Seçim | Gerekçe |
|------|-------|---------|
| IDE | Visual Studio 2026 | Ders şartı |
| Dil / Platform | C# / .NET 10 (Windows Forms) | Nesne tabanlı, masaüstü |
| Arayüz | DevExpress WinForms 26.1 | Ders şartı (Ribbon, Grid, Chart, Scheduler, Report) |
| Veritabanı | PostgreSQL 17 | Access dışı, açık kaynak, güçlü ilişkisel veritabanı |
| ORM | Entity Framework Core + Npgsql | Sınıflar ile tablolar arasında eşleme (Code First) |
| Yapay Zeka | ML.NET | Çevrimdışı çalışan, .NET'e entegre makine öğrenmesi |
| Sürüm Kontrol | Git / GitHub | Ders şartı |

## 3. Mimari — Katmanlı Yapı

```
EkipmanTakip.sln
├── EkipmanTakip.Entities     → Varlık sınıfları, enum'lar (veritabanı tabloları)
├── EkipmanTakip.DataAccess   → DbContext, Generic Repository, Migration'lar
├── EkipmanTakip.Business     → İş kuralları, servisler, risk hesaplama, yapay zeka
└── EkipmanTakip.WinUI        → DevExpress arayüzü (formlar)
```

Bağımlılık yönü: `WinUI → Business → DataAccess → Entities`.
Arayüz katmanı veritabanına doğrudan erişmez; her şey iş katmanı üzerinden geçer.

### Kullanılan NTP kavramları

| Kavram | Projede nerede |
|--------|----------------|
| **Kapsülleme** | Varlık sınıflarında property'ler, hesaplanan salt-okunur alanlar (ör. `Ekipman.Yas`) |
| **Kalıtım** | Tüm varlıklar `BaseEntity` soyut sınıfından türer (Id, OlusturmaTarihi...) |
| **Soyutlama** | `IRepository<T>`, `IRiskHesaplayici`, `IEntity` arayüzleri |
| **Çok biçimlilik** | Farklı risk hesaplama stratejileri (`IRiskHesaplayici` uygulamaları), override edilen `ToString()` |
| **Generic yapılar** | `Repository<T>` tüm tablolar için tek sınıf |
| **Tasarım desenleri** | Repository, Strategy (risk hesaplama), Singleton (oturum bilgisi) |

## 4. Veritabanı Şeması

| Tablo | Açıklama | Önemli alanlar |
|-------|----------|----------------|
| `Kullanicilar` | Sisteme giriş yapan kişiler | KullaniciAdi, SifreHash, Rol (Yönetici / Teknisyen / Operatör) |
| `Kategoriler` | Ekipman türleri | Ad, VarsayilanBakimPeriyoduGun |
| `Lokasyonlar` | Ekipmanın bulunduğu yer | Ad, Bina, Kat |
| `Ekipmanlar` | Takip edilen ekipmanlar | Kod, Ad, Marka, Model, SeriNo, AlimTarihi, Kritiklik, Durum, KategoriId, LokasyonId |
| `ArizaKayitlari` | Bildirilen arızalar | EkipmanId, BildirenId, AtananTeknisyenId, Tarih, Aciklama, Oncelik, Durum, DurusSuresiSaat, Maliyet |
| `BakimPlanlari` | Periyodik bakım tanımları | EkipmanId, BakimTuru, PeriyotGun, SonBakimTarihi, SonrakiBakimTarihi |
| `BakimKayitlari` | Yapılan bakımlar | EkipmanId, BakimPlaniId, TeknisyenId, Tarih, YapilanIslemler, Maliyet |
| `RiskDegerlendirmeleri` | Hesaplanan risk geçmişi | EkipmanId, Tarih, Olasilik, Siddet, Tespit, RiskPuani, RiskSeviyesi, YapayZekaTahmini |

İlişkiler: Bir **Kategori** ve bir **Lokasyon** birden çok ekipmana sahiptir.
Bir **Ekipman**'ın birden çok arıza kaydı, bakım planı, bakım kaydı ve risk değerlendirmesi vardır.

## 5. Risk Değerlendirme Yöntemi

Endüstride yaygın kullanılan **FMEA (Hata Türü ve Etkileri Analizi)** yaklaşımı temel alınır:

```
Risk Öncelik Sayısı (RPN) = Olasılık (1–5) × Şiddet (1–5) × Tespit Edilebilirlik (1–5)
```

- **Olasılık:** Son 12 aydaki arıza sayısı, ekipman yaşı, gecikmiş bakım gün sayısı → otomatik hesaplanır.
- **Şiddet:** Ekipmanın kritiklik seviyesi ve ortalama duruş süresi → otomatik hesaplanır.
- **Tespit edilebilirlik:** Bakım düzenine göre (düzenli bakılan ekipmanda arıza önceden fark edilir).

| RPN aralığı | Risk seviyesi |
|-------------|---------------|
| 1 – 24 | Düşük |
| 25 – 59 | Orta |
| 60 – 99 | Yüksek |
| 100 – 125 | Kritik |

## 6. Yapay Zeka Modülü

ML.NET ile **ikili sınıflandırma** modeli eğitilir: "Bu ekipman önümüzdeki 30 gün içinde
arıza yapar mı?" Girdi özellikleri: yaş, kritiklik, son 12 ay arıza sayısı, son arızadan
bu yana geçen gün, gecikmiş bakım günü, ortalama duruş süresi. Çıktı: arıza olasılığı (%).
Model uygulama içinden tek tuşla yeniden eğitilebilir.

## 7. Ekranlar (Planlanan)

1. Giriş ekranı
2. Ana form (açılır kapanır sol menü) + Gösterge paneli (özet kartlar, tesis planı, grafikler)
3. Ekipman, Kategori, Lokasyon yönetimi
4. Arıza kayıtları
5. Bakım planları ve bakım takvimi
6. Risk değerlendirme ekranı ve 5×5 risk matrisi
7. Yapay zeka tahmin ekranı
8. Raporlar (PDF / Excel)
9. Kullanıcı yönetimi (yalnızca Yönetici)
