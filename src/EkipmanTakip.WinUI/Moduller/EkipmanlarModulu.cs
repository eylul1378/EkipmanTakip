using System.Collections;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Formlar;
using EkipmanTakip.WinUI.Kontroller;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Ekipman listesi. Üstte durum, kategori ve lokasyon filtreleri, sağda seçili ekipmanın detay kartı vardır.
/// Operatör ve teknisyen listeyi görür; ekleme / düzenleme / silme sadece yöneticidedir.
/// </summary>
public class EkipmanlarModulu : ListeModulu
{
    private const string RiskSutunu = "Risk";

    private readonly EkipmanServisi _servis = new();
    private readonly KategoriServisi _kategoriServisi = new();
    private readonly LokasyonServisi _lokasyonServisi = new();
    private readonly RiskServisi _riskServisi = new();
    private readonly ArizaServisi _arizaServisi = new();
    private readonly BakimPlaniServisi _planServisi = new();

    private readonly LookUpEdit cmbKategori = new() { Name = "cmbKategoriFiltre" };
    private readonly LookUpEdit cmbLokasyon = new() { Name = "cmbLokasyonFiltre" };
    private readonly FiltreCipleri durumCipleri = new() { Name = "durumCipleri", Dock = DockStyle.Top };
    private readonly EkipmanDetayPaneli detay = new() { Name = "ekipmanDetayi" };

    private Dictionary<int, RiskDegerlendirmesi> _riskler = new();
    private int _lokasyonSayisi;
    private int? _gosterilenId; // detay kartında bilgileri gösterilen (veya yüklenmekte olan) ekipman

    /// <summary>Durum çipleri: ilki bütün ekipmanlar, diğerleri tek bir durum.</summary>
    private static readonly EkipmanDurumu?[] Durumlar =
        new EkipmanDurumu?[] { null }.Concat(Enum.GetValues<EkipmanDurumu>().Cast<EkipmanDurumu?>()).ToArray();

    public EkipmanlarModulu()
    {
        btnEkle.Ad = "Yeni ekipman";

        cmbKategori.Properties.DisplayMember = nameof(Kategori.Ad);
        cmbKategori.Properties.ValueMember = nameof(Kategori.Id);
        cmbKategori.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kategori.Ad), "Kategori"));
        cmbLokasyon.Properties.DisplayMember = nameof(Lokasyon.TamAd);
        cmbLokasyon.Properties.ValueMember = nameof(Lokasyon.Id);
        cmbLokasyon.Properties.Columns.Add(new LookUpColumnInfo(nameof(Lokasyon.TamAd), "Lokasyon"));
        foreach (var liste in new[] { cmbKategori, cmbLokasyon })
        {
            liste.Properties.ShowHeader = false;
            liste.Properties.ShowFooter = false;
        }
        FiltreEkle(cmbKategori, "Tüm kategoriler", 170);
        FiltreEkle(cmbLokasyon, "Tüm lokasyonlar", 230);

        durumCipleri.SecimDegisti += async (_, _) => await FiltreyiUygulaAsync();
        Controls.Add(durumCipleri);
        Controls.SetChildIndex(durumCipleri, Controls.IndexOf(filtrePaneli) + 1); // sayfa başlığının altında

        // Sağdaki detay kartı tablonun yanında, filtrelerin altında durur.
        var sagAlan = new PanelControl
        {
            Name = "detayAlani",
            Dock = DockStyle.Right,
            Width = TemaYoneticisi.Px(348),
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(TemaYoneticisi.Px(14), 0, 0, 0),
        };
        sagAlan.Appearance.BackColor = Renkler.Simdiki.Zemin;
        sagAlan.Appearance.Options.UseBackColor = true;
        sagAlan.Controls.Add(detay);
        Controls.Add(sagAlan);
        Controls.SetChildIndex(sagAlan, 1);

        detay.Bosalt();
        detay.Tiklandi += DetayTiklandi;
        gridView.CustomDrawCell += IkiSatirliHucreCiz;
        gridView.CustomDrawCell += RiskCubuguCiz;
    }

    public override string Baslik => "Ekipmanlar";

    protected override Yetki DuzenlemeYetkisi => Yetki.EkipmanYonetimi;

    public override async Task YukleAsync()
    {
        cmbKategori.Properties.DataSource = await _kategoriServisi.TumunuGetirAsync();
        cmbLokasyon.Properties.DataSource = await _lokasyonServisi.TumunuGetirAsync();
        detay.Duzenlenebilir = Oturum.YetkiliMi(DuzenlemeYetkisi);
        await base.YukleAsync();
    }

    public override async Task HedefeGitAsync(EkranHedefi hedef)
    {
        if (hedef.LokasyonId is { } lokasyon)
            cmbLokasyon.EditValue = lokasyon;
        await base.HedefeGitAsync(hedef);
    }

    /// <summary>Kategori ve lokasyona göre ekipmanlar gelir; durum çiplerindeki sayılar bu listeden hesaplanır.</summary>
    protected override async Task<IList> VerileriGetirAsync()
    {
        _riskler = (await _riskServisi.SonDegerlendirmelerAsync())
            .GroupBy(r => r.EkipmanId).ToDictionary(g => g.Key, g => g.First());
        var liste = await _servis.DetayliListeleAsync(cmbKategori.EditValue as int?, cmbLokasyon.EditValue as int?);
        if (IsDisposed)
            return liste;

        durumCipleri.Doldur(Durumlar
            .Select(d => (d?.GorunenAd() ?? "Tümü", liste.Count(e => d == null || e.Durum == d), d == null ? null : ModernGorunum.EnumRengi(d)))
            .ToList());
        _gosterilenId = null; // kayıt düzenlenmiş olabilir, detay kartı da yenilenir
        var secilen = Durumlar[durumCipleri.Secili];
        var sonuc = secilen == null ? liste : liste.Where(e => e.Durum == secilen).ToList();
        _lokasyonSayisi = sonuc.Select(e => e.LokasyonId).Distinct().Count();
        return sonuc;
    }

    protected override string OzetYazisi(IList liste) => $"{liste.Count} kayıt, {_lokasyonSayisi} lokasyon";

    protected override void SutunlariOlustur()
    {
        // Tablo ekran genişliğine sığdırılırken önemli sütunlar bu genişliğin altına inmez.
        SutunEkle(nameof(Ekipman.Kod), "Ekipman").MinWidth = 235; // simge, kod ve altında ekipmanın adı
        SutunEkle("Kategori.Ad", "Kategori").MinWidth = 150; // altında marka ve model
        SutunEkle("Lokasyon.Ad", "Lokasyon").MinWidth = 120;
        SutunEkle(nameof(Ekipman.Durum), "Durum").MinWidth = 110;
        var riskSutunu = HesaplananSutunEkle(RiskSutunu, "Risk", UnboundColumnType.Integer);
        riskSutunu.MinWidth = 150;
        riskSutunu.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near; // çubuk soldan başlar

        // Ekranda kodun altında yazan ad, dosyada kodun yanında ayrı bir sütundur.
        SadeceDosyada(SutunEkle(nameof(Ekipman.Ad), "Ekipman Adı"), sira: 1);
        // Diğer bilgiler sağdaki detay kartındadır; Excel ve PDF dosyasında ise hepsi yer alır.
        SadeceDosyada(SutunEkle(nameof(Ekipman.Marka), "Marka"));
        SadeceDosyada(SutunEkle(nameof(Ekipman.Model), "Model"));
        SadeceDosyada(SutunEkle(nameof(Ekipman.Kritiklik), "Kritiklik"));
        SadeceDosyada(TarihSutunuEkle(nameof(Ekipman.AlimTarihi), "Alım Tarihi"));
        SadeceDosyada(SayiSutunuEkle(nameof(Ekipman.Yas), "Yaş (yıl)", "0.0"));
        SadeceDosyada(SutunEkle(nameof(Ekipman.GarantideMi), "Garantide"));
        SadeceDosyada(SayiSutunuEkle(nameof(Ekipman.AlimBedeli), "Alım Bedeli", "c0"));

        gridView.RowHeight = TemaYoneticisi.Px(54);
    }

    protected override object? HesaplananDeger(object satir, string alan)
        => satir is Ekipman e && alan == RiskSutunu && _riskler.TryGetValue(e.Id, out var risk) ? risk.RiskPuani : null;

    protected override string? IkinciSatir(object satir, string alan) => satir is not Ekipman ekipman ? null : alan switch
    {
        nameof(Ekipman.Kod) => ekipman.Ad,
        "Kategori.Ad" => $"{ekipman.Marka} {ekipman.Model}".Trim(),
        _ => null,
    };

    private readonly Font _kalinYazi = new(Renkler.KalinYaziTipi, WindowsFormsSettings.DefaultFont.Size);

    /// <summary>Ekipman hücresinde risk renginde altıgen, kod ve ad; kategori hücresinde kategori ile marka-model yazar.</summary>
    private void IkiSatirliHucreCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is not Ekipman ekipman)
            return;
        if (e.Column?.FieldName == nameof(Ekipman.Kod))
        {
            var seviye = _riskler.GetValueOrDefault(ekipman.Id)?.RiskSeviyesi;
            var renk = RiskRenkleri.EkranRengi(seviye);
            ModernGorunum.IkiSatirCiz(e, ekipman.Kod, IkinciSatir(ekipman, e.Column.FieldName)!, _kalinYazi, MiniGrafik.TabloAltigeni(renk), ModernGorunum.Karistir(Renkler.Simdiki.Kart, renk, 0.16f));
        }
        else if (e.Column?.FieldName == "Kategori.Ad")
        {
            ModernGorunum.IkiSatirCiz(e, ekipman.Kategori.Ad, IkinciSatir(ekipman, e.Column.FieldName)!, e.Appearance.GetFont());
        }
    }

    /// <summary>Risk hücresinde puanın yanında, risk seviyesinin renginde bir çubuk çizilir.</summary>
    private void RiskCubuguCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column?.FieldName != RiskSutunu || gridView.GetRow(e.RowHandle) is not Ekipman ekipman ||
            !_riskler.TryGetValue(ekipman.Id, out var risk))
            return;

        ModernGorunum.CubukCiz(e, (double)risk.RiskPuani / EkipmanDetayPaneli.EnYuksekPuan, RiskRenkleri.EkranRengi(risk.RiskSeviyesi), risk.RiskPuani.ToString());
    }

    /// <summary>Hizmet dışı ekipman soluk görünür (durumu ayrıca "Durum" sütununda renkli rozetle gösterilir).</summary>
    protected override void SatirStili(object satir, RowStyleEventArgs e)
    {
        if (satir is Ekipman { Durum: EkipmanDurumu.HizmetDisi })
            e.Appearance.ForeColor = Renkler.Simdiki.Silik;
    }

    // ---- Detay kartı ----

    /// <summary>Seçili ekipmanın arızaları ve bakım planı getirilip sağdaki kartta gösterilir.</summary>
    protected override async void SecimDegisti()
    {
        if (SeciliKayit is not Ekipman e)
        {
            _gosterilenId = null;
            detay.Bosalt();
            return;
        }
        if (_gosterilenId == e.Id)
            return;
        _gosterilenId = e.Id;
        try
        {
            var arizalar = await _arizaServisi.DetayliListeleAsync(ekipmanId: e.Id);
            var planlar = await _planServisi.DetayliListeleAsync(ekipmanId: e.Id);
            // Bilgiler gelene kadar başka satıra geçildiyse eski ekipman gösterilmez.
            if (!IsDisposed && _gosterilenId == e.Id)
                detay.Goster(e, _riskler.GetValueOrDefault(e.Id), arizalar, planlar.FirstOrDefault());
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                HataYoneticisi.Goster(ex, FindForm());
        }
    }

    private async void DetayTiklandi(object? sender, string kimlik)
    {
        if (SeciliKayit is not Ekipman e)
            return;
        if (kimlik == "duzenle")
            await FormAcAsync(e);
        else if (kimlik == "bildir")
            EkranAc(Ekranlar.Arizalar, new EkranHedefi(YeniKayit: true, EkipmanId: e.Id));
        else if (int.TryParse(kimlik.Replace("ariza", ""), out int arizaId))
            EkranAc(Ekranlar.Arizalar, new EkranHedefi(KayitId: arizaId));
    }

    protected override async Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili)
    {
        if (secili == null)
            return new EkipmanFormu(null);

        var kayit = await _servis.GetirAsync(secili.Id) ?? throw new DogrulamaHatasi("Kayıt bulunamadı.");
        return new EkipmanFormu(kayit);
    }

    protected override Task SilAsync(BaseEntity secili) => _servis.SilAsync(secili.Id);
}
