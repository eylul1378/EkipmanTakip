using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Ana pencerenin altındaki durum çubuğu: veritabanı bağlantısı, giriş yapan kullanıcı,
/// giriş saati ve oturum süresi. Bilgiler yarım dakikada bir yenilenir.
/// </summary>
public class DurumCubugu : PanelControl
{
    private readonly SistemDurumuServisi _servis = new();
    private readonly LabelControl _lblVeritabani = Etiket(Ikonlar.Veritabani);
    private readonly LabelControl _lblBaglanti = Etiket(null);
    private readonly LabelControl _lblKullanici = Etiket(Ikonlar.Kullanici);
    private readonly LabelControl _lblOturum = Etiket(Ikonlar.Saat);
    private readonly LabelControl _lblSurum = Etiket(null);
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 30_000 };

    public DurumCubugu()
    {
        Dock = DockStyle.Bottom;
        BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        Height = (int)Math.Ceiling(WindowsFormsSettings.DefaultFont.GetHeight()) + 14;
        Padding = new Padding(12, 0, 12, 0);
        Appearance.BackColor = Renkler.Simdiki.Zemin;
        Appearance.Options.UseBackColor = true;

        _lblSurum.Appearance.ForeColor = Renkler.Simdiki.Silik;
        var surum = typeof(DurumCubugu).Assembly.GetName().Version;
        _lblSurum.Text = $"Ekipman Takip Sistemi  v{surum?.Major}.{surum?.Minor}";

        // Sola yaslanan kontrollerde en son eklenen en sola yerleşir; bu yüzden sağdan sola eklenir.
        _lblSurum.Dock = DockStyle.None; // sağdaki yeri OnLayout içinde verilir
        Controls.Add(_lblSurum);
        Controls.Add(_lblOturum);
        Controls.Add(Ayrac());
        Controls.Add(_lblKullanici);
        Controls.Add(Ayrac());
        Controls.Add(_lblBaglanti);
        Controls.Add(_lblVeritabani);

        _lblVeritabani.Text = _servis.VeritabaniBilgisi();
        _zamanlayici.Tick += async (_, _) => await GuncelleAsync();
    }

    protected override async void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (DesignMode)
            return;
        _zamanlayici.Start();
        await GuncelleAsync();
    }

    /// <summary>Oturum süresini ve veritabanı bağlantısını yeniler.</summary>
    public async Task GuncelleAsync()
    {
        var oturum = Oturum.Ornek;
        if (oturum.Kullanici is { } kullanici)
            _lblKullanici.Text = $"{kullanici.AdSoyad}  ({kullanici.Rol.GorunenAd()})";
        if (oturum.GirisZamani is { } giris)
        {
            var sure = DateTime.Now - giris;
            string sureMetni = sure.TotalHours >= 1 ? $"{(int)sure.TotalHours} sa {sure.Minutes} dk" : $"{sure.Minutes} dk";
            _lblOturum.Text = $"Giriş: {giris:HH:mm}   ·   Oturum süresi: {sureMetni}";
        }

        bool bagli = await _servis.BaglantiVarMiAsync();
        if (IsDisposed)
            return;
        _lblBaglanti.Text = bagli ? "●  Bağlı" : "●  Bağlantı yok";
        _lblBaglanti.Appearance.ForeColor = bagli ? Renkler.Simdiki.Yesil : Renkler.Simdiki.Kirmizi;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _zamanlayici.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Sürüm yazısı sağa yerleştirilir; dar pencerede diğer bilgilerin üstüne binmesin diye gizlenir.</summary>
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        bool sigiyor = _lblOturum.Right + _lblSurum.PreferredSize.Width + Padding.Horizontal < Width;
        _lblSurum.SetBounds(Width - Padding.Right - _lblSurum.Width, 0, _lblSurum.Width, Height);
        if (_lblSurum.Visible != sigiyor)
            _lblSurum.Visible = sigiyor;
    }

    private static LabelControl Etiket(string? ikon)
    {
        var etiket = new LabelControl
        {
            Dock = DockStyle.Left,
            AutoSizeMode = LabelAutoSizeMode.Horizontal,
            Padding = new Padding(4, 0, 4, 0),
        };
        etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        etiket.Appearance.ForeColor = Renkler.Simdiki.Soluk;
        if (ikon != null)
        {
            etiket.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
            etiket.ImageOptions.SvgImageSize = new Size(16, 16);
            etiket.ImageAlignToText = ImageAlignToText.LeftCenter;
            etiket.IndentBetweenImageAndText = 6;
        }
        return etiket;
    }

    private static LabelControl Ayrac()
    {
        var ayrac = new LabelControl { Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.Horizontal, Text = "|", Padding = new Padding(10, 0, 10, 0) };
        ayrac.Appearance.ForeColor = Renkler.Simdiki.Silik;
        return ayrac;
    }
}
