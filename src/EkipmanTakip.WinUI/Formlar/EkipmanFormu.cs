using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>Ekipman ekleme / düzenleme penceresi.</summary>
public class EkipmanFormu : KayitFormu
{
    private readonly EkipmanServisi _servis = new();
    private readonly KategoriServisi _kategoriServisi = new();
    private readonly LokasyonServisi _lokasyonServisi = new();
    private readonly Ekipman _kayit;

    private readonly TextEdit txtKod = new() { Name = "txtKod" };
    private readonly TextEdit txtAd = new() { Name = "txtAd" };
    private readonly LookUpEdit cmbKategori = new() { Name = "cmbKategori" };
    private readonly LookUpEdit cmbLokasyon = new() { Name = "cmbLokasyon" };
    private readonly TextEdit txtMarka = new() { Name = "txtMarka" };
    private readonly TextEdit txtModel = new() { Name = "txtModel" };
    private readonly TextEdit txtSeriNo = new() { Name = "txtSeriNo" };
    private readonly DateEdit dtAlim = new() { Name = "dtAlim" };
    private readonly DateEdit dtGaranti = new() { Name = "dtGaranti" };
    private readonly SpinEdit spnBedel = new() { Name = "spnBedel" };
    private readonly ImageComboBoxEdit cmbKritiklik = new() { Name = "cmbKritiklik" };
    private readonly ImageComboBoxEdit cmbDurum = new() { Name = "cmbDurum" };
    private readonly MemoEdit memoNotlar = new() { Name = "memoNotlar" };

    /// <param name="kayit">Düzenlenecek ekipman; yeni kayıt için null.</param>
    public EkipmanFormu(Ekipman? kayit)
    {
        _kayit = kayit ?? new Ekipman();
        Text = kayit == null ? "Yeni Ekipman" : $"Ekipman Düzenle - {kayit.Kod}";
        ClientSize = new Size(560, ClientSize.Height);

        AlanlariHazirla();

        AlanEkle("Ekipman kodu *", txtKod);
        AlanEkle("Ekipman adı *", txtAd);
        AlanEkle("Kategori *", cmbKategori);
        AlanEkle("Lokasyon *", cmbLokasyon);
        AlanEkle("Marka", txtMarka);
        AlanEkle("Model", txtModel);
        AlanEkle("Seri no", txtSeriNo);
        AlanEkle("Alım tarihi *", dtAlim);
        AlanEkle("Garanti bitiş tarihi", dtGaranti);
        AlanEkle("Alım bedeli (₺)", spnBedel);
        AlanEkle("Kritiklik *", cmbKritiklik);
        AlanEkle("Durum *", cmbDurum);
        AlanEkle("Notlar", memoNotlar, 80);
    }

    private void AlanlariHazirla()
    {
        txtKod.Properties.CharacterCasing = CharacterCasing.Upper;
        txtKod.Properties.MaxLength = 30;
        txtKod.Properties.NullValuePrompt = "Ör. FRK-006";
        txtAd.Properties.MaxLength = 150;
        txtMarka.Properties.MaxLength = 100;
        txtModel.Properties.MaxLength = 100;
        txtSeriNo.Properties.MaxLength = 100;

        // Açılır listeler: ekranda ad görünür, arkada Id saklanır.
        cmbKategori.Properties.DisplayMember = nameof(Kategori.Ad);
        cmbKategori.Properties.ValueMember = nameof(Kategori.Id);
        cmbKategori.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kategori.Ad), "Kategori"));
        cmbKategori.Properties.ShowHeader = false;
        cmbKategori.Properties.ShowFooter = false;
        cmbKategori.Properties.NullText = "Seçiniz";

        cmbLokasyon.Properties.DisplayMember = nameof(Lokasyon.TamAd);
        cmbLokasyon.Properties.ValueMember = nameof(Lokasyon.Id);
        cmbLokasyon.Properties.Columns.Add(new LookUpColumnInfo(nameof(Lokasyon.TamAd), "Lokasyon"));
        cmbLokasyon.Properties.ShowHeader = false;
        cmbLokasyon.Properties.ShowFooter = false;
        cmbLokasyon.Properties.NullText = "Seçiniz";

        dtAlim.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        dtAlim.Properties.MaxValue = DateTime.Today;
        dtGaranti.Properties.NullText = "Garanti yok";

        spnBedel.Properties.MinValue = 0;
        spnBedel.Properties.MaxValue = 100_000_000;
        spnBedel.Properties.Increment = 1000;
        spnBedel.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnBedel.Properties.DisplayFormat.FormatString = "n2";
        spnBedel.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnBedel.Properties.EditFormat.FormatString = "n2";

        EnumYardimcisi.Doldur<KritiklikSeviyesi>(cmbKritiklik.Properties.Items);

        // "Arızalı" durumu elle seçilemez: arıza kaydı açılınca ve kapanınca sistem otomatik değiştirir.
        if (_kayit.Durum == EkipmanDurumu.Arizali)
        {
            EnumYardimcisi.Doldur<EkipmanDurumu>(cmbDurum.Properties.Items);
            cmbDurum.Properties.ReadOnly = true;
            cmbDurum.ToolTip = "Ekipmanın açık arızası var. Arızalar kapanınca durum otomatik olarak 'Çalışıyor' olur.";
        }
        else
        {
            EnumYardimcisi.Doldur<EkipmanDurumu>(cmbDurum.Properties.Items, d => d != EkipmanDurumu.Arizali);
        }

        memoNotlar.Properties.MaxLength = 1000;
    }

    protected override async Task HazirlaAsync()
    {
        cmbKategori.Properties.DataSource = await _kategoriServisi.TumunuGetirAsync();
        cmbLokasyon.Properties.DataSource = await _lokasyonServisi.TumunuGetirAsync();

        txtKod.Text = _kayit.Kod;
        txtAd.Text = _kayit.Ad;
        cmbKategori.EditValue = _kayit.KategoriId > 0 ? _kayit.KategoriId : null;
        cmbLokasyon.EditValue = _kayit.LokasyonId > 0 ? _kayit.LokasyonId : null;
        txtMarka.Text = _kayit.Marka;
        txtModel.Text = _kayit.Model;
        txtSeriNo.Text = _kayit.SeriNo;
        dtAlim.DateTime = _kayit.AlimTarihi;
        dtGaranti.EditValue = _kayit.GarantiBitisTarihi;
        spnBedel.Value = _kayit.AlimBedeli;
        cmbKritiklik.EditValue = _kayit.Kritiklik;
        cmbDurum.EditValue = _kayit.Durum;
        memoNotlar.Text = _kayit.Notlar;
    }

    protected override async Task KaydetAsync()
    {
        _kayit.Kod = txtKod.Text;
        _kayit.Ad = txtAd.Text;
        _kayit.KategoriId = cmbKategori.EditValue as int? ?? 0;
        _kayit.LokasyonId = cmbLokasyon.EditValue as int? ?? 0;
        _kayit.Marka = BosIseNull(txtMarka.Text);
        _kayit.Model = BosIseNull(txtModel.Text);
        _kayit.SeriNo = BosIseNull(txtSeriNo.Text);
        _kayit.AlimTarihi = dtAlim.DateTime.Date;
        _kayit.GarantiBitisTarihi = dtGaranti.EditValue as DateTime?;
        _kayit.AlimBedeli = spnBedel.Value;
        _kayit.Kritiklik = SeciliDeger<KritiklikSeviyesi>(cmbKritiklik, "Kritiklik");
        _kayit.Durum = SeciliDeger<EkipmanDurumu>(cmbDurum, "Durum");
        _kayit.Notlar = BosIseNull(memoNotlar.Text);

        if (_kayit.Id == 0)
            await _servis.EkleAsync(_kayit);
        else
            await _servis.GuncelleAsync(_kayit);

        KaydedilenId = _kayit.Id;
    }
}
