using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Raporlar;

/// <summary>Ekipman geçmiş kartı: bir ekipmanın bilgileri, risk durumu, planları, arıza ve bakım geçmişi.</summary>
public class EkipmanKartiBelgesi : RaporBase
{
    private readonly EkipmanKarti _k;

    public EkipmanKartiBelgesi(EkipmanKarti kart)
    {
        _k = kart;
        Hazirla();
    }

    public override string RaporAdi => "Ekipman Geçmiş Kartı";

    protected override string AltBaslik => $"{_k.Ekipman.Kod} - {_k.Ekipman.Ad}";

    public override string DosyaAdi => $"Ekipman Karti {_k.Ekipman.Kod}";

    protected override void IcerikOlustur(Band ust, ref float y)
    {
        var e = _k.Ekipman;
        var risk = _k.SonRisk;
        OzetKutulari(ust, ref y,
            (_k.Son12AyAriza.ToString(), "Son 12 ay arıza"),
            ($"{_k.ToplamDurusSaat:N0} sa", "Toplam duruş"),
            ($"{_k.ToplamArizaMaliyeti:N0} ₺", "Arıza maliyeti"),
            ($"{_k.ToplamBakimMaliyeti:N0} ₺", "Bakım maliyeti"),
            (risk == null ? "-" : $"{risk.RiskPuani} · {risk.RiskSeviyesi.GorunenAd()}", "FMEA risk"),
            (risk?.YapayZekaTahmini is { } yz ? $"%{yz * 100:0}" : "-", "YZ: 30 günde arıza"));

        // Ekipman bilgileri iki sütunlu bir tabloda.
        BolumBasligi(ust, ref y, "Ekipman Bilgileri");
        var bilgiler = new (string, string)[]
        {
            ("Kategori", e.Kategori?.Ad ?? "-"), ("Lokasyon", e.Lokasyon?.TamAd ?? "-"),
            ("Marka / Model", $"{e.Marka} {e.Model}".Trim()), ("Seri no", e.SeriNo ?? "-"),
            ("Alım tarihi", $"{e.AlimTarihi:dd.MM.yyyy} ({e.Yas:0.#} yıl)"), ("Alım bedeli", $"{e.AlimBedeli:N0} ₺"),
            ("Garanti bitişi", e.GarantiBitisTarihi?.ToString("dd.MM.yyyy") ?? "-"), ("Kritiklik", e.Kritiklik.GorunenAd()),
            ("Durum", e.Durum.GorunenAd()), ("Toplam arıza / bakım", $"{_k.Arizalar.Count} / {_k.Bakimlar.Count}"),
        };
        float yarim = Genislik / 2;
        for (int i = 0; i < bilgiler.Length; i++)
        {
            float x = i % 2 * yarim;
            ust.Controls.Add(Etiket(bilgiler[i].Item1, x, y, 110, 18, kalin: true, renk: Color.DimGray));
            ust.Controls.Add(Etiket(bilgiler[i].Item2, x + 110, y, yarim - 115, 18));
            if (i % 2 == 1)
                y += 19;
        }
        y += 6;

        if (!string.IsNullOrWhiteSpace(risk?.Oneriler))
        {
            BolumBasligi(ust, ref y, "Öneriler (son risk değerlendirmesi)");
            Paragraf(ust, ref y, risk!.Oneriler!, 18);
        }

        var planlar = _k.Planlar.Select(p => new
        {
            p.Ad,
            Tur = p.BakimTuru.GorunenAd(),
            p.PeriyotGun,
            p.SonBakimTarihi,
            p.SonrakiBakimTarihi,
            Durum = p.GeciktiMi ? $"{p.GecikmeGun} gün gecikti" : $"{-p.GecikmeGun} gün kaldı",
        }).ToList();
        Tablo("Bakım Planları", planlar,
            new RaporSutunu("Plan", "Ad", 2.6f),
            new RaporSutunu("Tür", "Tur", 1.4f),
            new RaporSutunu("Periyot", "PeriyotGun", 0.8f, "{0} gün", TextAlignment.MiddleRight),
            new RaporSutunu("Son bakım", "SonBakimTarihi", 1, "{0:dd.MM.yyyy}"),
            new RaporSutunu("Sonraki", "SonrakiBakimTarihi", 1, "{0:dd.MM.yyyy}"),
            new RaporSutunu("Durum", "Durum", 1.2f, null, TextAlignment.MiddleLeft,
                d => d is string s && s.Contains("gecikti") ? RiskRenkleri.Kritik : null));

        var arizalar = _k.Arizalar.Select(a => new
        {
            a.ArizaTarihi,
            a.Baslik,
            Oncelik = a.Oncelik.GorunenAd(),
            Durum = a.Durum.GorunenAd(),
            Teknisyen = a.AtananTeknisyen?.AdSoyad ?? "-",
            a.DurusSuresiSaat,
            a.Maliyet,
        }).ToList();
        Tablo("Arıza Geçmişi", arizalar,
            new RaporSutunu("Tarih", "ArizaTarihi", 1, "{0:dd.MM.yyyy}"),
            new RaporSutunu("Arıza", "Baslik", 2.6f),
            new RaporSutunu("Öncelik", "Oncelik", 0.9f),
            new RaporSutunu("Durum", "Durum", 1.2f),
            new RaporSutunu("Teknisyen", "Teknisyen", 1.4f),
            new RaporSutunu("Duruş", "DurusSuresiSaat", 0.7f, "{0:N1} sa", TextAlignment.MiddleRight),
            new RaporSutunu("Maliyet", "Maliyet", 1, "{0:N0} ₺", TextAlignment.MiddleRight));

        var bakimlar = _k.Bakimlar.Select(b => new
        {
            b.BakimTarihi,
            Tur = b.BakimTuru.GorunenAd(),
            b.YapilanIslemler,
            Teknisyen = b.Teknisyen?.AdSoyad ?? "-",
            b.SureSaat,
            b.Maliyet,
        }).ToList();
        Tablo("Bakım Geçmişi", bakimlar,
            new RaporSutunu("Tarih", "BakimTarihi", 1, "{0:dd.MM.yyyy}"),
            new RaporSutunu("Tür", "Tur", 1.3f),
            new RaporSutunu("Yapılan işlemler", "YapilanIslemler", 3.2f),
            new RaporSutunu("Teknisyen", "Teknisyen", 1.4f),
            new RaporSutunu("Süre", "SureSaat", 0.7f, "{0:N1} sa", TextAlignment.MiddleRight),
            new RaporSutunu("Maliyet", "Maliyet", 1, "{0:N0} ₺", TextAlignment.MiddleRight));
    }
}
