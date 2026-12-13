namespace EkipmanTakip.WinUI.Moduller
{
    partial class GostergePaneliModulu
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
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.kartPaneli = new DevExpress.Utils.Layout.TablePanel();
            this.kartToplamEkipman = new EkipmanTakip.WinUI.Kontroller.OzetKarti();
            this.kartArizaliEkipman = new EkipmanTakip.WinUI.Kontroller.OzetKarti();
            this.kartAcikAriza = new EkipmanTakip.WinUI.Kontroller.OzetKarti();
            this.kartGecikenBakim = new EkipmanTakip.WinUI.Kontroller.OzetKarti();
            this.kartBuAyAriza = new EkipmanTakip.WinUI.Kontroller.OzetKarti();
            this.kartBuAyMaliyet = new EkipmanTakip.WinUI.Kontroller.OzetKarti();
            this.bolucu = new DevExpress.XtraEditors.SplitContainerControl();
            this.grpBakimlar = new DevExpress.XtraEditors.GroupControl();
            this.gridBakimlar = new DevExpress.XtraGrid.GridControl();
            this.gridViewBakimlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.grpArizalar = new DevExpress.XtraEditors.GroupControl();
            this.gridArizalar = new DevExpress.XtraGrid.GridControl();
            this.gridViewArizalar = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.kartPaneli)).BeginInit();
            this.kartPaneli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bolucu)).BeginInit();
            this.bolucu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpBakimlar)).BeginInit();
            this.grpBakimlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBakimlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewBakimlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpArizalar)).BeginInit();
            this.grpArizalar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridArizalar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewArizalar)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(968, 44);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Gösterge Paneli";
            //
            // kartPaneli
            //
            this.kartPaneli.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 1F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 1F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 1F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 1F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 1F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 1F)});
            this.kartPaneli.Controls.Add(this.kartToplamEkipman);
            this.kartPaneli.Controls.Add(this.kartArizaliEkipman);
            this.kartPaneli.Controls.Add(this.kartAcikAriza);
            this.kartPaneli.Controls.Add(this.kartGecikenBakim);
            this.kartPaneli.Controls.Add(this.kartBuAyAriza);
            this.kartPaneli.Controls.Add(this.kartBuAyMaliyet);
            this.kartPaneli.Dock = System.Windows.Forms.DockStyle.Top;
            this.kartPaneli.Location = new System.Drawing.Point(16, 56);
            this.kartPaneli.Name = "kartPaneli";
            this.kartPaneli.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 118F)});
            this.kartPaneli.Size = new System.Drawing.Size(968, 130);
            this.kartPaneli.TabIndex = 1;
            this.kartPaneli.UseSkinIndents = true;
            //
            // kartToplamEkipman
            //
            this.kartPaneli.SetColumn(this.kartToplamEkipman, 0);
            this.kartPaneli.SetRow(this.kartToplamEkipman, 0);
            this.kartToplamEkipman.Baslik = "Toplam Ekipman";
            this.kartToplamEkipman.Name = "kartToplamEkipman";
            this.kartToplamEkipman.VurguRengi = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            //
            // kartArizaliEkipman
            //
            this.kartPaneli.SetColumn(this.kartArizaliEkipman, 1);
            this.kartPaneli.SetRow(this.kartArizaliEkipman, 0);
            this.kartArizaliEkipman.Baslik = "Arızalı Ekipman";
            this.kartArizaliEkipman.Name = "kartArizaliEkipman";
            this.kartArizaliEkipman.VurguRengi = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            //
            // kartAcikAriza
            //
            this.kartPaneli.SetColumn(this.kartAcikAriza, 2);
            this.kartPaneli.SetRow(this.kartAcikAriza, 0);
            this.kartAcikAriza.Baslik = "Açık Arıza";
            this.kartAcikAriza.Name = "kartAcikAriza";
            this.kartAcikAriza.VurguRengi = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(84)))), ((int)(((byte)(0)))));
            //
            // kartGecikenBakim
            //
            this.kartPaneli.SetColumn(this.kartGecikenBakim, 3);
            this.kartPaneli.SetRow(this.kartGecikenBakim, 0);
            this.kartGecikenBakim.Baslik = "Geciken Bakım";
            this.kartGecikenBakim.Name = "kartGecikenBakim";
            this.kartGecikenBakim.VurguRengi = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            //
            // kartBuAyAriza
            //
            this.kartPaneli.SetColumn(this.kartBuAyAriza, 4);
            this.kartPaneli.SetRow(this.kartBuAyAriza, 0);
            this.kartBuAyAriza.Baslik = "Bu Ay Arıza";
            this.kartBuAyAriza.Name = "kartBuAyAriza";
            this.kartBuAyAriza.VurguRengi = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            //
            // kartBuAyMaliyet
            //
            this.kartPaneli.SetColumn(this.kartBuAyMaliyet, 5);
            this.kartPaneli.SetRow(this.kartBuAyMaliyet, 0);
            this.kartBuAyMaliyet.Baslik = "Bu Ay Maliyet";
            this.kartBuAyMaliyet.Name = "kartBuAyMaliyet";
            this.kartBuAyMaliyet.VurguRengi = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            //
            // bolucu
            //
            this.bolucu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bolucu.Location = new System.Drawing.Point(16, 174);
            this.bolucu.Name = "bolucu";
            this.bolucu.Panel1.Controls.Add(this.grpBakimlar);
            this.bolucu.Panel2.Controls.Add(this.grpArizalar);
            this.bolucu.Size = new System.Drawing.Size(968, 414);
            this.bolucu.SplitterPosition = 470;
            this.bolucu.TabIndex = 2;
            //
            // grpBakimlar
            //
            this.grpBakimlar.Controls.Add(this.gridBakimlar);
            this.grpBakimlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBakimlar.Name = "grpBakimlar";
            this.grpBakimlar.Text = "Yaklaşan ve Geciken Bakımlar (14 gün)";
            //
            // gridBakimlar
            //
            this.gridBakimlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridBakimlar.MainView = this.gridViewBakimlar;
            this.gridBakimlar.Name = "gridBakimlar";
            this.gridBakimlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewBakimlar});
            //
            // gridViewBakimlar
            //
            this.gridViewBakimlar.GridControl = this.gridBakimlar;
            this.gridViewBakimlar.Name = "gridViewBakimlar";
            this.gridViewBakimlar.OptionsBehavior.Editable = false;
            this.gridViewBakimlar.OptionsView.ShowGroupPanel = false;
            this.gridViewBakimlar.OptionsView.ShowIndicator = false;
            this.gridViewBakimlar.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gridViewBakimlar_RowStyle);
            //
            // grpArizalar
            //
            this.grpArizalar.Controls.Add(this.gridArizalar);
            this.grpArizalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpArizalar.Name = "grpArizalar";
            this.grpArizalar.Text = "Açık Arızalar";
            //
            // gridArizalar
            //
            this.gridArizalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridArizalar.MainView = this.gridViewArizalar;
            this.gridArizalar.Name = "gridArizalar";
            this.gridArizalar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewArizalar});
            //
            // gridViewArizalar
            //
            this.gridViewArizalar.GridControl = this.gridArizalar;
            this.gridViewArizalar.Name = "gridViewArizalar";
            this.gridViewArizalar.OptionsBehavior.Editable = false;
            this.gridViewArizalar.OptionsView.ShowGroupPanel = false;
            this.gridViewArizalar.OptionsView.ShowIndicator = false;
            this.gridViewArizalar.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gridViewArizalar_RowStyle);
            //
            // GostergePaneliModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.bolucu);
            this.Controls.Add(this.kartPaneli);
            this.Controls.Add(this.lblBaslik);
            this.Name = "GostergePaneliModulu";
            this.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.Size = new System.Drawing.Size(1000, 600);
            ((System.ComponentModel.ISupportInitialize)(this.kartPaneli)).EndInit();
            this.kartPaneli.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bolucu)).EndInit();
            this.bolucu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpBakimlar)).EndInit();
            this.grpBakimlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridBakimlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewBakimlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpArizalar)).EndInit();
            this.grpArizalar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridArizalar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewArizalar)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.Utils.Layout.TablePanel kartPaneli;
        private EkipmanTakip.WinUI.Kontroller.OzetKarti kartToplamEkipman;
        private EkipmanTakip.WinUI.Kontroller.OzetKarti kartArizaliEkipman;
        private EkipmanTakip.WinUI.Kontroller.OzetKarti kartAcikAriza;
        private EkipmanTakip.WinUI.Kontroller.OzetKarti kartGecikenBakim;
        private EkipmanTakip.WinUI.Kontroller.OzetKarti kartBuAyAriza;
        private EkipmanTakip.WinUI.Kontroller.OzetKarti kartBuAyMaliyet;
        private DevExpress.XtraEditors.SplitContainerControl bolucu;
        private DevExpress.XtraEditors.GroupControl grpBakimlar;
        private DevExpress.XtraGrid.GridControl gridBakimlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewBakimlar;
        private DevExpress.XtraEditors.GroupControl grpArizalar;
        private DevExpress.XtraGrid.GridControl gridArizalar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewArizalar;
    }
}
