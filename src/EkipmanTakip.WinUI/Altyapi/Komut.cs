namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>Komutun ekranda nasıl göründüğü.</summary>
public enum KomutTuru
{
    Normal,
    /// <summary>Ekranın ana işlemi: dolu renkli düğme.</summary>
    Birincil,
    /// <summary>Sadece simge (adı ipucu olarak görünür).</summary>
    Simge,
}

/// <summary>
/// Ekrandaki bir düğmenin tanımı: adı, simgesi, yapacağı iş ve açık/kapalı durumu. Düğmeleri
/// <see cref="Kontroller.SayfaBasligi"/> ve <see cref="Kontroller.KomutSeridi"/> çizer; ekranlar sadece bu nesneyle çalışır.
/// </summary>
public class Komut
{
    private string _ad;
    private string? _ikon;
    private bool _etkin = true;
    private bool _gorunur = true;
    private bool _secili;

    public Komut(string ad, string? ikon, Func<Task> islem, KomutTuru tur = KomutTuru.Normal)
    {
        _ad = ad;
        _ikon = ikon;
        Islem = islem;
        Tur = tur;
    }

    public Komut(string ad, string? ikon, Action islem, KomutTuru tur = KomutTuru.Normal)
        : this(ad, ikon, () => { islem(); return Task.CompletedTask; }, tur)
    {
    }

    public string Ad { get => _ad; set => Ata(ref _ad, value); }
    public string? Ikon { get => _ikon; set => Ata(ref _ikon, value); }
    public bool Etkin { get => _etkin; set => Ata(ref _etkin, value); }
    public bool Gorunur { get => _gorunur; set => Ata(ref _gorunur, value); }

    /// <summary>Seçili görünür (ör. Pano / Liste geçişinde açık olan görünüm).</summary>
    public bool Secili { get => _secili; set => Ata(ref _secili, value); }

    public KomutTuru Tur { get; }

    /// <summary>Doluysa düğme bir menü açar (ör. "Dışa aktar" → Excel, PDF).</summary>
    public IReadOnlyList<Komut> AltKomutlar { get; init; } = Array.Empty<Komut>();

    public Func<Task> Islem { get; }

    /// <summary>Adı, simgesi veya durumu değişince tetiklenir; düğmeyi çizen kontrol yenilenir.</summary>
    public event EventHandler? Degisti;

    private void Ata<T>(ref T alan, T deger)
    {
        if (EqualityComparer<T>.Default.Equals(alan, deger))
            return;
        alan = deger;
        Degisti?.Invoke(this, EventArgs.Empty);
    }
}
