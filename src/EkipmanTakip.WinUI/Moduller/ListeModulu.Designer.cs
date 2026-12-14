namespace EkipmanTakip.WinUI.Moduller
{
    partial class ListeModulu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btnEkle = new DevExpress.XtraBars.BarButtonItem();
            this.btnDuzenle = new DevExpress.XtraBars.BarButtonItem();
            this.btnSil = new DevExpress.XtraBars.BarButtonItem();
            this.btnYenile = new DevExpress.XtraBars.BarButtonItem();
            this.btnExcel = new DevExpress.XtraBars.BarButtonItem();
            this.btnPdf = new DevExpress.XtraBars.BarButtonItem();
            this.sayfaIslemler = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.grpKayit = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.grpGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.grpDisaAktar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.filtrePaneli = new DevExpress.Utils.Layout.StackPanel();
            this.aramaKutusu = new DevExpress.XtraEditors.SearchControl();
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.lblKayitSayisi = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.filtrePaneli)).BeginInit();
            this.filtrePaneli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.aramaKutusu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            this.SuspendLayout();
            //
            // ribbon
            //
            this.ribbon.AllowMinimizeRibbon = false;
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.btnEkle,
            this.btnDuzenle,
            this.btnSil,
            this.btnYenile,
            this.btnExcel,
            this.btnPdf});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 7;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.sayfaIslemler});
            this.ribbon.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
            this.ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Hide;
            this.ribbon.ShowQatLocationSelector = false;
            this.ribbon.ShowToolbarCustomizeItem = false;
            this.ribbon.Size = new System.Drawing.Size(1000, 126);
            this.ribbon.Toolbar.ShowCustomizeItem = false;
            this.ribbon.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            //
            // btnEkle
            //
            this.btnEkle.Caption = "Yeni Kayıt";
            this.btnEkle.Id = 1;
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnEkle.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnEkle_ItemClick);
            //
            // btnDuzenle
            //
            this.btnDuzenle.Caption = "Düzenle";
            this.btnDuzenle.Id = 2;
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnDuzenle.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnDuzenle_ItemClick);
            //
            // btnSil
            //
            this.btnSil.Caption = "Sil";
            this.btnSil.Id = 3;
            this.btnSil.Name = "btnSil";
            this.btnSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnSil.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnSil_ItemClick);
            //
            // btnYenile
            //
            this.btnYenile.Caption = "Yenile";
            this.btnYenile.Id = 4;
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnYenile.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnYenile_ItemClick);
            //
            // btnExcel
            //
            this.btnExcel.Caption = "Excel'e Aktar";
            this.btnExcel.Id = 5;
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnExcel.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnExcel_ItemClick);
            //
            // btnPdf
            //
            this.btnPdf.Caption = "PDF'e Aktar";
            this.btnPdf.Id = 6;
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnPdf.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnPdf_ItemClick);
            //
            // sayfaIslemler
            //
            this.sayfaIslemler.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.grpKayit,
            this.grpGorunum,
            this.grpDisaAktar});
            this.sayfaIslemler.Name = "sayfaIslemler";
            this.sayfaIslemler.Text = "İşlemler";
            //
            // grpKayit
            //
            this.grpKayit.AllowTextClipping = false;
            this.grpKayit.ItemLinks.Add(this.btnEkle);
            this.grpKayit.ItemLinks.Add(this.btnDuzenle);
            this.grpKayit.ItemLinks.Add(this.btnSil);
            this.grpKayit.Name = "grpKayit";
            this.grpKayit.State = DevExpress.XtraBars.Ribbon.RibbonPageGroupState.Expanded;
            this.grpKayit.Text = "Kayıt";
            //
            // grpGorunum
            //
            this.grpGorunum.AllowTextClipping = false;
            this.grpGorunum.ItemLinks.Add(this.btnYenile);
            this.grpGorunum.Name = "grpGorunum";
            this.grpGorunum.State = DevExpress.XtraBars.Ribbon.RibbonPageGroupState.Expanded;
            this.grpGorunum.Text = "Görünüm";
            //
            // grpDisaAktar
            //
            this.grpDisaAktar.AllowTextClipping = false;
            this.grpDisaAktar.ItemLinks.Add(this.btnExcel);
            this.grpDisaAktar.ItemLinks.Add(this.btnPdf);
            this.grpDisaAktar.Name = "grpDisaAktar";
            this.grpDisaAktar.State = DevExpress.XtraBars.Ribbon.RibbonPageGroupState.Expanded;
            this.grpDisaAktar.Text = "Dışa Aktar";
            //
            // filtrePaneli
            //
            this.filtrePaneli.Controls.Add(this.aramaKutusu);
            this.filtrePaneli.Dock = System.Windows.Forms.DockStyle.Top;
            this.filtrePaneli.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.LeftToRight;
            this.filtrePaneli.Location = new System.Drawing.Point(0, 126);
            this.filtrePaneli.Name = "filtrePaneli";
            this.filtrePaneli.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.filtrePaneli.Size = new System.Drawing.Size(1000, 44);
            this.filtrePaneli.TabIndex = 1;
            //
            // aramaKutusu
            //
            this.aramaKutusu.Client = this.gridControl;
            this.aramaKutusu.Location = new System.Drawing.Point(11, 11);
            this.aramaKutusu.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.aramaKutusu.Name = "aramaKutusu";
            this.aramaKutusu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Repository.ClearButton(),
            new DevExpress.XtraEditors.Repository.SearchButton()});
            this.aramaKutusu.Properties.Client = this.gridControl;
            this.aramaKutusu.Properties.NullValuePrompt = "Ara (tüm sütunlarda)...";
            this.aramaKutusu.Size = new System.Drawing.Size(300, 28);
            this.aramaKutusu.TabIndex = 0;
            //
            // gridControl
            //
            this.gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl.Location = new System.Drawing.Point(0, 170);
            this.gridControl.MainView = this.gridView;
            this.gridControl.Name = "gridControl";
            this.gridControl.Size = new System.Drawing.Size(1000, 402);
            this.gridControl.TabIndex = 2;
            this.gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            //
            // gridView
            //
            this.gridView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            this.gridView.GridControl = this.gridControl;
            this.gridView.Name = "gridView";
            this.gridView.OptionsBehavior.AutoPopulateColumns = false;
            this.gridView.OptionsBehavior.Editable = false;
            this.gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView.OptionsView.ShowGroupPanel = false;
            this.gridView.OptionsView.ShowIndicator = false;
            this.gridView.RowHeight = 30;
            this.gridView.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gridView_RowStyle);
            this.gridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.gridView_CustomUnboundColumnData);
            this.gridView.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gridView_CustomColumnDisplayText);
            this.gridView.DoubleClick += new System.EventHandler(this.gridView_DoubleClick);
            //
            // lblKayitSayisi
            //
            this.lblKayitSayisi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
            this.lblKayitSayisi.Appearance.Options.UseForeColor = true;
            this.lblKayitSayisi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKayitSayisi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKayitSayisi.Location = new System.Drawing.Point(0, 572);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKayitSayisi.Appearance.Options.UseTextOptions = true;
            this.lblKayitSayisi.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblKayitSayisi.Size = new System.Drawing.Size(1000, 32);
            this.lblKayitSayisi.TabIndex = 3;
            //
            // ListeModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.filtrePaneli);
            this.Controls.Add(this.ribbon);
            this.Name = "ListeModulu";
            this.Size = new System.Drawing.Size(1000, 600);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.filtrePaneli)).EndInit();
            this.filtrePaneli.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.aramaKutusu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        protected DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        protected DevExpress.XtraBars.BarButtonItem btnEkle;
        protected DevExpress.XtraBars.BarButtonItem btnDuzenle;
        protected DevExpress.XtraBars.BarButtonItem btnSil;
        protected DevExpress.XtraBars.BarButtonItem btnYenile;
        protected DevExpress.XtraBars.BarButtonItem btnExcel;
        protected DevExpress.XtraBars.BarButtonItem btnPdf;
        protected DevExpress.XtraBars.Ribbon.RibbonPage sayfaIslemler;
        protected DevExpress.XtraBars.Ribbon.RibbonPageGroup grpKayit;
        protected DevExpress.XtraBars.Ribbon.RibbonPageGroup grpGorunum;
        protected DevExpress.XtraBars.Ribbon.RibbonPageGroup grpDisaAktar;
        protected DevExpress.Utils.Layout.StackPanel filtrePaneli;
        protected DevExpress.XtraEditors.SearchControl aramaKutusu;
        protected DevExpress.XtraGrid.GridControl gridControl;
        protected DevExpress.XtraGrid.Views.Grid.GridView gridView;
        protected DevExpress.XtraEditors.LabelControl lblKayitSayisi;
    }
}
