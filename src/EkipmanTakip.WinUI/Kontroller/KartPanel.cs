using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Başlıklı, yuvarlak köşeli kart (grafik ve tablo kutuları için). Eski kutu (GroupControl) görünümünün yerine
/// kullanılır: üstte kalın başlık, altında içerik; içindeki grafik ve tabloların kendi çerçevesi kaldırılır.
/// </summary>
[ToolboxItem(true)]
public class KartPanel : XtraUserControl
{
    private const int Yaricap = 10;
    private string _baslik = string.Empty;

    public KartPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BaslikYuksekliginiAyarla();
        LookAndFeel.StyleChanged += (_, _) => Invalidate();
    }

    /// <summary>Kartın başlığı (GroupControl.Text gibi kullanılır).</summary>
    [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [AllowNull]
    public override string Text
    {
        get => _baslik;
        set
        {
            _baslik = value ?? string.Empty;
            Invalidate();
        }
    }

    private Font BaslikYazisi => new(WindowsFormsSettings.DefaultFont.FontFamily, WindowsFormsSettings.DefaultFont.Size + 0.75f, FontStyle.Bold);

    private void BaslikYuksekliginiAyarla()
    {
        using var yazi = BaslikYazisi;
        int baslik = (int)Math.Ceiling(yazi.GetHeight()) + 18;
        Padding = new Padding(10, baslik, 10, 10);
    }

    /// <summary>İçerik eklenince grafik ve tabloların kendi çerçevesi/zemini karta uydurulur.</summary>
    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        IcerigiUyarla(e.Control);
    }

    // Tasarımcı tabloyu karta, görünümleri tabloya eklemeden önce ekleyebilir; bu yüzden açılışta bir kez daha bakılır.
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        foreach (Control alt in Controls)
            IcerigiUyarla(alt);
    }

    private static void IcerigiUyarla(Control? kontrol)
    {
        switch (kontrol)
        {
            case ChartControl grafik:
                grafik.BorderOptions.Visibility = DefaultBoolean.False;
                break;
            case GridControl tablo:
                foreach (var gorunum in tablo.ViewCollection.OfType<GridView>())
                    gorunum.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                break;
        }
    }

    /// <summary>Kart, DevExpress'in çizim aracıyla (GraphicsCache) ve temanın renkleriyle çizilir.</summary>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var dis = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.Control);
        var ic = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.Window);
        var yazi = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.ControlText);

        using var cache = new GraphicsCache(e);
        cache.FillRectangle(dis, ClientRectangle);
        cache.SmoothingMode = SmoothingMode.AntiAlias;
        var kutu = new Rectangle(0, 0, Width - 1, Height - 1);
        cache.FillRoundedRectangle(Color.FromArgb(TemaYoneticisi.KoyuMu ? 60 : 35, yazi), kutu, new CornerRadius(Yaricap));
        kutu.Inflate(-1, -1);
        cache.FillRoundedRectangle(ic, kutu, new CornerRadius(Yaricap - 1));

        using var baslikYazisi = BaslikYazisi;
        var bicim = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        cache.DrawString(_baslik, baslikYazisi, yazi, new Rectangle(16, 0, Width - 32, Padding.Top), bicim);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Her şey OnPaintBackground'da çizilir.
    }
}
