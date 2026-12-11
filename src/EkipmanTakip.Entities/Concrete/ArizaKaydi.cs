using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>Bir ekipman için bildirilen arıza.</summary>
public class ArizaKaydi : BaseEntity
{
    [Display(Name = "Ekipman")]
    public int EkipmanId { get; set; }
    public Ekipman Ekipman { get; set; } = null!;

    [Display(Name = "Bildiren")]
    public int BildirenKullaniciId { get; set; }
    public Kullanici BildirenKullanici { get; set; } = null!;

    [Display(Name = "Atanan Teknisyen")]
    public int? AtananTeknisyenId { get; set; }
    public Kullanici? AtananTeknisyen { get; set; }

    [Required, MaxLength(150)]
    [Display(Name = "Başlık")]
    public string Baslik { get; set; } = string.Empty;

    [MaxLength(2000)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Arıza Tarihi")]
    public DateTime ArizaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Çözüm Tarihi")]
    public DateTime? CozumTarihi { get; set; }

    [Display(Name = "Öncelik")]
    public OncelikSeviyesi Oncelik { get; set; } = OncelikSeviyesi.Normal;

    public ArizaDurumu Durum { get; set; } = ArizaDurumu.Acik;

    [MaxLength(2000)]
    [Display(Name = "Yapılan Çözüm")]
    public string? CozumAciklamasi { get; set; }

    [Display(Name = "Duruş Süresi (Saat)")]
    public double DurusSuresiSaat { get; set; }

    [Display(Name = "Maliyet (₺)")]
    public decimal Maliyet { get; set; }

    [Display(Name = "Kapalı mı")]
    public bool KapaliMi => Durum is ArizaDurumu.Cozuldu or ArizaDurumu.Iptal;

    public override string ToString() => $"#{Id} {Baslik}";
}
