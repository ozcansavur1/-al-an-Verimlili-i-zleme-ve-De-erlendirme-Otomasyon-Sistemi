using CalisanFormu;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace calısanformu
{
    public partial class Çalışan_Sorgulama :Form
    {
        public Çalışan_Sorgulama()
        {
            InitializeComponent();
        }

        private void Çalışan_Sorgulama_Load(object sender, EventArgs e)
        {
            LoadCalisanListesi();
            
            
        }

        private void LoadCalisanListesi()
        {
            string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Veri_Tabani.mdf;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT CalisanID, Isim + ' ' + Soyisim AS CalisanIsmi FROM Kullanıcılar";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "CalisanIsmi";
                    comboBox1.ValueMember = "CalisanID";
                    comboBox1.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Çalışan listesi yüklenemedi: " + ex.Message);
                }
            }
        }

        private int GetSelectedEmployeeID()
        {
            if (comboBox1.SelectedItem != null)
            {
                DataRowView selectedEmployee = (DataRowView)comboBox1.SelectedItem;
                return (int)selectedEmployee["CalisanID"];
            }
            return -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                int calisanID = GetSelectedEmployeeID();
                if (calisanID != -1)
                {
                    LoadCalisanData(calisanID);
                }
            }
        }

        private void LoadCalisanData(int calisanID)
        {
            string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Veri_Tabani.mdf;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            Tarih, 
                            SUM(UretilenParca) AS GunlukUretim, 
                            AVG(GenelDurum) AS GunlukMutluluk, 
                            AVG(SaglikDurumu) AS GunlukSaglik
                        FROM MesaiKayitlari
                        WHERE CalisanID = @CalisanID
                        GROUP BY Tarih
                        ORDER BY Tarih";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CalisanID", calisanID);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        UpdateCharts(dt);
                    }
                    else
                    {
                        MessageBox.Show("Bu çalışanın verisi bulunamadı.");
                        ClearCharts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Çalışan verileri yüklenemedi: " + ex.Message);
                }
            }
        }

        private void UpdateCharts(DataTable dt)
        {
            // Üretim grafiği
            chartVerimlilik.Series.Clear();
            var uretimSeries = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Günlük Üretim",
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column, // Dikey çubuk
                Color = Color.Orange,
                BorderWidth = 1, // Çubuğun kenar kalınlığını azalt
                IsValueShownAsLabel = true, // Değerleri çubuğun üstüne yazdır
                LabelBackColor = Color.Transparent, // Label arka plan rengini saydam yap
                Font = new Font("Arial", 8, FontStyle.Regular), // Label fontu
                LabelForeColor = Color.Black, // Label rengi
            };
            uretimSeries["PointWidth"] = "0.5"; // Barların inceliğini ayarlıyoruz
            chartVerimlilik.Series.Add(uretimSeries);

            // Mutluluk grafiği
            chartMutluluk.Series.Clear();
            var mutlulukSeries = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Günlük Mutluluk",
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column, // Dikey çubuk
                Color = Color.SeaGreen,
                BorderWidth = 1, // Çubuğun kenar kalınlığını azalt
                IsValueShownAsLabel = true, // Değerleri çubuğun üstüne yazdır
                LabelBackColor = Color.Transparent, // Label arka plan rengini saydam yap
                Font = new Font("Arial", 8, FontStyle.Regular), // Label fontu
                LabelForeColor = Color.Black, // Label rengi
            };
            mutlulukSeries["PointWidth"] = "0.5"; // Barların inceliğini ayarlıyoruz
            chartMutluluk.Series.Add(mutlulukSeries);

            // Sağlık grafiği
            chartSaglik.Series.Clear();
            var saglikSeries = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Günlük Sağlık",
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column, // Dikey çubuk
                Color = Color.CornflowerBlue,
                BorderWidth = 1, // Çubuğun kenar kalınlığını azalt
                IsValueShownAsLabel = true, // Değerleri çubuğun üstüne yazdır
                LabelBackColor = Color.Transparent, // Label arka plan rengini saydam yap
                Font = new Font("Arial", 8, FontStyle.Regular), // Label fontu
                LabelForeColor = Color.Black, // Label rengi
            };
            saglikSeries["PointWidth"] = "0.5"; // Barların inceliğini ayarlıyoruz
            chartSaglik.Series.Add(saglikSeries);

            // Toplam ve ortalama hesaplama için değişkenler
            int toplamUretim = 0;
            double toplamMutluluk = 0;
            double toplamSaglik = 0;
            int veriSayisi = dt.Rows.Count;

            // Grafiklere veri eklenmesi
            foreach (DataRow row in dt.Rows)
            {
                DateTime tarih = Convert.ToDateTime(row["Tarih"]);
                int gunlukUretim = Convert.ToInt32(row["GunlukUretim"]);
                double gunlukMutluluk = row["GunlukMutluluk"] != DBNull.Value ? Convert.ToDouble(row["GunlukMutluluk"]) : 0;
                double gunlukSaglik = row["GunlukSaglik"] != DBNull.Value ? Convert.ToDouble(row["GunlukSaglik"]) : 0;

                // Verileri grafiğe ekleme
                uretimSeries.Points.AddXY(tarih.ToShortDateString(), gunlukUretim);
                mutlulukSeries.Points.AddXY(tarih.ToShortDateString(), gunlukMutluluk);
                saglikSeries.Points.AddXY(tarih.ToShortDateString(), gunlukSaglik);

                // Toplamları hesaplama
                toplamUretim += gunlukUretim;
                toplamMutluluk += gunlukMutluluk;
                toplamSaglik += gunlukSaglik;
            }

            // Ortalama hesaplama
            double ortalamaUretim = veriSayisi > 0 ? (double)toplamUretim / veriSayisi : 0;
            double ortalamaMutluluk = veriSayisi > 0 ? toplamMutluluk / veriSayisi : 0;
            double ortalamaSaglik = veriSayisi > 0 ? toplamSaglik / veriSayisi : 0;

            // Label'lere düzgün formatlanmış değerleri yazdırma
            lbl_verimlilikort.Text = $" {ortalamaUretim:F1}";
            lbl_mutlulukort.Text = $" {ortalamaMutluluk:F1}";
            lbl_saglikort.Text = $" {ortalamaSaglik:F1}";
        }




        private void ClearCharts()
        {
            chartVerimlilik.Series.Clear();
            chartMutluluk.Series.Clear();
            chartSaglik.Series.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_calisansorgulama_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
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
