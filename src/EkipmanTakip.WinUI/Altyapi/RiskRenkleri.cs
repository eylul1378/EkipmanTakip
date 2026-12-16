using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>Risk seviyelerinin her ekranda aynı görünmesi için ortak renkler (yeşil → kırmızı).</summary>
internal static class RiskRenkleri
{
    public static readonly Color Dusuk = Color.FromArgb(67, 160, 71);
    public static readonly Color Orta = Color.FromArgb(253, 216, 53);
    public static readonly Color Yuksek = Color.FromArgb(251, 140, 0);
    public static readonly Color Kritik = Color.FromArgb(229, 57, 53);

    public static Color Renk(RiskSeviyesi seviye) => seviye switch
    {
        RiskSeviyesi.Kritik => Kritik,
        RiskSeviyesi.Yuksek => Yuksek,
        RiskSeviyesi.Orta => Orta,
        _ => Dusuk,
    };

    /// <summary>Renkli zemin üzerinde okunacak yazı rengi (sarı zeminde koyu, diğerlerinde beyaz).</summary>
    public static Color YaziRengi(RiskSeviyesi seviye) => seviye == RiskSeviyesi.Orta ? Color.FromArgb(60, 60, 60) : Color.White;

    /// <summary>5×5 matristeki bir kutunun rengi (Olasılık × Şiddet çarpımına göre).</summary>
    public static Color MatrisRengi(int olasilik, int siddet) => (olasilik * siddet) switch
    {
        <= 4 => Dusuk,
        <= 9 => Orta,
        <= 15 => Yuksek,
        _ => Kritik,
    };
}
