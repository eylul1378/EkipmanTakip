using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Arıza bildirme / düzenleme / görüntüleme penceresi.
/// Yeni arızada bildiren, giriş yapan kullanıcıdır. Kayıtlı arızanın ekipmanı değiştirilemez.
/// Kapanmış arızalarda çözüm bilgileri de gösterilir ve form sadece görüntülenir.
/// </summary>
public class ArizaFormu : KayitFormu
{
    private readonly ArizaServisi _servis = new();
    private readonly EkipmanServisi _ekipmanServisi = new();
    private readonly KullaniciServisi _kullaniciServisi = new();
    private readonly ArizaKaydi _kayit;
    private readonly bool _sadeceGoruntule;

    private readonly SearchLookUpEdit cmbEkipman = new() { Name = "cmbEkipman" };
    private readonly TextEdit txtBaslik = new() { Name = "txtBaslik" };
    private readonly ImageComboBoxEdit cmbOncelik = new() { Name = "cmbOncelik" };
    private readonly DateEdit dtTarih = new() { Name = "dtTarih" };
    private readonly MemoEdit memoAciklama = new() { Name = "memoAciklama" };

    // Kayıtlı arızalarda bilgi amaçlı gösterilen alanlar.
    private readonly TextEdit txtDurum = new() { Name = "txtDurum" };
    private readonly TextEdit txtBildiren = new() { Name = "txtBildiren" };
    private readonly TextEdit txtTeknisyen = new() { Name = "txtTeknisyen" };
    private readonly TextEdit txtCozumTarihi = new() { Name = "txtCozumTarihi" };
    private readonly MemoEdit memoCozum = new() { Name = "memoCozum" };
    private readonly TextEdit txtDurus = new() { Name = "txtDurus" };
    private readonly TextEdit txtMaliyet = new() { Name = "txtMaliyet" };

    /// <param name="kayit">Düzenlenecek arıza; yeni bildirim için null.</param>
    /// <param name="sadeceGoruntule">true ise alanlar değiştirilemez (kapanmış veya başkasının arızası).</param>
    public ArizaFormu(ArizaKaydi? kayit, bool sadeceGoruntule = false)
    {
        _kayit = kayit ?? new ArizaKaydi { ArizaTarihi = DateTime.Now };
        _sadeceGoruntule = sadeceGoruntule;
        Text = kayit == null ? "Arıza Bildir"
             : sadeceGoruntule ? $"Arıza #{kayit.Id}"
             : $"Arıza Düzenle - #{kayit.Id}";
        ClientSize = new Size(600, ClientSize.Height);

        AlanlariHazirla();

        AlanEkle("Ekipman *", cmbEkipman);
        AlanEkle("Arıza başlığı *", txtBaslik);
        AlanEkle("Öncelik *", cmbOncelik);
        AlanEkle("Arıza tarihi *", dtTarih);
        AlanEkle("Açıklama", memoAciklama, 90);

        if (kayit != null)
        {
            AlanEkle("Durum", txtDurum);
            AlanEkle("Bildiren", txtBildiren);
            AlanEkle("Atanan teknisyen", txtTeknisyen);
        }
        if (kayit is { KapaliMi: true })
        {
            AlanEkle("Kapanış tarihi", txtCozumTarihi);
            AlanEkle("Yapılan çözüm", memoCozum, 70);
            AlanEkle("Duruş süresi", txtDurus);
            AlanEkle("Maliyet", txtMaliyet);
        }
    }

    private void AlanlariHazirla()
    {
        // Ekipman seçimi: açılan pencerede kod, ad ve lokasyonda arama yapılabilir.
        cmbEkipman.Properties.DisplayMember = nameof(Ekipman.KodVeAd);
        cmbEkipman.Properties.ValueMember = nameof(Ekipman.Id);
        cmbEkipman.Properties.NullText = "Ekipman seçiniz";
        cmbEkipman.Properties.PopupFormSize = new Size(620, 360);
        var gorunum = (GridView)cmbEkipman.Properties.PopupView;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.Columns.AddVisible(nameof(Ekipman.Kod), "Kod").Width = 80;
        gorunum.Columns.AddVisible(nameof(Ekipman.Ad), "Ekipman Adı").Width = 170;
        gorunum.Columns.AddVisible("Lokasyon.TamAd", "Lokasyon").Width = 260;
        gorunum.Columns.AddVisible(nameof(Ekipman.Durum), "Durum").Width = 90;
        gorunum.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is Enum deger)
                e.DisplayText = deger.GorunenAd();
        };

        txtBaslik.Properties.MaxLength = 150;
        txtBaslik.Properties.NullValuePrompt = "Ör. Hidrolik yağ kaçağı";
        EnumYardimcisi.Doldur<OncelikSeviyesi>(cmbOncelik.Properties.Items);
        TarihSaatAyarla(dtTarih);
        dtTarih.Properties.MaxValue = DateTime.Now.AddMinutes(5);
        memoAciklama.Properties.MaxLength = 2000;
        memoAciklama.Properties.NullValuePrompt = "Ne oldu, ne zaman fark edildi, makine çalışıyor mu?";
    }

    protected override async Task HazirlaAsync()
    {
        cmbEkipman.Properties.DataSource = await _ekipmanServisi.DetayliListeleAsync();

        cmbEkipman.EditValue = _kayit.EkipmanId > 0 ? _kayit.EkipmanId : null;
        txtBaslik.Text = _kayit.Baslik;
        cmbOncelik.EditValue = _kayit.Oncelik;
        dtTarih.DateTime = _kayit.ArizaTarihi;
        memoAciklama.Text = _kayit.Aciklama;

        if (_kayit.Id > 0)
        {
            // Kayıtlı arızanın ekipmanı değiştirilemez (ekipman durumları karışmasın diye).
            cmbEkipman.Properties.ReadOnly = true;
            txtDurum.Text = _kayit.Durum.GorunenAd();
            txtBildiren.Text = (await _kullaniciServisi.GetirAsync(_kayit.BildirenKullaniciId))?.AdSoyad;
            txtTeknisyen.Text = _kayit.AtananTeknisyenId is int teknisyenId
                ? (await _kullaniciServisi.GetirAsync(teknisyenId))?.AdSoyad
                : "Atanmadı";
            txtCozumTarihi.Text = _kayit.CozumTarihi?.ToString("dd.MM.yyyy HH:mm");
            memoCozum.Text = _kayit.CozumAciklamasi;
            txtDurus.Text = $"{_kayit.DurusSuresiSaat:0.#} saat";
            txtMaliyet.Text = _kayit.Maliyet.ToString("c0", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));
            foreach (var bilgi in new BaseEdit[] { txtDurum, txtBildiren, txtTeknisyen, txtCozumTarihi, memoCozum, txtDurus, txtMaliyet })
            {
                bilgi.Properties.ReadOnly = true;
                bilgi.TabStop = false;
            }
        }

        if (_sadeceGoruntule)
            SaltOkunurYap();
    }

    protected override async Task KaydetAsync()
    {
        _kayit.EkipmanId = cmbEkipman.EditValue as int? ?? 0;
        _kayit.Baslik = txtBaslik.Text;
        _kayit.Oncelik = (OncelikSeviyesi)cmbOncelik.EditValue;
        _kayit.ArizaTarihi = dtTarih.DateTime;
        _kayit.Aciklama = BosIseNull(memoAciklama.Text);

        if (_kayit.Id == 0)
        {
            _kayit.BildirenKullaniciId = Oturum.Ornek.AktifKullanici.Id;
            await _servis.EkleAsync(_kayit);
        }
        else
        {
            await _servis.GuncelleAsync(_kayit);
        }

        KaydedilenId = _kayit.Id;
    }
}
