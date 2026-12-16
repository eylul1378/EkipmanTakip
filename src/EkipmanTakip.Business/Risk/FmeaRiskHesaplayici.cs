namespace EkipmanTakip.Business.Risk;

/// <summary>
/// Standart FMEA: puanlar sabit eşiklere göre verilir (tüm ekipmanlar aynı ölçüyle değerlendirilir).
/// </summary>
public class FmeaRiskHesaplayici : RiskHesaplayiciBase
{
    public override string Ad => "Standart FMEA";

    public override string Aciklama =>
        "Sabit eşikler: son 12 aydaki arıza sayısı, kritiklik, duruş süresi ve bakıma uyum.";

    protected override int OlasilikHesapla(RiskGirdisi g)
    {
        int puan = g.Son12AyArizaSayisi switch
        {
            <= 2 => 1,
            <= 4 => 2,
            <= 7 => 3,
            <= 11 => 4,
            _ => 5,
        };
        if (g.GecikenBakimGun > 30) puan++;
        if (g.YasYil >= 10) puan++;
        return puan;
    }

    protected override int SiddetHesapla(RiskGirdisi g)
    {
        int puan = (int)g.Kritiklik;
        if (g.OrtalamaDurusSaat >= 16) puan++;
        else if (g.OrtalamaDurusSaat > 0 && g.OrtalamaDurusSaat < 4) puan--;
        return puan;
    }

    protected override int TespitHesapla(RiskGirdisi g)
    {
        int puan = g.BakimUyumOrani switch
        {
            >= 0.9 => 1,
            >= 0.7 => 2,
            >= 0.5 => 3,
            >= 0.3 => 4,
            _ => 5,
        };
        if (g.GecikenBakimGun > 30) puan++;
        return puan;
    }
}
