using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Ekranların yerleşimi değişmeden daha çağdaş görünmesi için ortak görünüm ayarları:
/// tek satırlık sade komut şeridi, ferah tablolar, durumlar için renkli rozetler, kart görünümlü paneller
/// ve vurgu renkli ana düğmeler. Her ekran yüklenirken ModulKontrolu tarafından uygulanır.
/// </summary>
internal static class ModernGorunum
{
    // Rozet renkleri (yeşil, kırmızı, turuncu, sarı, mavi, gri, mor, turkuaz).
    private static readonly Color Yesil = Color.FromArgb(22, 163, 74);
    private static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
    private static readonly Color Turuncu = Color.FromArgb(234, 88, 12);
    private static readonly Color Sari = Color.FromArgb(202, 138, 4);
    private static readonly Color Mavi = Color.FromArgb(37, 99, 235);
    private static readonly Color Gri = Color.FromArgb(107, 114, 128);
    private static readonly Color Mor = Color.FromArgb(124, 58, 237);
    private static readonly Color Turkuaz = Color.FromArgb(13, 148, 136);

    // Aynı tabloya ayarların iki kez uygulanmaması için işaret.
    private static readonly ConditionalWeakTable<GridView, object> Uygulananlar = new();

    /// <summary>Verilen kontrol ve içindeki tüm şerit, tablo ve panellere modern görünümü uygular.</summary>
    public static void Uygula(Control kok)
    {
        foreach (var kontrol in TumKontroller(kok))
        {
            switch (kontrol)
            {
                case RibbonControl serit:
                    Serit(serit);
                    break;
                case GridControl tablo:
                    foreach (var gorunum in tablo.ViewCollection.OfType<GridView>())
                        Tablo(gorunum);
                    break;
                case GroupControl panel:
                    panel.GroupStyle = GroupStyle.Card;
                    break;
            }
        }
    }

    /// <summary>
    /// Office 2010 tarzı iri simgeli şerit yerine, Office 365'teki gibi tek satırlık sade komut şeridi:
    /// düğmeler küçük simge + yazı olarak yan yana durur, grup adları görünmez.
    /// </summary>
    public static void Serit(RibbonControl serit)
    {
        serit.RibbonStyle = RibbonControlStyle.Office365;
        serit.CommandLayout = CommandLayout.Simplified;
        serit.ShowPageHeadersMode = ShowPageHeadersMode.Hide;
        serit.AllowMinimizeRibbon = false;
        serit.ShowExpandCollapseButton = DefaultBoolean.False;
        serit.ShowDisplayOptionsMenuButton = DefaultBoolean.False;
        serit.ShowMoreCommandsButton = DefaultBoolean.False;
        serit.DrawGroupsBorderMode = DefaultBoolean.False;

        // Sade şeritte düğmeler simge + yazı olarak görünsün (yalnız simge anlaşılmıyor).
        foreach (BarItem oge in serit.Items)
        {
            if (oge is BarButtonItem or BarCheckItem or BarSubItem or BarEditItem)
                oge.RibbonStyle = RibbonItemStyles.SmallWithText;
        }
    }

    /// <summary>
    /// Tablo görünümü: dikey çizgiler ve satır göstergesi kalkar, satırlar yükselir, seçili satır tümüyle vurgulanır.
    /// Enum değerli hücreler (durum, öncelik, kritiklik, seviye, rol) renkli rozet olarak çizilir.
    /// </summary>
    /// <param name="ozelRenk">Enum olmayan bir hücre için rozet rengi (satır, alan adı → renk; rozet yoksa null).</param>
    public static void Tablo(GridView gorunum, Func<object, string, Color?>? ozelRenk = null)
    {
        if (Uygulananlar.TryGetValue(gorunum, out _))
            return;
        Uygulananlar.Add(gorunum, new object());

        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.EnableAppearanceEvenRow = false;
        gorunum.OptionsView.EnableAppearanceOddRow = false;
        gorunum.FocusRectStyle = DrawFocusRectStyle.None;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.RowHeight = (int)Math.Ceiling(WindowsFormsSettings.DefaultFont.GetHeight() * 2.1f);
        gorunum.ColumnPanelRowHeight = (int)Math.Ceiling(WindowsFormsSettings.DefaultFont.GetHeight() * 2.2f);
        gorunum.Appearance.HeaderPanel.FontStyleDelta = FontStyle.Bold;

        gorunum.CustomDrawCell += (_, e) =>
        {
            if (e.RowHandle < 0 || e.Column == null)
                return;
            Color? renk = e.CellValue is Enum deger ? EnumRengi(deger) : null;
            if (renk == null && ozelRenk != null && gorunum.GetRow(e.RowHandle) is { } satir)
                renk = ozelRenk(satir, e.Column.FieldName);
            if (renk is { } r && !string.IsNullOrEmpty(e.DisplayText))
                RozetCiz(e, r);
        };
    }

    /// <summary>Durum bilgisi taşıyan enum değerinin rozet rengi.</summary>
    public static Color? EnumRengi(Enum deger) => deger switch
    {
        EkipmanDurumu.Calisiyor => Yesil,
        EkipmanDurumu.Arizali => Kirmizi,
        EkipmanDurumu.Bakimda => Turuncu,
        EkipmanDurumu.HizmetDisi => Gri,

        ArizaDurumu.Acik => Kirmizi,
        ArizaDurumu.MudahaleEdiliyor => Mavi,
        ArizaDurumu.ParcaBekleniyor => Turuncu,
        ArizaDurumu.Cozuldu => Yesil,
        ArizaDurumu.Iptal => Gri,

        OncelikSeviyesi.Dusuk => Gri,
        OncelikSeviyesi.Normal => Mavi,
        OncelikSeviyesi.Yuksek => Turuncu,
        OncelikSeviyesi.Acil => Kirmizi,

        KritiklikSeviyesi.CokDusuk => Gri,
        KritiklikSeviyesi.Dusuk => Yesil,
        KritiklikSeviyesi.Orta => Sari,
        KritiklikSeviyesi.Yuksek => Turuncu,
        KritiklikSeviyesi.CokYuksek => Kirmizi,

        RiskSeviyesi.Dusuk => Yesil,
        RiskSeviyesi.Orta => Sari,
        RiskSeviyesi.Yuksek => Turuncu,
        RiskSeviyesi.Kritik => Kirmizi,

        KullaniciRolu.Yonetici => Mor,
        KullaniciRolu.Teknisyen => Mavi,
        KullaniciRolu.Operator => Turkuaz,

        BakimTuru => Turkuaz,
        _ => null,
    };

    /// <summary>Risk seviyesinin rozet rengi (YZ tahmin seviyesi gibi yazıyla gelen seviyeler için).</summary>
    public static Color SeviyeRengi(RiskSeviyesi seviye) => EnumRengi(seviye)!.Value;

    public static Color KirmiziRenk => Kirmizi;
    public static Color TuruncuRenk => Turuncu;
    public static Color YesilRenk => Yesil;

    /// <summary>Hücreyi normal zeminiyle çizer, yazıyı açık renkli, yuvarlak köşeli bir rozetin içine koyar.</summary>
    private static void RozetCiz(RowCellCustomDrawEventArgs e, Color renk)
    {
        string metin = e.DisplayText;
        // Hücre zemini (seçili satırsa seçim rengi) elle boyanır; varsayılan çizim bazı tablolarda rozetin üstüne basıyor.
        e.Appearance.FillRectangle(e.Cache, e.Bounds);

        bool koyu = TemaYoneticisi.KoyuMu;
        var font = e.Appearance.GetFont();
        var olcu = TextRenderer.MeasureText(metin, font);
        int yukseklik = Math.Min(e.Bounds.Height - 6, olcu.Height + 6);
        int genislik = Math.Min(e.Bounds.Width - 8, olcu.Width + 14);
        if (genislik <= 0 || yukseklik <= 0)
            return;
        var kutu = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - yukseklik) / 2, genislik, yukseklik);

        // DevExpress'in kendi çizim yöntemleri kullanılır; kart paneller içindeki tablolarda da düzgün görünür.
        var eskiYumusatma = e.Cache.SmoothingMode;
        e.Cache.SmoothingMode = SmoothingMode.AntiAlias;
        e.Cache.FillRoundedRectangle(Color.FromArgb(koyu ? 70 : 34, renk), kutu, new CornerRadius(yukseklik / 2));
        e.Cache.SmoothingMode = eskiYumusatma;

        var yaziRengi = koyu ? Karistir(renk, Color.White, 0.45f) : Karistir(renk, Color.Black, 0.15f);
        using var bicim = new StringFormat(StringFormatFlags.NoWrap)
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
        };
        e.Cache.DrawString(metin, font, yaziRengi, kutu, bicim);
        e.Handled = true;
    }

    /// <summary>Formun ana düğmesi (Kaydet, Giriş Yap) temanın vurgu rengiyle doldurulur.</summary>
    public static void BirincilDugme(SimpleButton dugme)
    {
        dugme.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        dugme.Appearance.ForeColor = Color.White;
        dugme.Appearance.Options.UseBackColor = true;
        dugme.Appearance.Options.UseForeColor = true;
    }

    /// <summary>Yuvarlak köşeli dikdörtgen yolu (kartlar ve rozetler için).</summary>
    public static GraphicsPath YuvarlakKose(Rectangle r, int yaricap)
    {
        int cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    public static Color Karistir(Color a, Color b, float oran) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * oran), (int)(a.G + (b.G - a.G) * oran), (int)(a.B + (b.B - a.B) * oran));

    private static IEnumerable<Control> TumKontroller(Control kok)
    {
        foreach (Control alt in kok.Controls)
        {
            yield return alt;
            foreach (var torun in TumKontroller(alt))
                yield return torun;
        }
    }
}
