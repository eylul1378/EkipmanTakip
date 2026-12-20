using System.ComponentModel;
using System.Diagnostics;
using DevExpress.XtraEditors;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>Dışa aktarılan dosyaları kaydetme ve açma işlerinde ortak hata kontrolü.</summary>
public static class DosyaYardimcisi
{
    /// <summary>
    /// Dosyayı kaydeder; dosya başka programda açıksa veya klasöre yazma izni yoksa uyarı gösterir.
    /// Kaydedilirse kullanıcıya dosyayı açmak isteyip istemediği sorulur.
    /// </summary>
    public static void KaydetVeSor(IWin32Window? sahip, string dosya, Action<string> kaydet, string baslik)
    {
        try
        {
            kaydet(dosya);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            XtraMessageBox.Show(sahip,
                "Dosya kaydedilemedi. Dosya başka bir programda açık olabilir ya da bu klasöre yazma izniniz yok.",
                baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show(sahip, "Dosya kaydedildi. Şimdi açılsın mı?", baslik,
                                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            Ac(sahip, dosya);
    }

    /// <summary>Dosyayı Windows'ta ilişkili programla açar; açacak program yoksa (ör. Excel kurulu değil) bilgi verir.</summary>
    public static void Ac(IWin32Window? sahip, string dosya)
    {
        try
        {
            Process.Start(new ProcessStartInfo(dosya) { UseShellExecute = true });
        }
        catch (Win32Exception)
        {
            XtraMessageBox.Show(sahip,
                $"Bu dosyayı açacak bir program bulunamadı. Dosya şuraya kaydedildi:\n\n{dosya}",
                "Dosyayı Aç", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
