using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Risk;

/// <summary>Bir risk hesaplamasının sonucu: FMEA puanları, RPN, seviye ve öneriler.</summary>
public record RiskSonucu(int Olasilik, int Siddet, int Tespit, RiskSeviyesi Seviye, string Oneriler)
{
    /// <summary>Risk Öncelik Sayısı (RPN) = Olasılık × Şiddet × Tespit (1-125).</summary>
    public int RiskPuani => Olasilik * Siddet * Tespit;
}
