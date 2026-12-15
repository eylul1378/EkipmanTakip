using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Formlardaki "Ekipman" açılır listesini hazırlar: açılan pencerede kod, ad, lokasyon ve
/// durum sütunları vardır ve hepsinde arama yapılabilir. Arıza ve bakım formları ortak kullanır.
/// </summary>
internal static class EkipmanSecici
{
    public static void Hazirla(SearchLookUpEdit secici)
    {
        secici.Properties.DisplayMember = nameof(Ekipman.KodVeAd);
        secici.Properties.ValueMember = nameof(Ekipman.Id);
        secici.Properties.NullText = "Ekipman seçiniz";
        secici.Properties.PopupFormSize = new Size(620, 360);

        var gorunum = (GridView)secici.Properties.PopupView;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.Columns.AddVisible(nameof(Ekipman.Kod), "Kod").Width = 80;
        gorunum.Columns.AddVisible(nameof(Ekipman.Ad), "Ekipman Adı").Width = 170;
        gorunum.Columns.AddVisible("Lokasyon.TamAd", "Lokasyon").Width = 260;
        gorunum.Columns.AddVisible(nameof(Ekipman.Durum), "Durum").Width = 90;
        gorunum.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is Enum deger)
                e.DisplayText = deger.GorunenAd();
        };
    }
}
