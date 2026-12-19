using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Kayıt ekleme / düzenleme pencerelerinin ortak temel sınıfı.
/// Kaydet ve İptal düğmeleri, hata gösterimi ve alanların yerleşimi burada;
/// alt sınıflar alanlarını ekler, verileri yükler (HazirlaAsync) ve kaydeder (KaydetAsync).
/// </summary>
public partial class KayitFormu : XtraForm
{
    public KayitFormu()
    {
        InitializeComponent();
        ModernGorunum.BirincilDugme(btnKaydet); // ana işlem düğmesi vurgu renginde
    }

    /// <summary>Kaydedilen kaydın Id'si: liste ekranı kaydı bu Id ile seçer.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int KaydedilenId { get; protected set; }

    /// <summary>Form açılırken çağrılır: açılır listelerin verileri ve kaydın değerleri yüklenir.</summary>
    protected virtual Task HazirlaAsync() => Task.CompletedTask;

    /// <summary>Kaydet düğmesine basılınca çağrılır. Hata fırlatırsa form kapanmaz.</summary>
    protected virtual Task KaydetAsync() => Task.CompletedTask;

    /// <summary>Forma etiketli bir alan ekler. Alanlar eklendikleri sırayla alt alta dizilir.</summary>
    protected T AlanEkle<T>(string etiket, T editor, int yukseklik = 0) where T : Control
    {
        // Erişilebilir ad: ekran okuyucular ve otomatik testler alanı bu adla bulur.
        editor.AccessibleName = etiket.TrimEnd(' ', '*');
        var oge = layoutKok.AddItem(etiket, editor);
        if (yukseklik > 0)
        {
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, yukseklik);
            oge.MaxSize = new Size(0, yukseklik);
        }
        return editor;
    }

    /// <summary>Tarih alanını tarih + saat girilecek şekilde ayarlar (ör. 14.12.2026 16:30).</summary>
    protected static void TarihSaatAyarla(DateEdit tarih)
    {
        tarih.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
        tarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        tarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        tarih.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        tarih.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
        tarih.Properties.MaskSettings.Configure<DevExpress.XtraEditors.Mask.MaskSettings.DateTime>(
            m => m.MaskExpression = "dd.MM.yyyy HH:mm");
        tarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
    }

    /// <summary>Formu sadece görüntüleme moduna alır: alanlar değiştirilemez, Kaydet gizlenir.</summary>
    protected void SaltOkunurYap()
    {
        foreach (Control kontrol in layout.Controls)
        {
            if (kontrol is BaseEdit alan)
                alan.Properties.ReadOnly = true;
        }
        btnKaydet.Visible = false;
        btnIptal.Text = "Kapat";
    }

    /// <summary>Boş bırakılan metin alanları veritabanına null olarak yazılır.</summary>
    protected static string? BosIseNull(string? metin)
        => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();

    private async void KayitFormu_Load(object? sender, EventArgs e)
    {
        // Formun yüksekliği eklenen alanlara göre ayarlanır.
        layoutKok.AddItem(new EmptySpaceItem());
        ClientSize = new Size(ClientSize.Width, layoutKok.MinSize.Height + pnlAlt.Height + 8);

        try
        {
            await HazirlaAsync();
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, this);
            Close();
        }
    }

    private async void btnKaydet_Click(object? sender, EventArgs e)
    {
        btnKaydet.Enabled = false;
        try
        {
            await KaydetAsync();
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            // Doğrulama hataları madde madde gösterilir, kullanıcı düzeltip tekrar kaydedebilir.
            HataYoneticisi.Goster(ex, this);
        }
        finally
        {
            btnKaydet.Enabled = true;
        }
    }
}
