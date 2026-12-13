namespace EkipmanTakip.Business.Dogrulama;

/// <summary>
/// İş kuralına uymayan bir işlem yapılmak istendiğinde fırlatılan özel hata sınıfı.
/// Arayüz bu hatayı yakalayıp kullanıcıya anlaşılır mesaj gösterir.
/// </summary>
public class DogrulamaHatasi : Exception
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaHatasi(IEnumerable<string> hatalar)
        : this(hatalar.ToList())
    {
    }

    public DogrulamaHatasi(string hata) : this(new List<string> { hata })
    {
    }

    private DogrulamaHatasi(List<string> hatalar)
        : base(string.Join(Environment.NewLine, hatalar))
    {
        Hatalar = hatalar;
    }
}
