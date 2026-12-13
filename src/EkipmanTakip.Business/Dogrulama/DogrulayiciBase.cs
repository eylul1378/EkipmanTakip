namespace EkipmanTakip.Business.Dogrulama;

/// <summary>
/// Tüm doğrulayıcıların türediği soyut sınıf.
/// Alt sınıflar sadece KurallariKontrolEt metodunu yazar (Template Method deseni).
/// </summary>
public abstract class DogrulayiciBase<T>
{
    private readonly List<string> _hatalar = new();

    /// <summary>Alt sınıfın kurallarını çalıştırır, hata varsa DogrulamaHatasi fırlatır.</summary>
    public void Dogrula(T nesne)
    {
        ArgumentNullException.ThrowIfNull(nesne);
        _hatalar.Clear();

        KurallariKontrolEt(nesne);

        if (_hatalar.Count > 0)
            throw new DogrulamaHatasi(_hatalar.ToList());
    }

    /// <summary>Hata fırlatmadan geçerli olup olmadığını döner.</summary>
    public bool GecerliMi(T nesne, out IReadOnlyList<string> hatalar)
    {
        try
        {
            Dogrula(nesne);
            hatalar = Array.Empty<string>();
            return true;
        }
        catch (DogrulamaHatasi ex)
        {
            hatalar = ex.Hatalar;
            return false;
        }
    }

    protected abstract void KurallariKontrolEt(T nesne);

    /// <summary>Koşul sağlanmazsa hata mesajını listeye ekler.</summary>
    protected void Kural(bool kosulSaglandi, string hataMesaji)
    {
        if (!kosulSaglandi)
            _hatalar.Add(hataMesaji);
    }

    protected void Zorunlu(string? deger, string alanAdi, int? enFazla = null)
    {
        Kural(!string.IsNullOrWhiteSpace(deger), $"{alanAdi} boş bırakılamaz.");
        if (enFazla.HasValue && deger != null)
            Kural(deger.Length <= enFazla.Value, $"{alanAdi} en fazla {enFazla} karakter olabilir.");
    }

    protected void GecerliEnum<TEnum>(TEnum deger, string alanAdi) where TEnum : struct, Enum
        => Kural(Enum.IsDefined(deger), $"{alanAdi} geçerli bir değer değil.");
}
