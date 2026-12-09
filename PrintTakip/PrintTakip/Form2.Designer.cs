namespace PrintTakip
{
    partial class Form2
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
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.kayitAdSoyad = new System.Windows.Forms.TextBox();
            this.lblMail = new System.Windows.Forms.Label();
            this.kayitMail = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.kayitSifre = new System.Windows.Forms.TextBox();
            this.kayitOnayButon = new System.Windows.Forms.Button();
            this.kayitGeriButon = new System.Windows.Forms.Button();
            this.pnlBaslik.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new System.Drawing.Size(400, 80);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(400, 50);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "KAYIT OL";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.lblAd.Location = new System.Drawing.Point(45, 105);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(65, 15);
            this.lblAd.TabIndex = 1;
            this.lblAd.Text = "AD SOYAD";
            // 
            // kayitAdSoyad
            // 
            this.kayitAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kayitAdSoyad.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.kayitAdSoyad.Location = new System.Drawing.Point(45, 127);
            this.kayitAdSoyad.Name = "kayitAdSoyad";
            this.kayitAdSoyad.Size = new System.Drawing.Size(310, 29);
            this.kayitAdSoyad.TabIndex = 2;
            // 
            // lblMail
            // 
            this.lblMail.AutoSize = true;
            this.lblMail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMail.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.lblMail.Location = new System.Drawing.Point(45, 175);
            this.lblMail.Name = "lblMail";
            this.lblMail.Size = new System.Drawing.Size(60, 15);
            this.lblMail.TabIndex = 3;
            this.lblMail.Text = "E-POSTA";
            // 
            // kayitMail
            // 
            this.kayitMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kayitMail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.kayitMail.Location = new System.Drawing.Point(45, 197);
            this.kayitMail.Name = "kayitMail";
            this.kayitMail.Size = new System.Drawing.Size(310, 29);
            this.kayitMail.TabIndex = 4;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
            this.lblSifre.Location = new System.Drawing.Point(45, 245);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(40, 15);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "ŞİFRE";
            // 
            // kayitSifre
            // 
            this.kayitSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kayitSifre.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.kayitSifre.Location = new System.Drawing.Point(45, 267);
            this.kayitSifre.Name = "kayitSifre";
            this.kayitSifre.Size = new System.Drawing.Size(310, 29);
            this.kayitSifre.TabIndex = 6;
            this.kayitSifre.UseSystemPasswordChar = true;
            // 
            // kayitOnayButon
            // 
            this.kayitOnayButon.BackColor = System.Drawing.Color.FromArgb(0, 150, 90);
            this.kayitOnayButon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.kayitOnayButon.FlatAppearance.BorderSize = 0;
            this.kayitOnayButon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.kayitOnayButon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.kayitOnayButon.ForeColor = System.Drawing.Color.White;
            this.kayitOnayButon.Location = new System.Drawing.Point(45, 325);
            this.kayitOnayButon.Name = "kayitOnayButon";
            this.kayitOnayButon.Size = new System.Drawing.Size(310, 44);
            this.kayitOnayButon.TabIndex = 7;
            this.kayitOnayButon.Text = "Kaydı Tamamla";
            this.kayitOnayButon.UseVisualStyleBackColor = false;
            this.kayitOnayButon.Click += new System.EventHandler(this.kayitOnayButon_Click);
            // 
            // kayitGeriButon
            // 
            this.kayitGeriButon.BackColor = System.Drawing.Color.White;
            this.kayitGeriButon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.kayitGeriButon.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.kayitGeriButon.FlatAppearance.BorderSize = 1;
            this.kayitGeriButon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.kayitGeriButon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.kayitGeriButon.ForeColor = System.Drawing.Color.DimGray;
            this.kayitGeriButon.Location = new System.Drawing.Point(45, 380);
            this.kayitGeriButon.Name = "kayitGeriButon";
            this.kayitGeriButon.Size = new System.Drawing.Size(310, 38);
            this.kayitGeriButon.TabIndex = 8;
            this.kayitGeriButon.Text = "Girişe Dön";
            this.kayitGeriButon.UseVisualStyleBackColor = false;
            this.kayitGeriButon.Click += new System.EventHandler(this.kayitGeriButon_Click);
            // 
            // Form2
            // 
            this.AcceptButton = this.kayitOnayButon;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(400, 440);
            this.Controls.Add(this.kayitGeriButon);
            this.Controls.Add(this.kayitOnayButon);
            this.Controls.Add(this.kayitSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.kayitMail);
            this.Controls.Add(this.lblMail);
            this.Controls.Add(this.kayitAdSoyad);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.pnlBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Print Takip - Kayıt Ol";
            this.pnlBaslik.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblMail;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox kayitAdSoyad;
        private System.Windows.Forms.TextBox kayitMail;
        private System.Windows.Forms.TextBox kayitSifre;
        private System.Windows.Forms.Button kayitOnayButon;
        private System.Windows.Forms.Button kayitGeriButon;
    }
}
