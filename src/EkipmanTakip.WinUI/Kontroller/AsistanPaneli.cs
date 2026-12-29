using System.Text.RegularExpressions;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Ana pencerenin sağındaki sohbet paneli. Sorular bilgisayardaki yerel dil modeline (Ollama) gider;
/// cevap yazılırken parça parça görünür. Hazır soru düğmeleri sunum sırasında hızlı deneme sağlar.
/// </summary>
public class AsistanPaneli : XtraUserControl
{
    private static readonly string[] HazirSorular =
    {
        "En riskli 5 ekipman hangisi?",
        "Geciken bakımlar neler?",
        "Açık arızaları özetle",
        "Bu ekranda neler yapabilirim?",
    };

    private readonly AsistanServisi _asistan = new();
    private readonly Func<string?> _aktifEkran;
    private CancellationTokenSource? _iptal;

    private readonly PanelControl pnlUst = new() { Dock = DockStyle.Top, Height = 62, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
    private readonly LabelControl lblBaslik = new() { Text = "Asistan" };
    private readonly LabelControl lblDurum = new() { Name = "lblAsistanDurumu" };
    private readonly SimpleButton btnTemizle = new() { Name = "btnYeniSohbet", ToolTip = "Yeni sohbet" };
    private readonly SimpleButton btnKapat = new() { Name = "btnAsistaniKapat", ToolTip = "Kapat" };
    // Mesajlar alt alta dizilir (konumları Yerlestir() hesaplar).
    private readonly XtraScrollableControl akis = new() { Name = "sohbetAkisi", Dock = DockStyle.Fill };
    private const int Kenar = 10, Aralik = 8;
    private readonly PanelControl pnlAlt = new() { Dock = DockStyle.Bottom, Height = 92, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, Padding = new Padding(8, 6, 8, 8) };
    private readonly MemoEdit txtSoru = new() { Name = "txtSoru", Dock = DockStyle.Fill };
    private readonly PanelControl bosluk = new() { Dock = DockStyle.Right, Width = 6, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
    private readonly SimpleButton btnGonder = new() { Name = "btnGonder", Text = "Gönder", Dock = DockStyle.Right, Width = 80 };

    /// <summary>Panel kapatma düğmesine basılınca.</summary>
    public event EventHandler? KapatIstendi;

    public AsistanPaneli(Func<string?> aktifEkran)
    {
        _aktifEkran = aktifEkran;

        // Üst şerit: başlık, durum, yeni sohbet ve kapat düğmeleri
        lblDurum.Appearance.ForeColor = Renkler.Simdiki.Silik;
        foreach (var (dugme, ikon) in new[] { (btnTemizle, Ikonlar.Yenile), (btnKapat, Ikonlar.Kapat) })
        {
            dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
            dugme.ImageOptions.SvgImageSize = new Size(16, 16);
            dugme.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            dugme.Size = new Size(30, 30);
            dugme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }
        btnKapat.Location = new Point(pnlUst.Width - 36, 10);
        btnTemizle.Location = new Point(pnlUst.Width - 68, 10);
        pnlUst.Controls.AddRange(new Control[] { lblBaslik, lblDurum, btnTemizle, btnKapat });
        btnKapat.Click += (_, _) => KapatIstendi?.Invoke(this, EventArgs.Empty);
        btnTemizle.Click += (_, _) => YeniSohbet();

        // Alt şerit: soru kutusu ve Gönder
        txtSoru.Properties.NullValuePrompt = "Sorunuzu yazın (Enter: gönder)";
        txtSoru.Properties.ScrollBars = ScrollBars.None;
        txtSoru.KeyDown += SoruKutusuTusBasildi;
        ModernGorunum.BirincilDugme(btnGonder);
        btnGonder.Click += async (_, _) => await GonderVeyaDurdurAsync();
        pnlAlt.Controls.AddRange(new Control[] { txtSoru, bosluk, btnGonder });

        akis.Resize += (_, _) => Yerlestir();
        akis.Scroll += (_, _) => akis.Invalidate(true);

        Controls.Add(akis);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);

        GorunumuYenile();
        YeniSohbet();
    }

    /// <summary>Paneli seçili temanın renkleri ve yazı boyutuyla düzenler; biri değişince yeniden çağrılır, sohbet silinmez.</summary>
    public void GorunumuYenile()
    {
        var r = Renkler.Simdiki;
        Width = TemaYoneticisi.Px(320);
        lblBaslik.Appearance.Font = new Font(Renkler.KalinYaziTipi, TemaYoneticisi.Yazi(13f));
        lblBaslik.Location = new Point(10, 4);
        lblDurum.Location = new Point(12, 4 + lblBaslik.PreferredSize.Height);
        pnlUst.Height = lblDurum.Top + lblDurum.PreferredSize.Height + 12;
        pnlAlt.Height = TemaYoneticisi.Px(74);
        btnGonder.Width = TemaYoneticisi.Px(64);
        bosluk.Appearance.BackColor = r.Kart;
        bosluk.Appearance.Options.UseBackColor = true;
        Appearance.BackColor = r.Kart;
        Appearance.Options.UseBackColor = true;
        foreach (var panel in new[] { pnlUst, pnlAlt })
        {
            panel.Appearance.BackColor = r.Kart;
            panel.Appearance.Options.UseBackColor = true;
        }
        akis.Appearance.BackColor = r.Kart;
        akis.Appearance.Options.UseBackColor = true;
        btnTemizle.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Yenile);
        btnKapat.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kapat);
        foreach (var balon in akis.Controls.OfType<LabelControl>())
            BalonuBoya(balon);
        Yerlestir();
    }

    /// <summary>Kullanıcının mesajı mor, asistanın cevabı açık gri balonda görünür.</summary>
    private static void BalonuBoya(LabelControl balon)
    {
        var r = Renkler.Simdiki;
        bool kullanici = balon.Tag is true;
        balon.Appearance.BackColor = kullanici ? r.Vurgu : r.IcKart;
        balon.Appearance.ForeColor = kullanici ? r.VurguYazi : r.Yazi;
        balon.Appearance.Options.UseBackColor = balon.Appearance.Options.UseForeColor = true;
    }

    /// <summary>Panel ilk açıldığında Ollama'yı başlatır ve modeli belleğe alır.</summary>
    public async Task HazirlaAsync()
    {
        if (_asistan.Durum == AsistanDurumu.Hazir)
            return;
        DurumuGoster(AsistanDurumu.Hazirlaniyor);
        DurumuGoster(await _asistan.HazirlaAsync());
    }

    public void SoruKutusunaOdaklan() => txtSoru.Focus();

    private void DurumuGoster(AsistanDurumu durum)
    {
        lblDurum.Text = durum == AsistanDurumu.Hazir
            ? $"Yerel model: {_asistan.Model} · internet gerekmez"
            : AsistanServisi.DurumMesaji(durum);
        lblDurum.Appearance.ForeColor = durum is AsistanDurumu.Hazir or AsistanDurumu.Hazirlaniyor
            ? Renkler.Simdiki.Silik
            : Renkler.Simdiki.KirmiziYazi;
    }

    private void YeniSohbet()
    {
        _iptal?.Cancel();
        _asistan.Temizle();
        Kaldir(akis.Controls.Cast<Control>());

        BalonEkle("Merhaba! Ekipmanlar, arızalar, bakımlar ve riskler hakkında sorabilir ya da programın " +
                  "nasıl kullanılacağını öğrenebilirsiniz. Cevaplar veritabanındaki güncel kayıtlara dayanır.", kullanici: false);
        foreach (var soru in HazirSorular)
        {
            var dugme = new SimpleButton { Text = soru, AutoSize = true, Padding = new Padding(8, 3, 8, 3), Name = "hazirSoru" };
            dugme.Click += async (_, _) => { txtSoru.Text = soru; await GonderVeyaDurdurAsync(); };
            akis.Controls.Add(dugme);
        }
        Yerlestir();
    }

    private static void Kaldir(IEnumerable<Control> kontroller)
    {
        foreach (var kontrol in kontroller.ToList())
            kontrol.Dispose();
    }

    private async void SoruKutusuTusBasildi(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await GonderVeyaDurdurAsync();
        }
    }

    private async Task GonderVeyaDurdurAsync()
    {
        if (_iptal != null) // cevap yazılıyorsa düğme "Durdur" olarak çalışır
        {
            _iptal.Cancel();
            return;
        }
        var soru = txtSoru.Text.Trim();
        if (soru.Length == 0)
            return;

        txtSoru.Text = string.Empty;
        Kaldir(akis.Controls.OfType<SimpleButton>()); // ilk sorudan sonra hazır sorular kalkar
        BalonEkle(soru, kullanici: true);
        var cevapBalonu = BalonEkle("Düşünüyor...", kullanici: false);
        var yazilan = string.Empty;

        _iptal = new CancellationTokenSource();
        btnGonder.Text = "Durdur";
        try
        {
            await HazirlaAsync();
            await _asistan.SorAsync(soru, _aktifEkran(), parca =>
            {
                yazilan += parca;
                BalonMetniniAyarla(cevapBalonu, yazilan);
                AltaKaydir();
            }, _iptal.Token);
            if (yazilan.Length == 0)
                BalonMetniniAyarla(cevapBalonu, "(Cevap gelmedi.)");
        }
        catch (OperationCanceledException)
        {
            BalonMetniniAyarla(cevapBalonu, yazilan + " …(durduruldu)");
        }
        catch (Exception ex)
        {
            DurumuGoster(_asistan.Durum);
            BalonMetniniAyarla(cevapBalonu, "Cevap alınamadı: " + ex.Message);
            cevapBalonu.Appearance.ForeColor = Renkler.Simdiki.KirmiziYazi;
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
            btnGonder.Text = "Gönder";
            AltaKaydir();
            txtSoru.Focus();
        }
    }

    // ---- Mesaj balonları ----

    private LabelControl BalonEkle(string metin, bool kullanici)
    {
        var balon = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            AllowHtmlString = true,
            Padding = new Padding(10, 7, 10, 7),
            Tag = kullanici,
            Name = kullanici ? "kullaniciMesaji" : "asistanMesaji",
        };
        balon.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        BalonuBoya(balon);
        BalonMetniniAyarla(balon, metin);
        balon.SizeChanged += (_, _) => Yerlestir(); // cevap uzadıkça alttakiler kayar
        akis.Controls.Add(balon);
        Yerlestir();
        AltaKaydir();
        return balon;
    }

    private bool _yerlesiyor;

    /// <summary>
    /// Mesajları alt alta dizer. Kullanıcı mesajları sağa yaslanır ve alanın 4/5'i genişliğindedir,
    /// asistan mesajları tam genişliktedir.
    /// </summary>
    private void Yerlestir()
    {
        if (_yerlesiyor)
            return;
        _yerlesiyor = true;
        try
        {
            int alan = akis.ClientSize.Width - 2 * Kenar - SystemInformation.VerticalScrollBarWidth;
            if (alan < 100)
                return;
            int y = Kenar + akis.AutoScrollPosition.Y;
            foreach (Control c in akis.Controls)
            {
                int x = Kenar;
                if (c is LabelControl balon)
                {
                    bool kullanici = balon.Tag is true;
                    int genislik = kullanici ? alan * 4 / 5 : alan;
                    if (balon.Width != genislik)
                        balon.Width = genislik; // yükseklik yazıya göre kendiliğinden ayarlanır
                    if (kullanici)
                        x = Kenar + alan - genislik;
                }
                c.Location = new Point(x, y);
                y += c.Height + Aralik;
            }
        }
        finally
        {
            _yerlesiyor = false;
        }
    }

    private static void BalonMetniniAyarla(LabelControl balon, string metin) => balon.Text = BasitBicimlendir(metin);

    /// <summary>Modelin yazdığı basit biçimleri (**kalın**, madde işaretleri) etikette gösterilecek hale getirir.</summary>
    private static string BasitBicimlendir(string metin)
    {
        // "<" ve ">" etiket sanılmasın diye benzer işaretlerle değiştirilir.
        var s = metin.Trim().Replace("<", "‹").Replace(">", "›");
        s = Regex.Replace(s, @"\*\*(.+?)\*\*", "<b>$1</b>");
        s = Regex.Replace(s, @"(?m)^\s*[\*\-]\s+", "• ");
        s = Regex.Replace(s, @"(?m)^#{1,4}\s*(.+)$", "<b>$1</b>");
        return s.Replace("\r", string.Empty).Replace("\n", "<br>");
    }

    private void AltaKaydir()
    {
        if (akis.Controls.Count > 0)
            akis.ScrollControlIntoView(akis.Controls[^1]);
        // Görünen alanın altında eklenen balon, kayarak ekrana girince kendiliğinden boyanmaz; hepsi yeniden çizdirilir.
        akis.Invalidate(true);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _iptal?.Cancel();
        base.Dispose(disposing);
    }
}
