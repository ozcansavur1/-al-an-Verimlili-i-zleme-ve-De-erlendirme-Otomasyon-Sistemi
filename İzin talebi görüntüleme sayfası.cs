using CalisanFormu;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace calısanformu
{

    public partial class İzin_talebi_görüntüleme_sayfası :Form
    {
        public İzin_talebi_görüntüleme_sayfası()
        {
            InitializeComponent();
            
        }


        private int GetSelectedEmployeeID()
        {
            
            // Seçilen çalışanın ID'sini almak için combobox'dan veya başka bir alandan ID'yi alabilirsiniz
            dynamic selectedEmployee = comboBox1.SelectedItem;
            return selectedEmployee.CalisanID;
        }

        private void LoadEmployees()
        {
            string query = "SELECT DISTINCT k.CalisanID, k.Isim + ' ' + k.Soyisim AS CalisanIsmi " +
                           "FROM [dbo].[Kullanıcılar] k " +
                           "INNER JOIN [dbo].[İzinler] i ON k.CalisanID = i.CalisanID";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        // Çalışanları ComboBox'a eklerken anonim tip kullanıyoruz
                        comboBox1.Items.Add(new { CalisanID = reader.GetInt32(0), CalisanIsmi = reader.GetString(1) });
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Çalışanlar yüklenemedi: " + ex.Message);
                }
            }
        }

        private void UpdateIsActiveStatus(int calisanID, bool isActive)
        {
            string query = "UPDATE [dbo].[Kullanıcılar] SET IsActive = @IsActive WHERE CalisanID = @CalisanID";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                cmd.Parameters.AddWithValue("@CalisanID", calisanID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kullanıcı durumu güncellenemedi: " + ex.Message);
                }
            }
        }


        private void LoadLeaveRequests(int calisanID)
        {
            // İzin bilgilerini veritabanından alıyoruz
            string query = "SELECT IzinTuru, IzinBaslangicTarihi, IzinBitisTarihi, Aciklama " +
                           "FROM [dbo].[İzinler] WHERE CalisanID = @CalisanID";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CalisanID", calisanID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    // Eğer izin talepleri varsa, her izin bilgisini alıp textBox'lara yazdırıyoruz
                    if (reader.Read())
                    {
                        // TextBox'lara izin bilgilerini aktar
                        comboBox2.Text = reader.GetString(0);  // İzin Türü
                        dateTimePicker1.Text = reader.GetDateTime(1).ToShortDateString();  // Başlangıç Tarihi
                        dateTimePicker2.Text = reader.GetDateTime(2).ToShortDateString();  // Bitiş Tarihi
                        textBox1.Text = reader.GetString(3);  // Açıklama
                    }
                   
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İzin bilgileri yüklenemedi: " + ex.Message);
                }
            }
        }

        private void DeleteLeaveRequest(int calisanID, DateTime baslangicTarihi, DateTime bitisTarihi)
        {
            string deleteQuery = "DELETE FROM [dbo].[İzinler] WHERE CalisanID = @CalisanID AND IzinBaslangicTarihi = @BaslangicTarihi AND IzinBitisTarihi = @BitisTarihi";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                cmd.Parameters.AddWithValue("@CalisanID", calisanID);
                cmd.Parameters.AddWithValue("@BaslangicTarihi", baslangicTarihi);
                cmd.Parameters.AddWithValue("@BitisTarihi", bitisTarihi);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İzin talebi silinirken bir hata oluştu: " + ex.Message);
                }
            }
        }


        private void İzin_talebi_görüntüleme_sayfası_Load(object sender, EventArgs e)
        {
            // ComboBox'ı çalışanlarla doldur
            LoadEmployees();
            textBox1.Text = "Bekleniyor";

            comboBox2.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;
            textBox1.Enabled = false;

            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Seçilen çalışanın ID'sini al
            int calisanID = GetSelectedEmployeeID();

            // Çalışanın izin bilgilerini yükle
            LoadLeaveRequests(calisanID);

            


        }



        private void label2_Click(object sender, EventArgs e)
        {
            // label2'nin olayı boş bırakılabilir
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int calisanID = GetSelectedEmployeeID(); // Seçilen çalışanın ID'sini alın
            DateTime baslangicTarihi = DateTime.Parse(dateTimePicker1.Text); // İzin başlangıç tarihini alın
            DateTime bitisTarihi = DateTime.Parse(dateTimePicker2.Text); // İzin bitiş tarihini alın

            // Kullanıcıyı devre dışı bırak
            UpdateIsActiveStatus(calisanID, false);

            // Kullanıcıyı yeniden etkinleştirmek için bir zamanlayıcı başlat
            Timer timer = new Timer();
            TimeSpan kalanSure = bitisTarihi - DateTime.Now;

            

            if (kalanSure.TotalMilliseconds <= 0)
            {
                MessageBox.Show("İzin bitiş tarihi geçmiş. Lütfen geçerli bir tarih seçin.");
                return;
            }

            timer.Interval = (int)kalanSure.TotalMilliseconds; // Bekleme süresini ayarla
            timer.Tick += (s, args) =>
            {
                UpdateIsActiveStatus(calisanID, true); // Kullanıcıyı yeniden etkinleştir
                timer.Stop(); // Zamanlayıcıyı durdur
            };
            timer.Start();

            // İzin talebini sil
            DeleteLeaveRequest(calisanID, baslangicTarihi, bitisTarihi);

            // İzin taleplerini yeniden yükle
            LoadLeaveRequests(calisanID);

            MessageBox.Show("İzin kabul edildi! Kullanıcı devre dışı bırakıldı. İzin bitiş tarihinde otomatik olarak etkinleştirilecek. Çalışana mail yoluyla iletildi.");
            
        }




        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("İzin reddedildi! Çalışana mail yoluyla iletildi.");


            // Seçilen çalışanın ID'sini ve izin tarihlerini al
            int calisanID = GetSelectedEmployeeID();
            DateTime baslangicTarihi = DateTime.Parse(dateTimePicker1.Text);
            DateTime bitisTarihi = DateTime.Parse(dateTimePicker2.Text);

            // İzin talebini sil
            DeleteLeaveRequest(calisanID, baslangicTarihi, bitisTarihi);

            // İzin taleplerini yeniden yükle
            LoadLeaveRequests(calisanID);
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

        private void button3_Click(object sender, EventArgs e)
        {
            Çalışan_Ekleme calisan_eklemeForm = new Çalışan_Ekleme();
            calisan_eklemeForm.Show();
            this.Hide();
        }

        private void btn_calisansorgulama_Click(object sender, EventArgs e)
        {
            Çalışan_Sorgulama calisan_sorgulamaForm = new Çalışan_Sorgulama();
            calisan_sorgulamaForm.Show();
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

        private void button5_Click(object sender, EventArgs e)
        {
            admin_sayfası admin_sayfasıForm = new admin_sayfası();
            admin_sayfasıForm.Show();
            this.Hide();
        }
    }
}
