using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>Girişten sonra açılan özet ekran: sayı kartları, yaklaşan bakımlar ve açık arızalar.</summary>
public partial class GostergePaneliModulu : ModulKontrolu
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private readonly GostergePaneliServisi _servis = new();

    public GostergePaneliModulu()
    {
        InitializeComponent();
    }

    public override string Baslik => "Gösterge Paneli";

    public override async Task YukleAsync()
    {
        var ozet = await _servis.OzetGetirAsync();
        // Veriler gelene kadar başka ekrana geçildiyse bu ekran kapatılmıştır; bir şey yapılmaz.
        if (IsDisposed)
            return;

        lblBaslik.Text = $"Gösterge Paneli  ·  {DateTime.Today.ToString("d MMMM yyyy, dddd", Tr)}";

        kartToplamEkipman.Deger = ozet.ToplamEkipman.ToString();
        kartToplamEkipman.Aciklama = "Aktif ekipman sayısı";
        kartArizaliEkipman.Deger = ozet.ArizaliEkipman.ToString();
        kartArizaliEkipman.Aciklama = OranYazisi(ozet.ArizaliEkipman, ozet.ToplamEkipman);
        kartAcikAriza.Deger = ozet.AcikAriza.ToString();
        kartAcikAriza.Aciklama = "Çözüm bekleyen kayıt";
        kartGecikenBakim.Deger = ozet.GecikenBakim.ToString();
        kartGecikenBakim.Aciklama = "Tarihi geçmiş bakım planı";
        kartBuAyAriza.Deger = ozet.BuAyArizaSayisi.ToString();
        kartBuAyAriza.Aciklama = DateTime.Today.ToString("MMMM yyyy", Tr);
        kartBuAyMaliyet.Deger = ozet.BuAyMaliyet.ToString("C0", Tr);
        kartBuAyMaliyet.Aciklama = "Arıza + bakım giderleri";

        gridBakimlar.DataSource = ozet.YaklasanBakimlar;
        gridArizalar.DataSource = ozet.AcikArizalar;
        gridViewBakimlar.BestFitColumns();
        gridViewArizalar.BestFitColumns();
        gridViewBakimlar.Columns[nameof(YaklasanBakimSatiri.Durum)].MinWidth = 110;
        gridViewBakimlar.Columns[nameof(YaklasanBakimSatiri.Tarih)].MinWidth = 90;
    }

    private static string OranYazisi(int parca, int toplam)
        => toplam == 0 ? "-" : $"Ekipmanların %{100.0 * parca / toplam:0}'i";

    /// <summary>Gecikmiş bakımlar kırmızı, bugün yapılacaklar turuncu gösterilir.</summary>
    private void gridViewBakimlar_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridViewBakimlar.GetRow(e.RowHandle) is not YaklasanBakimSatiri satir)
            return;
        if (satir.GecikmeGun > 0)
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        else if (satir.GecikmeGun == 0)
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
    }

    /// <summary>Acil arızalar kırmızı, yüksek öncelikliler turuncu gösterilir.</summary>
    private void gridViewArizalar_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridViewArizalar.GetRow(e.RowHandle) is not AcikArizaSatiri satir)
            return;
        e.Appearance.ForeColor = satir.Oncelik switch
        {
            OncelikSeviyesi.Acil => DXSkinColors.ForeColors.Critical,
            OncelikSeviyesi.Yuksek => DXSkinColors.ForeColors.Warning,
            _ => e.Appearance.ForeColor,
        };
    }
}
