using DevExpress.XtraEditors;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Context;
using Npgsql;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// PostgreSQL bağlantı bilgilerinin girildiği pencere. Program kurulduğu bilgisayarda veritabanına
/// bağlanamazsa kendiliğinden açılır; giriş ekranındaki "Veritabanı ayarları" bağlantısından da açılabilir.
/// "Bağlantıyı Dene" bilgileri kaydetmeden dener; "Kaydet" bilgileri kullanıcının ayar dosyasına yazar.
/// </summary>
public class VeritabaniBaglantiFormu : KayitFormu
{
    private readonly TextEdit txtSunucu = new() { Name = "txtSunucu" };
    private readonly SpinEdit spnPort = new() { Name = "spnPort" };
    private readonly TextEdit txtVeritabani = new() { Name = "txtVeritabani" };
    private readonly TextEdit txtKullanici = new() { Name = "txtKullanici" };
    private readonly TextEdit txtSifre = new() { Name = "txtSifre" };
    private readonly LabelControl lblSonuc;
    private readonly SimpleButton btnDene;

    /// <param name="sorun">Pencere bir bağlantı hatası yüzünden açıldıysa üstte gösterilecek açıklama.</param>
    public VeritabaniBaglantiFormu(string? sorun = null)
    {
        Text = "Veritabanı Bağlantısı";
        if (sorun != null && !Application.OpenForms.Cast<Form>().Any(f => f.Visible))
        {
            // Program açılırken (henüz başka pencere yokken) gösteriliyorsa görev çubuğunda görünsün, ekranın ortasında açılsın.
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen;
            IconOptions.SvgImage = Altyapi.Ikonlar.Logo();
        }
        ClientSize = new Size(520, ClientSize.Height);

        BilgiYazisiEkle(sorun == null
            ? "Programın kullanacağı PostgreSQL sunucusunun bilgilerini girin. Veritabanı yoksa ilk girişte örnek verilerle birlikte oluşturulur."
            : $"<b>{sorun}</b><br>Bağlantı bilgilerini kontrol edip kaydedin.");

        AlanlariHazirla();
        AlanEkle("Sunucu *", txtSunucu);
        AlanEkle("Port *", spnPort);
        AlanEkle("Veritabanı *", txtVeritabani);
        AlanEkle("Kullanıcı *", txtKullanici);
        AlanEkle("Şifre", txtSifre);
        lblSonuc = BilgiYazisiEkle(string.Empty, 48);
        lblSonuc.Name = "lblSonuc";

        btnDene = SolDugmeEkle("Bağlantıyı Dene");
        btnDene.Name = "btnDene";
        btnDene.Click += async (_, _) => await DeneAsync();
    }

    private void AlanlariHazirla()
    {
        txtSunucu.Properties.NullValuePrompt = "Ör. localhost";
        spnPort.Properties.IsFloatValue = false;
        spnPort.Properties.MinValue = 1;
        spnPort.Properties.MaxValue = 65535;
        // Port binlik ayırıcı olmadan yazılır (5.432 değil 5432).
        spnPort.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnPort.Properties.DisplayFormat.FormatString = "0";
        spnPort.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnPort.Properties.EditFormat.FormatString = "0";
        spnPort.Properties.MaskSettings.Configure<DevExpress.XtraEditors.Mask.MaskSettings.Numeric>(m => m.MaskExpression = "d");
        txtSifre.Properties.UseSystemPasswordChar = true;
        txtSifre.Properties.NullValuePrompt = "PostgreSQL kurulurken belirlenen şifre";
    }

    protected override Task HazirlaAsync()
    {
        var bilgi = new NpgsqlConnectionStringBuilder(VeritabaniAyarlari.MevcutVeyaVarsayilan());
        txtSunucu.Text = bilgi.Host;
        spnPort.Value = bilgi.Port;
        txtVeritabani.Text = bilgi.Database;
        txtKullanici.Text = bilgi.Username;
        txtSifre.Text = bilgi.Password;
        ActiveControl = string.IsNullOrEmpty(bilgi.Password) ? txtSifre : btnDene;
        return Task.CompletedTask;
    }

    /// <summary>Alanlardaki bilgilerden bağlantı cümlesi oluşturur; zorunlu alan boşsa uyarır.</summary>
    private string BaglantiCumlesi()
    {
        var eksikler = new List<string>();
        if (string.IsNullOrWhiteSpace(txtSunucu.Text)) eksikler.Add("Sunucu boş bırakılamaz.");
        if (string.IsNullOrWhiteSpace(txtVeritabani.Text)) eksikler.Add("Veritabanı adı boş bırakılamaz.");
        if (string.IsNullOrWhiteSpace(txtKullanici.Text)) eksikler.Add("Kullanıcı adı boş bırakılamaz.");
        if (eksikler.Count > 0)
            throw new DogrulamaHatasi(eksikler);

        return new NpgsqlConnectionStringBuilder
        {
            Host = txtSunucu.Text.Trim(),
            Port = (int)spnPort.Value,
            Database = txtVeritabani.Text.Trim(),
            Username = txtKullanici.Text.Trim(),
            Password = string.IsNullOrEmpty(txtSifre.Text) ? null : txtSifre.Text,
        }.ConnectionString;
    }

    /// <summary>Bağlantıyı dener ve sonucu pencerenin altında yeşil / kırmızı yazıyla gösterir.</summary>
    private async Task<bool> DeneAsync()
    {
        string baglanti;
        try
        {
            baglanti = BaglantiCumlesi();
        }
        catch (DogrulamaHatasi hata)
        {
            SonucGoster(false, string.Join(" ", hata.Hatalar));
            return false;
        }

        btnDene.Enabled = false;
        UseWaitCursor = true;
        lblSonuc.Text = "Bağlanılıyor...";
        try
        {
            var sorun = await VeritabaniAyarlari.BaglantiyiDeneAsync(baglanti);
            SonucGoster(sorun == null, sorun ?? "Bağlantı başarılı.");
            return sorun == null;
        }
        finally
        {
            if (!IsDisposed)
            {
                btnDene.Enabled = true;
                UseWaitCursor = false;
            }
        }
    }

    private void SonucGoster(bool basarili, string mesaj)
    {
        if (IsDisposed)
            return;
        lblSonuc.Text = basarili
            ? $"<color=22,163,74><b>✔</b></color> {mesaj}"
            : $"<color=220,38,38><b>✖</b></color> {mesaj}";
    }

    protected override async Task KaydetAsync()
    {
        var baglanti = BaglantiCumlesi();
        if (!await DeneAsync())
        {
            var cevap = XtraMessageBox.Show(this,
                "Bu bilgilerle veritabanına bağlanılamadı. Yine de kaydedilsin mi?\n\n" +
                "(Örneğin PostgreSQL servisi daha sonra başlatılacaksa kaydedebilirsiniz.)",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes)
                throw new OperationCanceledException();
        }
        VeritabaniAyarlari.Kaydet(baglanti);
    }
}
