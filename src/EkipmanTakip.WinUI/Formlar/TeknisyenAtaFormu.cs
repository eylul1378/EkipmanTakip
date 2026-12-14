using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>Açık bir arızaya teknisyen atama penceresi. Atanınca arıza "Müdahale Ediliyor" olur.</summary>
public class TeknisyenAtaFormu : KayitFormu
{
    private readonly ArizaServisi _servis = new();
    private readonly KullaniciServisi _kullaniciServisi = new();
    private readonly ArizaKaydi _ariza;

    private readonly TextEdit txtAriza = new() { Name = "txtAriza" };
    private readonly LookUpEdit cmbTeknisyen = new() { Name = "cmbTeknisyen" };

    public TeknisyenAtaFormu(ArizaKaydi ariza)
    {
        _ariza = ariza;
        Text = $"Teknisyen Ata - #{ariza.Id}";
        ClientSize = new Size(520, ClientSize.Height);

        txtAriza.Properties.ReadOnly = true;
        txtAriza.TabStop = false; // bilgi alanı: imleç buraya gelmesin
        cmbTeknisyen.Properties.DisplayMember = nameof(Kullanici.AdSoyad);
        cmbTeknisyen.Properties.ValueMember = nameof(Kullanici.Id);
        cmbTeknisyen.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kullanici.AdSoyad), "Ad Soyad"));
        cmbTeknisyen.Properties.ShowHeader = false;
        cmbTeknisyen.Properties.ShowFooter = false;
        cmbTeknisyen.Properties.NullText = "Seçiniz";

        AlanEkle("Arıza", txtAriza);
        AlanEkle("Teknisyen *", cmbTeknisyen);
    }

    protected override async Task HazirlaAsync()
    {
        txtAriza.Text = $"#{_ariza.Id} {_ariza.Baslik} ({_ariza.Ekipman?.Kod})";
        cmbTeknisyen.Properties.DataSource = await _kullaniciServisi.TeknisyenleriGetirAsync();
        cmbTeknisyen.EditValue = _ariza.AtananTeknisyenId;
    }

    protected override async Task KaydetAsync()
    {
        if (cmbTeknisyen.EditValue is not int teknisyenId)
            throw new DogrulamaHatasi("Teknisyen seçilmelidir.");

        await _servis.TeknisyenAtaAsync(_ariza.Id, teknisyenId);
        KaydedilenId = _ariza.Id;
    }
}
