using System.Security.Cryptography;

namespace EkipmanTakip.Business.Guvenlik;

/// <summary>
/// Kullanıcı şifrelerini PBKDF2 algoritması ile güvenli şekilde özetler (hash).
/// Şifre veritabanında asla düz metin olarak tutulmaz; her şifreye rastgele bir "tuz" (salt) eklenir.
/// Saklanan biçim: iterasyon.tuz.ozet (Base64)
/// </summary>
public static class SifreHasher
{
    private const int TuzBoyutu = 16;      // 128 bit
    private const int OzetBoyutu = 32;     // 256 bit
    private const int Iterasyon = 100_000; // Kaba kuvvet saldırılarını yavaşlatır
    private static readonly HashAlgorithmName Algoritma = HashAlgorithmName.SHA256;

    public static string Hashle(string sifre)
    {
        ArgumentException.ThrowIfNullOrEmpty(sifre);

        byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Iterasyon, Algoritma, OzetBoyutu);

        return $"{Iterasyon}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(ozet)}";
    }

    public static bool Dogrula(string sifre, string saklananHash)
    {
        if (string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(saklananHash))
            return false;

        var parcalar = saklananHash.Split('.');
        if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out int iterasyon))
            return false;

        byte[] tuz = Convert.FromBase64String(parcalar[1]);
        byte[] beklenen = Convert.FromBase64String(parcalar[2]);
        byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, iterasyon, Algoritma, beklenen.Length);

        // Sabit zamanlı karşılaştırma: zamanlama saldırılarına karşı koruma.
        return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
    }
}
