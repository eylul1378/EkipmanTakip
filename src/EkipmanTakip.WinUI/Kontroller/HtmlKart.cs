using System.ComponentModel;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>İçeriği HTML/CSS ile yazılan, yuvarlak köşeli ve gölgeli kart (sayı kartları, listeler, tesis planı).</summary>
[ToolboxItem(false)]
public class HtmlKart : HtmlKutu
{
    private const string KartStili = """
        .dis{display:flex;width:100%;height:100%;}
        .kart{display:flex;flex-direction:column;flex-grow:1;background-color:~Kart;border:1px solid ~Kenar;border-radius:18px;}
        .kb1{display:flex;align-items:center;padding:14px 18px 10px 18px;}
        .h2{font-family:'~KalinTip';font-size:15px;}
        .bag{color:~VurguKoyu;font-family:'~KalinTip';}
        .bag:hover{color:~Vurgu;}
        """;

    public HtmlKart() => Dock = DockStyle.Fill;

    /// <summary>Kartın içeriğini yazar; çerçeve ve zemin ortaktır.</summary>
    public void KartYaz(string icerik, string stil = "")
        => Yaz($"<div class='kok dis'><div class='kart'>{icerik}</div></div>", KartStili + stil);

    /// <summary>Kartın üst satırı: solda başlık, sağda isteğe bağlı bağlantı.</summary>
    public static string BaslikSatiri(string baslik, string sag = "")
        => $"<div class='kb1'><div class='h2'>{Metin(baslik)}</div><div class='bos'></div>{sag}</div>";
}
