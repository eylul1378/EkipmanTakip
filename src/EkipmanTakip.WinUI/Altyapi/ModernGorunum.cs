using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Svg;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Tabloların, grafiklerin ve ana düğmelerin ortak görünüm ayarları: ferah satırlar, durumlar için renkli
/// rozetler, sade grafik eksenleri. Her ekran yüklenirken ModulKontrolu tarafından uygulanır.
/// </summary>
internal static class ModernGorunum
{
    // Rozet renkleri; açık ve koyu temanın kendi tonları kullanılır.
    private static Color Yesil => Renkler.Simdiki.Yesil;
    private static Color Kirmizi => Renkler.Simdiki.Kirmizi;
    private static Color Turuncu => Renkler.Simdiki.Turuncu;
    private static Color Sari => Renkler.Simdiki.Sari;
    private static Color Mavi => Renkler.Simdiki.Mavi;
    private static Color Gri => Renkler.Simdiki.Silik;
    private static Color Mor => Renkler.Simdiki.Vurgu;
    private static readonly Color Turkuaz = Color.FromArgb(13, 148, 136);

    // Aynı tabloya ayarların iki kez uygulanmaması için işaret.
    private static readonly ConditionalWeakTable<GridView, object> Uygulananlar = new();

    /// <summary>Verilen kontrolün içindeki tüm tablolara ortak görünümü uygular.</summary>
    public static void Uygula(Control kok)
    {
        foreach (var tablo in TumKontroller(kok).OfType<GridControl>())
            foreach (var gorunum in tablo.ViewCollection.OfType<GridView>())
                Tablo(gorunum);
    }

    /// <summary>Grafiklerin çerçevesi, eksen çizgileri ve çentikleri kaldırılır; yalnız ince yatay çizgiler kalır.</summary>
    public static void Grafik(ChartControl grafik)
    {
        var r = Renkler.Simdiki;
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.BackColor = r.Kart;
        grafik.AppearanceNameSerializable = string.Empty;
        foreach (Series seri in grafik.Series)
        {
            // Dilimleri ayrı renkte olan halka grafiğin rengi veriden gelir.
            if (seri.View is not PieSeriesViewBase)
                seri.View.Color = r.Vurgu;
        }
        grafik.Legend.BackColor = r.Kart;
        grafik.Legend.TextColor = r.Yazi;
        grafik.Legend.Border.Visibility = DefaultBoolean.False;
        if (grafik.Diagram is not XYDiagram diyagram)
            return;
        diyagram.DefaultPane.BorderVisible = false;
        diyagram.DefaultPane.BackColor = r.Kart;
        foreach (var eksen in new AxisBase[] { diyagram.AxisX, diyagram.AxisY })
        {
            if (eksen is not Axis2D e)
                continue;
            e.Tickmarks.Visible = false;
            e.Tickmarks.MinorVisible = false;
            e.Color = r.Kart;
            e.Label.TextColor = r.Silik;
            e.GridLines.Color = r.Ayrac;
            e.InterlacedColor = r.Kart;
        }
        diyagram.AxisY.Interlaced = false;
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

        var r = Renkler.Simdiki;
        gorunum.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.EnableAppearanceEvenRow = false;
        gorunum.OptionsView.EnableAppearanceOddRow = false;
        gorunum.FocusRectStyle = DrawFocusRectStyle.None;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.RowHeight = (int)Math.Ceiling(WindowsFormsSettings.DefaultFont.GetHeight() * 2.5f);
        gorunum.ColumnPanelRowHeight = (int)Math.Ceiling(WindowsFormsSettings.DefaultFont.GetHeight() * 2.4f);
        var baslik = gorunum.Appearance.HeaderPanel;
        baslik.Font = new Font(Renkler.KalinYaziTipi, TemaYoneticisi.Yazi(9.25f));
        baslik.ForeColor = r.Soluk;
        baslik.BackColor = r.Kart;
        baslik.Options.UseForeColor = baslik.Options.UseBackColor = true;
        gorunum.Appearance.HorzLine.BackColor = r.Ayrac;
        gorunum.Appearance.Empty.BackColor = r.Kart;
        gorunum.Appearance.Row.BackColor = r.Kart;
        gorunum.Appearance.Row.ForeColor = r.Yazi;
        // Seçili satır açık mor; tablo odakta olmasa da aynı renkte kalır.
        foreach (var secili in new[] { gorunum.Appearance.FocusedRow, gorunum.Appearance.HideSelectionRow, gorunum.Appearance.SelectedRow })
        {
            secili.BackColor = r.VurguZemin;
            secili.ForeColor = r.Yazi;
            secili.Options.UseBackColor = secili.Options.UseForeColor = true;
        }

        // Sütun başlıkları düz çizilir: zemin, yazı, sıralama işareti ve altta ince çizgi.
        gorunum.CustomDrawColumnHeader += (_, e) =>
        {
            if (e.Column == null)
                return;
            e.Cache.FillRectangle(r.Kart, e.Bounds);
            e.Cache.FillRectangle(r.Ayrac, new Rectangle(e.Bounds.X, e.Bounds.Bottom - 1, e.Bounds.Width, 1));
            BaslikYazisiniCiz(e);
            // Sıralama oku ve süzgeç düğmesi; çizim alanı (Cache) verilmeden çizilirse hata oluşur.
            e.Info.InnerElements.DrawObjects(e.Info, e.Cache, Point.Empty);
            e.Handled = true;
        };
        gorunum.CustomDrawCell += (_, e) =>
        {
            if (e.RowHandle < 0 || e.Column == null)
                return;
            Color? renk = e.CellValue is Enum deger ? EnumRengi(deger) : null;
            if (renk == null && ozelRenk != null && gorunum.GetRow(e.RowHandle) is { } satir)
                renk = ozelRenk(satir, e.Column.FieldName);
            if (renk is { } r && !string.IsNullOrEmpty(e.DisplayText))
                RozetCiz(e, r);
            else if (!e.Handled && SayiSonuBoslugu(e.Column) is > 0 and var bosluk)
                SayiCiz(e, bosluk);
        };
    }

    /// <summary>
    /// Sütun başlığını yazar. Filtre ve sıralama simgeleri yazıya ayrılan yeri daraltır; yazı sığmazsa baş harfleri
    /// kaybolmasın diye soldan başlar ve sonu "..." ile kısalır.
    /// </summary>
    private static void BaslikYazisiniCiz(ColumnHeaderCustomDrawEventArgs e)
    {
        var yazi = e.Info.Appearance;
        var alan = e.Info.CaptionRect;
        // Yazı, sağdaki ilk simgeye kadar olan yerin tamamını kullanır (simgenin çevresindeki boşluk dahil).
        int sag = e.Bounds.Right - TemaYoneticisi.Px(8);
        foreach (DrawElementInfo simge in e.Info.InnerElements)
        {
            if (simge.Visible && simge.ElementInfo.Bounds.Width > 0)
                sag = Math.Min(sag, simge.ElementInfo.Bounds.Left + TemaYoneticisi.Px(5));
        }
        alan.Width = Math.Max(alan.Width, sag - alan.X) - SayiSonuBoslugu(e.Column);
        bool sigiyor = e.Cache.CalcTextSize(e.Info.Caption, yazi.GetFont()).Width <= alan.Width + 1;
        using var bicim = new StringFormat(StringFormatFlags.NoWrap)
        {
            Alignment = sigiyor && yazi.TextOptions.HAlignment == HorzAlignment.Far ? StringAlignment.Far : StringAlignment.Near,
            LineAlignment = StringAlignment.Center,
            Trimming = sigiyor ? StringTrimming.None : StringTrimming.EllipsisCharacter,
        };
        e.Cache.DrawString(e.Info.Caption, yazi.GetFont(), yazi.GetForeColor(), alan, bicim);
    }

    /// <summary>Sağa yaslı sayı sütunu, sonraki yazı sütunuyla dip dibe durmasın diye sağında boşluk bırakır.</summary>
    public static void SagindaBoslukBirak(GridColumn sutun) => sutun.Tag = SagiBos;

    private static readonly object SagiBos = new();

    /// <summary>Sütunun sağında bırakılan boşluk; istenmediyse 0.</summary>
    public static int SayiSonuBoslugu(GridColumn? sutun) => sutun?.Tag == SagiBos ? TemaYoneticisi.Px(28) : 0;

    /// <summary>Sayıyı, sağında boşluk bırakarak yazar.</summary>
    private static void SayiCiz(RowCellCustomDrawEventArgs e, int bosluk)
    {
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        using var bicim = new StringFormat(StringFormatFlags.NoWrap)
        {
            Alignment = StringAlignment.Far,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
        };
        var alan = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width - bosluk - TemaYoneticisi.Px(8), e.Bounds.Height);
        e.Cache.DrawString(e.DisplayText, e.Appearance.GetFont(), e.Appearance.GetForeColor(), alan, bicim);
        e.Handled = true;
    }

    /// <summary>Sütun başlığının, filtre simgesi de görünürken kesilmeden sığacağı en az genişlik.</summary>
    public static int BaslikGenisligi(Graphics g, string baslik, Font font)
        => DevExpress.Utils.Text.TextUtils.GetStringSize(g, baslik, font).Width + TemaYoneticisi.Px(39);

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
        var olcu = Size.Ceiling(e.Cache.CalcTextSize(metin, font));
        int yukseklik = Math.Min(e.Bounds.Height - 6, olcu.Height + TemaYoneticisi.Px(5));
        int genislik = Math.Min(e.Bounds.Width - 8, olcu.Width + TemaYoneticisi.Px(18));
        if (genislik <= 0 || yukseklik <= 0)
            return;
        var kutu = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - yukseklik) / 2, genislik, yukseklik);

        // DevExpress'in kendi çizim yöntemleri kullanılır; kart paneller içindeki tablolarda da düzgün görünür.
        var eskiYumusatma = e.Cache.SmoothingMode;
        e.Cache.SmoothingMode = SmoothingMode.AntiAlias;
        e.Cache.FillRoundedRectangle(Color.FromArgb(koyu ? 70 : 34, renk), kutu, new CornerRadius(yukseklik / 2));
        e.Cache.SmoothingMode = eskiYumusatma;

        var yaziRengi = koyu ? Karistir(renk, Color.White, 0.4f) : Karistir(renk, Color.Black, 0.22f);
        using var bicim = new StringFormat(StringFormatFlags.NoWrap)
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
        };
        e.Cache.DrawString(metin, font, yaziRengi, kutu, bicim);
        e.Handled = true;
    }

    /// <summary>Hücreye, oran (0-1) kadar dolu renkli bir çubuk ve sağına değerini çizer (risk puanı, arıza olasılığı).</summary>
    public static void CubukCiz(RowCellCustomDrawEventArgs e, double oran, Color renk, string metin)
    {
        var r = Renkler.Simdiki;
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        int bosluk = TemaYoneticisi.Px(6), sayiAlani = TemaYoneticisi.Px(40), kalinlik = TemaYoneticisi.Px(6);
        var cubuk = new Rectangle(e.Bounds.X + bosluk, e.Bounds.Y + (e.Bounds.Height - kalinlik) / 2,
                                  Math.Min(TemaYoneticisi.Px(70), e.Bounds.Width - sayiAlani - 2 * bosluk), kalinlik);
        if (cubuk.Width > kalinlik)
        {
            var kose = new CornerRadius(kalinlik / 2);
            var eski = e.Cache.SmoothingMode;
            e.Cache.SmoothingMode = SmoothingMode.AntiAlias;
            e.Cache.FillRoundedRectangle(r.Kenar, cubuk, kose);
            int dolu = Math.Clamp((int)(cubuk.Width * oran), kalinlik, cubuk.Width);
            e.Cache.FillRoundedRectangle(renk, new Rectangle(cubuk.Location, new Size(dolu, kalinlik)), kose);
            e.Cache.SmoothingMode = eski;
        }
        using var bicim = new StringFormat(StringFormatFlags.NoWrap) { LineAlignment = StringAlignment.Center };
        e.Cache.DrawString(metin, e.Appearance.GetFont(), r.Yazi, new Rectangle(cubuk.Right + bosluk, e.Bounds.Y, sayiAlani, e.Bounds.Height), bicim);
        e.Handled = true;
    }

    /// <summary>
    /// Hücreye iki satır yazar: üstte kalın ana bilgi, altta soluk ek bilgi. Simge verilirse solda açık renkli bir
    /// kutunun içinde gösterilir (ekipman listesinde risk renginde altıgen).
    /// </summary>
    public static void IkiSatirCiz(RowCellCustomDrawEventArgs e, string ust, string alt, Font kalinYazi, SvgImage? simge = null, Color? kutuRengi = null)
    {
        var r = Renkler.Simdiki;
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        int x = e.Bounds.X + TemaYoneticisi.Px(6);
        if (simge != null)
        {
            int kutu = TemaYoneticisi.Px(36), resim = TemaYoneticisi.Px(22);
            var alan = new Rectangle(x, e.Bounds.Y + (e.Bounds.Height - kutu) / 2, kutu, kutu);
            var eski = e.Cache.SmoothingMode;
            e.Cache.SmoothingMode = SmoothingMode.AntiAlias;
            e.Cache.FillRoundedRectangle(kutuRengi ?? r.VurguZemin, alan, new CornerRadius(TemaYoneticisi.Px(11)));
            e.Cache.SmoothingMode = eski;
            e.Cache.DrawSvgImage(simge, new Rectangle(alan.X + (kutu - resim) / 2, alan.Y + (kutu - resim) / 2, resim, resim), null);
            x = alan.Right + TemaYoneticisi.Px(11);
        }

        var altYazi = e.Appearance.GetFont();
        int ustBoy = (int)Math.Ceiling(e.Cache.CalcTextSize("Ğy", kalinYazi).Height), altBoy = (int)Math.Ceiling(e.Cache.CalcTextSize("Ğy", altYazi).Height);
        int y = e.Bounds.Y + (e.Bounds.Height - ustBoy - altBoy) / 2, genislik = e.Bounds.Right - x - TemaYoneticisi.Px(4);
        if (genislik > 0)
        {
            using var bicim = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter };
            e.Cache.DrawString(ust, kalinYazi, e.Appearance.ForeColor, new Rectangle(x, y, genislik, ustBoy), bicim);
            e.Cache.DrawString(alt, altYazi, r.Soluk, new Rectangle(x, y + ustBoy, genislik, altBoy), bicim);
        }
        e.Handled = true;
    }

    /// <summary>Formun ana düğmesi (Kaydet, Giriş Yap) temanın vurgu rengiyle doldurulur.</summary>
    public static void BirincilDugme(SimpleButton dugme)
    {
        var r = Renkler.Simdiki;
        foreach (var (gorunum, zemin) in new[] { (dugme.Appearance, r.Vurgu), (dugme.AppearanceHovered, r.VurguUzerinde), (dugme.AppearancePressed, r.VurguUzerinde) })
        {
            gorunum.BackColor = zemin;
            gorunum.ForeColor = r.VurguYazi;
            gorunum.Options.UseBackColor = gorunum.Options.UseForeColor = true;
        }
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
