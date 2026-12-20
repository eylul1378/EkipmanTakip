using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Yapılan bakımı kaydetme penceresi. Plandan açılınca ekipman, plan, tür ve yapılacak işlemler dolu gelir.
/// Plana bağlı bakım kaydedilince planın sonraki bakım tarihi otomatik ileri alınır.
/// Kayıtlı bakımlar geçmiş olduğu için sadece görüntülenir.
/// </summary>
public class BakimKaydiFormu : KayitFormu
{
    private readonly BakimKaydiServisi _servis = new();
    private readonly BakimPlaniServisi _planServisi = new();
    private readonly EkipmanServisi _ekipmanServisi = new();
    private readonly KullaniciServisi _kullaniciServisi = new();
    private readonly BakimKaydi _kayit;
    private readonly BakimPlani? _plan;
    private List<BakimPlani> _planlar = new();

    private readonly SearchLookUpEdit cmbEkipman = new() { Name = "cmbEkipman" };
    private readonly LookUpEdit cmbPlan = new() { Name = "cmbPlan" };
    private readonly ImageComboBoxEdit cmbTur = new() { Name = "cmbTur" };
    private readonly DateEdit dtTarih = new() { Name = "dtTarih" };
    private readonly LookUpEdit cmbTeknisyen = new() { Name = "cmbTeknisyen" };
    private readonly MemoEdit memoIslemler = new() { Name = "memoIslemler" };
    private readonly MemoEdit memoParcalar = new() { Name = "memoParcalar" };
    private readonly SpinEdit spnSure = new() { Name = "spnSure" };
    private readonly SpinEdit spnMaliyet = new() { Name = "spnMaliyet" };

    /// <param name="kayit">Görüntülenecek bakım; yeni (plansız) bakım için null.</param>
    /// <param name="plan">Bakım bir plandan yapılıyorsa o plan (ekipman ve plan sabitlenir).</param>
    public BakimKaydiFormu(BakimKaydi? kayit, BakimPlani? plan = null)
    {
        _plan = plan;
        _kayit = kayit ?? new BakimKaydi
        {
            BakimTarihi = DateTime.Now,
            EkipmanId = plan?.EkipmanId ?? 0,
            BakimPlaniId = plan?.Id,
            BakimTuru = plan?.BakimTuru ?? BakimTuru.Onleyici,
            YapilanIslemler = plan?.Talimatlar ?? string.Empty,
        };
        Text = kayit != null ? $"Bakım Kaydı - {kayit.BakimTarihi:dd.MM.yyyy}"
             : plan != null ? $"Bakım Yapıldı - {plan.Ad}"
             : "Yeni Bakım Kaydı";
        ClientSize = new Size(600, ClientSize.Height);

        AlanlariHazirla();

        AlanEkle("Ekipman *", cmbEkipman);
        AlanEkle("Bakım planı", cmbPlan);
        AlanEkle("Bakım türü *", cmbTur);
        AlanEkle("Bakım tarihi *", dtTarih);
        AlanEkle("Teknisyen *", cmbTeknisyen);
        AlanEkle("Yapılan işlemler *", memoIslemler, 80);
        AlanEkle("Değişen parçalar", memoParcalar, 60);
        AlanEkle("Süre (saat)", spnSure);
        AlanEkle("Maliyet (₺)", spnMaliyet);
    }

    private void AlanlariHazirla()
    {
        EkipmanSecici.Hazirla(cmbEkipman);

        cmbPlan.Properties.DisplayMember = nameof(BakimPlani.Ad);
        cmbPlan.Properties.ValueMember = nameof(BakimPlani.Id);
        cmbPlan.Properties.Columns.Add(new LookUpColumnInfo(nameof(BakimPlani.Ad), "Plan"));
        cmbPlan.Properties.ShowHeader = false;
        cmbPlan.Properties.ShowFooter = false;
        cmbPlan.Properties.NullText = "Plansız bakım";
        cmbPlan.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Delete) { ToolTip = "Plansız bakım" });
        cmbPlan.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Delete && !cmbPlan.Properties.ReadOnly)
                cmbPlan.EditValue = null;
        };

        EnumYardimcisi.Doldur<BakimTuru>(cmbTur.Properties.Items);
        TarihSaatAyarla(dtTarih);
        dtTarih.Properties.MaxValue = DateTime.Now.AddMinutes(5);

        cmbTeknisyen.Properties.DisplayMember = nameof(Kullanici.AdSoyad);
        cmbTeknisyen.Properties.ValueMember = nameof(Kullanici.Id);
        cmbTeknisyen.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kullanici.AdSoyad), "Ad Soyad"));
        cmbTeknisyen.Properties.ShowHeader = false;
        cmbTeknisyen.Properties.ShowFooter = false;
        cmbTeknisyen.Properties.NullText = "Seçiniz";

        memoIslemler.Properties.MaxLength = 2000;
        memoParcalar.Properties.MaxLength = 1000;
        memoParcalar.Properties.NullValuePrompt = "Ör. Yağ filtresi, V kayışı";

        spnSure.Properties.MinValue = 0;
        spnSure.Properties.MaxValue = 1000;
        spnSure.Properties.Increment = 0.5m;
        spnSure.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnSure.Properties.DisplayFormat.FormatString = "0.# 'saat'";

        spnMaliyet.Properties.MinValue = 0;
        spnMaliyet.Properties.MaxValue = 100_000_000;
        spnMaliyet.Properties.Increment = 100;
        spnMaliyet.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnMaliyet.Properties.DisplayFormat.FormatString = "n2";

        cmbEkipman.EditValueChanged += async (_, _) => await PlanlariYukleAsync();
        cmbPlan.EditValueChanged += (_, _) => PlandanDoldur();
    }

    protected override async Task HazirlaAsync()
    {
        cmbEkipman.Properties.DataSource = await _ekipmanServisi.DetayliListeleAsync();
        cmbTeknisyen.Properties.DataSource = await _kullaniciServisi.TeknisyenleriGetirAsync();

        cmbEkipman.EditValue = _kayit.EkipmanId > 0 ? _kayit.EkipmanId : null;
        await PlanlariYukleAsync();
        cmbPlan.EditValue = _kayit.BakimPlaniId;
        cmbTur.EditValue = _kayit.BakimTuru;
        dtTarih.DateTime = _kayit.BakimTarihi;
        memoIslemler.Text = _kayit.YapilanIslemler;
        memoParcalar.Text = _kayit.DegisenParcalar;
        spnSure.Value = (decimal)_kayit.SureSaat;
        spnMaliyet.Value = _kayit.Maliyet;

        // Yeni kayıtta teknisyen, giriş yapan kişi olarak önerilir (teknisyen veya yönetici ise).
        var aktif = Oturum.Ornek.AktifKullanici;
        cmbTeknisyen.EditValue = _kayit.TeknisyenId > 0 ? _kayit.TeknisyenId
                               : aktif.Rol != KullaniciRolu.Operator ? aktif.Id : null;

        // Plandan açılan bakımda ekipman ve plan değiştirilemez.
        cmbEkipman.Properties.ReadOnly = _plan != null;
        cmbPlan.Properties.ReadOnly = _plan != null;

        // Kayıtlı bakım geçmiştir: sadece görüntülenir.
        if (_kayit.Id > 0)
            SaltOkunurYap();

        // Plan değiştirilemiyorsa "plansız yap" (çarpı) düğmesi de gizlenir.
        cmbPlan.Properties.Buttons[1].Visible = _plan == null && _kayit.Id == 0;
    }

    /// <summary>Seçilen ekipmanın bakım planları "Bakım planı" listesine yüklenir.</summary>
    private async Task PlanlariYukleAsync()
    {
        int? ekipmanId = cmbEkipman.EditValue as int?;
        _planlar = ekipmanId == null ? new() : await _planServisi.DetayliListeleAsync(ekipmanId);
        cmbPlan.Properties.DataSource = _planlar;
        if (cmbPlan.EditValue is int planId && _planlar.All(p => p.Id != planId))
            cmbPlan.EditValue = null;
    }

    /// <summary>Plan seçilince bakım türü plandan alınır; işlemler boşsa planın talimatları yazılır.</summary>
    private void PlandanDoldur()
    {
        if (_kayit.Id > 0 || cmbPlan.EditValue is not int planId)
            return;
        var plan = _planlar.FirstOrDefault(p => p.Id == planId);
        if (plan == null)
            return;
        cmbTur.EditValue = plan.BakimTuru;
        if (string.IsNullOrWhiteSpace(memoIslemler.Text))
            memoIslemler.Text = plan.Talimatlar;
    }

    protected override async Task KaydetAsync()
    {
        _kayit.EkipmanId = cmbEkipman.EditValue as int? ?? 0;
        _kayit.BakimPlaniId = cmbPlan.EditValue as int?;
        _kayit.BakimTuru = SeciliDeger<BakimTuru>(cmbTur, "Bakım türü");
        _kayit.BakimTarihi = dtTarih.DateTime;
        _kayit.TeknisyenId = cmbTeknisyen.EditValue as int? ?? 0;
        _kayit.YapilanIslemler = memoIslemler.Text;
        _kayit.DegisenParcalar = BosIseNull(memoParcalar.Text);
        _kayit.SureSaat = (double)spnSure.Value;
        _kayit.Maliyet = spnMaliyet.Value;

        await _servis.EkleAsync(_kayit);
        KaydedilenId = _kayit.Id;
    }
}
