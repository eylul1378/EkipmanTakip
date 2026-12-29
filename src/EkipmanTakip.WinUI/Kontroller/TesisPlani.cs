using System.ComponentModel;
using System.Text;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Tesis planı: her lokasyon bir oda, odanın içindeki her altıgen bir ekipmandır. Altıgenin rengi ekipmanın risk
/// seviyesini gösterir; arızalı ekipman kırmızı parlar ve ünlem taşır. Altıgene tıklanınca ekipman, odaya
/// tıklanınca o lokasyonun ekipmanları açılır. Odaların yeri temsilidir; genişliği ekipman sayısına göre değişir.
/// </summary>
[ToolboxItem(false)]
public class TesisPlani : HtmlKart
{
    // Ölçüler (96 DPI, normal yazı boyutu)
    private const double AltigenGenislik = 28, AltigenYukseklik = 28, OdaKenari = 24, OdaUstu = 38, OdaAraligi = 10, KoridorPayi = 18;

    private const string Stil = """
        .gos{display:flex;align-items:center;margin-left:15px;color:~Soluk;font-size:12px;}
        .gi{width:15px;height:16px;margin-right:4px;}
        .gb{width:19px;height:20px;}
        .plan{margin:0px 16px 16px 16px;padding:12px 7px 2px 7px;background-color:~Plan;border-radius:14px;}
        .sira{display:flex;}
        .koridor{height:6px;margin:0px 5px 12px 5px;border-radius:3px;background-color:~Kenar;}
        .oda{margin:0px 5px 10px 5px;padding:9px 10px 0px 12px;background-color:~Kart;border:1px solid ~Kenar;border-radius:13px;}
        .oda:hover{border:1px solid ~Vurgu;}
        .ob{display:flex;height:25px;margin-right:4px;}
        .on{font-family:'~KalinTip';font-size:12px;}
        .os{color:~Soluk;font-size:12px;}
        .ici{display:flex;flex-wrap:wrap;margin-left:-3px;}
        .hx{width:28px;height:28px;}
        .hx:hover{opacity:0.6;}
        .hr{width:28px;height:30px;}
        """;

    /// <summary>Plandaki bir oda: lokasyon, genişliği ve bir satırına sığan altıgen sayısı.</summary>
    private sealed record Oda(HaritaLokasyonu Lokasyon, double Genislik)
    {
        public int Sutun => Math.Max(1, (int)((Genislik - OdaKenari) / AltigenGenislik));
        public int Satir => (Lokasyon.Ekipmanlar.Count + Sutun - 1) / Sutun;
    }

    private List<HaritaLokasyonu> _lokasyonlar = new();

    /// <summary>Bir ekipmanın altıgenine tıklanınca ekipmanın kimlik numarasıyla tetiklenir.</summary>
    public event EventHandler<int>? EkipmanSecildi;

    /// <summary>Bir odaya tıklanınca lokasyonun kimlik numarasıyla tetiklenir.</summary>
    public event EventHandler<int>? LokasyonSecildi;

    public void Doldur(List<HaritaLokasyonu> lokasyonlar)
    {
        // Kalabalık bölümler üstte büyük odalarda, küçükler altta yan yana durur.
        _lokasyonlar = lokasyonlar.OrderByDescending(l => l.Ekipmanlar.Count).ThenBy(l => l.Ad).ToList();
        YerlesimdenSonra(Ciz);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        // Pencere simge durumuna küçültülünce kart birkaç piksele iner; o hâlde plan çizilmez, büyüyünce yeniden çizilir.
        if (_lokasyonlar.Count > 0 && Width > TemaYoneticisi.Px(200))
            YerlesimdenSonra(Ciz);
    }

    /// <summary>Planın içeriğinin tamamı için gereken yükseklik (ekran pikseli).</summary>
    public int GerekenYukseklik(int genislik) => TemaYoneticisi.Px(Yukseklik(Yerlestir(IcGenislik(genislik))) + 80);

    /// <summary>Kartın içinde odalara kalan genişlik (normal yazı boyutuna göre).</summary>
    private static double IcGenislik(int genislik) => (genislik / (double)TemaYoneticisi.EkranOlcegi - 2) / TemaYoneticisi.Olcek - 32 - 14;

    private static double Yukseklik(List<List<Oda>> satirlar)
        => satirlar.Sum(OdaYuksekligi) + satirlar.Count * OdaAraligi + (satirlar.Count > 1 ? KoridorPayi : 0);

    private static double OdaYuksekligi(List<Oda> satir) => OdaUstu + 8 + AltigenYukseklik * satir.Max(o => o.Satir);

    /// <summary>
    /// Lokasyonlar satırlara, her satıra yakın sayıda ekipman düşecek biçimde bölünür. Farklı satır sayıları denenir,
    /// odaların adı sığan yerleşimlerden en alçak olanı seçilir.
    /// </summary>
    private List<List<Oda>> Yerlestir(double genislik)
    {
        const double enDarOda = 132;
        List<List<Oda>>? enIyi = null;
        for (int satirSayisi = 1; satirSayisi <= _lokasyonlar.Count; satirSayisi++)
        {
            var yerlesim = SatirlaraBol(satirSayisi).Select(s => Boyutlandir(s, genislik, enDarOda)).ToList();
            if (satirSayisi < _lokasyonlar.Count && yerlesim.Any(s => s.Any(o => o.Genislik < enDarOda)))
                continue;
            if (enIyi == null || Yukseklik(yerlesim) < Yukseklik(enIyi))
                enIyi = yerlesim;
        }
        return enIyi ?? new();
    }

    private List<List<HaritaLokasyonu>> SatirlaraBol(int satirSayisi)
    {
        var satirlar = new List<List<HaritaLokasyonu>>();
        int sira = 0;
        double kalanEkipman = _lokasyonlar.Sum(l => l.Ekipmanlar.Count);
        for (int s = satirSayisi; s > 0; s--)
        {
            double hedef = kalanEkipman / s;
            var satir = new List<HaritaLokasyonu> { _lokasyonlar[sira++] };
            // Kalan her satıra en az bir oda düşmeli; son satır kalanların hepsini alır.
            while (sira < _lokasyonlar.Count - (s - 1) &&
                   (s == 1 || satir.Sum(l => l.Ekipmanlar.Count) + _lokasyonlar[sira].Ekipmanlar.Count / 2.0 <= hedef))
                satir.Add(_lokasyonlar[sira++]);
            kalanEkipman -= satir.Sum(l => l.Ekipmanlar.Count);
            satirlar.Add(satir);
        }
        return satirlar;
    }

    /// <summary>Satırın genişliği odalara ekipman sayılarıyla orantılı dağıtılır; hiçbir oda adının sığmayacağı kadar daralmaz.</summary>
    private static List<Oda> Boyutlandir(List<HaritaLokasyonu> satir, double genislik, double enDar)
    {
        double paylasilan = genislik - satir.Count * (OdaAraligi + enDar);
        double toplam = Math.Max(1, satir.Sum(l => l.Ekipmanlar.Count));
        return satir.Select(l => new Oda(l, Math.Floor(enDar + paylasilan * l.Ekipmanlar.Count / toplam))).ToList();
    }

    private void Ciz()
    {
        var tumu = _lokasyonlar.SelectMany(l => l.Ekipmanlar).ToList();
        string gosterge = string.Concat(Enum.GetValues<RiskSeviyesi>().Select(s =>
            $"<div class='gos'>{AltigenResmi(s, false, "gi")}<div>{s.GorunenAd()} {tumu.Count(e => e.Seviye == s)}</div></div>"));
        gosterge += $"<div class='gos'>{AltigenResmi(RiskSeviyesi.Kritik, true, "gb")}<div>Arızalı {tumu.Count(e => e.Durum == EkipmanDurumu.Arizali)}</div></div>";

        var satirlar = Yerlestir(IcGenislik(Width));
        // Kart gerekenden uzunsa fazla yükseklik satırlara eşit dağıtılır, altta boşluk kalmaz.
        double bosluk = Height / (double)TemaYoneticisi.EkranOlcegi / TemaYoneticisi.Olcek - 80 - Yukseklik(satirlar);
        double ek = satirlar.Count == 0 ? 0 : Math.Clamp(bosluk / satirlar.Count, 0, 60);

        var html = new StringBuilder(BaslikSatiri("Tesis planı", gosterge)).Append("<div class='plan'>");
        for (int i = 0; i < satirlar.Count; i++)
        {
            if (i == 1)
                html.Append("<div class='koridor'></div>");
            html.Append("<div class='sira'>");
            double yukseklik = OdaYuksekligi(satirlar[i]) + ek - 11; // üst boşluk ve kenarlık çıkarılır
            foreach (var oda in satirlar[i])
                OdaYaz(html, oda, yukseklik);
            html.Append("</div>");
        }
        html.Append("</div>");
        KartYaz(html.ToString(), Stil);
    }

    private void OdaYaz(StringBuilder html, Oda oda, double yukseklik)
    {
        var l = oda.Lokasyon;
        html.Append($"<div class='oda' id='lok{l.Id}' style='width:{TemaYoneticisi.Css(oda.Genislik - OdaKenari)}px;height:{TemaYoneticisi.Css(yukseklik)}px' " +
                    $"title='{Metin($"{l.TamAd}: {l.Say(RiskSeviyesi.Kritik)} kritik, {l.Say(RiskSeviyesi.Yuksek)} yüksek riskli ekipman")}'>" +
                    $"<div class='ob'><div class='on'>{Metin(Kisalt(l.Ad, (int)((oda.Genislik - 50) / 6.6)))}</div><div class='bos'></div><div class='os'>{l.Ekipmanlar.Count}</div></div><div class='ici'>");
        foreach (var e in l.Ekipmanlar)
        {
            string risk = e.Seviye is { } s ? $"{s.GorunenAd()} risk ({e.RiskPuani})" : "Risk hesaplanmadı";
            html.Append($"<div class='hx' id='ek{e.Id}' title='{Metin($"{e.Kod} {e.Ad} · {e.Durum.GorunenAd()} · {risk}")}'>{AltigenResmi(e.Seviye, e.Durum == EkipmanDurumu.Arizali, "hr")}</div>");
        }
        html.Append("</div></div>");
    }

    private string AltigenResmi(RiskSeviyesi? seviye, bool arizali, string sinif)
        => Resim($"altigen{(int?)seviye ?? 0}{(arizali ? "a" : "")}", () => MiniGrafik.Altigen(RiskRenkleri.EkranRengi(seviye), arizali), sinif);

    protected override void OnTiklandi(string kimlik)
    {
        base.OnTiklandi(kimlik);
        if (kimlik.StartsWith("ek") && int.TryParse(kimlik[2..], out int ekipman))
            EkipmanSecildi?.Invoke(this, ekipman);
        else if (kimlik.StartsWith("lok") && int.TryParse(kimlik[3..], out int lokasyon))
            LokasyonSecildi?.Invoke(this, lokasyon);
    }
}
