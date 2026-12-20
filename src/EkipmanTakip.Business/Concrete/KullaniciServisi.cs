using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Concrete;

/// <summary>Kullanıcı kaydı, girişi ve şifre işlemleri.</summary>
public class KullaniciServisi : ServisBase<Kullanici>
{
    public KullaniciServisi(Func<EkipmanTakipContext>? contextOlustur = null)
        : base(new KullaniciDogrulayici(), contextOlustur)
    {
    }

    public override async Task<List<Kullanici>> TumunuGetirAsync()
        => (await Repo.ListeleAsync()).OrderBy(k => k.Ad).ThenBy(k => k.Soyad).ToList();

    public async Task<List<Kullanici>> TeknisyenleriGetirAsync()
        => (await Repo.ListeleAsync(k => k.Rol == KullaniciRolu.Teknisyen || k.Rol == KullaniciRolu.Yonetici))
           .OrderBy(k => k.Ad).ToList();

    /// <summary>Yeni kullanıcıyı şifresini hash'leyerek kaydeder.</summary>
    public async Task<Kullanici> KayitEtAsync(Kullanici kullanici, string sifre)
    {
        SifreKurallariniUygula(sifre);
        kullanici.SifreHash = SifreHasher.Hashle(sifre);
        return await EkleAsync(kullanici);
    }

    /// <summary>Kullanıcı adı ve şifre doğruysa kullanıcıyı döner, değilse null.</summary>
    public async Task<Kullanici?> GirisYapAsync(string kullaniciAdi, string sifre)
    {
        var ad = KullaniciAdiniDuzenle(kullaniciAdi);
        var kullanici = await Repo.GetirAsync(k => k.KullaniciAdi == ad && k.AktifMi);

        // Kullanıcı yoksa veya şifre yanlışsa aynı cevap verilir (hangisinin yanlış olduğu söylenmez).
        if (kullanici == null || !SifreHasher.Dogrula(sifre, kullanici.SifreHash))
            return null;

        kullanici.SonGirisTarihi = DateTime.Now;
        await Repo.GuncelleAsync(kullanici);
        return kullanici;
    }

    public async Task SifreDegistirAsync(int kullaniciId, string eskiSifre, string yeniSifre)
    {
        var kullanici = await Repo.IdIleGetirAsync(kullaniciId)
                        ?? throw new DogrulamaHatasi("Kullanıcı bulunamadı.");
        if (!SifreHasher.Dogrula(eskiSifre, kullanici.SifreHash))
            throw new DogrulamaHatasi("Mevcut şifre yanlış.");

        SifreKurallariniUygula(yeniSifre);
        kullanici.SifreHash = SifreHasher.Hashle(yeniSifre);
        await Repo.GuncelleAsync(kullanici);
    }

    /// <summary>Yöneticinin bir kullanıcının şifresini sıfırlaması.</summary>
    public async Task SifreSifirlaAsync(int kullaniciId, string yeniSifre)
    {
        var kullanici = await Repo.IdIleGetirAsync(kullaniciId)
                        ?? throw new DogrulamaHatasi("Kullanıcı bulunamadı.");
        SifreKurallariniUygula(yeniSifre);
        kullanici.SifreHash = SifreHasher.Hashle(yeniSifre);
        await Repo.GuncelleAsync(kullanici);
    }

    protected override void Duzenle(Kullanici k)
    {
        k.KullaniciAdi = KullaniciAdiniDuzenle(k.KullaniciAdi);
        k.Ad = k.Ad?.Trim() ?? string.Empty;
        k.Soyad = k.Soyad?.Trim() ?? string.Empty;
        k.Eposta = string.IsNullOrWhiteSpace(k.Eposta) ? null : k.Eposta.Trim();
    }

    protected override async Task EklemeKontrolleriAsync(Kullanici k)
    {
        if (string.IsNullOrEmpty(k.SifreHash))
            throw new DogrulamaHatasi("Yeni kullanıcı şifre ile birlikte kaydedilmelidir.");
        if (await Repo.VarMiAsync(x => x.KullaniciAdi == k.KullaniciAdi && x.AktifMi))
            throw new DogrulamaHatasi($"'{k.KullaniciAdi}' kullanıcı adı alınmış.");
        if (await Repo.VarMiAsync(x => x.KullaniciAdi == k.KullaniciAdi))
            throw new DogrulamaHatasi($"'{k.KullaniciAdi}' kullanıcı adı pasifleştirilmiş bir kullanıcıya ait. Başka bir kullanıcı adı seçin.");
    }

    protected override async Task GuncellemeKontrolleriAsync(Kullanici k)
    {
        if (await Repo.VarMiAsync(x => x.Id != k.Id && x.KullaniciAdi == k.KullaniciAdi))
            throw new DogrulamaHatasi($"'{k.KullaniciAdi}' kullanıcı adı başka bir kullanıcıda.");

        // Şifre hash'i bu metotla değiştirilemez; veritabanındaki değer korunur.
        var mevcut = await Repo.IdIleGetirAsync(k.Id)
                     ?? throw new DogrulamaHatasi("Kullanıcı bulunamadı.");
        k.SifreHash = mevcut.SifreHash;

        if (mevcut.Rol == KullaniciRolu.Yonetici && k.Rol != KullaniciRolu.Yonetici)
        {
            // Yönetici kendi rolünü düşürürse oturumu açıkken yönetim ekranlarına erişimi kalmazdı.
            if (Oturum.Ornek.Kullanici?.Id == k.Id)
                throw new DogrulamaHatasi("Kendi rolünüzü değiştiremezsiniz.");
            await SonYoneticiKontrolu(k.Id);
        }
    }

    protected override Task SilmeKontrolleriAsync(Kullanici k)
    {
        if (Oturum.Ornek.Kullanici?.Id == k.Id)
            throw new DogrulamaHatasi("Kendi hesabınızı pasifleştiremezsiniz.");
        return k.Rol == KullaniciRolu.Yonetici ? SonYoneticiKontrolu(k.Id) : Task.CompletedTask;
    }

    /// <summary>Sistemde en az bir aktif yönetici kalmalıdır.</summary>
    private async Task SonYoneticiKontrolu(int haricId)
    {
        int digerYonetici = await Repo.SayAsync(x => x.Rol == KullaniciRolu.Yonetici && x.Id != haricId);
        if (digerYonetici == 0)
            throw new DogrulamaHatasi("Sistemdeki son yönetici silinemez veya rolü değiştirilemez.");
    }

    private static void SifreKurallariniUygula(string sifre)
    {
        var hatalar = KullaniciDogrulayici.SifreKurallariniKontrolEt(sifre);
        if (hatalar.Count > 0)
            throw new DogrulamaHatasi(hatalar);
    }

    private static string KullaniciAdiniDuzenle(string? ad)
        => (ad ?? string.Empty).Trim().ToLowerInvariant();
}
