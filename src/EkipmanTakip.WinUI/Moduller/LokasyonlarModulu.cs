using System.Collections;
using DevExpress.Data;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Formlar;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>Lokasyon listesi. Ortak davranışın tamamı ListeModulu'nden gelir.</summary>
public class LokasyonlarModulu : ListeModulu
{
    private readonly LokasyonServisi _servis = new();
    private Dictionary<int, int> _ekipmanSayilari = new();

    public LokasyonlarModulu() => btnEkle.Ad = "Yeni lokasyon";

    public override string Baslik => "Lokasyonlar";

    protected override async Task<IList> VerileriGetirAsync()
    {
        _ekipmanSayilari = await _servis.EkipmanSayilariAsync();
        return await _servis.TumunuGetirAsync();
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Lokasyon.Bina), "Bina");
        SutunEkle(nameof(Lokasyon.Kat), "Kat");
        SutunEkle(nameof(Lokasyon.Ad), "Lokasyon Adı");
        ModernGorunum.SagindaBoslukBirak(HesaplananSutunEkle("EkipmanSayisi", "Ekipman Sayısı", UnboundColumnType.Integer));
        SutunEkle(nameof(Lokasyon.Aciklama), "Açıklama");
    }

    protected override object? HesaplananDeger(object satir, string alan)
        => alan == "EkipmanSayisi" && satir is Lokasyon l ? _ekipmanSayilari.GetValueOrDefault(l.Id) : null;

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new LokasyonFormu(null);

        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");
        return new LokasyonFormu(kayit);
    }

    protected override Task SilAsync(BaseEntity secili) => _servis.SilAsync(secili.Id);
}
