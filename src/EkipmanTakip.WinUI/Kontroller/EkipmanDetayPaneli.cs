using System.ComponentModel;
using System.Globalization;
using System.Text;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Ekipman listesinin sağındaki detay kartı: seçili ekipmanın risk puanı, arıza olasılığı, bilgileri, sonraki
/// bakımı ve son arızaları. Alttaki düğmelerle ekipman düzenlenir veya arıza işlemine geçilir.
/// </summary>
[ToolboxItem(false)]
public class EkipmanDetayPaneli : HtmlKart
{
    /// <summary>Risk puanı en fazla 5 × 5 × 5 olabilir.</summary>
    public const int EnYuksekPuan = 125;

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private const string Stil = """
        .bs{height:166px;position:relative;color:#fefefe;}
        .bic{padding:16px 18px 0px 20px;position:relative;}
        .ust{display:flex;align-items:center;}
        .b{font-family:'~KalinTip';font-size:18px;}
        .risk{display:flex;align-items:center;margin-top:12px;}
        .hk{width:74px;height:74px;position:relative;}
        .halka{width:74px;height:74px;}
        .puan{position:absolute;left:0px;top:22px;width:74px;text-align:center;font-family:'~KalinTip';font-size:20px;}
        .rz{margin-left:14px;}
        .rb{font-family:'~KalinTip';font-size:15px;}
        .ac{opacity:0.92;font-size:12px;}
        .ic{display:flex;flex-direction:column;flex-grow:1;padding:6px 18px 16px 18px;}
        .sat{display:flex;align-items:center;height:32px;border-bottom:1px solid ~Ayrac;}
        .bas{font-family:'~KalinTip';margin-top:14px;margin-bottom:4px;}
        .ar{display:flex;align-items:center;height:28px;}
        .ar:hover{color:~VurguKoyu;}
        .nk{width:8px;height:8px;border-radius:4px;margin-right:10px;background-color:~Kenar;}
        .nkk{background-color:~Kirmizi;}
        .dg{display:flex;}
        .dgm{flex-grow:1;margin-left:0px;margin-right:8px;justify-content:center;}
        .son{margin-right:0px;}
        .yok{color:~Soluk;padding:20px;}
        """;

    /// <summary>"Düzenle" düğmesi gösterilsin mi (yalnız yönetici).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Duzenlenebilir { get; set; }

    public void Bosalt()
    {
        _goster = null;
        KartYaz("<div class='yok'>Ayrıntılarını görmek için bir ekipman seçin.</div>", Stil);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        _goster?.Invoke(); // düğmeler kartın altında kalsın
    }

    private Action? _goster;

    /// <param name="arizalar">Ekipmanın bütün arızaları (en yeni önce).</param>
    /// <param name="plan">Sıradaki bakım; bakım planı yoksa null.</param>
    public void Goster(Ekipman e, RiskDegerlendirmesi? risk, IReadOnlyList<ArizaKaydi> arizalar, BakimPlani? plan)
    {
        _goster = () => Goster(e, risk, arizalar, plan);
        var r = Renkler.Simdiki;
        int ustBoy = TemaYoneticisi.Css(166);
        string markaModel = $"{e.Marka} {e.Model}".Trim();
        var html = new StringBuilder($"<div class='bs'>{RenkGecisi(HtmlGenisligi - 2, ustBoy, TemaYoneticisi.Css(17), 0, 40, ustBoy * 0.8)}<div class='bic'>");
        html.Append($"<div class='ust'><div><div class='ac'>{Metin(markaModel.Length == 0 ? e.Kod : $"{e.Kod} · {markaModel}")}</div>" +
                    $"<div class='b'>{Metin(Kisalt(e.Ad, 22))}</div></div><div class='bos'></div>{Rozet(e.Durum)}</div>");

        if (risk == null)
        {
            html.Append("<div class='risk'><div class='ac'>Bu ekipman için risk hesaplanmadı.</div></div>");
        }
        else
        {
            string olasilik = risk.YapayZekaTahmini is { } t ? $"30 günde arıza olasılığı %{t * 100:0}" : "Arıza olasılığı hesaplanmadı";
            html.Append($"<div class='risk'><div class='hk' title='En yüksek puan {EnYuksekPuan}'>" +
                        Resim($"halka{risk.RiskPuani}", () => MiniGrafik.Halka((double)risk.RiskPuani / EnYuksekPuan, MiniGrafik.Beyaz, 9, renkliZemin: true), "halka") +
                        $"<div class='puan'>{risk.RiskPuani}</div></div><div class='rz'><div class='rb'>{Metin(risk.RiskSeviyesi.GorunenAd())} risk</div><div class='ac'>{olasilik}</div></div></div>");
        }
        html.Append($"</div></div><div class='ic' style='height:{HtmlYuksekligi(455) - ustBoy - TemaYoneticisi.Css(24)}px'>");

        html.Append("<div class='bilgi'>");
        void Satir(string ad, string deger, string sinif = "k")
            => html.Append($"<div class='sat'><div class='sn'>{Metin(ad)}</div><div class='bos'></div><div class='{sinif}'>{Metin(deger)}</div></div>");
        Satir("Lokasyon", Kisalt(e.Lokasyon.Ad, 30));
        Satir("Kategori", e.Kategori.Ad);
        Satir("Kritiklik", e.Kritiklik.GorunenAd());
        Satir("Alım tarihi", $"{e.AlimTarihi:dd.MM.yyyy} ({e.Yas.ToString("0.0", Tr)} yıl)");
        Satir("Garanti", e.GarantiBitisTarihi is not { } bitis ? "Yok" : e.GarantideMi ? $"{bitis:dd.MM.yyyy} tarihine kadar" : "Bitti");
        Satir("Sonraki bakım", plan == null ? "Plan yok" : plan.GeciktiMi ? $"{plan.GecikmeGun} gün gecikti" : $"{plan.SonrakiBakimTarihi:dd.MM.yyyy}");
        html.Append("</div>");

        // Alçak ekranda düğmelere yer kalsın diye daha az arıza gösterilir.
        double bosYer = Height / TemaYoneticisi.EkranOlcegi / TemaYoneticisi.Olcek - 485;
        int arizaSayisi = Math.Clamp((int)(bosYer / 28), 0, 3);
        if (arizaSayisi > 0)
            html.Append("<div class='bas'>Son arızalar</div>");
        if (arizalar.Count == 0 && arizaSayisi > 0)
            html.Append("<div class='sn'>Kayıtlı arıza yok.</div>");
        foreach (var a in arizalar.Take(arizaSayisi))
            html.Append($"<div class='ar' id='ariza{a.Id}'><div class='nk {(a.KapaliMi ? "" : "nkk")}'></div><div>{Metin(Kisalt(a.Baslik, 28))}</div><div class='bos'></div><div class='sn'>{a.ArizaTarihi:dd.MM.yyyy}</div></div>");

        html.Append("<div class='bos'></div><div class='dg'>");
        if (Duzenlenebilir)
            html.Append($"<div class='bt dgm' id='duzenle'>{Ikon(Ikonlar.Duzenle, r.MenuYazi)}<div class='ia'>Düzenle</div></div>");
        var acik = arizalar.FirstOrDefault(a => !a.KapaliMi);
        html.Append(acik == null
            ? $"<div class='bt btm dgm son' id='bildir'>{Ikon(Ikonlar.Ariza, r.VurguYazi)}<div class='ia'>Arıza bildir</div></div>"
            : $"<div class='bt btm dgm son' id='ariza{acik.Id}'>{Ikon(Ikonlar.Tamir, r.VurguYazi)}<div class='ia'>Arızaya git</div></div>");
        html.Append("</div></div>");
        KartYaz(html.ToString(), Stil);
    }
}
