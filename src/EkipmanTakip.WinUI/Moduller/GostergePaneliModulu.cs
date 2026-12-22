using System.Globalization;
using System.Text;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Girişten sonra açılan ana ekran: karşılama alanı ve sayı kartları, tesis planı, bugün ilgilenilecek işler ve
/// grafikler. Plandaki ekipmanlara ve listedeki satırlara tıklanınca ilgili kayıt açılır.
/// </summary>
public class GostergePaneliModulu : ModulKontrolu
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly GostergePaneliServisi _servis = new();
    private readonly KarsilamaAlani karsilama;

    // Sayfa ekrandan uzundur; kartlar bu alanın içinde aşağı kaydırılır.
    private readonly XtraScrollableControl kaydirma = new() { Name = "gostergeKaydirma", Dock = DockStyle.Fill };
    private readonly TablePanel planSatiri = new() { Name = "planSatiri", Dock = DockStyle.Top };
    private readonly TablePanel grafikSatiri = new() { Name = "grafikSatiri", Dock = DockStyle.Top };

    private readonly TesisPlani plan = new() { Name = "tesisPlani" };
    private readonly BugunListesi bugunListesi = new() { Name = "bugunListesi" };
    private readonly HtmlKutu riskListesi = new() { Name = "riskListesi", Dock = DockStyle.Bottom };

    private readonly ChartControl grafikAylik = new() { Name = "grafikAylikAriza", Dock = DockStyle.Fill };
    private readonly ChartControl grafikKategori = new() { Name = "grafikKategoriAriza", Dock = DockStyle.Fill };
    private readonly ChartControl grafikRisk = new() { Name = "grafikRiskDagilimi", Dock = DockStyle.Fill };

    public GostergePaneliModulu() : base(new KarsilamaAlani())
    {
        karsilama = (KarsilamaAlani)sayfaBasligi;
        karsilama.Ekle(new Komut("Arıza bildir", Ikonlar.Ekle, () => EkranAc(Ekranlar.Arizalar, new EkranHedefi(YeniKayit: true)), KomutTuru.Birincil));
        if (Oturum.YetkiliMi(Yetki.BakimYonetimi))
            karsilama.Ekle(new Komut("Bakım takvimi", Ikonlar.Takvim, () => EkranAc(Ekranlar.BakimPlanlari, new EkranHedefi(Takvim: true))));
        if (Oturum.YetkiliMi(Yetki.Raporlar))
            karsilama.Ekle(new Komut("Rapor al", Ikonlar.Indir, () => EkranAc(Ekranlar.Raporlar)));

        GrafikleriHazirla();
        Yerlestir();

        plan.EkipmanSecildi += (_, id) => EkranAc(Ekranlar.Ekipmanlar, new EkranHedefi(KayitId: id));
        plan.LokasyonSecildi += (_, id) => EkranAc(Ekranlar.Ekipmanlar, new EkranHedefi(LokasyonId: id));
        karsilama.KartSecildi += (_, kimlik) => YetkiliEkraniAc(kimlik);
        bugunListesi.IsSecildi += (_, i) => YetkiliEkraniAc(i.Ekran, i.KayitId, i.EkipmanId);
        bugunListesi.TumuIstendi += (_, _) => EkranAc(Ekranlar.Arizalar);
    }

    public override string Baslik
    {
        get
        {
            string selam = DateTime.Now.Hour switch { < 6 => "İyi geceler", < 12 => "Günaydın", < 18 => "İyi günler", _ => "İyi akşamlar" };
            return $"{selam} {Oturum.Kullanici?.Ad}".TrimEnd();
        }
    }

    /// <summary>Kullanıcının göremediği bir ekran istenirse (ör. operatör ve bakım planı) onun yerine ekipman listesi açılır.</summary>
    private void YetkiliEkraniAc(string ekran, int? kayitId = null, int? ekipmanId = null)
    {
        bool gorebilir = ekran switch
        {
            Ekranlar.BakimPlanlari => Oturum.YetkiliMi(Yetki.BakimYonetimi),
            Ekranlar.Risk => Oturum.YetkiliMi(Yetki.RiskDegerlendirme),
            Ekranlar.YapayZeka => Oturum.YetkiliMi(Yetki.YapayZeka),
            Ekranlar.Raporlar => Oturum.YetkiliMi(Yetki.Raporlar),
            _ => true,
        };
        if (gorebilir)
            EkranAc(ekran, kayitId is { } id ? new EkranHedefi(KayitId: id) : null);
        else
            EkranAc(Ekranlar.Ekipmanlar, ekipmanId is { } ekipman ? new EkranHedefi(KayitId: ekipman) : null);
    }

    // ---- Yerleşim ----

    private void Yerlestir()
    {
        int aralik = TemaYoneticisi.Px(7);
        void Hazirla(TablePanel panel, int yukseklik, params float[] sutunlar)
        {
            panel.Height = yukseklik;
            panel.Appearance.BackColor = Renkler.Simdiki.Zemin;
            panel.Appearance.Options.UseBackColor = true;
            foreach (float s in sutunlar)
                panel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, s));
            panel.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 1f));
        }
        void Koy(TablePanel panel, Control kontrol, int satir, int sutun)
        {
            int son = panel.Columns.Count - 1;
            kontrol.Dock = DockStyle.Fill;
            kontrol.Margin = new Padding(sutun == 0 ? 0 : aralik, 0, sutun == son ? 0 : aralik, 2 * aralik);
            panel.Controls.Add(kontrol);
            panel.SetCell(kontrol, satir, sutun);
        }
        KartPanel GrafikKarti(string baslik, string aciklama, ChartControl grafik)
        {
            var kart = new KartPanel { Text = baslik, Aciklama = aciklama };
            kart.Controls.Add(grafik);
            return kart;
        }

        Hazirla(planSatiri, TemaYoneticisi.Px(480), 2.45f, 1f);
        Koy(planSatiri, plan, 0, 0);
        Koy(planSatiri, bugunListesi, 0, 1);

        Hazirla(grafikSatiri, TemaYoneticisi.Px(350), 1.3f, 1.1f, 1f);
        Koy(grafikSatiri, GrafikKarti("Aylık arıza sayısı", "Son 12 ay", grafikAylik), 0, 0);
        Koy(grafikSatiri, GrafikKarti("Kategoriye göre arızalar", "Son 12 ay", grafikKategori), 0, 1);
        var riskKarti = GrafikKarti("Risk dağılımı", "", grafikRisk);
        riskListesi.Zemin = Renkler.Simdiki.Kart;
        riskListesi.Height = TemaYoneticisi.Px(122);
        riskKarti.Controls.Add(riskListesi);
        Koy(grafikSatiri, riskKarti, 0, 2);

        // Üste yaslanan kontrollerde en son eklenen en üste yerleşir.
        kaydirma.Appearance.BackColor = Renkler.Simdiki.Zemin;
        kaydirma.Appearance.Options.UseBackColor = true;
        kaydirma.Controls.Add(grafikSatiri);
        kaydirma.Controls.Add(planSatiri);
        kaydirma.Controls.Add(karsilama);
        kaydirma.Resize += (_, _) => PlanBoyunuAyarla();
        Controls.Add(kaydirma);
    }

    /// <summary>Plan satırı, bütün lokasyonlar sığacak kadar yüksek olur; geniş ekranda sayfanın altına kadar uzar.</summary>
    private void PlanBoyunuAyarla()
    {
        int altBosluk = TemaYoneticisi.Px(14);
        // Dar pencerede yandaki listenin yazıları sığsın diye plana daha az yer verilir.
        float planPayi = kaydirma.ClientSize.Width < TemaYoneticisi.Px(1000) ? 1.7f : 2.45f;
        if (planSatiri.Columns[0].Width != planPayi)
            planSatiri.Columns[0].Width = planPayi;
        int gereken = plan.GerekenYukseklik((int)(kaydirma.ClientSize.Width * planPayi / (planPayi + 1)) - altBosluk / 2) + altBosluk;
        planSatiri.Height = Math.Max(Math.Max(TemaYoneticisi.Px(400), gereken), kaydirma.ClientSize.Height - karsilama.Height);
    }

    private void GrafikleriHazirla()
    {
        var r = Renkler.Simdiki;

        // Aylık trend: altı hafif dolu yumuşak çizgi.
        var aylik = new Series("Arıza", ViewType.SplineArea) { ArgumentScaleType = ScaleType.Qualitative, LabelsVisibility = DefaultBoolean.False };
        aylik.ArgumentDataMember = nameof(GrafikNoktasi.Etiket);
        aylik.ValueDataMembers.AddRange(nameof(GrafikNoktasi.Deger));
        aylik.CrosshairLabelPattern = "{A}: {V} arıza";
        var alan = (SplineAreaSeriesView)aylik.View;
        alan.Color = r.Vurgu;
        alan.Transparency = 215;
        alan.Border.Visibility = DefaultBoolean.True;
        alan.Border.Thickness = 3;
        alan.Border.Color = r.Vurgu;
        alan.MarkerOptions.Size = 9;
        alan.MarkerVisibility = DefaultBoolean.False;
        grafikAylik.Series.Add(aylik);
        grafikAylik.Legend.Visibility = DefaultBoolean.False;
        ((XYDiagram)grafikAylik.Diagram).AxisY.WholeRange.AlwaysShowZeroLevel = true;

        // Kategoriler: yatay çubuk, en çok arızalı üstte.
        var kategori = new Series("Arıza", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative, LabelsVisibility = DefaultBoolean.True };
        kategori.ArgumentDataMember = nameof(GrafikNoktasi.Etiket);
        kategori.ValueDataMembers.AddRange(nameof(GrafikNoktasi.Deger));
        var cubuk = (BarSeriesView)kategori.View;
        cubuk.ColorEach = false;
        cubuk.Color = r.Vurgu;
        cubuk.BarWidth = 0.55;
        cubuk.FillStyle.FillMode = FillMode.Solid;
        cubuk.Border.Visibility = DefaultBoolean.False;
        ((SideBySideBarSeriesLabel)kategori.Label).Position = BarSeriesLabelPosition.Top;
        kategori.Label.BackColor = Color.Transparent;
        kategori.Label.Border.Visibility = DefaultBoolean.False;
        kategori.Label.TextColor = r.Soluk;
        kategori.Label.LineVisibility = DefaultBoolean.False;
        grafikKategori.Series.Add(kategori);
        grafikKategori.Legend.Visibility = DefaultBoolean.False;
        var diyagram = (XYDiagram)grafikKategori.Diagram;
        diyagram.Rotated = true;
        diyagram.AxisX.Reverse = true;
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
        diyagram.AxisY.Visibility = DefaultBoolean.False;
        diyagram.AxisY.GridLines.Visible = false;

        // Risk dağılımı: halka grafik, ortada toplam ekipman.
        var risk = new Series("Risk", ViewType.Doughnut) { LabelsVisibility = DefaultBoolean.False };
        var halka = (DoughnutSeriesView)risk.View;
        halka.HoleRadiusPercent = 72;
        halka.FillStyle.FillMode = FillMode.Solid;
        halka.Border.Visibility = DefaultBoolean.True;
        halka.Border.Color = r.Kart;
        halka.Border.Thickness = 3;
        halka.TotalLabel.Visible = true;
        halka.TotalLabel.TextPattern = "{TV}\nekipman";
        halka.TotalLabel.Font = new Font(Renkler.KalinYaziTipi, TemaYoneticisi.Yazi(13f));
        halka.TotalLabel.TextColor = r.Yazi;
        grafikRisk.Series.Add(risk);
        grafikRisk.Legend.Visibility = DefaultBoolean.False; // seviyeler alttaki listede yazıyor
        grafikRisk.CrosshairEnabled = DefaultBoolean.False;
        grafikRisk.ToolTipEnabled = DefaultBoolean.True;
        risk.ToolTipPointPattern = "{A}: {V} ekipman ({VP:P0})";
    }

    // ---- Veriler ----

    public override async Task YukleAsync()
    {
        var ozet = await _servis.OzetGetirAsync();
        // Veriler gelene kadar başka ekrana geçildiyse bu ekran kapatılmıştır; bir şey yapılmaz.
        if (IsDisposed)
            return;

        sayfaBasligi.Baslik = Baslik; // selam, günün saatine göre değişir
        string bugun = DateTime.Today.ToString("d MMMM yyyy dddd", Tr);
        sayfaBasligi.Bilgi = ozet.AcikAriza == 0 && ozet.GecikenBakim == 0
            ? $"{bugun}. Açık arıza ve geciken bakım yok."
            : $"{bugun}. Bugün {ozet.AcikAriza} açık arıza ve {ozet.GecikenBakim} geciken bakım var.";

        SayiKartlariniYaz(ozet);
        plan.Doldur(ozet.Harita);
        PlanBoyunuAyarla();
        bugunListesi.Doldur(ozet);

        grafikAylik.DataSource = ozet.AylikArizalar;
        grafikKategori.DataSource = ozet.KategoriArizalari;
        var riskSerisi = grafikRisk.Series[0];
        riskSerisi.Points.Clear();
        foreach (var n in ozet.RiskDagilimi.Where(n => n.Deger > 0))
            riskSerisi.Points.Add(new SeriesPoint(n.Etiket, n.Deger) { Color = RiskRenkleri.EkranRengi(n.Seviye) });
        RiskListesiniYaz(ozet.RiskDagilimi);
    }

    /// <summary>Halkanın altındaki liste: seviye, ekipman sayısı ve yüzdesi (en kritik üstte).</summary>
    private void RiskListesiniYaz(List<GrafikNoktasi> dagilim)
    {
        double toplam = Math.Max(1, dagilim.Sum(n => n.Deger));
        var html = new StringBuilder("<div class='kok tam'>");
        foreach (var n in dagilim.OrderByDescending(n => n.Seviye))
            html.Append($"<div class='rs'><div class='nk' style='background-color:{Renkler.Metin(RiskRenkleri.EkranRengi(n.Seviye))}'></div><div>{HtmlKutu.Metin(n.Etiket)}</div>" +
                        $"<div class='bos'></div><div class='k'>{n.Deger:0}</div><div class='yz'>%{n.Deger / toplam * 100:0}</div></div>");
        html.Append("</div>");
        riskListesi.Yaz(html.ToString(), """
            .tam{height:100%;}
            .rs{display:flex;align-items:center;height:30px;padding:0px 6px;border-top:1px solid ~Ayrac;}
            .nk{width:10px;height:10px;border-radius:3px;margin-right:10px;}
            .yz{width:42px;text-align:right;color:~Soluk;}
            """);
    }

    private void SayiKartlariniYaz(GostergeOzeti o)
    {
        var r = Renkler.Simdiki;
        // Çizgilerin resim adı değerlerini de içerir; veri değişince yeni çizgi üretilir.
        string Cizgi(string ad, List<double> degerler, Color renk)
            => karsilama.Resim($"{ad}{string.Join("-", degerler)}", () => MiniGrafik.Cizgi(degerler, renk), "cizgi");

        // Gecikmenin ne kadar eski olduğu üç çubukla gösterilir: 1-7 gün, 8-30 gün, 30 günden fazla.
        var geciken = o.YaklasanBakimlar.Where(b => b.GecikmeGun > 0).ToList();
        int[] sureler = { geciken.Count(b => b.GecikmeGun <= 7), geciken.Count(b => b.GecikmeGun is > 7 and <= 30), geciken.Count(b => b.GecikmeGun > 30) };
        int enCok = Math.Max(1, sureler.Max());
        string cubuklar = "<div class='cb'>" + string.Concat(sureler.Zip(new[] { "c1", "c2", "c3" }, (s, c) =>
            $"<div class='ck {c}' style='height:{TemaYoneticisi.Css(4 + 32.0 * s / enCok)}px'></div>")) + "</div>";
        int kritik = o.RiskDagilimi.Single(n => n.Seviye == RiskSeviyesi.Kritik).Deger, yuksek = o.RiskDagilimi.Single(n => n.Seviye == RiskSeviyesi.Yuksek).Deger;

        karsilama.Doldur(o.CalisanEkipman, o.ToplamEkipman, new SayiKarti[]
        {
            new(Ekranlar.Arizalar, "Açık arıza", o.AcikAriza.ToString(),
                o.AcikAriza == 0 ? "Bekleyen arıza yok" : o.AtanmamisAriza == 0 ? "Hepsine teknisyen atandı" : $"{o.AtanmamisAriza} tanesi teknisyen bekliyor",
                Ikonlar.Ariza, r.Kirmizi, r.KirmiziZemin, Cizgi("ariza", o.HaftalikAcikArizalar, r.Kirmizi), "Son 8 haftadaki açık arıza sayısı"),
            new(Ekranlar.BakimPlanlari, "Geciken bakım", o.GecikenBakim.ToString(),
                geciken.Count == 0 ? "Bütün bakımlar zamanında" : $"En eskisi {geciken[0].Kod}, {geciken[0].GecikmeGun} gün",
                Ikonlar.BakimPlani, r.Turuncu, r.TuruncuZemin, cubuklar, $"1-7 gün: {sureler[0]}, 8-30 gün: {sureler[1]}, 30 günden fazla: {sureler[2]}"),
            new(Ekranlar.Risk, "Kritik riskli", kritik.ToString(), $"{yuksek} ekipman da yüksek riskli",
                Ikonlar.Risk, r.Sari, r.SariZemin, Cizgi("kritik", o.AylikKritikEkipmanlar, r.Sari), "Son 8 ayda kritik riskli ekipman sayısı"),
            new(Ekranlar.Raporlar, "Bu ayki maliyet", o.BuAyMaliyet.ToString("C0", Tr), "Arıza ve bakım giderleri",
                Ikonlar.Rapor, r.Vurgu, r.VurguZemin, Cizgi("maliyet", o.AylikMaliyetler, r.Vurgu), "Son 8 ayın gideri"),
        });
    }
}
