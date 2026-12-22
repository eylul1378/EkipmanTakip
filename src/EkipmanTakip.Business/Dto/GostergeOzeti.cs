using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dto;

/// <summary>Gösterge panelinde gösterilen özet bilgiler.</summary>
public class GostergeOzeti
{
    public int ToplamEkipman { get; init; }
    public int CalisanEkipman { get; init; }
    public int ArizaliEkipman { get; init; }
    public int BakimdaEkipman { get; init; }
    public int AcikAriza { get; init; }

    /// <summary>Henüz teknisyen atanmamış açık arıza sayısı.</summary>
    public int AtanmamisAriza { get; init; }
    public int GecikenBakim { get; init; }
    public int BuAyArizaSayisi { get; init; }
    public decimal BuAyMaliyet { get; init; }

    /// <summary>Son 8 haftanın her sonunda açık olan arıza sayısı (eskiden yeniye).</summary>
    public List<double> HaftalikAcikArizalar { get; init; } = new();

    /// <summary>Son 8 ayın arıza ve bakım maliyeti (eskiden yeniye).</summary>
    public List<double> AylikMaliyetler { get; init; } = new();

    /// <summary>Son 8 ayın her sonunda kritik risk seviyesindeki ekipman sayısı (eskiden yeniye, sonuncusu bugün).</summary>
    public List<double> AylikKritikEkipmanlar { get; init; } = new();

    /// <summary>Yapay zekaya göre 30 gün içinde arızalanma olasılığı en yüksek ekipman; tahmin yoksa boş.</summary>
    public TahminSatiri? EnYuksekTahmin { get; init; }
    public List<YaklasanBakimSatiri> YaklasanBakimlar { get; init; } = new();
    public List<AcikArizaSatiri> AcikArizalar { get; init; } = new();

    /// <summary>Son 12 ayın her ayındaki arıza sayısı (eskiden yeniye).</summary>
    public List<GrafikNoktasi> AylikArizalar { get; init; } = new();

    /// <summary>Son 12 ayda kategorilere göre arıza sayısı (çoktan aza).</summary>
    public List<GrafikNoktasi> KategoriArizalari { get; init; } = new();

    /// <summary>Ekipmanların son risk değerlendirmesine göre seviye dağılımı.</summary>
    public List<GrafikNoktasi> RiskDagilimi { get; init; } = new();

    /// <summary>Tesis planı: her lokasyondaki ekipmanlar (en riskli lokasyon ve ekipman önce).</summary>
    public List<HaritaLokasyonu> Harita { get; init; } = new();
}

/// <summary>Yapay zekanın arıza beklediği ekipman ve olasılığı (0-1).</summary>
public sealed record TahminSatiri(int EkipmanId, string Kod, string EkipmanAdi, double Olasilik);

/// <summary>Tesis planındaki bir lokasyon ve içindeki ekipmanlar.</summary>
public class HaritaLokasyonu
{
    public int Id { get; init; }
    public string Ad { get; init; } = string.Empty;
    public string TamAd { get; init; } = string.Empty;
    public List<HaritaEkipmani> Ekipmanlar { get; init; } = new();

    public int Say(RiskSeviyesi seviye) => Ekipmanlar.Count(e => e.Seviye == seviye);
}

/// <summary>Tesis planındaki bir altıgen: ekipman, son risk değerlendirmesi ve durumu.</summary>
public class HaritaEkipmani
{
    public int Id { get; init; }
    public string Kod { get; init; } = string.Empty;
    public string Ad { get; init; } = string.Empty;
    public EkipmanDurumu Durum { get; init; }

    /// <summary>Henüz risk değerlendirmesi yapılmamış ekipmanda boş.</summary>
    public RiskSeviyesi? Seviye { get; init; }
    public int RiskPuani { get; init; }
}

/// <summary>Grafikteki bir nokta / dilim: etiket ve değer.</summary>
public class GrafikNoktasi
{
    public string Etiket { get; init; } = string.Empty;
    public int Deger { get; init; }

    /// <summary>Risk dağılımında dilimin rengini seçmek için seviye (diğer grafiklerde boş).</summary>
    public RiskSeviyesi? Seviye { get; init; }
}

/// <summary>Gösterge panelindeki bakım tablosunun bir satırı.</summary>
public class YaklasanBakimSatiri
{
    [Browsable(false)]
    public int PlanId { get; init; }

    [Browsable(false)]
    public int EkipmanId { get; init; }

    [Browsable(false)]
    public string Kod { get; init; } = string.Empty;

    [Browsable(false)]
    public string EkipmanAdi { get; init; } = string.Empty;

    [Display(Name = "Ekipman")]
    public string Ekipman { get; init; } = string.Empty;

    [Display(Name = "Bakım Planı")]
    public string Plan { get; init; } = string.Empty;

    [Display(Name = "Bakım Tarihi")]
    [DisplayFormat(DataFormatString = "dd.MM.yyyy")]
    public DateTime Tarih { get; init; }

    [Display(Name = "Durum")]
    public string Durum => GecikmeGun switch
    {
        > 0 => $"{GecikmeGun} gün gecikti",
        0 => "Bugün",
        _ => $"{-GecikmeGun} gün kaldı",
    };

    [Browsable(false)]
    public int GecikmeGun => (DateTime.Today - Tarih.Date).Days;
}

/// <summary>Gösterge panelindeki açık arıza tablosunun bir satırı.</summary>
public class AcikArizaSatiri
{
    [Browsable(false)]
    public int ArizaId { get; init; }

    [Browsable(false)]
    public string Kod { get; init; } = string.Empty;

    [Browsable(false)]
    public string EkipmanAdi { get; init; } = string.Empty;

    [Display(Name = "Ekipman")]
    public string Ekipman { get; init; } = string.Empty;

    [Display(Name = "Arıza")]
    public string Baslik { get; init; } = string.Empty;

    [Display(Name = "Öncelik")]
    public OncelikSeviyesi Oncelik { get; init; }

    [Display(Name = "Durum")]
    public ArizaDurumu Durum { get; init; }

    [Display(Name = "Bildirim Tarihi")]
    [DisplayFormat(DataFormatString = "dd.MM.yyyy HH:mm")]
    public DateTime Tarih { get; init; }

    [Display(Name = "Teknisyen")]
    public string Teknisyen { get; init; } = "-";
}
