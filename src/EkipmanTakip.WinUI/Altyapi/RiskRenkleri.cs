using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>Risk seviyelerinin her ekranda aynı görünmesi için ortak renkler (yeşil → kırmızı).</summary>
internal static class RiskRenkleri
{
    public static readonly Color Dusuk = Renkler.Acik.Yesil;
    public static readonly Color Orta = Renkler.Acik.Sari;
    public static readonly Color Yuksek = Renkler.Acik.Turuncu;
    public static readonly Color Kritik = Renkler.Acik.Kirmizi;

    public static Color Renk(RiskSeviyesi seviye) => seviye switch
    {
        RiskSeviyesi.Kritik => Kritik,
        RiskSeviyesi.Yuksek => Yuksek,
        RiskSeviyesi.Orta => Orta,
        _ => Dusuk,
    };

    /// <summary>Seviyenin ekrandaki rengi (koyu temada biraz daha parlak); raporlar her zaman <see cref="Renk"/> kullanır.</summary>
    public static Color EkranRengi(RiskSeviyesi? seviye) => seviye switch
    {
        RiskSeviyesi.Kritik => Renkler.Simdiki.Kirmizi,
        RiskSeviyesi.Yuksek => Renkler.Simdiki.Turuncu,
        RiskSeviyesi.Orta => Renkler.Simdiki.Sari,
        RiskSeviyesi.Dusuk => Renkler.Simdiki.Yesil,
        _ => Renkler.Simdiki.Kenar,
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
