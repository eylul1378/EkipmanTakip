using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>Arıza ve bakım takibi yapılan ekipman. Sistemin merkezi varlığıdır.</summary>
public class Ekipman : BaseEntity
{
    [Required, MaxLength(30)]
    [Display(Name = "Ekipman Kodu")]
    public string Kod { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    [Display(Name = "Ekipman Adı")]
    public string Ad { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Marka { get; set; }

    [MaxLength(100)]
    public string? Model { get; set; }

    [MaxLength(100)]
    [Display(Name = "Seri No")]
    public string? SeriNo { get; set; }

    [Display(Name = "Alım Tarihi")]
    public DateTime AlimTarihi { get; set; } = DateTime.Today;

    [Display(Name = "Garanti Bitiş")]
    public DateTime? GarantiBitisTarihi { get; set; }

    [Display(Name = "Alım Bedeli (₺)")]
    public decimal AlimBedeli { get; set; }

    public KritiklikSeviyesi Kritiklik { get; set; } = KritiklikSeviyesi.Orta;

    public EkipmanDurumu Durum { get; set; } = EkipmanDurumu.Calisiyor;

    [MaxLength(1000)]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }
    public Kategori Kategori { get; set; } = null!;

    [Display(Name = "Lokasyon")]
    public int LokasyonId { get; set; }
    public Lokasyon Lokasyon { get; set; } = null!;

    public ICollection<ArizaKaydi> ArizaKayitlari { get; set; } = new List<ArizaKaydi>();
    public ICollection<BakimPlani> BakimPlanlari { get; set; } = new List<BakimPlani>();
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();
    public ICollection<RiskDegerlendirmesi> RiskDegerlendirmeleri { get; set; } = new List<RiskDegerlendirmesi>();

    /// <summary>Ekipmanın yıl cinsinden yaşı (hesaplanan alan, veritabanına yazılmaz).</summary>
    [Display(Name = "Yaş (Yıl)")]
    public double Yas => Math.Round((DateTime.Today - AlimTarihi).TotalDays / 365.25, 1);

    [Display(Name = "Garantide mi")]
    public bool GarantideMi => GarantiBitisTarihi.HasValue && GarantiBitisTarihi.Value >= DateTime.Today;

    /// <summary>Açılır listelerde gösterilen "KOD - Ad" yazısı (veritabanına yazılmaz).</summary>
    public string KodVeAd => $"{Kod} - {Ad}";

    public override string ToString() => KodVeAd;
}
