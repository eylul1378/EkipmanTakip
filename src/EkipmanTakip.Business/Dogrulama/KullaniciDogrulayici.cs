using System.Text.RegularExpressions;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dogrulama;

public partial class KullaniciDogrulayici : DogrulayiciBase<Kullanici>
{
    [GeneratedRegex(@"^[a-z0-9._]{3,50}$")]
    private static partial Regex KullaniciAdiDeseni();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EpostaDeseni();

    protected override void KurallariKontrolEt(Kullanici k)
    {
        Zorunlu(k.KullaniciAdi, "Kullanıcı adı", 50);
        Kural(KullaniciAdiDeseni().IsMatch(k.KullaniciAdi ?? ""),
              "Kullanıcı adı 3-50 karakter olmalı; sadece küçük İngilizce harf, rakam, nokta ve alt çizgi içerebilir.");
        Zorunlu(k.Ad, "Ad", 50);
        Zorunlu(k.Soyad, "Soyad", 50);
        Kural(string.IsNullOrWhiteSpace(k.Eposta) || EpostaDeseni().IsMatch(k.Eposta),
              "E-posta adresi geçerli değil.");
        GecerliEnum<KullaniciRolu>(k.Rol, "Rol");
    }

    /// <summary>Yeni şifre için güç kuralları (şifre hash'lenmeden önce kontrol edilir).</summary>
    public static IReadOnlyList<string> SifreKurallariniKontrolEt(string? sifre)
    {
        var hatalar = new List<string>();
        if (string.IsNullOrEmpty(sifre) || sifre.Length < 6)
            hatalar.Add("Şifre en az 6 karakter olmalıdır.");
        else
        {
            if (!sifre.Any(char.IsDigit)) hatalar.Add("Şifre en az bir rakam içermelidir.");
            if (!sifre.Any(char.IsLetter)) hatalar.Add("Şifre en az bir harf içermelidir.");
        }
        return hatalar;
    }
}
