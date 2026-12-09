using System;
using System.Data.OleDb;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintTakip
{
    public partial class Form2 : Form
    {
        private const string VarsayilanYetki = "Musteri";

        private readonly Form1 girisFormu;

        public Form2(Form1 giris)
        {
            girisFormu = giris;
            InitializeComponent();

            PlaceholderYardimci.Ekle(kayitAdSoyad, "Adınızı ve soyadınızı girin...", false);
            PlaceholderYardimci.Ekle(kayitMail, "E-posta adresinizi girin...", false);
            PlaceholderYardimci.Ekle(kayitSifre, "Şifrenizi girin...", true);

            this.Shown += delegate { this.ActiveControl = kayitOnayButon; };

            this.FormClosed += delegate
            {
                if (girisFormu != null && !girisFormu.IsDisposed) girisFormu.Show();
            };
        }

        private void kayitGeriButon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void kayitOnayButon_Click(object sender, EventArgs e)
        {
            string adSoyad = PlaceholderYardimci.Deger(kayitAdSoyad).Trim();
            string mail = PlaceholderYardimci.Deger(kayitMail).Trim();
            string sifre = PlaceholderYardimci.Deger(kayitSifre);

            if (adSoyad.Length == 0 || mail.Length == 0 || sifre.Length == 0)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!mail.Contains("@") || !mail.Contains(".") || mail.Contains(" "))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusy(true);
            try
            {
                string connectionString = await Veritabani.GetConnectionStringAsync();
                bool registered = await Task.Run(() => RegisterUser(connectionString, adSoyad, mail, sifre));

                if (!registered)
                {
                    MessageBox.Show("Bu e-posta adresi zaten kayıtlı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
        }

        private static bool RegisterUser(string connectionString, string adSoyad, string mail, string sifre)
        {
            using OleDbConnection con = new OleDbConnection(connectionString);
            con.Open();

            using (OleDbCommand kontrol = new OleDbCommand(
                "SELECT COUNT(*) FROM Kullanicilar WHERE Eposta = ?", con))
            {
                kontrol.Parameters.AddWithValue("?", mail);
                if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0) return false;
            }

            using (OleDbCommand ekle = new OleDbCommand(
                "INSERT INTO Kullanicilar (AdSoyad, Eposta, Sifre, Yetki) VALUES (?, ?, ?, ?)", con))
            {
                ekle.Parameters.AddWithValue("?", adSoyad);
                ekle.Parameters.AddWithValue("?", mail);
                ekle.Parameters.AddWithValue("?", Veritabani.SifreHashle(sifre));
                ekle.Parameters.AddWithValue("?", VarsayilanYetki);
                ekle.ExecuteNonQuery();
            }

            return true;
        }

        private void SetBusy(bool busy)
        {
            kayitOnayButon.Enabled = !busy;
            kayitGeriButon.Enabled = !busy;
            this.UseWaitCursor = busy;
        }
    }
}
