using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Raporlar;

/// <summary>Risk ve yapay zeka raporu: FMEA risk seviyeleri, 30 günlük arıza tahmini ve öneriler.</summary>
public class RiskRaporuBelgesi : RaporBase
{
    private readonly RiskRaporu _r;

    public RiskRaporuBelgesi(RiskRaporu rapor)
    {
        _r = rapor;
        Hazirla();
    }

    public override string RaporAdi => "Risk ve Yapay Zeka Raporu";

    protected override string AltBaslik => $"Son risk hesaplaması: {_r.Tarih:dd.MM.yyyy HH:mm} · Yöntem: {_r.HesaplamaYontemi}";

    /// <summary>Seviye adına göre risk ekranındaki renkler.</summary>
    private static Color? SeviyeRengi(object? deger) => deger switch
    {
        RiskSeviyesi s => RiskRenkleri.Renk(s),
        string ad => Enum.GetValues<RiskSeviyesi>().Where(s => s.GorunenAd() == ad)
            .Select(s => (Color?)RiskRenkleri.Renk(s)).FirstOrDefault(),
        _ => null,
    };

    protected override void IcerikOlustur(Band ust, ref float y)
    {
        int Say(RiskSeviyesi s) => _r.Satirlar.Count(x => x.RiskSeviyesi == s);
        var basari = _r.ModelBasarisi;
        OzetKutulari(ust, ref y,
            (Say(RiskSeviyesi.Kritik).ToString(), "Kritik"),
            (Say(RiskSeviyesi.Yuksek).ToString(), "Yüksek"),
            (Say(RiskSeviyesi.Orta).ToString(), "Orta"),
            (Say(RiskSeviyesi.Dusuk).ToString(), "Düşük"),
            (_r.YzYuksekSayisi.ToString(), "YZ tahmini ≥ %50"),
            (basari == null ? "-" : basari.Auc.ToString("0.00"), "Modelin AUC değeri"));

        Paragraf(ust, ref y,
            "Risk puanı FMEA yöntemiyle Olasılık × Şiddet × Tespit (1-125) olarak hesaplanır: Düşük < 25, Orta 25-59, " +
            "Yüksek 60-99, Kritik ≥ 100. \"YZ Tahmini\" ML.NET modelinin ekipmanın önümüzdeki 30 gün içinde arıza yapma olasılığıdır." +
            (basari == null ? "" :
                $" Model, eğitimde görmediği son 4 ayda en riskli bulduğu çeyrekte %{basari.EnRiskliCeyrekArizaOrani * 100:0} " +
                $"gerçek arıza yakalamıştır (genel oran %{basari.GercekArizaOrani * 100:0})."), 42);

        BolumBasligi(ust, ref y, "Risk Seviyesi Dağılımı");
        CubukGrafik(ust, ref y, _r.Seviyeler, nameof(GrupOzeti.Ad), nameof(GrupOzeti.Sayi), 120,
                    ad => SeviyeRengi(ad) ?? AnaRenk);

        Tablo("Öncelikli Ekipmanlar (Kritik ve Yüksek) ve Öneriler", _r.Oncelikliler,
            new RaporSutunu("Kod", nameof(RiskRaporSatiri.Kod), 0.8f),
            new RaporSutunu("Ekipman", nameof(RiskRaporSatiri.Ad), 1.6f),
            new RaporSutunu("Puan", nameof(RiskRaporSatiri.RiskPuani), 0.6f, null, TextAlignment.MiddleRight),
            new RaporSutunu("Seviye", nameof(RiskRaporSatiri.SeviyeAdi), 0.8f, null, TextAlignment.MiddleCenter, SeviyeRengi),
            new RaporSutunu("YZ", nameof(RiskRaporSatiri.YzTahmini), 0.6f, "{0:P0}", TextAlignment.MiddleRight),
            new RaporSutunu("Öneriler", nameof(RiskRaporSatiri.Oneriler), 4.2f));

        Tablo("Tüm Ekipmanların Risk Durumu", _r.Satirlar,
            new RaporSutunu("Kod", nameof(RiskRaporSatiri.Kod), 0.9f),
            new RaporSutunu("Ekipman", nameof(RiskRaporSatiri.Ad), 2.2f),
            new RaporSutunu("Kategori", nameof(RiskRaporSatiri.Kategori), 1.8f),
            new RaporSutunu("Puan", nameof(RiskRaporSatiri.RiskPuani), 0.7f, null, TextAlignment.MiddleRight),
            new RaporSutunu("Seviye", nameof(RiskRaporSatiri.SeviyeAdi), 0.9f, null, TextAlignment.MiddleCenter, SeviyeRengi),
            new RaporSutunu("YZ Tahmini", nameof(RiskRaporSatiri.YzTahmini), 1, "{0:P0}", TextAlignment.MiddleRight));
    }
}
