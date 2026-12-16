using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Risk;

/// <summary>
/// Hesaplayıcıların ortak iskeleti: üç FMEA puanı hesaplanır, 1-5 aralığına sıkıştırılır,
/// çarpılarak RPN bulunur, seviye ve öneriler eklenir. Alt sınıflar sadece üç puanın
/// nasıl hesaplanacağını belirler (Template Method + Strategy).
/// </summary>
public abstract class RiskHesaplayiciBase : IRiskHesaplayici
{
    public abstract string Ad { get; }
    public abstract string Aciklama { get; }

    public RiskSonucu Hesapla(RiskGirdisi girdi)
    {
        int olasilik = Sinirla(OlasilikHesapla(girdi));
        int siddet = Sinirla(SiddetHesapla(girdi));
        int tespit = Sinirla(TespitHesapla(girdi));
        var seviye = SeviyeBelirle(olasilik * siddet * tespit);
        return new RiskSonucu(olasilik, siddet, tespit, seviye, OnerileriOlustur(girdi, seviye));
    }

    /// <summary>Arızanın meydana gelme olasılığı (1 = çok düşük, 5 = çok yüksek).</summary>
    protected abstract int OlasilikHesapla(RiskGirdisi g);

    /// <summary>Arıza olursa etkisinin büyüklüğü (1 = önemsiz, 5 = üretimi durdurur).</summary>
    protected abstract int SiddetHesapla(RiskGirdisi g);

    /// <summary>Arızanın önceden fark edilme zorluğu (1 = kolay fark edilir, 5 = habersiz gelir).</summary>
    protected abstract int TespitHesapla(RiskGirdisi g);

    /// <summary>RPN aralıklarına göre risk seviyesi (tasarım dokümanındaki tablo).</summary>
    public static RiskSeviyesi SeviyeBelirle(int riskPuani) => riskPuani switch
    {
        >= 100 => RiskSeviyesi.Kritik,
        >= 60 => RiskSeviyesi.Yuksek,
        >= 25 => RiskSeviyesi.Orta,
        _ => RiskSeviyesi.Dusuk,
    };

    protected static int Sinirla(int puan) => Math.Clamp(puan, 1, 5);

    /// <summary>Ölçümlere bakarak okunabilir öneriler üretir.</summary>
    protected virtual string OnerileriOlustur(RiskGirdisi g, RiskSeviyesi seviye)
    {
        var oneriler = new List<string>();
        if (g.AcikArizaVar)
            oneriler.Add("Açık arıza var: çözülmeden önce ekipman yakından izlenmeli.");
        if (g.GecikenBakimGun > 0)
            oneriler.Add($"Bakım {g.GecikenBakimGun} gün gecikmiş: en kısa sürede yapılmalı.");
        if (g.Son12AyArizaSayisi >= 8)
            oneriler.Add($"Son 12 ayda {g.Son12AyArizaSayisi} arıza: kök neden analizi yapılmalı.");
        if (g.OrtalamaDurusSaat >= 16)
            oneriler.Add($"Arıza başına ortalama {g.OrtalamaDurusSaat:0} saat duruş: yedek parça stoku gözden geçirilmeli.");
        if (g.BakimUyumOrani < 0.5)
            oneriler.Add($"Zamanında yapılan bakım oranı %{g.BakimUyumOrani * 100:0}: bakım planına uyum artırılmalı.");
        if (g.YasYil >= 10)
            oneriler.Add($"Ekipman {g.YasYil:0} yaşında: yenileme değerlendirilmeli.");
        if (oneriler.Count == 0)
            oneriler.Add(seviye <= RiskSeviyesi.Orta
                ? "Mevcut bakım düzeni sürdürülmeli."
                : "Bakım periyodu kısaltılmalı ve ekipman yakından izlenmeli.");
        return string.Join(" ", oneriler);
    }
}
