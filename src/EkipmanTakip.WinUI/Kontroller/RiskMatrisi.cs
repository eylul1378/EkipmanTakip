using System.ComponentModel;
using System.Text;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// 5×5 risk matrisi: satırlar olasılık (yukarıda 5), sütunlar şiddet (sağda 5).
/// Her kutuda o olasılık-şiddet çiftindeki ekipman sayısı yazar; kutuya tıklanınca
/// <see cref="HucreSecildi"/> olayı tetiklenir. Kutu renkleri yeşilden kırmızıya gider.
/// </summary>
[ToolboxItem(true)]
public class RiskMatrisi : HtmlKutu
{
    private const string Stil = """
        .tam{display:flex;flex-direction:column;height:100%;}
        .sat{display:flex;align-items:center;margin-bottom:4px;}
        .no{width:26px;text-align:center;color:~Soluk;font-size:12px;}
        .h{display:flex;align-items:center;justify-content:center;flex-grow:1;flex-basis:0px;height:30px;margin-left:4px;border-radius:7px;border:2px solid ~Kart;font-family:'~KalinTip';font-size:14px;}
        .h:hover{border:2px solid ~Silik;}
        .sec{border:2px solid ~Yazi;}
        .bosluk{opacity:0.28;}
        .e{flex-grow:1;flex-basis:0px;margin-left:4px;text-align:center;color:~Soluk;font-size:12px;}
        """;

    private readonly int[,] _sayilar = new int[6, 6];

    public RiskMatrisi()
    {
        AutoScroll = false;
        Zemin = Renkler.Simdiki.Kart;
        AccessibleName = "Risk matrisi";
        AccessibleRole = AccessibleRole.Table;
        Ciz();
    }

    /// <summary>Seçili kutu (yoksa null). Seçili kutu kalın çerçeveyle gösterilir.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public (int Olasilik, int Siddet)? Secili { get; private set; }

    /// <summary>Bir kutuya tıklanınca tetiklenir; aynı kutuya tekrar tıklanırsa seçim kalkar (null).</summary>
    public event EventHandler<(int Olasilik, int Siddet)?>? HucreSecildi;

    /// <summary>Matrisi verilen (olasılık, şiddet) çiftleriyle doldurur.</summary>
    public void Doldur(IEnumerable<(int Olasilik, int Siddet)> degerler)
    {
        Array.Clear(_sayilar);
        foreach (var (o, s) in degerler)
            _sayilar[Math.Clamp(o, 1, 5), Math.Clamp(s, 1, 5)]++;
        Ciz();
    }

    public void SecimiKaldir()
    {
        Secili = null;
        Ciz();
    }

    private void Ciz()
    {
        var html = new StringBuilder("<div class='kok tam'>");
        for (int o = 5; o >= 1; o--)
        {
            html.Append($"<div class='sat'><div class='no'>{o}</div>");
            for (int s = 1; s <= 5; s++)
            {
                int sayi = _sayilar[o, s];
                var renk = RiskRenkleri.MatrisRengi(o, s);
                string yazi = o * s is > 4 and <= 9 ? "#3c3c3c" : "#ffffff";
                // Boş kutular soluk, dolu kutular canlı renkte.
                html.Append($"<div class='h {(sayi == 0 ? "bosluk" : "")} {(Secili == (o, s) ? "sec" : "")}' id='h{o}{s}' title='Olasılık {o}, şiddet {s}: {sayi} ekipman' " +
                            $"style='background-color:{Renkler.Metin(renk)};color:{yazi}'>{(sayi == 0 ? "" : sayi)}</div>");
            }
            html.Append("</div>");
        }
        html.Append("<div class='sat'><div class='no'></div>");
        for (int s = 1; s <= 5; s++)
            html.Append($"<div class='e'>{s}</div>");
        html.Append("</div></div>");
        Yaz(html.ToString(), Stil);
    }

    protected override void OnTiklandi(string kimlik)
    {
        base.OnTiklandi(kimlik);
        if (kimlik.Length != 3 || kimlik[0] != 'h')
            return;
        var kutu = (kimlik[1] - '0', kimlik[2] - '0');
        Secili = Secili == kutu ? null : kutu;
        Ciz();
        HucreSecildi?.Invoke(this, Secili);
    }
}
