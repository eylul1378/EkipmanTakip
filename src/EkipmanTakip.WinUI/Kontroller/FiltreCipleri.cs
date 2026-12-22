using System.ComponentModel;
using System.Text;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>Tablonun üstündeki hap biçimli hızlı filtreler (ör. "Tümü 154", "Çalışıyor 141"). Aynı anda biri seçilidir.</summary>
[ToolboxItem(false)]
public class FiltreCipleri : HtmlKutu
{
    private IReadOnlyList<(string Ad, int Sayi, Color? Renk)> _cipler = Array.Empty<(string, int, Color?)>();

    public int Secili { get; private set; }

    public event EventHandler? SecimDegisti;

    public FiltreCipleri() => Height = TemaYoneticisi.Px(38);

    /// <summary>Çiplerin adlarını, sayılarını ve isteğe bağlı renk noktalarını yeniler; seçim korunur.</summary>
    public void Doldur(IReadOnlyList<(string Ad, int Sayi, Color? Renk)> cipler)
    {
        _cipler = cipler;
        Ciz();
    }

    private void Ciz()
    {
        var html = new StringBuilder("<div class='kok s'>");
        for (int i = 0; i < _cipler.Count; i++)
        {
            string nokta = _cipler[i].Renk is { } renk ? $"<div class='nk' style='background-color:{Renkler.Metin(renk)}'></div>" : "";
            html.Append($"<div class='cip {(i == Secili ? "sec" : "")}' id='cip{i}'>{nokta}<div>{Metin(_cipler[i].Ad)}</div><div class='ia say'>{_cipler[i].Sayi}</div></div>");
        }
        html.Append("</div>");
        Yaz(html.ToString(), """
            .cip{display:flex;align-items:center;height:32px;padding:0px 13px;margin-right:7px;border-radius:17px;border:1px solid ~Kenar;background-color:~Kart;font-family:'~KalinTip';color:~MenuYazi;}
            .cip:hover{background-color:~Uzerinde;}
            .say{opacity:0.65;}
            .nk{width:9px;height:9px;border-radius:5px;margin-right:8px;}
            .sec{background-color:~Vurgu;border:1px solid ~Vurgu;color:~VurguYazi;}
            .sec:hover{background-color:~Vurgu;}
            """);
    }

    protected override void OnTiklandi(string kimlik)
    {
        base.OnTiklandi(kimlik);
        if (!int.TryParse(kimlik.Replace("cip", ""), out int sira) || sira == Secili)
            return;
        Secili = sira;
        Ciz();
        SecimDegisti?.Invoke(this, EventArgs.Empty);
    }
}
