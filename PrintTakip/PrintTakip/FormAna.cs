using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintTakip
{
    public partial class FormAna : Form
    {
        private const double GramFiyat = 1.5;
        private const double GramSaat = 12.0;

        private readonly string yetki;
        private readonly int kullaniciId;
        private string adSoyad;
        private readonly bool adminMi;

        private static readonly string[] FilamentListesi = { "PLA", "PETG", "ABS", "TPU", "ASA", "Naylon" };
        private static readonly string[] RenkListesi = { "Siyah", "Beyaz", "Kırmızı", "Mavi", "Yeşil", "Sarı", "Turuncu", "Gri" };

        public FormAna(string yetki, int kullaniciId, string adSoyad)
        {
            this.yetki = yetki;
            this.kullaniciId = kullaniciId;
            this.adSoyad = adSoyad;
            this.adminMi = string.Equals(yetki, "Admin", StringComparison.OrdinalIgnoreCase);

            InitializeComponent();
            VerileriHazirla();

            if (!adminMi)
            {
                tabControl1.TabPages.Remove(tabTumSiparisler);
                tabControl1.TabPages.Remove(tabStok);
                tabControl1.TabPages.Remove(tabKullaniciEkle);
                tabControl1.TabPages.Remove(tabPdf);
            }

            HosgeldinGuncelle();
            txtAyarAd.Text = adSoyad;

            this.Shown += async delegate { await SekmeYenileAsync(); };
            this.FormClosed += delegate { Application.Exit(); };
        }

        private void VerileriHazirla()
        {
            cmbFilament.Items.AddRange(FilamentListesi);
            cmbFilament.SelectedIndex = 0;
            cmbRenk.Items.AddRange(RenkListesi);
            cmbRenk.SelectedIndex = 0;
            cmbKatman.Items.AddRange(new object[] { "0.1 mm (Yüksek Detay)", "0.2 mm (Standart)", "0.3 mm (Hızlı)" });
            cmbKatman.SelectedIndex = 1;
            cmbDoluluk.Items.AddRange(new object[] { "%10", "%20", "%50", "%100" });
            cmbDoluluk.SelectedIndex = 1;
            cmbDestek.Items.AddRange(new object[] { "Yok", "Var" });
            cmbDestek.SelectedIndex = 0;

            cmbDurum.Items.AddRange(new object[] { "Beklemede", "Basılıyor", "Tamamlandı" });
            cmbDurum.SelectedIndex = 0;

            cmbStokTur.Items.AddRange(FilamentListesi);
            cmbStokRenk.Items.AddRange(RenkListesi);

            cmbYeniYetki.Items.AddRange(new object[] { "Musteri", "Admin" });
            cmbYeniYetki.SelectedIndex = 0;

            PlaceholderYardimci.Ekle(txtBaskiNot, "Özel isteklerinizi yazabilirsiniz...", false);
            PlaceholderYardimci.Ekle(txtYeniAd, "Adı ve soyadı girin...", false);
            PlaceholderYardimci.Ekle(txtYeniMail, "E-posta adresini girin...", false);
            PlaceholderYardimci.Ekle(txtYeniSifre, "Şifre girin...", true);
            PlaceholderYardimci.Ekle(txtAyarSifre, "Değiştirmek istemiyorsanız boş bırakın...", true);
            PlaceholderYardimci.Ekle(txtAyarSifreTekrar, "Yeni şifreyi tekrar girin...", true);

            GridAyarla(dgvSiparislerim);
            GridAyarla(dgvTumSiparisler);
            GridAyarla(dgvStok);
        }

        private void GridAyarla(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 60, 90);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 60, 90);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 34;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 252);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 212);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.RowTemplate.Height = 28;
        }

        private void HosgeldinGuncelle()
        {
            lblHosgeldin.Text = "Hoş geldiniz, " + adSoyad + "  (" + yetki + ")";
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private DataTable Tablo(string sql, params object[] prm)
        {
            DataTable dt = new DataTable();
            using (OleDbConnection con = new OleDbConnection(Veritabani.BaglantiCumlesi))
            using (OleDbCommand cmd = new OleDbCommand(sql, con))
            {
                foreach (object p in prm) cmd.Parameters.AddWithValue("?", p);
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private async Task SekmeYenileAsync()
        {
            try
            {
                TabPage s = tabControl1.SelectedTab;
                if (s == tabSiparislerim)
                {
                    DataTable tablo = await Task.Run(() => Tablo(
                        "SELECT SiparisID, SiparisTarihi, DosyaYolu, FilementTuru, Renk, BaskiAyarlari, Adet, TahminiSure, Maliyet, Durum " +
                        "FROM Siparisler WHERE MusteriID = ? ORDER BY SiparisID DESC", kullaniciId));
                    if (!IsDisposed) dgvSiparislerim.DataSource = tablo;
                }
                else if (s == tabTumSiparisler)
                {
                    DataTable tablo = await Task.Run(() => Tablo(
                        "SELECT s.SiparisID, k.AdSoyad AS Musteri, s.SiparisTarihi, s.FilementTuru, s.Renk, s.BaskiAyarlari, " +
                        "s.Adet, s.TahminiSure, s.Maliyet, s.Durum, s.DosyaYolu " +
                        "FROM Siparisler AS s LEFT JOIN Kullanicilar AS k ON s.MusteriID = k.KullaniciID " +
                        "ORDER BY s.SiparisID DESC"));
                    if (!IsDisposed) dgvTumSiparisler.DataSource = tablo;
                }
                else if (s == tabStok)
                {
                    DataTable tablo = await Task.Run(() => Tablo(
                        "SELECT StokID, FilementTuru, Renk, KalanMiktar_Gram FROM Stoklar ORDER BY FilementTuru, Renk"));
                    if (!IsDisposed) dgvStok.DataSource = tablo;
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed) Hata("Veriler yüklenirken hata oluştu:", ex);
            }
        }

        private int Calistir(string sql, params object[] prm)
        {
            using (OleDbConnection con = new OleDbConnection(Veritabani.BaglantiCumlesi))
            using (OleDbCommand cmd = new OleDbCommand(sql, con))
            {
                foreach (object p in prm) cmd.Parameters.AddWithValue("?", p);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private object Tek(string sql, params object[] prm)
        {
            using (OleDbConnection con = new OleDbConnection(Veritabani.BaglantiCumlesi))
            using (OleDbCommand cmd = new OleDbCommand(sql, con))
            {
                foreach (object p in prm) cmd.Parameters.AddWithValue("?", p);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        private static double Sayi(object o)
        {
            if (o == null || o == DBNull.Value) return 0;
            try { return Convert.ToDouble(o); }
            catch
            {
                double d;
                if (double.TryParse(Convert.ToString(o), out d)) return d;
                return 0;
            }
        }

        private static DateTime SimdiSaniye()
        {
            DateTime d = DateTime.Now;
            return d.AddTicks(-(d.Ticks % TimeSpan.TicksPerSecond));
        }

        private void Hata(string baslik, Exception ex)
        {
            MessageBox.Show(baslik + "\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SekmeYenile();
        }

        private void SekmeYenile()
        {
            try
            {
                TabPage s = tabControl1.SelectedTab;
                if (s == tabSiparislerim) SiparislerimYukle();
                else if (s == tabTumSiparisler) TumSiparisleriYukle();
                else if (s == tabStok) StoklariYukle();
            }
            catch (Exception ex)
            {
                Hata("Veriler yüklenirken hata oluştu:", ex);
            }
        }

        private void btnDosyaSec_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "3D Model Dosyası Seçin";
                    ofd.Filter = "3D Model Dosyaları (*.stl;*.obj)|*.stl;*.obj";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        txtDosyaYolu.Text = ofd.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                Hata("Dosya seçilirken hata oluştu:", ex);
            }
        }

        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            try
            {
                string yol = txtDosyaYolu.Text.Trim();
                if (yol.Length == 0 || !File.Exists(yol))
                {
                    MessageBox.Show("Lütfen geçerli bir 3D model dosyası seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string uzanti = Path.GetExtension(yol).ToLowerInvariant();
                if (uzanti != ".stl" && uzanti != ".obj")
                {
                    MessageBox.Show("Sadece .stl veya .obj dosyaları kabul edilir.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tur = cmbFilament.Text;
                string renk = cmbRenk.Text;
                int adet = (int)nudAdet.Value;

                string baski = "Katman: " + cmbKatman.Text + " | Doluluk: " + cmbDoluluk.Text + " | Destek: " + cmbDestek.Text;
                string not = PlaceholderYardimci.Deger(txtBaskiNot).Trim();
                if (not.Length > 0) baski += " | Not: " + not;

                double dosyaKb = new FileInfo(yol).Length / 1024.0;
                double birimGram = Math.Max(10.0, Math.Min(500.0, dosyaKb / 20.0));
                double toplamGram = birimGram * adet;
                double sure = Math.Round(toplamGram / GramSaat, 1);
                double maliyet = Math.Round(toplamGram * GramFiyat, 2);

                object kalan = Tek("SELECT KalanMiktar_Gram FROM Stoklar WHERE FilementTuru = ? AND Renk = ?", tur, renk);
                if (kalan == null || kalan == DBNull.Value)
                {
                    if (MessageBox.Show("Seçtiğiniz filament/renk stok kayıtlarında bulunmuyor.\nYine de sipariş vermek istiyor musunuz?",
                        "Stok Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                }
                else if (Sayi(kalan) < toplamGram)
                {
                    if (MessageBox.Show("Stok yetersiz olabilir (kalan: " + Sayi(kalan).ToString("0") + " g, tahmini ihtiyaç: " +
                        toplamGram.ToString("0") + " g).\nYine de sipariş vermek istiyor musunuz?",
                        "Stok Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                }

                Calistir("INSERT INTO Siparisler (MusteriID, SiparisTarihi, DosyaYolu, FilementTuru, Renk, BaskiAyarlari, Adet, TahminiSure, Maliyet, Durum) " +
                         "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
                         kullaniciId, SimdiSaniye(), yol, tur, renk, baski, adet, sure, maliyet, "Beklemede");

                MessageBox.Show("Siparişiniz alındı!\nDurum: Beklemede\nTahmini süre: " + sure.ToString("0.0") +
                    " saat\nTahmini maliyet: " + maliyet.ToString("0.00") + " TL",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtDosyaYolu.Text = "";
                nudAdet.Value = 1;
                PlaceholderYardimci.Goster(txtBaskiNot, false);
            }
            catch (Exception ex)
            {
                Hata("Sipariş kaydedilirken hata oluştu:", ex);
            }
        }

        private void btnSiparislerimYenile_Click(object sender, EventArgs e)
        {
            try { SiparislerimYukle(); }
            catch (Exception ex) { Hata("Siparişler yüklenemedi:", ex); }
        }

        private void SiparislerimYukle()
        {
            dgvSiparislerim.DataSource = Tablo(
                "SELECT SiparisID, SiparisTarihi, DosyaYolu, FilementTuru, Renk, BaskiAyarlari, Adet, TahminiSure, Maliyet, Durum " +
                "FROM Siparisler WHERE MusteriID = ? ORDER BY SiparisID DESC", kullaniciId);
        }

        private void btnTumYenile_Click(object sender, EventArgs e)
        {
            try { TumSiparisleriYukle(); }
            catch (Exception ex) { Hata("Siparişler yüklenemedi:", ex); }
        }

        private void TumSiparisleriYukle()
        {
            dgvTumSiparisler.DataSource = Tablo(
                "SELECT s.SiparisID, k.AdSoyad AS Musteri, s.SiparisTarihi, s.FilementTuru, s.Renk, s.BaskiAyarlari, " +
                "s.Adet, s.TahminiSure, s.Maliyet, s.Durum, s.DosyaYolu " +
                "FROM Siparisler AS s LEFT JOIN Kullanicilar AS k ON s.MusteriID = k.KullaniciID " +
                "ORDER BY s.SiparisID DESC");
        }

        private void DurumGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!adminMi) return;

                if (dgvTumSiparisler.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen listeden bir sipariş seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int siparisId = Convert.ToInt32(dgvTumSiparisler.CurrentRow.Cells["SiparisID"].Value);
                string yeniDurum = cmbDurum.Text;

                DataTable eski = Tablo("SELECT Durum, Maliyet, FilementTuru, Renk FROM Siparisler WHERE SiparisID = ?", siparisId);
                if (eski.Rows.Count == 0)
                {
                    MessageBox.Show("Sipariş bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string eskiDurum = Convert.ToString(eski.Rows[0]["Durum"]);
                if (eskiDurum == yeniDurum)
                {
                    MessageBox.Show("Sipariş zaten bu durumda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (eskiDurum == "Tamamlandı")
                {
                    MessageBox.Show("Tamamlanan siparişin durumu geri alınamaz; stok hesabı bozulmasını önlemek için işlem iptal edildi.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Calistir("UPDATE Siparisler SET Durum = ? WHERE SiparisID = ?", yeniDurum, siparisId);

                string ek = "";
                if (yeniDurum == "Tamamlandı" && eskiDurum != "Tamamlandı")
                {
                    double gram = Math.Round(Sayi(eski.Rows[0]["Maliyet"]) / GramFiyat, 1);
                    string tur = Convert.ToString(eski.Rows[0]["FilementTuru"]);
                    string renk = Convert.ToString(eski.Rows[0]["Renk"]);
                    int etkilenen = Calistir(
                        "UPDATE Stoklar SET KalanMiktar_Gram = IIf(KalanMiktar_Gram - ? < 0, 0, KalanMiktar_Gram - ?) " +
                        "WHERE FilementTuru = ? AND Renk = ?", gram, gram, tur, renk);
                    if (etkilenen > 0) ek = "\nStoktan yaklaşık " + gram.ToString("0.0") + " g düşüldü.";
                    else ek = "\n(Bu filament/renk için stok kaydı yok, stok düşülmedi.)";
                }

                TumSiparisleriYukle();
                MessageBox.Show("Sipariş durumu güncellendi: " + yeniDurum + ek, "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Hata("Durum güncellenirken hata oluştu:", ex);
            }
        }

        private void StoklariYukle()
        {
            dgvStok.DataSource = Tablo("SELECT StokID, FilementTuru, Renk, KalanMiktar_Gram FROM Stoklar ORDER BY FilementTuru, Renk");
        }

        private void btnStokYenile_Click(object sender, EventArgs e)
        {
            try { StoklariYukle(); }
            catch (Exception ex) { Hata("Stoklar yüklenemedi:", ex); }
        }

        private void dgvStok_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvStok.CurrentRow == null) return;
                cmbStokTur.Text = Convert.ToString(dgvStok.CurrentRow.Cells["FilementTuru"].Value);
                cmbStokRenk.Text = Convert.ToString(dgvStok.CurrentRow.Cells["Renk"].Value);
                decimal m = Convert.ToDecimal(Sayi(dgvStok.CurrentRow.Cells["KalanMiktar_Gram"].Value));
                nudStokMiktar.Value = Math.Max(nudStokMiktar.Minimum, Math.Min(nudStokMiktar.Maximum, m));
            }
            catch { }
        }

        private void StokKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (!adminMi) return;

                string tur = cmbStokTur.Text.Trim();
                string renk = cmbStokRenk.Text.Trim();
                if (tur.Length == 0 || renk.Length == 0)
                {
                    MessageBox.Show("Filament türü ve renk boş olamaz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double miktar = (double)nudStokMiktar.Value;

                object id = Tek("SELECT StokID FROM Stoklar WHERE FilementTuru = ? AND Renk = ?", tur, renk);
                if (id != null && id != DBNull.Value)
                {
                    Calistir("UPDATE Stoklar SET KalanMiktar_Gram = ? WHERE StokID = ?", miktar, Convert.ToInt32(id));
                }
                else
                {
                    Calistir("INSERT INTO Stoklar (FilementTuru, Renk, KalanMiktar_Gram) VALUES (?, ?, ?)", tur, renk, miktar);
                }

                StoklariYukle();
                MessageBox.Show("Stok kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Hata("Stok kaydedilirken hata oluştu:", ex);
            }
        }

        private void StokSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!adminMi) return;

                if (dgvStok.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen silinecek stok satırını seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("Seçili stok kaydı silinsin mi?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                int id = Convert.ToInt32(dgvStok.CurrentRow.Cells["StokID"].Value);
                Calistir("DELETE FROM Stoklar WHERE StokID = ?", id);
                StoklariYukle();
            }
            catch (Exception ex)
            {
                Hata("Stok silinirken hata oluştu:", ex);
            }
        }

        private void KullaniciEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!adminMi)
                {
                    MessageBox.Show("Bu işlem için yetkiniz yok.", "Yetki Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string ad = PlaceholderYardimci.Deger(txtYeniAd).Trim();
                string mail = PlaceholderYardimci.Deger(txtYeniMail).Trim();
                string sifre = PlaceholderYardimci.Deger(txtYeniSifre);
                string yeniYetki = cmbYeniYetki.Text == "Admin" ? "Admin" : "Musteri";

                if (ad.Length == 0 || mail.Length == 0 || sifre.Length == 0)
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

                int sayi = Convert.ToInt32(Tek("SELECT COUNT(*) FROM Kullanicilar WHERE Eposta = ?", mail));
                if (sayi > 0)
                {
                    MessageBox.Show("Bu e-posta adresi zaten kayıtlı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Calistir("INSERT INTO Kullanicilar (AdSoyad, Eposta, Sifre, Yetki) VALUES (?, ?, ?, ?)",
                         ad, mail, Veritabani.SifreHashle(sifre), yeniYetki);

                MessageBox.Show("Kullanıcı eklendi (" + yeniYetki + ").", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                PlaceholderYardimci.Goster(txtYeniAd, false);
                PlaceholderYardimci.Goster(txtYeniMail, false);
                PlaceholderYardimci.Goster(txtYeniSifre, true);
                cmbYeniYetki.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Hata("Kullanıcı eklenirken hata oluştu:", ex);
            }
        }

        private static string Sutun(string s, int genislik)
        {
            if (s == null) s = "";
            s = s.Replace("\r", " ").Replace("\n", " ");
            if (s.Length > genislik) s = s.Substring(0, genislik - 1) + ".";
            return s.PadRight(genislik);
        }

        private void PdfRapor_Click(object sender, EventArgs e)
        {
            try
            {
                if (!adminMi)
                {
                    MessageBox.Show("Bu işlem için yetkiniz yok.", "Yetki Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataTable sip = Tablo(
                    "SELECT s.SiparisID, k.AdSoyad AS Musteri, s.SiparisTarihi, s.FilementTuru, s.Renk, s.Adet, " +
                    "s.TahminiSure, s.Maliyet, s.Durum, s.DosyaYolu " +
                    "FROM Siparisler AS s LEFT JOIN Kullanicilar AS k ON s.MusteriID = k.KullaniciID ORDER BY s.SiparisID");
                DataTable stok = Tablo(
                    "SELECT FilementTuru, Renk, KalanMiktar_Gram FROM Stoklar ORDER BY FilementTuru, Renk");

                int beklemede = 0, basiliyor = 0, tamam = 0;
                double toplamMaliyet = 0;
                foreach (DataRow r in sip.Rows)
                {
                    string d = Convert.ToString(r["Durum"]);
                    if (d == "Beklemede") beklemede++;
                    else if (d == "Basılıyor") basiliyor++;
                    else if (d == "Tamamlandı") tamam++;
                    toplamMaliyet += Sayi(r["Maliyet"]);
                }

                List<string> satir = new List<string>();
                satir.Add("Olusturulma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "   Raporu alan: " + adSoyad);
                satir.Add("");
                satir.Add("OZET");
                satir.Add("Toplam siparis : " + sip.Rows.Count);
                satir.Add("Beklemede      : " + beklemede);
                satir.Add("Basiliyor      : " + basiliyor);
                satir.Add("Tamamlandi     : " + tamam);
                satir.Add("Toplam maliyet : " + toplamMaliyet.ToString("0.00") + " TL");
                satir.Add("");
                satir.Add("SIPARISLER");
                satir.Add(Sutun("ID", 5) + Sutun("Tarih", 17) + Sutun("Musteri", 22) + Sutun("Filament", 10) +
                          Sutun("Renk", 10) + Sutun("Adet", 6) + Sutun("Sure(sa)", 9) + Sutun("Maliyet", 11) +
                          Sutun("Durum", 12) + Sutun("Dosya", 30));
                satir.Add(new string('-', 132));

                foreach (DataRow r in sip.Rows)
                {
                    string tarih = "";
                    if (r["SiparisTarihi"] != DBNull.Value)
                        tarih = Convert.ToDateTime(r["SiparisTarihi"]).ToString("dd.MM.yyyy HH:mm");
                    string dosya = Path.GetFileName(Convert.ToString(r["DosyaYolu"]));

                    satir.Add(Sutun(Convert.ToString(r["SiparisID"]), 5) +
                              Sutun(tarih, 17) +
                              Sutun(Convert.ToString(r["Musteri"]), 22) +
                              Sutun(Convert.ToString(r["FilementTuru"]), 10) +
                              Sutun(Convert.ToString(r["Renk"]), 10) +
                              Sutun(Convert.ToString(r["Adet"]), 6) +
                              Sutun(Sayi(r["TahminiSure"]).ToString("0.0"), 9) +
                              Sutun(Sayi(r["Maliyet"]).ToString("0.00"), 11) +
                              Sutun(Convert.ToString(r["Durum"]), 12) +
                              Sutun(dosya, 30));
                }

                satir.Add("");
                satir.Add("STOK DURUMU");
                satir.Add(Sutun("Filament", 12) + Sutun("Renk", 12) + Sutun("Kalan (g)", 12));
                satir.Add(new string('-', 36));
                foreach (DataRow r in stok.Rows)
                {
                    satir.Add(Sutun(Convert.ToString(r["FilementTuru"]), 12) +
                              Sutun(Convert.ToString(r["Renk"]), 12) +
                              Sutun(Sayi(r["KalanMiktar_Gram"]).ToString("0"), 12));
                }

                string masaustu = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string dosyaAdi = "PrintTakip_Rapor_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                string tamYol = Path.Combine(masaustu, dosyaAdi);

                BasitPdf.Kaydet(tamYol, "PRINT TAKIP - 3D BASKI ATOLYESI RAPORU", satir);

                if (MessageBox.Show("PDF rapor masaüstüne kaydedildi:\n" + dosyaAdi + "\n\nŞimdi açılsın mı?",
                    "Rapor Hazır", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = tamYol,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                Hata("PDF rapor oluşturulurken hata oluştu:", ex);
            }
        }

        private void ProfilGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                string yeniAd = txtAyarAd.Text.Trim();
                string sifre = PlaceholderYardimci.Deger(txtAyarSifre);
                string tekrar = PlaceholderYardimci.Deger(txtAyarSifreTekrar);

                if (yeniAd.Length == 0)
                {
                    MessageBox.Show("Ad Soyad boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (sifre.Length > 0 || tekrar.Length > 0)
                {
                    if (sifre != tekrar)
                    {
                        MessageBox.Show("Şifreler birbiriyle eşleşmiyor.", "Uyarı",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (sifre.Length < 4)
                    {
                        MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    Calistir("UPDATE Kullanicilar SET AdSoyad = ?, Sifre = ? WHERE KullaniciID = ?",
                             yeniAd, sifre, kullaniciId);
                }
                else
                {
                    Calistir("UPDATE Kullanicilar SET AdSoyad = ? WHERE KullaniciID = ?", yeniAd, kullaniciId);
                }

                adSoyad = yeniAd;
                HosgeldinGuncelle();
                PlaceholderYardimci.Goster(txtAyarSifre, true);
                PlaceholderYardimci.Goster(txtAyarSifreTekrar, true);

                MessageBox.Show("Bilgileriniz güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Hata("Profil güncellenirken hata oluştu:", ex);
            }
        }
    }

    internal static class BasitPdf
    {
        private static string Kacis(string s)
        {
            if (s == null) s = "";
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                switch (c)
                {
                    case 'ç': sb.Append('c'); break;
                    case 'Ç': sb.Append('C'); break;
                    case 'ğ': sb.Append('g'); break;
                    case 'Ğ': sb.Append('G'); break;
                    case 'ı': sb.Append('i'); break;
                    case 'İ': sb.Append('I'); break;
                    case 'ö': sb.Append('o'); break;
                    case 'Ö': sb.Append('O'); break;
                    case 'ş': sb.Append('s'); break;
                    case 'Ş': sb.Append('S'); break;
                    case 'ü': sb.Append('u'); break;
                    case 'Ü': sb.Append('U'); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '(': sb.Append("\\("); break;
                    case ')': sb.Append("\\)"); break;
                    default:
                        if (c >= 32 && c <= 126) sb.Append(c);
                        else sb.Append('?');
                        break;
                }
            }
            return sb.ToString();
        }

        public static void Kaydet(string yol, string baslik, List<string> satirlar)
        {
            const int W = 842, H = 595, Sol = 30, Ust = 40, Alt = 40, Yuk = 11;
            int sayfaSatir = (H - Ust - Alt) / Yuk - 3;

            List<List<string>> sayfalar = new List<List<string>>();
            for (int i = 0; i < satirlar.Count; i += sayfaSatir)
            {
                sayfalar.Add(satirlar.GetRange(i, Math.Min(sayfaSatir, satirlar.Count - i)));
            }
            if (sayfalar.Count == 0) sayfalar.Add(new List<string>());

            int n = sayfalar.Count;
            List<string> nesneler = new List<string>();

            nesneler.Add("<< /Type /Catalog /Pages 2 0 R >>");
            StringBuilder kids = new StringBuilder();
            for (int i = 0; i < n; i++) kids.Append((5 + 2 * i).ToString() + " 0 R ");
            nesneler.Add("<< /Type /Pages /Kids [" + kids.ToString() + "] /Count " + n.ToString() + " >>");
            nesneler.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>");
            nesneler.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Courier-Bold >>");

            for (int i = 0; i < n; i++)
            {
                StringBuilder ic = new StringBuilder();
                int y = H - Ust;
                ic.Append("BT /F2 12 Tf 1 0 0 1 " + Sol + " " + y + " Tm (" + Kacis(baslik) + ") Tj ET\n");
                y -= 2 * Yuk;

                foreach (string s in sayfalar[i])
                {
                    ic.Append("BT /F1 8 Tf 1 0 0 1 " + Sol + " " + y + " Tm (" + Kacis(s) + ") Tj ET\n");
                    y -= Yuk;
                }

                ic.Append("BT /F1 8 Tf 1 0 0 1 " + Sol + " 20 Tm (Sayfa " + (i + 1) + " / " + n + ") Tj ET\n");

                nesneler.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " + W + " " + H + "] " +
                             "/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents " + (6 + 2 * i) + " 0 R >>");
                nesneler.Add("<< /Length " + ic.Length + " >>\nstream\n" + ic.ToString() + "endstream");
            }

            StringBuilder pdf = new StringBuilder();
            pdf.Append("%PDF-1.4\n");
            List<int> ofsetler = new List<int>();
            for (int k = 0; k < nesneler.Count; k++)
            {
                ofsetler.Add(pdf.Length);
                pdf.Append((k + 1) + " 0 obj\n" + nesneler[k] + "\nendobj\n");
            }

            int xrefPos = pdf.Length;
            pdf.Append("xref\n0 " + (nesneler.Count + 1) + "\n");
            pdf.Append("0000000000 65535 f \n");
            foreach (int o in ofsetler) pdf.Append(o.ToString("D10") + " 00000 n \n");
            pdf.Append("trailer\n<< /Size " + (nesneler.Count + 1) + " /Root 1 0 R >>\nstartxref\n" + xrefPos + "\n%%EOF");

            File.WriteAllBytes(yol, Encoding.ASCII.GetBytes(pdf.ToString()));
        }
    }
}
