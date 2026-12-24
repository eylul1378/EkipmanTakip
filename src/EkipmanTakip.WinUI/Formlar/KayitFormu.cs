using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using EkipmanTakip.Business.Dogrulama;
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
        btnKaydet.Appearance.Font = new Font(Renkler.KalinYaziTipi, TemaYoneticisi.Yazi(9.75f));
        layout.AllowCustomization = false; // sağ tıkla alanların yeri değiştirilemesin

        // Alanlar beyaz (koyu temada koyu) kart zemininde, düğmeler altta ayrı bir şeritte durur.
        var r = Renkler.Simdiki;
        Appearance.BackColor = r.Kart;
        Appearance.Options.UseBackColor = true;
        pnlAlt.Appearance.BackColor = r.Zemin;
        pnlAlt.Appearance.Options.UseBackColor = true;
        layoutKok.AppearanceItemCaption.ForeColor = r.MenuYazi;
        layoutKok.AppearanceItemCaption.Options.UseForeColor = true;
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

    /// <summary>Alt çubuğun soluna, Kaydet / İptal'den ayrı bir düğme ekler (ör. "Bağlantıyı Dene").</summary>
    protected SimpleButton SolDugmeEkle(string metin, int genislik = 150)
    {
        var dugme = new SimpleButton
        {
            Text = metin,
            Location = new Point(14, btnIptal.Top),
            Size = new Size(genislik, btnIptal.Height),
            Anchor = AnchorStyles.Top | AnchorStyles.Left,
        };
        pnlAlt.Controls.Add(dugme);
        return dugme;
    }

    /// <summary>Etiketi olmayan, formun tamamı genişliğinde bir bilgi yazısı ekler (ör. açıklama veya sonuç).</summary>
    protected LabelControl BilgiYazisiEkle(string metin, int yukseklik = 0)
    {
        var yazi = new LabelControl
        {
            Text = metin,
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
        };
        yazi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        var oge = layoutKok.AddItem(string.Empty, yazi);
        oge.TextVisible = false;
        if (yukseklik > 0)
        {
            // Sonradan yazılacak uzun mesajlar için yer önceden ayrılır (pencere boyu değişmesin).
            yazi.AutoSizeMode = LabelAutoSizeMode.None;
            yazi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            oge.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, yukseklik);
            oge.MaxSize = new Size(0, yukseklik);
        }
        return yazi;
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

    /// <summary>
    /// Açılır listeden seçilen değeri verir. Liste boşaltılmışsa (Ctrl+Del ile) program hata vermez,
    /// kullanıcıya "seçilmelidir" uyarısı gösterilir.
    /// </summary>
    protected static T SeciliDeger<T>(BaseEdit liste, string alanAdi) where T : struct, Enum
        => liste.EditValue is T deger ? deger : throw new DogrulamaHatasi($"{alanAdi} seçilmelidir.");

    /// <summary>Boş bırakılan metin alanları veritabanına null olarak yazılır.</summary>
    protected static string? BosIseNull(string? metin)
        => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();

    private async void KayitFormu_Load(object? sender, EventArgs e)
    {
        // Formun yüksekliği eklenen alanlara göre ayarlanır.
        layoutKok.AddItem(new EmptySpaceItem());
        ClientSize = new Size(ClientSize.Width, layoutKok.MinSize.Height + pnlAlt.Height + 8);
        EkranaYerlestir();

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

    /// <summary>
    /// Pencere, onu açan pencerenin ortasına alınır ama görev çubuğunun altına veya ekran dışına taşmaz.
    /// Ekrandan uzunsa (ör. çok büyük yazı boyutu) kısaltılır; alanlar o zaman kaydırılarak görülür.
    /// </summary>
    private void EkranaYerlestir()
    {
        var alan = Screen.FromControl(Owner ?? this).WorkingArea;
        if (Height > alan.Height)
            Height = alan.Height;
        var orta = Owner is { WindowState: not FormWindowState.Minimized } ? Owner.Bounds : alan;
        Location = new Point(
            Math.Clamp(orta.X + (orta.Width - Width) / 2, alan.X, Math.Max(alan.X, alan.Right - Width)),
            Math.Clamp(orta.Y + (orta.Height - Height) / 2, alan.Y, alan.Bottom - Height));
    }

    private async void btnKaydet_Click(object? sender, EventArgs e)
    {
        btnKaydet.Enabled = false;
        try
        {
            await KaydetAsync();
            DialogResult = DialogResult.OK;
        }
        catch (OperationCanceledException)
        {
            // Kullanıcı kaydetmekten vazgeçti (ör. onay sorusuna "Hayır" dedi); form açık kalır.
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
