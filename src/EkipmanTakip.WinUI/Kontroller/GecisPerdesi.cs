using DevExpress.XtraSplashScreen;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Görünüm değişirken (gece modu, asistan, menü) pencerenin parça parça çizilmesini gizler: önce pencerenin o anki
/// görüntüsü DevExpress'in "Overlay Form" penceresiyle üstüne serilir, değişiklik arkada yapılır, her şey
/// çizilince perde kısa bir geçişle kalkar.
/// </summary>
internal sealed class GecisPerdesi : OverlayWindowPainterBase
{
    /// <summary>Yükleme uzarsa perde en çok bu kadar durur (milisaniye).</summary>
    private const int EnUzunSure = 3000;

    private readonly Control _pencere;
    private readonly Bitmap _goruntu;
    private readonly TaskCompletionSource _cizildi = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private IOverlaySplashScreenHandle? _katman;

    private GecisPerdesi(Control pencere)
    {
        _pencere = pencere;
        _goruntu = GoruntuAl(pencere);
    }

    /// <summary>Pencereyi o anki görüntüsüyle örter; görüntü ekrana gelince geri döner.</summary>
    /// <param name="yumusak">Perde solarak mı kalksın (renk değişiminde), yoksa hemen mi (yerleşim değişiminde).</param>
    public static async Task<GecisPerdesi?> OrtAsync(Control pencere, bool yumusak)
    {
        // Pencere görünmüyorsa gizlenecek bir şey yoktur.
        if (!pencere.Visible || pencere.FindForm()?.WindowState == FormWindowState.Minimized)
            return null;
        var perde = new GecisPerdesi(pencere);
        perde._katman = SplashScreenManager.ShowOverlayForm(pencere, new OverlayWindowOptions(
            fadeIn: false, fadeOut: yumusak, opacity: 1, customPainter: perde, startupDelay: 0, disableInput: false));
        await Task.WhenAny(perde._cizildi.Task, Task.Delay(300));
        return perde;
    }

    /// <summary>Değişiklik bitince çağrılır: bekleyen bütün çizimler tamamlanır, sonra perde kalkar.</summary>
    public async Task KaldirAsync(Task? degisiklik = null)
    {
        if (degisiklik != null)
            await Task.WhenAny(degisiklik, Task.Delay(EnUzunSure));
        await IslerBitsinAsync();
        if (!_pencere.IsDisposed)
            Ciz(_pencere);
        await IslerBitsinAsync();
        Kapat();
    }

    /// <summary>Perdeyi hemen kaldırır (ör. hata mesajı perdenin altında kalmasın).</summary>
    public void Kapat()
    {
        var katman = _katman;
        _katman = null;
        if (katman != null)
            SplashScreenManager.CloseOverlayForm(katman);
    }

    protected override void Draw(OverlayWindowCustomDrawContext context)
    {
        context.DrawArgs.Cache.DrawImage(_goruntu, context.DrawArgs.Bounds);
        context.Handled = true;
        _cizildi.TrySetResult();
    }

    protected override void Dispose()
    {
        _goruntu.Dispose();
        base.Dispose();
    }

    /// <summary>Sırada bekleyen yerleşim ve çizim işleri bitip program boşa çıkana kadar bekler.</summary>
    private static async Task IslerBitsinAsync()
    {
        var bosta = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void Bosta(object? sender, EventArgs e) => bosta.TrySetResult();
        Application.Idle += Bosta;
        try
        {
            await Task.WhenAny(bosta.Task, Task.Delay(EnUzunSure / 3));
        }
        finally
        {
            Application.Idle -= Bosta;
        }
    }

    private static void Ciz(Control kontrol)
    {
        kontrol.Update();
        foreach (Control alt in kontrol.Controls)
        {
            if (alt.Visible)
                Ciz(alt);
        }
    }

    /// <summary>Pencerenin ekranda o an görünen hâli.</summary>
    private static Bitmap GoruntuAl(Control pencere)
    {
        var alan = pencere.RectangleToScreen(pencere.ClientRectangle);
        // Tam ekran pencerenin kenarları ekranın biraz dışına taşar; perde yalnızca görünen kısmı örter.
        if (pencere.FindForm()?.WindowState == FormWindowState.Maximized)
            alan.Intersect(Screen.FromControl(pencere).WorkingArea);
        var goruntu = new Bitmap(alan.Width, alan.Height);
        using var g = Graphics.FromImage(goruntu);
        g.CopyFromScreen(alan.Location, Point.Empty, alan.Size);
        return goruntu;
    }
}
