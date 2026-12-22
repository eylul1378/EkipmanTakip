namespace EkipmanTakip.WinUI.Formlar
{
    partial class AnaForm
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
            this.govde = new DevExpress.XtraEditors.PanelControl();
            this.anaKonteyner = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.govde)).BeginInit();
            this.govde.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.anaKonteyner)).BeginInit();
            this.SuspendLayout();
            //
            // govde
            //
            this.govde.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.govde.Controls.Add(this.anaKonteyner);
            this.govde.Dock = System.Windows.Forms.DockStyle.Fill;
            this.govde.Name = "govde";
            this.govde.TabIndex = 0;
            //
            // anaKonteyner
            //
            this.anaKonteyner.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.anaKonteyner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.anaKonteyner.Name = "anaKonteyner";
            this.anaKonteyner.TabIndex = 0;
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.govde);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1100, 640);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ekipman Takip Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AnaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.anaKonteyner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.govde)).EndInit();
            this.govde.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl govde;
        private DevExpress.XtraEditors.PanelControl anaKonteyner;
    }
}
