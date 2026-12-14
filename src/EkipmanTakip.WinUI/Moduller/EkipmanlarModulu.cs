using System.Collections;
using DevExpress.LookAndFeel;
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
/// Ekipman listesi. Arama kutusunun yanında kategori, lokasyon ve durum filtreleri vardır.
/// Operatör ve teknisyen listeyi görür; ekleme / düzenleme / silme sadece yöneticidedir.
/// </summary>
public class EkipmanlarModulu : ListeModulu
{
    private readonly EkipmanServisi _servis = new();
    private readonly KategoriServisi _kategoriServisi = new();
    private readonly LokasyonServisi _lokasyonServisi = new();

    private readonly LookUpEdit cmbKategori = new() { Name = "cmbKategoriFiltre" };
    private readonly LookUpEdit cmbLokasyon = new() { Name = "cmbLokasyonFiltre" };
    private readonly ImageComboBoxEdit cmbDurum = new() { Name = "cmbDurumFiltre" };

    public EkipmanlarModulu()
    {
        cmbKategori.Properties.DisplayMember = nameof(Kategori.Ad);
        cmbKategori.Properties.ValueMember = nameof(Kategori.Id);
        cmbKategori.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kategori.Ad), "Kategori"));
        cmbKategori.Properties.ShowHeader = false;
        cmbKategori.Properties.ShowFooter = false;

        cmbLokasyon.Properties.DisplayMember = nameof(Lokasyon.TamAd);
        cmbLokasyon.Properties.ValueMember = nameof(Lokasyon.Id);
        cmbLokasyon.Properties.Columns.Add(new LookUpColumnInfo(nameof(Lokasyon.TamAd), "Lokasyon"));
        cmbLokasyon.Properties.ShowHeader = false;
        cmbLokasyon.Properties.ShowFooter = false;

        EnumYardimcisi.Doldur<EkipmanDurumu>(cmbDurum.Properties.Items);

        FiltreEkle(cmbKategori, "Tüm kategoriler", 200);
        FiltreEkle(cmbLokasyon, "Tüm lokasyonlar", 260);
        FiltreEkle(cmbDurum, "Tüm durumlar", 190);
    }

    public override string Baslik => "Ekipmanlar";

    protected override Yetki DuzenlemeYetkisi => Yetki.EkipmanYonetimi;

    public override async Task YukleAsync()
    {
        cmbKategori.Properties.DataSource = await _kategoriServisi.TumunuGetirAsync();
        cmbLokasyon.Properties.DataSource = await _lokasyonServisi.TumunuGetirAsync();
        await base.YukleAsync();
    }

    /// <summary>Seçili filtrelere göre ekipmanları veritabanından getirir.</summary>
    protected override async Task<IList> VerileriGetirAsync()
        => await _servis.DetayliListeleAsync(cmbKategori.EditValue as int?,
                                             cmbLokasyon.EditValue as int?,
                                             cmbDurum.EditValue as EkipmanDurumu?);

    protected override void SutunlariOlustur()
    {
        // Tablo ekran genişliğine sığdırılırken önemli sütunlar bu genişliğin altına inmez.
        SutunEkle(nameof(Ekipman.Kod), "Kod").MinWidth = 85;
        SutunEkle(nameof(Ekipman.Ad), "Ekipman Adı").MinWidth = 170;
        SutunEkle("Kategori.Ad", "Kategori");
        SutunEkle("Lokasyon.TamAd", "Lokasyon").MinWidth = 230;
        SutunEkle(nameof(Ekipman.Marka), "Marka");
        SutunEkle(nameof(Ekipman.Model), "Model");
        SutunEkle(nameof(Ekipman.Kritiklik), "Kritiklik");
        SutunEkle(nameof(Ekipman.Durum), "Durum").MinWidth = 95;
        TarihSutunuEkle(nameof(Ekipman.AlimTarihi), "Alım Tarihi");
        SayiSutunuEkle(nameof(Ekipman.Yas), "Yaş (yıl)", "0.0");
        SutunEkle(nameof(Ekipman.GarantideMi), "Garantide");
        SayiSutunuEkle(nameof(Ekipman.AlimBedeli), "Alım Bedeli", "c0");
    }

    /// <summary>Arızalı ekipman kırmızı, bakımdaki turuncu, hizmet dışı gri görünür.</summary>
    protected override void SatirStili(object satir, RowStyleEventArgs e)
    {
        if (satir is not Ekipman ekipman)
            return;
        e.Appearance.ForeColor = ekipman.Durum switch
        {
            EkipmanDurumu.Arizali => DXSkinColors.ForeColors.Critical,
            EkipmanDurumu.Bakimda => DXSkinColors.ForeColors.Warning,
            EkipmanDurumu.HizmetDisi => DXSkinColors.ForeColors.DisabledText,
            _ => e.Appearance.ForeColor,
        };
    }

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new EkipmanFormu(null);

        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");
        return new EkipmanFormu(kayit);
    }

    protected override Task SilAsync(BaseEntity secili) => _servis.SilAsync(secili.Id);
}
