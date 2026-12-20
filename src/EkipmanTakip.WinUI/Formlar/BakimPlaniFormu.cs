using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Bakım planı ekleme / düzenleme penceresi.
/// Son bakım tarihi girilirse sonraki bakım tarihi "son bakım + periyot" olarak otomatik hesaplanır.
/// Yeni planda ekipman seçilince periyot ve plan adı ekipmanın kategorisinden önerilir.
/// </summary>
public class BakimPlaniFormu : KayitFormu
{
    private readonly BakimPlaniServisi _servis = new();
    private readonly EkipmanServisi _ekipmanServisi = new();
    private readonly BakimPlani _kayit;
    private List<Ekipman> _ekipmanlar = new();

    private readonly SearchLookUpEdit cmbEkipman = new() { Name = "cmbEkipman" };
    private readonly TextEdit txtAd = new() { Name = "txtAd" };
    private readonly ImageComboBoxEdit cmbTur = new() { Name = "cmbTur" };
    private readonly SpinEdit spnPeriyot = new() { Name = "spnPeriyot" };
    private readonly DateEdit dtSonBakim = new() { Name = "dtSonBakim" };
    private readonly DateEdit dtSonraki = new() { Name = "dtSonraki" };
    private readonly MemoEdit memoTalimatlar = new() { Name = "memoTalimatlar" };

    /// <param name="kayit">Düzenlenecek plan; yeni plan için null.</param>
    public BakimPlaniFormu(BakimPlani? kayit)
    {
        _kayit = kayit ?? new BakimPlani { SonrakiBakimTarihi = DateTime.Today };
        Text = kayit == null ? "Yeni Bakım Planı" : $"Bakım Planı Düzenle - {kayit.Ad}";
        ClientSize = new Size(580, ClientSize.Height);

        EkipmanSecici.Hazirla(cmbEkipman);
        txtAd.Properties.MaxLength = 150;
        txtAd.Properties.NullValuePrompt = "Ör. Aylık yağlama bakımı";
        EnumYardimcisi.Doldur<BakimTuru>(cmbTur.Properties.Items);
        spnPeriyot.Properties.IsFloatValue = false;
        spnPeriyot.Properties.MinValue = 1;
        spnPeriyot.Properties.MaxValue = 3650;
        spnPeriyot.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnPeriyot.Properties.DisplayFormat.FormatString = "0 'gün'";
        dtSonBakim.Properties.NullText = "Henüz yapılmadı";
        dtSonBakim.Properties.MaxValue = DateTime.Today;
        dtSonraki.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        memoTalimatlar.Properties.MaxLength = 1000;
        memoTalimatlar.Properties.NullValuePrompt = "Bakımda yapılacak işlemler (ör. yağ değişimi; filtre temizliği)";

        AlanEkle("Ekipman *", cmbEkipman);
        AlanEkle("Plan adı *", txtAd);
        AlanEkle("Bakım türü *", cmbTur);
        AlanEkle("Periyot *", spnPeriyot);
        AlanEkle("Son bakım tarihi", dtSonBakim);
        AlanEkle("Sonraki bakım tarihi *", dtSonraki);
        AlanEkle("Yapılacak işlemler", memoTalimatlar, 90);

        cmbEkipman.EditValueChanged += (_, _) => KategoridenOner();
        dtSonBakim.EditValueChanged += (_, _) => SonrakiyiHesapla();
        spnPeriyot.EditValueChanged += (_, _) => SonrakiyiHesapla();
    }

    protected override async Task HazirlaAsync()
    {
        _ekipmanlar = await _ekipmanServisi.DetayliListeleAsync();
        cmbEkipman.Properties.DataSource = _ekipmanlar;

        cmbEkipman.EditValue = _kayit.EkipmanId > 0 ? _kayit.EkipmanId : null;
        cmbEkipman.Properties.ReadOnly = _kayit.Id > 0;
        txtAd.Text = _kayit.Ad;
        cmbTur.EditValue = _kayit.BakimTuru;
        spnPeriyot.Value = _kayit.PeriyotGun;
        dtSonBakim.EditValue = _kayit.SonBakimTarihi;
        dtSonraki.DateTime = _kayit.SonrakiBakimTarihi;
        memoTalimatlar.Text = _kayit.Talimatlar;
        SonrakiyiHesapla();
    }

    /// <summary>Yeni planda seçilen ekipmanın kategorisine göre periyot ve plan adı önerilir.</summary>
    private void KategoridenOner()
    {
        if (_kayit.Id > 0 || cmbEkipman.EditValue is not int id)
            return;
        var kategori = _ekipmanlar.FirstOrDefault(e => e.Id == id)?.Kategori;
        if (kategori == null)
            return;

        spnPeriyot.Value = kategori.VarsayilanBakimPeriyoduGun;
        if (string.IsNullOrWhiteSpace(txtAd.Text))
            txtAd.Text = $"{kategori.Ad} periyodik bakımı";
    }

    /// <summary>Son bakım tarihi varsa sonraki tarih hesaplanır ve elle değiştirilemez.</summary>
    private void SonrakiyiHesapla()
    {
        bool hesaplanir = dtSonBakim.EditValue is DateTime;
        dtSonraki.Properties.ReadOnly = hesaplanir;
        if (hesaplanir)
            dtSonraki.DateTime = BakimPlaniServisi.SonrakiTarihiHesapla(dtSonBakim.DateTime, (int)spnPeriyot.Value);
    }

    protected override async Task KaydetAsync()
    {
        _kayit.EkipmanId = cmbEkipman.EditValue as int? ?? 0;
        _kayit.Ad = txtAd.Text;
        _kayit.BakimTuru = SeciliDeger<BakimTuru>(cmbTur, "Bakım türü");
        _kayit.PeriyotGun = (int)spnPeriyot.Value;
        _kayit.SonBakimTarihi = (dtSonBakim.EditValue as DateTime?)?.Date;
        _kayit.SonrakiBakimTarihi = dtSonraki.DateTime.Date;
        _kayit.Talimatlar = BosIseNull(memoTalimatlar.Text);

        if (_kayit.Id == 0)
            await _servis.EkleAsync(_kayit);
        else
            await _servis.GuncelleAsync(_kayit);

        KaydedilenId = _kayit.Id;
    }
}
