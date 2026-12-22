using System.Globalization;
using System.Text;
using DevExpress.Utils.Svg;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>Kartların içindeki çizimler (eğri çizgi, halka, altıgen, renk geçişli zemin). SVG olarak üretilir, DevExpress çizer.</summary>
internal static class MiniGrafik
{
    private static string S(double sayi) => sayi.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>Değerlerin gidişini gösteren yumuşak çizgi (96×40).</summary>
    public static SvgImage Cizgi(IReadOnlyList<double> degerler, Color renk)
    {
        const double g = 96, y = 40, k = 4;
        double enAz = degerler.Min(), enCok = degerler.Max();
        double aralik = enCok - enAz;
        double X(int i) => k + i * (g - 2 * k) / Math.Max(1, degerler.Count - 1);
        double Y(double d) => aralik == 0 ? y / 2 : y - k - (d - enAz) / aralik * (y - 2 * k);

        var yol = new StringBuilder($"M{S(X(0))},{S(Y(degerler[0]))}");
        for (int i = 1; i < degerler.Count; i++)
        {
            double orta = (X(i - 1) + X(i)) / 2;
            yol.Append($" C{S(orta)},{S(Y(degerler[i - 1]))} {S(orta)},{S(Y(degerler[i]))} {S(X(i))},{S(Y(degerler[i]))}");
        }
        return Ikonlar.SvgdenOlustur(
            $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {S(g)} {S(y)}'>" +
            $"<path d='{yol}' fill='none' stroke='{Renkler.Metin(renk)}' stroke-width='2.2' stroke-linecap='round'/></svg>");
    }

    /// <summary>Oranı gösteren halka (0-1); kalan kısım soluk çizilir.</summary>
    /// <param name="renkliZemin">Halka renk geçişli alanın üstündeyse true: kalan kısım yarı saydam beyaz olur.</param>
    public static SvgImage Halka(double oran, Color renk, double kalinlik = 10, bool renkliZemin = false)
    {
        oran = Math.Clamp(oran, 0, 1);
        double r = 40 - kalinlik / 2, cx = 40, cy = 40;
        string dolu = string.Empty;
        string cizgi = $"fill='none' stroke='{Renkler.Metin(renk)}' stroke-width='{S(kalinlik)}'";
        if (oran >= 0.999)
        {
            dolu = $"<circle cx='40' cy='40' r='{S(r)}' {cizgi}/>";
        }
        else if (oran > 0)
        {
            double aci = 2 * Math.PI * oran - Math.PI / 2;
            dolu = $"<path d='M{S(cx)},{S(cy - r)} A{S(r)},{S(r)} 0 {(oran > 0.5 ? 1 : 0)} 1 {S(cx + r * Math.Cos(aci))},{S(cy + r * Math.Sin(aci))}' {cizgi}/>";
        }
        return Ikonlar.SvgdenOlustur(
            "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 80 80'>" +
            $"<circle cx='40' cy='40' r='{S(r)}' fill='none' stroke='{Renkler.Metin(renkliZemin ? Beyaz : Renkler.Simdiki.Kenar)}' stroke-opacity='{(renkliZemin ? "0.28" : "1")}' stroke-width='{S(kalinlik)}'/>{dolu}</svg>");
    }

    /// <summary>Koyu temada DevExpress saf beyazı temaya uydurup değiştirir; bu yüzden beyaza çok yakın bir renk kullanılır.</summary>
    public static readonly Color Beyaz = Color.FromArgb(254, 254, 254);

    /// <summary>Tesis planındaki ekipman: risk renginde altıgen. Arızalıysa etrafı kırmızı parlar ve ortasında ünlem olur.</summary>
    public static SvgImage Altigen(Color renk, bool arizali = false)
    {
        string Yol(double r) => "M" + string.Join(" L", Enumerable.Range(0, 6).Select(i =>
            $"{S(14 + r * Math.Sin(i * Math.PI / 3))},{S(15 - r * Math.Cos(i * Math.PI / 3))}")) + " Z";
        string parlama = "", unlem = "";
        if (arizali)
        {
            string kirmizi = Renkler.Metin(Renkler.Simdiki.Kirmizi);
            parlama = $"<path d='{Yol(14.6)}' fill='{kirmizi}' fill-opacity='0.22'/><path d='{Yol(13.1)}' fill='{kirmizi}' fill-opacity='0.45'/>";
            unlem = $"<path d='M14,9.8 L14,15.6 M14,19.3 L14,19.6' fill='none' stroke='{Renkler.Metin(Beyaz)}' stroke-width='2.7' stroke-linecap='round'/>";
        }
        return Ikonlar.SvgdenOlustur($"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 28 30'>{parlama}<path d='{Yol(11.4)}' fill='{Renkler.Metin(renk)}'/>{unlem}</svg>");
    }

    private static readonly Dictionary<Color, SvgImage> TabloAltigenleri = new();

    /// <summary>Tablo satırlarında kullanılan altıgen; her satırda yeniden üretilmesin diye saklanır.</summary>
    public static SvgImage TabloAltigeni(Color renk)
    {
        if (!TabloAltigenleri.TryGetValue(renk, out var resim))
            TabloAltigenleri[renk] = resim = Altigen(renk);
        return resim;
    }

    /// <summary>
    /// Soldan sağa renk geçişli, köşeleri yuvarlak zemin; sağında iç içe soluk halkalar bulunur.
    /// Sayfa başlığında, karşılama alanında ve detay kartının üstünde kullanılır.
    /// </summary>
    /// <param name="altKose">Alt köşelerin yuvarlaklığı (kartın üst parçasıysa 0).</param>
    /// <param name="halkaX">Halkaların merkezinin sağ kenara uzaklığı.</param>
    public static SvgImage RenkGecisi(double g, double y, double kose, double altKose, double halkaX, double halkaY)
    {
        var r = Renkler.Simdiki;
        string kutu = $"M{S(kose)},0 L{S(g - kose)},0 Q{S(g)},0 {S(g)},{S(kose)} L{S(g)},{S(y - altKose)} Q{S(g)},{S(y)} {S(g - altKose)},{S(y)} " +
                      $"L{S(altKose)},{S(y)} Q0,{S(y)} 0,{S(y - altKose)} L0,{S(kose)} Q0,0 {S(kose)},0 Z";
        string halkalar = string.Concat(new[] { 78, 132, 186 }.Select(cap =>
            $"<circle cx='{S(g - halkaX)}' cy='{S(halkaY)}' r='{cap}' fill='none' stroke='{Renkler.Metin(Beyaz)}' stroke-opacity='0.12' stroke-width='24'/>"));
        return Ikonlar.SvgdenOlustur(
            $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {S(g)} {S(y)}' width='{S(g)}' height='{S(y)}'>" +
            $"<defs><linearGradient id='gecis' x1='0%' y1='0%' x2='100%' y2='0%'><stop offset='0%' stop-color='{Renkler.Metin(r.Serit1)}'/>" +
            $"<stop offset='50%' stop-color='{Renkler.Metin(r.Serit2)}'/><stop offset='100%' stop-color='{Renkler.Metin(r.Serit3)}'/></linearGradient>" +
            $"<clipPath id='kesim'><path d='{kutu}'/></clipPath></defs><path d='{kutu}' fill='url(#gecis)'/><g clip-path='url(#kesim)'>{halkalar}</g></svg>");
    }
}
