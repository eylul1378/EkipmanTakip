using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Raporlar;

/// <summary>Arıza ve maliyet raporu: seçilen tarih aralığındaki arızalar, maliyetler ve en sorunlu ekipmanlar.</summary>
public class ArizaRaporuBelgesi : RaporBase
{
    private readonly ArizaRaporu _r;

    public ArizaRaporuBelgesi(ArizaRaporu rapor)
    {
        _r = rapor;
        Hazirla();
    }

    public override string RaporAdi => "Arıza ve Maliyet Raporu";

    protected override string AltBaslik => $"{_r.Baslangic:dd.MM.yyyy} – {_r.Bitis:dd.MM.yyyy} arası (iptal edilen arızalar hariç)";

    public override string DosyaAdi => $"Ariza Raporu {_r.Baslangic:yyyy-MM-dd} - {_r.Bitis:yyyy-MM-dd}";

    protected override void IcerikOlustur(Band ust, ref float y)
    {
        OzetKutulari(ust, ref y,
            (_r.ToplamAriza.ToString("N0"), "Toplam arıza"),
            (_r.CozulenAriza.ToString("N0"), "Çözülen"),
            (_r.AcikAriza.ToString("N0"), "Hâlâ açık"),
            ($"{_r.ToplamMaliyet:N0} ₺", "Toplam maliyet"),
            ($"{_r.ToplamDurusSaat:N0} sa", "Toplam duruş"),
            ($"{_r.OrtalamaCozumSaat:N1} sa", "Ort. çözüm süresi"));

        if (_r.Kategoriler.Count > 0)
        {
            BolumBasligi(ust, ref y, "Kategorilere Göre Arıza Sayısı");
            CubukGrafik(ust, ref y, _r.Kategoriler, nameof(GrupOzeti.Ad), nameof(GrupOzeti.Sayi),
                        Math.Max(120, _r.Kategoriler.Count * 22 + 30));
        }

        Tablo("En Çok Arızalanan Ekipmanlar", _r.EnCokArizalanan,
            new RaporSutunu("Kod", nameof(EkipmanArizaOzeti.Kod), 1),
            new RaporSutunu("Ekipman", nameof(EkipmanArizaOzeti.Ad), 2.2f),
            new RaporSutunu("Kategori", nameof(EkipmanArizaOzeti.Kategori), 1.8f),
            new RaporSutunu("Arıza", nameof(EkipmanArizaOzeti.ArizaSayisi), 0.8f, "{0:N0}", TextAlignment.MiddleRight),
            new RaporSutunu("Duruş (sa)", nameof(EkipmanArizaOzeti.DurusSaat), 1, "{0:N1}", TextAlignment.MiddleRight),
            new RaporSutunu("Maliyet", nameof(EkipmanArizaOzeti.Maliyet), 1.2f, "{0:N0} ₺", TextAlignment.MiddleRight));

        Tablo("Kategorilere Göre Özet", _r.Kategoriler,
            new RaporSutunu("Kategori", nameof(GrupOzeti.Ad), 3),
            new RaporSutunu("Arıza", nameof(GrupOzeti.Sayi), 1, "{0:N0}", TextAlignment.MiddleRight),
            new RaporSutunu("Duruş (sa)", nameof(GrupOzeti.Saat), 1.2f, "{0:N1}", TextAlignment.MiddleRight),
            new RaporSutunu("Maliyet", nameof(GrupOzeti.Maliyet), 1.4f, "{0:N0} ₺", TextAlignment.MiddleRight));

        var satirlar = _r.Arizalar.Select(a => new
        {
            a.ArizaTarihi,
            Ekipman = a.Ekipman.Kod,
            a.Baslik,
            Oncelik = a.Oncelik.GorunenAd(),
            Durum = a.Durum.GorunenAd(),
            a.DurusSuresiSaat,
            a.Maliyet,
        }).ToList();
        Tablo("Arıza Listesi", satirlar,
            new RaporSutunu("Tarih", "ArizaTarihi", 1.1f, "{0:dd.MM.yyyy}"),
            new RaporSutunu("Ekipman", "Ekipman", 0.9f),
            new RaporSutunu("Arıza", "Baslik", 2.6f),
            new RaporSutunu("Öncelik", "Oncelik", 0.9f),
            new RaporSutunu("Durum", "Durum", 1.3f),
            new RaporSutunu("Duruş (sa)", "DurusSuresiSaat", 0.9f, "{0:N1}", TextAlignment.MiddleRight),
            new RaporSutunu("Maliyet", "Maliyet", 1, "{0:N0} ₺", TextAlignment.MiddleRight));
    }
}
