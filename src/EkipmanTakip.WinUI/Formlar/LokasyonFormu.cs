using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>Lokasyon ekleme / düzenleme penceresi.</summary>
public class LokasyonFormu : KayitFormu
{
    private readonly LokasyonServisi _servis = new();
    private readonly Lokasyon _kayit;

    private readonly TextEdit txtBina = new() { Name = "txtBina" };
    private readonly TextEdit txtKat = new() { Name = "txtKat" };
    private readonly TextEdit txtAd = new() { Name = "txtAd" };
    private readonly MemoEdit memoAciklama = new() { Name = "memoAciklama" };

    /// <param name="kayit">Düzenlenecek lokasyon; yeni kayıt için null.</param>
    public LokasyonFormu(Lokasyon? kayit)
    {
        _kayit = kayit ?? new Lokasyon();
        Text = kayit == null ? "Yeni Lokasyon" : "Lokasyon Düzenle";

        txtBina.Properties.MaxLength = 100;
        txtKat.Properties.MaxLength = 50;
        txtAd.Properties.MaxLength = 100;
        txtAd.Properties.NullValuePrompt = "Ör. Üretim Hattı 1";
        memoAciklama.Properties.MaxLength = 500;

        AlanEkle("Bina", txtBina);
        AlanEkle("Kat", txtKat);
        AlanEkle("Lokasyon adı *", txtAd);
        AlanEkle("Açıklama", memoAciklama, 90);

        txtBina.Text = _kayit.Bina;
        txtKat.Text = _kayit.Kat;
        txtAd.Text = _kayit.Ad;
        memoAciklama.Text = _kayit.Aciklama;
    }

    protected override async Task KaydetAsync()
    {
        _kayit.Bina = BosIseNull(txtBina.Text);
        _kayit.Kat = BosIseNull(txtKat.Text);
        _kayit.Ad = txtAd.Text;
        _kayit.Aciklama = BosIseNull(memoAciklama.Text);

        if (_kayit.Id == 0)
            await _servis.EkleAsync(_kayit);
        else
            await _servis.GuncelleAsync(_kayit);

        KaydedilenId = _kayit.Id;
    }
}
