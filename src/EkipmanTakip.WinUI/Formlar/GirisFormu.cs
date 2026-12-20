using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;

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
        svgLogo.SvgImage = Ikonlar.Logo();
        IconOptions.SvgImage = Ikonlar.Logo();
        ModernGorunum.BirincilDugme(btnGiris);
        AyarBaglantisiniEkle();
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
