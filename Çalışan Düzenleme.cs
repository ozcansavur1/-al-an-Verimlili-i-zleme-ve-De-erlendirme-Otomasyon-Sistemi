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
    public partial class Çalışan_Düzenleme : Form
    {
        public Çalışan_Düzenleme()
        {
            InitializeComponent();
            this.AcceptButton = btn_calisanikaydet;
        }

        private void Çalışan_Düzenleme_Load(object sender, EventArgs e) 
        {
            // ComboBox'ı çalışanlarla doldur
            LoadEmployees();

            btn_calisanikaydet.Enabled = false; // Form yüklendiğinde buton pasif başlar
            calisan_devredısı.Enabled = false;
            calisan_aktiflestir.Enabled = false;

            // Tüm TextBox ve ComboBox'lara değişiklik olayını bağla
            textBox1.TextChanged += AnyFieldChanged;
            textBox2.TextChanged += AnyFieldChanged;
            textBox3.TextChanged += AnyFieldChanged;
            textBox4.TextChanged += AnyFieldChanged;
            textBox5.TextChanged += AnyFieldChanged;
            txtSifre.TextChanged += AnyFieldChanged;
            cmbox_rol.SelectedIndexChanged += AnyFieldChanged;
        }

        private void AnyFieldChanged(object sender, EventArgs e)
        {
            btn_calisanikaydet.Enabled = true; // Alanlar değişirse buton aktifleşir
        }

        private int GetSelectedEmployeeID()
        {
            // Seçilen çalışanın ID'sini almak için combobox'dan veya başka bir alandan ID'yi alabilirsiniz
            dynamic selectedEmployee = dataGridView1.SelectedRows;
            return selectedEmployee.CalisanID;
        }

        private void LoadEmployees()
        {
            string query = "SELECT CalisanID, TCNo, Isim, Soyisim, TelefonNo, Pozisyon, Sifre, Rol, IsActive FROM [dbo].[Kullanıcılar]";
            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // DataGridView'e veri bağlama
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
                }
            }
        }

        private void btn_calisanikaydet_Click(object sender, EventArgs e)
        {
            int calisanID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CalisanID"].Value);
            string tcNo = textBox2.Text;
            string isim = textBox1.Text;
            string soyisim = textBox3.Text;
            string telefonNo = textBox4.Text;
            string pozisyon = textBox5.Text;
            string sifre = txtSifre.Text;
            string rol = cmbox_rol.SelectedItem?.ToString();

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.");
                return;
            }

            // Tüm alanların dolu olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(tcNo) || string.IsNullOrWhiteSpace(isim) || string.IsNullOrWhiteSpace(soyisim) ||
                string.IsNullOrWhiteSpace(telefonNo) || string.IsNullOrWhiteSpace(pozisyon) || string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // TC Kimlik numarası doğrulama (11 haneli ve sadece sayı)
            if (!Regex.IsMatch(tcNo, @"^\d{11}$"))
            {
                MessageBox.Show("TC Kimlik numarası 11 haneli ve sadece sayı olmalıdır.");
                return;
            }

            // İsim sadece harf olmalı
            if (!Regex.IsMatch(isim, @"^[a-zA-ZğüşöçıİĞÜŞÖÇ ]+$"))
            {
                MessageBox.Show("İsim sadece harf içermelidir.");
                return;
            }

            // Soyisim sadece harf olmalı
            if (!Regex.IsMatch(soyisim, @"^[a-zA-ZğüşöçıİĞÜŞÖÇ ]+$"))
            {
                MessageBox.Show("Soyisim sadece harf içermelidir.");
                return;
            }

            // Pozisyon sadece harf olmalı
            if (!Regex.IsMatch(pozisyon, @"^[a-zA-ZğüşöçıİĞÜŞÖÇ ]+$"))
            {
                MessageBox.Show("Pozisyon sadece harf içermelidir.");
                return;
            }

            // Telefon numarası doğrulama (11 haneli ve sadece sayı)
            if (!Regex.IsMatch(telefonNo, @"^\d{11}$"))
            {
                MessageBox.Show("Telefon numarası 11 haneli ve sadece sayı olmalıdır.");
                return;
            }

            // Rol seçilmelidir
            if (string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("Lütfen bir rol seçin.");
                return;
            }

            // TC Kimlik numarasının veritabanında başka bir çalışan tarafından kullanılıp kullanılmadığını kontrol et
            string checkTCQuery = "SELECT COUNT(*) FROM [dbo].[Kullanıcılar] WHERE TCNo = @TCNo AND CalisanID != @CalisanID";
            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(checkTCQuery, conn);
                cmd.Parameters.AddWithValue("@TCNo", tcNo);
                cmd.Parameters.AddWithValue("@CalisanID", calisanID);

                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Bu TC Kimlik numarası başka bir çalışana ait.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    return;
                }
            }

            // Telefon numarasının başka bir çalışan tarafından kullanılıp kullanılmadığını kontrol et
            string checkPhoneQuery = "SELECT COUNT(*) FROM [dbo].[Kullanıcılar] WHERE TelefonNo = @TelefonNo AND CalisanID != @CalisanID";
            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(checkPhoneQuery, conn);
                cmd.Parameters.AddWithValue("@TelefonNo", telefonNo);
                cmd.Parameters.AddWithValue("@CalisanID", calisanID);

                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Bu telefon numarası başka bir çalışana ait.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    return;
                }
            }

            // Doğrulama başarılı, kayıt güncellenebilir.
            string updateQuery = "UPDATE [dbo].[Kullanıcılar] SET tcNo = @TCNo, Isim = @Isim, Soyisim = @Soyisim, TelefonNo = @TelefonNo, Pozisyon = @Pozisyon, Sifre = @Sifre, Rol = @Rol WHERE CalisanID = @CalisanID";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@CalisanID", calisanID);
                cmd.Parameters.AddWithValue("@TCNo", tcNo);
                cmd.Parameters.AddWithValue("@Isim", isim);
                cmd.Parameters.AddWithValue("@Soyisim", soyisim);
                cmd.Parameters.AddWithValue("@TelefonNo", telefonNo);
                cmd.Parameters.AddWithValue("@Pozisyon", pozisyon);
                cmd.Parameters.AddWithValue("@Sifre", sifre);
                cmd.Parameters.AddWithValue("@Rol", rol);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Çalışan bilgileri başarıyla güncellendi.");
                    ReloadEmployeesDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        private void calisan_devredısı_Click(object sender, EventArgs e)
        {
            // Eğer DataGridView'de herhangi bir satır seçilmemişse
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.");
                return; // İşlemi sonlandır
            }

            // Seçilen satırı al
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // CalisanID sütununun ismini kontrol et ve değerini al
            if (!int.TryParse(selectedRow.Cells["CalisanID"].Value?.ToString(), out int selectedCalisanID))
            {
                MessageBox.Show("Geçersiz çalışan ID.");
                return;
            }

            string query = "UPDATE [dbo].[Kullanıcılar] SET IsActive = 0 WHERE CalisanID = @CalisanID";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CalisanID", selectedCalisanID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // DataGridView'i yeniden yükleyerek güncel durumu göster
                    LoadEmployees();

                    // Butonların durumunu güncelleyin
                    calisan_aktiflestir.Enabled = true;
                    calisan_devredısı.Enabled = false;

                    MessageBox.Show("Çalışan devre dışı bırakıldı.");
                    ReloadEmployeesDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        private void calisan_aktiflestir_Click(object sender, EventArgs e)
        {
            // Eğer DataGridView'de herhangi bir satır seçilmemişse
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.");
                return; // İşlemi sonlandır
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // CalisanID sütununun ismini kontrol et ve değerini al
            if (!int.TryParse(selectedRow.Cells["CalisanID"].Value?.ToString(), out int selectedCalisanID))
            {
                MessageBox.Show("Geçersiz çalışan ID.");
                return;
            }

            string query = "UPDATE [dbo].[Kullanıcılar] SET IsActive = 1 WHERE CalisanID = @CalisanID";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CalisanID", selectedCalisanID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Butonların durumunu güncelleyin
                    calisan_aktiflestir.Enabled = false;
                    calisan_devredısı.Enabled = true;

                    MessageBox.Show("Çalışan aktifleştirildi.");
                    ReloadEmployeesDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            // Eğer seçilen satır geçerli bir satırsa
            if (e.RowIndex >= 0)
            {
                // Seçilen çalışanın ID'sini al
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                int selectedCalisanID = Convert.ToInt32(row.Cells["CalisanID"].Value);

                // Mevcut sorgu ve işlem kodunuzu burada kullanabilirsiniz
                string query = "SELECT TCNo, Isim, Soyisim, TelefonNo, Pozisyon, Sifre, Rol, IsActive FROM [dbo].[Kullanıcılar] WHERE CalisanID = @CalisanID";

                using (SqlConnection conn = new SqlConnection(Form1.connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CalisanID", selectedCalisanID);

                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Bilgileri TextBox'lara yerleştir
                            MessageBox.Show("Veriler bulundu: " + reader.GetString(1)); // Örnek olarak Isim
                            textBox2.Text = reader.GetString(0); // TC No
                            textBox1.Text = reader.GetString(1); // Isim
                            textBox3.Text = reader.GetString(2); // Soyisim
                            textBox4.Text = reader.GetString(3); // TelefonNo
                            textBox5.Text = reader.GetString(4); // Pozisyon
                            txtSifre.Text = reader.GetString(5); // Sifre

                            // Rol'ü ComboBox'a yerleştir
                            cmbox_rol.SelectedItem = reader.GetString(6); // Rol
                            bool isActive = reader.GetBoolean(7); // IsActive

                            // IsActive değerine göre butonların tıklanabilirlik durumunu ayarlayın
                            calisan_devredısı.Enabled = isActive;
                            calisan_aktiflestir.Enabled = !isActive;
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bilgiler alınamadı: " + ex.Message);
                    }
                    btn_calisanikaydet.Enabled = false;

                }
            }
        }
        private void ReloadEmployeesDataGridView()
        {
            string query = "SELECT CalisanID, TCNo, Isim, Soyisim, TelefonNo, Pozisyon, Sifre, Rol, IsActive FROM [dbo].[Kullanıcılar]";
            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt; // DataGridView'e veri bağlama
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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

        private void button3_Click(object sender, EventArgs e)
        {
            Çalışan_Ekleme calisan_eklemeForm = new Çalışan_Ekleme();
            calisan_eklemeForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            İzin_talebi_görüntüleme_sayfası izin_talebigoruntulemeForm = new İzin_talebi_görüntüleme_sayfası();
            izin_talebigoruntulemeForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1_sayfasıForm = new Form1();
            form1_sayfasıForm.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            admin_sayfası admin_sayfasıForm = new admin_sayfası();
            admin_sayfasıForm.Show();
            this.Hide();
        }
    }
}
