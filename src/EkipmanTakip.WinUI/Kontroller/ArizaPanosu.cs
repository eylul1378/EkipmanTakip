using System.ComponentModel;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Tile;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Arıza panosu (kanban): her durum bir sütun, her arıza bir karttır. Kart başka sütuna sürüklenince arızanın
/// durumunun değiştirilmesi istenir. DevExpress TileView'ın Kanban düzeni ve HTML/CSS kart şablonu kullanılır.
/// </summary>
[ToolboxItem(false)]
public class ArizaPanosu : GridControl
{
    /// <summary>Panodaki sütunlar (soldan sağa).</summary>
    private static readonly (ArizaDurumu Durum, string Ad)[] Sutunlar =
    {
        (ArizaDurumu.Acik, "Açık"),
        (ArizaDurumu.MudahaleEdiliyor, "Müdahale ediliyor"),
        (ArizaDurumu.ParcaBekleniyor, "Parça bekleniyor"),
        (ArizaDurumu.Cozuldu, "Son 7 günde çözülen"),
    };

    /// <summary>Kartta gösterilen bilgiler.</summary>
    public sealed class Kart
    {
        public required ArizaKaydi Ariza { get; init; }
        public int Durum => (int)Ariza.Durum;
        public string Kod => Ariza.Ekipman.Kod;
        public string Ekipman => Ariza.Ekipman.Ad;
        public string Baslik => Ariza.Baslik;
        public string Oncelik => Ariza.Oncelik.GorunenAd();
        public string Teknisyen => Ariza.AtananTeknisyen is { } t ? KenarMenu.BasHarfler(t.Ad, t.Soyad) : "Atanmadı";
        public string TeknisyenAdi => Ariza.AtananTeknisyen?.AdSoyad ?? "Teknisyen atanmadı";
        public string Sure { get; init; } = string.Empty;
    }

    private readonly TileView _gorunum;

    /// <summary>Seçili kart değişince tetiklenir.</summary>
    public event EventHandler? SecimDegisti;

    /// <summary>Karta çift tıklanınca tetiklenir.</summary>
    public event EventHandler? KartAcildi;

    /// <summary>Kart başka bir sütuna bırakılınca, arıza ve istenen yeni durumla tetiklenir.</summary>
    public event Action<ArizaKaydi, ArizaDurumu>? DurumIstendi;

    /// <param name="suruklenebilir">Kartlar sürüklenebilsin mi (arızaya müdahale yetkisi olanlar).</param>
    public ArizaPanosu(bool suruklenebilir)
    {
        var r = Renkler.Simdiki;
        Name = "arizaPanosu";
        _gorunum = new TileView(this);
        MainView = _gorunum;
        ViewCollection.Add(_gorunum);

        // Sütunlar veri bağlanmadan önce tanımlanmalı; kartlar "Durum" alanına göre gruplanır.
        foreach (var alan in new[] { nameof(Kart.Kod), nameof(Kart.Ekipman), nameof(Kart.Baslik), nameof(Kart.Oncelik), nameof(Kart.Teknisyen),
                                     nameof(Kart.TeknisyenAdi), nameof(Kart.Sure), nameof(Kart.Durum) })
            _gorunum.Columns.AddVisible(alan);
        var durum = _gorunum.Columns[nameof(Kart.Durum)];
        var o = _gorunum.OptionsTiles;
        o.LayoutMode = TileViewLayoutMode.Kanban;
        o.VerticalContentAlignment = VertAlignment.Top;
        o.HorizontalContentAlignment = HorzAlignment.Near;
        o.IndentBetweenGroups = TemaYoneticisi.Px(12);
        o.IndentBetweenItems = TemaYoneticisi.Px(9);
        o.Padding = new Padding(TemaYoneticisi.Px(16));
        o.GroupTextPadding = new Padding(TemaYoneticisi.Px(12), TemaYoneticisi.Px(8), TemaYoneticisi.Px(12), TemaYoneticisi.Px(8));
        o.HighlightFocusedTileStyle = HighlightFocusedTileStyle.None;
        o.ItemPadding = new Padding(0);
        o.ItemBorderVisibility = DevExpress.XtraEditors.TileItemBorderVisibility.Never;
        _gorunum.ColumnSet.GroupColumn = durum;
        _gorunum.SortInfo.Add(new GridColumnSortInfo(durum, ColumnSortOrder.Ascending));
        foreach (var (deger, ad) in Sutunlar)
            _gorunum.OptionsKanban.Groups.Add(new KanbanGroup { Caption = ad, GroupValue = (int)deger });
        _gorunum.OptionsKanban.ShowGroupBackground = DefaultBoolean.True;
        _gorunum.OptionsDragDrop.AllowDrag = suruklenebilir;
        _gorunum.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _gorunum.Appearance.EmptySpace.BackColor = r.Kart;
        _gorunum.Appearance.Group.BackColor = r.Zemin;
        foreach (var yazi in new[] { _gorunum.Appearance.Group, _gorunum.Appearance.GroupText })
        {
            yazi.Font = new Font(Renkler.KalinYaziTipi, TemaYoneticisi.Yazi(10.5f));
            yazi.ForeColor = r.Yazi;
            yazi.Options.UseFont = yazi.Options.UseForeColor = true;
        }

        _gorunum.TileHtmlTemplate.Template = """
            <div class='dis'><div class='kart'><div class='serit' id='serit'></div><div class='kic'>
            <div class='s'><div class='kod'>${Kod}</div><div class='bos'></div><div class='r' id='oncelik'>${Oncelik}</div></div>
            <div class='b'>${Baslik}</div>
            <div class='s'><div class='yazi'><div class='sn'>${Ekipman}</div><div class='sn'>${Sure}</div></div><div class='bos'></div><div class='av' id='teknisyen' title='${TeknisyenAdi}'>${Teknisyen}</div></div>
            </div></div></div>
            """;
        _gorunum.TileHtmlTemplate.Styles = Renkler.Uygula("""
            .dis{width:100%;height:100%;display:flex;font-family:'~YaziTipi';font-size:13px;color:~Yazi;}
            .kart{display:flex;flex-direction:column;flex-grow:1;background-color:~Kart;border:1px solid ~Kenar;border-radius:14px;}
            .serit{height:5px;margin:0px 14px;border-radius:0px 0px 4px 4px;}
            .kic{display:flex;flex-direction:column;justify-content:space-between;height:93px;padding:9px 14px 12px 14px;}
            .kart:hover{border:1px solid ~Vurgu;}
            .kart:select{border:1px solid ~Vurgu;}
            .s{display:flex;align-items:center;}
            .bos{flex-grow:1;}
            .kod{font-family:'~KalinTip';color:~VurguKoyu;}
            .b{font-family:'~KalinTip';}
            .sn{color:~Soluk;font-size:12px;}
            .r{padding:2px 9px;border-radius:10px;font-family:'~KalinTip';font-size:11px;}
            .av{display:flex;align-items:center;justify-content:center;height:26px;padding:0px 9px;border-radius:13px;font-family:'~KalinTip';font-size:11px;}
            """);
        _gorunum.ItemCustomize += KartiRenklendir;
        _gorunum.FocusedRowObjectChanged += (_, _) => SecimDegisti?.Invoke(this, EventArgs.Empty);
        _gorunum.ItemDoubleClick += (_, _) => KartAcildi?.Invoke(this, EventArgs.Empty);
        _gorunum.BeforeItemDrop += KartBirakildi;
        SizeChanged += (_, _) => KartBoyunuAyarla();
    }

    public ArizaKaydi? Secili => (_gorunum.GetFocusedRow() as Kart)?.Ariza;

    public void Doldur(IEnumerable<ArizaKaydi> arizalar)
    {
        var kartlar = arizalar.Select(a => new Kart { Ariza = a, Sure = SureYazisi(a) }).ToList();
        foreach (KanbanGroup grup in _gorunum.OptionsKanban.Groups)
        {
            int deger = (int)grup.GroupValue;
            grup.Caption = $"{Sutunlar.First(s => (int)s.Durum == deger).Ad}   {kartlar.Count(k => k.Durum == deger)}";
        }
        DataSource = kartlar;
    }

    /// <summary>Kaydı seçer; panoda yoksa false döner.</summary>
    public bool Sec(int arizaId)
    {
        for (int i = 0; i < _gorunum.DataRowCount; i++)
        {
            if (_gorunum.GetRow(i) is Kart k && k.Ariza.Id == arizaId)
            {
                _gorunum.FocusedRowHandle = i;
                return true;
            }
        }
        return false;
    }

    private static string SureYazisi(ArizaKaydi a)
    {
        if (a.CozumTarihi is { } cozum)
            return $"{cozum:dd.MM.yyyy} tarihinde çözüldü";
        var sure = DateTime.Now - a.ArizaTarihi;
        return sure.TotalDays >= 1 ? $"{(int)sure.TotalDays} gündür açık" : $"{Math.Max(1, (int)sure.TotalHours)} saattir açık";
    }

    /// <summary>Dört sütun panonun genişliğini eşit paylaşır.</summary>
    private void KartBoyunuAyarla()
    {
        var o = _gorunum.OptionsTiles;
        int bosluk = o.Padding.Horizontal + (Sutunlar.Length - 1) * o.IndentBetweenGroups + Sutunlar.Length * TemaYoneticisi.Px(18);
        int genislik = Math.Max(TemaYoneticisi.Px(190), (Width - bosluk) / Sutunlar.Length);
        o.ItemSize = new Size(genislik, TemaYoneticisi.Px(124));
    }

    /// <summary>Üstteki şerit durumun, öncelik ve teknisyen rozetleri kendi değerlerinin rengini alır.</summary>
    private void KartiRenklendir(object sender, TileViewItemCustomizeEventArgs e)
    {
        if (_gorunum.GetRow(e.RowHandle) is not Kart k)
            return;
        var r = Renkler.Simdiki;
        var (yazi, zemin) = k.Ariza.Oncelik switch
        {
            OncelikSeviyesi.Acil => (r.KirmiziYazi, r.KirmiziZemin),
            OncelikSeviyesi.Yuksek => (r.TuruncuYazi, r.TuruncuZemin),
            OncelikSeviyesi.Normal => (r.MaviYazi, r.MaviZemin),
            _ => (r.Soluk, r.Ayrac),
        };
        Boya(e, "oncelik", yazi, zemin);
        Boya(e, "serit", yazi, k.Ariza.Durum switch
        {
            ArizaDurumu.Acik => r.Kirmizi,
            ArizaDurumu.MudahaleEdiliyor => r.Mavi,
            ArizaDurumu.ParcaBekleniyor => r.Turuncu,
            _ => r.Yesil,
        });
        bool atandi = k.Ariza.AtananTeknisyen != null;
        Boya(e, "teknisyen", atandi ? r.VurguKoyu : r.KirmiziYazi, atandi ? r.VurguZemin : r.KirmiziZemin);
    }

    private static void Boya(TileViewItemCustomizeEventArgs e, string kimlik, Color yazi, Color zemin)
    {
        if (e.HtmlElement?.FindElementById(kimlik) is not { } oge)
            return;
        oge.Style.SetForeColor(yazi);
        oge.Style.SetBackgroundColor(zemin);
    }

    /// <summary>
    /// Kart hemen taşınmaz: önce gerekiyorsa bilgi sorulur (teknisyen, çözüm) ve veritabanı güncellenir,
    /// ardından pano yeniden doldurulur. İşlemden vazgeçilirse kart eski yerinde kalır.
    /// </summary>
    private void KartBirakildi(object sender, BeforeItemDropEventArgs e)
    {
        e.Handled = true;
        if (_gorunum.GetRow(e.RowHandle) is Kart k && e.NewGroupColumnValue is int yeni && yeni != k.Durum && !k.Ariza.KapaliMi)
            BeginInvoke(() => DurumIstendi?.Invoke(k.Ariza, (ArizaDurumu)yeni));
    }
}
