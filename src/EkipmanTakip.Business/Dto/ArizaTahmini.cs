using EkipmanTakip.Business.Risk;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dto;

/// <summary>Yapay zeka ekranındaki bir satır: ekipman, 30 gün içinde arıza olasılığı ve dayanakları.</summary>
public class ArizaTahmini
{
    public Ekipman Ekipman { get; init; } = null!;

    /// <summary>Sonraki 30 günde arıza olasılığı (0-1).</summary>
    public double Olasilik { get; init; }

    /// <summary>Olasılığın yüzde karşılığı (tablodaki çubuk için).</summary>
    public int OlasilikYuzde => (int)Math.Round(Olasilik * 100);

    public RiskGirdisi Girdi { get; init; } = null!;

    /// <summary>FMEA ile hesaplanan son risk seviyesi (varsa), kıyas için.</summary>
    public RiskSeviyesi? RiskSeviyesi { get; init; }

    public string TahminSeviyesi => Olasilik switch
    {
        >= 0.75 => "Çok yüksek",
        >= 0.5 => "Yüksek",
        >= 0.25 => "Orta",
        _ => "Düşük",
    };

    // Tabloda ayrı sütun olarak göstermek için girdinin öne çıkan değerleri.
    public int Son3AyAriza => Girdi.Son3AyArizaSayisi;
    public int Son12AyAriza => Girdi.Son12AyArizaSayisi;
    public int BakimGecikmesi => Girdi.GecikenBakimGun;
    public double BakimUyumu => Girdi.BakimUyumOrani;
    public double Yas => Girdi.YasYil;
}
