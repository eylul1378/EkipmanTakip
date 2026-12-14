using System.Collections;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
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
/// Arıza kayıtları. Ekran açılınca sadece çözülmemiş arızalar listelenir.
/// Herkes arıza bildirebilir; teknisyen atama, parça bekleniyor, çözüldü ve iptal
/// işlemleri teknisyen ve yöneticiye açıktır. Arıza kayıtları silinmez, iptal edilir.
/// </summary>
public class ArizaKayitlariModulu : ListeModulu
{
    private readonly ArizaServisi _servis = new();

    private readonly ImageComboBoxEdit cmbDurum = new() { Name = "cmbDurumFiltre" };
    private readonly ImageComboBoxEdit cmbOncelik = new() { Name = "cmbOncelikFiltre" };
    private readonly CheckEdit chkKapananlar = new() { Name = "chkKapananlar" };

    private readonly DevExpress.XtraBars.Ribbon.RibbonPageGroup grpMudahale;
    private readonly BarButtonItem btnTeknisyenAta;
    private readonly BarButtonItem btnParca;
    private readonly BarButtonItem btnCoz;
    private readonly BarButtonItem btnIptal;

    public ArizaKayitlariModulu()
    {
        btnEkle.Caption = "Arıza Bildir";

        EnumYardimcisi.Doldur<ArizaDurumu>(cmbDurum.Properties.Items);
        EnumYardimcisi.Doldur<OncelikSeviyesi>(cmbOncelik.Properties.Items);
        chkKapananlar.Properties.Caption = "Kapananları da göster";

        FiltreEkle(cmbDurum, "Tüm durumlar", 200);
        FiltreEkle(cmbOncelik, "Tüm öncelikler", 185);
        FiltreEkle(chkKapananlar, 190);

        // Arıza iş akışı düğmeleri: her biri sadece gereken bilgiyi soran küçük bir pencere açar.
        grpMudahale = GrupEkle("Arıza İşlemleri");
        btnTeknisyenAta = DugmeEkle(grpMudahale, "Teknisyen Ata", Ikonlar.TeknisyenAta, TeknisyenAtaAsync);
        btnParca = DugmeEkle(grpMudahale, "Parça Bekleniyor", Ikonlar.ParcaBekleniyor, ParcaBekleniyorAsync);
        btnCoz = DugmeEkle(grpMudahale, "Çözüldü", Ikonlar.Cozuldu, CozAsync);
        btnIptal = DugmeEkle(grpMudahale, "İptal Et", Ikonlar.Iptal, IptalEtAsync);
    }

    public override string Baslik => "Arıza Kayıtları";

    /// <summary>Arıza bildirmek ve kendi bildirdiğini düzenlemek için gereken yetki (tüm roller).</summary>
    protected override Yetki DuzenlemeYetkisi => Yetki.ArizaBildirme;

    protected override bool SilinebilirMi => false;

    private ArizaKaydi? SeciliAriza => SeciliKayit as ArizaKaydi;

    public override async Task YukleAsync()
    {
        grpMudahale.Visible = Oturum.YetkiliMi(Yetki.ArizaMudahale);
        await base.YukleAsync();
    }

    protected override async Task<IList> VerileriGetirAsync()
        => await _servis.DetayliListeleAsync(sadeceAciklar: !chkKapananlar.Checked,
                                             durum: cmbDurum.EditValue as ArizaDurumu?,
                                             oncelik: cmbOncelik.EditValue as OncelikSeviyesi?);

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(ArizaKaydi.Id), "No").MinWidth = 45;
        var tarih = TarihSutunuEkle(nameof(ArizaKaydi.ArizaTarihi), "Arıza Tarihi");
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        tarih.MinWidth = 150;
        SutunEkle("Ekipman.Kod", "Ekipman").MinWidth = 85;
        SutunEkle("Ekipman.Ad", "Ekipman Adı").MinWidth = 150;
        SutunEkle(nameof(ArizaKaydi.Baslik), "Arıza").MinWidth = 200;
        SutunEkle(nameof(ArizaKaydi.Oncelik), "Öncelik");
        SutunEkle(nameof(ArizaKaydi.Durum), "Durum").MinWidth = 155;
        SutunEkle("AtananTeknisyen.AdSoyad", "Teknisyen").MinWidth = 120;
        SutunEkle("BildirenKullanici.AdSoyad", "Bildiren").MinWidth = 130;

        var sure = HesaplananSutunEkle("Sure", "Süre", UnboundColumnType.String);
        sure.OptionsColumn.AllowSort = DefaultBoolean.False;
        sure.MinWidth = 115;

        var durus = HesaplananSutunEkle("DurusGoster", "Duruş (sa)", UnboundColumnType.Decimal);
        durus.DisplayFormat.FormatType = FormatType.Numeric;
        durus.DisplayFormat.FormatString = "0.#";
        durus.DisplayFormat.Format = Tr;

        var maliyet = HesaplananSutunEkle("MaliyetGoster", "Maliyet", UnboundColumnType.Decimal);
        maliyet.DisplayFormat.FormatType = FormatType.Numeric;
        maliyet.DisplayFormat.FormatString = "c0";
        maliyet.DisplayFormat.Format = Tr;
    }

    /// <summary>
    /// (Sütun adları gerçek alanlardan farklı seçildi; aynı olsaydı tablo gerçek alanı gösterirdi.)
    /// Süre: açık arızada bildirimden bu yana, kapalı arızada bildirimden çözüme kadar geçen zaman.
    /// Duruş ve maliyet sadece kapanmış arızalarda gösterilir.
    /// </summary>
    protected override object? HesaplananDeger(object satir, string alan)
    {
        if (satir is not ArizaKaydi a)
            return null;
        return alan switch
        {
            "Sure" => SureYazisi((a.CozumTarihi ?? DateTime.Now) - a.ArizaTarihi),
            "DurusGoster" => a.KapaliMi ? (decimal)a.DurusSuresiSaat : null,
            "MaliyetGoster" => a.KapaliMi ? a.Maliyet : null,
            _ => null,
        };
    }

    private static string SureYazisi(TimeSpan sure)
    {
        if (sure.TotalHours < 1)
            return $"{Math.Max(0, sure.Minutes)} dk";
        if (sure.TotalDays < 1)
            return $"{sure.Hours} sa {sure.Minutes} dk";
        return $"{(int)sure.TotalDays} gün {sure.Hours} sa";
    }

    /// <summary>Acil ve yüksek öncelikli arızalar kırmızı, parça bekleyenler turuncu, kapanmışlar gri görünür.</summary>
    protected override void SatirStili(object satir, RowStyleEventArgs e)
    {
        if (satir is not ArizaKaydi a)
            return;

        if (a.KapaliMi)
        {
            e.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
        }
        else if (a.Oncelik is OncelikSeviyesi.Acil or OncelikSeviyesi.Yuksek)
        {
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        }
        else if (a.Durum == ArizaDurumu.ParcaBekleniyor)
        {
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
        }
    }

    /// <summary>İş akışı düğmeleri sadece açık bir arıza seçiliyken kullanılabilir.</summary>
    protected override void SecimDegisti()
    {
        var a = SeciliAriza;
        bool acik = a is { KapaliMi: false };
        btnTeknisyenAta.Enabled = acik;
        btnParca.Enabled = acik && a!.Durum != ArizaDurumu.ParcaBekleniyor;
        btnCoz.Enabled = acik;
        btnIptal.Enabled = acik;
    }

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new ArizaFormu(null);

        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");

        // Operatör sadece kendi bildirdiği arızayı düzenleyebilir; diğerlerini sadece görüntüler.
        bool duzenleyebilir = !kayit.KapaliMi &&
                              (Oturum.YetkiliMi(Yetki.ArizaMudahale) ||
                               kayit.BildirenKullaniciId == Oturum.AktifKullanici.Id);
        return new ArizaFormu(kayit, sadeceGoruntule: !duzenleyebilir);
    }

    // ---- İş akışı işlemleri (true dönerse liste yenilenir) ----

    private async Task<bool> TeknisyenAtaAsync(BaseEntity secili)
    {
        using var form = new TeknisyenAtaFormu((ArizaKaydi)secili);
        return await Task.FromResult(form.ShowDialog(FindForm()) == DialogResult.OK);
    }

    private async Task<bool> ParcaBekleniyorAsync(BaseEntity secili)
    {
        var cevap = XtraMessageBox.Show(FindForm(), $"\"{secili}\" arızası 'Parça Bekleniyor' durumuna alınsın mı?",
                                        "Parça Bekleniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return false;

        await _servis.ParcaBekleniyorAsync(secili.Id);
        return true;
    }

    private async Task<bool> CozAsync(BaseEntity secili)
    {
        using var form = new ArizaCozumFormu((ArizaKaydi)secili);
        return await Task.FromResult(form.ShowDialog(FindForm()) == DialogResult.OK);
    }

    private async Task<bool> IptalEtAsync(BaseEntity secili)
    {
        var neden = XtraInputBox.Show(FindForm(), $"\"{secili}\" arızası neden iptal ediliyor?", "Arızayı İptal Et", "");
        if (neden == null)
            return false;
        if (string.IsNullOrWhiteSpace(neden))
            throw new DogrulamaHatasi("İptal nedeni yazılmalıdır.");

        await _servis.IptalEtAsync(secili.Id, neden);
        return true;
    }
}
