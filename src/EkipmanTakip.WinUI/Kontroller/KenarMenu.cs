using System.ComponentModel;
using System.Text;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Moduller;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>Sol menüdeki bir ekran: adı, simgesi, gereken yetki ve ekranı oluşturan metot.</summary>
public sealed record MenuOgesi(string Kimlik, string Baslik, string Grup, string Ikon, Yetki Yetki, Func<ModulKontrolu> Olustur);

/// <summary>
/// Ana penceredeki sol menü: gruplanmış ekranlar, yanlarında sayı rozetleri (açık arıza, geciken bakım) ve en altta
/// kullanıcı kartı. Menü daraltılabilir: dar hâlinde yalnız simgeler görünür, ekranın adı ipucu olarak çıkar.
/// </summary>
[ToolboxItem(false)]
public class KenarMenu : HtmlKutu
{
    public const int AcikGenislik = 236, DarGenislik = 72;

    private const string Stil = """
        .yan{display:flex;}
        .ic{display:flex;flex-direction:column;flex-grow:1;padding:8px 6px 14px 14px;}
        .g{color:~Silik;font-size:12px;padding:12px 12px 5px 12px;}
        .cz{height:1px;margin:9px 12px;background-color:~Kenar;}
        .o{display:flex;align-items:center;height:38px;padding:0px 12px;margin-bottom:2px;border-radius:12px;border:1px solid ~Zemin;color:~MenuYazi;font-family:'~KalinTip';}
        .o:hover{background-color:~Plan;border:1px solid ~Plan;}
        .sec{background-color:~Kart;border:1px solid ~Kenar;color:~VurguKoyu;}
        .sec:hover{background-color:~Kart;border:1px solid ~Kenar;}
        .dar{width:20px;padding:0px 15px;position:relative;}
        .ad{margin-left:12px;}
        .rz{background-color:~Kirmizi;color:#fefefe;font-family:'~KalinTip';font-size:11px;padding:1px 7px;border-radius:9px;}
        .rd{position:absolute;right:3px;top:0px;padding:0px 5px;font-size:10px;}
        .kisi{display:flex;align-items:center;padding:10px 12px;border:1px solid ~Kenar;border-radius:14px;background-color:~Kart;}
        .kisi:hover{border:1px solid ~Vurgu;}
        .kdar{padding:7px 8px;width:34px;}
        .av{width:34px;height:34px;border-radius:17px;background-color:~VurguZemin;color:~VurguKoyu;font-family:'~KalinTip';display:flex;align-items:center;justify-content:center;}
        .kb{margin-left:10px;}
        .rol{color:~Soluk;font-size:12px;}
        """;

    /// <summary>Pencere kısaysa eklenir: satırlar sıklaşır, menü kaydırma çubuğu çıkmadan sığar.</summary>
    private const string SikStil = ".o{height:31px;margin-bottom:1px;} .g{padding:5px 12px 3px 12px;} .cz{margin:5px 12px;}";

    private readonly IReadOnlyList<MenuOgesi> _ogeler;
    private readonly Dictionary<string, int> _rozetler = new();
    private string? _secili;
    private bool _dar;

    /// <param name="ogeler">Kullanıcının görebildiği ekranlar (menüdeki sırayla).</param>
    /// <param name="dar">Menü dar (yalnız simgeler) mi açılsın.</param>
    public KenarMenu(IReadOnlyList<MenuOgesi> ogeler, bool dar)
    {
        _ogeler = ogeler;
        Name = "menu";
        Dock = DockStyle.Left;
        _dar = dar;
        Width = TemaYoneticisi.Px(Genislik);
        Ciz();
    }

    /// <summary>Menünün o anki genişliği (96 DPI); üst çubuktaki logo alanı da bu genişliktedir.</summary>
    public int Genislik => _dar ? DarGenislik : AcikGenislik;

    /// <summary>Menü daraltılmışsa true.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Dar
    {
        get => _dar;
        set
        {
            if (_dar == value)
                return;
            _dar = value;
            Ciz();
            Width = TemaYoneticisi.Px(Genislik);
        }
    }

    /// <summary>Menüden bir ekran seçilince, ekranın kimliğiyle tetiklenir.</summary>
    public event EventHandler<string>? EkranSecildi;

    /// <summary>Alttaki kullanıcı kartına tıklanınca tetiklenir.</summary>
    public event EventHandler? KullaniciTiklandi;

    /// <summary>Açık olan ekranın kimliği.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Secili
    {
        get => _secili;
        set
        {
            _secili = value;
            Ciz();
        }
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Ciz(); // kullanıcı kartı hep en altta dursun
    }

    /// <summary>Ekran adının sağındaki sayı; 0 ise gösterilmez.</summary>
    public void RozetAyarla(string kimlik, int sayi)
    {
        if (_rozetler.GetValueOrDefault(kimlik) == sayi)
            return;
        _rozetler[kimlik] = sayi;
        Ciz();
    }

    /// <summary>Tema veya yazı boyutu değişince menünün renkleri, yazıları ve genişliği yenilenir.</summary>
    public void GorunumuYenile()
    {
        Width = TemaYoneticisi.Px(Genislik);
        Ciz();
    }

    public void Ciz()
    {
        var r = Renkler.Simdiki;
        Zemin = r.Zemin;
        // Ekran satırları, grup başlıkları ve kullanıcı kartı için gereken yükseklik. Pencere kısaysa önce satırlar
        // sıklaştırılır, o da yetmezse menü kaydırılır.
        int grupSayisi = _ogeler.Select(o => o.Grup).Where(g => g.Length > 0).Distinct().Count();
        int enAz = _ogeler.Count * 42 + grupSayisi * (_dar ? 19 : 36) + 90;
        bool sik = Height / (double)TemaYoneticisi.EkranOlcegi < TemaYoneticisi.Css(enAz);
        if (sik)
            enAz = _ogeler.Count * 34 + grupSayisi * (_dar ? 11 : 25) + 82;
        var html = new StringBuilder($"<div class='kok yan'><div class='ic' style='height:{HtmlYuksekligi(enAz) - TemaYoneticisi.Css(22)}px'>");
        string grup = string.Empty;
        foreach (var o in _ogeler)
        {
            if (o.Grup != grup)
            {
                grup = o.Grup;
                html.Append(_dar ? "<div class='cz'></div>" : $"<div class='g'>{Metin(grup)}</div>");
            }
            bool secili = o.Kimlik == _secili;
            int sayi = _rozetler.GetValueOrDefault(o.Kimlik);
            string sinif = "o" + (secili ? " sec" : "") + (_dar ? " dar" : "");
            string ikon = Ikon(o.Ikon, secili ? r.VurguKoyu : r.MenuYazi);
            if (_dar)
            {
                html.Append($"<div class='{sinif}' id='{o.Kimlik}' title='{Metin(sayi > 0 ? $"{o.Baslik} ({sayi})" : o.Baslik)}'>{ikon}" +
                            $"{(sayi > 0 ? $"<div class='rz rd'>{sayi}</div>" : "")}</div>");
            }
            else
            {
                html.Append($"<div class='{sinif}' id='{o.Kimlik}'>{ikon}<div class='ad'>{Metin(o.Baslik)}</div>" +
                            $"{(sayi > 0 ? $"<div class='bos'></div><div class='rz'>{sayi}</div>" : "")}</div>");
            }
        }
        html.Append("<div class='bos'></div>");
        if (Oturum.Ornek.Kullanici is { } k)
        {
            string harfler = $"<div class='av'>{Metin(BasHarfler(k.Ad, k.Soyad))}</div>";
            html.Append(_dar
                ? $"<div class='kisi kdar' id='kullanici' title='{Metin($"{k.AdSoyad} ({k.Rol.GorunenAd()}): şifre, yazı boyutu ve çıkış")}'>{harfler}</div>"
                : $"<div class='kisi' id='kullanici' title='Şifre, yazı boyutu ve çıkış'>{harfler}" +
                  $"<div class='kb'><div class='k'>{Metin(k.AdSoyad)}</div><div class='rol'>{Metin(k.Rol.GorunenAd())}</div></div>" +
                  $"<div class='bos'></div>{Ikon(Ikonlar.Asagi, r.Silik, "ik")}</div>");
        }
        html.Append("</div></div>");
        Yaz(html.ToString(), sik ? Stil + SikStil : Stil);
    }

    public static string BasHarfler(string? ad, string? soyad)
        => string.Concat(new[] { ad, soyad }.Where(m => !string.IsNullOrWhiteSpace(m)).Select(m => m!.Trim()[..1]))
                 .ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));

    /// <summary>Alttaki kullanıcı kartının yeri; kullanıcı menüsü bunun üstünde açılır.</summary>
    public Rectangle KullaniciKarti
        => Rectangle.FromLTRB(TemaYoneticisi.Px(14), Height - TemaYoneticisi.Px(72), Width - TemaYoneticisi.Px(6), Height - TemaYoneticisi.Px(14));

    protected override void OnTiklandi(string kimlik)
    {
        base.OnTiklandi(kimlik);
        if (kimlik == "kullanici")
            KullaniciTiklandi?.Invoke(this, EventArgs.Empty);
        else
            EkranSecildi?.Invoke(this, kimlik);
    }
}
