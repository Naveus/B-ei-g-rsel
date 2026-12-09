using System;
using System.Data.OleDb;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintTakip
{
    public partial class Form1 : Form
    {
        private sealed record LoggedInUser(int Id, string FullName, string Role);

        public Form1()
        {
            InitializeComponent();

            PlaceholderYardimci.Ekle(girisMail, "E-posta adresinizi girin...", false);
            PlaceholderYardimci.Ekle(girisSifre, "Şifrenizi girin...", true);

            this.Shown += delegate
            {
                this.ActiveControl = girisButon;
                _ = Veritabani.GetConnectionStringAsync();
            };
        }

        private async void girisButon_Click(object sender, EventArgs e)
        {
            string mail = PlaceholderYardimci.Deger(girisMail).Trim();
            string sifre = PlaceholderYardimci.Deger(girisSifre);

            if (mail.Length == 0 || sifre.Length == 0)
            {
                MessageBox.Show("Lütfen e-posta ve şifre alanlarını doldurun.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusy(true);
            try
            {
                string connectionString = await Veritabani.GetConnectionStringAsync();
                LoggedInUser? user = await Task.Run(() => Authenticate(connectionString, mail, sifre));

                if (user == null)
                {
                    MessageBox.Show("E-posta veya şifre hatalı!", "Giriş Başarısız",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                FormAna ana = new FormAna(user.Role, user.Id, user.FullName);
                this.Hide();
                ana.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static LoggedInUser? Authenticate(string connectionString, string mail, string sifre)
        {
            using OleDbConnection con = new OleDbConnection(connectionString);
            con.Open();

            int id;
            string adSoyad;
            string yetki;
            string kayitliSifre;

            using (OleDbCommand cmd = new OleDbCommand(
                "SELECT KullaniciID, AdSoyad, Yetki, Sifre FROM Kullanicilar WHERE Eposta = ?", con))
            {
                cmd.Parameters.AddWithValue("?", mail);
                using OleDbDataReader dr = cmd.ExecuteReader();
                if (!dr.Read()) return null;

                id = Convert.ToInt32(dr["KullaniciID"]);
                adSoyad = Convert.ToString(dr["AdSoyad"]) ?? "";
                yetki = Convert.ToString(dr["Yetki"]) ?? "";
                kayitliSifre = Convert.ToString(dr["Sifre"]) ?? "";
            }

            if (!Veritabani.SifreDogrula(sifre, kayitliSifre)) return null;

            if (Veritabani.DuzMetinParolaMi(kayitliSifre))
            {
                using OleDbCommand guncelle = new OleDbCommand(
                    "UPDATE Kullanicilar SET Sifre = ? WHERE KullaniciID = ?", con);
                guncelle.Parameters.AddWithValue("?", Veritabani.SifreHashle(sifre));
                guncelle.Parameters.AddWithValue("?", id);
                guncelle.ExecuteNonQuery();
            }

            return new LoggedInUser(id, adSoyad, yetki);
        }

        private void SetBusy(bool busy)
        {
            girisButon.Enabled = !busy;
            kayitButon.Enabled = !busy;
            this.UseWaitCursor = busy;
        }

        private void kayitButon_Click(object sender, EventArgs e)
        {
            try
            {
                Form2 kayit = new Form2(this);
                this.Hide();
                kayit.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sayfası açılamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public static class PlaceholderYardimci
    {
        public static void Ekle(TextBox tb, string metin, bool sifre)
        {
            tb.Tag = metin;
            Goster(tb, sifre);

            tb.Enter += delegate
            {
                if (BosMu(tb))
                {
                    tb.Text = "";
                    tb.ForeColor = SystemColors.WindowText;
                    if (sifre) tb.UseSystemPasswordChar = true;
                }
            };

            tb.Leave += delegate
            {
                if (tb.Text.Length == 0) Goster(tb, sifre);
            };
        }

        public static void Goster(TextBox tb, bool sifre)
        {
            if (sifre) tb.UseSystemPasswordChar = false;
            tb.ForeColor = Color.Gray;
            tb.Text = Convert.ToString(tb.Tag);
        }

        public static bool BosMu(TextBox tb)
        {
            return tb.ForeColor == Color.Gray && tb.Text == Convert.ToString(tb.Tag);
        }

        public static string Deger(TextBox tb)
        {
            return BosMu(tb) ? "" : tb.Text;
        }
    }
}
