using System.ComponentModel;
using System.Net;
using DevExpress.Utils;
using DevExpress.Utils.Html;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// DevExpress'in HTML/CSS ile çizilen kontrolünün (HtmlContentControl) temel sınıfı. Menü, sayfa başlığı, tesis
/// haritası ve detay paneli bundan türer. Ortak CSS, simgeler ve tıklama olayı burada bir kez yazılmıştır.
/// </summary>
[ToolboxItem(false)]
public class HtmlKutu : HtmlContentControl
{
    /// <summary>Bütün kutularda kullanılan ortak stiller. "~" ile başlayan adlar Renkler sınıfından gelir.</summary>
    private const string OrtakStil = """
        .s{display:flex;align-items:center;}
        .d{display:flex;flex-direction:column;}
        .bos{flex-grow:1;}
        .k{font-family:'~KalinTip';}
        .sn{color:~Soluk;}
        .i{width:18px;height:18px;}
        .ik{width:16px;height:16px;}
        .r{padding:2px 10px;border-radius:11px;font-family:'~KalinTip';font-size:12px;}
        .kr{color:~KirmiziYazi;background-color:~KirmiziZemin;}
        .yu{color:~TuruncuYazi;background-color:~TuruncuZemin;}
        .or{color:~SariYazi;background-color:~SariZemin;}
        .du{color:~YesilYazi;background-color:~YesilZemin;}
        .ma{color:~MaviYazi;background-color:~MaviZemin;}
        .gr{color:~Soluk;background-color:~Ayrac;}
        .bt{display:flex;align-items:center;height:36px;padding:0px 14px;margin-left:8px;border-radius:9px;border:1px solid ~Kenar;background-color:~Kart;color:~MenuYazi;font-family:'~KalinTip';}
        .bt:hover{background-color:~Uzerinde;}
        .btm{border:1px solid ~Vurgu;background-color:~Vurgu;color:~VurguYazi;}
        .btm:hover{background-color:~VurguUzerinde;border:1px solid ~VurguUzerinde;}
        .bti{padding:0px 9px;}
        .bts{background-color:~VurguZemin;border:1px solid ~VurguZemin;color:~VurguKoyu;}
        .pasif{opacity:0.45;}
        .ia{margin-left:8px;}
        """;

    private readonly SvgImageCollection _resimler = new();
    private readonly HashSet<string> _resimAdlari = new();
    private string _govde = string.Empty;
    private string _stil = string.Empty;

    public HtmlKutu()
    {
        HtmlImages = _resimler;
        AllowContentSelection = DefaultBoolean.False;
        Zemin = Renkler.Simdiki.Zemin;
        ElementMouseClick += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || TiklananKimlik(e.Element) is not { } kimlik)
                return;
            TiklananYer = new Point(e.X, e.Y);
            OnTiklandi(kimlik);
        };
    }

    /// <summary>"id" verilmiş bir öğeye tıklanınca, o öğenin kimliğiyle tetiklenir.</summary>
    public event EventHandler<string>? Tiklandi;

    /// <summary>Kutunun arkasındaki renk (yuvarlak köşelerin dışında görünür).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Zemin
    {
        get => Appearance.BackColor;
        set
        {
            Appearance.BackColor = value;
            Appearance.Options.UseBackColor = true;
        }
    }

    /// <summary>Son tıklamanın kutu içindeki yeri (açılır menü buna göre yerleşir).</summary>
    protected Point TiklananYer { get; private set; }

    protected virtual void OnTiklandi(string kimlik) => Tiklandi?.Invoke(this, kimlik);

    /// <summary>Tıklanan öğenin (veya onu saran en yakın öğenin) kimliği.</summary>
    public static string? TiklananKimlik(DxHtmlElementBase? oge)
    {
        for (; oge != null; oge = oge.ParentElement)
        {
            if (oge is DxHtmlElement { Id: { Length: > 0 } kimlik })
                return kimlik;
        }
        return null;
    }

    /// <summary>Kutunun içeriğini ve stilini değiştirir; aynıysa yeniden çizilmez.</summary>
    public void Yaz(string govde, string stil = "")
    {
        // Stil, uygulanmış hâliyle karşılaştırılır: tema veya yazı boyutu değişince renkler ve ölçüler de değişir.
        string uygulanan = Renkler.Uygula(
            $".kok{{width:100%;background-color:{Renkler.Metin(Zemin)};color:~Yazi;font-family:'~YaziTipi';font-size:13px;}}\n{OrtakStil}\n{stil}");
        if (uygulanan != _stil)
            HtmlTemplate.Styles = uygulanan;
        if (govde != _govde)
            HtmlTemplate.Template = govde;
        _stil = uygulanan;
        _govde = govde;
    }

    private bool _cizimBekliyor;

    /// <summary>
    /// Yeniden çizimi, sürmekte olan yerleşim bitene kadar erteler. Yerleşim sırasında boyut art arda birkaç kez
    /// değişse de kutu yalnızca son boyutuyla bir kez çizilir.
    /// </summary>
    protected void YerlesimdenSonra(Action ciz)
    {
        if (!IsHandleCreated)
        {
            ciz();
            return;
        }
        if (_cizimBekliyor)
            return;
        _cizimBekliyor = true;
        BeginInvoke(() =>
        {
            _cizimBekliyor = false;
            if (!IsDisposed)
                ciz();
        });
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _cizimBekliyor = false; // pencereyle birlikte sıradaki çizim de düşer
        base.OnHandleDestroyed(e);
    }

    /// <summary>Metindeki özel karakterler HTML etiketi sanılmasın diye dönüştürülür.</summary>
    public static string Metin(string? metin)
        => WebUtility.HtmlEncode(metin ?? string.Empty).Replace("$", "&#36;");

    /// <summary>
    /// İpucunda (title) gösterilecek metin. İpucu yazısı HTML olarak çözülmediği için harfler olduğu gibi bırakılır;
    /// yalnızca etiketi bozabilecek işaretler benzerleriyle değiştirilir.
    /// </summary>
    public static string Ipucu(string? metin)
        => (metin ?? string.Empty).Replace('\'', '’').Replace('<', '‹').Replace('>', '›').Replace("${", "$ {");

    /// <summary>Simgenin HTML etiketi.</summary>
    public string Ikon(string ad, Color renk, string sinif = "i")
        => Resim($"{ad}{Renkler.Metin(renk)[1..]}", () => Ikonlar.Getir(ad, renk), sinif);

    /// <summary>Verilen SVG resmini kutunun resimlerine ekler ve HTML etiketini döndürür.</summary>
    public string Resim(string ad, Func<SvgImage> olustur, string sinif)
    {
        if (_resimAdlari.Add(ad))
            _resimler.Add(ad, olustur());
        return $"<img src='{ad}' class='{sinif}'>";
    }

    /// <summary>Kutunun HTML ölçüsüyle genişliği (ekran ölçeği çıkarılmış hâli).</summary>
    protected double HtmlGenisligi => Width / (double)TemaYoneticisi.EkranOlcegi;

    /// <summary>Renk geçişli zemini kutuya resim olarak ekler (bkz. MiniGrafik.RenkGecisi) ve en arkaya yerleştirir.</summary>
    protected string RenkGecisi(double genislik, double yukseklik, double kose, double altKose, double halkaX, double halkaY)
    {
        genislik = Math.Max(genislik, 60);
        string ad = $"gecis{genislik:0}x{yukseklik:0}{Renkler.Metin(Renkler.Simdiki.Serit1)[1..]}";
        if (_resimAdlari.Add(ad))
            _resimler.Add(ad, MiniGrafik.RenkGecisi(genislik, yukseklik, kose, altKose, halkaX, halkaY));
        return $"<img src='{ad}' style='position:absolute;left:0px;top:0px;width:{genislik:0}px;height:{yukseklik:0}px;'>";
    }

    /// <summary>Renkli rozet (ör. "Yüksek", "3 gün gecikti").</summary>
    public static string Rozet(string metin, string sinif) => $"<div class='r {sinif}'>{Metin(metin)}</div>";

    /// <summary>Durum, öncelik veya risk seviyesini kendi renginde rozet olarak yazar.</summary>
    public static string Rozet(Enum deger, string ek = "") => Rozet(deger.GorunenAd() + ek, RozetSinifi(deger));

    /// <summary>Durum bilgisi taşıyan değerin rozet rengini belirleyen CSS sınıfı.</summary>
    public static string RozetSinifi(Enum deger) => deger switch
    {
        EkipmanDurumu.Arizali or ArizaDurumu.Acik or OncelikSeviyesi.Acil or RiskSeviyesi.Kritik => "kr",
        EkipmanDurumu.Bakimda or ArizaDurumu.ParcaBekleniyor or OncelikSeviyesi.Yuksek or RiskSeviyesi.Yuksek => "yu",
        RiskSeviyesi.Orta => "or",
        ArizaDurumu.MudahaleEdiliyor or OncelikSeviyesi.Normal => "ma",
        EkipmanDurumu.Calisiyor or ArizaDurumu.Cozuldu or RiskSeviyesi.Dusuk => "du",
        _ => "gr",
    };

    /// <summary>Sığmayacak kadar uzun yazının sonunu "…" ile keser.</summary>
    public static string Kisalt(string metin, int uzunluk)
        => metin.Length <= uzunluk ? metin : metin[..Math.Max(0, uzunluk - 1)].TrimEnd() + "…";

    /// <summary>Kutunun HTML ölçüsüyle yüksekliği; içeriğin alta kadar uzaması gerektiğinde kullanılır.</summary>
    protected int HtmlYuksekligi(int enAz) => Math.Max(TemaYoneticisi.Css(enAz), (int)(Height / TemaYoneticisi.EkranOlcegi));
}
