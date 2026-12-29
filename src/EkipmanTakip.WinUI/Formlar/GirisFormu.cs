using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Kullanıcı adı ve şifre ile giriş ekranı.
/// Üst üste 3 hatalı denemede giriş 30 saniye kilitlenir (kaba kuvvet denemelerine karşı).
/// </summary>
public partial class GirisFormu : XtraForm
{
    private const int AzamiHataliDeneme = 3;
    private static readonly TimeSpan KilitSuresi = TimeSpan.FromSeconds(30);

    private readonly KullaniciServisi _kullaniciServisi = new();
    private readonly KullaniciTercihleri _tercihler = KullaniciTercihleri.Yukle();
    private int _hataliDeneme;
    private DateTime? _kilitBitis;

    public GirisFormu()
    {
        InitializeComponent();
        var surum = typeof(GirisFormu).Assembly.GetName().Version;
        lblSurum.Text += $" • v{surum?.Major}.{surum?.Minor}";
        IconOptions.SvgImage = Ikonlar.Logo();
        ModernGorunum.BirincilDugme(btnGiris);
        AyarBaglantisiniEkle();
        TanitimPaneliniEkle();
        RenkleriUygula();
    }

    private void RenkleriUygula()
    {
        var r = Renkler.Simdiki;
        Appearance.BackColor = r.Kart;
        Appearance.Options.UseBackColor = true;
        lblAltBaslik.Appearance.ForeColor = lblSurum.Appearance.ForeColor = r.Soluk;
        lblHata.Appearance.ForeColor = r.KirmiziYazi;
    }

    /// <summary>Pencerenin sol yarısı: logo, programın adı ve neler yaptığı (renk geçişli zemin üstünde).</summary>
    private void TanitimPaneliniEkle()
    {
        var panel = new HtmlKutu { Name = "tanitim", Dock = DockStyle.Left, Width = lblBaslik.Left - 45, AutoScroll = false, Zemin = Renkler.Acik.Serit1, TabStop = false };
        string Madde(string ikon, string metin) => $"<div class='mad'><div class='mk'>{panel.Ikon(ikon, Color.White)}</div><div>{metin}</div></div>";
        double g = panel.Width / (double)TemaYoneticisi.EkranOlcegi, y = ClientSize.Height / (double)TemaYoneticisi.EkranOlcegi;
        string zemin = panel.Resim("gecis", () => MiniGrafik.RenkGecisi(g, y, 0, 0, 30, y - 60), "zm");
        panel.Yaz($"<div class='kok pn'>{zemin}<div class='ic'>{panel.Resim("logo", () => Ikonlar.Logo()!, "logo")}<div class='b'>Ekipman Takip Sistemi</div>" +
                  "<div class='ac'>Arıza risk değerlendirme ve bakım takip</div>" +
                  Madde(Ikonlar.Lokasyon, "Tesis planında riskli ekipmanları görün") +
                  Madde(Ikonlar.Pano, "Arızaları pano üzerinde yönetin") +
                  Madde(Ikonlar.YapayZeka, "Arızayı 30 gün önceden tahmin edin") + "</div></div>",
            """
            .pn{height:100%;color:#ffffff;}
            .zm{position:absolute;left:0px;top:0px;width:100%;height:100%;}
            .ic{padding:56px 34px 0px 34px;position:relative;}
            .logo{width:66px;height:66px;}
            .b{font-family:'~KalinTip';font-size:23px;margin-top:20px;}
            .ac{opacity:0.85;margin-top:4px;margin-bottom:34px;}
            .mad{display:flex;align-items:center;margin-bottom:14px;}
            .mk{display:flex;align-items:center;justify-content:center;width:34px;height:34px;margin-right:13px;border-radius:10px;background-color:rgba(255,255,255,0.18);}
            """);
        Controls.Add(panel);
    }

    /// <summary>"Hatırla" kutusunun sağına, veritabanı bağlantı penceresini açan küçük bir bağlantı eklenir.</summary>
    private void AyarBaglantisiniEkle()
    {
        var baglanti = new HyperlinkLabelControl
        {
            Name = "lnkVeritabani",
            Text = "Veritabanı ayarları",
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(txtSifre.Right - 150, chkHatirla.Top + 2),
            Size = new Size(150, chkHatirla.Height),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            TabStop = false,
        };
        baglanti.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        baglanti.Click += (_, _) => BaglantiAyarlariniAc(null);
        Controls.Add(baglanti);
    }

    /// <summary>
    /// Veritabanı Bağlantısı penceresini açar. Bilgiler kaydedilirse veritabanı hazırlığı yeni bilgilerle
    /// yeniden başlar. Pencere bir bağlantı hatası yüzünden açıldıysa kaydedince giriş kendiliğinden tekrar denenir.
    /// </summary>
    private void BaglantiAyarlariniAc(string? sorun)
    {
        using var form = new VeritabaniBaglantiFormu(sorun);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        VeritabaniHazirligi.YenidenBaslat();
        lblHata.Text = string.Empty;
        if (sorun != null)
            BeginInvoke(() => btnGiris.PerformClick());
    }

    private void GirisFormu_Load(object? sender, EventArgs e)
    {
        chkHatirla.Checked = _tercihler.KullaniciAdiniHatirla;
        if (_tercihler.KullaniciAdiniHatirla && !string.IsNullOrEmpty(_tercihler.SonKullaniciAdi))
        {
            txtKullaniciAdi.Text = _tercihler.SonKullaniciAdi;
            ActiveControl = txtSifre;
        }
        else
        {
            ActiveControl = txtKullaniciAdi;
        }
    }

    private async void btnGiris_Click(object? sender, EventArgs e)
    {
        if (_kilitBitis is { } bitis && bitis > DateTime.Now)
        {
            HataGoster($"Çok fazla hatalı deneme. {(int)Math.Ceiling((bitis - DateTime.Now).TotalSeconds)} saniye sonra tekrar deneyin.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrEmpty(txtSifre.Text))
        {
            HataGoster("Kullanıcı adı ve şifre boş bırakılamaz.");
            return;
        }

        MesgulModu(true);
        try
        {
            // Açılışta başlayan veritabanı hazırlığı henüz bitmediyse beklenir (genelde çoktan bitmiştir).
            if (!VeritabaniHazirligi.HazirMi)
                btnGiris.Text = "Veritabanı hazırlanıyor...";
            await VeritabaniHazirligi.BekleAsync();
            btnGiris.Text = "Giriş yapılıyor...";

            var kullanici = await _kullaniciServisi.GirisYapAsync(txtKullaniciAdi.Text, txtSifre.Text);
            if (kullanici == null)
            {
                HataliGiris();
                return;
            }

            Oturum.Ornek.Baslat(kullanici);
            TercihleriKaydet();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (HataYoneticisi.BaglantiHatasiMi(ex, out var sorun))
        {
            // Veritabanına bağlanılamadı: bilgiler düzeltilsin diye bağlantı penceresi açılır.
            MesgulModu(false);
            BaglantiAyarlariniAc(sorun);
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, this);
        }
        finally
        {
            if (!IsDisposed)
                MesgulModu(false);
        }
    }

    private void HataliGiris()
    {
        _hataliDeneme++;
        txtSifre.Text = string.Empty;
        txtSifre.Focus();

        if (_hataliDeneme >= AzamiHataliDeneme)
        {
            _hataliDeneme = 0;
            _kilitBitis = DateTime.Now.Add(KilitSuresi);
            HataGoster($"{AzamiHataliDeneme} kez hatalı giriş yapıldı. Giriş {KilitSuresi.TotalSeconds} saniye kilitlendi.");
        }
        else
        {
            HataGoster($"Kullanıcı adı veya şifre hatalı. (Kalan deneme: {AzamiHataliDeneme - _hataliDeneme})");
        }
    }

    private void TercihleriKaydet()
    {
        _tercihler.KullaniciAdiniHatirla = chkHatirla.Checked;
        _tercihler.SonKullaniciAdi = chkHatirla.Checked ? txtKullaniciAdi.Text.Trim().ToLowerInvariant() : null;
        _tercihler.Kaydet();
    }

    private void HataGoster(string mesaj) => lblHata.Text = mesaj;

    private void MesgulModu(bool mesgul)
    {
        btnGiris.Enabled = !mesgul;
        txtKullaniciAdi.Enabled = !mesgul;
        txtSifre.Enabled = !mesgul;
        btnGiris.Text = mesgul ? "Giriş yapılıyor..." : "Giriş Yap";
        UseWaitCursor = mesgul;
        if (mesgul)
            lblHata.Text = string.Empty;
    }
}
