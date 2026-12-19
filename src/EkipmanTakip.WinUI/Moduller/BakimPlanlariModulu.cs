using System.Collections;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraScheduler;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Formlar;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Periyodik bakım planları. İki görünüm vardır: liste (geciken kırmızı, 7 gün içindeki turuncu)
/// ve takvim (önümüzdeki 6 ayın bakımları ay görünümünde). "Bakım Yapıldı" ile seçili planın bakımı
/// kaydedilir ve sonraki bakım tarihi otomatik ileri alınır.
/// </summary>
public class BakimPlanlariModulu : ListeModulu
{
    private const int TakvimAySayisi = 6;

    private readonly BakimPlaniServisi _servis = new();
    private readonly ImageComboBoxEdit cmbDonem = new() { Name = "cmbDonemFiltre" };

    // Takvim ağır bir kontrol: sadece "Takvim" görünümü ilk kez seçilince oluşturulur.
    private SchedulerDataStorage _takvimVerisi = null!;
    private SchedulerControl? takvim;
    private readonly Dictionary<Appointment, (BakimPlani Plan, bool Ilk)> _randevular = new();
    private List<BakimPlani> _planlar = new();
    private bool _takvimGuncel;

    private readonly BarCheckItem btnTakvim;

    public BakimPlanlariModulu()
    {
        btnEkle.Caption = "Yeni Plan";

        cmbDonem.Properties.Items.Add(new ImageComboBoxItem("Gecikenler", 0));
        cmbDonem.Properties.Items.Add(new ImageComboBoxItem("7 gün içinde", 7));
        cmbDonem.Properties.Items.Add(new ImageComboBoxItem("30 gün içinde", 30));
        FiltreEkle(cmbDonem, "Tüm planlar", 190);

        // Liste / Takvim düğmeleri "Görünüm" grubunda, Yenile'nin soluna eklenir.
        var btnListe = GosterimDugmesi(0, "Liste", Ikonlar.Liste, true);
        btnTakvim = GosterimDugmesi(1, "Takvim", Ikonlar.Takvim, false);
        btnListe.CheckedChanged += (_, _) => GorunumuDegistir();
        btnTakvim.CheckedChanged += (_, _) => GorunumuDegistir();

        var grpBakim = GrupEkle("Bakım");
        DugmeEkle(grpBakim, "Bakım Yapıldı", Ikonlar.Cozuldu, BakimYapildiAsync);
    }

    public override string Baslik => "Bakım Planları";

    protected override Yetki DuzenlemeYetkisi => Yetki.BakimYonetimi;

    /// <summary>Takvim görünümündeyken seçili kayıt, takvimde seçili bakımın planıdır.</summary>
    protected override BaseEntity? SeciliKayit
        => takvim is { Visible: true }
            ? (takvim.SelectedAppointments.Count > 0 &&
               _randevular.TryGetValue(takvim.SelectedAppointments[0], out var r) ? r.Plan : null)
            : base.SeciliKayit;

    // ---- Liste ----

    protected override async Task<IList> VerileriGetirAsync()
    {
        DateTime? sinir = cmbDonem.EditValue is int gun
            ? (gun == 0 ? DateTime.Today.AddDays(-1) : DateTime.Today.AddDays(gun))
            : null;
        _planlar = await _servis.DetayliListeleAsync(sonrakiEnGec: sinir);

        // Takvim sadece açıkken doldurulur; liste görünümünde ekran böylece daha hızlı açılır.
        _takvimGuncel = false;
        if (takvim is { Visible: true })
            TakvimiDoldur();
        return _planlar;
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle("Ekipman.Kod", "Ekipman").MinWidth = 85;
        SutunEkle("Ekipman.Ad", "Ekipman Adı").MinWidth = 175;
        SutunEkle(nameof(BakimPlani.Ad), "Plan").MinWidth = 245;
        SutunEkle(nameof(BakimPlani.BakimTuru), "Bakım Türü").MinWidth = 140;
        SayiSutunuEkle(nameof(BakimPlani.PeriyotGun), "Periyot", "0 'gün'").MinWidth = 80;
        TarihSutunuEkle(nameof(BakimPlani.SonBakimTarihi), "Son Bakım").MinWidth = 105;
        TarihSutunuEkle(nameof(BakimPlani.SonrakiBakimTarihi), "Sonraki Bakım").MinWidth = 120;
        var kalan = HesaplananSutunEkle("Kalan", "Durum", UnboundColumnType.String);
        kalan.OptionsColumn.AllowSort = DefaultBoolean.False;
        kalan.MinWidth = 130;
        SutunEkle(nameof(BakimPlani.Talimatlar), "Yapılacak İşlemler");
    }

    protected override object? HesaplananDeger(object satir, string alan)
        => satir is BakimPlani p && alan == "Kalan" ? KalanYazisi(p) : null;

    private static string KalanYazisi(BakimPlani p) => p.GecikmeGun switch
    {
        > 0 => $"{p.GecikmeGun} gün gecikti",
        0 => "Bugün",
        _ => $"{-p.GecikmeGun} gün kaldı",
    };

    /// <summary>"Durum" sütunu rozet olur: geciken plan kırmızı, 7 gün içinde yapılacak turuncu, diğerleri yeşil.</summary>
    protected override Color? RozetRengi(object satir, string alan)
    {
        if (satir is not BakimPlani p || alan != "Kalan")
            return null;
        if (p.GeciktiMi)
            return ModernGorunum.KirmiziRenk;
        return p.GecikmeGun >= -7 ? ModernGorunum.TuruncuRenk : ModernGorunum.YesilRenk;
    }

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new BakimPlaniFormu(null);
        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");
        return new BakimPlaniFormu(kayit);
    }

    protected override Task SilAsync(BaseEntity secili) => _servis.SilAsync(secili.Id);

    /// <summary>Seçili planın bakımını kaydeder; ekipman, plan ve işlemler formda dolu gelir.</summary>
    private Task<bool> BakimYapildiAsync(BaseEntity secili)
    {
        using var form = new BakimKaydiFormu(null, (BakimPlani)secili);
        return Task.FromResult(form.ShowDialog(FindForm()) == DialogResult.OK);
    }

    // ---- Takvim ----

    private BarCheckItem GosterimDugmesi(int sira, string baslik, string ikon, bool secili)
    {
        // Aynı GroupIndex'e sahip düğmelerden sadece biri seçili olabilir (Liste / Takvim).
        var dugme = new BarCheckItem(ribbon.Manager, secili)
        {
            Caption = baslik,
            GroupIndex = 1,
            RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large,
        };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        grpGorunum.ItemLinks.Insert(sira, dugme);
        return dugme;
    }

    private void TakvimiHazirla()
    {
        _takvimVerisi = new SchedulerDataStorage();
        takvim = new SchedulerControl { Name = "takvim", Dock = DockStyle.Fill, Visible = false };
        takvim.DataStorage = _takvimVerisi;
        takvim.ActiveViewType = SchedulerViewType.Month;
        takvim.Start = DateTime.Today;

        // Takvim sadece gösterir: randevu sürükleme, ekleme, silme kapalı.
        var izin = takvim.OptionsCustomization;
        izin.AllowAppointmentCreate = UsedAppointmentType.None;
        izin.AllowAppointmentDelete = UsedAppointmentType.None;
        izin.AllowAppointmentDrag = UsedAppointmentType.None;
        izin.AllowAppointmentResize = UsedAppointmentType.None;
        izin.AllowAppointmentCopy = UsedAppointmentType.None;
        izin.AllowInplaceEditor = UsedAppointmentType.None;

        // Bir bakıma çift tıklanınca takvimin kendi formu yerine plan formu açılır.
        takvim.EditAppointmentFormShowing += async (_, e) =>
        {
            e.Handled = true;
            if (Oturum.YetkiliMi(DuzenlemeYetkisi) && _randevular.TryGetValue(e.Appointment, out var r))
                await FormAcAsync(r.Plan);
        };
        takvim.PopupMenuShowing += (_, e) => e.Menu.Items.Clear();

        // Renkler listeyle aynı: gecikmiş kırmızı, 7 gün içinde turuncu, ileri tarihli mavi.
        takvim.AppointmentViewInfoCustomizing += (_, e) =>
        {
            if (!_randevular.TryGetValue(e.ViewInfo.Appointment, out var r))
                return;
            e.ViewInfo.Appearance.BackColor =
                r.Ilk && r.Plan.GeciktiMi ? DXSkinColors.FillColors.Danger
                : r.Ilk && r.Plan.GecikmeGun >= -7 ? DXSkinColors.FillColors.Warning
                : DXSkinColors.FillColors.Primary;
        };

        gridControl.Parent!.Controls.Add(takvim);
        takvim.BringToFront();
    }

    /// <summary>Her planın sonraki bakımı ve periyoda göre sonraki 6 ay içindeki tekrarları takvime yazılır.</summary>
    private void TakvimiDoldur()
    {
        if (_takvimGuncel || takvim == null)
            return;
        _takvimGuncel = true;
        var sinir = DateTime.Today.AddMonths(TakvimAySayisi);
        takvim.BeginUpdate();
        try
        {
            _takvimVerisi.Appointments.Clear();
            _randevular.Clear();
            foreach (var plan in _planlar)
            {
                bool ilk = true;
                for (var tarih = plan.SonrakiBakimTarihi.Date; tarih <= sinir; tarih = tarih.AddDays(plan.PeriyotGun))
                {
                    var randevu = _takvimVerisi.CreateAppointment(AppointmentType.Normal);
                    randevu.AllDay = true;
                    randevu.Start = tarih;
                    randevu.End = tarih.AddDays(1);
                    randevu.Subject = $"{plan.Ekipman.Kod} – {plan.Ad}";
                    randevu.Description = plan.Talimatlar;
                    _takvimVerisi.Appointments.Add(randevu);
                    _randevular[randevu] = (plan, ilk);
                    ilk = false;
                }
            }
        }
        finally
        {
            takvim.EndUpdate();
        }
    }

    private void GorunumuDegistir()
    {
        bool takvimde = btnTakvim.Checked;
        if (takvimde)
        {
            if (takvim == null)
                TakvimiHazirla();
            TakvimiDoldur();
        }
        if (takvim != null)
            takvim.Visible = takvimde;
        gridControl.Visible = !takvimde;
        aramaKutusu.Visible = !takvimde;
    }
}
