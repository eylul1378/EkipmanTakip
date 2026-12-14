using System.ComponentModel.DataAnnotations;
using System.Reflection;
using DevExpress.XtraEditors.Controls;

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

    /// <summary>Açılır listeyi enum değerleriyle doldurur (ekranda Türkçe adı, arkada enum değeri).</summary>
    public static void Doldur<TEnum>(ImageComboBoxItemCollection ogeler, Func<TEnum, bool>? filtre = null)
        where TEnum : struct, Enum
    {
        ogeler.BeginUpdate();
        ogeler.Clear();
        foreach (var deger in Enum.GetValues<TEnum>())
        {
            if (filtre == null || filtre(deger))
                ogeler.Add(new ImageComboBoxItem(deger.GorunenAd(), deger));
        }
        ogeler.EndUpdate();
    }
}
