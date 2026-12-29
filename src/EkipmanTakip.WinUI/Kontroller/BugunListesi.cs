using System.ComponentModel;
using System.Text;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Moduller;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>Listeden seçilen iş: açılacak ekran, kayıt ve işin ait olduğu ekipman.</summary>
public sealed record BugunIsi(string Ekran, int KayitId, int? EkipmanId, string Kod, string Baslik, string Aciklama, string Ikon, Color Renk, Color Zemin);

/// <summary>
/// "Bugün ilgilenilecekler": en acil açık arızalar, en çok geciken bakımlar ve yapay zekanın arıza beklediği
/// ekipman tek listede. Kartın yüksekliğine sığan kadar satır gösterilir.
/// </summary>
[ToolboxItem(false)]
public class BugunListesi : HtmlKart
{
    private const int SatirYuksekligi = 62;
    private const string Stil = """
        .sat{display:flex;align-items:center;height:61px;padding:0px 18px;border-top:1px solid ~Ayrac;}
        .sat:hover{background-color:~Uzerinde;}
        .kut{display:flex;align-items:center;justify-content:center;width:36px;height:36px;border-radius:11px;margin-right:12px;}
        .ac{color:~Soluk;font-size:12px;margin-top:1px;}
        .yok{color:~Soluk;padding:16px 18px;}
        """;

    private GostergeOzeti? _ozet;
    private List<BugunIsi> _isler = new();

    public event EventHandler<BugunIsi>? IsSecildi;

    /// <summary>"Tüm arızalar" bağlantısına tıklanınca tetiklenir.</summary>
    public event EventHandler? TumuIstendi;

    public void Doldur(GostergeOzeti ozet)
    {
        _ozet = ozet;
        Ciz();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        YerlesimdenSonra(Ciz);
    }

    /// <summary>
    /// Satırlar paylaştırılır: son satır yapay zeka tahmini, kalanların yarısı arıza, yarısı geciken bakımdır.
    /// Birinden yeterince yoksa yeri diğerine verilir.
    /// </summary>
    private List<BugunIsi> IsleriSec(GostergeOzeti o, int satir)
    {
        var r = Renkler.Simdiki;
        var arizalar = o.AcikArizalar.Select(a => new BugunIsi(Ekranlar.Arizalar, a.ArizaId, null, a.Kod, a.Baslik,
            a.Teknisyen == "-" ? $"Teknisyen atanmadı · {a.Oncelik.GorunenAd()} öncelik" : $"{a.Durum.GorunenAd()} · {a.Teknisyen}",
            Ikonlar.Ariza, r.Kirmizi, r.KirmiziZemin)).ToList();
        var bakimlar = o.YaklasanBakimlar.Where(b => b.GecikmeGun >= 0).Select(b => new BugunIsi(Ekranlar.BakimPlanlari, b.PlanId, b.EkipmanId, b.Kod, $"{b.EkipmanAdi} bakımı",
            b.GecikmeGun == 0 ? "Bugün yapılacak" : b.Durum, Ikonlar.BakimPlani, r.Turuncu, r.TuruncuZemin)).ToList();
        var tahmin = o.EnYuksekTahmin is { } t
            ? new[] { new BugunIsi(Ekranlar.YapayZeka, t.EkipmanId, t.EkipmanId, t.Kod, $"Arıza olasılığı %{t.Olasilik * 100:0}", $"{t.EkipmanAdi} · 30 gün içinde", Ikonlar.YapayZeka, r.Vurgu, r.VurguZemin) }
            : Array.Empty<BugunIsi>();

        int kalan = satir - tahmin.Length;
        int arizaSayisi = Math.Min(arizalar.Count, Math.Max((kalan + 1) / 2, kalan - bakimlar.Count));
        return arizalar.Take(arizaSayisi).Concat(bakimlar.Take(kalan - arizaSayisi)).Concat(tahmin).ToList();
    }

    private void Ciz()
    {
        if (_ozet == null)
            return;
        double yukseklik = Height / (double)TemaYoneticisi.EkranOlcegi / TemaYoneticisi.Olcek - 56;
        _isler = IsleriSec(_ozet, Math.Max(3, (int)(yukseklik / SatirYuksekligi)));
        int sigan = Math.Max(14, (int)((HtmlGenisligi / TemaYoneticisi.Olcek - 112) / 6.7)); // bir satıra sığan harf sayısı

        var html = new StringBuilder(BaslikSatiri(sigan < 30 ? "Bugün" : "Bugün ilgilenilecekler", "<div class='bag' id='tumu'>Tüm arızalar</div>"));
        if (_isler.Count == 0)
            html.Append("<div class='yok'>Bekleyen iş yok.</div>");
        for (int i = 0; i < _isler.Count; i++)
        {
            var s = _isler[i];
            html.Append($"<div class='sat' id='is{i}' title='{Metin($"{s.Kod} · {s.Baslik}")}'><div class='kut' style='background-color:{Renkler.Metin(s.Zemin)}'>{Ikon(s.Ikon, s.Renk)}</div>" +
                        $"<div class='d'><div class='k'>{Metin(Kisalt($"{s.Kod} · {s.Baslik}", sigan))}</div><div class='ac'>{Metin(Kisalt(s.Aciklama, sigan + 5))}</div></div>" +
                        $"<div class='bos'></div>{Ikon(Ikonlar.Sag, Renkler.Simdiki.Silik, "ik")}</div>");
        }
        KartYaz(html.ToString(), Stil);
    }

    protected override void OnTiklandi(string kimlik)
    {
        base.OnTiklandi(kimlik);
        if (kimlik == "tumu")
            TumuIstendi?.Invoke(this, EventArgs.Empty);
        else if (kimlik.StartsWith("is") && int.TryParse(kimlik[2..], out int sira) && sira < _isler.Count)
            IsSecildi?.Invoke(this, _isler[sira]);
    }
}
