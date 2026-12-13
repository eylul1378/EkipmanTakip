using EkipmanTakip.Business.Guvenlik;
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
    private readonly Func<EkipmanTakipContext> _contextOlustur;
    private readonly Random _rnd = new(2026);

    public OrnekVeriOlusturucu(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
    }

    /// <summary>Örnek kullanıcıların giriş bilgileri (README'de de yazılıdır).</summary>
    public static readonly (string KullaniciAdi, string Sifre, KullaniciRolu Rol, string Ad, string Soyad)[] DemoKullanicilar =
    {
        ("yonetici",   "Yonetici123",  KullaniciRolu.Yonetici,  "Ahmet",  "Kaya"),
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
        new("CNC Tezgahı", "Bilgisayar kontrollü talaşlı imalat tezgahları", "CNC", 90, 0.0045, KritiklikSeviyesi.Yuksek, 5,
            new[] { "Mazak", "DMG Mori", "Haas" }, new[] { "CNC Torna Tezgahı", "CNC Dik İşleme Merkezi", "CNC Freze" },
            new[] { "İş mili aşırı ısınıyor", "Eksen servo alarmı", "Takım değiştirici sıkıştı", "Soğutma sıvısı pompası çalışmıyor", "Konumlandırma hatası" },
            new[] { "İş mili rulmanı değiştirildi", "Servo sürücü resetlendi ve kablo bağlantısı yenilendi", "Takım magazini ayarlandı", "Pompa motoru değiştirildi", "Eksen kalibrasyonu yapıldı" },
            new[] { "Yağlama sistemi kontrolü, kızak temizliği, eksen boşluk ölçümü", "Soğutma sıvısı değişimi ve filtre temizliği" }),
        new("Kompresör", "Basınçlı hava kompresörleri", "KMP", 60, 0.0040, KritiklikSeviyesi.Yuksek, 4,
            new[] { "Atlas Copco", "Kaeser", "Ingersoll Rand" }, new[] { "Vidalı Kompresör", "Pistonlu Kompresör" },
            new[] { "Basınç düşük", "Aşırı ısınma alarmı", "Yağ kaçağı", "Emniyet ventili atıyor" },
            new[] { "Hava filtresi ve separatör değiştirildi", "Fan motoru onarıldı", "Conta değiştirildi", "Basınç şalteri ayarlandı" },
            new[] { "Yağ ve yağ filtresi değişimi", "Hava filtresi değişimi, kayış gerginlik kontrolü" }),
        new("Forklift", "Depo ve sevkiyat forkliftleri", "FRK", 30, 0.0050, KritiklikSeviyesi.Orta, 5,
            new[] { "Toyota", "Linde", "Jungheinrich" }, new[] { "Akülü Forklift", "Dizel Forklift" },
            new[] { "Akü şarj tutmuyor", "Hidrolik kaldırma zayıf", "Fren tutmuyor", "Direksiyon sertleşti" },
            new[] { "Akü hücreleri yenilendi", "Hidrolik yağ ve conta değiştirildi", "Fren balatası değiştirildi", "Direksiyon pompası onarıldı" },
            new[] { "Akü bakımı, lastik ve fren kontrolü", "Hidrolik yağ seviyesi ve zincir yağlama" }),
        new("Konveyör Bandı", "Üretim hattı taşıma bantları", "KNV", 45, 0.0035, KritiklikSeviyesi.Orta, 4,
            new[] { "Interroll", "Dorner" }, new[] { "Bantlı Konveyör", "Rulolu Konveyör" },
            new[] { "Bant kayıyor", "Tahrik motoru durdu", "Rulman sesi var", "Sensör ürünü algılamıyor" },
            new[] { "Bant gerginliği ayarlandı", "Motor sargısı yenilendi", "Rulmanlar değiştirildi", "Sensör değiştirildi" },
            new[] { "Bant gerginlik ve hizalama kontrolü", "Rulman yağlama, sensör temizliği" }),
        new("Hidrolik Pres", "Şekillendirme ve kesme presleri", "PRS", 60, 0.0040, KritiklikSeviyesi.CokYuksek, 3,
            new[] { "Ermaksan", "Schuler" }, new[] { "Hidrolik Pres", "Abkant Pres" },
            new[] { "Hidrolik basınç dalgalanıyor", "Silindir yağ kaçırıyor", "Emniyet perdesi arızası" },
            new[] { "Basınç valfi değiştirildi", "Silindir keçeleri yenilendi", "Emniyet perdesi alıcısı değiştirildi" },
            new[] { "Hidrolik yağ analizi ve filtre değişimi", "Emniyet sistemleri testi" }),
        new("Jeneratör", "Yedek güç kaynakları", "JEN", 180, 0.0015, KritiklikSeviyesi.CokYuksek, 2,
            new[] { "Aksa", "Cummins" }, new[] { "Dizel Jeneratör" },
            new[] { "Otomatik devreye girmedi", "Akü zayıf", "Yakıt filtresi tıkalı" },
            new[] { "Transfer panosu kontaktörü değiştirildi", "Akü değiştirildi", "Yakıt filtresi değiştirildi" },
            new[] { "Yük testi, yağ ve antifriz kontrolü", "Akü ve yakıt sistemi kontrolü" }),
        new("İklimlendirme", "Klima ve havalandırma sistemleri", "HVC", 90, 0.0025, KritiklikSeviyesi.Dusuk, 4,
            new[] { "Daikin", "Carrier", "Mitsubishi" }, new[] { "Salon Tipi Klima", "Klima Santrali" },
            new[] { "Soğutma yapmıyor", "Su damlatıyor", "Fan gürültülü" },
            new[] { "Gaz şarjı yapıldı", "Drenaj hattı açıldı", "Fan rulmanı değiştirildi" },
            new[] { "Filtre temizliği, gaz basıncı kontrolü", "Serpantin ve drenaj temizliği" }),
        new("Kaynak Makinesi", "Gazaltı ve elektrik ark kaynak makineleri", "KYN", 120, 0.0030, KritiklikSeviyesi.Orta, 4,
            new[] { "Magmaweld", "Lincoln Electric", "Miller" }, new[] { "Gazaltı Kaynak Makinesi", "Robot Kaynak İstasyonu" },
            new[] { "Tel sürme ünitesi takılıyor", "Ark kararsız", "Torç aşırı ısınıyor" },
            new[] { "Tel sürme makaraları değiştirildi", "Topraklama kablosu yenilendi", "Torç soğutma hattı temizlendi" },
            new[] { "Torç ve kablo kontrolü, tel sürme temizliği", "Gaz hattı kaçak testi" }),
    };

    private static readonly (string Ad, string Bina, string Kat)[] LokasyonListesi =
    {
        ("Üretim Hattı A", "Ana Bina", "Zemin Kat"),
        ("Üretim Hattı B", "Ana Bina", "Zemin Kat"),
        ("Pres Bölümü", "Ana Bina", "Zemin Kat"),
        ("Depo", "Lojistik Binası", "Zemin Kat"),
        ("Enerji Odası", "Ana Bina", "Bodrum Kat"),
        ("Ofisler", "İdari Bina", "1. Kat"),
    };

    public async Task OlusturAsync()
    {
        var bugun = DateTime.Today;
        var simBaslangic = bugun.AddDays(-SimulasyonGunu);

        var kullanicilar = DemoKullanicilar.Select(d => new Kullanici
        {
            KullaniciAdi = d.KullaniciAdi,
            SifreHash = SifreHasher.Hashle(d.Sifre),
            Rol = d.Rol,
            Ad = d.Ad,
            Soyad = d.Soyad,
            Eposta = $"{d.KullaniciAdi}@ornekfabrika.com",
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
            }
        }

        DemoIcinDurumlariAyarla(ekipmanlar, arizalar, teknisyenler);

        await using var context = _contextOlustur();
        context.Kullanicilar.AddRange(kullanicilar);
        context.Lokasyonlar.AddRange(lokasyonlar);
        context.Kategoriler.AddRange(kategoriler);
        context.Ekipmanlar.AddRange(ekipmanlar);
        context.BakimPlanlari.AddRange(planlar);
        context.ArizaKayitlari.AddRange(arizalar);
        context.BakimKayitlari.AddRange(bakimlar);
        await context.SaveChangesAsync();
    }

    /// <summary>Bir ekipmanın son 2 yılını gün gün simüle eder.</summary>
    private void Simule(Ekipman e, BakimPlani plan, KategoriSablonu s, DateTime simBaslangic, DateTime bugun,
                        List<Kullanici> teknisyenler, List<Kullanici> bildirenler,
                        List<ArizaKaydi> arizalar, List<BakimKaydi> bakimlar)
    {
        // Gizli özellikler: bakım disiplini (0.3 = çok aksatılıyor, 1 = zamanında) ve ekipmanın "yıpranmışlığı".
        double disiplin = 0.3 + _rnd.NextDouble() * 0.7;
        double yipranma = _rnd.NextDouble() * 0.8;

        var baslangic = e.AlimTarihi > simBaslangic ? e.AlimTarihi : simBaslangic;
        var sonrakiBakim = baslangic.AddDays(_rnd.Next(1, s.PeriyotGun));
        DateTime? sonBakim = null;
        var arizaBitis = DateTime.MinValue;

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
            double olasilik = s.GunlukArizaOrani
                              * (1 + yas / 6)
                              * (1 + Math.Max(0, gecikme) / 30.0)
                              * (1.5 - disiplin)
                              * (1 + yipranma);

            if (_rnd.NextDouble() < olasilik)
            {
                var ariza = ArizaOlustur(e, s, gun, teknisyenler, bildirenler);
                arizalar.Add(ariza);
                arizaBitis = ariza.CozumTarihi!.Value.Date.AddDays(1);
            }
        }

        plan.SonBakimTarihi = sonBakim;
        plan.SonrakiBakimTarihi = sonrakiBakim;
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
            .Take(4)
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
            calisanlar[0].Durum = EkipmanDurumu.Bakimda;
            var enEski = calisanlar.Skip(1).OrderBy(e => e.AlimTarihi).First();
            enEski.Durum = EkipmanDurumu.HizmetDisi;
            enEski.Notlar = "Yenileme yatırımı bekleniyor.";
        }
    }

    private KritiklikSeviyesi KritiklikBelirle(KritiklikSeviyesi tipik)
        => (KritiklikSeviyesi)Math.Clamp((int)tipik + _rnd.Next(-1, 2), 1, 5);

    private Lokasyon LokasyonSec(KategoriSablonu s, List<Lokasyon> lokasyonlar) => s.KodOnEki switch
    {
        "FRK" => lokasyonlar[3],
        "PRS" => lokasyonlar[2],
        "JEN" or "KMP" => _rnd.NextDouble() < 0.7 ? lokasyonlar[4] : lokasyonlar[_rnd.Next(2)],
        "HVC" => _rnd.NextDouble() < 0.5 ? lokasyonlar[5] : lokasyonlar[_rnd.Next(4)],
        _ => lokasyonlar[_rnd.Next(2)],
    };

    private T Sec<T>(IReadOnlyList<T> liste) => liste[_rnd.Next(liste.Count)];

    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;
}
