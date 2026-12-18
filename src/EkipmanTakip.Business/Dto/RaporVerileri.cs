using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dto;

/// <summary>Raporlarda bir grubun özeti (kategori, bakım türü, teknisyen, risk seviyesi...).</summary>
public class GrupOzeti
{
    public string Ad { get; init; } = string.Empty;
    public int Sayi { get; init; }
    public decimal Maliyet { get; init; }
    public double Saat { get; init; }
}

/// <summary>Arıza raporunda en çok arızalanan ekipmanların bir satırı.</summary>
public class EkipmanArizaOzeti
{
    public string Kod { get; init; } = string.Empty;
    public string Ad { get; init; } = string.Empty;
    public string Kategori { get; init; } = string.Empty;
    public int ArizaSayisi { get; init; }
    public double DurusSaat { get; init; }
    public decimal Maliyet { get; init; }
}

/// <summary>Seçilen tarih aralığındaki arızaların ve maliyetlerin özeti.</summary>
public class ArizaRaporu
{
    public DateTime Baslangic { get; init; }
    public DateTime Bitis { get; init; }
    public int ToplamAriza { get; init; }
    public int CozulenAriza { get; init; }
    public int AcikAriza { get; init; }
    public decimal ToplamMaliyet { get; init; }
    public double ToplamDurusSaat { get; init; }

    /// <summary>Çözülen arızaların bildirimden çözüme ortalama süresi (saat).</summary>
    public double OrtalamaCozumSaat { get; init; }

    public List<GrupOzeti> Kategoriler { get; init; } = new();
    public List<EkipmanArizaOzeti> EnCokArizalanan { get; init; } = new();
    public List<ArizaKaydi> Arizalar { get; init; } = new();
}

/// <summary>Seçilen tarih aralığındaki bakımların ve plana uyumun özeti.</summary>
public class BakimRaporu
{
    public DateTime Baslangic { get; init; }
    public DateTime Bitis { get; init; }
    public int ToplamBakim { get; init; }

    /// <summary>Bir bakım planına bağlı olarak yapılan bakımlar.</summary>
    public int PlanliBakim { get; init; }

    /// <summary>Planlı bakımlardan zamanında (en fazla 7 gün gecikmeyle) yapılanlar.</summary>
    public int ZamanindaBakim { get; init; }

    public double UyumOrani => PlanliBakim == 0 ? 0 : (double)ZamanindaBakim / PlanliBakim;
    public decimal ToplamMaliyet { get; init; }
    public double ToplamSureSaat { get; init; }
    public List<GrupOzeti> Turler { get; init; } = new();
    public List<GrupOzeti> Teknisyenler { get; init; } = new();

    /// <summary>Bugün itibarıyla gecikmiş bakım planları (en çok geciken üstte).</summary>
    public List<BakimPlani> GecikenPlanlar { get; init; } = new();
}

/// <summary>Risk raporunun bir satırı: son FMEA değerlendirmesi ve yapay zeka tahmini.</summary>
public class RiskRaporSatiri
{
    public string Kod { get; init; } = string.Empty;
    public string Ad { get; init; } = string.Empty;
    public string Kategori { get; init; } = string.Empty;
    public int RiskPuani { get; init; }
    public RiskSeviyesi RiskSeviyesi { get; init; }
    public string SeviyeAdi { get; init; } = string.Empty;

    /// <summary>Yapay zekanın 30 günlük arıza olasılığı (0-1); hesaplanmadıysa null.</summary>
    public double? YzTahmini { get; init; }

    public string? Oneriler { get; init; }
}

/// <summary>Tüm ekipmanların güncel risk durumu.</summary>
public class RiskRaporu
{
    public DateTime Tarih { get; init; }
    public string HesaplamaYontemi { get; init; } = string.Empty;
    public List<GrupOzeti> Seviyeler { get; init; } = new();
    public List<RiskRaporSatiri> Satirlar { get; init; } = new();

    /// <summary>Kritik ve yüksek riskli ekipmanlar (önerileriyle).</summary>
    public List<RiskRaporSatiri> Oncelikliler => Satirlar.Where(s => s.RiskSeviyesi >= RiskSeviyesi.Yuksek).ToList();

    public int YzYuksekSayisi => Satirlar.Count(s => s.YzTahmini >= 0.5);
    public YapayZeka.ModelBasarisi? ModelBasarisi { get; init; }
}

/// <summary>Tek bir ekipmanın tüm geçmişi.</summary>
public class EkipmanKarti
{
    public Ekipman Ekipman { get; init; } = null!;
    public List<ArizaKaydi> Arizalar { get; init; } = new();
    public List<BakimKaydi> Bakimlar { get; init; } = new();
    public List<BakimPlani> Planlar { get; init; } = new();
    public RiskDegerlendirmesi? SonRisk { get; init; }

    public int Son12AyAriza => Arizalar.Count(a => a.ArizaTarihi > DateTime.Now.AddYears(-1) && a.Durum != ArizaDurumu.Iptal);
    public decimal ToplamArizaMaliyeti => Arizalar.Sum(a => a.Maliyet);
    public decimal ToplamBakimMaliyeti => Bakimlar.Sum(b => b.Maliyet);
    public double ToplamDurusSaat => Arizalar.Sum(a => a.DurusSuresiSaat);
}
