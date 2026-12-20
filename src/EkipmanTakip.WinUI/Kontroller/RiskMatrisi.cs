using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// 5×5 risk matrisi: satırlar olasılık (yukarıda 5), sütunlar şiddet (sağda 5).
/// Her kutuda o olasılık-şiddet çiftindeki ekipman sayısı yazar; kutuya tıklanınca
/// <see cref="HucreSecildi"/> olayı tetiklenir. Kutu renkleri yeşilden kırmızıya gider.
/// </summary>
[ToolboxItem(true)]
public class RiskMatrisi : XtraUserControl
{
    private const int SolBosluk = 56;
    private const int AltBosluk = 46;
    private readonly int[,] _sayilar = new int[6, 6];

    public RiskMatrisi()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 9f);
        AccessibleName = "Risk matrisi";
        AccessibleRole = AccessibleRole.Table;
    }

    /// <summary>Seçili kutu (yoksa null). Seçili kutu kalın çerçeveyle gösterilir.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public (int Olasilik, int Siddet)? Secili { get; private set; }

    /// <summary>Bir kutuya tıklanınca tetiklenir; aynı kutuya tekrar tıklanırsa seçim kalkar (null).</summary>
    public event EventHandler<(int Olasilik, int Siddet)?>? HucreSecildi;

    /// <summary>Matrisi verilen (olasılık, şiddet) çiftleriyle doldurur.</summary>
    public void Doldur(IEnumerable<(int Olasilik, int Siddet)> degerler)
    {
        Array.Clear(_sayilar);
        foreach (var (o, s) in degerler)
            _sayilar[Math.Clamp(o, 1, 5), Math.Clamp(s, 1, 5)]++;
        Invalidate();
    }

    public void SecimiKaldir()
    {
        Secili = null;
        Invalidate();
    }

    private Rectangle KutuAlani(int olasilik, int siddet)
    {
        int boyut = KutuBoyutu();
        int x = SolBosluk + (siddet - 1) * boyut;
        int y = 8 + (5 - olasilik) * boyut;
        return new Rectangle(x, y, boyut, boyut);
    }

    private int KutuBoyutu() => Math.Max(20, Math.Min((Width - SolBosluk - 10) / 5, (Height - AltBosluk - 8) / 5));

    /// <summary>Matris, DevExpress'in çizim aracıyla (GraphicsCache) ve temanın renkleriyle çizilir.</summary>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var zemin = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.Window);
        var yaziRengi = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.ControlText);

        using var cache = new GraphicsCache(e);
        cache.FillRectangle(zemin, ClientRectangle);
        cache.SmoothingMode = SmoothingMode.AntiAlias;
        using var buyukYazi = new Font("Segoe UI Semibold", 11f);
        using var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        for (int o = 1; o <= 5; o++)
        {
            for (int s = 1; s <= 5; s++)
            {
                var alan = KutuAlani(o, s);
                var kutu = Rectangle.Inflate(alan, -2, -2);
                int sayi = _sayilar[o, s];
                var renk = RiskRenkleri.MatrisRengi(o, s);
                // Boş kutular soluk, dolu kutular canlı renkte.
                cache.FillRectangle(sayi == 0 ? Color.FromArgb(70, renk) : renk, kutu);
                if (sayi > 0)
                {
                    var sayiRengi = o * s is > 4 and <= 9 ? Color.FromArgb(60, 60, 60) : Color.White;
                    cache.DrawString(sayi.ToString(), buyukYazi, sayiRengi, kutu, ortala);
                }
                if (Secili == (o, s))
                    cache.DrawRectangle(cache.GetPen(yaziRengi, 3), Rectangle.Inflate(kutu, -1, -1));
            }
            // Satır numarası (olasılık)
            var satir = KutuAlani(o, 1);
            cache.DrawString(o.ToString(), Font, yaziRengi, new Rectangle(SolBosluk - 22, satir.Y, 20, satir.Height), ortala);
        }

        int boyut = KutuBoyutu();
        for (int s = 1; s <= 5; s++)
        {
            var sutun = KutuAlani(1, s);
            cache.DrawString(s.ToString(), Font, yaziRengi, new Rectangle(sutun.X, sutun.Bottom + 2, sutun.Width, 18), ortala);
        }
        cache.DrawString("Şiddet →", Font, yaziRengi, new Rectangle(SolBosluk, KutuAlani(1, 1).Bottom + 20, boyut * 5, 20), ortala);

        // Dikey "Olasılık" yazısı (DevExpress'in dikey yazı çizimi; aşağıdan yukarı okunur)
        cache.DrawVString("Olasılık →", Font, cache.GetSolidBrush(yaziRengi),
                          new Rectangle(4, 8, 20, boyut * 5), ortala, 270);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Her şey OnPaintBackground'da çizilir.
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        for (int o = 1; o <= 5; o++)
            for (int s = 1; s <= 5; s++)
                if (KutuAlani(o, s).Contains(e.Location))
                {
                    Secili = Secili == (o, s) ? null : (o, s);
                    Invalidate();
                    HucreSecildi?.Invoke(this, Secili);
                    return;
                }
    }
}
