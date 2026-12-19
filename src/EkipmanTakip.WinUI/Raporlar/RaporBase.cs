using System.Collections;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting.Drawing;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Raporlar;

/// <summary>Rapor tablosundaki bir sütun.</summary>
/// <param name="Baslik">Sütun başlığı.</param>
/// <param name="Alan">Satır nesnesindeki özellik adı.</param>
/// <param name="Oran">Sütunun göreli genişliği.</param>
/// <param name="Bicim">Biçim, ör. "{0:dd.MM.yyyy}".</param>
/// <param name="Hizalama">Sayılar sağa, yazılar sola yaslanır.</param>
/// <param name="ArkaPlan">Hücre değerine göre arka plan rengi (ör. risk seviyesi).</param>
public record RaporSutunu(string Baslik, string Alan, float Oran, string? Bicim = null,
                          TextAlignment Hizalama = TextAlignment.MiddleLeft, Func<object?, Color?>? ArkaPlan = null);

/// <summary>
/// Tüm raporların ortak tabanı (Template Method deseni). Sayfa düzeni, başlık, sayfa altı ve
/// özet kutusu / tablo / grafik gibi yapı taşları burada; her rapor sadece içeriğini yazar.
/// </summary>
public abstract class RaporBase : XtraReport
{
    protected static readonly Color AnaRenk = Color.FromArgb(31, 78, 121);
    protected static readonly Color AcikRenk = Color.FromArgb(234, 241, 248);
    protected const string Yazi = "Segoe UI";

    private readonly ReportHeaderBand _ust = new() { HeightF = 0 };
    private int _seviye;

    /// <summary>Rapor başlığı (ör. "Arıza ve Maliyet Raporu").</summary>
    public abstract string RaporAdi { get; }

    /// <summary>Başlığın altındaki açıklama (ör. tarih aralığı).</summary>
    protected virtual string AltBaslik => string.Empty;

    /// <summary>PDF kaydedilirken önerilen dosya adı.</summary>
    public virtual string DosyaAdi => $"{RaporAdi} {DateTime.Now:yyyy-MM-dd}";

    protected RaporBase()
    {
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(45, 45, 40, 50);
        Font = new DXFont(Yazi, 8.5f);
        Bands.AddRange(new Band[] { new TopMarginBand { HeightF = 40 }, new DetailBand { HeightF = 0 }, _ust, new BottomMarginBand { HeightF = 50 } });
        DisplayName = GetType().Name;
    }

    /// <summary>Raporu oluşturur: başlık → içerik → sayfa altı (adımların sırası burada sabittir).</summary>
    public void Hazirla()
    {
        DisplayName = DosyaAdi;
        float y = 0;
        BaslikOlustur(ref y);
        IcerikOlustur(_ust, ref y);
        _ust.HeightF = y;
        SayfaAltiOlustur();
    }

    /// <summary>Alt sınıflar raporun içeriğini buraya yazar.</summary>
    protected abstract void IcerikOlustur(Band ust, ref float y);

    protected float Genislik => PageWidth - Margins.Left - Margins.Right;

    private void BaslikOlustur(ref float y)
    {
        // Solda programın logosu, yanında program adı ve rapor adı.
        const float logo = 54, bosluk = 64;
        if (Ikonlar.Logo() is { } svg)
            _ust.Controls.Add(new XRPictureBox
            {
                BoundsF = new RectangleF(0, y + 1, logo, logo),
                ImageSource = new ImageSource(svg),
                Sizing = ImageSizeMode.ZoomImage,
            });
        _ust.Controls.Add(Etiket("EKİPMAN TAKİP SİSTEMİ", bosluk, y, Genislik / 2 - bosluk, 18, 8, true, AnaRenk));
        _ust.Controls.Add(Etiket($"Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm}", Genislik / 2, y, Genislik / 2, 18, 8,
                                 renk: Color.Gray, hizalama: TextAlignment.MiddleRight));
        y += 20;
        _ust.Controls.Add(Etiket(RaporAdi, bosluk, y, Genislik - bosluk, 34, 18, true, AnaRenk));
        y += 38;
        if (!string.IsNullOrEmpty(AltBaslik))
        {
            _ust.Controls.Add(Etiket(AltBaslik, 0, y, Genislik, 20, 10, renk: Color.DimGray));
            y += 22;
        }
        _ust.Controls.Add(new XRLine { BoundsF = new RectangleF(0, y, Genislik, 4), ForeColor = AnaRenk, LineWidth = 2 });
        y += 14;
    }

    private void SayfaAltiOlustur()
    {
        var alt = Bands.OfType<BottomMarginBand>().Single();
        var kullanici = Oturum.Ornek.Kullanici?.AdSoyad ?? "-";
        alt.Controls.Add(Etiket($"{RaporAdi} · Hazırlayan: {kullanici}", 0, 12, Genislik * 0.7f, 18, 7.5f, renk: Color.Gray));
        alt.Controls.Add(new XRPageInfo
        {
            BoundsF = new RectangleF(Genislik * 0.7f, 12, Genislik * 0.3f, 18),
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.MiddleRight,
            Font = new DXFont(Yazi, 7.5f),
            ForeColor = Color.Gray,
        });
    }

    // ---- Yapı taşları ----

    protected static XRLabel Etiket(string metin, float x, float y, float genislik, float yukseklik, float boyut = 8.5f,
                                    bool kalin = false, Color? renk = null, TextAlignment hizalama = TextAlignment.MiddleLeft)
        => new()
        {
            Text = metin,
            BoundsF = new RectangleF(x, y, genislik, yukseklik),
            Font = new DXFont(Yazi, boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            ForeColor = renk ?? Color.Black,
            TextAlignment = hizalama,
            Padding = new PaddingInfo(2, 2, 0, 0),
            WordWrap = true,
        };

    /// <summary>Bölüm başlığı (koyu, altı çizili).</summary>
    protected void BolumBasligi(Band band, ref float y, string metin)
    {
        y += 6;
        band.Controls.Add(Etiket(metin, 0, y, Genislik, 22, 11, true, AnaRenk));
        y += 22;
        band.Controls.Add(new XRLine { BoundsF = new RectangleF(0, y, Genislik, 2), ForeColor = Color.Silver });
        y += 6;
    }

    /// <summary>Yan yana özet kutuları: üstte büyük değer, altında açıklama.</summary>
    protected void OzetKutulari(Band band, ref float y, params (string Deger, string Aciklama)[] kutular)
    {
        const float aralik = 8, yukseklik = 52;
        float genislik = (Genislik - aralik * (kutular.Length - 1)) / kutular.Length;
        for (int i = 0; i < kutular.Length; i++)
        {
            var panel = new XRPanel
            {
                BoundsF = new RectangleF(i * (genislik + aralik), y, genislik, yukseklik),
                BackColor = AcikRenk,
                Borders = BorderSide.Left,
                BorderColor = AnaRenk,
                BorderWidth = 3,
            };
            // Uzun değerler (ör. büyük tutarlar) kutuya tek satırda sığsın diye yazı küçülür.
            var deger = kutular[i].Deger;
            float boyut = deger.Length <= 8 ? 14 : deger.Length <= 10 ? 12.5f : 11;
            var degerEtiketi = Etiket(deger, 6, 4, genislik - 8, 26, boyut, true, AnaRenk);
            degerEtiketi.WordWrap = false;
            panel.Controls.Add(degerEtiketi);
            panel.Controls.Add(Etiket(kutular[i].Aciklama, 6, 30, genislik - 8, 18, 7.5f, renk: Color.DimGray));
            band.Controls.Add(panel);
        }
        y += yukseklik + 10;
    }

    /// <summary>Düz yazı paragrafı (yüksekliği yazıya göre uzar).</summary>
    protected void Paragraf(Band band, ref float y, string metin, float yukseklik = 18)
    {
        var etiket = Etiket(metin, 0, y, Genislik, yukseklik);
        etiket.CanGrow = true;
        etiket.TextAlignment = TextAlignment.TopLeft;
        band.Controls.Add(etiket);
        y += yukseklik + 4;
    }

    /// <summary>Çubuk grafik (yatay); veri listesindeki argüman ve değer alanlarıyla.</summary>
    protected void CubukGrafik(Band band, ref float y, IList veri, string argumanAlani, string degerAlani,
                               float yukseklik = 190, Func<string, Color>? renk = null)
    {
        var grafik = new XRChart
        {
            BoundsF = new RectangleF(0, y, Genislik, yukseklik),
            DataSource = veri,
            BorderColor = Color.Transparent,
        };
        var seri = new Series("Değer", ViewType.Bar)
        {
            ArgumentDataMember = argumanAlani,
            ArgumentScaleType = ScaleType.Qualitative,
            LabelsVisibility = DefaultBoolean.True,
        };
        seri.ValueDataMembers.AddRange(degerAlani);
        ((SideBySideBarSeriesView)seri.View).Color = AnaRenk;
        if (renk != null)
            grafik.CustomDrawSeriesPoint += (_, e) => e.SeriesDrawOptions.Color = renk(e.SeriesPoint.Argument);
        grafik.Series.Add(seri);
        grafik.Legend.Visibility = DefaultBoolean.False;

        var diyagram = (XYDiagram)grafik.Diagram;
        diyagram.Rotated = true;
        diyagram.AxisX.Reverse = true; // ilk satır en üstte
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
        diyagram.AxisY.GridLines.Visible = false;
        diyagram.AxisY.Visibility = DefaultBoolean.False;
        band.Controls.Add(grafik);
        y += yukseklik + 6;
    }

    /// <summary>
    /// Listeyi tablo olarak ekler. Her tablo ayrı bir alt rapor bandıdır; başlık satırı her sayfada tekrarlanır.
    /// Liste boşsa "Kayıt yok" yazılır.
    /// </summary>
    protected void Tablo(string baslik, IList liste, params RaporSutunu[] sutunlar)
    {
        var bolum = new DetailReportBand { Level = _seviye++, DataSource = liste };
        Bands.Add(bolum);

        float y = 0;
        var bolumUst = new GroupHeaderBand { RepeatEveryPage = true };
        bolum.Bands.Add(bolumUst);
        BolumBasligi(bolumUst, ref y, $"{baslik} ({liste.Count})");
        if (liste.Count == 0)
        {
            bolumUst.Controls.Add(Etiket("Bu bölüm için kayıt yok.", 0, y, Genislik, 20, renk: Color.Gray));
            bolumUst.HeightF = y + 24;
            return;
        }

        float toplam = sutunlar.Sum(s => s.Oran);
        var baslikTablosu = new XRTable { BoundsF = new RectangleF(0, y, Genislik, 22) };
        var baslikSatiri = new XRTableRow();
        foreach (var s in sutunlar)
            baslikSatiri.Cells.Add(new XRTableCell
            {
                Text = s.Baslik,
                WidthF = Genislik * s.Oran / toplam,
                Font = new DXFont(Yazi, 8, DXFontStyle.Bold),
                ForeColor = Color.White,
                BackColor = AnaRenk,
                TextAlignment = s.Hizalama,
                Padding = new PaddingInfo(4, 4, 0, 0),
            });
        baslikTablosu.Rows.Add(baslikSatiri);
        bolumUst.Controls.Add(baslikTablosu);
        bolumUst.HeightF = y + 22;

        var detay = new DetailBand { HeightF = 20 };
        bolum.Bands.Add(detay);
        var tablo = new XRTable { BoundsF = new RectangleF(0, 0, Genislik, 20), OddStyleName = "Tek" };
        var satir = new XRTableRow();
        foreach (var s in sutunlar)
        {
            var hucre = new XRTableCell
            {
                WidthF = Genislik * s.Oran / toplam,
                TextAlignment = s.Hizalama,
                Padding = new PaddingInfo(4, 4, 1, 1),
                Borders = BorderSide.Bottom,
                BorderColor = Color.Gainsboro,
                CanGrow = true,
                TextFormatString = s.Bicim,
            };
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{s.Alan}]"));
            if (s.ArkaPlan != null)
            {
                var renkVer = s.ArkaPlan;
                var alan = s.Alan;
                hucre.BeforePrint += (_, _) =>
                {
                    var renk = renkVer(bolum.GetCurrentColumnValue(alan));
                    hucre.BackColor = renk ?? Color.Transparent;
                    hucre.ForeColor = renk.HasValue ? Color.White : Color.Black;
                };
            }
            satir.Cells.Add(hucre);
        }
        tablo.Rows.Add(satir);
        detay.Controls.Add(tablo);

        if (StyleSheet["Tek"] == null)
            StyleSheet.Add(new XRControlStyle { Name = "Tek", BackColor = Color.FromArgb(247, 249, 252) });

        // Tablolar arasında biraz boşluk.
        bolum.Bands.Add(new GroupFooterBand { HeightF = 12 });
    }
}
