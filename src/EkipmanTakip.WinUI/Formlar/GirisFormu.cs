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
