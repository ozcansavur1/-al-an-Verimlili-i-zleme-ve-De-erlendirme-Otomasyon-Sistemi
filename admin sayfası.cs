using calısanformu;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CalisanFormu
{
    public partial class admin_sayfası : Form
    {
        private string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Veri_Tabani.mdf;Integrated Security=True;"; // Veri tabanı bağlantı string'ini buraya girin.

        public admin_sayfası()
        {
            InitializeComponent();
        }

        private void admin_sayfası_Load(object sender, EventArgs e)
        {
            // Admin sayfası yüklendiğinde yapılacak işlemler
            MessageBox.Show("Admin Sayfası Yüklendi.");

            LoadUserCounts();
        }

        private void LoadUserCounts()
        {
            int totalUsers = 0, activeUsers = 0, inactiveUsers = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Users
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Kullanıcılar", conn))
                {
                    totalUsers = (int)cmd.ExecuteScalar();
                }

                // Active Users
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Kullanıcılar WHERE IsActive = 1", conn))
                {
                    activeUsers = (int)cmd.ExecuteScalar();
                }

                // Inactive Users
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Kullanıcılar WHERE IsActive = 0", conn))
                {
                    inactiveUsers = (int)cmd.ExecuteScalar();
                }
            }

            // Label değerlerini güncelle
            label6.Text = $"{totalUsers}";
            label7.Text = $"{activeUsers}";
            label8.Text = $"{inactiveUsers}";
        }

        private void btn_fabrikadurumu_Click(object sender, EventArgs e)
        {
            Fabrika_Durumu fabrika_durumuForm = new Fabrika_Durumu();
            fabrika_durumuForm.Show();
            this.Hide();
        }

        private void btn_calisansorgulama_Click(object sender, EventArgs e)
        {
            Çalışan_Sorgulama calisan_sorgulamaForm = new Çalışan_Sorgulama();
            calisan_sorgulamaForm.Show();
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

        private void button1_Click_1(object sender, EventArgs e)
        {
            İzin_talebi_görüntüleme_sayfası izin_talebigoruntulemeForm = new İzin_talebi_görüntüleme_sayfası();
            izin_talebigoruntulemeForm.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1_sayfasıForm = new Form1();
            form1_sayfasıForm.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
