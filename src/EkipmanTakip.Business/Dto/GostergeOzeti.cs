using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dto;

/// <summary>Gösterge panelinde gösterilen özet bilgiler.</summary>
public class GostergeOzeti
{
    public int ToplamEkipman { get; init; }
    public int ArizaliEkipman { get; init; }
    public int AcikAriza { get; init; }
    public int GecikenBakim { get; init; }
    public int BuAyArizaSayisi { get; init; }
    public decimal BuAyMaliyet { get; init; }
    public List<YaklasanBakimSatiri> YaklasanBakimlar { get; init; } = new();
    public List<AcikArizaSatiri> AcikArizalar { get; init; } = new();
}

/// <summary>Gösterge panelindeki bakım tablosunun bir satırı.</summary>
public class YaklasanBakimSatiri
{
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
