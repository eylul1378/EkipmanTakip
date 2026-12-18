# Ekipman Arıza Risk Değerlendirme ve Bakım Takip Sistemi

Nesne Tabanlı Programlama dersi dönem sonu projesi.

Ekipmanların arızalarını kaydeden, periyodik bakımlarını planlayıp takip eden, her ekipman
için FMEA yöntemiyle **arıza riski** hesaplayan ve **yapay zeka** ile yakın dönem arıza
olasılığını tahmin eden bir Windows masaüstü otomasyon sistemidir.

> Proje geliştirme aşamasındadır.

| Giriş ekranı | Gösterge paneli |
|---|---|
| ![Giriş](docs/ekran-goruntuleri/01-giris.png) | ![Gösterge paneli](docs/ekran-goruntuleri/02-gosterge-paneli.png) |
| **Ekipman listesi** | **Ekipman düzenleme** |
| ![Ekipmanlar](docs/ekran-goruntuleri/03-ekipmanlar.png) | ![Ekipman düzenleme](docs/ekran-goruntuleri/04-ekipman-duzenleme.png) |
| **Doğrulama uyarısı** | **Lokasyonlar** |
| ![Doğrulama uyarısı](docs/ekran-goruntuleri/05-dogrulama-uyarisi.png) | ![Lokasyonlar](docs/ekran-goruntuleri/06-lokasyonlar.png) |
| **Arıza kayıtları** | **Kapanmış arıza detayı** |
| ![Arıza kayıtları](docs/ekran-goruntuleri/07-ariza-kayitlari.png) | ![Arıza detayı](docs/ekran-goruntuleri/08-ariza-detayi.png) |
| **Bakım planları** | **Bakım takvimi** |
| ![Bakım planları](docs/ekran-goruntuleri/09-bakim-planlari.png) | ![Bakım takvimi](docs/ekran-goruntuleri/10-bakim-takvimi.png) |
| **Plandan bakım kaydı** | **Bakım kayıtları** |
| ![Bakım yapıldı](docs/ekran-goruntuleri/11-bakim-yapildi.png) | ![Bakım kayıtları](docs/ekran-goruntuleri/12-bakim-kayitlari.png) |
| **Gösterge paneli grafikleri** | **Risk değerlendirme** |
| ![Gösterge grafikleri](docs/ekran-goruntuleri/13-gosterge-grafikler.png) | ![Risk değerlendirme](docs/ekran-goruntuleri/14-risk-degerlendirme.png) |
| **Yapay zeka arıza tahmini** | **Asistan paneli** |
| ![Yapay zeka tahmini](docs/ekran-goruntuleri/15-yapay-zeka-tahmini.png) | ![Asistan](docs/ekran-goruntuleri/16-asistan.png) |
| **Raporlar (PDF)** | **Kullanıcı yönetimi** |
| ![Raporlar](docs/ekran-goruntuleri/17-raporlar.png) | ![Kullanıcılar](docs/ekran-goruntuleri/18-kullanicilar.png) |

## Risk Değerlendirme

Her ekipman için FMEA mantığıyla üç puan (1-5) hesaplanır ve çarpılarak **risk puanı (RPN, 1-125)** bulunur:

| Puan | Neyi ölçer |
|------|------------|
| Olasılık | Son 12 / son 3 aydaki arıza sayısı, geciken bakım, ekipman yaşı |
| Şiddet | Ekipmanın kritiklik seviyesi ve arızalarda ortalama duruş süresi |
| Tespit | Bakımların zamanında yapılma oranı ve bakım gecikmesi |

RPN'e göre seviye: **Düşük** (< 25), **Orta** (25-59), **Yüksek** (60-99), **Kritik** (≥ 100).

İki hesaplama yöntemi vardır ve ekrandan seçilir (Strategy deseni, `IRiskHesaplayici`):

- **Standart FMEA** — sabit eşiklerle puanlar.
- **Geçmiş veriye dayalı** — ekipmanın arıza sıklığını kendi kategorisinin ortalamasıyla kıyaslar.

"Riskleri Hesapla" sonuçları tarihleriyle kaydeder; böylece her ekipmanın risk geçmişi grafikte izlenir.
Ekranda 5×5 risk matrisi (olasılık × şiddet) bulunur, bir kutuya tıklanınca liste o kutudaki ekipmanlara süzülür.
Her sonuçla birlikte bakım önerileri de üretilir.

## Yapay Zeka

### Arıza tahmini (ML.NET)

"Yapay Zeka Tahmini" ekranı her ekipmanın **önümüzdeki 30 gün içinde arıza yapma olasılığını** gösterir.

- **Model:** ML.NET FastTree (karar ağaçları) ikili sınıflandırıcı.
- **Eğitim verisi:** Geçmiş bir yıl boyunca her 2 haftada bir, her ekipmanın o günkü durumu
  (son 12 / 3 ay arıza sayısı, yaş, bakım gecikmesi, bakıma uyum oranı, kritiklik, ortalama duruş süresi,
  kategorinin arıza ortalaması vb. 10 özellik) ve sonraki 30 günde arıza yapıp yapmadığı.
- **Ölçüm:** Model son 4 ayı hiç görmeden eğitilir, başarısı o 4 ayda ölçülür. Ekranda AUC, doğruluk,
  ve "en riskli bulduğu çeyrekte gerçek arıza oranı" gösterilir. Örnek veride AUC ≈ 0,74; en riskli
  çeyrekte arıza oranı genel orana göre yaklaşık 1,8 kat yüksektir.
- Modelin en çok dikkate aldığı bilgiler (permutation feature importance) grafikte gösterilir.
- Model dosyaya kaydedilir; veriler değişince ya da "Modeli Yeniden Eğit" düğmesiyle yeniden eğitilir.
  Tahminler risk değerlendirmesi kayıtlarına da yazılır.

### Soru-cevap asistanı (yerel dil modeli)

Üst çubuktaki **Asistan** düğmesi her ekranda sağda bir sohbet paneli açar. Sorular bilgisayarda çalışan
[Ollama](https://ollama.com) ve `gemma3:4b` modeline gider; **internet gerekmez**.

- Program soruya göre veritabanından güncel bilgileri (açık arızalar, geciken bakımlar, en riskli ekipmanlar,
  yapay zeka tahminleri, soruda kodu geçen ekipmanın ayrıntıları) hazırlar; model sadece bunlara dayanarak cevaplar.
- Kullanıcı yalnızca yetkili olduğu bilgileri görür (ör. operatöre risk bilgisi verilmez).
- "Bu ekranda neler yapabilirim?" gibi kullanım soruları da cevaplanır.

Kurulum: Ollama'yı kurup bir kez `ollama pull gemma3:4b` çalıştırmak yeterlidir. Ollama kapalıysa
program onu kendisi başlatır ve açılışta modeli belleğe yükler.

## Raporlar

**Raporlar** ekranında soldan rapor seçilir, sağda sayfa önizlemesi açılır; rapor **PDF'e aktarılabilir**
veya yazdırılabilir. Arıza ve bakım raporlarında tarih aralığı (bu ay, son 3 ay, son 12 ay...) seçilir.

| Rapor | İçeriği |
|-------|---------|
| Arıza ve Maliyet | Toplam / açık arıza, maliyet, duruş süresi, kategorilere göre grafik, en çok arızalanan 10 ekipman, arıza listesi |
| Bakım Uyumu | Yapılan bakımlar, plana uyum oranı (7 gün tolerans), teknisyenlere ve bakım türlerine göre özet, geciken planlar |
| Risk ve Yapay Zeka | Risk seviyesi dağılımı, kritik / yüksek riskli ekipmanlar ve önerileri, yapay zeka tahmini ve modelin başarısı |
| Ekipman Geçmiş Kartı | Seçilen ekipmanın bilgileri, risk durumu, bakım planları, arıza ve bakım geçmişi |

## Kullanıcılar ve Yetkiler

Yönetici, **Kullanıcılar** ekranında kullanıcı ekler, rol verir (seçilen rolün yetkileri formda görünür),
şifre sıfırlar ve kullanıcıyı pasifleştirir. Pasif kullanıcı giriş yapamaz ama geçmiş kayıtlarında adı kalır.
Yönetici kendi hesabını pasifleştiremez, kendi rolünü değiştiremez; sistemde her zaman en az bir yönetici kalır.
Her kullanıcı üst çubukta adına tıklayıp **Şifremi Değiştir** ile kendi şifresini değiştirebilir.

| Rol | Erişebildiği bölümler |
|-----|-----------------------|
| Yönetici | Tüm ekranlar ve işlemler |
| Teknisyen | Gösterge paneli, ekipmanlar (görüntüleme), arıza bildirme ve müdahale, bakım, risk, yapay zeka, raporlar |
| Operatör | Gösterge paneli, ekipmanlar (görüntüleme), arıza bildirme |

## Teknolojiler

- C# / .NET 10 — Windows Forms
- DevExpress WinForms 26.1 (arayüz) ve XtraReports (PDF raporlar)
- PostgreSQL 17 (veritabanı)
- Entity Framework Core (ORM)
- ML.NET (arıza tahmini)
- Ollama + gemma3:4b (yerel dil modeli, soru-cevap asistanı)

## Proje Yapısı

| Proje | Görevi |
|-------|--------|
| `EkipmanTakip.Entities` | Varlık sınıfları ve enum'lar |
| `EkipmanTakip.DataAccess` | Veritabanı erişimi (DbContext, Repository) |
| `EkipmanTakip.Business` | İş kuralları, risk hesaplama, yapay zeka |
| `EkipmanTakip.WinUI` | DevExpress arayüzü |

Ayrıntılı tasarım için: [docs/TASARIM.md](docs/TASARIM.md)

## Kurulum

### Gereksinimler

- Visual Studio 2022 / 2026 (.NET 10 SDK)
- DevExpress WinForms 26.1
- PostgreSQL 17
- Ollama ve `gemma3:4b` modeli (sadece asistan için; olmadan da program çalışır)

### Veritabanı ayarı

1. `src/EkipmanTakip.WinUI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın.
2. İçindeki `Password=SIFRENIZI_YAZIN` kısmına kendi PostgreSQL şifrenizi yazın.
   (`appsettings.json` şifre içerdiği için GitHub'a gönderilmez.)
3. Tabloları oluşturmak için:

```powershell
dotnet tool install -g dotnet-ef
dotnet ef database update --project src/EkipmanTakip.DataAccess
```

Uygulama ilk açıldığında veritabanı boşsa örnek veriler (9 kategori, 154 ekipman, 10 lokasyon,
339 bakım planı ve son 2 yılın yaklaşık 2000 arıza ve 1900 bakım kaydı) otomatik yüklenir.

Örnek verileri baştan yüklemek için (elle girilen tüm kayıtlar silinir):

```powershell
dotnet run --project src/EkipmanTakip.WinUI -- --ornek-veriyi-yenile
```

### Demo kullanıcıları

| Kullanıcı adı | Şifre | Rol |
|---------------|-------|-----|
| yonetici | Yonetici123 | Yönetici |
| teknisyen1 | Teknisyen123 | Teknisyen |
| operator1 | Operator123 | Operatör |

### Testler

```powershell
dotnet test
```

Birim testleri (şifreleme, doğrulama kuralları) ve entegrasyon testleri (servislerin gerçek
veritabanında çalışması) bulunur. Entegrasyon testleri geçici `ekipman_takip_test` veritabanını
kullanır ve iş bitince siler.
