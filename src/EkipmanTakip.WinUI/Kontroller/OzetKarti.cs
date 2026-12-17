using System.ComponentModel;
using DevExpress.XtraEditors;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Gösterge panelindeki sayı kartı (başlık + büyük değer + açıklama + renkli şerit).
/// Özellikler değiştiğinde etiketler otomatik güncellenir (kapsülleme).
/// </summary>
[ToolboxItem(true)]
public class OzetKarti : XtraUserControl
{
    private readonly PanelControl _serit = new() { Dock = DockStyle.Left, Width = 6, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
    private readonly LabelControl _lblBaslik = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top };
    private readonly LabelControl _lblDeger = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top };
    private readonly LabelControl _lblAciklama = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top };
    private Color _vurguRengi = Color.SteelBlue;

    public OzetKarti()
    {
        Padding = new Padding(0);
        var icerik = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, Padding = new Padding(14, 8, 8, 4) };
        _lblBaslik.Appearance.Font = new Font("Segoe UI", 10f);
        _lblBaslik.Appearance.ForeColor = Color.Gray;
        _lblDeger.Appearance.Font = new Font("Segoe UI Semibold", 22f);
        _lblAciklama.Appearance.Font = new Font("Segoe UI", 8.5f);
        _lblAciklama.Appearance.ForeColor = Color.Gray;

        icerik.Controls.Add(_lblAciklama);
        icerik.Controls.Add(_lblDeger);
        icerik.Controls.Add(_lblBaslik);
        Controls.Add(icerik);
        Controls.Add(_serit);
        BorderStyle = BorderStyle.FixedSingle;
        VurguRengi = _vurguRengi;
        _lblDeger.SizeChanged += (_, _) => DegeriSigdir();
    }

    /// <summary>
    /// Değer karta sığmıyorsa (ör. dar ekranda uzun tutar) yazı küçültülür; böylece iki satıra bölünmez.
    /// </summary>
    private void DegeriSigdir()
    {
        if (_lblDeger.Width <= 0 || string.IsNullOrEmpty(_lblDeger.Text))
            return;
        float boyut = 22f;
        while (boyut > 12f)
        {
            using var yazi = new Font("Segoe UI Semibold", boyut);
            if (TextRenderer.MeasureText(_lblDeger.Text, yazi).Width <= _lblDeger.Width)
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
        get => _lblAciklama.Text;
        set => _lblAciklama.Text = value;
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color VurguRengi
    {
        get => _vurguRengi;
        set
        {
            _vurguRengi = value;
            _serit.Appearance.BackColor = value;
            _serit.Appearance.Options.UseBackColor = true;
            _lblDeger.Appearance.ForeColor = value;
        }
    }
}
