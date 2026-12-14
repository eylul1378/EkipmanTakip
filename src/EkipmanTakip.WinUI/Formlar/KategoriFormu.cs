using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>Kategori ekleme / düzenleme penceresi.</summary>
public class KategoriFormu : KayitFormu
{
    private readonly KategoriServisi _servis = new();
    private readonly Kategori _kayit;

    private readonly TextEdit txtAd = new() { Name = "txtAd" };
    private readonly SpinEdit spnPeriyot = new() { Name = "spnPeriyot" };
    private readonly MemoEdit memoAciklama = new() { Name = "memoAciklama" };

    /// <param name="kayit">Düzenlenecek kategori; yeni kayıt için null.</param>
    public KategoriFormu(Kategori? kayit)
    {
        _kayit = kayit ?? new Kategori();
        Text = kayit == null ? "Yeni Kategori" : "Kategori Düzenle";

        txtAd.Properties.MaxLength = 100;
        spnPeriyot.Properties.IsFloatValue = false;
        spnPeriyot.Properties.MinValue = 1;
        spnPeriyot.Properties.MaxValue = 3650;
        memoAciklama.Properties.MaxLength = 500;

        AlanEkle("Kategori adı *", txtAd);
        AlanEkle("Bakım periyodu (gün) *", spnPeriyot);
        AlanEkle("Açıklama", memoAciklama, 90);

        txtAd.Text = _kayit.Ad;
        spnPeriyot.Value = _kayit.VarsayilanBakimPeriyoduGun;
        memoAciklama.Text = _kayit.Aciklama;
    }

    protected override async Task KaydetAsync()
    {
        _kayit.Ad = txtAd.Text;
        _kayit.VarsayilanBakimPeriyoduGun = (int)spnPeriyot.Value;
        _kayit.Aciklama = BosIseNull(memoAciklama.Text);

        if (_kayit.Id == 0)
            await _servis.EkleAsync(_kayit);
        else
            await _servis.GuncelleAsync(_kayit);

        KaydedilenId = _kayit.Id;
    }
}
