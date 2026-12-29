# Ekipman Arıza Risk Değerlendirme ve Bakım Takip Sistemi

Nesne Tabanlı Programlama dersi dönem sonu projesi.

Ekipmanların arızalarını kaydeden, periyodik bakımlarını planlayıp takip eden, her ekipman
için FMEA yöntemiyle **arıza riski** hesaplayan ve **yapay zeka** ile yakın dönem arıza
olasılığını tahmin eden bir Windows masaüstü otomasyon sistemidir.

> Proje tamamlanmıştır. Güncel sürüm: **1.1.4**

**Ders:** YMH219 – Nesne Tabanlı Programlama, Fırat Üniversitesi Teknoloji Fakültesi, Yazılım Mühendisliği<br>
**Geliştiren:** Nihal Eylül İL

## Ne Nerede?

| Aranan | Yeri |
|--------|------|
| Proje raporu | [PDF](docs/rapor/Proje-Raporu.pdf) |
| Programın ürettiği örnek PDF raporları | [docs/rapor/ornek-ciktilar](docs/rapor/ornek-ciktilar) |
| GANT, UML (Use-Case, Class, Activity, Sequence, Interaction) ve ER diyagramları | [docs/diyagramlar](docs/diyagramlar) |
| Bütün ekran ve formların görüntüleri | [docs/ekran-goruntuleri](docs/ekran-goruntuleri) |
| Kurulum dosyaları (setup.exe) | [Releases / son sürüm](https://github.com/eylul1378/EkipmanTakip/releases/latest) |
| Kaynak kodlar | [src](src) |
| Testler | [tests](tests) |
| Kurulum adımları | [Kurulum](#kurulum) |
| Giriş için kullanıcı adı ve şifreler | [Demo kullanıcıları](#demo-kullanıcıları) |

## Ekran Görüntüleri

| Açılış ekranı | Giriş ekranı |
|---|---|
| ![Açılış ekranı](docs/ekran-goruntuleri/01-acilis-ekrani.png) | ![Giriş ekranı](docs/ekran-goruntuleri/02-giris.png) |
| **Gösterge paneli** | **Ekipman listesi** |
| ![Gösterge paneli](docs/ekran-goruntuleri/03-gosterge-paneli.png) | ![Ekipman listesi](docs/ekran-goruntuleri/04-ekipmanlar.png) |
| **Ekipman düzenleme** | **Kategoriler** |
| ![Ekipman düzenleme](docs/ekran-goruntuleri/05-ekipman-formu.png) | ![Kategoriler](docs/ekran-goruntuleri/06-kategoriler.png) |
| **Yeni kategori** | **Lokasyonlar** |
| ![Yeni kategori](docs/ekran-goruntuleri/07-kategori-formu.png) | ![Lokasyonlar](docs/ekran-goruntuleri/08-lokasyonlar.png) |
| **Yeni lokasyon** | **Arıza panosu** |
| ![Yeni lokasyon](docs/ekran-goruntuleri/09-lokasyon-formu.png) | ![Arıza panosu](docs/ekran-goruntuleri/10-ariza-kayitlari.png) |
| **Arıza bildirme** | **Teknisyen atama** |
| ![Arıza bildirme](docs/ekran-goruntuleri/11-ariza-bildirme-formu.png) | ![Teknisyen atama](docs/ekran-goruntuleri/12-teknisyen-ata-formu.png) |
| **Arızayı kapatma** | **Bakım planları** |
| ![Arızayı kapatma](docs/ekran-goruntuleri/13-ariza-kapatma-formu.png) | ![Bakım planları](docs/ekran-goruntuleri/14-bakim-planlari.png) |
| **Yeni bakım planı** | **Plandan bakım kaydı** |
| ![Yeni bakım planı](docs/ekran-goruntuleri/15-bakim-plani-formu.png) | ![Plandan bakım kaydı](docs/ekran-goruntuleri/16-bakim-yapildi-formu.png) |
| **Bakım takvimi** | **Bakım kayıtları** |
| ![Bakım takvimi](docs/ekran-goruntuleri/17-bakim-takvimi.png) | ![Bakım kayıtları](docs/ekran-goruntuleri/18-bakim-kayitlari.png) |
| **Yeni bakım kaydı** | **Risk değerlendirme** |
| ![Yeni bakım kaydı](docs/ekran-goruntuleri/19-bakim-kaydi-formu.png) | ![Risk değerlendirme](docs/ekran-goruntuleri/20-risk-degerlendirme.png) |
| **Yapay zeka arıza tahmini** | **Raporlar (PDF)** |
| ![Yapay zeka arıza tahmini](docs/ekran-goruntuleri/21-yapay-zeka-tahmini.png) | ![Raporlar (PDF)](docs/ekran-goruntuleri/22-raporlar.png) |
| **Kullanıcı yönetimi** | **Yeni kullanıcı** |
| ![Kullanıcı yönetimi](docs/ekran-goruntuleri/23-kullanicilar.png) | ![Yeni kullanıcı](docs/ekran-goruntuleri/24-kullanici-formu.png) |
| **Şifre sıfırlama** | **Asistan paneli** |
| ![Şifre sıfırlama](docs/ekran-goruntuleri/25-sifre-sifirlama-formu.png) | ![Asistan paneli](docs/ekran-goruntuleri/26-asistan.png) |
| **Koyu tema** | **Daraltılmış menü** |
| ![Koyu tema](docs/ekran-goruntuleri/27-koyu-tema.png) | ![Daraltılmış menü](docs/ekran-goruntuleri/31-dar-menu.png) |
| **Arızalar (liste görünümü)** | **Genel arama** |
| ![Arızalar liste görünümü](docs/ekran-goruntuleri/32-ariza-listesi.png) | ![Genel arama](docs/ekran-goruntuleri/33-arama.png) |

## Görünüm

- Arayüzün tamamı DevExpress bileşenleriyle hazırlanmıştır. Tema **WXI**'dır; DevExpress'in özel palet
  özelliğiyle açık ve koyu olmak üzere iki **mor palet** tanımlanmıştır. Kartlar, menü ve başlıklar DevExpress'in
  HTML/CSS şablonlarıyla çizilir; bütün renkler tek bir yerden (`Renkler.cs`) gelir.
- **Gösterge paneli** günün özetiyle açılır: açık arıza, geciken bakım, kritik riskli ekipman ve bu ayki maliyet.
  Altındaki **tesis planında** her ekipman, bulunduğu lokasyonda risk renginde bir altıgendir; arızalı olanlar ünlemle
  işaretlenir. Altıgene tıklanınca ekipmanın kartı açılır. Yandaki liste o gün önce hangi işlere bakılacağını gösterir.
- **Sol menü** düğmesiyle (veya `Ctrl+B`) daraltılıp genişletilir; dar halde yalnız simgeler ve sayılar görünür.
- **Arızalar** panoda durumlarına göre sütunlara ayrılır; kart başka sütuna sürüklenince arızanın durumu değişir.
- Üstteki arama kutusu (`Ctrl+K`) ekipman, arıza ve ekranları birlikte arar.
- Üst çubuktaki ay / güneş düğmesiyle **açık ve koyu tema** arasında geçilir; seçim bir sonraki açılışta da hatırlanır.
- Tablolarda durum, öncelik, kritiklik ve risk seviyesi **renkli rozetlerle** gösterilir; gösterge panelindeki
  sayılar, grafikler ve tablolar yuvarlak köşeli kartlar içindedir.
- Programın **logosu** risk renkleriyle (yeşil, sarı, turuncu, kırmızı) çizilmiş altıgen bir halka ve ortasında dişlidir; giriş ve açılış
  ekranında, pencere simgesinde ve PDF raporların başlığında kullanılır.
- **Yazı boyutu** (Normal / Büyük / Çok büyük) sol alttaki kullanıcı menüsünden seçilir; program kapanmadan uygulanır.
- **Bakım takviminde** arama yapılabilir; listede seçilen planın tarihine gidilir.
- DevExpress'in kendi yazıları (mesaj kutusu düğmeleri, tablo menüleri, filtre ve dosya kaydetme pencereleri,
  takvim, rapor önizlemesi) **Türkçeye çevrilmiştir**.
- Ana pencerenin altındaki **durum çubuğu** veritabanı bağlantısını, giriş yapan kullanıcıyı ve oturum süresini gösterir.
- Program açılırken logolu bir **açılış ekranı** gösterilir; bu sırada veritabanı arka planda hazırlanır.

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
Her kullanıcı sol altta adına tıklayıp **Şifremi Değiştir** ile kendi şifresini değiştirebilir.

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

## Nesne Tabanlı Programlama

| Konu | Projedeki örneği |
|------|------------------|
| Kapsülleme | [`Oturum`](src/EkipmanTakip.Business/Guvenlik/Oturum.cs): kurucusu gizlidir, aktif kullanıcı yalnızca `Baslat` ve `Kapat` ile değişir |
| Kalıtım | Bütün varlıklar [`BaseEntity`](src/EkipmanTakip.Entities/Abstract/BaseEntity.cs), kayıt formları [`KayitFormu`](src/EkipmanTakip.WinUI/Formlar/KayitFormu.cs) sınıfından türer |
| Soyutlama | [`IRepository`](src/EkipmanTakip.DataAccess/Abstract/IRepository.cs), [`IServis`](src/EkipmanTakip.Business/Abstract/IServis.cs) arayüzleri ve [`ServisBase`](src/EkipmanTakip.Business/Concrete/ServisBase.cs) soyut sınıfı |
| Çok biçimlilik | [`FmeaRiskHesaplayici`](src/EkipmanTakip.Business/Risk/FmeaRiskHesaplayici.cs) ve [`GecmisVeriRiskHesaplayici`](src/EkipmanTakip.Business/Risk/GecmisVeriRiskHesaplayici.cs) aynı `Hesapla` metoduyla çağrılır |
| Generic yapılar | `EfRepository<T>` bütün tabloların ortak veri işlemlerini yapar |
| Tasarım desenleri | Repository, Strategy (risk yöntemleri), Template Method (servisler, formlar, raporlar), Singleton (oturum) |

Katmanların bağımlılık yönü `WinUI → Business → DataAccess → Entities` şeklindedir; arayüz kayıtlara iş katmanındaki servisler üzerinden erişir.

## Proje Yapısı

| Proje | Görevi |
|-------|--------|
| `EkipmanTakip.Entities` | Varlık sınıfları ve enum'lar |
| `EkipmanTakip.DataAccess` | Veritabanı erişimi (DbContext, Repository) |
| `EkipmanTakip.Business` | İş kuralları, risk hesaplama, yapay zeka |
| `EkipmanTakip.WinUI` | DevExpress arayüzü |
| `EkipmanTakip.Tests` | Birim ve entegrasyon testleri (xUnit) |
| `EkipmanTakip.Kurulum` | Kurulum paketi (setup.exe) projesi |

Ayrıntılı tasarım için: [docs/TASARIM.md](docs/TASARIM.md)

## Kurulum

### Kurulum paketi ile (setup.exe)

Bilgisayarda yalnızca **PostgreSQL 17** kurulu olmalıdır. .NET ve DevExpress dosyaları pakete dahildir.

1. [Releases](https://github.com/eylul1378/EkipmanTakip/releases/latest) sayfasından `setup.exe` ve `EkipmanTakipKurulum.msi`
   dosyaları **aynı klasöre** indirilir.
2. `setup.exe` çalıştırılır; Türkçe kurulum sihirbazı programı `C:\Program Files\Ekipman Takip Sistemi`
   klasörüne kurar, masaüstüne ve Başlat menüsüne **Ekipman Takip Sistemi** kısayolunu ekler.
3. Program ilk açıldığında **Veritabanı Bağlantısı** penceresi çıkar. PostgreSQL kurulurken belirlenen
   şifre yazılır, istenirse **Bağlantıyı Dene** ile kontrol edilip **Kaydet**'e basılır.
4. Veritabanı yoksa program onu kendisi oluşturur ve örnek verileri yükler; ardından giriş ekranı açılır.

Bağlantı bilgileri kullanıcının kendi klasörüne (`%APPDATA%\EkipmanTakip\appsettings.json`) kaydedilir.
Sonradan değiştirmek için giriş ekranındaki **Veritabanı ayarları** bağlantısı kullanılır; veritabanına
ulaşılamadığında da aynı pencere kendiliğinden açılır. Program, Windows'un **Uygulamalar** ayarından kaldırılır.

| 1. Karşılama | 2. Klasör seçimi | 3. Onay |
|---|---|---|
| ![Karşılama](docs/ekran-goruntuleri/28-kurulum-sihirbazi.png) | ![Klasör seçimi](docs/ekran-goruntuleri/38-kurulum-klasoru.png) | ![Onay](docs/ekran-goruntuleri/39-kurulum-onayi.png) |
| **4. Tamamlandı** | **5. İlk açılış** | |
| ![Kurulum tamamlandı](docs/ekran-goruntuleri/29-kurulum-tamamlandi.png) | ![Veritabanı bağlantısı](docs/ekran-goruntuleri/30-veritabani-baglantisi.png) | |

#### Kurulum paketini üretmek

Visual Studio'ya **Microsoft Visual Studio Installer Projects 2022** eklentisi kurulur ve çözümdeki
`EkipmanTakip.Kurulum` projesi **Release** ayarında derlenir (Çözüm Gezgini'nde projeye sağ tık → Derle).
Komut satırından:

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.com" EkipmanTakip.sln /Build "Release|Any CPU" /Project EkipmanTakip.Kurulum
```

Proje, programı `Properties\PublishProfiles\Kurulum.pubxml` ayarıyla (.NET dahil, 64 bit) yayımlayıp pakete
koyar. Sonuç `EkipmanTakip.Kurulum\Release\` klasöründe `setup.exe` ve `EkipmanTakipKurulum.msi` olarak oluşur.
`appsettings.json` şifre içerdiği için pakete konmaz.

### Kaynak koddan çalıştırma

#### Gereksinimler

- Visual Studio 2022 / 2026 (.NET 10 SDK)
- DevExpress WinForms 26.1
- PostgreSQL 17
- Ollama ve `gemma3:4b` modeli (sadece asistan için; olmadan da program çalışır)

#### Veritabanı ayarı

Program ilk çalıştırıldığında yukarıdaki **Veritabanı Bağlantısı** penceresi açılır; bilgileri oraya yazmak yeterlidir.
Tablolar ilk açılışta otomatik oluşturulur.

İstenirse ayar elle de verilebilir: `src/EkipmanTakip.WinUI/appsettings.example.json` dosyası aynı klasöre
`appsettings.json` adıyla kopyalanır ve `Password=SIFRENIZI_YAZIN` kısmına PostgreSQL şifresi yazılır
(`appsettings.json` şifre içerdiği için GitHub'a gönderilmez).

Veritabanı boşsa örnek veriler (9 kategori, 154 ekipman, 10 lokasyon, yaklaşık 330 bakım planı ve son 2 yılın
yaklaşık 2000 arıza ve 1900 bakım kaydı) otomatik yüklenir.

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

Toplam 86 test vardır. Birim testleri (şifreleme, doğrulama kuralları, risk hesaplama) ve entegrasyon testleri (servislerin gerçek
veritabanında çalışması) bulunur. Entegrasyon testleri geçici `ekipman_takip_test` veritabanını
kullanır ve iş bitince siler.
