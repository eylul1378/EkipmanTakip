using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Risk;

/// <summary>
/// Bir ekipmanın risk hesaplamasında kullanılan ölçümleri (belirli bir tarih itibarıyla).
/// Hesaplayıcılar sadece bu sınıfı görür; verinin nereden geldiğini bilmez.
/// </summary>
public class RiskGirdisi
{
    public KritiklikSeviyesi Kritiklik { get; init; }

    /// <summary>Ekipmanın yaşı (yıl).</summary>
    public double YasYil { get; init; }

    public int Son12AyArizaSayisi { get; init; }

    public int Son3AyArizaSayisi { get; init; }

    /// <summary>Son 12 ayda kapanan arızaların ortalama duruş süresi (saat).</summary>
    public double OrtalamaDurusSaat { get; init; }

    /// <summary>Planlardan en çok gecikmiş olanın gecikme günü (gecikme yoksa 0).</summary>
    public int GecikenBakimGun { get; init; }

    /// <summary>Son 12 ayda planlı bakımların zamanında (en fazla 7 gün gecikmeyle) yapılma oranı (0-1).</summary>
    public double BakimUyumOrani { get; init; }

    /// <summary>Son bakımdan bu yana geçen gün (hiç bakım yoksa ekipman yaşı kadar).</summary>
    public int SonBakimdanGecenGun { get; init; }

    public bool AcikArizaVar { get; init; }

    /// <summary>Aynı kategorideki ekipmanların ortalama arıza puanı (Son12Ay + 2 × Son3Ay).</summary>
    public double KategoriOrtalamaArizaPuani { get; set; }

    /// <summary>Son arızaları daha ağır sayan arıza puanı.</summary>
    public double ArizaPuani => Son12AyArizaSayisi + 2 * Son3AyArizaSayisi;
}
