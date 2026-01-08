using CalisanFormu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calısanformu
{
    public partial class Çalışan_Ekleme :Form
    {

        public Çalışan_Ekleme()
        {
            InitializeComponent();
            this.AcceptButton = btn_calisanikaydet;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_calisanikaydet_Click(object sender, EventArgs e)
        {
            // Tüm alanların dolu olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(txt_tckimlikno.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(txt_yenisifre.Text) ||
                comboBox1.SelectedItem == null ||
                cmbox_rol.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // TC Kimlik numarası doğrulama (11 haneli ve sayı)
            if (!Regex.IsMatch(txt_tckimlikno.Text, @"^\d{11}$"))
            {
                MessageBox.Show("TC Kimlik numarası 11 haneli ve sadece sayı olmalıdır.");
                return;
            }

            // İsim ve soyisim doğrulama (yalnızca harfler)
            if (!Regex.IsMatch(textBox2.Text, @"^[a-zA-ZçÇğĞıİöÖşŞüÜ\s]+$"))
            {
                MessageBox.Show("İsim yalnızca harflerden oluşmalıdır.");
                return;
            }

            if (!Regex.IsMatch(textBox1.Text, @"^[a-zA-ZçÇğĞıİöÖşŞüÜ\s]+$"))
            {
                MessageBox.Show("Soyisim yalnızca harflerden oluşmalıdır.");
                return;
            }

            // Pozisyon doğrulama (yalnızca harfler)
            if (!Regex.IsMatch(textBox4.Text, @"^[a-zA-ZçÇğĞıİöÖşŞüÜ\s]+$"))
            {
                MessageBox.Show("Pozisyon yalnızca harflerden oluşmalıdır.");
                return;
            }

            // Doğum tarihi doğrulama (bugün veya ileri tarih olamaz)
            if (dateTimePicker1.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("Doğum tarihi bugünden veya daha ileri bir tarih olamaz.");
                return;
            }

            // Telefon numarası doğrulama (11 haneli ve sayı)
            if (!Regex.IsMatch(textBox3.Text, @"^\d{11}$"))
            {
                MessageBox.Show("Telefon numarası 11 haneli ve sadece sayı olmalıdır.");
                return;
            }

            // Cinsiyet seçimi kontrolü
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir cinsiyet seçin.");
                return;
            }

            // Rol seçimi kontrolü
            if (cmbox_rol.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir rol seçin.");
                return;
            }

            // Veritabanı bağlantısı
            string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Veri_Tabani.mdf;Integrated Security=True;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // TC Kimlik numarasının daha önce kaydedilip kaydedilmediğini kontrol et
                    string checkTCQuery = "SELECT COUNT(*) FROM Kullanıcılar WHERE TCNO = @TCNO";
                    SqlCommand checkTCCmd = new SqlCommand(checkTCQuery, connection);
                    checkTCCmd.Parameters.AddWithValue("@TCNO", txt_tckimlikno.Text);
                    int tcCount = (int)checkTCCmd.ExecuteScalar();
                    if (tcCount > 0)
                    {
                        MessageBox.Show("Bu TC Kimlik numarası zaten kayıtlı.");
                        return;
                    }

                    // Telefon numarasının daha önce kaydedilip kaydedilmediğini kontrol et
                    string checkPhoneQuery = "SELECT COUNT(*) FROM Kullanıcılar WHERE TelefonNo = @TelefonNo";
                    SqlCommand checkPhoneCmd = new SqlCommand(checkPhoneQuery, connection);
                    checkPhoneCmd.Parameters.AddWithValue("@TelefonNo", textBox3.Text);
                    int phoneCount = (int)checkPhoneCmd.ExecuteScalar();
                    if (phoneCount > 0)
                    {
                        MessageBox.Show("Bu telefon numarası zaten kayıtlı.");
                        return;
                    }

                    // Çalışan kaydını veritabanına ekle
                    string query = "INSERT INTO Kullanıcılar (TCNO, Isim, Soyisim, DogumTarihi, TelefonNo, Cinsiyet, Pozisyon, Sifre, Rol) " +
                                   "VALUES (@TCNO, @Isim, @Soyisim, @DogumTarihi, @TelefonNo, @Cinsiyet, @Pozisyon, @Sifre, @Rol)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TCNO", txt_tckimlikno.Text);
                    command.Parameters.AddWithValue("@Isim", textBox2.Text);
                    command.Parameters.AddWithValue("@Soyisim", textBox1.Text);
                    command.Parameters.AddWithValue("@DogumTarihi", dateTimePicker1.Value);
                    command.Parameters.AddWithValue("@TelefonNo", textBox3.Text);
                    command.Parameters.AddWithValue("@Cinsiyet", comboBox1.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@Pozisyon", textBox4.Text);
                    command.Parameters.AddWithValue("@Sifre", txt_yenisifre.Text);
                    command.Parameters.AddWithValue("@Rol", cmbox_rol.Text);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Çalışan başarıyla kaydedildi.");

                        txt_tckimlikno.Clear();
                        textBox2.Clear();
                        textBox1.Clear();
                        textBox3.Clear();
                        textBox4.Clear();
                        txt_yenisifre.Clear();
                        dateTimePicker1.Value = DateTime.Today;
                        comboBox1.SelectedIndex = -1;
                        cmbox_rol.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("Çalışan kaydedilemedi.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
            
        }

        private void btn_calisandüzenleme_Click(object sender, EventArgs e)
        {
            Çalışan_Düzenleme calışanduzenlemeFormu = new Çalışan_Düzenleme();
            calışanduzenlemeFormu.Show();
            this.Hide();
        }

        private void Çalışan_Ekleme_Load(object sender, EventArgs e)
        {
            


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1_sayfasıForm = new Form1();
            form1_sayfasıForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            İzin_talebi_görüntüleme_sayfası izin_talebigoruntulemeForm = new İzin_talebi_görüntüleme_sayfası();
            izin_talebigoruntulemeForm.Show();
            this.Hide();
        }

        private void btn_fabrikadurumu_Click(object sender, EventArgs e)
        {
            Fabrika_Durumu fabrika_durumuForm = new Fabrika_Durumu();
            fabrika_durumuForm.Show();
            this.Hide();
        }

        private void btn_calisandurumu_Click(object sender, EventArgs e)
        {
            Çalışanların_Durumu calisan_durumuForm = new Çalışanların_Durumu();
            calisan_durumuForm.Show();
            this.Hide();
        }

        private void btn_calisansorgulama_Click(object sender, EventArgs e)
        {
            Çalışan_Sorgulama calisan_sorgulamaForm = new Çalışan_Sorgulama();
            calisan_sorgulamaForm.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            admin_sayfası admin_sayfasıForm = new admin_sayfası();
            admin_sayfasıForm.Show();
            this.Hide();
        }
    }
}
