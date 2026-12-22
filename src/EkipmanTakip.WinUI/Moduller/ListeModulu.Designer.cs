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
            this.filtrePaneli = new DevExpress.Utils.Layout.StackPanel();
            this.aramaKutusu = new DevExpress.XtraEditors.SearchControl();
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tabloKarti = new EkipmanTakip.WinUI.Kontroller.KartPanel();
            this.kayitSeridi = new EkipmanTakip.WinUI.Kontroller.KomutSeridi();
            ((System.ComponentModel.ISupportInitialize)(this.filtrePaneli)).BeginInit();
            this.filtrePaneli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.aramaKutusu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            this.SuspendLayout();
            //
            // filtrePaneli
            //
            this.filtrePaneli.Controls.Add(this.aramaKutusu);
            this.filtrePaneli.Dock = System.Windows.Forms.DockStyle.Top;
            this.filtrePaneli.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.LeftToRight;
            this.filtrePaneli.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.filtrePaneli.Name = "filtrePaneli";
            this.filtrePaneli.Padding = new System.Windows.Forms.Padding(0, 4, 0, 12);
            this.filtrePaneli.Size = new System.Drawing.Size(1000, 50);
            this.filtrePaneli.TabIndex = 1;
            //
            // aramaKutusu
            //
            this.aramaKutusu.Client = this.gridControl;
            this.aramaKutusu.Location = new System.Drawing.Point(0, 8);
            this.aramaKutusu.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.aramaKutusu.Name = "aramaKutusu";
            this.aramaKutusu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Repository.ClearButton(),
            new DevExpress.XtraEditors.Repository.SearchButton()});
            this.aramaKutusu.Properties.Client = this.gridControl;
            this.aramaKutusu.Properties.NullValuePrompt = "Bu listede ara";
            this.aramaKutusu.Size = new System.Drawing.Size(260, 30);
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
            // tabloKarti
            //
            this.tabloKarti.Controls.Add(this.gridControl);
            this.tabloKarti.Controls.Add(this.kayitSeridi);
            this.tabloKarti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabloKarti.Name = "tabloKarti";
            this.tabloKarti.TabIndex = 2;
            //
            // kayitSeridi
            //
            this.kayitSeridi.Dock = System.Windows.Forms.DockStyle.Top;
            this.kayitSeridi.Name = "kayitSeridi";
            this.kayitSeridi.TabStop = false;
            //
            // ListeModulu
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tabloKarti);
            this.Controls.Add(this.filtrePaneli);
            this.Controls.Add(this.sayfaBasligi);
            this.Name = "ListeModulu";
            this.Size = new System.Drawing.Size(1000, 600);
            ((System.ComponentModel.ISupportInitialize)(this.filtrePaneli)).EndInit();
            this.filtrePaneli.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.aramaKutusu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        protected DevExpress.Utils.Layout.StackPanel filtrePaneli;
        protected DevExpress.XtraEditors.SearchControl aramaKutusu;
        protected DevExpress.XtraGrid.GridControl gridControl;
        protected DevExpress.XtraGrid.Views.Grid.GridView gridView;
        protected EkipmanTakip.WinUI.Kontroller.KartPanel tabloKarti;
        protected EkipmanTakip.WinUI.Kontroller.KomutSeridi kayitSeridi;
    }
}
