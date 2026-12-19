using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Gösterge panelindeki sayı kartı (başlık + büyük değer + açıklama + üstte renkli şerit).
/// Özellikler değiştiğinde etiketler otomatik güncellenir (kapsülleme).
/// </summary>
[ToolboxItem(true)]
public class OzetKarti : XtraUserControl
{
    private const int Yaricap = 10;

    private readonly LabelControl _lblBaslik = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top };
    private readonly LabelControl _lblDeger = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top };
    private readonly LabelControl _lblAciklama = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top };
    private Color _vurguRengi = Color.SteelBlue;
    private string _aciklama = string.Empty;

    public OzetKarti()
    {
        // Kart kendisi çizilir (yuvarlak köşe, ince kenar, üstte renkli şerit); etiketler saydamdır.
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Padding = new Padding(16, 12, 10, 6);
        _lblBaslik.Appearance.Font = new Font("Segoe UI", 10f);
        _lblBaslik.Appearance.ForeColor = Color.Gray;
        _lblDeger.Appearance.Font = new Font("Segoe UI Semibold", 22f);
        _lblAciklama.Appearance.Font = new Font("Segoe UI", 8.5f);
        _lblAciklama.Appearance.ForeColor = Color.Gray;
        _lblAciklama.AllowHtmlString = true;

        Controls.Add(_lblAciklama);
        Controls.Add(_lblDeger);
        Controls.Add(_lblBaslik);
        VurguRengi = _vurguRengi;
        _lblDeger.SizeChanged += (_, _) => DegeriSigdir();
        LookAndFeel.StyleChanged += (_, _) => Invalidate(); // açık / koyu tema değişince yeniden çiz
    }

    /// <summary>
    /// Kart, DevExpress'in çizim aracıyla (GraphicsCache) ve temanın renkleriyle çizilir: yuvarlak köşeli
    /// zemin, ince kenar ve üstte kartın renginde bir şerit. Saydam etiketler bu zemini kullanır.
    /// </summary>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var dis = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.Control);
        var ic = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.Window);
        var yazi = LookAndFeelHelper.GetSystemColor(LookAndFeel, SystemColors.ControlText);

        using var cache = new GraphicsCache(e);
        cache.FillRectangle(dis, ClientRectangle);
        cache.SmoothingMode = SmoothingMode.AntiAlias;
        var kutu = new Rectangle(0, 0, Width - 1, Height - 1);
        // İnce kenar: önce kenar renginde kart, sonra bir piksel içeride zemin rengi.
        cache.FillRoundedRectangle(Color.FromArgb(TemaYoneticisi.KoyuMu ? 60 : 35, yazi), kutu, new CornerRadius(Yaricap));
        kutu.Inflate(-1, -1);
        cache.FillRoundedRectangle(ic, kutu, new CornerRadius(Yaricap - 1));
        // Üst şerit: kartın renginde yuvarlak köşeli bant, alt kısmı zemin rengiyle örtülür (4 piksel kalır).
        cache.FillRoundedRectangle(_vurguRengi, new Rectangle(0, 0, Width - 1, Yaricap * 2), new CornerRadius(Yaricap));
        cache.FillRectangle(ic, new Rectangle(1, 4, Width - 3, Yaricap * 2));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Zemin OnPaintBackground'da çizildi; temanın düz zemini üstüne çizilmesin.
    }

    /// <summary>
    /// Değer karta sığmıyorsa (ör. dar ekranda uzun tutar) yazı küçültülür; böylece iki satıra bölünmez.
    /// </summary>
    private void DegeriSigdir()
    {
        if (_lblDeger.Width <= 0 || string.IsNullOrEmpty(_lblDeger.Text))
            return;
        float boyut = 22f;
        using var ekran = Graphics.FromHwnd(IntPtr.Zero);
        using var olcer = new GraphicsCache(ekran);
        while (boyut > 12f)
        {
            using var yazi = new Font("Segoe UI Semibold", boyut);
            if (olcer.CalcTextSize(_lblDeger.Text, yazi).Width <= _lblDeger.Width)
                break;
            boyut -= 1f;
        }
        if (Math.Abs(_lblDeger.Appearance.Font.Size - boyut) > 0.1f)
            _lblDeger.Appearance.Font = new Font("Segoe UI Semibold", boyut);
    }

    [Category("Kart"), DefaultValue("")]
    public string Baslik
    {
        get => _lblBaslik.Text;
        set => _lblBaslik.Text = value;
    }

    [Category("Kart"), DefaultValue("")]
    public string Deger
    {
        get => _lblDeger.Text;
        set
        {
            _lblDeger.Text = value;
            DegeriSigdir();
        }
    }

    [Category("Kart"), DefaultValue("")]
    public string Aciklama
    {
        get => _aciklama;
        set
        {
            _aciklama = value ?? string.Empty;
            AciklamayiYaz();
        }
    }

    /// <summary>Açıklamanın başında kartın renginde bir nokta (DevExpress etiketinin HTML biçimlendirmesiyle).</summary>
    private void AciklamayiYaz() =>
        _lblAciklama.Text = string.IsNullOrEmpty(_aciklama) ? string.Empty
            : $"<color={_vurguRengi.R},{_vurguRengi.G},{_vurguRengi.B}>●</color> {_aciklama.Replace("<", "‹")}";

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color VurguRengi
    {
        get => _vurguRengi;
        set
        {
            _vurguRengi = value;
            AciklamayiYaz();
            Invalidate();
        }
    }
}
