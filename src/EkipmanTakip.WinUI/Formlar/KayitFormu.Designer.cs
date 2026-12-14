namespace EkipmanTakip.WinUI.Formlar
{
    partial class KayitFormu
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.layout = new DevExpress.XtraLayout.LayoutControl();
            this.layoutKok = new DevExpress.XtraLayout.LayoutControlGroup();
            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.layout)).BeginInit();
            this.layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutKok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            //
            // layout
            //
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Root = this.layoutKok;
            this.layout.Size = new System.Drawing.Size(480, 300);
            this.layout.TabIndex = 0;
            //
            // layoutKok
            //
            this.layoutKok.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutKok.GroupBordersVisible = false;
            this.layoutKok.Name = "layoutKok";
            this.layoutKok.Padding = new DevExpress.XtraLayout.Utils.Padding(12, 12, 12, 4);
            this.layoutKok.Size = new System.Drawing.Size(480, 300);
            this.layoutKok.TextVisible = false;
            //
            // pnlAlt
            //
            this.pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAlt.Controls.Add(this.btnKaydet);
            this.pnlAlt.Controls.Add(this.btnIptal);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 300);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(480, 56);
            this.pnlAlt.TabIndex = 1;
            //
            // btnKaydet
            //
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnKaydet.Appearance.Options.UseFont = true;
            this.btnKaydet.Location = new System.Drawing.Point(244, 10);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(110, 34);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnIptal
            //
            this.btnIptal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(360, 10);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(106, 34);
            this.btnIptal.TabIndex = 1;
            this.btnIptal.Text = "İptal";
            //
            // KayitFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(480, 356);
            this.Controls.Add(this.layout);
            this.Controls.Add(this.pnlAlt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KayitFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kayıt";
            this.Load += new System.EventHandler(this.KayitFormu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layout)).EndInit();
            this.layout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutKok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        protected DevExpress.XtraLayout.LayoutControl layout;
        protected DevExpress.XtraLayout.LayoutControlGroup layoutKok;
        protected DevExpress.XtraEditors.PanelControl pnlAlt;
        protected DevExpress.XtraEditors.SimpleButton btnKaydet;
        protected DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
