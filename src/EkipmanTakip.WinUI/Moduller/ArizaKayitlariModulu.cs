using System.Collections;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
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
using EkipmanTakip.WinUI.Kontroller;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Arıza kayıtları. Ekran, kartların sütunlar arasında sürüklendiği arıza panosuyla açılır; istenirse tablo
/// görünümüne geçilir (tabloda önce sadece çözülmemiş arızalar listelenir).
/// Herkes arıza bildirebilir; teknisyen atama, parça bekleniyor, çözüldü ve iptal
/// işlemleri teknisyen ve yöneticiye açıktır. Arıza kayıtları silinmez, iptal edilir.
/// </summary>
public class ArizaKayitlariModulu : ListeModulu
{
    private readonly ArizaServisi _servis = new();

    private readonly ImageComboBoxEdit cmbDurum = new() { Name = "cmbDurumFiltre" };
    private readonly ImageComboBoxEdit cmbOncelik = new() { Name = "cmbOncelikFiltre" };
    private readonly CheckEdit chkKapananlar = new() { Name = "chkKapananlar" };

    private readonly ArizaPanosu pano;
    private readonly Komut btnPano;
    private readonly Komut btnListe;
    private readonly Komut btnTeknisyenAta;
    private readonly Komut btnParca;
    private readonly Komut btnCoz;
    private readonly Komut btnIptal;
    private int? _yeniArizaEkipmani; // "Arıza bildir" bir ekipmanın detayından açıldıysa o ekipman

    private bool PanoAcik => btnPano.Secili;
    private static bool Mudahale => Oturum.YetkiliMi(Yetki.ArizaMudahale);

    public ArizaKayitlariModulu()
    {
        btnEkle.Ad = "Arıza bildir";
        btnPano = sayfaBasligi.Ekle(new Komut("Pano", Ikonlar.Pano, () => GorunumuDegistirAsync(true)) { Secili = true }, 0);
        btnListe = sayfaBasligi.Ekle(new Komut("Liste", Ikonlar.Liste, () => GorunumuDegistirAsync(false)), 1);

        EnumYardimcisi.Doldur<ArizaDurumu>(cmbDurum.Properties.Items);
        EnumYardimcisi.Doldur<OncelikSeviyesi>(cmbOncelik.Properties.Items);
        chkKapananlar.Properties.Caption = "Kapananları da göster";

        FiltreEkle(cmbOncelik, "Tüm öncelikler", 160);
        FiltreEkle(cmbDurum, "Tüm durumlar", 180);
        FiltreEkle(chkKapananlar, 180);

        // Arıza iş akışı düğmeleri: her biri sadece gereken bilgiyi soran küçük bir pencere açar.
        btnTeknisyenAta = DugmeEkle("Teknisyen ata", Ikonlar.TeknisyenAta, TeknisyenAtaAsync);
        btnParca = DugmeEkle("Parça bekleniyor", Ikonlar.ParcaBekleniyor, ParcaBekleniyorAsync);
        btnIptal = DugmeEkle("İptal et", Ikonlar.Iptal, IptalEtAsync);
        btnCoz = DugmeEkle("Çözüldü", Ikonlar.Cozuldu, CozAsync, KomutTuru.Birincil);

        pano = new ArizaPanosu(suruklenebilir: Mudahale) { Dock = DockStyle.Fill };
        pano.SecimDegisti += (_, _) => SecimYenilendi();
        pano.KartAcildi += async (_, _) => await FormAcAsync(SeciliKayit);
        pano.DurumIstendi += async (ariza, durum) => await PanodaTasiAsync(ariza, durum);
        tabloKarti.Controls.Add(pano);
        GorunumuYerlestir();
    }

    public override string Baslik => "Arızalar";

    /// <summary>Arıza bildirmek ve kendi bildirdiğini düzenlemek için gereken yetki (tüm roller).</summary>
    protected override Yetki DuzenlemeYetkisi => Yetki.ArizaBildirme;

    protected override bool SilinebilirMi => false;

    protected override BaseEntity? SeciliKayit => PanoAcik ? pano.Secili : base.SeciliKayit;

    private ArizaKaydi? SeciliAriza => SeciliKayit as ArizaKaydi;

    public override async Task YukleAsync()
    {
        foreach (var komut in new[] { btnTeknisyenAta, btnParca, btnCoz, btnIptal })
            komut.Gorunur = Mudahale;
        await base.YukleAsync();
    }

    protected override async Task<IList> VerileriGetirAsync()
    {
        var oncelik = cmbOncelik.EditValue as OncelikSeviyesi?;
        if (!PanoAcik)
            return await _servis.DetayliListeleAsync(sadeceAciklar: !chkKapananlar.Checked, durum: cmbDurum.EditValue as ArizaDurumu?, oncelik: oncelik);

        var kartlar = await _servis.PanoKayitlariAsync(oncelik: oncelik);
        if (!IsDisposed)
            pano.Doldur(kartlar);
        return kartlar;
    }

    protected override string OzetYazisi(IList liste)
    {
        if (!PanoAcik)
            return $"{liste.Count} kayıt";
        string acik = $"{liste.Cast<ArizaKaydi>().Count(a => !a.KapaliMi)} açık arıza";
        return Mudahale ? $"{acik}. Durumunu değiştirmek için kartı başka sütuna sürükleyin." : acik;
    }

    // ---- Pano / liste görünümü ----

    private void GorunumuYerlestir()
    {
        pano.Visible = PanoAcik;
        gridControl.Visible = !PanoAcik;
        if (PanoAcik)
            pano.BringToFront(); // üst şeridin altında kalan alanı doldurur
        else
            gridControl.BringToFront();
        aramaKutusu.Client = PanoAcik ? pano : gridControl;
        cmbDurum.Visible = chkKapananlar.Visible = !PanoAcik;
        btnDisaAktar.Gorunur = !PanoAcik;
    }

    private async Task GorunumuDegistirAsync(bool panoAcik)
    {
        if (panoAcik == PanoAcik)
            return;
        int? secili = SeciliKayit?.Id;
        aramaKutusu.EditValue = null;
        btnPano.Secili = panoAcik;
        btnListe.Secili = !panoAcik;
        GorunumuYerlestir();
        await VerileriYenileAsync(secili);
    }

    protected override void KaydiSec(int id)
    {
        if (PanoAcik)
            pano.Sec(id);
        else
            base.KaydiSec(id);
    }

    public override async Task HedefeGitAsync(EkranHedefi hedef)
    {
        // Eski (kapanmış) bir arıza panoda yer almaz; tablo görünümünde kapananlarla birlikte gösterilir.
        if (hedef.KayitId is { } id && !pano.Sec(id))
        {
            chkKapananlar.Checked = true;
            await GorunumuDegistirAsync(false);
        }
        _yeniArizaEkipmani = hedef.EkipmanId;
        await base.HedefeGitAsync(hedef);
        _yeniArizaEkipmani = null;
    }

    /// <summary>
    /// Kart başka sütuna bırakılınca gereken işlem yapılır: teknisyen atama veya çözüm bilgisi gerekiyorsa
    /// ilgili pencere açılır. Pencere kapatılırsa hiçbir şey değişmez.
    /// </summary>
    private async Task PanodaTasiAsync(ArizaKaydi ariza, ArizaDurumu yeniDurum)
    {
        try
        {
            bool degisti = yeniDurum switch
            {
                ArizaDurumu.MudahaleEdiliyor when ariza.AtananTeknisyenId == null => await TeknisyenAtaAsync(ariza),
                ArizaDurumu.MudahaleEdiliyor => await UygulaAsync(_servis.MudahaleyeAlAsync(ariza.Id)),
                ArizaDurumu.ParcaBekleniyor => await UygulaAsync(_servis.ParcaBekleniyorAsync(ariza.Id)),
                ArizaDurumu.Cozuldu => await CozAsync(ariza),
                ArizaDurumu.Acik => await AcigaAlAsync(ariza),
                _ => false,
            };
            if (!degisti)
                return;
            await VerileriYenileAsync(ariza.Id);
            VeriDegistiBildir();
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
    }

    private static async Task<bool> UygulaAsync(Task islem)
    {
        await islem;
        return true;
    }

    private async Task<bool> AcigaAlAsync(ArizaKaydi ariza)
    {
        if (ariza.AtananTeknisyen is { } teknisyen)
        {
            var cevap = XtraMessageBox.Show(FindForm(), $"\"{ariza}\" arızası yeniden 'Açık' yapılsın mı? {teknisyen.AdSoyad} ataması kaldırılır.",
                                            "Arızayı Aç", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return false;
        }
        await _servis.AcigaAlAsync(ariza.Id);
        return true;
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(ArizaKaydi.Id), "No").MinWidth = 62;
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
        durus.MinWidth = 100;
        durus.DisplayFormat.FormatType = FormatType.Numeric;
        durus.DisplayFormat.FormatString = "0.#";
        durus.DisplayFormat.Format = Tr;

        var maliyet = HesaplananSutunEkle("MaliyetGoster", "Maliyet", UnboundColumnType.Decimal);
        maliyet.MinWidth = 95;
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

    /// <summary>Kapanmış arızalar soluk görünür; öncelik ve durum renkli rozetlerle gösterilir.</summary>
    protected override void SatirStili(object satir, RowStyleEventArgs e)
    {
        if (satir is ArizaKaydi { KapaliMi: true })
            e.Appearance.ForeColor = Renkler.Simdiki.Silik;
    }

    /// <summary>İş akışı düğmeleri sadece açık bir arıza seçiliyken kullanılabilir.</summary>
    protected override void SecimDegisti()
    {
        var a = SeciliAriza;
        bool acik = a is { KapaliMi: false };
        btnTeknisyenAta.Etkin = acik;
        btnParca.Etkin = acik && a!.Durum != ArizaDurumu.ParcaBekleniyor;
        btnCoz.Etkin = acik;
        btnIptal.Etkin = acik;
    }

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new ArizaFormu(null, ekipmanId: _yeniArizaEkipmani);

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
