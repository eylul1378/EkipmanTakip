using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Risk;

/// <summary>Bir ekipmanın hesaplamada kullanılacak kayıtları.</summary>
public record EkipmanVerisi(Ekipman Ekipman, List<ArizaKaydi> Arizalar, List<BakimKaydi> Bakimlar, List<BakimPlani> Planlar);

/// <summary>
/// Arıza, bakım ve plan kayıtlarından istenen tarih itibarıyla risk girdilerini hesaplar.
/// Hem "Riskleri Hesapla" düğmesi (bugün) hem de örnek veri (geçmiş aylar) aynı kodu kullanır.
/// </summary>
public static class RiskGirdisiOlusturucu
{
    /// <summary>Planlı bakım bu kadar güne kadar gecikmişse hâlâ "zamanında" sayılır.</summary>
    private const int ToleransGun = 7;

    public static List<(Ekipman Ekipman, RiskGirdisi Girdi)> Olustur(IEnumerable<EkipmanVerisi> veriler, DateTime tarih)
    {
        var sonuc = veriler.Select(v => (v.Ekipman, Girdi: Olustur(v, tarih))).ToList();

        // Geçmiş veriye dayalı yöntem için kategori ortalamaları.
        foreach (var grup in sonuc.GroupBy(s => KategoriAnahtari(s.Ekipman)))
        {
            double ortalama = grup.Average(s => s.Girdi.ArizaPuani);
            foreach (var s in grup)
                s.Girdi.KategoriOrtalamaArizaPuani = ortalama;
        }
        return sonuc;
    }

    public static RiskGirdisi Olustur(EkipmanVerisi v, DateTime tarih)
    {
        var e = v.Ekipman;
        var yilOnce = tarih.AddDays(-365);
        var ucAyOnce = tarih.AddDays(-91);

        var arizalar = v.Arizalar.Where(a => a.Durum != ArizaDurumu.Iptal && a.ArizaTarihi <= tarih).ToList();
        var sonYil = arizalar.Where(a => a.ArizaTarihi > yilOnce).ToList();
        var kapananlar = sonYil.Where(a => a.CozumTarihi.HasValue && a.CozumTarihi <= tarih).ToList();
        var bakimlar = v.Bakimlar.Where(b => b.BakimTarihi <= tarih).OrderBy(b => b.BakimTarihi).ToList();

        return new RiskGirdisi
        {
            Kritiklik = e.Kritiklik,
            YasYil = Math.Max(0, (tarih - e.AlimTarihi).TotalDays / 365.25),
            Son12AyArizaSayisi = sonYil.Count,
            Son3AyArizaSayisi = sonYil.Count(a => a.ArizaTarihi > ucAyOnce),
            OrtalamaDurusSaat = kapananlar.Count == 0 ? 0 : kapananlar.Average(a => a.DurusSuresiSaat),
            AcikArizaVar = arizalar.Any(a => a.CozumTarihi == null || a.CozumTarihi > tarih),
            GecikenBakimGun = v.Planlar.Count == 0 ? 0 : v.Planlar.Max(p => GecikmeGunu(p, bakimlar, tarih)),
            BakimUyumOrani = UyumOrani(v.Planlar, bakimlar, yilOnce),
            SonBakimdanGecenGun = (int)(tarih - (bakimlar.LastOrDefault()?.BakimTarihi ?? e.AlimTarihi)).TotalDays,
        };
    }

    /// <summary>Planın verilen tarihteki gecikmesi. Bugün için planın kendi tarihi, geçmiş için bakım kayıtları kullanılır.</summary>
    private static int GecikmeGunu(BakimPlani p, List<BakimKaydi> bakimlar, DateTime tarih)
    {
        DateTime? vade;
        if (tarih.Date >= DateTime.Today)
            vade = p.SonrakiBakimTarihi;
        else
        {
            var son = bakimlar.LastOrDefault(b => PlanaAit(b, p));
            vade = son?.BakimTarihi.Date.AddDays(p.PeriyotGun);
        }
        return vade == null ? 0 : Math.Max(0, (tarih.Date - vade.Value.Date).Days);
    }

    /// <summary>Son 12 aydaki planlı bakımların kaçı bir önceki bakım + periyot tarihinde (tolerans içinde) yapılmış?</summary>
    private static double UyumOrani(List<BakimPlani> planlar, List<BakimKaydi> bakimlar, DateTime baslangic)
    {
        int toplam = 0, zamaninda = 0;
        foreach (var p in planlar)
        {
            var planBakimlari = bakimlar.Where(b => PlanaAit(b, p)).ToList();
            for (int i = 1; i < planBakimlari.Count; i++)
            {
                if (planBakimlari[i].BakimTarihi < baslangic)
                    continue;
                var vade = planBakimlari[i - 1].BakimTarihi.Date.AddDays(p.PeriyotGun);
                toplam++;
                if ((planBakimlari[i].BakimTarihi.Date - vade).Days <= ToleransGun)
                    zamaninda++;
            }
        }
        // Ölçecek bakım yoksa ne iyi ne kötü sayılır.
        return toplam == 0 ? 0.5 : (double)zamaninda / toplam;
    }

    // Örnek veri üretilirken kayıtların Id'si henüz yoktur; bu yüzden nesne referansı da kontrol edilir.
    private static bool PlanaAit(BakimKaydi b, BakimPlani p)
        => ReferenceEquals(b.BakimPlani, p) || (p.Id > 0 && b.BakimPlaniId == p.Id);

    private static object KategoriAnahtari(Ekipman e) => e.KategoriId > 0 ? e.KategoriId : e.Kategori;

    /// <summary>Hesaplanan sonucu veritabanına yazılacak değerlendirme kaydına çevirir.</summary>
    public static RiskDegerlendirmesi KayitOlustur(Ekipman e, RiskSonucu s, IRiskHesaplayici yontem, DateTime tarih)
        => new()
        {
            Ekipman = e.Id > 0 ? null! : e,
            EkipmanId = e.Id,
            DegerlendirmeTarihi = tarih,
            Olasilik = s.Olasilik,
            Siddet = s.Siddet,
            Tespit = s.Tespit,
            RiskPuani = s.RiskPuani,
            RiskSeviyesi = s.Seviye,
            HesaplamaYontemi = yontem.Ad,
            Oneriler = s.Oneriler,
            OlusturmaTarihi = tarih,
        };
}
