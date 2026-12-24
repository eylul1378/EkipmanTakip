using System.Text;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;
using EkipmanTakip.WinUI.Raporlar;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Raporlar ekranı: solda rapor listesi, üstte filtreler (tarih aralığı / ekipman), ortada sayfa önizlemesi.
/// Raporlar başlıktaki düğmelerle PDF'e aktarılabilir veya yazdırılabilir.
/// </summary>
public class RaporlarModulu : ModulKontrolu
{
    /// <summary>Listede görünen bir rapor ve nasıl oluşturulacağı.</summary>
    private sealed record RaporTanimi(string Ad, string Aciklama, string Ikon, bool TarihAraligi, bool EkipmanSecimi,
                                      Func<RaporlarModulu, Task<RaporBase>> Olustur);

    private static readonly RaporTanimi[] Tanimlar =
    {
        new("Arıza ve Maliyet", "Seçilen tarih aralığındaki arızalar, maliyet, duruş süresi ve en çok arızalanan ekipmanlar.",
            Ikonlar.Ariza, true, false,
            async m => new ArizaRaporuBelgesi(await m._servis.ArizaRaporuAsync(m.Baslangic, m.Bitis))),
        new("Bakım Uyumu", "Yapılan bakımlar, plana uyum oranı, teknisyenler ve geciken bakım planları.",
            Ikonlar.BakimKaydi, true, false,
            async m => new BakimRaporuBelgesi(await m._servis.BakimRaporuAsync(m.Baslangic, m.Bitis))),
        new("Risk ve Yapay Zeka", "Tüm ekipmanların FMEA risk durumu, 30 günlük arıza tahmini ve öneriler.",
            Ikonlar.Risk, false, false,
            async m =>
            {
                await new ArizaTahminServisi().HazirlaAsync(); // model başarısı da raporda yer alır
                return new RiskRaporuBelgesi(await m._servis.RiskRaporuAsync());
            }),
        new("Ekipman Geçmiş Kartı", "Seçilen ekipmanın bilgileri, risk durumu, bakım planları, arıza ve bakım geçmişi.",
            Ikonlar.Ekipman, false, true,
            async m => new EkipmanKartiBelgesi(await m._servis.EkipmanKartiAsync(m.SeciliEkipmanId))),
    };

    private static readonly (string Ad, Func<DateTime, DateTime> Baslangic)[] HizliAraliklar =
    {
        ("Bu ay", b => new DateTime(b.Year, b.Month, 1)),
        ("Son 3 ay", b => b.AddMonths(-3).AddDays(1)),
        ("Son 6 ay", b => b.AddMonths(-6).AddDays(1)),
        ("Son 12 ay", b => b.AddYears(-1).AddDays(1)),
        ("Bu yıl", b => new DateTime(b.Year, 1, 1)),
    };

    private readonly RaporServisi _servis = new();
    private RaporTanimi _secili = Tanimlar[0];
    private RaporBase? _rapor;
    private bool _yukleniyor;

    private readonly HtmlKart liste = new() { Name = "raporListesi", Dock = DockStyle.Left };
    private readonly KartPanel kart = new() { Name = "raporKarti", Dock = DockStyle.Fill };
    private readonly PanelControl pnlFiltre = new() { Dock = DockStyle.Top, BorderStyle = BorderStyles.NoBorder };
    private readonly LabelControl lblAralik = new() { Text = "Tarih aralığı:" };
    private readonly DateEdit dtBaslangic = new() { Name = "dtBaslangic", Width = TemaYoneticisi.Px(108) };
    private readonly DateEdit dtBitis = new() { Name = "dtBitis", Width = TemaYoneticisi.Px(108) };
    private readonly ComboBoxEdit cmbHizli = new() { Name = "cmbHizliAralik", Width = TemaYoneticisi.Px(96) };
    private readonly LabelControl lblEkipman = new() { Text = "Ekipman:" };
    private readonly SearchLookUpEdit cmbEkipman = new() { Name = "cmbEkipman", Width = TemaYoneticisi.Px(256) };
    private readonly SimpleButton btnOlustur = new() { Name = "btnRaporuOlustur", Text = "Raporu oluştur", Width = TemaYoneticisi.Px(130), Height = TemaYoneticisi.Px(27) };
    private readonly DocumentViewer onizleme = new() { Name = "raporOnizleme", Dock = DockStyle.Fill };

    public RaporlarModulu()
    {
        sayfaBasligi.Ekle(new Komut("Yazdır", Ikonlar.Yazdir, Yazdir));
        sayfaBasligi.Ekle(new Komut("PDF'e aktar", Ikonlar.Pdf, PdfeAktar, KomutTuru.Birincil));
        sayfaBasligi.Bilgi = "Bir rapor seçin, önizleyin, PDF olarak kaydedin veya yazdırın";
        ListeyiHazirla();
        FiltreleriHazirla();

        var bosluk = new PanelControl { Dock = DockStyle.Left, Width = TemaYoneticisi.Px(14), BorderStyle = BorderStyles.NoBorder };
        bosluk.Appearance.BackColor = Renkler.Simdiki.Zemin;
        bosluk.Appearance.Options.UseBackColor = true;
        kart.Controls.Add(onizleme);
        kart.Controls.Add(pnlFiltre);
        Controls.Add(kart);
        Controls.Add(bosluk);
        Controls.Add(liste);
        Controls.Add(sayfaBasligi); // en son eklenen en üste yerleşir
    }

    public override string Baslik => "Raporlar";

    private DateTime Baslangic => dtBaslangic.DateTime.Date;
    private DateTime Bitis => dtBitis.DateTime.Date;
    private int SeciliEkipmanId => cmbEkipman.EditValue is int id ? id : throw new Business.Dogrulama.DogrulamaHatasi("Ekipman seçiniz.");

    public override async Task YukleAsync()
    {
        var ekipmanlar = await new EkipmanServisi().DetayliListeleAsync();
        if (IsDisposed)
            return;
        cmbEkipman.Properties.DataSource = ekipmanlar;
        // Ekrana geri dönüldüğünde seçili ekipman değişmez.
        if (cmbEkipman.EditValue is not int secili || ekipmanlar.All(e => e.Id != secili))
            cmbEkipman.EditValue = ekipmanlar.FirstOrDefault()?.Id;
        await RaporuOlusturAsync();
    }

    // ---- Kurulum ----

    private void ListeyiHazirla()
    {
        liste.Width = TemaYoneticisi.Px(286);
        liste.Tiklandi += async (_, kimlik) =>
        {
            if (!int.TryParse(kimlik.Replace("rapor", ""), out int sira) || Tanimlar[sira] == _secili || _yukleniyor)
                return;
            _secili = Tanimlar[sira];
            ListeyiCiz();
            FiltreleriGoster();
            await RaporuOlusturAsync();
        };
        ListeyiCiz();
    }

    private void ListeyiCiz()
    {
        var r = Renkler.Simdiki;
        var html = new StringBuilder("<div class='rl'>");
        for (int i = 0; i < Tanimlar.Length; i++)
        {
            bool secili = Tanimlar[i] == _secili;
            html.Append($"<div class='ro {(secili ? "sec" : "")}' id='rapor{i}'>{liste.Ikon(Tanimlar[i].Ikon, secili ? r.VurguKoyu : r.MenuYazi)}" +
                        $"<div class='ry'><div class='k'>{HtmlKutu.Metin(Tanimlar[i].Ad)}</div><div class='rs'>{HtmlKutu.Metin(Tanimlar[i].Aciklama)}</div></div></div>");
        }
        html.Append("</div>");
        liste.KartYaz(html.ToString(), """
            .rl{padding:10px;}
            .ro{display:flex;padding:12px;border-radius:10px;margin-bottom:4px;}
            .ro:hover{background-color:~Uzerinde;}
            .sec{background-color:~VurguZemin;}
            .ry{margin-left:12px;width:196px;}
            .rs{color:~Soluk;font-size:12px;margin-top:3px;}
            """);
    }

    private void FiltreleriHazirla()
    {
        foreach (var (ad, _) in HizliAraliklar)
            cmbHizli.Properties.Items.Add(ad);
        cmbHizli.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbHizli.SelectedIndexChanged += (_, _) =>
        {
            if (cmbHizli.SelectedIndex < 0)
                return;
            dtBitis.DateTime = DateTime.Today;
            dtBaslangic.DateTime = HizliAraliklar[cmbHizli.SelectedIndex].Baslangic(DateTime.Today);
        };
        cmbHizli.SelectedIndex = 1; // Son 3 ay

        EkipmanSecici.Hazirla(cmbEkipman);
        btnOlustur.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Yenile);
        btnOlustur.ImageOptions.SvgImageSize = new Size(16, 16);
        pnlFiltre.Height = TemaYoneticisi.Px(54);
        pnlFiltre.Appearance.BackColor = Renkler.Simdiki.Kart;
        pnlFiltre.Appearance.Options.UseBackColor = true;
        btnOlustur.Click += async (_, _) => await RaporuOlusturAsync();

        pnlFiltre.Controls.AddRange(new Control[] { lblAralik, dtBaslangic, dtBitis, cmbHizli, lblEkipman, cmbEkipman, btnOlustur });
        FiltreleriGoster();
    }

    /// <summary>Seçili rapora göre tarih aralığı veya ekipman seçimi gösterilir.</summary>
    private void FiltreleriGoster()
    {
        // Görünen kontroller soldan sağa sırayla dizilir.
        var tarih = new Control[] { lblAralik, dtBaslangic, dtBitis, cmbHizli };
        var ekipman = new Control[] { lblEkipman, cmbEkipman };
        foreach (var k in tarih)
            k.Visible = _secili.TarihAraligi;
        foreach (var k in ekipman)
            k.Visible = _secili.EkipmanSecimi;

        var gorunenler = (_secili.TarihAraligi ? tarih : [])
            .Concat(_secili.EkipmanSecimi ? ekipman : [])
            .Append(btnOlustur);
        int x = TemaYoneticisi.Px(14);
        foreach (var k in gorunenler)
        {
            k.Location = new Point(x, (pnlFiltre.Height - k.Height) / 2); // dikeyde ortalanır
            x += k.Width + (k is LabelControl ? 6 : k == dtBaslangic ? 4 : 14);
        }
    }

    // ---- İşlemler ----

    private async Task RaporuOlusturAsync()
    {
        if (_yukleniyor)
            return;
        _yukleniyor = true;
        var bekleme = ArkadaHazirlaniyor ? null : SplashScreenManager.ShowOverlayForm(onizleme);
        try
        {
            var rapor = await _secili.Olustur(this);
            await rapor.CreateDocumentAsync();
            if (IsDisposed)
            {
                rapor.Dispose();
                return;
            }
            var eski = _rapor;
            _rapor = rapor;
            onizleme.DocumentSource = rapor;
            onizleme.SelectFirstPage(); // yeni rapor hep ilk sayfadan başlar
            eski?.Dispose();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                HataYoneticisi.Goster(ex, FindForm());
        }
        finally
        {
            if (bekleme != null)
                SplashScreenManager.CloseOverlayForm(bekleme);
            _yukleniyor = false;
        }
    }

    private void PdfeAktar()
    {
        if (_rapor == null)
            return;
        var gecersiz = Path.GetInvalidFileNameChars();
        using var pencere = new XtraSaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = new string(_rapor.DosyaAdi.Select(c => gecersiz.Contains(c) ? '-' : c).ToArray()) + ".pdf",
        };
        if (pencere.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        var rapor = _rapor;
        DosyaYardimcisi.KaydetVeSor(FindForm(), pencere.FileName, dosya => rapor.ExportToPdf(dosya), "PDF'e Aktar");
    }

    private void Yazdir()
    {
        if (_rapor != null)
            new ReportPrintTool(_rapor).PrintDialog();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _rapor?.Dispose();
        base.Dispose(disposing);
    }
}
