using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Raporlar;

/// <summary>Bakım uyum raporu: yapılan bakımlar, plana uyum oranı, teknisyenler ve geciken planlar.</summary>
public class BakimRaporuBelgesi : RaporBase
{
    private readonly BakimRaporu _r;

    public BakimRaporuBelgesi(BakimRaporu rapor)
    {
        _r = rapor;
        Hazirla();
    }

    public override string RaporAdi => "Bakım Uyum Raporu";

    protected override string AltBaslik => $"{_r.Baslangic:dd.MM.yyyy} – {_r.Bitis:dd.MM.yyyy} arası";

    public override string DosyaAdi => $"Bakim Raporu {_r.Baslangic:yyyy-MM-dd} - {_r.Bitis:yyyy-MM-dd}";

    protected override void IcerikOlustur(Band ust, ref float y)
    {
        OzetKutulari(ust, ref y,
            (_r.ToplamBakim.ToString("N0"), "Yapılan bakım"),
            (_r.PlanliBakim.ToString("N0"), "Planlı bakım"),
            (_r.ZamanindaBakim.ToString("N0"), "Zamanında yapılan"),
            ($"%{_r.UyumOrani * 100:N0}", "Plana uyum oranı"),
            ($"{_r.ToplamMaliyet:N0} ₺", "Toplam maliyet"),
            (_r.GecikenPlanlar.Count.ToString("N0"), "Şu an geciken plan"));

        Paragraf(ust, ref y,
            $"Plana uyum: bir planın bakımı, bir önceki bakım tarihine periyot eklenerek bulunan tarihten en fazla " +
            $"{RaporServisi.ToleransGun} gün sonra yapıldıysa \"zamanında\" sayılır.", 28);

        if (_r.Turler.Count > 0)
        {
            BolumBasligi(ust, ref y, "Bakım Türlerine Göre Dağılım");
            CubukGrafik(ust, ref y, _r.Turler, nameof(GrupOzeti.Ad), nameof(GrupOzeti.Sayi),
                        Math.Max(110, _r.Turler.Count * 24 + 30));
        }

        Tablo("Teknisyenlere Göre Bakımlar", _r.Teknisyenler,
            new RaporSutunu("Teknisyen", nameof(GrupOzeti.Ad), 3),
            new RaporSutunu("Bakım", nameof(GrupOzeti.Sayi), 1, "{0:N0}", TextAlignment.MiddleRight),
            new RaporSutunu("Süre (sa)", nameof(GrupOzeti.Saat), 1.2f, "{0:N1}", TextAlignment.MiddleRight),
            new RaporSutunu("Maliyet", nameof(GrupOzeti.Maliyet), 1.4f, "{0:N0} ₺", TextAlignment.MiddleRight));

        Tablo("Bakım Türlerine Göre Özet", _r.Turler,
            new RaporSutunu("Tür", nameof(GrupOzeti.Ad), 3),
            new RaporSutunu("Bakım", nameof(GrupOzeti.Sayi), 1, "{0:N0}", TextAlignment.MiddleRight),
            new RaporSutunu("Süre (sa)", nameof(GrupOzeti.Saat), 1.2f, "{0:N1}", TextAlignment.MiddleRight),
            new RaporSutunu("Maliyet", nameof(GrupOzeti.Maliyet), 1.4f, "{0:N0} ₺", TextAlignment.MiddleRight));

        var gecikenler = _r.GecikenPlanlar.Select(p => new
        {
            Ekipman = $"{p.Ekipman.Kod} - {p.Ekipman.Ad}",
            p.Ad,
            Tur = p.BakimTuru.GorunenAd(),
            p.PeriyotGun,
            p.SonrakiBakimTarihi,
            p.GecikmeGun,
        }).ToList();
        Tablo("Geciken Bakım Planları (bugün itibarıyla)", gecikenler,
            new RaporSutunu("Ekipman", "Ekipman", 2.4f),
            new RaporSutunu("Plan", "Ad", 2.4f),
            new RaporSutunu("Tür", "Tur", 1.4f),
            new RaporSutunu("Periyot", "PeriyotGun", 0.9f, "{0} gün", TextAlignment.MiddleRight),
            new RaporSutunu("Planlanan", "SonrakiBakimTarihi", 1.1f, "{0:dd.MM.yyyy}"),
            new RaporSutunu("Gecikme", "GecikmeGun", 0.9f, "{0} gün", TextAlignment.MiddleRight,
                d => d is int g && g > 30 ? RiskRenkleri.Kritik : null));
    }
}
