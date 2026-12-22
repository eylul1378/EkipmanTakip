namespace EkipmanTakip.WinUI.Formlar
{
    partial class GirisFormu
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
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            this.txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            this.lblSifre = new DevExpress.XtraEditors.LabelControl();
            this.txtSifre = new DevExpress.XtraEditors.TextEdit();
            this.chkHatirla = new DevExpress.XtraEditors.CheckEdit();
            this.lblHata = new DevExpress.XtraEditors.LabelControl();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            this.btnCikis = new DevExpress.XtraEditors.SimpleButton();
            this.lblSurum = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkHatirla.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 19F);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBaslik.Location = new System.Drawing.Point(405, 52);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(330, 36);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Hoş geldiniz";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblAltBaslik.Appearance.Options.UseForeColor = true;
            this.lblAltBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAltBaslik.Location = new System.Drawing.Point(405, 92);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(330, 20);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Devam etmek için hesabınızla giriş yapın";
            //
            // lblKullaniciAdi
            //
            this.lblKullaniciAdi.Location = new System.Drawing.Point(405, 150);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(73, 17);
            this.lblKullaniciAdi.TabIndex = 2;
            this.lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            this.txtKullaniciAdi.Location = new System.Drawing.Point(405, 172);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKullaniciAdi.Properties.Appearance.Options.UseFont = true;
            this.txtKullaniciAdi.Properties.MaxLength = 50;
            this.txtKullaniciAdi.Properties.NullValuePrompt = "örn. yonetici";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(330, 28);
            this.txtKullaniciAdi.TabIndex = 3;
            //
            // lblSifre
            //
            this.lblSifre.Location = new System.Drawing.Point(405, 216);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(27, 17);
            this.lblSifre.TabIndex = 4;
            this.lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            this.txtSifre.Location = new System.Drawing.Point(405, 238);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSifre.Properties.Appearance.Options.UseFont = true;
            this.txtSifre.Properties.MaxLength = 100;
            this.txtSifre.Properties.UseSystemPasswordChar = true;
            this.txtSifre.Size = new System.Drawing.Size(330, 28);
            this.txtSifre.TabIndex = 5;
            //
            // chkHatirla
            //
            this.chkHatirla.Location = new System.Drawing.Point(403, 278);
            this.chkHatirla.Name = "chkHatirla";
            this.chkHatirla.Properties.Caption = "Kullanıcı adımı hatırla";
            this.chkHatirla.Size = new System.Drawing.Size(200, 22);
            this.chkHatirla.TabIndex = 6;
            //
            // lblHata
            //
            this.lblHata.Appearance.ForeColor = System.Drawing.Color.Firebrick;
            this.lblHata.Appearance.Options.UseForeColor = true;
            this.lblHata.Appearance.Options.UseTextOptions = true;
            this.lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblHata.Location = new System.Drawing.Point(405, 308);
            this.lblHata.Name = "lblHata";
            this.lblHata.Size = new System.Drawing.Size(330, 36);
            this.lblHata.TabIndex = 7;
            //
            // btnGiris
            //
            this.btnGiris.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnGiris.Appearance.Options.UseFont = true;
            this.btnGiris.Location = new System.Drawing.Point(405, 346);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(330, 38);
            this.btnGiris.TabIndex = 8;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            //
            // btnCikis
            //
            this.btnCikis.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCikis.Location = new System.Drawing.Point(405, 394);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(330, 30);
            this.btnCikis.TabIndex = 9;
            this.btnCikis.Text = "Çıkış";
            //
            // lblSurum
            //
            this.lblSurum.Appearance.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSurum.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblSurum.Appearance.Options.UseFont = true;
            this.lblSurum.Appearance.Options.UseForeColor = true;
            this.lblSurum.Appearance.Options.UseTextOptions = true;
            this.lblSurum.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblSurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblSurum.Location = new System.Drawing.Point(390, 452);
            this.lblSurum.Name = "lblSurum";
            this.lblSurum.Size = new System.Drawing.Size(360, 16);
            this.lblSurum.TabIndex = 10;
            this.lblSurum.Text = "Nesne Tabanlı Programlama Dönem Projesi • v1.0";
            //
            // GirisFormu
            //
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCikis;
            this.ClientSize = new System.Drawing.Size(780, 484);
            this.Controls.Add(this.lblSurum);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.lblHata);
            this.Controls.Add(this.chkHatirla);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtKullaniciAdi);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.lblAltBaslik);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GirisFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş";
            this.Load += new System.EventHandler(this.GirisFormu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkHatirla.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl lblSifre;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.CheckEdit chkHatirla;
        private DevExpress.XtraEditors.LabelControl lblHata;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraEditors.SimpleButton btnCikis;
        private DevExpress.XtraEditors.LabelControl lblSurum;
    }
}
