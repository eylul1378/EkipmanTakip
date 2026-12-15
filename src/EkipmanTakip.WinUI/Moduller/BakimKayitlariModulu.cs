using System.Collections;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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
/// Yapılmış bakımların geçmişi. Plansız bakımlar buradan "Yeni Kayıt" ile girilir;
/// planlı bakımlar Bakım Planları ekranındaki "Bakım Yapıldı" düğmesiyle gelir.
/// Kayıtlar geçmiş olduğu için değiştirilmez ve silinmez, sadece görüntülenir.
/// </summary>
public class BakimKayitlariModulu : ListeModulu
{
    private readonly BakimKaydiServisi _servis = new();
    private readonly KullaniciServisi _kullaniciServisi = new();

    private readonly ImageComboBoxEdit cmbTur = new() { Name = "cmbTurFiltre" };
    private readonly LookUpEdit cmbTeknisyen = new() { Name = "cmbTeknisyenFiltre" };

    public BakimKayitlariModulu()
    {
        btnEkle.Caption = "Yeni Bakım";
        btnDuzenle.Caption = "Detay";

        EnumYardimcisi.Doldur<BakimTuru>(cmbTur.Properties.Items);
        cmbTeknisyen.Properties.DisplayMember = nameof(Kullanici.AdSoyad);
        cmbTeknisyen.Properties.ValueMember = nameof(Kullanici.Id);
        cmbTeknisyen.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kullanici.AdSoyad), "Teknisyen"));
        cmbTeknisyen.Properties.ShowHeader = false;
        cmbTeknisyen.Properties.ShowFooter = false;

        FiltreEkle(cmbTur, "Tüm bakım türleri", 215);
        FiltreEkle(cmbTeknisyen, "Tüm teknisyenler", 215);
    }

    public override string Baslik => "Bakım Kayıtları";

    protected override Yetki DuzenlemeYetkisi => Yetki.BakimYonetimi;

    protected override bool SilinebilirMi => false;

    public override async Task YukleAsync()
    {
        cmbTeknisyen.Properties.DataSource = await _kullaniciServisi.TeknisyenleriGetirAsync();
        await base.YukleAsync();
    }

    protected override async Task<IList> VerileriGetirAsync()
        => await _servis.DetayliListeleAsync(tur: cmbTur.EditValue as BakimTuru?,
                                             teknisyenId: cmbTeknisyen.EditValue as int?);

    protected override void SutunlariOlustur()
    {
        var tarih = TarihSutunuEkle(nameof(BakimKaydi.BakimTarihi), "Bakım Tarihi");
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        tarih.MinWidth = 145;
        SutunEkle("Ekipman.Kod", "Ekipman").MinWidth = 85;
        SutunEkle("Ekipman.Ad", "Ekipman Adı").MinWidth = 165;
        SutunEkle(nameof(BakimKaydi.BakimTuru), "Bakım Türü").MinWidth = 125;
        SutunEkle("BakimPlani.Ad", "Plan").MinWidth = 160;
        SutunEkle("Teknisyen.AdSoyad", "Teknisyen").MinWidth = 135;
        SutunEkle(nameof(BakimKaydi.YapilanIslemler), "Yapılan İşlemler").MinWidth = 220;
        SutunEkle(nameof(BakimKaydi.DegisenParcalar), "Değişen Parçalar").MinWidth = 150;
        SayiSutunuEkle(nameof(BakimKaydi.SureSaat), "Süre (sa)", "0.#").MinWidth = 85;
        SayiSutunuEkle(nameof(BakimKaydi.Maliyet), "Maliyet", "c0").MinWidth = 95;
    }

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new BakimKaydiFormu(null);
        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");
        return new BakimKaydiFormu(kayit);
    }
}
