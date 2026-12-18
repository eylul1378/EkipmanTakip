using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Şifre penceresi. İki şekilde açılır:
/// kullanıcı kendi şifresini değiştirir (mevcut şifre sorulur) veya
/// yönetici bir kullanıcının şifresini sıfırlar (mevcut şifre sorulmaz).
/// </summary>
public class SifreFormu : KayitFormu
{
    private readonly KullaniciServisi _servis = new();
    private readonly Kullanici _kullanici;
    private readonly bool _sifirlama;

    private readonly TextEdit txtKullanici = new() { Name = "txtKullanici", TabStop = false };
    private readonly TextEdit txtEskiSifre = new() { Name = "txtEskiSifre" };
    private readonly TextEdit txtYeniSifre = new() { Name = "txtYeniSifre" };
    private readonly TextEdit txtYeniSifreTekrar = new() { Name = "txtYeniSifreTekrar" };

    /// <param name="kullanici">Şifresi değişecek kullanıcı.</param>
    /// <param name="sifirlama">true: yönetici sıfırlıyor; false: kullanıcı kendi şifresini değiştiriyor.</param>
    public SifreFormu(Kullanici kullanici, bool sifirlama)
    {
        _kullanici = kullanici;
        _sifirlama = sifirlama;
        Text = sifirlama ? "Şifre Sıfırla" : "Şifremi Değiştir";

        txtKullanici.Properties.ReadOnly = true;
        txtKullanici.Text = $"{kullanici.AdSoyad} ({kullanici.KullaniciAdi})";
        foreach (var sifre in new[] { txtEskiSifre, txtYeniSifre, txtYeniSifreTekrar })
        {
            sifre.Properties.UseSystemPasswordChar = true;
            sifre.Properties.MaxLength = 100;
        }
        txtYeniSifre.Properties.NullValuePrompt = "En az 6 karakter, harf ve rakam";

        AlanEkle("Kullanıcı", txtKullanici);
        if (!sifirlama)
            AlanEkle("Mevcut şifre *", txtEskiSifre);
        AlanEkle("Yeni şifre *", txtYeniSifre);
        AlanEkle("Yeni şifre (tekrar) *", txtYeniSifreTekrar);
    }

    protected override async Task KaydetAsync()
    {
        if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            throw new DogrulamaHatasi("Yeni şifreler birbiriyle aynı değil.");

        if (_sifirlama)
            await _servis.SifreSifirlaAsync(_kullanici.Id, txtYeniSifre.Text);
        else
            await _servis.SifreDegistirAsync(_kullanici.Id, txtEskiSifre.Text, txtYeniSifre.Text);

        KaydedilenId = _kullanici.Id;
    }
}
