namespace EkipmanTakip.Business.YapayZeka;

/// <summary>
/// Modelin, eğitimde hiç görmediği son aylardaki veriyle ölçülen başarısı.
/// Ekranda ve raporda gösterilir; modelle birlikte dosyaya kaydedilir.
/// </summary>
public class ModelBasarisi
{
    public DateTime EgitimTarihi { get; set; }

    /// <summary>Eğitildiği verinin özeti (ekipman ve arıza sayısı, son arıza). Veri değişince model yeniden eğitilir.</summary>
    public string VeriImzasi { get; set; } = string.Empty;

    /// <summary>Eğitimde kullanılan satır sayısı.</summary>
    public int EgitimSatirSayisi { get; set; }

    /// <summary>Başarı ölçümünde kullanılan (eğitimde görülmeyen) satır sayısı.</summary>
    public int TestSatirSayisi { get; set; }

    /// <summary>Doğru tahmin oranı (0-1).</summary>
    public double Dogruluk { get; set; }

    /// <summary>AUC: modelin arızalıyı arızasızdan ayırma gücü (0.5 = yazı tura, 1 = kusursuz).</summary>
    public double Auc { get; set; }

    /// <summary>"Arıza olacak" dediklerinin ne kadarı gerçekten arıza yaptı (0-1).</summary>
    public double Kesinlik { get; set; }

    /// <summary>Gerçekten arıza yapanların ne kadarını önceden yakaladı (0-1).</summary>
    public double Duyarlilik { get; set; }

    public double F1 { get; set; }

    /// <summary>Test verisinde 30 gün içinde arıza yapan ekipman oranı (kıyas için).</summary>
    public double GercekArizaOrani { get; set; }

    /// <summary>Modelin en riskli bulduğu %25'lik dilimde gerçekten arıza yapanların oranı.</summary>
    public double EnRiskliCeyrekArizaOrani { get; set; }

    /// <summary>En riskli dilimin genel orana göre kaç kat isabetli olduğu (1 = rastgele seçimle aynı).</summary>
    public double IsabetKati => GercekArizaOrani == 0 ? 0 : EnRiskliCeyrekArizaOrani / GercekArizaOrani;

    /// <summary>Özelliklerin önemi: o özellik karıştırılınca AUC ne kadar düşüyor.</summary>
    public List<OzellikOnemi> OzellikOnemleri { get; set; } = new();
}

public class OzellikOnemi
{
    public string Ad { get; set; } = string.Empty;
    public double Onem { get; set; }
}
