using System.Drawing.Text;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Programın renk takımı. Açık ve koyu temanın bütün renkleri burada bir kez tanımlanır; DevExpress teması
/// (bkz. TemaYoneticisi) ve HTML/CSS ile çizilen ekran parçaları (bkz. HtmlKutu) aynı renkleri kullanır.
/// </summary>
internal sealed class Renkler
{
    // Zeminler ve yazılar
    public required Color Zemin { get; init; }
    public required Color Kart { get; init; }
    public required Color IcKart { get; init; }
    public required Color Kenar { get; init; }
    public required Color Ayrac { get; init; }
    public required Color Uzerinde { get; init; }
    public required Color Yazi { get; init; }
    public required Color MenuYazi { get; init; }
    public required Color Soluk { get; init; }
    public required Color Silik { get; init; }

    // Vurgu (mor)
    public required Color Vurgu { get; init; }
    public required Color VurguUzerinde { get; init; }
    public required Color VurguYazi { get; init; }
    public required Color VurguZemin { get; init; }
    public required Color VurguKoyu { get; init; }

    // Durum renkleri: dolu renk, rozet yazısı ve rozet zemini
    public required Color Kirmizi { get; init; }
    public required Color KirmiziYazi { get; init; }
    public required Color KirmiziZemin { get; init; }
    public required Color Turuncu { get; init; }
    public required Color TuruncuYazi { get; init; }
    public required Color TuruncuZemin { get; init; }
    public required Color Sari { get; init; }
    public required Color SariYazi { get; init; }
    public required Color SariZemin { get; init; }
    public required Color Yesil { get; init; }
    public required Color YesilYazi { get; init; }
    public required Color YesilZemin { get; init; }
    public required Color Mavi { get; init; }
    public required Color MaviYazi { get; init; }
    public required Color MaviZemin { get; init; }

    // Sayfa başındaki renk geçişli alan (soldan sağa) ve tesis planının zemini
    public required Color Serit1 { get; init; }
    public required Color Serit2 { get; init; }
    public required Color Serit3 { get; init; }
    public required Color Plan { get; init; }

    public static readonly Renkler Acik = new()
    {
        Zemin = Hex("f3f1fc"), Kart = Hex("ffffff"), IcKart = Hex("f8f7fe"), Kenar = Hex("e2ddf3"), Ayrac = Hex("eeebf8"), Uzerinde = Hex("f3f0fc"),
        Yazi = Hex("1e1a38"), MenuYazi = Hex("4b4768"), Soluk = Hex("676383"), Silik = Hex("8b87a5"),
        Vurgu = Hex("6d4be0"), VurguUzerinde = Hex("5a38cc"), VurguYazi = Hex("ffffff"), VurguZemin = Hex("eee8ff"), VurguKoyu = Hex("5a38cc"),
        Serit1 = Hex("5433c9"), Serit2 = Hex("7a4fe6"), Serit3 = Hex("ae55dc"), Plan = Hex("e8e3f8"),
        Kirmizi = Hex("e03b48"), KirmiziYazi = Hex("c22330"), KirmiziZemin = Hex("fdeaec"),
        Turuncu = Hex("ee7b1c"), TuruncuYazi = Hex("b05206"), TuruncuZemin = Hex("fef0e3"),
        Sari = Hex("eabf2b"), SariYazi = Hex("846300"), SariZemin = Hex("fcf4d6"),
        Yesil = Hex("25a566"), YesilYazi = Hex("167a45"), YesilZemin = Hex("e2f6eb"),
        Mavi = Hex("2f6fe0"), MaviYazi = Hex("2456c8"), MaviZemin = Hex("e8effe"),
    };

    public static readonly Renkler Koyu = new()
    {
        Zemin = Hex("12101c"), Kart = Hex("1b1829"), IcKart = Hex("221e33"), Kenar = Hex("312b48"), Ayrac = Hex("29243d"), Uzerinde = Hex("282339"),
        Yazi = Hex("eeebf8"), MenuYazi = Hex("c3bdda"), Soluk = Hex("a19bba"), Silik = Hex("837d9d"),
        Vurgu = Hex("7f5cf0"), VurguUzerinde = Hex("9273f7"), VurguYazi = Hex("ffffff"), VurguZemin = Hex("30264f"), VurguKoyu = Hex("bea9ff"),
        Serit1 = Hex("3b258f"), Serit2 = Hex("5a3bb4"), Serit3 = Hex("83419f"), Plan = Hex("15121f"),
        Kirmizi = Hex("ff5a65"), KirmiziYazi = Hex("ff8b93"), KirmiziZemin = Hex("3e2230"),
        Turuncu = Hex("ff9440"), TuruncuYazi = Hex("ffb074"), TuruncuZemin = Hex("3d2b26"),
        Sari = Hex("e6c044"), SariYazi = Hex("f0d272"), SariZemin = Hex("383124"),
        Yesil = Hex("34b577"), YesilYazi = Hex("6fd6a3"), YesilZemin = Hex("1d3331"),
        Mavi = Hex("5b95ff"), MaviYazi = Hex("8fb8ff"), MaviZemin = Hex("1f2d4f"),
    };

    /// <summary>Seçili temanın renkleri.</summary>
    public static Renkler Simdiki => TemaYoneticisi.KoyuMu ? Koyu : Acik;

    /// <summary>Windows 11 yazı tipi varsa o, yoksa her Windows'ta bulunan Segoe UI kullanılır.</summary>
    public static string YaziTipi { get; } = YaziTipiVarMi("Segoe UI Variable Text") ? "Segoe UI Variable Text" : "Segoe UI";

    /// <summary>Başlıklarda kullanılan yarı kalın yazı tipi.</summary>
    public static string KalinYaziTipi { get; } =
        YaziTipiVarMi("Segoe UI Variable Text Semibold") ? "Segoe UI Variable Text Semibold" : "Segoe UI Semibold";

    /// <summary>
    /// CSS içindeki "~kart" gibi renk adlarını seçili temanın rengiyle değiştirir ve piksel ölçülerini
    /// kullanıcının seçtiği yazı boyutuna göre büyütür.
    /// </summary>
    public static string Uygula(string css)
    {
        var r = Simdiki;
        css = Regex.Replace(css, "~([A-Za-z]+)", e => e.Groups[1].Value switch
        {
            "YaziTipi" => YaziTipi,
            "KalinTip" => KalinYaziTipi,
            var ad => typeof(Renkler).GetProperty(ad)?.GetValue(r) is Color renk
                ? Metin(renk)
                : throw new InvalidOperationException($"Bilinmeyen renk adı: {ad}"),
        });
        float olcek = TemaYoneticisi.Olcek;
        if (Math.Abs(olcek - 1f) < 0.01f)
            return css;
        return Regex.Replace(css, @"(\d+(?:\.\d+)?)px", e =>
        {
            float deger = float.Parse(e.Groups[1].Value, CultureInfo.InvariantCulture);
            return (deger <= 1 ? deger : MathF.Round(deger * olcek, 1)).ToString(CultureInfo.InvariantCulture) + "px";
        });
    }

    /// <summary>Rengin "#rrggbb" yazılışı.</summary>
    public static string Metin(Color renk) => $"#{renk.R:x2}{renk.G:x2}{renk.B:x2}";

    private static Color Hex(string kod) => Color.FromArgb(255, Color.FromArgb(Convert.ToInt32(kod, 16)));

    private static bool YaziTipiVarMi(string ad)
    {
        using var yuklu = new InstalledFontCollection();
        return yuklu.Families.Any(a => a.Name == ad);
    }
}
