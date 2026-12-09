namespace PrintTakip
{
    partial class Form1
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
            pnlBaslik = new Panel();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            lblMail = new Label();
            girisMail = new TextBox();
            lblSifre = new Label();
            girisSifre = new TextBox();
            girisButon = new Button();
            kayitButon = new Button();
            pnlBaslik.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBaslik
            // 
            pnlBaslik.BackColor = Color.FromArgb(40, 60, 90);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(400, 120);
            pnlBaslik.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Font = new Font("Segoe UI", 9F);
            lblAltBaslik.ForeColor = Color.FromArgb(190, 205, 225);
            lblAltBaslik.Location = new Point(0, 76);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(400, 24);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "by Burak Özdemir";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(0, 22);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 50);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "PRINT TAKİP";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMail.ForeColor = Color.FromArgb(40, 60, 90);
            lblMail.Location = new Point(45, 150);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(70, 20);
            lblMail.TabIndex = 1;
            lblMail.Text = "E-POSTA";
            // 
            // girisMail
            // 
            girisMail.BorderStyle = BorderStyle.FixedSingle;
            girisMail.Font = new Font("Segoe UI", 12F);
            girisMail.Location = new Point(45, 172);
            girisMail.Name = "girisMail";
            girisMail.Size = new Size(310, 34);
            girisMail.TabIndex = 2;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(40, 60, 90);
            lblSifre.Location = new Point(45, 220);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(48, 20);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "ŞİFRE";
            // 
            // girisSifre
            // 
            girisSifre.BorderStyle = BorderStyle.FixedSingle;
            girisSifre.Font = new Font("Segoe UI", 12F);
            girisSifre.Location = new Point(45, 242);
            girisSifre.Name = "girisSifre";
            girisSifre.Size = new Size(310, 34);
            girisSifre.TabIndex = 4;
            girisSifre.UseSystemPasswordChar = true;
            // 
            // girisButon
            // 
            girisButon.BackColor = Color.FromArgb(0, 120, 212);
            girisButon.Cursor = Cursors.Hand;
            girisButon.FlatAppearance.BorderSize = 0;
            girisButon.FlatStyle = FlatStyle.Flat;
            girisButon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            girisButon.ForeColor = Color.White;
            girisButon.Location = new Point(45, 300);
            girisButon.Name = "girisButon";
            girisButon.Size = new Size(310, 44);
            girisButon.TabIndex = 5;
            girisButon.Text = "Giriş Yap";
            girisButon.UseVisualStyleBackColor = false;
            girisButon.Click += girisButon_Click;
            // 
            // kayitButon
            // 
            kayitButon.BackColor = Color.White;
            kayitButon.Cursor = Cursors.Hand;
            kayitButon.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 212);
            kayitButon.FlatStyle = FlatStyle.Flat;
            kayitButon.Font = new Font("Segoe UI", 10F);
            kayitButon.ForeColor = Color.FromArgb(0, 120, 212);
            kayitButon.Location = new Point(45, 356);
            kayitButon.Name = "kayitButon";
            kayitButon.Size = new Size(310, 40);
            kayitButon.TabIndex = 6;
            kayitButon.Text = "Kayıt Sayfası";
            kayitButon.UseVisualStyleBackColor = false;
            kayitButon.Click += kayitButon_Click;
            // 
            // Form1
            // 
            AcceptButton = girisButon;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(400, 430);
            Controls.Add(kayitButon);
            Controls.Add(girisButon);
            Controls.Add(girisSifre);
            Controls.Add(lblSifre);
            Controls.Add(girisMail);
            Controls.Add(lblMail);
            Controls.Add(pnlBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Print Takip - Giriş";
            pnlBaslik.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblMail;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox girisMail;
        private System.Windows.Forms.TextBox girisSifre;
        private System.Windows.Forms.Button girisButon;
        private System.Windows.Forms.Button kayitButon;
    }
}
