using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Arızayı "Çözüldü" olarak kapatma penceresi: yapılan çözüm, kapanış zamanı, duruş süresi ve maliyet sorulur.
/// Ekipmanın başka açık arızası kalmadıysa sistem ekipmanı tekrar "Çalışıyor" yapar.
/// </summary>
public class ArizaCozumFormu : KayitFormu
{
    private readonly ArizaServisi _servis = new();
    private readonly ArizaKaydi _ariza;

    private readonly TextEdit txtAriza = new() { Name = "txtAriza" };
    private readonly MemoEdit memoCozum = new() { Name = "memoCozum" };
    private readonly DateEdit dtCozum = new() { Name = "dtCozum" };
    private readonly SpinEdit spnDurus = new() { Name = "spnDurus" };
    private readonly SpinEdit spnMaliyet = new() { Name = "spnMaliyet" };

    public ArizaCozumFormu(ArizaKaydi ariza)
    {
        _ariza = ariza;
        Text = $"Arızayı Kapat - #{ariza.Id}";
        ClientSize = new Size(560, ClientSize.Height);

        txtAriza.Properties.ReadOnly = true;
        txtAriza.TabStop = false; // bilgi alanı: imleç buraya gelmesin
        memoCozum.Properties.MaxLength = 2000;
        memoCozum.Properties.NullValuePrompt = "Ör. Hidrolik hortum değiştirildi, sızdırmazlık testi yapıldı.";
        TarihSaatAyarla(dtCozum);
        dtCozum.Properties.MinValue = ariza.ArizaTarihi;
        dtCozum.Properties.MaxValue = DateTime.Now.AddMinutes(5);

        spnDurus.Properties.MinValue = 0;
        spnDurus.Properties.MaxValue = 10_000;
        spnDurus.Properties.Increment = 0.5m;
        spnDurus.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnDurus.Properties.DisplayFormat.FormatString = "0.# 'saat'";

        spnMaliyet.Properties.MinValue = 0;
        spnMaliyet.Properties.MaxValue = 100_000_000;
        spnMaliyet.Properties.Increment = 100;
        spnMaliyet.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnMaliyet.Properties.DisplayFormat.FormatString = "n2";

        AlanEkle("Arıza", txtAriza);
        AlanEkle("Yapılan çözüm *", memoCozum, 90);
        AlanEkle("Kapanış zamanı *", dtCozum);
        AlanEkle("Duruş süresi (saat)", spnDurus);
        AlanEkle("Maliyet (₺)", spnMaliyet);

        // Kapanış zamanı değişince duruş süresi önerisi de güncellenir.
        dtCozum.EditValueChanged += (_, _) => DurusOner();
    }

    protected override Task HazirlaAsync()
    {
        txtAriza.Text = $"#{_ariza.Id} {_ariza.Baslik} ({_ariza.Ekipman?.Kod})";
        dtCozum.DateTime = DateTime.Now;
        DurusOner();
        return Task.CompletedTask;
    }

    /// <summary>Varsayılan duruş süresi: arızanın bildirildiği andan kapanışa kadar geçen süre (yarım saate yuvarlanır).</summary>
    private void DurusOner()
    {
        double saat = Math.Max(0, (dtCozum.DateTime - _ariza.ArizaTarihi).TotalHours);
        spnDurus.Value = (decimal)(Math.Round(saat * 2) / 2);
    }

    protected override async Task KaydetAsync()
    {
        await _servis.CozAsync(_ariza.Id, memoCozum.Text, (double)spnDurus.Value, spnMaliyet.Value, dtCozum.DateTime);
        KaydedilenId = _ariza.Id;
    }
}
