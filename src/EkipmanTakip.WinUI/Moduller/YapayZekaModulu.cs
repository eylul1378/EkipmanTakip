using System.Collections;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Business.YapayZeka;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Yapay zeka (ML.NET) arıza tahmini. Solda her ekipmanın önümüzdeki 30 gün içinde arıza yapma
/// olasılığı (en olası en üstte), sağda modelin başarısı ve en çok dikkate aldığı özellikler.
/// "Modeli Yeniden Eğit" güncel kayıtlarla modeli baştan eğitir.
/// </summary>
public class YapayZekaModulu : ListeModulu
{
    private static readonly string[] Seviyeler = { "Çok yüksek", "Yüksek", "Orta", "Düşük" };

    private readonly ArizaTahminServisi _servis = new();
    private readonly ImageComboBoxEdit cmbSeviye = new() { Name = "cmbTahminSeviyesi" };

    private readonly PanelControl pnlSag = new() { Dock = DockStyle.Right, Width = TemaYoneticisi.Px(350), BorderStyle = BorderStyles.NoBorder, Padding = new Padding(TemaYoneticisi.Px(14), 0, 0, 0) };
    private readonly HtmlKart basariKarti = new() { Name = "modelBasarisi", Dock = DockStyle.Fill };
    private readonly PanelControl pnlBasari = new() { Dock = DockStyle.Top, Height = TemaYoneticisi.Px(300), BorderStyle = BorderStyles.NoBorder, Padding = new Padding(0, 0, 0, TemaYoneticisi.Px(14)) };
    private readonly KartPanel grpOnem = new() { Dock = DockStyle.Fill, Text = "Modelin en çok dikkate aldığı bilgiler" };
    private readonly ChartControl grafikOnem = new() { Name = "grafikOzellikOnemi", Dock = DockStyle.Fill };

    public YapayZekaModulu()
    {
        foreach (var seviye in Seviyeler)
            cmbSeviye.Properties.Items.Add(new ImageComboBoxItem(seviye, seviye));
        FiltreEkle(cmbSeviye, "Tüm tahminler", 200);

        sayfaBasligi.Ekle(new Komut("Modeli yeniden eğit", Ikonlar.YapayZeka, ModeliEgitAsync, KomutTuru.Birincil));

        pnlBasari.Controls.Add(basariKarti);
        OnemGrafiginiHazirla();
        pnlSag.Controls.Add(grpOnem);
        pnlSag.Controls.Add(pnlBasari);
        // Büyük yazıda veya alçak pencerede grafiğe okunacak yer kalmıyorsa grafik gizlenir.
        pnlSag.SizeChanged += (_, _) => grpOnem.Visible = pnlSag.Height - pnlBasari.Height >= TemaYoneticisi.Px(150);
        Controls.Add(pnlSag);
        Controls.SetChildIndex(pnlSag, 1); // tablonun sağına, arama kutusunun altına
        gridView.CustomDrawCell += OlasiligiCiz;
    }

    private void OlasiligiCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column?.FieldName == nameof(ArizaTahmini.OlasilikYuzde) && gridView.GetRow(e.RowHandle) is ArizaTahmini t)
            ModernGorunum.CubukCiz(e, t.Olasilik, ModernGorunum.SeviyeRengi(SeviyeKarsiligi(t.TahminSeviyesi)), $"%{t.OlasilikYuzde}");
    }

    public override string Baslik => "Yapay zeka tahmini";

    protected override Yetki DuzenlemeYetkisi => Yetki.YapayZeka;

    protected override bool SilinebilirMi => false;

    // Tahminler elle eklenmez.
    protected override bool KayitIslemleriVar => false;

    // ---- Liste ----

    protected override async Task<IList> VerileriGetirAsync()
    {
        var tahminler = await _servis.TahminleriGetirAsync();
        if (!IsDisposed && _servis.Basari is { } basari)
            BasariyiGoster(basari);
        return cmbSeviye.EditValue is string seviye
            ? tahminler.Where(t => t.TahminSeviyesi == seviye).ToList()
            : tahminler;
    }

    protected override string OzetYazisi(IList liste) => $"{liste.Count} ekipmanın önümüzdeki 30 gün içinde arıza yapma olasılığı";

    protected override void SutunlariOlustur()
    {
        SutunEkle("Ekipman.Kod", "Ekipman").MinWidth = 85;
        SutunEkle("Ekipman.Ad", "Ekipman Adı").MinWidth = 135;
        SutunEkle("Ekipman.Kategori.Ad", "Kategori").MinWidth = 105;

        // Olasılık 0-100 arası bir çubukla gösterilir (bkz. OlasiligiCiz).
        SutunEkle(nameof(ArizaTahmini.OlasilikYuzde), "Olasılık").MinWidth = 125;
        gridView.Columns[nameof(ArizaTahmini.OlasilikYuzde)].ToolTip = "Ekipmanın önümüzdeki 30 gün içinde arıza yapma olasılığı";

        SutunEkle(nameof(ArizaTahmini.TahminSeviyesi), "Tahmin").MinWidth = 110;
        SutunEkle(nameof(ArizaTahmini.RiskSeviyesi), "FMEA").MinWidth = 80;
        SayiSutunuEkle(nameof(ArizaTahmini.Son3AyAriza), "Son 3 Ay", "0 'arıza'").MinWidth = 85;
        SayiSutunuEkle(nameof(ArizaTahmini.Son12AyAriza), "Son 12 Ay", "0 'arıza'").MinWidth = 90;
        SayiSutunuEkle(nameof(ArizaTahmini.BakimGecikmesi), "Gecikme", "0 'gün'").MinWidth = 80;
        SayiSutunuEkle(nameof(ArizaTahmini.BakimUyumu), "Uyum", "P0").MinWidth = 65;
        SadeceDosyada(SayiSutunuEkle(nameof(ArizaTahmini.Yas), "Yaş", "0.0 'yıl'")); // ekrana sığmıyor, dosyada yer alır
    }

    /// <summary>Tahmin seviyesi ("Çok yüksek", "Yüksek"...) risk ekranıyla aynı renklerde rozet olarak gösterilir.</summary>
    protected override Color? RozetRengi(object satir, string alan)
        => satir is ArizaTahmini t && alan == nameof(ArizaTahmini.TahminSeviyesi)
            ? ModernGorunum.SeviyeRengi(SeviyeKarsiligi(t.TahminSeviyesi))
            : null;

    private static RiskSeviyesi SeviyeKarsiligi(string tahminSeviyesi) => tahminSeviyesi switch
    {
        "Çok yüksek" => RiskSeviyesi.Kritik,
        "Yüksek" => RiskSeviyesi.Yuksek,
        "Orta" => RiskSeviyesi.Orta,
        _ => RiskSeviyesi.Dusuk,
    };

    private async Task ModeliEgitAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var basari = await _servis.EgitAsync();
            if (IsDisposed)
                return;
            await VerileriYenileAsync();
            XtraMessageBox.Show(FindForm(),
                $"Model {basari.EgitimSatirSayisi + basari.TestSatirSayisi:N0} geçmiş kayıtla yeniden eğitildi.\n\n" +
                $"En riskli bulduğu çeyrekte gerçek arıza oranı: %{basari.EnRiskliCeyrekArizaOrani * 100:0}\n" +
                $"Tüm ekipmanlarda: %{basari.GercekArizaOrani * 100:0}",
                "Modeli Yeniden Eğit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ---- Sağ panel ----

    /// <summary>Sağ üstteki kart: modelin geçmiş kayıtlardaki başarısı.</summary>
    private void BasariyiGoster(ModelBasarisi b)
    {
        static string Satir(string ad, string deger)
            => $"<div class='sat'><div class='sn'>{HtmlKutu.Metin(ad)}</div><div class='bos'></div><div class='k'>{HtmlKutu.Metin(deger)}</div></div>";
        basariKarti.KartYaz(
            HtmlKart.BaslikSatiri("Model başarısı") +
            $"<div class='iki'><div class='ol'><div class='b'>%{b.EnRiskliCeyrekArizaOrani * 100:0}</div><div class='ac'>En riskli çeyrekte gerçekten arıza yapanlar</div></div>" +
            $"<div class='ol'><div class='b'>{b.Auc:0.00}</div><div class='ac'>Ayırt etme gücü (0,5 yazı tura, 1 kusursuz)</div></div></div><div class='al'>" +
            Satir("Rastgele seçime göre", $"{b.IsabetKati:0.0} kat isabetli") +
            Satir("Doğruluk, kesinlik, duyarlılık", $"%{b.Dogruluk * 100:0}, %{b.Kesinlik * 100:0}, %{b.Duyarlilik * 100:0}") +
            Satir("Eğitim / ölçüm kaydı", $"{b.EgitimSatirSayisi:N0} / {b.TestSatirSayisi:N0}") +
            Satir("Yöntem", "FastTree (karar ağaçları)") +
            Satir("Eğitim zamanı", $"{b.EgitimTarihi:dd.MM.yyyy HH:mm}") + "</div>",
            """
            .iki{display:flex;padding:0px 12px;}
            .ol{flex-grow:1;flex-basis:0px;margin:0px 5px;padding:9px 12px;border-radius:11px;background-color:~IcKart;}
            .b{font-family:'~KalinTip';font-size:23px;color:~VurguKoyu;}
            .ac{color:~Soluk;font-size:12px;}
            .al{padding:8px 18px 0px 18px;}
            .sat{display:flex;align-items:center;height:26px;border-bottom:1px solid ~Ayrac;font-size:12px;}
            """);
        grafikOnem.DataSource = b.OzellikOnemleri.Take(8).ToList();
    }

    private void OnemGrafiginiHazirla()
    {
        var seri = new Series("Önem", ViewType.Bar)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            ArgumentDataMember = nameof(OzellikOnemi.Ad),
            LabelsVisibility = DefaultBoolean.False,
        };
        seri.ValueDataMembers.AddRange(nameof(OzellikOnemi.Onem));
        grafikOnem.Series.Add(seri);
        grafikOnem.Legend.Visibility = DefaultBoolean.False;
        seri.CrosshairLabelPattern = "{A}";

        var diyagram = (XYDiagram)grafikOnem.Diagram;
        diyagram.Rotated = true;
        diyagram.AxisX.Reverse = true;      // en önemli en üstte
        diyagram.AxisY.Visibility = DefaultBoolean.False;
        diyagram.AxisY.GridLines.Visible = false;
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
        grpOnem.Controls.Add(grafikOnem);
    }
}
