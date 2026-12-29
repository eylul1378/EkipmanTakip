using System.Collections;
using DevExpress.Data;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Formlar;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>Kategori listesi. Ortak davranışın tamamı ListeModulu'nden gelir.</summary>
public class KategorilerModulu : ListeModulu
{
    private readonly KategoriServisi _servis = new();
    private Dictionary<int, int> _ekipmanSayilari = new();

    public KategorilerModulu() => btnEkle.Ad = "Yeni kategori";

    public override string Baslik => "Kategoriler";

    protected override async Task<IList> VerileriGetirAsync()
    {
        _ekipmanSayilari = await _servis.EkipmanSayilariAsync();
        return await _servis.TumunuGetirAsync();
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Kategori.Ad), "Kategori Adı");
        SayiSutunuEkle(nameof(Kategori.VarsayilanBakimPeriyoduGun), "Bakım Periyodu (gün)", "0");
        ModernGorunum.SagindaBoslukBirak(HesaplananSutunEkle("EkipmanSayisi", "Ekipman Sayısı", UnboundColumnType.Integer));
        SutunEkle(nameof(Kategori.Aciklama), "Açıklama");
    }

    protected override object? HesaplananDeger(object satir, string alan)
        => alan == "EkipmanSayisi" && satir is Kategori k ? _ekipmanSayilari.GetValueOrDefault(k.Id) : null;

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new KategoriFormu(null);

        // Düzenleme için kaydın güncel hali veritabanından okunur.
        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");
        return new KategoriFormu(kayit);
    }

    protected override Task SilAsync(BaseEntity secili) => _servis.SilAsync(secili.Id);
}
