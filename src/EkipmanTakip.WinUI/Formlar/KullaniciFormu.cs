using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Kullanıcı ekleme / düzenleme penceresi. Yeni kullanıcıda şifre de girilir;
/// mevcut kullanıcının şifresi buradan değil, "Şifre Sıfırla" ile değiştirilir.
/// </summary>
public class KullaniciFormu : KayitFormu
{
    private readonly KullaniciServisi _servis = new();
    private readonly Kullanici _kayit;
    private readonly bool _yeni;

    private readonly TextEdit txtAd = new() { Name = "txtAd" };
    private readonly TextEdit txtSoyad = new() { Name = "txtSoyad" };
    private readonly TextEdit txtKullaniciAdi = new() { Name = "txtKullaniciAdi" };
    private readonly ImageComboBoxEdit cmbRol = new() { Name = "cmbRol" };
    private readonly MemoEdit memoYetkiler = new() { Name = "memoYetkiler", TabStop = false };
    private readonly TextEdit txtEposta = new() { Name = "txtEposta" };
    private readonly TextEdit txtTelefon = new() { Name = "txtTelefon" };
    private readonly TextEdit txtSifre = new() { Name = "txtSifre" };
    private readonly TextEdit txtSifreTekrar = new() { Name = "txtSifreTekrar" };

    /// <param name="kayit">Düzenlenecek kullanıcı; yeni kayıt için null.</param>
    public KullaniciFormu(Kullanici? kayit)
    {
        _yeni = kayit == null;
        _kayit = kayit ?? new Kullanici { Rol = KullaniciRolu.Operator };
        Text = _yeni ? "Yeni Kullanıcı" : "Kullanıcı Düzenle";
        ClientSize = new Size(520, ClientSize.Height);

        txtAd.Properties.MaxLength = 50;
        txtSoyad.Properties.MaxLength = 50;
        txtKullaniciAdi.Properties.MaxLength = 50;
        txtKullaniciAdi.Properties.NullValuePrompt = "Ör. teknisyen4 (küçük harfe çevrilir)";
        EnumYardimcisi.Doldur<KullaniciRolu>(cmbRol.Properties.Items);
        cmbRol.EditValueChanged += (_, _) => YetkileriGoster();
        memoYetkiler.Properties.ReadOnly = true;
        memoYetkiler.Properties.ScrollBars = ScrollBars.None;
        txtEposta.Properties.MaxLength = 100;
        txtTelefon.Properties.MaxLength = 20;
        txtTelefon.Properties.NullValuePrompt = "Ör. 0532 000 00 00";
        foreach (var sifre in new[] { txtSifre, txtSifreTekrar })
        {
            sifre.Properties.UseSystemPasswordChar = true;
            sifre.Properties.MaxLength = 100;
        }
        txtSifre.Properties.NullValuePrompt = "En az 6 karakter, harf ve rakam";

        AlanEkle("Ad *", txtAd);
        AlanEkle("Soyad *", txtSoyad);
        AlanEkle("Kullanıcı adı *", txtKullaniciAdi);
        AlanEkle("Rol *", cmbRol);
        AlanEkle("Yetkileri", memoYetkiler, 112);
        AlanEkle("E-posta", txtEposta);
        AlanEkle("Telefon", txtTelefon);
        if (_yeni)
        {
            AlanEkle("Şifre *", txtSifre);
            AlanEkle("Şifre (tekrar) *", txtSifreTekrar);
        }

        txtAd.Text = _kayit.Ad;
        txtSoyad.Text = _kayit.Soyad;
        txtKullaniciAdi.Text = _kayit.KullaniciAdi;
        cmbRol.EditValue = _kayit.Rol;
        txtEposta.Text = _kayit.Eposta;
        txtTelefon.Text = _kayit.Telefon;

        // Yönetici kendi rolünü değiştiremez (oturum açıkken yetkisini kaybetmesin).
        if (!_yeni && Oturum.Ornek.Kullanici?.Id == _kayit.Id)
        {
            cmbRol.Properties.ReadOnly = true;
            cmbRol.ToolTip = "Kendi rolünüzü değiştiremezsiniz.";
        }
        YetkileriGoster();
    }

    /// <summary>Seçili rolün erişebildiği ekran ve işlemleri listeler.</summary>
    private void YetkileriGoster()
    {
        if (cmbRol.EditValue is not KullaniciRolu rol)
        {
            memoYetkiler.Text = string.Empty;
            return;
        }
        var yetkiler = Oturum.RolYetkileri(rol);
        memoYetkiler.Text = yetkiler.Count == Enum.GetValues<Yetki>().Length
            ? "Tüm ekranlar ve işlemler (kullanıcı yönetimi dahil)."
            : string.Join(", ", yetkiler.OrderBy(y => y).Select(y => y.GorunenAd())) + ".";
    }

    protected override async Task KaydetAsync()
    {
        if (cmbRol.EditValue is not KullaniciRolu rol)
            throw new DogrulamaHatasi("Rol seçilmelidir.");
        if (_yeni && txtSifre.Text != txtSifreTekrar.Text)
            throw new DogrulamaHatasi("Şifreler birbiriyle aynı değil.");

        _kayit.Ad = txtAd.Text;
        _kayit.Soyad = txtSoyad.Text;
        _kayit.KullaniciAdi = txtKullaniciAdi.Text;
        _kayit.Rol = rol;
        _kayit.Eposta = BosIseNull(txtEposta.Text);
        _kayit.Telefon = BosIseNull(txtTelefon.Text);

        if (_yeni)
            await _servis.KayitEtAsync(_kayit, txtSifre.Text);
        else
            await _servis.GuncelleAsync(_kayit);

        KaydedilenId = _kayit.Id;
    }
}
