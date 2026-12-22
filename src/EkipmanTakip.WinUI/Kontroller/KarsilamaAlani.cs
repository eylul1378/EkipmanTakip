using System.ComponentModel;
using System.Text;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>Karşılama alanındaki bir sayı kartı.</summary>
/// <param name="Kimlik">Karta tıklanınca bildirilen ad.</param>
/// <param name="Renk">Simgenin rengi.</param>
/// <param name="Zemin">Simgenin arkasındaki açık renk.</param>
/// <param name="Cizim">Sağdaki küçük grafiğin HTML'i.</param>
/// <param name="Ipucu">Grafiğin üzerine gelince çıkan açıklama.</param>
public sealed record SayiKarti(string Kimlik, string Baslik, string Deger, string Aciklama, string Ikon, Color Renk, Color Zemin,
                               string Cizim = "", string Ipucu = "");

/// <summary>
/// Gösterge panelinin üstündeki büyük karşılama alanı: renk geçişli zeminde selamlama, hızlı düğmeler ve çalışan
/// ekipman oranı; zeminin alt kenarına binen dört sayı kartı.
/// </summary>
[ToolboxItem(false)]
public class KarsilamaAlani : SayfaBasligi
{
    private const int ZeminYuksekligi = 226, KartYuksekligi = 116, KartUstu = 154;

    private IReadOnlyList<SayiKarti> _kartlar = Array.Empty<SayiKarti>();
    private int _calisan, _toplam;

    public KarsilamaAlani() => Height = TemaYoneticisi.Px(KartUstu + KartYuksekligi + 18);

    /// <summary>Bir sayı kartına tıklanınca kartın kimliğiyle tetiklenir.</summary>
    public event EventHandler<string>? KartSecildi;

    public void Doldur(int calisan, int toplam, IReadOnlyList<SayiKarti> kartlar)
    {
        _calisan = calisan;
        _toplam = toplam;
        _kartlar = kartlar;
        Yenile();
    }

    protected override void OnTiklandi(string kimlik)
    {
        base.OnTiklandi(kimlik);
        if (_kartlar.Any(k => k.Kimlik == kimlik))
            KartSecildi?.Invoke(this, kimlik);
    }

    protected override void Ciz()
    {
        double genislik = HtmlGenisligi, olcek = TemaYoneticisi.Olcek;
        // Dar pencerede önce halka, sonra karttaki küçük grafik, en son simge gizlenir; yazılar her zaman sığar.
        double kart = Math.Floor((genislik - 2 * 22 * olcek - 3 * 14 * olcek) / 4);
        bool halkaSigar = genislik / olcek >= 720, grafikSigar = kart / olcek >= 232, ikonSigar = kart / olcek >= 172;

        var html = new StringBuilder("<div class='kok'>");
        html.Append(RenkGecisi(genislik, TemaYoneticisi.Css(ZeminYuksekligi), TemaYoneticisi.Css(24), TemaYoneticisi.Css(24), TemaYoneticisi.Css(210), TemaYoneticisi.Css(120)));
        html.Append($"<div class='alan'><div class='d'><div class='selam'>{Metin(Baslik)}</div><div class='bl'>{Metin(Bilgi)}</div><div class='dgs'>{Dugmeler()}</div></div><div class='bos'></div>");
        if (halkaSigar && _toplam > 0)
        {
            double oran = (double)_calisan / _toplam;
            html.Append($"<div class='hk'>{Resim($"oran{_calisan}-{_toplam}", () => MiniGrafik.Halka(oran, MiniGrafik.Beyaz, 9.5, renkliZemin: true), "hr")}<div class='hy'>%{oran * 100:0}</div></div>" +
                        $"<div class='ht'><div class='hb'>Çalışan ekipman</div><div class='bl'>{_toplam} ekipmanın</div><div class='bl'>{_calisan} tanesi çalışıyor</div></div>");
        }
        html.Append("</div><div class='kartlar'>");
        foreach (var k in _kartlar)
        {
            html.Append($"<div class='sk' id='{k.Kimlik}' style='width:{kart - 2 * TemaYoneticisi.Css(16) - 2:0}px;'><div class='s'>");
            if (ikonSigar)
                html.Append($"<div class='sik' style='background-color:{Renkler.Metin(k.Zemin)}'>{Ikon(k.Ikon, k.Renk, "si")}</div>");
            html.Append($"<div class='d'><div class='sb'>{Metin(k.Baslik)}</div><div class='sayi{(k.Deger.Length > 8 ? " uzun" : "")}'>{Metin(k.Deger)}</div></div>");
            if (grafikSigar)
                html.Append($"<div class='bos'></div><div title='{Metin(k.Ipucu)}'>{k.Cizim}</div>");
            html.Append($"</div><div class='sa'>{Metin(k.Aciklama)}</div></div>");
        }
        html.Append("</div></div>");
        Yaz(html.ToString(), SeritStili.Replace("~Vurgu1", Renkler.Metin(Renkler.Acik.Serit1)) + $$"""
            .alan{display:flex;height:{{KartUstu - 14}}px;padding:14px 30px 0px 32px;color:#fefefe;position:relative;align-items:center;}
            .selam{font-family:'~KalinTip';font-size:29px;}
            .bl{opacity:0.92;}
            .dgs{display:flex;margin-top:12px;margin-left:-8px;}
            .hk{width:94px;height:94px;position:relative;}
            .hr{width:94px;height:94px;}
            .hy{position:absolute;left:0px;top:32px;width:94px;text-align:center;font-family:'~KalinTip';font-size:21px;}
            .ht{margin-left:16px;}
            .hb{font-family:'~KalinTip';font-size:15px;}
            .kartlar{display:flex;padding:0px 15px 0px 15px;position:relative;}
            .sk{height:{{KartYuksekligi - 28}}px;padding:14px 16px 12px 16px;margin:0px 7px;border-radius:18px;background-color:~Kart;border:1px solid ~Ayrac;box-shadow:0px 5px 14px rgba(45,25,110,0.13);}
            .sk:hover{border:1px solid ~Vurgu;}
            .sik{display:flex;align-items:center;justify-content:center;width:44px;height:44px;border-radius:13px;margin-right:12px;}
            .si{width:23px;height:23px;}
            .sb{color:~Soluk;font-family:'~KalinTip';}
            .sayi{font-family:'~KalinTip';font-size:26px;}
            .uzun{font-size:21px;}
            .sa{color:~Soluk;font-size:12px;margin-top:8px;}
            .cizgi{width:66px;height:34px;}
            .cb{display:flex;align-items:flex-end;height:38px;}
            .ck{width:12px;border-radius:4px;margin-left:5px;}
            .c1{background-color:~Sari;}
            .c2{background-color:~Turuncu;}
            .c3{background-color:~Kirmizi;}
            """);
    }
}
