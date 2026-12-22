using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Business.VeriTohumlama;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Tests;

/// <summary>Servislerin gerçek bir PostgreSQL test veritabanında doğru çalıştığını kontrol eder.</summary>
[Collection("Veritabani")]
public class ServisTestleri
{
    private readonly TestVeritabani _db;

    public ServisTestleri(TestVeritabani db) => _db = db;

    [Fact]
    public void OrnekVeriler_Yuklendi()
    {
        Assert.Equal(OrnekVeriOlusturucu.DemoKullanicilar.Length, _db.KullaniciSayisi);
        Assert.Equal(9, _db.KategoriSayisi);
        Assert.True(_db.EkipmanSayisi >= 150, $"Ekipman sayısı: {_db.EkipmanSayisi}");
        Assert.True(_db.ArizaSayisi > 1000, $"Arıza sayısı: {_db.ArizaSayisi}");
        Assert.True(_db.BakimSayisi > 1000, $"Bakım sayısı: {_db.BakimSayisi}");
        Assert.Equal(OrnekVeriOlusturucu.AcikArizaSayisi, _db.AcikArizaSayisi);
    }

    [Fact]
    public async Task Giris_DogruVeYanlisSifre()
    {
        var servis = new KullaniciServisi(_db.ContextOlustur);
        var kullanici = await servis.GirisYapAsync(" YONETICI ", "Yonetici123");
        Assert.NotNull(kullanici);
        Assert.Equal(KullaniciRolu.Yonetici, kullanici!.Rol);
        Assert.Null(await servis.GirisYapAsync("yonetici", "yanlis123"));
        Assert.Null(await servis.GirisYapAsync("olmayan", "Yonetici123"));
    }

    [Fact]
    public async Task ArizaAkisi_EkipmanDurumunuGunceller()
    {
        var ekipmanServisi = new EkipmanServisi(_db.ContextOlustur);
        var arizaServisi = new ArizaServisi(_db.ContextOlustur);
        var kullanicilar = await new KullaniciServisi(_db.ContextOlustur).TumunuGetirAsync();
        var kategori = (await new KategoriServisi(_db.ContextOlustur).TumunuGetirAsync()).First();
        var lokasyon = (await new LokasyonServisi(_db.ContextOlustur).TumunuGetirAsync()).First();

        var ekipman = await ekipmanServisi.EkleAsync(new Ekipman
        {
            Kod = " test-ariza-1 ", Ad = "Test Ekipmanı", KategoriId = kategori.Id, LokasyonId = lokasyon.Id,
            AlimTarihi = DateTime.Today.AddYears(-2),
        });
        Assert.Equal("TEST-ARIZA-1", ekipman.Kod);

        var ariza = await arizaServisi.EkleAsync(new ArizaKaydi
        {
            EkipmanId = ekipman.Id, BildirenKullaniciId = kullanicilar.First(k => k.Rol == KullaniciRolu.Operator).Id,
            Baslik = "Test arızası", ArizaTarihi = DateTime.Now.AddHours(-2),
        });
        Assert.Equal(EkipmanDurumu.Arizali, (await ekipmanServisi.GetirAsync(ekipman.Id))!.Durum);

        // Operatör arızaya atanamaz.
        var operatorId = kullanicilar.First(k => k.Rol == KullaniciRolu.Operator).Id;
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => arizaServisi.TeknisyenAtaAsync(ariza.Id, operatorId));

        await arizaServisi.TeknisyenAtaAsync(ariza.Id, kullanicilar.First(k => k.Rol == KullaniciRolu.Teknisyen).Id);
        await arizaServisi.CozAsync(ariza.Id, "Parça değiştirildi", 1.5, 750);

        Assert.Equal(EkipmanDurumu.Calisiyor, (await ekipmanServisi.GetirAsync(ekipman.Id))!.Durum);
        var kapali = await arizaServisi.GetirAsync(ariza.Id);
        Assert.Equal(ArizaDurumu.Cozuldu, kapali!.Durum);
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => arizaServisi.CozAsync(ariza.Id, "tekrar", 0, 0));

        // Açık arızası olmayan ekipman silinebilir (pasife alınır).
        await ekipmanServisi.SilAsync(ekipman.Id);
        Assert.DoesNotContain(await ekipmanServisi.TumunuGetirAsync(), e => e.Id == ekipman.Id);
    }

    [Fact]
    public async Task ArizaPanosu_KartTasimaDurumuDegistirir()
    {
        var ekipmanServisi = new EkipmanServisi(_db.ContextOlustur);
        var arizaServisi = new ArizaServisi(_db.ContextOlustur);
        var kullanicilar = await new KullaniciServisi(_db.ContextOlustur).TumunuGetirAsync();
        var ekipman = await ekipmanServisi.EkleAsync(new Ekipman
        {
            Kod = "TEST-PANO-1", Ad = "Pano Ekipmanı", AlimTarihi = DateTime.Today.AddYears(-1),
            KategoriId = (await new KategoriServisi(_db.ContextOlustur).TumunuGetirAsync()).First().Id,
            LokasyonId = (await new LokasyonServisi(_db.ContextOlustur).TumunuGetirAsync()).First().Id,
        });
        var ariza = await arizaServisi.EkleAsync(new ArizaKaydi
        {
            EkipmanId = ekipman.Id, BildirenKullaniciId = kullanicilar.First().Id,
            Baslik = "Pano arızası", ArizaTarihi = DateTime.Now.AddHours(-1), Oncelik = OncelikSeviyesi.Acil,
        });

        // Teknisyeni olmayan arıza "Müdahale ediliyor" sütununa taşınamaz.
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => arizaServisi.MudahaleyeAlAsync(ariza.Id));

        await arizaServisi.TeknisyenAtaAsync(ariza.Id, kullanicilar.First(k => k.Rol == KullaniciRolu.Teknisyen).Id);
        await arizaServisi.ParcaBekleniyorAsync(ariza.Id);
        await arizaServisi.MudahaleyeAlAsync(ariza.Id);
        Assert.Equal(ArizaDurumu.MudahaleEdiliyor, (await arizaServisi.GetirAsync(ariza.Id))!.Durum);

        // "Açık" sütununa dönen arızanın teknisyeni kaldırılır.
        await arizaServisi.AcigaAlAsync(ariza.Id);
        var acik = (await arizaServisi.GetirAsync(ariza.Id))!;
        Assert.Equal(ArizaDurumu.Acik, acik.Durum);
        Assert.Null(acik.AtananTeknisyenId);

        await arizaServisi.CozAsync(ariza.Id, "Çözüldü", 0.5, 100);
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => arizaServisi.AcigaAlAsync(ariza.Id));

        // Yeni çözülen arıza panoda görünür; öncelik filtresi uygulanır; eski çözülenler ve iptaller gelmez.
        var pano = await arizaServisi.PanoKayitlariAsync();
        Assert.Contains(pano, a => a.Id == ariza.Id);
        Assert.DoesNotContain(pano, a => a.Durum == ArizaDurumu.Iptal);
        Assert.All(pano.Where(a => a.Durum == ArizaDurumu.Cozuldu), a => Assert.True(a.CozumTarihi >= DateTime.Today.AddDays(-7)));
        Assert.All(await arizaServisi.PanoKayitlariAsync(oncelik: OncelikSeviyesi.Acil), a => Assert.Equal(OncelikSeviyesi.Acil, a.Oncelik));

        await ekipmanServisi.SilAsync(ekipman.Id);
    }

    [Fact]
    public async Task GostergeOzeti_HaritaVeMenuSayilariTutarli()
    {
        var servis = new GostergePaneliServisi(_db.ContextOlustur);
        var ozet = await servis.OzetGetirAsync();
        var (acikAriza, gecikenBakim) = await servis.MenuSayilariAsync();

        // Haritada her ekipman bir kez yer alır; sayılar kartlardaki ve menüdeki sayılarla aynıdır.
        var haritadakiler = ozet.Harita.SelectMany(l => l.Ekipmanlar).ToList();
        Assert.Equal(ozet.ToplamEkipman, haritadakiler.Count);
        Assert.Equal(haritadakiler.Count, haritadakiler.Select(e => e.Id).Distinct().Count());
        Assert.Equal(ozet.CalisanEkipman, haritadakiler.Count(e => e.Durum == EkipmanDurumu.Calisiyor));
        Assert.Equal(ozet.AcikAriza, acikAriza);
        Assert.Equal(ozet.GecikenBakim, gecikenBakim);
        Assert.True(ozet.AtanmamisAriza <= ozet.AcikAriza);
        Assert.Equal(ozet.AcikAriza, (int)ozet.HaftalikAcikArizalar.Last());
    }

    [Fact]
    public async Task GostergeOzeti_IptalEdilenArizaSayilmaz()
    {
        var ekipmanServisi = new EkipmanServisi(_db.ContextOlustur);
        var arizaServisi = new ArizaServisi(_db.ContextOlustur);
        var gosterge = new GostergePaneliServisi(_db.ContextOlustur);
        var ekipman = await ekipmanServisi.EkleAsync(new Ekipman
        {
            Kod = "TEST-IPTAL-1", Ad = "İptal Ekipmanı", AlimTarihi = DateTime.Today.AddYears(-1),
            KategoriId = (await new KategoriServisi(_db.ContextOlustur).TumunuGetirAsync()).First().Id,
            LokasyonId = (await new LokasyonServisi(_db.ContextOlustur).TumunuGetirAsync()).First().Id,
        });
        var once = await gosterge.OzetGetirAsync();

        var ariza = await arizaServisi.EkleAsync(new ArizaKaydi
        {
            EkipmanId = ekipman.Id, BildirenKullaniciId = (await new KullaniciServisi(_db.ContextOlustur).TumunuGetirAsync()).First().Id,
            Baslik = "Yanlış bildirim", ArizaTarihi = DateTime.Now,
        });
        var acikken = await gosterge.OzetGetirAsync();
        Assert.Equal(once.AcikAriza + 1, acikken.AcikAriza);
        Assert.Equal(once.AylikArizalar.Last().Deger + 1, acikken.AylikArizalar.Last().Deger);

        await arizaServisi.IptalEtAsync(ariza.Id, "Yanlış ekipman seçilmiş");
        var sonra = await gosterge.OzetGetirAsync();
        Assert.Equal(once.AcikAriza, sonra.AcikAriza);
        Assert.Equal(once.BuAyArizaSayisi, sonra.BuAyArizaSayisi);
        Assert.Equal(once.AylikArizalar.Select(n => n.Deger), sonra.AylikArizalar.Select(n => n.Deger));
        Assert.Equal(once.KategoriArizalari.Sum(n => n.Deger), sonra.KategoriArizalari.Sum(n => n.Deger));

        await ekipmanServisi.SilAsync(ekipman.Id);
    }

    [Fact]
    public async Task GostergeOzeti_GrafikSonDegerleriKartlarlaAyni()
    {
        var ozet = await new GostergePaneliServisi(_db.ContextOlustur).OzetGetirAsync();

        // Kartlardaki küçük çizgilerin son noktası, kartta yazan güncel sayıdır.
        Assert.Equal(ozet.BuAyMaliyet, (decimal)ozet.AylikMaliyetler.Last());
        Assert.Equal(ozet.RiskDagilimi.Single(n => n.Seviye == RiskSeviyesi.Kritik).Deger, ozet.AylikKritikEkipmanlar.Last());
        if (ozet.EnYuksekTahmin is { } tahmin)
            Assert.InRange(tahmin.Olasilik, 0f, 1f);
    }

    [Fact]
    public async Task BakimFiltreleri_TarihVeTureGoreGetirir()
    {
        var planlar = await new BakimPlaniServisi(_db.ContextOlustur).DetayliListeleAsync(sonrakiEnGec: DateTime.Today.AddDays(-1));
        var kalibrasyonlar = await new BakimKaydiServisi(_db.ContextOlustur).DetayliListeleAsync(tur: BakimTuru.Kalibrasyon);

        Assert.All(planlar, p => Assert.True(p.GeciktiMi));
        Assert.NotEmpty(kalibrasyonlar);
        Assert.All(kalibrasyonlar, b => Assert.Equal(BakimTuru.Kalibrasyon, b.BakimTuru));
        Assert.All(kalibrasyonlar, b => Assert.NotNull(b.Teknisyen));
    }

    [Fact]
    public async Task ArizaFiltreleri_DurumVeOncelikeGoreGetirir()
    {
        var servis = new ArizaServisi(_db.ContextOlustur);

        var aciklar = await servis.DetayliListeleAsync(sadeceAciklar: true);
        var tumu = await servis.DetayliListeleAsync();
        var cozulenler = await servis.DetayliListeleAsync(sadeceAciklar: true, durum: ArizaDurumu.Cozuldu);
        var aciller = await servis.DetayliListeleAsync(oncelik: OncelikSeviyesi.Acil);

        Assert.All(aciklar, a => Assert.False(a.KapaliMi));
        Assert.True(tumu.Count > aciklar.Count);
        // Durum seçilince "sadece açıklar" ayarı yerine seçilen durum geçerli olur.
        Assert.NotEmpty(cozulenler);
        Assert.All(cozulenler, a => Assert.Equal(ArizaDurumu.Cozuldu, a.Durum));
        Assert.All(aciller, a => Assert.Equal(OncelikSeviyesi.Acil, a.Oncelik));
        Assert.All(tumu, a => Assert.NotNull(a.Ekipman));
    }

    [Fact]
    public async Task EkipmanFiltreleri_SadeceUyanlariGetirir()
    {
        var servis = new EkipmanServisi(_db.ContextOlustur);
        var kategori = (await new KategoriServisi(_db.ContextOlustur).TumunuGetirAsync()).First();

        var kategoridekiler = await servis.DetayliListeleAsync(kategoriId: kategori.Id);
        var arizalilar = await servis.DetayliListeleAsync(durum: EkipmanDurumu.Arizali);

        Assert.NotEmpty(kategoridekiler);
        Assert.All(kategoridekiler, e => Assert.Equal(kategori.Id, e.KategoriId));
        Assert.All(kategoridekiler, e => Assert.NotNull(e.Kategori));
        Assert.All(arizalilar, e => Assert.Equal(EkipmanDurumu.Arizali, e.Durum));
    }

    [Fact]
    public async Task EkipmanSayilari_ToplamEkipmanaEsittir()
    {
        int toplam = (await new EkipmanServisi(_db.ContextOlustur).TumunuGetirAsync()).Count;
        var kategoriSayilari = await new KategoriServisi(_db.ContextOlustur).EkipmanSayilariAsync();
        var lokasyonSayilari = await new LokasyonServisi(_db.ContextOlustur).EkipmanSayilariAsync();

        Assert.Equal(toplam, kategoriSayilari.Values.Sum());
        Assert.Equal(toplam, lokasyonSayilari.Values.Sum());
    }

    [Fact]
    public async Task AyniKodlaIkinciEkipman_Eklenemez()
    {
        var servis = new EkipmanServisi(_db.ContextOlustur);
        var mevcut = (await servis.TumunuGetirAsync()).First();
        var kopya = new Ekipman
        {
            Kod = mevcut.Kod.ToLower(), Ad = "Kopya", KategoriId = mevcut.KategoriId, LokasyonId = mevcut.LokasyonId,
        };
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.EkleAsync(kopya));
    }

    [Fact]
    public async Task EkipmanSilinince_BakimPlanlariListedenKalkar()
    {
        var ekipmanServisi = new EkipmanServisi(_db.ContextOlustur);
        var planServisi = new BakimPlaniServisi(_db.ContextOlustur);
        var kategori = (await new KategoriServisi(_db.ContextOlustur).TumunuGetirAsync()).First();
        var lokasyon = (await new LokasyonServisi(_db.ContextOlustur).TumunuGetirAsync()).First();

        var ekipman = await ekipmanServisi.EkleAsync(new Ekipman
        {
            Kod = "TEST-SIL-1", Ad = "Silinecek Ekipman", KategoriId = kategori.Id, LokasyonId = lokasyon.Id,
            AlimTarihi = DateTime.Today.AddYears(-1),
        });
        await planServisi.EkleAsync(new BakimPlani
        {
            EkipmanId = ekipman.Id, Ad = "Test planı", PeriyotGun = 30, SonrakiBakimTarihi = DateTime.Today.AddDays(-3),
        });
        Assert.Single(await planServisi.DetayliListeleAsync(ekipman.Id));

        await ekipmanServisi.SilAsync(ekipman.Id);

        Assert.Empty(await planServisi.DetayliListeleAsync(ekipman.Id));
        Assert.DoesNotContain(await planServisi.GecikenBakimlarAsync(), p => p.EkipmanId == ekipman.Id);
    }

    [Fact]
    public async Task BakimKaydi_PlaninTarihleriniGunceller()
    {
        var planServisi = new BakimPlaniServisi(_db.ContextOlustur);
        var plan = (await planServisi.DetayliListeleAsync()).First();
        var teknisyen = (await new KullaniciServisi(_db.ContextOlustur).TeknisyenleriGetirAsync()).First();

        await new BakimKaydiServisi(_db.ContextOlustur).EkleAsync(new BakimKaydi
        {
            EkipmanId = plan.EkipmanId, BakimPlaniId = plan.Id, TeknisyenId = teknisyen.Id,
            BakimTarihi = DateTime.Now, YapilanIslemler = "Test bakımı",
        });

        var guncel = await planServisi.GetirAsync(plan.Id);
        Assert.Equal(DateTime.Today, guncel!.SonBakimTarihi);
        Assert.Equal(DateTime.Today.AddDays(plan.PeriyotGun), guncel.SonrakiBakimTarihi);
        Assert.False(guncel.GeciktiMi);
    }

    [Fact]
    public async Task EkipmaniOlanKategori_Silinemez()
    {
        var servis = new KategoriServisi(_db.ContextOlustur);
        var kategori = (await servis.TumunuGetirAsync()).First();
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.SilAsync(kategori.Id));
    }

    [Fact]
    public async Task SonYonetici_Silinemez()
    {
        var servis = new KullaniciServisi(_db.ContextOlustur);
        var yonetici = (await servis.TumunuGetirAsync()).Single(k => k.Rol == KullaniciRolu.Yonetici);
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.SilAsync(yonetici.Id));
    }

    [Fact]
    public async Task KayitOlanKullanici_GirisYapabilir_SifreDegistirebilir()
    {
        var servis = new KullaniciServisi(_db.ContextOlustur);
        var yeni = await servis.KayitEtAsync(new Kullanici
        {
            KullaniciAdi = "test.kullanici", Ad = "Test", Soyad = "Kullanıcı", Rol = KullaniciRolu.Operator,
        }, "Ilksifre1");

        Assert.NotNull(await servis.GirisYapAsync("test.kullanici", "Ilksifre1"));
        await servis.SifreDegistirAsync(yeni.Id, "Ilksifre1", "Yenisifre2");
        Assert.Null(await servis.GirisYapAsync("test.kullanici", "Ilksifre1"));
        Assert.NotNull(await servis.GirisYapAsync("test.kullanici", "Yenisifre2"));

        await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.KayitEtAsync(new Kullanici
        {
            KullaniciAdi = "test.kullanici", Ad = "X", Soyad = "Y", Rol = KullaniciRolu.Operator,
        }, "Baskasifre3"));
    }

    [Fact]
    public async Task Yonetici_KendiHesabiniPasiflestiremez_RolunuDegistiremez_BaskasiniPasiflestirebilir()
    {
        var servis = new KullaniciServisi(_db.ContextOlustur);
        var yonetici = (await servis.TumunuGetirAsync()).Single(k => k.Rol == KullaniciRolu.Yonetici);
        var operatorKullanici = await servis.KayitEtAsync(new Kullanici
        {
            KullaniciAdi = "pasif.deneme", Ad = "Pasif", Soyad = "Deneme", Rol = KullaniciRolu.Operator,
        }, "Deneme123");

        Oturum.Ornek.Baslat(yonetici);
        try
        {
            var hata = await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.SilAsync(yonetici.Id));
            Assert.Contains("Kendi hesabınızı", hata.Message);

            var kendisi = (await servis.GetirAsync(yonetici.Id))!;
            kendisi.Rol = KullaniciRolu.Teknisyen;
            hata = await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.GuncelleAsync(kendisi));
            Assert.Contains("Kendi rolünüzü", hata.Message);

            // Pasifleştirilen kullanıcı listeden çıkar ve artık giriş yapamaz.
            await servis.SilAsync(operatorKullanici.Id);
            Assert.DoesNotContain(await servis.TumunuGetirAsync(), k => k.Id == operatorKullanici.Id);
            Assert.Null(await servis.GirisYapAsync("pasif.deneme", "Deneme123"));
        }
        finally
        {
            Oturum.Ornek.Kapat();
        }
    }

    [Fact]
    public async Task SilinenKategori_AyniAdlaEklenince_GeriGelir()
    {
        var servis = new KategoriServisi(_db.ContextOlustur);
        var ilk = await servis.EkleAsync(new Kategori { Ad = "Zz Silinip Geri Gelen", VarsayilanBakimPeriyoduGun = 30 });
        await servis.SilAsync(ilk.Id);
        Assert.DoesNotContain(await servis.TumunuGetirAsync(), k => k.Id == ilk.Id);

        // Aynı ad (büyük/küçük harf farkıyla) tekrar eklenince yeni kayıt açılmaz, silinen kategori yeni bilgilerle geri gelir.
        var tekrar = await servis.EkleAsync(new Kategori { Ad = "zz silinip geri gelen", VarsayilanBakimPeriyoduGun = 45 });
        Assert.Equal(ilk.Id, tekrar.Id);
        var kayit = (await servis.GetirAsync(ilk.Id))!;
        Assert.True(kayit.AktifMi);
        Assert.Equal(45, kayit.VarsayilanBakimPeriyoduGun);

        // Kategori görünürken aynı adla ikinci kez eklenemez.
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.EkleAsync(new Kategori { Ad = "Zz Silinip Geri Gelen", VarsayilanBakimPeriyoduGun = 30 }));
    }

    [Fact]
    public async Task SilinenEkipmaninKodu_YeniEkipmanaVerilemez_AnlasilirMesajla()
    {
        var servis = new EkipmanServisi(_db.ContextOlustur);
        var kategori = (await new KategoriServisi(_db.ContextOlustur).TumunuGetirAsync()).First();
        var lokasyon = (await new LokasyonServisi(_db.ContextOlustur).TumunuGetirAsync()).First();
        Ekipman Yeni() => new()
        {
            Kod = "TEST-KOD-SIL", Ad = "Kodu Silinecek", KategoriId = kategori.Id, LokasyonId = lokasyon.Id,
            Kritiklik = KritiklikSeviyesi.Orta, AlimTarihi = DateTime.Today.AddYears(-1),
        };
        var ekipman = await servis.EkleAsync(Yeni());
        await servis.SilAsync(ekipman.Id);

        var hata = await Assert.ThrowsAsync<DogrulamaHatasi>(() => servis.EkleAsync(Yeni()));
        Assert.Contains("silinmiş", hata.Message);
    }
}
