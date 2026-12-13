using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>Henüz geliştirilmemiş ekranlar için geçici modül.</summary>
public class YapimAsamasindaModulu : ModulKontrolu
{
    private readonly string _baslik;

    public YapimAsamasindaModulu(string baslik)
    {
        _baslik = baslik;
        var etiket = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Text = $"{baslik}\n\nBu ekran yapım aşamasında.",
        };
        etiket.Appearance.Font = new Font("Segoe UI", 14f);
        etiket.Appearance.ForeColor = Color.Gray;
        etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        Controls.Add(etiket);
    }

    public override string Baslik => _baslik;
}
