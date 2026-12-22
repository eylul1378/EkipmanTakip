using System.ComponentModel;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Her ekranın üstündeki renk geçişli başlık alanı: solda büyük başlık ve kısa açıklama, sağda ekranın ana düğmeleri.
/// </summary>
[ToolboxItem(false)]
public class SayfaBasligi : KomutSeridi
{
    private const int SeritYuksekligi = 84;

    /// <summary>Renkli zemin üzerindeki yazı ve düğmelerin ortak stili.</summary>
    protected const string SeritStili = """
        .b1{font-family:'~KalinTip';font-size:24px;}
        .bt{height:38px;padding:0px 16px;border-radius:19px;border:1px solid rgba(255,255,255,0.10);background-color:rgba(255,255,255,0.18);color:#fefefe;}
        .bt:hover{background-color:rgba(255,255,255,0.30);}
        .btm{background-color:#fefefe;border:1px solid #fefefe;color:~Vurgu1;}
        .btm:hover{background-color:#efe9ff;border:1px solid #efe9ff;}
        .bts{background-color:rgba(255,255,255,0.42);border:1px solid rgba(255,255,255,0.42);color:#fefefe;}
        .bti{padding:0px 10px;}
        """;

    private string _baslik = string.Empty;

    public SayfaBasligi()
    {
        Height = TemaYoneticisi.Px(SeritYuksekligi + 14);
        Zemin = Renkler.Simdiki.Zemin;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Baslik
    {
        get => _baslik;
        set
        {
            _baslik = value;
            Yenile();
        }
    }

    protected override Color DugmeRengi(bool birincil, bool secili) => birincil ? Renkler.Acik.Serit1 : MiniGrafik.Beyaz;

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Yenile(); // renkli zemin yeni genişliğe göre çizilir
    }

    protected override void Ciz()
    {
        int yukseklik = TemaYoneticisi.Css(SeritYuksekligi);
        Yaz($"<div class='kok'>{RenkGecisi(HtmlGenisligi, yukseklik, TemaYoneticisi.Css(20), TemaYoneticisi.Css(20), 90, yukseklik * 0.75)}" +
            $"<div class='ust'><div class='d'><div class='b1'>{Metin(_baslik)}</div><div class='bl'>{Metin(Bilgi)}</div></div><div class='bos'></div>{Dugmeler()}</div></div>",
            SeritStili.Replace("~Vurgu1", Renkler.Metin(Renkler.Acik.Serit1)) + $$"""
            .ust{display:flex;align-items:center;height:{{SeritYuksekligi}}px;padding:0px 26px;color:#fefefe;position:relative;}
            .bl{opacity:0.92;margin-top:1px;}
            """);
    }
}
