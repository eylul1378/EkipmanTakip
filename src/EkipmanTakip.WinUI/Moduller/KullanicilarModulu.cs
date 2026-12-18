using System.Collections;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Formlar;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Kullanıcı yönetimi (sadece yönetici): kullanıcı ekleme, düzenleme, rol verme,
/// pasifleştirme ve şifre sıfırlama.
/// </summary>
public class KullanicilarModulu : ListeModulu
{
    private readonly KullaniciServisi _servis = new();
    private readonly ImageComboBoxEdit cmbRol = new() { Name = "cmbRolFiltre" };

    public KullanicilarModulu()
    {
        btnEkle.Caption = "Yeni Kullanıcı";
        // Kullanıcılar silinmez, pasifleştirilir: giriş yapamaz ama geçmiş kayıtlarında adı kalır.
        btnSil.Caption = "Pasifleştir";
        btnSil.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kilit);

        EnumYardimcisi.Doldur<KullaniciRolu>(cmbRol.Properties.Items);
        FiltreEkle(cmbRol, "Tüm roller", 170);

        var grpSifre = GrupEkle("Şifre");
        DugmeEkle(grpSifre, "Şifre Sıfırla", Ikonlar.Kilit, SifreSifirlaAsync);
    }

    public override string Baslik => "Kullanıcılar";

    protected override Yetki DuzenlemeYetkisi => Yetki.KullaniciYonetimi;

    protected override async Task<IList> VerileriGetirAsync()
    {
        var liste = await _servis.TumunuGetirAsync();
        return cmbRol.EditValue is KullaniciRolu rol ? liste.Where(k => k.Rol == rol).ToList() : liste;
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Kullanici.AdSoyad), "Ad Soyad");
        SutunEkle(nameof(Kullanici.KullaniciAdi), "Kullanıcı Adı");
        SutunEkle(nameof(Kullanici.Rol), "Rol");
        SutunEkle(nameof(Kullanici.Eposta), "E-posta");
        SutunEkle(nameof(Kullanici.Telefon), "Telefon");
        TarihSutunuEkle(nameof(Kullanici.SonGirisTarihi), "Son Giriş").DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
    }

    /// <summary>Oturumu açık olan kullanıcının satırı kalın yazılır.</summary>
    protected override void SatirStili(object satir, RowStyleEventArgs e)
    {
        if (satir is Kullanici k && k.Id == Oturum.Ornek.Kullanici?.Id)
            e.Appearance.FontStyleDelta = FontStyle.Bold;
    }

    /// <summary>Kendi hesabı seçiliyken Pasifleştir düğmesi kapalı olur.</summary>
    protected override void SecimDegisti()
        => btnSil.Enabled = SeciliKayit is { } k && k.Id != Oturum.Ornek.Kullanici?.Id;

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new KullaniciFormu(null);

        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");
        return new KullaniciFormu(kayit);
    }

    protected override string SilmeSorusu(BaseEntity kayit)
        => $"\"{kayit}\" pasifleştirilsin mi?\nPasif kullanıcı giriş yapamaz; geçmiş kayıtlarında adı görünmeye devam eder.";

    protected override Task SilAsync(BaseEntity secili) => _servis.SilAsync(secili.Id);

    private Task<bool> SifreSifirlaAsync(BaseEntity secili)
    {
        using var form = new SifreFormu((Kullanici)secili, sifirlama: true);
        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return Task.FromResult(false);

        XtraMessageBox.Show(FindForm(), "Şifre sıfırlandı. Yeni şifreyi kullanıcıya iletebilirsiniz.", "Şifre Sıfırla",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        return Task.FromResult(true);
    }
}
