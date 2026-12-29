using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Business.Risk;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.VeriTohumlama;

/// <summary>
/// Sistemi denemek ve yapay zeka modelini eğitmek için gerçekçi örnek veri üretir.
/// Son 2 yıl gün gün simüle edilir: yaşlı, bakımı aksatılan ve bakımı geciken ekipmanlar
/// daha sık arıza yapar. Aynı sonuç için sabit bir rastgelelik tohumu kullanılır.
/// </summary>
public class OrnekVeriOlusturucu
{
    private const int SimulasyonGunu = 730;

    /// <summary>Periyodik bakımda değişebilecek parçalar (kategori kod ön ekine göre).</summary>
    private static readonly Dictionary<string, string[]> Parcalar = new()
    {
        ["CNC"] = new[] { "Kesici takım seti", "Soğutma sıvısı filtresi", "Kızak sileceği", "Eksen kayışı" },
        ["KMP"] = new[] { "Yağ filtresi", "Hava filtresi", "Separatör filtresi", "V kayışı" },
        ["FRK"] = new[] { "Fren balatası", "Hidrolik filtre", "Zincir", "Akü suyu ve kutup başı" },
        ["KNV"] = new[] { "Rulman", "Bant tamir parçası", "Sensör", "Tahrik zinciri" },
        ["PRS"] = new[] { "Hidrolik filtre", "Conta seti", "Hidrolik hortum" },
        ["JEN"] = new[] { "Yağ filtresi", "Yakıt filtresi", "Antifriz", "Akü" },
        ["HVC"] = new[] { "Hava filtresi", "Fan kayışı", "Drenaj hortumu" },
        ["KYN"] = new[] { "Torç memesi", "Kontak meme", "Tel sürme makarası" },
        ["ROB"] = new[] { "Redüktör yağı", "Kablo paketi kelepçesi", "Tutucu contası" },
    };

    /// <summary>Sunumda canlı görünsün diye son arızalardan kaç tanesi açık bırakılır.</summary>
    public const int AcikArizaSayisi = 8;

    /// <summary>Tüm kategorilerin arıza sıklığını birlikte ayarlar (yapay zeka için yeterli arıza geçmişi).</summary>
    private const double ArizaCarpani = 0.7;
    private readonly Func<EkipmanTakipContext> _contextOlustur;
    private readonly Random _rnd = new(2026);

    public OrnekVeriOlusturucu(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
    }

    /// <summary>Örnek kullanıcıların giriş bilgileri (README'de de yazılıdır).</summary>
    public static readonly (string KullaniciAdi, string Sifre, KullaniciRolu Rol, string Ad, string Soyad)[] DemoKullanicilar =
    {
        ("yonetici",   "Yonetici123",  KullaniciRolu.Yonetici,  "Deniz",  "Aksoy"),
        ("teknisyen1", "Teknisyen123", KullaniciRolu.Teknisyen, "Mehmet", "Demir"),
        ("teknisyen2", "Teknisyen123", KullaniciRolu.Teknisyen, "Elif",   "Şahin"),
        ("teknisyen3", "Teknisyen123", KullaniciRolu.Teknisyen, "Burak",  "Çelik"),
        ("operator1",  "Operator123",  KullaniciRolu.Operator,  "Zeynep", "Arslan"),
        ("operator2",  "Operator123",  KullaniciRolu.Operator,  "Emre",   "Koç"),
    };

    private sealed record KategoriSablonu(
        string Ad, string Aciklama, string KodOnEki, int PeriyotGun, double GunlukArizaOrani,
        KritiklikSeviyesi TipikKritiklik, int Adet, string[] Markalar, string[] Adlar,
        string[] Arizalar, string[] Cozumler, string[] BakimIslemleri);

    private static readonly KategoriSablonu[] Sablonlar =
    {
        new("CNC Tezgahı", "Bilgisayar kontrollü talaşlı imalat tezgahları", "CNC", 90, 0.0045, KritiklikSeviyesi.Yuksek, 20,
            new[] { "Mazak", "DMG Mori", "Haas" }, new[] { "CNC Torna Tezgahı", "CNC Dik İşleme Merkezi", "CNC Freze" },
            new[] { "İş mili aşırı ısınıyor", "Eksen servo alarmı", "Takım değiştirici sıkıştı", "Soğutma sıvısı pompası çalışmıyor", "Konumlandırma hatası" },
            new[] { "İş mili rulmanı değiştirildi", "Servo sürücü resetlendi ve kablo bağlantısı yenilendi", "Takım magazini ayarlandı", "Pompa motoru değiştirildi", "Eksen kalibrasyonu yapıldı" },
            new[] { "Yağlama sistemi kontrolü, kızak temizliği, eksen boşluk ölçümü", "Soğutma sıvısı değişimi ve filtre temizliği" }),
        new("Kompresör", "Basınçlı hava kompresörleri", "KMP", 60, 0.0040, KritiklikSeviyesi.Yuksek, 16,
            new[] { "Atlas Copco", "Kaeser", "Ingersoll Rand" }, new[] { "Vidalı Kompresör", "Pistonlu Kompresör" },
            new[] { "Basınç düşük", "Aşırı ısınma alarmı", "Yağ kaçağı", "Emniyet ventili atıyor" },
            new[] { "Hava filtresi ve separatör değiştirildi", "Fan motoru onarıldı", "Conta değiştirildi", "Basınç şalteri ayarlandı" },
            new[] { "Yağ ve yağ filtresi değişimi", "Hava filtresi değişimi, kayış gerginlik kontrolü" }),
        new("Forklift", "Depo ve sevkiyat forkliftleri", "FRK", 30, 0.0050, KritiklikSeviyesi.Orta, 24,
            new[] { "Toyota", "Linde", "Jungheinrich" }, new[] { "Akülü Forklift", "Dizel Forklift" },
            new[] { "Akü şarj tutmuyor", "Hidrolik kaldırma zayıf", "Fren tutmuyor", "Direksiyon sertleşti" },
            new[] { "Akü hücreleri yenilendi", "Hidrolik yağ ve conta değiştirildi", "Fren balatası değiştirildi", "Direksiyon pompası onarıldı" },
            new[] { "Akü bakımı, lastik ve fren kontrolü", "Hidrolik yağ seviyesi ve zincir yağlama" }),
        new("Konveyör Bandı", "Üretim hattı taşıma bantları", "KNV", 45, 0.0035, KritiklikSeviyesi.Orta, 22,
            new[] { "Interroll", "Dorner" }, new[] { "Bantlı Konveyör", "Rulolu Konveyör" },
            new[] { "Bant kayıyor", "Tahrik motoru durdu", "Rulman sesi var", "Sensör ürünü algılamıyor" },
            new[] { "Bant gerginliği ayarlandı", "Motor sargısı yenilendi", "Rulmanlar değiştirildi", "Sensör değiştirildi" },
            new[] { "Bant gerginlik ve hizalama kontrolü", "Rulman yağlama, sensör temizliği" }),
        new("Hidrolik Pres", "Şekillendirme ve kesme presleri", "PRS", 60, 0.0040, KritiklikSeviyesi.CokYuksek, 12,
            new[] { "Ermaksan", "Schuler" }, new[] { "Hidrolik Pres", "Abkant Pres" },
            new[] { "Hidrolik basınç dalgalanıyor", "Silindir yağ kaçırıyor", "Emniyet perdesi arızası" },
            new[] { "Basınç valfi değiştirildi", "Silindir keçeleri yenilendi", "Emniyet perdesi alıcısı değiştirildi" },
            new[] { "Hidrolik yağ analizi ve filtre değişimi", "Emniyet sistemleri testi" }),
        new("Jeneratör", "Yedek güç kaynakları", "JEN", 180, 0.0015, KritiklikSeviyesi.CokYuksek, 8,
            new[] { "Aksa", "Cummins" }, new[] { "Dizel Jeneratör" },
            new[] { "Otomatik devreye girmedi", "Akü zayıf", "Yakıt filtresi tıkalı" },
            new[] { "Transfer panosu kontaktörü değiştirildi", "Akü değiştirildi", "Yakıt filtresi değiştirildi" },
            new[] { "Yük testi, yağ ve antifriz kontrolü", "Akü ve yakıt sistemi kontrolü" }),
        new("İklimlendirme", "Klima ve havalandırma sistemleri", "HVC", 90, 0.0025, KritiklikSeviyesi.Dusuk, 20,
            new[] { "Daikin", "Carrier", "Mitsubishi" }, new[] { "Salon Tipi Klima", "Klima Santrali" },
            new[] { "Soğutma yapmıyor", "Su damlatıyor", "Fan gürültülü" },
            new[] { "Gaz şarjı yapıldı", "Drenaj hattı açıldı", "Fan rulmanı değiştirildi" },
            new[] { "Filtre temizliği, gaz basıncı kontrolü", "Serpantin ve drenaj temizliği" }),
        new("Kaynak Makinesi", "Gazaltı ve elektrik ark kaynak makineleri", "KYN", 120, 0.0030, KritiklikSeviyesi.Orta, 20,
            new[] { "Magmaweld", "Lincoln Electric", "Miller" }, new[] { "Gazaltı Kaynak Makinesi", "Robot Kaynak İstasyonu" },
            new[] { "Tel sürme ünitesi takılıyor", "Ark kararsız", "Torç aşırı ısınıyor" },
            new[] { "Tel sürme makaraları değiştirildi", "Topraklama kablosu yenilendi", "Torç soğutma hattı temizlendi" },
            new[] { "Torç ve kablo kontrolü, tel sürme temizliği", "Gaz hattı kaçak testi" }),
        new("Endüstriyel Robot", "Kaynak, montaj ve paletleme robotları", "ROB", 90, 0.0035, KritiklikSeviyesi.Yuksek, 12,
            new[] { "ABB", "KUKA", "Fanuc" }, new[] { "Kaynak Robotu", "Montaj Robotu", "Paletleme Robotu" },
            new[] { "Eksen enkoder hatası", "Tutucu basınç kaybı", "Haberleşme hatası", "Redüktörden ses geliyor" },
            new[] { "Enkoder kablosu değiştirildi", "Tutucu silindiri ve hortumu yenilendi", "Ağ modülü değiştirildi", "Redüktör yağı değiştirildi, dişliler kontrol edildi" },
            new[] { "Redüktör yağ kontrolü, kablo paketi kontrolü", "Sıfır noktası kalibrasyonu ve yedekleme" }),
    };

    private static readonly (string Ad, string Bina, string Kat)[] LokasyonListesi =
    {
        ("Üretim Hattı A", "Ana Bina", "Zemin Kat"),
        ("Üretim Hattı B", "Ana Bina", "Zemin Kat"),
        ("Pres Bölümü", "Ana Bina", "Zemin Kat"),
        ("Depo", "Lojistik Binası", "Zemin Kat"),
        ("Enerji Odası", "Ana Bina", "Bodrum Kat"),
        ("Ofisler", "İdari Bina", "1. Kat"),
        ("Üretim Hattı C", "Ana Bina", "Zemin Kat"),
        ("Montaj Hattı", "Montaj Binası", "Zemin Kat"),
        ("Boyahane", "Montaj Binası", "Zemin Kat"),
        ("Sevkiyat Alanı", "Lojistik Binası", "Zemin Kat"),
    };

    public async Task OlusturAsync()
    {
        var bugun = DateTime.Today;
        var simBaslangic = bugun.AddDays(-SimulasyonGunu);

        var kullanicilar = DemoKullanicilar.Select((d, i) => new Kullanici
        {
            KullaniciAdi = d.KullaniciAdi,
            SifreHash = SifreHasher.Hashle(d.Sifre),
            Rol = d.Rol,
            Ad = d.Ad,
            Soyad = d.Soyad,
            Eposta = $"{d.KullaniciAdi}@ornekfabrika.com",
            Telefon = $"0555 010 20 {i + 1:00}", // örnek (gerçek olmayan) numara
        }).ToList();
        var teknisyenler = kullanicilar.Where(k => k.Rol == KullaniciRolu.Teknisyen).ToList();
        var bildirenler = kullanicilar.Where(k => k.Rol != KullaniciRolu.Teknisyen).ToList();

        var lokasyonlar = LokasyonListesi
            .Select(l => new Lokasyon { Ad = l.Ad, Bina = l.Bina, Kat = l.Kat })
            .ToList();

        var kategoriler = new List<Kategori>();
        var ekipmanlar = new List<Ekipman>();
        var planlar = new List<BakimPlani>();
        var arizalar = new List<ArizaKaydi>();
        var bakimlar = new List<BakimKaydi>();

        foreach (var s in Sablonlar)
        {
            var kategori = new Kategori { Ad = s.Ad, Aciklama = s.Aciklama, VarsayilanBakimPeriyoduGun = s.PeriyotGun };
            kategoriler.Add(kategori);

            for (int i = 1; i <= s.Adet; i++)
            {
                var alim = bugun.AddDays(-_rnd.Next(180, 12 * 365));
                var ekipman = new Ekipman
                {
                    Kod = $"{s.KodOnEki}-{i:000}",
                    Ad = Sec(s.Adlar),
                    Marka = Sec(s.Markalar),
                    Model = $"{(char)('A' + _rnd.Next(26))}{_rnd.Next(100, 999)}",
                    SeriNo = $"SN{_rnd.Next(100000, 999999)}",
                    AlimTarihi = alim,
                    GarantiBitisTarihi = alim.AddYears(2),
                    AlimBedeli = Math.Round((decimal)(_rnd.Next(50, 2500) * 1000), 0),
                    Kritiklik = KritiklikBelirle(s.TipikKritiklik),
                    Durum = EkipmanDurumu.Calisiyor,
                    Kategori = kategori,
                    Lokasyon = LokasyonSec(s, lokasyonlar),
                    OlusturmaTarihi = alim,
                };
                ekipmanlar.Add(ekipman);

                var plan = new BakimPlani
                {
                    Ekipman = ekipman,
                    Ad = $"{s.Ad} periyodik bakımı",
                    BakimTuru = BakimTuru.Onleyici,
                    PeriyotGun = s.PeriyotGun,
                    Talimatlar = string.Join("; ", s.BakimIslemleri),
                };
                planlar.Add(plan);

                Simule(ekipman, plan, s, simBaslangic, bugun, teknisyenler, bildirenler, arizalar, bakimlar);

                // Ölçüm hassasiyeti önemli olan ekipmanlara 6 ayda bir kalibrasyon planı.
                if (s.KodOnEki is "CNC" or "PRS" or "ROB" or "KYN" or "KMP" or "KNV")
                    EkPlanEkle(ekipman, "Kalibrasyon", BakimTuru.Kalibrasyon, 180,
                               "Ölçüm ve ayar değerlerinin kontrolü, sapmaların düzeltilmesi",
                               "Kalibrasyon yapıldı, ölçüm değerleri tolerans içinde",
                               simBaslangic, bugun, teknisyenler, planlar, bakimlar);

                // Kritik ekipmanlara ek olarak yıllık genel kontrol planı.
                if (ekipman.Kritiklik >= KritiklikSeviyesi.Yuksek)
                    EkPlanEkle(ekipman, "Yıllık genel kontrol", BakimTuru.GenelKontrol, 365,
                               "Genel durum tespiti, emniyet kontrolleri, ölçüm ve raporlama",
                               "Genel durum tespiti ve emniyet kontrolleri yapıldı, ölçümler raporlandı",
                               simBaslangic, bugun, teknisyenler, planlar, bakimlar);
            }
        }

        DemoIcinDurumlariAyarla(ekipmanlar, arizalar, teknisyenler);
        var riskler = RiskGecmisiOlustur(ekipmanlar, arizalar, bakimlar, planlar, bugun);

        await using var context = _contextOlustur();
        context.Kullanicilar.AddRange(kullanicilar);
        context.Lokasyonlar.AddRange(lokasyonlar);
        context.Kategoriler.AddRange(kategoriler);
        context.Ekipmanlar.AddRange(ekipmanlar);
        context.BakimPlanlari.AddRange(planlar);
        context.ArizaKayitlari.AddRange(arizalar);
        context.BakimKayitlari.AddRange(bakimlar);
        context.RiskDegerlendirmeleri.AddRange(riskler);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Son 12 ayın her ayı ve bugün için standart FMEA ile risk değerlendirmesi üretir.
    /// Böylece risk ekranında her ekipmanın riskinin zamanla nasıl değiştiği grafikle görülebilir.
    /// </summary>
    private static List<RiskDegerlendirmesi> RiskGecmisiOlustur(List<Ekipman> ekipmanlar, List<ArizaKaydi> arizalar,
        List<BakimKaydi> bakimlar, List<BakimPlani> planlar, DateTime bugun)
    {
        var arizaGruplari = arizalar.ToLookup(a => a.Ekipman);
        var bakimGruplari = bakimlar.ToLookup(b => b.Ekipman);
        var planGruplari = planlar.ToLookup(p => p.Ekipman);
        var veriler = ekipmanlar.Select(e => new EkipmanVerisi(
            e, arizaGruplari[e].ToList(), bakimGruplari[e].ToList(), planGruplari[e].ToList())).ToList();

        var yontem = new FmeaRiskHesaplayici();
        var riskler = new List<RiskDegerlendirmesi>();
        for (int ay = 12; ay >= 0; ay--)
        {
            // Geçmiş aylar ayın ilk günü sabah, bugünkü değerlendirme sabah 08:00 olarak kaydedilir.
            // Bugünkü değerlendirme saat 08:00'e yazılır; veri sabah erkenden yüklenirse şu andan
            // önceye alınır (yoksa "Riskleri Hesapla" ile yapılan yeni hesaplama en son kayıt olmaz).
            var tarih = ay == 0
                ? (DateTime.Now < bugun.AddHours(8) ? DateTime.Now.AddMinutes(-1) : bugun.AddHours(8))
                : new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-ay).AddHours(8);
            foreach (var (ekipman, girdi) in RiskGirdisiOlusturucu.Olustur(veriler.Where(v => v.Ekipman.AlimTarihi <= tarih), tarih))
                riskler.Add(RiskGirdisiOlusturucu.KayitOlustur(ekipman, yontem.Hesapla(girdi), yontem, tarih));
        }
        return riskler;
    }

    /// <summary>Bir ekipmanın son 2 yılını gün gün simüle eder.</summary>
    private void Simule(Ekipman e, BakimPlani plan, KategoriSablonu s, DateTime simBaslangic, DateTime bugun,
                        List<Kullanici> teknisyenler, List<Kullanici> bildirenler,
                        List<ArizaKaydi> arizalar, List<BakimKaydi> bakimlar)
    {
        // Gizli özellikler: bakım disiplini (0.3 = çok aksatılıyor, 1 = zamanında) ve ekipmanın "yıpranmışlığı".
        double disiplin = 0.3 + _rnd.NextDouble() * 0.7;
        double yipranma = _rnd.NextDouble() * 2.0;

        var baslangic = e.AlimTarihi > simBaslangic ? e.AlimTarihi : simBaslangic;
        var sonrakiBakim = baslangic.AddDays(_rnd.Next(1, s.PeriyotGun));
        DateTime? sonBakim = null;
        var arizaBitis = DateTime.MinValue;
        // Sorunu kökünden çözülmeyen makine kısa süre içinde tekrar arıza yapar (gerçek hayatta sık görülür).
        double tekrarEgilimi = _rnd.NextDouble() * 4;
        DateTime? sonAriza = null;

        for (var gun = baslangic; gun < bugun; gun = gun.AddDays(1))
        {
            int gecikme = (gun - sonrakiBakim).Days;

            // Bakım günü geldiyse disipline göre bakım yapılır veya ertelenir.
            // Disiplini düşük ekipmanlarda bakım haftalarca gecikebilir.
            if (gecikme >= 0 && _rnd.NextDouble() < disiplin * disiplin * 0.25)
            {
                bakimlar.Add(new BakimKaydi
                {
                    Ekipman = e,
                    BakimPlani = plan,
                    Teknisyen = Sec(teknisyenler),
                    BakimTuru = BakimTuru.Onleyici,
                    BakimTarihi = gun.AddHours(_rnd.Next(8, 17)),
                    YapilanIslemler = Sec(s.BakimIslemleri),
                    DegisenParcalar = _rnd.NextDouble() < 0.45 ? Sec(Parcalar[s.KodOnEki]) : null,
                    SureSaat = Math.Round(1 + _rnd.NextDouble() * 4, 1),
                    Maliyet = Math.Round((decimal)(500 + _rnd.Next(0, 4000)), 0),
                    OlusturmaTarihi = gun,
                });
                sonBakim = gun;
                sonrakiBakim = gun.AddDays(s.PeriyotGun);
                gecikme = (gun - sonrakiBakim).Days;
            }

            if (gun < arizaBitis)
                continue;

            double yas = (gun - e.AlimTarihi).TotalDays / 365.25;
            double olasilik = s.GunlukArizaOrani * ArizaCarpani
                              * (1 + yas / 4)
                              * (1 + Math.Clamp(gecikme, 0, 60) / 20.0)  // gecikmenin etkisi en fazla 4 kat
                              * (1.5 - disiplin)
                              * (1 + yipranma)
                              * (sonAriza is { } son ? 1 + tekrarEgilimi * Math.Exp(-(gun - son).TotalDays / 30) : 1);

            if (_rnd.NextDouble() < olasilik)
            {
                var ariza = ArizaOlustur(e, s, gun, teknisyenler, bildirenler);
                arizalar.Add(ariza);
                arizaBitis = ariza.CozumTarihi!.Value.Date.AddDays(1);
                sonAriza = gun;
            }
        }

        plan.SonBakimTarihi = sonBakim;
        plan.SonrakiBakimTarihi = sonrakiBakim;
    }

    /// <summary>
    /// Ana periyodik bakımın yanında ek bir plan (kalibrasyon, yıllık kontrol) oluşturur ve geçmişini üretir.
    /// Bu bakımlar genelde zamanında, en fazla birkaç hafta gecikmeyle yapılır.
    /// </summary>
    private void EkPlanEkle(Ekipman e, string ad, BakimTuru tur, int periyotGun, string talimatlar, string yapilan,
                            DateTime simBaslangic, DateTime bugun, List<Kullanici> teknisyenler,
                            List<BakimPlani> planlar, List<BakimKaydi> bakimlar)
    {
        var plan = new BakimPlani { Ekipman = e, Ad = ad, BakimTuru = tur, PeriyotGun = periyotGun, Talimatlar = talimatlar };
        planlar.Add(plan);

        var baslangic = e.AlimTarihi > simBaslangic ? e.AlimTarihi : simBaslangic;
        var sonraki = baslangic.AddDays(_rnd.Next(30, periyotGun));
        DateTime? son = null;
        while (true)
        {
            var yapilis = sonraki.AddDays(_rnd.Next(0, 21));
            if (yapilis >= bugun)
                break;
            bakimlar.Add(new BakimKaydi
            {
                Ekipman = e,
                BakimPlani = plan,
                Teknisyen = Sec(teknisyenler),
                BakimTuru = tur,
                BakimTarihi = yapilis.AddHours(_rnd.Next(8, 17)),
                YapilanIslemler = yapilan,
                SureSaat = Math.Round(1.5 + _rnd.NextDouble() * 4, 1),
                Maliyet = Math.Round((decimal)(1000 + _rnd.Next(0, 5000)), 0),
                OlusturmaTarihi = yapilis,
            });
            son = yapilis;
            sonraki = yapilis.AddDays(periyotGun);
        }
        plan.SonBakimTarihi = son;
        plan.SonrakiBakimTarihi = sonraki;
    }

    private ArizaKaydi ArizaOlustur(Ekipman e, KategoriSablonu s, DateTime gun,
                                    List<Kullanici> teknisyenler, List<Kullanici> bildirenler)
    {
        int idx = _rnd.Next(s.Arizalar.Length);
        int kritik = (int)e.Kritiklik;
        var tarih = gun.AddHours(_rnd.Next(7, 20)).AddMinutes(_rnd.Next(60));
        double durus = Math.Round((0.5 + _rnd.NextDouble() * 6) * (0.6 + kritik * 0.35) * (_rnd.NextDouble() < 0.15 ? 4 : 1), 1);

        return new ArizaKaydi
        {
            Ekipman = e,
            BildirenKullanici = Sec(bildirenler),
            AtananTeknisyen = Sec(teknisyenler),
            Baslik = s.Arizalar[idx],
            Aciklama = $"{e.Kod} kodlu ekipmanda '{s.Arizalar[idx].ToLower()}' sorunu bildirildi.",
            ArizaTarihi = tarih,
            Oncelik = (OncelikSeviyesi)Math.Clamp(kritik - 1 + _rnd.Next(-1, 2), 1, 4),
            Durum = ArizaDurumu.Cozuldu,
            CozumTarihi = Min(tarih.AddHours(durus + _rnd.Next(0, 3)), DateTime.Now),
            CozumAciklamasi = s.Cozumler[Math.Min(idx, s.Cozumler.Length - 1)],
            DurusSuresiSaat = durus,
            Maliyet = Math.Round((decimal)(durus * (150 + kritik * 100) + _rnd.Next(0, 6000)), 0),
            OlusturmaTarihi = tarih,
        };
    }

    /// <summary>Sunumda canlı görünmesi için birkaç açık arıza ve farklı durumlar oluşturur.</summary>
    private void DemoIcinDurumlariAyarla(List<Ekipman> ekipmanlar, List<ArizaKaydi> arizalar, List<Kullanici> teknisyenler)
    {
        var acikDurumlar = new[] { ArizaDurumu.Acik, ArizaDurumu.MudahaleEdiliyor, ArizaDurumu.ParcaBekleniyor };
        var sonArizalar = arizalar
            .Where(a => a.ArizaTarihi >= DateTime.Today.AddDays(-20))
            .OrderByDescending(a => a.ArizaTarihi)
            .GroupBy(a => a.Ekipman)
            .Select(g => g.First())
            .Take(AcikArizaSayisi)
            .ToList();

        for (int i = 0; i < sonArizalar.Count; i++)
        {
            var a = sonArizalar[i];
            a.Durum = acikDurumlar[i % acikDurumlar.Length];
            a.CozumTarihi = null;
            a.CozumAciklamasi = null;
            a.Maliyet = 0;
            if (a.Durum == ArizaDurumu.Acik)
                a.AtananTeknisyen = null;
            a.Ekipman.Durum = EkipmanDurumu.Arizali;
        }

        var calisanlar = ekipmanlar.Where(e => e.Durum == EkipmanDurumu.Calisiyor).ToList();
        if (calisanlar.Count > 2)
        {
            foreach (var e in calisanlar.Where((_, i) => i % 40 == 0))
                e.Durum = EkipmanDurumu.Bakimda;
            var enEski = calisanlar.Where(e => e.Durum == EkipmanDurumu.Calisiyor).OrderBy(e => e.AlimTarihi).First();
            enEski.Durum = EkipmanDurumu.HizmetDisi;
            enEski.Notlar = "Yenileme yatırımı bekleniyor.";
        }
    }

    private KritiklikSeviyesi KritiklikBelirle(KritiklikSeviyesi tipik)
        => (KritiklikSeviyesi)Math.Clamp((int)tipik + _rnd.Next(-1, 2), 1, 5);

    /// <summary>Ekipmanı türüne uygun bir yere koyar (ör. forklift depoda, pres pres bölümünde).</summary>
    private Lokasyon LokasyonSec(KategoriSablonu s, List<Lokasyon> lokasyonlar)
    {
        // Lokasyon sırası LokasyonListesi ile aynıdır: 0 Hat A, 1 Hat B, 2 Pres, 3 Depo, 4 Enerji,
        // 5 Ofisler, 6 Hat C, 7 Montaj, 8 Boyahane, 9 Sevkiyat.
        int[] uygunlar = s.KodOnEki switch
        {
            "FRK" => new[] { 3, 3, 9 },
            "PRS" => new[] { 2 },
            "JEN" or "KMP" => new[] { 4, 4, 4, 0, 1, 6 },
            "HVC" => new[] { 5, 5, 0, 1, 3, 6, 7, 8 },
            "ROB" => new[] { 7, 7, 6, 8 },
            "KNV" => new[] { 0, 1, 6, 7, 9 },
            _ => new[] { 0, 1, 6, 7 },
        };
        return lokasyonlar[Sec(uygunlar)];
    }

    private T Sec<T>(IReadOnlyList<T> liste) => liste[_rnd.Next(liste.Count)];

    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;
}
