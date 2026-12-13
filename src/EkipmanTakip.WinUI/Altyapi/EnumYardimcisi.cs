using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>Enum değerlerinin [Display(Name = "...")] ile verilen Türkçe adlarını okur.</summary>
internal static class EnumYardimcisi
{
    /// <summary>Uzantı metodu: KullaniciRolu.Yonetici.GorunenAd() → "Yönetici"</summary>
    public static string GorunenAd(this Enum deger)
    {
        var alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
    }
}
