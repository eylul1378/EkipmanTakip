using DevExpress.XtraEditors;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Ana penceredeki tüm ekranların (modüllerin) türediği temel sınıf.
/// Ana form hangi modül açılırsa açılsın sadece bu sınıfın metotlarını çağırır (çok biçimlilik).
/// </summary>
public class ModulKontrolu : XtraUserControl
{
    /// <summary>Pencere başlığında görünen modül adı. Alt sınıflar ezer (override).</summary>
    public virtual string Baslik => "Modül";

    /// <summary>Modül ekrana yerleştikten sonra verilerini yükler.</summary>
    public virtual Task YukleAsync() => Task.CompletedTask;

    protected static Oturum Oturum => Oturum.Ornek;

    /// <summary>Ekran açılırken şerit, tablo ve panellere ortak modern görünüm uygulanır.</summary>
    protected override void OnLoad(EventArgs e)
    {
        ModernGorunum.Uygula(this);
        base.OnLoad(e);
    }
}
