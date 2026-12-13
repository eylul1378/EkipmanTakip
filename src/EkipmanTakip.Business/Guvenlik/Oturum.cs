using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Guvenlik;

/// <summary>
/// Giriş yapmış kullanıcının bilgisini uygulama boyunca tutar.
/// Singleton deseni: programda bu sınıftan sadece bir nesne olabilir (Oturum.Ornek).
/// </summary>
public sealed class Oturum
{
    private static readonly Lazy<Oturum> _ornek = new(() => new Oturum());

    /// <summary>Tek oturum nesnesine erişim noktası.</summary>
    public static Oturum Ornek => _ornek.Value;

    /// <summary>Hangi rolün hangi yetkilere sahip olduğu (rol → yetki kümesi).</summary>
    private static readonly Dictionary<KullaniciRolu, HashSet<Yetki>> YetkiTablosu = new()
    {
        [KullaniciRolu.Yonetici] = new HashSet<Yetki>(Enum.GetValues<Yetki>()),
        [KullaniciRolu.Teknisyen] = new HashSet<Yetki>
        {
            Yetki.GostergePaneli, Yetki.EkipmanGoruntuleme, Yetki.ArizaBildirme, Yetki.ArizaMudahale,
            Yetki.BakimYonetimi, Yetki.RiskDegerlendirme, Yetki.YapayZeka, Yetki.Raporlar,
        },
        [KullaniciRolu.Operator] = new HashSet<Yetki>
        {
            Yetki.GostergePaneli, Yetki.EkipmanGoruntuleme, Yetki.ArizaBildirme,
        },
    };

    // Kurucu private: dışarıdan "new Oturum()" yazılamaz.
    private Oturum()
    {
    }

    public Kullanici? Kullanici { get; private set; }

    public DateTime? GirisZamani { get; private set; }

    public bool AcikMi => Kullanici != null;

    /// <summary>Oturum açık değilse hata fırlatır; açıksa kullanıcıyı döner.</summary>
    public Kullanici AktifKullanici => Kullanici ?? throw new InvalidOperationException("Oturum açılmamış.");

    public void Baslat(Kullanici kullanici)
    {
        Kullanici = kullanici ?? throw new ArgumentNullException(nameof(kullanici));
        GirisZamani = DateTime.Now;
    }

    public void Kapat()
    {
        Kullanici = null;
        GirisZamani = null;
    }

    public bool YetkiliMi(Yetki yetki)
        => Kullanici != null && YetkiTablosu.TryGetValue(Kullanici.Rol, out var yetkiler) && yetkiler.Contains(yetki);

    /// <summary>Belirli bir rolün yetkilerini döner (yetki tablosunu göstermek için).</summary>
    public static IReadOnlyCollection<Yetki> RolYetkileri(KullaniciRolu rol)
        => YetkiTablosu.TryGetValue(rol, out var y) ? y : Array.Empty<Yetki>();
}
