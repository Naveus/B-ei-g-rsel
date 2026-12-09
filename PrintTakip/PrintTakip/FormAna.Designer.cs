namespace PrintTakip
{
    partial class FormAna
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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();

            this.tabSiparisVer = new System.Windows.Forms.TabPage();
            this.lblDosya = new System.Windows.Forms.Label();
            this.txtDosyaYolu = new System.Windows.Forms.TextBox();
            this.btnDosyaSec = new System.Windows.Forms.Button();
            this.lblFilament = new System.Windows.Forms.Label();
            this.cmbFilament = new System.Windows.Forms.ComboBox();
            this.lblRenk = new System.Windows.Forms.Label();
            this.cmbRenk = new System.Windows.Forms.ComboBox();
            this.lblKatman = new System.Windows.Forms.Label();
            this.cmbKatman = new System.Windows.Forms.ComboBox();
            this.lblDoluluk = new System.Windows.Forms.Label();
            this.cmbDoluluk = new System.Windows.Forms.ComboBox();
            this.lblDestek = new System.Windows.Forms.Label();
            this.cmbDestek = new System.Windows.Forms.ComboBox();
            this.lblAdet = new System.Windows.Forms.Label();
            this.nudAdet = new System.Windows.Forms.NumericUpDown();
            this.lblNot = new System.Windows.Forms.Label();
            this.txtBaskiNot = new System.Windows.Forms.TextBox();
            this.btnSiparisVer = new System.Windows.Forms.Button();
            this.lblTahminBilgi = new System.Windows.Forms.Label();

            this.tabSiparislerim = new System.Windows.Forms.TabPage();
            this.dgvSiparislerim = new System.Windows.Forms.DataGridView();
            this.pnlSiparislerimUst = new System.Windows.Forms.Panel();
            this.btnSiparislerimYenile = new System.Windows.Forms.Button();

            this.tabTumSiparisler = new System.Windows.Forms.TabPage();
            this.dgvTumSiparisler = new System.Windows.Forms.DataGridView();
            this.pnlSiparisAlt = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.btnDurumGuncelle = new System.Windows.Forms.Button();
            this.btnTumYenile = new System.Windows.Forms.Button();
            this.lblStokNot = new System.Windows.Forms.Label();

            this.tabStok = new System.Windows.Forms.TabPage();
            this.dgvStok = new System.Windows.Forms.DataGridView();
            this.pnlStokAlt = new System.Windows.Forms.Panel();
            this.lblStokTur = new System.Windows.Forms.Label();
            this.cmbStokTur = new System.Windows.Forms.ComboBox();
            this.lblStokRenk = new System.Windows.Forms.Label();
            this.cmbStokRenk = new System.Windows.Forms.ComboBox();
            this.lblStokMiktar = new System.Windows.Forms.Label();
            this.nudStokMiktar = new System.Windows.Forms.NumericUpDown();
            this.btnStokKaydet = new System.Windows.Forms.Button();
            this.btnStokSil = new System.Windows.Forms.Button();
            this.btnStokYenile = new System.Windows.Forms.Button();

            this.tabKullaniciEkle = new System.Windows.Forms.TabPage();
            this.lblYeniAd = new System.Windows.Forms.Label();
            this.txtYeniAd = new System.Windows.Forms.TextBox();
            this.lblYeniMail = new System.Windows.Forms.Label();
            this.txtYeniMail = new System.Windows.Forms.TextBox();
            this.lblYeniSifre = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.lblYeniYetki = new System.Windows.Forms.Label();
            this.cmbYeniYetki = new System.Windows.Forms.ComboBox();
            this.btnKullaniciEkle = new System.Windows.Forms.Button();

            this.tabPdf = new System.Windows.Forms.TabPage();
            this.lblPdfBilgi = new System.Windows.Forms.Label();
            this.btnPdfRapor = new System.Windows.Forms.Button();

            this.tabAyarlar = new System.Windows.Forms.TabPage();
            this.lblAyarAd = new System.Windows.Forms.Label();
            this.txtAyarAd = new System.Windows.Forms.TextBox();
            this.lblAyarSifre = new System.Windows.Forms.Label();
            this.txtAyarSifre = new System.Windows.Forms.TextBox();
            this.lblAyarSifreTekrar = new System.Windows.Forms.Label();
            this.txtAyarSifreTekrar = new System.Windows.Forms.TextBox();
            this.btnProfilGuncelle = new System.Windows.Forms.Button();

            this.pnlUst.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabSiparisVer.SuspendLayout();
            this.tabSiparislerim.SuspendLayout();
            this.tabTumSiparisler.SuspendLayout();
            this.tabStok.SuspendLayout();
            this.tabKullaniciEkle.SuspendLayout();
            this.tabPdf.SuspendLayout();
            this.tabAyarlar.SuspendLayout();
            this.pnlSiparislerimUst.SuspendLayout();
            this.pnlSiparisAlt.SuspendLayout();
            this.pnlStokAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStokMiktar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparislerim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumSiparisler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStok)).BeginInit();
            this.SuspendLayout();

            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.pnlUst.Controls.Add(this.btnCikis);
            this.pnlUst.Controls.Add(this.lblHosgeldin);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1100, 55);
            this.pnlUst.TabIndex = 1;

            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.White;
            this.lblHosgeldin.Location = new System.Drawing.Point(15, 14);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(120, 21);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "Hoş geldiniz";

            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(185, 55, 55);
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(950, 11);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(135, 32);
            this.btnCikis.TabIndex = 1;
            this.btnCikis.Text = "Oturumu Kapat";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            this.tabControl1.Controls.Add(this.tabSiparisVer);
            this.tabControl1.Controls.Add(this.tabSiparislerim);
            this.tabControl1.Controls.Add(this.tabTumSiparisler);
            this.tabControl1.Controls.Add(this.tabStok);
            this.tabControl1.Controls.Add(this.tabKullaniciEkle);
            this.tabControl1.Controls.Add(this.tabPdf);
            this.tabControl1.Controls.Add(this.tabAyarlar);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl1.ItemSize = new System.Drawing.Size(150, 32);
            this.tabControl1.Location = new System.Drawing.Point(0, 55);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1100, 645);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);

            this.tabSiparisVer.BackColor = System.Drawing.Color.White;
            this.tabSiparisVer.Controls.Add(this.lblTahminBilgi);
            this.tabSiparisVer.Controls.Add(this.btnSiparisVer);
            this.tabSiparisVer.Controls.Add(this.txtBaskiNot);
            this.tabSiparisVer.Controls.Add(this.lblNot);
            this.tabSiparisVer.Controls.Add(this.nudAdet);
            this.tabSiparisVer.Controls.Add(this.lblAdet);
            this.tabSiparisVer.Controls.Add(this.cmbDestek);
            this.tabSiparisVer.Controls.Add(this.lblDestek);
            this.tabSiparisVer.Controls.Add(this.cmbDoluluk);
            this.tabSiparisVer.Controls.Add(this.lblDoluluk);
            this.tabSiparisVer.Controls.Add(this.cmbKatman);
            this.tabSiparisVer.Controls.Add(this.lblKatman);
            this.tabSiparisVer.Controls.Add(this.cmbRenk);
            this.tabSiparisVer.Controls.Add(this.lblRenk);
            this.tabSiparisVer.Controls.Add(this.cmbFilament);
            this.tabSiparisVer.Controls.Add(this.lblFilament);
            this.tabSiparisVer.Controls.Add(this.btnDosyaSec);
            this.tabSiparisVer.Controls.Add(this.txtDosyaYolu);
            this.tabSiparisVer.Controls.Add(this.lblDosya);
            this.tabSiparisVer.Location = new System.Drawing.Point(4, 36);
            this.tabSiparisVer.Name = "tabSiparisVer";
            this.tabSiparisVer.Size = new System.Drawing.Size(1092, 605);
            this.tabSiparisVer.TabIndex = 0;
            this.tabSiparisVer.Text = "Sipariş Ver";

            this.lblDosya.AutoSize = true;
            this.lblDosya.Location = new System.Drawing.Point(20, 20);
            this.lblDosya.Name = "lblDosya";
            this.lblDosya.Text = "3D Model Dosyası (.stl / .obj):";

            this.txtDosyaYolu.BackColor = System.Drawing.Color.White;
            this.txtDosyaYolu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDosyaYolu.Location = new System.Drawing.Point(20, 45);
            this.txtDosyaYolu.Name = "txtDosyaYolu";
            this.txtDosyaYolu.ReadOnly = true;
            this.txtDosyaYolu.Size = new System.Drawing.Size(450, 25);
            this.txtDosyaYolu.TabIndex = 0;

            this.btnDosyaSec.BackColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.btnDosyaSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDosyaSec.FlatAppearance.BorderSize = 0;
            this.btnDosyaSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDosyaSec.ForeColor = System.Drawing.Color.White;
            this.btnDosyaSec.Location = new System.Drawing.Point(485, 43);
            this.btnDosyaSec.Name = "btnDosyaSec";
            this.btnDosyaSec.Size = new System.Drawing.Size(120, 29);
            this.btnDosyaSec.TabIndex = 1;
            this.btnDosyaSec.Text = "Dosya Seç";
            this.btnDosyaSec.UseVisualStyleBackColor = false;
            this.btnDosyaSec.Click += new System.EventHandler(this.btnDosyaSec_Click);

            this.lblFilament.AutoSize = true;
            this.lblFilament.Location = new System.Drawing.Point(20, 95);
            this.lblFilament.Name = "lblFilament";
            this.lblFilament.Text = "Filament Türü:";

            this.cmbFilament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilament.Location = new System.Drawing.Point(20, 118);
            this.cmbFilament.Name = "cmbFilament";
            this.cmbFilament.Size = new System.Drawing.Size(200, 25);
            this.cmbFilament.TabIndex = 2;

            this.lblRenk.AutoSize = true;
            this.lblRenk.Location = new System.Drawing.Point(250, 95);
            this.lblRenk.Name = "lblRenk";
            this.lblRenk.Text = "Renk:";

            this.cmbRenk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRenk.Location = new System.Drawing.Point(250, 118);
            this.cmbRenk.Name = "cmbRenk";
            this.cmbRenk.Size = new System.Drawing.Size(200, 25);
            this.cmbRenk.TabIndex = 3;

            this.lblKatman.AutoSize = true;
            this.lblKatman.Location = new System.Drawing.Point(20, 165);
            this.lblKatman.Name = "lblKatman";
            this.lblKatman.Text = "Katman Yüksekliği:";

            this.cmbKatman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKatman.Location = new System.Drawing.Point(20, 188);
            this.cmbKatman.Name = "cmbKatman";
            this.cmbKatman.Size = new System.Drawing.Size(200, 25);
            this.cmbKatman.TabIndex = 4;

            this.lblDoluluk.AutoSize = true;
            this.lblDoluluk.Location = new System.Drawing.Point(250, 165);
            this.lblDoluluk.Name = "lblDoluluk";
            this.lblDoluluk.Text = "Doluluk Oranı:";

            this.cmbDoluluk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoluluk.Location = new System.Drawing.Point(250, 188);
            this.cmbDoluluk.Name = "cmbDoluluk";
            this.cmbDoluluk.Size = new System.Drawing.Size(200, 25);
            this.cmbDoluluk.TabIndex = 5;

            this.lblDestek.AutoSize = true;
            this.lblDestek.Location = new System.Drawing.Point(480, 165);
            this.lblDestek.Name = "lblDestek";
            this.lblDestek.Text = "Destek Yapısı:";

            this.cmbDestek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestek.Location = new System.Drawing.Point(480, 188);
            this.cmbDestek.Name = "cmbDestek";
            this.cmbDestek.Size = new System.Drawing.Size(125, 25);
            this.cmbDestek.TabIndex = 6;

            this.lblAdet.AutoSize = true;
            this.lblAdet.Location = new System.Drawing.Point(20, 235);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Text = "Adet:";

            this.nudAdet.Location = new System.Drawing.Point(20, 258);
            this.nudAdet.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudAdet.Name = "nudAdet";
            this.nudAdet.Size = new System.Drawing.Size(100, 25);
            this.nudAdet.TabIndex = 7;
            this.nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblNot.AutoSize = true;
            this.lblNot.Location = new System.Drawing.Point(250, 235);
            this.lblNot.Name = "lblNot";
            this.lblNot.Text = "Ek Not (isteğe bağlı):";

            this.txtBaskiNot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBaskiNot.Location = new System.Drawing.Point(250, 258);
            this.txtBaskiNot.Name = "txtBaskiNot";
            this.txtBaskiNot.Size = new System.Drawing.Size(355, 25);
            this.txtBaskiNot.TabIndex = 8;

            this.btnSiparisVer.BackColor = System.Drawing.Color.FromArgb(0, 150, 90);
            this.btnSiparisVer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSiparisVer.FlatAppearance.BorderSize = 0;
            this.btnSiparisVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisVer.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSiparisVer.ForeColor = System.Drawing.Color.White;
            this.btnSiparisVer.Location = new System.Drawing.Point(20, 320);
            this.btnSiparisVer.Name = "btnSiparisVer";
            this.btnSiparisVer.Size = new System.Drawing.Size(290, 48);
            this.btnSiparisVer.TabIndex = 9;
            this.btnSiparisVer.Text = "Siparişi Kaydet (Beklemede)";
            this.btnSiparisVer.UseVisualStyleBackColor = false;
            this.btnSiparisVer.Click += new System.EventHandler(this.btnSiparisVer_Click);

            this.lblTahminBilgi.AutoSize = true;
            this.lblTahminBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblTahminBilgi.Location = new System.Drawing.Point(20, 385);
            this.lblTahminBilgi.Name = "lblTahminBilgi";
            this.lblTahminBilgi.Text = "Tahmini süre ve maliyet, dosya boyutuna ve adede göre otomatik hesaplanıp siparişe kaydedilir.";

            this.tabSiparislerim.BackColor = System.Drawing.Color.White;
            this.tabSiparislerim.Controls.Add(this.dgvSiparislerim);
            this.tabSiparislerim.Controls.Add(this.pnlSiparislerimUst);
            this.tabSiparislerim.Location = new System.Drawing.Point(4, 36);
            this.tabSiparislerim.Name = "tabSiparislerim";
            this.tabSiparislerim.Size = new System.Drawing.Size(1092, 605);
            this.tabSiparislerim.TabIndex = 1;
            this.tabSiparislerim.Text = "Siparişlerim";

            this.dgvSiparislerim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSiparislerim.Name = "dgvSiparislerim";
            this.dgvSiparislerim.TabIndex = 0;

            this.pnlSiparislerimUst.Controls.Add(this.btnSiparislerimYenile);
            this.pnlSiparislerimUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSiparislerimUst.Name = "pnlSiparislerimUst";
            this.pnlSiparislerimUst.Size = new System.Drawing.Size(1092, 50);
            this.pnlSiparislerimUst.TabIndex = 1;

            this.btnSiparislerimYenile.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnSiparislerimYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSiparislerimYenile.FlatAppearance.BorderSize = 0;
            this.btnSiparislerimYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparislerimYenile.ForeColor = System.Drawing.Color.White;
            this.btnSiparislerimYenile.Location = new System.Drawing.Point(10, 10);
            this.btnSiparislerimYenile.Name = "btnSiparislerimYenile";
            this.btnSiparislerimYenile.Size = new System.Drawing.Size(110, 30);
            this.btnSiparislerimYenile.TabIndex = 0;
            this.btnSiparislerimYenile.Text = "Yenile";
            this.btnSiparislerimYenile.UseVisualStyleBackColor = false;
            this.btnSiparislerimYenile.Click += new System.EventHandler(this.btnSiparislerimYenile_Click);

            this.tabTumSiparisler.BackColor = System.Drawing.Color.White;
            this.tabTumSiparisler.Controls.Add(this.dgvTumSiparisler);
            this.tabTumSiparisler.Controls.Add(this.pnlSiparisAlt);
            this.tabTumSiparisler.Location = new System.Drawing.Point(4, 36);
            this.tabTumSiparisler.Name = "tabTumSiparisler";
            this.tabTumSiparisler.Size = new System.Drawing.Size(1092, 605);
            this.tabTumSiparisler.TabIndex = 2;
            this.tabTumSiparisler.Text = "Tüm Siparişleri Yönet";

            this.dgvTumSiparisler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTumSiparisler.Name = "dgvTumSiparisler";
            this.dgvTumSiparisler.TabIndex = 0;

            this.pnlSiparisAlt.BackColor = System.Drawing.Color.FromArgb(240, 243, 248);
            this.pnlSiparisAlt.Controls.Add(this.lblStokNot);
            this.pnlSiparisAlt.Controls.Add(this.btnTumYenile);
            this.pnlSiparisAlt.Controls.Add(this.btnDurumGuncelle);
            this.pnlSiparisAlt.Controls.Add(this.cmbDurum);
            this.pnlSiparisAlt.Controls.Add(this.lblDurum);
            this.pnlSiparisAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSiparisAlt.Name = "pnlSiparisAlt";
            this.pnlSiparisAlt.Size = new System.Drawing.Size(1092, 58);
            this.pnlSiparisAlt.TabIndex = 1;

            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(10, 19);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Text = "Seçili siparişin yeni durumu:";

            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(215, 15);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(150, 25);
            this.cmbDurum.TabIndex = 0;

            this.btnDurumGuncelle.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnDurumGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDurumGuncelle.FlatAppearance.BorderSize = 0;
            this.btnDurumGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurumGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnDurumGuncelle.Location = new System.Drawing.Point(380, 13);
            this.btnDurumGuncelle.Name = "btnDurumGuncelle";
            this.btnDurumGuncelle.Size = new System.Drawing.Size(150, 32);
            this.btnDurumGuncelle.TabIndex = 1;
            this.btnDurumGuncelle.Text = "Durumu Güncelle";
            this.btnDurumGuncelle.UseVisualStyleBackColor = false;
            this.btnDurumGuncelle.Click += new System.EventHandler(this.DurumGuncelle_Click);

            this.btnTumYenile.BackColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.btnTumYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTumYenile.FlatAppearance.BorderSize = 0;
            this.btnTumYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTumYenile.ForeColor = System.Drawing.Color.White;
            this.btnTumYenile.Location = new System.Drawing.Point(540, 13);
            this.btnTumYenile.Name = "btnTumYenile";
            this.btnTumYenile.Size = new System.Drawing.Size(100, 32);
            this.btnTumYenile.TabIndex = 2;
            this.btnTumYenile.Text = "Yenile";
            this.btnTumYenile.UseVisualStyleBackColor = false;
            this.btnTumYenile.Click += new System.EventHandler(this.btnTumYenile_Click);

            this.lblStokNot.AutoSize = true;
            this.lblStokNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblStokNot.Location = new System.Drawing.Point(660, 19);
            this.lblStokNot.Name = "lblStokNot";
            this.lblStokNot.Text = "'Tamamlandı' olunca tahmini filament stoktan düşer.";

            this.tabStok.BackColor = System.Drawing.Color.White;
            this.tabStok.Controls.Add(this.dgvStok);
            this.tabStok.Controls.Add(this.pnlStokAlt);
            this.tabStok.Location = new System.Drawing.Point(4, 36);
            this.tabStok.Name = "tabStok";
            this.tabStok.Size = new System.Drawing.Size(1092, 605);
            this.tabStok.TabIndex = 3;
            this.tabStok.Text = "Stok Takip";

            this.dgvStok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStok.Name = "dgvStok";
            this.dgvStok.TabIndex = 0;
            this.dgvStok.SelectionChanged += new System.EventHandler(this.dgvStok_SelectionChanged);

            this.pnlStokAlt.BackColor = System.Drawing.Color.FromArgb(240, 243, 248);
            this.pnlStokAlt.Controls.Add(this.btnStokYenile);
            this.pnlStokAlt.Controls.Add(this.btnStokSil);
            this.pnlStokAlt.Controls.Add(this.btnStokKaydet);
            this.pnlStokAlt.Controls.Add(this.nudStokMiktar);
            this.pnlStokAlt.Controls.Add(this.lblStokMiktar);
            this.pnlStokAlt.Controls.Add(this.cmbStokRenk);
            this.pnlStokAlt.Controls.Add(this.lblStokRenk);
            this.pnlStokAlt.Controls.Add(this.cmbStokTur);
            this.pnlStokAlt.Controls.Add(this.lblStokTur);
            this.pnlStokAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStokAlt.Name = "pnlStokAlt";
            this.pnlStokAlt.Size = new System.Drawing.Size(1092, 80);
            this.pnlStokAlt.TabIndex = 1;

            this.lblStokTur.AutoSize = true;
            this.lblStokTur.Location = new System.Drawing.Point(10, 8);
            this.lblStokTur.Name = "lblStokTur";
            this.lblStokTur.Text = "Filament Türü:";

            this.cmbStokTur.Location = new System.Drawing.Point(10, 32);
            this.cmbStokTur.Name = "cmbStokTur";
            this.cmbStokTur.Size = new System.Drawing.Size(150, 25);
            this.cmbStokTur.TabIndex = 0;

            this.lblStokRenk.AutoSize = true;
            this.lblStokRenk.Location = new System.Drawing.Point(180, 8);
            this.lblStokRenk.Name = "lblStokRenk";
            this.lblStokRenk.Text = "Renk:";

            this.cmbStokRenk.Location = new System.Drawing.Point(180, 32);
            this.cmbStokRenk.Name = "cmbStokRenk";
            this.cmbStokRenk.Size = new System.Drawing.Size(150, 25);
            this.cmbStokRenk.TabIndex = 1;

            this.lblStokMiktar.AutoSize = true;
            this.lblStokMiktar.Location = new System.Drawing.Point(350, 8);
            this.lblStokMiktar.Name = "lblStokMiktar";
            this.lblStokMiktar.Text = "Kalan Miktar (gram):";

            this.nudStokMiktar.Location = new System.Drawing.Point(350, 32);
            this.nudStokMiktar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudStokMiktar.Name = "nudStokMiktar";
            this.nudStokMiktar.Size = new System.Drawing.Size(140, 25);
            this.nudStokMiktar.TabIndex = 2;

            this.btnStokKaydet.BackColor = System.Drawing.Color.FromArgb(0, 150, 90);
            this.btnStokKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStokKaydet.FlatAppearance.BorderSize = 0;
            this.btnStokKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokKaydet.ForeColor = System.Drawing.Color.White;
            this.btnStokKaydet.Location = new System.Drawing.Point(510, 28);
            this.btnStokKaydet.Name = "btnStokKaydet";
            this.btnStokKaydet.Size = new System.Drawing.Size(140, 34);
            this.btnStokKaydet.TabIndex = 3;
            this.btnStokKaydet.Text = "Ekle / Güncelle";
            this.btnStokKaydet.UseVisualStyleBackColor = false;
            this.btnStokKaydet.Click += new System.EventHandler(this.StokKaydet_Click);

            this.btnStokSil.BackColor = System.Drawing.Color.FromArgb(185, 55, 55);
            this.btnStokSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStokSil.FlatAppearance.BorderSize = 0;
            this.btnStokSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokSil.ForeColor = System.Drawing.Color.White;
            this.btnStokSil.Location = new System.Drawing.Point(660, 28);
            this.btnStokSil.Name = "btnStokSil";
            this.btnStokSil.Size = new System.Drawing.Size(110, 34);
            this.btnStokSil.TabIndex = 4;
            this.btnStokSil.Text = "Seçiliyi Sil";
            this.btnStokSil.UseVisualStyleBackColor = false;
            this.btnStokSil.Click += new System.EventHandler(this.StokSil_Click);

            this.btnStokYenile.BackColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.btnStokYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStokYenile.FlatAppearance.BorderSize = 0;
            this.btnStokYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokYenile.ForeColor = System.Drawing.Color.White;
            this.btnStokYenile.Location = new System.Drawing.Point(780, 28);
            this.btnStokYenile.Name = "btnStokYenile";
            this.btnStokYenile.Size = new System.Drawing.Size(90, 34);
            this.btnStokYenile.TabIndex = 5;
            this.btnStokYenile.Text = "Yenile";
            this.btnStokYenile.UseVisualStyleBackColor = false;
            this.btnStokYenile.Click += new System.EventHandler(this.btnStokYenile_Click);

            this.tabKullaniciEkle.BackColor = System.Drawing.Color.White;
            this.tabKullaniciEkle.Controls.Add(this.btnKullaniciEkle);
            this.tabKullaniciEkle.Controls.Add(this.cmbYeniYetki);
            this.tabKullaniciEkle.Controls.Add(this.lblYeniYetki);
            this.tabKullaniciEkle.Controls.Add(this.txtYeniSifre);
            this.tabKullaniciEkle.Controls.Add(this.lblYeniSifre);
            this.tabKullaniciEkle.Controls.Add(this.txtYeniMail);
            this.tabKullaniciEkle.Controls.Add(this.lblYeniMail);
            this.tabKullaniciEkle.Controls.Add(this.txtYeniAd);
            this.tabKullaniciEkle.Controls.Add(this.lblYeniAd);
            this.tabKullaniciEkle.Location = new System.Drawing.Point(4, 36);
            this.tabKullaniciEkle.Name = "tabKullaniciEkle";
            this.tabKullaniciEkle.Size = new System.Drawing.Size(1092, 605);
            this.tabKullaniciEkle.TabIndex = 4;
            this.tabKullaniciEkle.Text = "Yeni Kullanıcı/Admin Ekle";

            this.lblYeniAd.AutoSize = true;
            this.lblYeniAd.Location = new System.Drawing.Point(20, 20);
            this.lblYeniAd.Name = "lblYeniAd";
            this.lblYeniAd.Text = "Ad Soyad:";

            this.txtYeniAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYeniAd.Location = new System.Drawing.Point(20, 43);
            this.txtYeniAd.Name = "txtYeniAd";
            this.txtYeniAd.Size = new System.Drawing.Size(320, 25);
            this.txtYeniAd.TabIndex = 0;

            this.lblYeniMail.AutoSize = true;
            this.lblYeniMail.Location = new System.Drawing.Point(20, 90);
            this.lblYeniMail.Name = "lblYeniMail";
            this.lblYeniMail.Text = "E-posta:";

            this.txtYeniMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYeniMail.Location = new System.Drawing.Point(20, 113);
            this.txtYeniMail.Name = "txtYeniMail";
            this.txtYeniMail.Size = new System.Drawing.Size(320, 25);
            this.txtYeniMail.TabIndex = 1;

            this.lblYeniSifre.AutoSize = true;
            this.lblYeniSifre.Location = new System.Drawing.Point(20, 160);
            this.lblYeniSifre.Name = "lblYeniSifre";
            this.lblYeniSifre.Text = "Şifre:";

            this.txtYeniSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYeniSifre.Location = new System.Drawing.Point(20, 183);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Size = new System.Drawing.Size(320, 25);
            this.txtYeniSifre.TabIndex = 2;

            this.lblYeniYetki.AutoSize = true;
            this.lblYeniYetki.Location = new System.Drawing.Point(20, 230);
            this.lblYeniYetki.Name = "lblYeniYetki";
            this.lblYeniYetki.Text = "Yetki:";

            this.cmbYeniYetki.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYeniYetki.Location = new System.Drawing.Point(20, 253);
            this.cmbYeniYetki.Name = "cmbYeniYetki";
            this.cmbYeniYetki.Size = new System.Drawing.Size(160, 25);
            this.cmbYeniYetki.TabIndex = 3;

            this.btnKullaniciEkle.BackColor = System.Drawing.Color.FromArgb(0, 150, 90);
            this.btnKullaniciEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKullaniciEkle.FlatAppearance.BorderSize = 0;
            this.btnKullaniciEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullaniciEkle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKullaniciEkle.ForeColor = System.Drawing.Color.White;
            this.btnKullaniciEkle.Location = new System.Drawing.Point(20, 305);
            this.btnKullaniciEkle.Name = "btnKullaniciEkle";
            this.btnKullaniciEkle.Size = new System.Drawing.Size(240, 46);
            this.btnKullaniciEkle.TabIndex = 4;
            this.btnKullaniciEkle.Text = "Kullanıcıyı Ekle";
            this.btnKullaniciEkle.UseVisualStyleBackColor = false;
            this.btnKullaniciEkle.Click += new System.EventHandler(this.KullaniciEkle_Click);

            this.tabPdf.BackColor = System.Drawing.Color.White;
            this.tabPdf.Controls.Add(this.btnPdfRapor);
            this.tabPdf.Controls.Add(this.lblPdfBilgi);
            this.tabPdf.Location = new System.Drawing.Point(4, 36);
            this.tabPdf.Name = "tabPdf";
            this.tabPdf.Size = new System.Drawing.Size(1092, 605);
            this.tabPdf.TabIndex = 5;
            this.tabPdf.Text = "PDF Rapor Al";

            this.lblPdfBilgi.AutoSize = true;
            this.lblPdfBilgi.Location = new System.Drawing.Point(20, 25);
            this.lblPdfBilgi.Name = "lblPdfBilgi";
            this.lblPdfBilgi.Text = "Sistemdeki tüm sipariş ve stok verileri PDF olarak masaüstüne kaydedilir.";

            this.btnPdfRapor.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnPdfRapor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPdfRapor.FlatAppearance.BorderSize = 0;
            this.btnPdfRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdfRapor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPdfRapor.ForeColor = System.Drawing.Color.White;
            this.btnPdfRapor.Location = new System.Drawing.Point(20, 65);
            this.btnPdfRapor.Name = "btnPdfRapor";
            this.btnPdfRapor.Size = new System.Drawing.Size(250, 50);
            this.btnPdfRapor.TabIndex = 0;
            this.btnPdfRapor.Text = "PDF Rapor Oluştur";
            this.btnPdfRapor.UseVisualStyleBackColor = false;
            this.btnPdfRapor.Click += new System.EventHandler(this.PdfRapor_Click);

            this.tabAyarlar.BackColor = System.Drawing.Color.White;
            this.tabAyarlar.Controls.Add(this.btnProfilGuncelle);
            this.tabAyarlar.Controls.Add(this.txtAyarSifreTekrar);
            this.tabAyarlar.Controls.Add(this.lblAyarSifreTekrar);
            this.tabAyarlar.Controls.Add(this.txtAyarSifre);
            this.tabAyarlar.Controls.Add(this.lblAyarSifre);
            this.tabAyarlar.Controls.Add(this.txtAyarAd);
            this.tabAyarlar.Controls.Add(this.lblAyarAd);
            this.tabAyarlar.Location = new System.Drawing.Point(4, 36);
            this.tabAyarlar.Name = "tabAyarlar";
            this.tabAyarlar.Size = new System.Drawing.Size(1092, 605);
            this.tabAyarlar.TabIndex = 6;
            this.tabAyarlar.Text = "Ayarlar (Profil Düzenle)";

            this.lblAyarAd.AutoSize = true;
            this.lblAyarAd.Location = new System.Drawing.Point(20, 20);
            this.lblAyarAd.Name = "lblAyarAd";
            this.lblAyarAd.Text = "Ad Soyad:";

            this.txtAyarAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAyarAd.Location = new System.Drawing.Point(20, 43);
            this.txtAyarAd.Name = "txtAyarAd";
            this.txtAyarAd.Size = new System.Drawing.Size(320, 25);
            this.txtAyarAd.TabIndex = 0;

            this.lblAyarSifre.AutoSize = true;
            this.lblAyarSifre.Location = new System.Drawing.Point(20, 90);
            this.lblAyarSifre.Name = "lblAyarSifre";
            this.lblAyarSifre.Text = "Yeni Şifre:";

            this.txtAyarSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAyarSifre.Location = new System.Drawing.Point(20, 113);
            this.txtAyarSifre.Name = "txtAyarSifre";
            this.txtAyarSifre.Size = new System.Drawing.Size(320, 25);
            this.txtAyarSifre.TabIndex = 1;

            this.lblAyarSifreTekrar.AutoSize = true;
            this.lblAyarSifreTekrar.Location = new System.Drawing.Point(20, 160);
            this.lblAyarSifreTekrar.Name = "lblAyarSifreTekrar";
            this.lblAyarSifreTekrar.Text = "Yeni Şifre (Tekrar):";

            this.txtAyarSifreTekrar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAyarSifreTekrar.Location = new System.Drawing.Point(20, 183);
            this.txtAyarSifreTekrar.Name = "txtAyarSifreTekrar";
            this.txtAyarSifreTekrar.Size = new System.Drawing.Size(320, 25);
            this.txtAyarSifreTekrar.TabIndex = 2;

            this.btnProfilGuncelle.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnProfilGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfilGuncelle.FlatAppearance.BorderSize = 0;
            this.btnProfilGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfilGuncelle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnProfilGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnProfilGuncelle.Location = new System.Drawing.Point(20, 235);
            this.btnProfilGuncelle.Name = "btnProfilGuncelle";
            this.btnProfilGuncelle.Size = new System.Drawing.Size(240, 46);
            this.btnProfilGuncelle.TabIndex = 3;
            this.btnProfilGuncelle.Text = "Bilgilerimi Güncelle";
            this.btnProfilGuncelle.UseVisualStyleBackColor = false;
            this.btnProfilGuncelle.Click += new System.EventHandler(this.ProfilGuncelle_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FormAna";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Print Takip - Ana Panel";

            ((System.ComponentModel.ISupportInitialize)(this.dgvStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumSiparisler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparislerim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStokMiktar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
            this.pnlStokAlt.ResumeLayout(false);
            this.pnlStokAlt.PerformLayout();
            this.pnlSiparisAlt.ResumeLayout(false);
            this.pnlSiparisAlt.PerformLayout();
            this.pnlSiparislerimUst.ResumeLayout(false);
            this.tabAyarlar.ResumeLayout(false);
            this.tabAyarlar.PerformLayout();
            this.tabPdf.ResumeLayout(false);
            this.tabPdf.PerformLayout();
            this.tabKullaniciEkle.ResumeLayout(false);
            this.tabKullaniciEkle.PerformLayout();
            this.tabStok.ResumeLayout(false);
            this.tabTumSiparisler.ResumeLayout(false);
            this.tabSiparislerim.ResumeLayout(false);
            this.tabSiparisVer.ResumeLayout(false);
            this.tabSiparisVer.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.TabControl tabControl1;

        private System.Windows.Forms.TabPage tabSiparisVer;
        private System.Windows.Forms.Label lblDosya;
        private System.Windows.Forms.TextBox txtDosyaYolu;
        private System.Windows.Forms.Button btnDosyaSec;
        private System.Windows.Forms.Label lblFilament;
        private System.Windows.Forms.ComboBox cmbFilament;
        private System.Windows.Forms.Label lblRenk;
        private System.Windows.Forms.ComboBox cmbRenk;
        private System.Windows.Forms.Label lblKatman;
        private System.Windows.Forms.ComboBox cmbKatman;
        private System.Windows.Forms.Label lblDoluluk;
        private System.Windows.Forms.ComboBox cmbDoluluk;
        private System.Windows.Forms.Label lblDestek;
        private System.Windows.Forms.ComboBox cmbDestek;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.NumericUpDown nudAdet;
        private System.Windows.Forms.Label lblNot;
        private System.Windows.Forms.TextBox txtBaskiNot;
        private System.Windows.Forms.Button btnSiparisVer;
        private System.Windows.Forms.Label lblTahminBilgi;

        private System.Windows.Forms.TabPage tabSiparislerim;
        private System.Windows.Forms.DataGridView dgvSiparislerim;
        private System.Windows.Forms.Panel pnlSiparislerimUst;
        private System.Windows.Forms.Button btnSiparislerimYenile;

        private System.Windows.Forms.TabPage tabTumSiparisler;
        private System.Windows.Forms.DataGridView dgvTumSiparisler;
        private System.Windows.Forms.Panel pnlSiparisAlt;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Button btnDurumGuncelle;
        private System.Windows.Forms.Button btnTumYenile;
        private System.Windows.Forms.Label lblStokNot;

        private System.Windows.Forms.TabPage tabStok;
        private System.Windows.Forms.DataGridView dgvStok;
        private System.Windows.Forms.Panel pnlStokAlt;
        private System.Windows.Forms.Label lblStokTur;
        private System.Windows.Forms.ComboBox cmbStokTur;
        private System.Windows.Forms.Label lblStokRenk;
        private System.Windows.Forms.ComboBox cmbStokRenk;
        private System.Windows.Forms.Label lblStokMiktar;
        private System.Windows.Forms.NumericUpDown nudStokMiktar;
        private System.Windows.Forms.Button btnStokKaydet;
        private System.Windows.Forms.Button btnStokSil;
        private System.Windows.Forms.Button btnStokYenile;

        private System.Windows.Forms.TabPage tabKullaniciEkle;
        private System.Windows.Forms.Label lblYeniAd;
        private System.Windows.Forms.TextBox txtYeniAd;
        private System.Windows.Forms.Label lblYeniMail;
        private System.Windows.Forms.TextBox txtYeniMail;
        private System.Windows.Forms.Label lblYeniSifre;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Label lblYeniYetki;
        private System.Windows.Forms.ComboBox cmbYeniYetki;
        private System.Windows.Forms.Button btnKullaniciEkle;

        private System.Windows.Forms.TabPage tabPdf;
        private System.Windows.Forms.Label lblPdfBilgi;
        private System.Windows.Forms.Button btnPdfRapor;

        private System.Windows.Forms.TabPage tabAyarlar;
        private System.Windows.Forms.Label lblAyarAd;
        private System.Windows.Forms.TextBox txtAyarAd;
        private System.Windows.Forms.Label lblAyarSifre;
        private System.Windows.Forms.TextBox txtAyarSifre;
        private System.Windows.Forms.Label lblAyarSifreTekrar;
        private System.Windows.Forms.TextBox txtAyarSifreTekrar;
        private System.Windows.Forms.Button btnProfilGuncelle;
    }
}
