namespace EkipmanTakip.Business.Risk;

/// <summary>
/// Geçmiş veriye dayalı yöntem: ekipman kendi kategorisindeki benzerleriyle karşılaştırılır
/// ve son 3 aydaki arızalar daha ağır sayılır. Böylece "forkliftler arasında en sorunlu forklift"
/// gibi göreli bir değerlendirme yapılır.
/// </summary>
public class GecmisVeriRiskHesaplayici : RiskHesaplayiciBase
{
    public override string Ad => "Geçmiş veriye dayalı";

    public override string Aciklama =>
        "Kategori ortalamasına göre göreli arıza sıklığı, son 3 ayın ağırlığı ve bakım gecikmesi.";

    protected override int OlasilikHesapla(RiskGirdisi g)
    {
        // Kategori ortalamasının kaç katı arıza yapıyor?
        double oran = g.ArizaPuani / Math.Max(1.0, g.KategoriOrtalamaArizaPuani);
        int puan = oran switch
        {
            < 0.5 => 1,
            < 0.9 => 2,
            < 1.3 => 3,
            < 1.8 => 4,
            _ => 5,
        };
        if (g.AcikArizaVar) puan++;
        return puan;
    }

    protected override int SiddetHesapla(RiskGirdisi g)
    {
        int durusPuani = g.OrtalamaDurusSaat switch
        {
            < 5 => 1,
            < 8 => 2,
            < 12 => 3,
            < 20 => 4,
            _ => 5,
        };
        // Kritiklik ve duruş süresi eşit ağırlıkta.
        return (int)Math.Round((int)g.Kritiklik * 0.5 + durusPuani * 0.5, MidpointRounding.AwayFromZero);
    }

    protected override int TespitHesapla(RiskGirdisi g)
    {
        // Bakıma uyum ne kadar düşükse arıza o kadar habersiz gelir; mevcut gecikme bunu artırır.
        int uyumPuani = (int)Math.Round(5 - 4 * g.BakimUyumOrani);
        int gecikmeEki = g.GecikenBakimGun switch
        {
            > 30 => 2,
            > 7 => 1,
            _ => 0,
        };
        return uyumPuani + gecikmeEki;
    }
}
