using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// İçine grafik, tablo gibi kontroller konan yuvarlak köşeli kart. Üstte kalın başlık ve istenirse sağında kısa
/// bir açıklama, altında içerik bulunur. Başlık verilmezse içerik kartın tamamını kaplar.
/// </summary>
[ToolboxItem(true)]
public class KartPanel : XtraUserControl
{
    // Kartın çerçevesi ve başlığı; içerik bunun üstünde durur.
    private readonly HtmlKart _arka = new() { Dock = DockStyle.None, AutoScroll = false, TabStop = false };
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;

    public KartPanel()
    {
        Appearance.BackColor = Renkler.Simdiki.Zemin;
        Appearance.Options.UseBackColor = true;
        Controls.Add(_arka);
        Ciz();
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
            Ciz();
        }
    }

    /// <summary>Başlığın sağındaki soluk yazı (ör. "Son 12 ay").</summary>
    [DefaultValue("")]
    public string Aciklama
    {
        get => _aciklama;
        set
        {
            _aciklama = value ?? string.Empty;
            Ciz();
        }
    }

    private void Ciz()
    {
        int kenar = TemaYoneticisi.Px(14), cizgi = TemaYoneticisi.Px(2);
        Padding = _baslik.Length == 0
            ? new Padding(cizgi, TemaYoneticisi.Px(12), cizgi, kenar) // köşe yuvarlağı içeriğin altında kalmasın
            : new Padding(kenar, TemaYoneticisi.Px(46), kenar, kenar);
        _arka.KartYaz(HtmlKart.BaslikSatiri(_baslik, $"<div class='sn'>{HtmlKutu.Metin(_aciklama)}</div>"));
    }

    /// <summary>İçerik eklenince grafik ve tabloların kendi çerçevesi/zemini karta uydurulur.</summary>
    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        _arka.SendToBack();
        IcerigiUyarla(e.Control);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        _arka.Bounds = new Rectangle(Point.Empty, Size);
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
                ModernGorunum.Grafik(grafik);
                break;
            case GridControl tablo:
                foreach (var gorunum in tablo.ViewCollection.OfType<GridView>())
                    gorunum.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                break;
        }
    }
}
