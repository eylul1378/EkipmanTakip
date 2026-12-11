using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>Sisteme giriş yapan kullanıcı (yönetici, teknisyen veya operatör).</summary>
public class Kullanici : BaseEntity
{
    [Required, MaxLength(50)]
    [Display(Name = "Kullanıcı Adı")]
    public string KullaniciAdi { get; set; } = string.Empty;

    /// <summary>Şifre düz metin olarak değil, tuzlanmış (salt) özet olarak saklanır.</summary>
    [Required, MaxLength(256)]
    public string SifreHash { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "E-posta")]
    public string? Eposta { get; set; }

    [MaxLength(20)]
    public string? Telefon { get; set; }

    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Operator;

    [Display(Name = "Son Giriş")]
    public DateTime? SonGirisTarihi { get; set; }

    /// <summary>Kapsülleme: ad ve soyaddan türetilen, sadece okunabilen alan.</summary>
    [Display(Name = "Ad Soyad")]
    public string AdSoyad => $"{Ad} {Soyad}";

    public ICollection<ArizaKaydi> BildirdigiArizalar { get; set; } = new List<ArizaKaydi>();
    public ICollection<ArizaKaydi> AtananArizalar { get; set; } = new List<ArizaKaydi>();
    public ICollection<BakimKaydi> YaptigiBakimlar { get; set; } = new List<BakimKaydi>();

    public override string ToString() => AdSoyad;
}
