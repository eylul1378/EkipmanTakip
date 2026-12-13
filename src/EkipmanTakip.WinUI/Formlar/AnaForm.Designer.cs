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
            this.anaKonteyner = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this.menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.grpGenel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmGostergePaneli = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.grpEkipman = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmEkipmanlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmKategoriler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmLokasyonlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.grpArizaBakim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmArizalar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmBakimPlanlari = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmBakimKayitlari = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.grpAnaliz = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmRisk = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmYapayZeka = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmRaporlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.grpSistem = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmKullanicilar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.baslikCubugu = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.lblKullanici = new DevExpress.XtraBars.BarStaticItem();
            this.btnTema = new DevExpress.XtraBars.SkinDropDownButtonItem();
            this.btnPalet = new DevExpress.XtraBars.SkinPaletteDropDownButtonItem();
            this.btnCikisYap = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.menu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).BeginInit();
            this.SuspendLayout();
            //
            // anaKonteyner
            //
            this.anaKonteyner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.anaKonteyner.Location = new System.Drawing.Point(260, 39);
            this.anaKonteyner.Name = "anaKonteyner";
            this.anaKonteyner.Size = new System.Drawing.Size(1020, 681);
            this.anaKonteyner.TabIndex = 0;
            //
            // menu
            //
            this.menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.grpGenel,
            this.grpEkipman,
            this.grpArizaBakim,
            this.grpAnaliz,
            this.grpSistem});
            this.menu.Location = new System.Drawing.Point(0, 39);
            this.menu.Name = "menu";
            this.menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            this.menu.Size = new System.Drawing.Size(260, 681);
            this.menu.TabIndex = 1;
            this.menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            this.menu.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.menu_ElementClick);
            //
            // grpGenel
            //
            this.grpGenel.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmGostergePaneli});
            this.grpGenel.Expanded = true;
            this.grpGenel.Name = "grpGenel";
            this.grpGenel.Text = "Genel";
            //
            // elmGostergePaneli
            //
            this.elmGostergePaneli.Name = "elmGostergePaneli";
            this.elmGostergePaneli.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmGostergePaneli.Text = "Gösterge Paneli";
            //
            // grpEkipman
            //
            this.grpEkipman.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmEkipmanlar,
            this.elmKategoriler,
            this.elmLokasyonlar});
            this.grpEkipman.Expanded = true;
            this.grpEkipman.Name = "grpEkipman";
            this.grpEkipman.Text = "Ekipman Yönetimi";
            //
            // elmEkipmanlar
            //
            this.elmEkipmanlar.Name = "elmEkipmanlar";
            this.elmEkipmanlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmEkipmanlar.Text = "Ekipmanlar";
            //
            // elmKategoriler
            //
            this.elmKategoriler.Name = "elmKategoriler";
            this.elmKategoriler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmKategoriler.Text = "Kategoriler";
            //
            // elmLokasyonlar
            //
            this.elmLokasyonlar.Name = "elmLokasyonlar";
            this.elmLokasyonlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmLokasyonlar.Text = "Lokasyonlar";
            //
            // grpArizaBakim
            //
            this.grpArizaBakim.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmArizalar,
            this.elmBakimPlanlari,
            this.elmBakimKayitlari});
            this.grpArizaBakim.Expanded = true;
            this.grpArizaBakim.Name = "grpArizaBakim";
            this.grpArizaBakim.Text = "Arıza ve Bakım";
            //
            // elmArizalar
            //
            this.elmArizalar.Name = "elmArizalar";
            this.elmArizalar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmArizalar.Text = "Arıza Kayıtları";
            //
            // elmBakimPlanlari
            //
            this.elmBakimPlanlari.Name = "elmBakimPlanlari";
            this.elmBakimPlanlari.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmBakimPlanlari.Text = "Bakım Planları";
            //
            // elmBakimKayitlari
            //
            this.elmBakimKayitlari.Name = "elmBakimKayitlari";
            this.elmBakimKayitlari.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmBakimKayitlari.Text = "Bakım Kayıtları";
            //
            // grpAnaliz
            //
            this.grpAnaliz.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmRisk,
            this.elmYapayZeka,
            this.elmRaporlar});
            this.grpAnaliz.Expanded = true;
            this.grpAnaliz.Name = "grpAnaliz";
            this.grpAnaliz.Text = "Analiz ve Raporlar";
            //
            // elmRisk
            //
            this.elmRisk.Name = "elmRisk";
            this.elmRisk.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmRisk.Text = "Risk Değerlendirme";
            //
            // elmYapayZeka
            //
            this.elmYapayZeka.Name = "elmYapayZeka";
            this.elmYapayZeka.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmYapayZeka.Text = "Yapay Zeka Tahmini";
            //
            // elmRaporlar
            //
            this.elmRaporlar.Name = "elmRaporlar";
            this.elmRaporlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmRaporlar.Text = "Raporlar";
            //
            // grpSistem
            //
            this.grpSistem.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmKullanicilar});
            this.grpSistem.Expanded = true;
            this.grpSistem.Name = "grpSistem";
            this.grpSistem.Text = "Sistem";
            //
            // elmKullanicilar
            //
            this.elmKullanicilar.Name = "elmKullanicilar";
            this.elmKullanicilar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmKullanicilar.Text = "Kullanıcılar";
            //
            // baslikCubugu
            //
            this.baslikCubugu.FluentDesignForm = this;
            this.baslikCubugu.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.lblKullanici,
            this.btnTema,
            this.btnPalet,
            this.btnCikisYap});
            this.baslikCubugu.Location = new System.Drawing.Point(0, 0);
            this.baslikCubugu.Name = "baslikCubugu";
            this.baslikCubugu.Size = new System.Drawing.Size(1280, 39);
            this.baslikCubugu.TabIndex = 2;
            this.baslikCubugu.TabStop = false;
            this.baslikCubugu.TitleItemLinks.Add(this.lblKullanici);
            this.baslikCubugu.TitleItemLinks.Add(this.btnTema);
            this.baslikCubugu.TitleItemLinks.Add(this.btnPalet);
            this.baslikCubugu.TitleItemLinks.Add(this.btnCikisYap);
            //
            // lblKullanici
            //
            this.lblKullanici.Id = 0;
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Caption = "Kullanıcı";
            //
            // btnTema
            //
            this.btnTema.Id = 1;
            this.btnTema.Name = "btnTema";
            this.btnTema.Hint = "Tema seç";
            //
            // btnPalet
            //
            this.btnPalet.Id = 2;
            this.btnPalet.Name = "btnPalet";
            this.btnPalet.Hint = "Renk paleti seç";
            //
            // btnCikisYap
            //
            this.btnCikisYap.Caption = "Çıkış Yap";
            this.btnCikisYap.Id = 3;
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnCikisYap.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnCikisYap_ItemClick);
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.ControlContainer = this.anaKonteyner;
            this.Controls.Add(this.anaKonteyner);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.baslikCubugu);
            this.FluentDesignFormControl = this.baslikCubugu;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "AnaForm";
            this.NavigationControl = this.menu;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ekipman Takip Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AnaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.menu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer anaKonteyner;
        private DevExpress.XtraBars.Navigation.AccordionControl menu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpGenel;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmGostergePaneli;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpEkipman;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmEkipmanlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmKategoriler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmLokasyonlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpArizaBakim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmArizalar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmBakimPlanlari;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmBakimKayitlari;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpAnaliz;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmRisk;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmYapayZeka;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmRaporlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpSistem;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmKullanicilar;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl baslikCubugu;
        private DevExpress.XtraBars.BarStaticItem lblKullanici;
        private DevExpress.XtraBars.SkinDropDownButtonItem btnTema;
        private DevExpress.XtraBars.SkinPaletteDropDownButtonItem btnPalet;
        private DevExpress.XtraBars.BarButtonItem btnCikisYap;
    }
}
