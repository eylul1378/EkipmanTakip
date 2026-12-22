using DevExpress.XtraEditors;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>Bir ekrandan başka bir ekrana geçiş isteği (ör. tesis planındaki ekipmana tıklanınca).</summary>
/// <param name="Kimlik">Açılacak ekranın menüdeki kimliği (bkz. <see cref="Ekranlar"/>).</param>
/// <param name="Hedef">Ekranda ne gösterilecek: seçilecek kayıt veya uygulanacak filtre.</param>
public sealed record EkranIstegi(string Kimlik, EkranHedefi? Hedef = null);

/// <param name="KayitId">Açılınca seçilecek kayıt.</param>
/// <param name="LokasyonId">Açılınca uygulanacak lokasyon filtresi.</param>
/// <param name="YeniKayit">Açılınca yeni kayıt penceresi gösterilsin mi.</param>
/// <param name="EkipmanId">Yeni kayıt penceresinde seçili gelecek ekipman.</param>
/// <param name="Takvim">Bakım planları takvim görünümünde mi açılsın.</param>
public sealed record EkranHedefi(int? KayitId = null, int? LokasyonId = null, bool YeniKayit = false, int? EkipmanId = null, bool Takvim = false);

/// <summary>Menüdeki ekranların kimlikleri.</summary>
public static class Ekranlar
{
    public const string Gosterge = "elmGostergePaneli";
    public const string Ekipmanlar = "elmEkipmanlar";
    public const string Kategoriler = "elmKategoriler";
    public const string Lokasyonlar = "elmLokasyonlar";
    public const string Arizalar = "elmArizalar";
    public const string BakimPlanlari = "elmBakimPlanlari";
    public const string BakimKayitlari = "elmBakimKayitlari";
    public const string Risk = "elmRisk";
    public const string YapayZeka = "elmYapayZeka";
    public const string Raporlar = "elmRaporlar";
    public const string Kullanicilar = "elmKullanicilar";
}

/// <summary>
/// Ana penceredeki tüm ekranların (modüllerin) türediği temel sınıf.
/// Ana form hangi modül açılırsa açılsın sadece bu sınıfın metotlarını çağırır (çok biçimlilik).
/// </summary>
public class ModulKontrolu : XtraUserControl
{
    /// <summary>Ekranın üstündeki başlık ve düğmeler. Alt sınıflar en üste yerleştirir.</summary>
    protected readonly SayfaBasligi sayfaBasligi;

    public ModulKontrolu() : this(new SayfaBasligi())
    {
    }

    /// <param name="baslik">Ekranın başlık alanı; gösterge paneli kendi büyük karşılama alanını verir.</param>
    protected ModulKontrolu(SayfaBasligi baslik)
    {
        sayfaBasligi = baslik;
        sayfaBasligi.Name = "sayfaBasligi";
        sayfaBasligi.Dock = DockStyle.Top;
        Padding = new Padding(TemaYoneticisi.Px(26), 0, TemaYoneticisi.Px(26), TemaYoneticisi.Px(6));
        Appearance.BackColor = Renkler.Simdiki.Zemin;
        Appearance.Options.UseBackColor = true;
    }

    /// <summary>Pencere başlığında görünen modül adı. Alt sınıflar ezer (override).</summary>
    public virtual string Baslik => "Modül";

    /// <summary>Başka bir ekranın açılması istenince tetiklenir; ana pencere ekranı açar.</summary>
    public event EventHandler<EkranIstegi>? EkranIstendi;

    /// <summary>Kayıtlar değişince tetiklenir; ana pencere menüdeki sayıları yeniler.</summary>
    public event EventHandler? VeriDegisti;

    /// <summary>Ekran, kullanıcı başka ekrana bakarken arkada hazırlanıyorsa true ("yükleniyor" animasyonu gösterilmez).</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool ArkadaHazirlaniyor { get; set; }

    /// <summary>Modül ekrana yerleştikten sonra verilerini yükler.</summary>
    public virtual Task YukleAsync() => Task.CompletedTask;

    /// <summary>Ekran belirli bir kayıt veya filtreyle açıldıysa veriler yüklendikten sonra çağrılır.</summary>
    public virtual Task HedefeGitAsync(EkranHedefi hedef) => Task.CompletedTask;

    protected void EkranAc(string kimlik, EkranHedefi? hedef = null) => EkranIstendi?.Invoke(this, new EkranIstegi(kimlik, hedef));

    protected void VeriDegistiBildir() => VeriDegisti?.Invoke(this, EventArgs.Empty);

    protected static Oturum Oturum => Oturum.Ornek;

    /// <summary>Ekran açılırken tablo ve panellere ortak görünüm uygulanır.</summary>
    protected override void OnLoad(EventArgs e)
    {
        sayfaBasligi.Baslik = Baslik;
        ModernGorunum.Uygula(this);
        base.OnLoad(e);
    }
}
