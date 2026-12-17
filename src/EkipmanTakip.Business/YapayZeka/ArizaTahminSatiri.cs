using EkipmanTakip.Business.Risk;
using Microsoft.ML.Data;

namespace EkipmanTakip.Business.YapayZeka;

/// <summary>
/// Modelin gördüğü bir satır: bir ekipmanın belli bir tarihteki durumu (özellikler)
/// ve o tarihten sonraki 30 gün içinde arıza yapıp yapmadığı (etiket).
/// </summary>
public class ArizaTahminSatiri
{
    public float Kritiklik { get; set; }
    public float YasYil { get; set; }
    public float Son12AyAriza { get; set; }
    public float Son3AyAriza { get; set; }
    public float OrtalamaDurusSaat { get; set; }
    public float GecikenBakimGun { get; set; }
    public float BakimUyumOrani { get; set; }
    public float SonBakimdanGecenGun { get; set; }
    public float AcikArizaVar { get; set; }
    public float KategoriArizaOrtalamasi { get; set; }

    /// <summary>Etiket: sonraki 30 günde arıza oldu mu?</summary>
    [ColumnName("Label")]
    public bool ArizaOldu { get; set; }

    /// <summary>Modele giren özelliklerin adları ve ekranda görünen Türkçe karşılıkları.</summary>
    public static readonly IReadOnlyDictionary<string, string> Ozellikler = new Dictionary<string, string>
    {
        [nameof(Kritiklik)] = "Kritiklik",
        [nameof(YasYil)] = "Ekipman yaşı",
        [nameof(Son12AyAriza)] = "Son 12 ay arıza",
        [nameof(Son3AyAriza)] = "Son 3 ay arıza",
        [nameof(OrtalamaDurusSaat)] = "Ort. duruş süresi",
        [nameof(GecikenBakimGun)] = "Bakım gecikmesi",
        [nameof(BakimUyumOrani)] = "Bakıma uyum oranı",
        [nameof(SonBakimdanGecenGun)] = "Son bakımdan geçen gün",
        [nameof(AcikArizaVar)] = "Açık arıza",
        [nameof(KategoriArizaOrtalamasi)] = "Kategori arıza ortalaması",
    };

    public static ArizaTahminSatiri Olustur(RiskGirdisi g, bool arizaOldu = false) => new()
    {
        Kritiklik = (float)g.Kritiklik,
        YasYil = (float)g.YasYil,
        Son12AyAriza = g.Son12AyArizaSayisi,
        Son3AyAriza = g.Son3AyArizaSayisi,
        OrtalamaDurusSaat = (float)g.OrtalamaDurusSaat,
        GecikenBakimGun = g.GecikenBakimGun,
        BakimUyumOrani = (float)g.BakimUyumOrani,
        SonBakimdanGecenGun = g.SonBakimdanGecenGun,
        AcikArizaVar = g.AcikArizaVar ? 1 : 0,
        KategoriArizaOrtalamasi = (float)g.KategoriOrtalamaArizaPuani,
        ArizaOldu = arizaOldu,
    };
}

/// <summary>Modelin bir satır için çıktısı.</summary>
public class ArizaTahminCiktisi
{
    [ColumnName("PredictedLabel")]
    public bool ArizaBekleniyor { get; set; }

    /// <summary>Sonraki 30 günde arıza olasılığı (0-1).</summary>
    public float Probability { get; set; }

    public float Score { get; set; }
}
