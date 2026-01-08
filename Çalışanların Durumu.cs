using CalisanFormu;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace calısanformu
{
    public partial class Çalışanların_Durumu :Form
    {
        public Çalışanların_Durumu()
        {
            InitializeComponent();
        }

        private void Çalışanların_Durumu_Load(object sender, EventArgs e)
        {
            LoadCalisanData();
            
            
        }

        private void LoadCalisanData()
        {
            string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Veri_Tabani.mdf;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Veritabanından tüm çalışanların günlük verilerini alıyoruz
                    string query = @"
                        SELECT 
                            Tarih, 
                            AVG(GenelDurum) AS OrtakMutluluk, 
                            AVG(SaglikDurumu) AS OrtakSaglik, 
                            AVG(UretilenParca) AS OrtakUretim
                        FROM MesaiKayitlari
                        GROUP BY Tarih
                        ORDER BY Tarih";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        UpdateCharts(dt);
                    }
                    else
                    {
                        MessageBox.Show("Veriler bulunamadı.");
                        ClearCharts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
                }
            }
        }

        private void UpdateCharts(DataTable dt)
        {
            // Grafiklerin serilerini temizleyelim
            chart3.Series.Clear();
            chart1.Series.Clear();
            chart2.Series.Clear();

            // Verimlilik grafiği
            var uretimSeries = new Series
            {
                Name = "Ortalama Üretim",
                ChartType = SeriesChartType.Column,
                Color = Color.Orange,
                BorderWidth = 1,
                IsValueShownAsLabel = true,
                LabelBackColor = Color.Transparent,
                Font = new Font("Arial", 8, FontStyle.Regular),
                LabelForeColor = Color.Black
            };
            uretimSeries["PointWidth"] = "0.5";
            chart3.Series.Add(uretimSeries);

            // Mutluluk grafiği
            var mutlulukSeries = new Series
            {
                Name = "Ortalama Mutluluk",
                ChartType = SeriesChartType.Column,
                Color = Color.SeaGreen,
                BorderWidth = 1,
                IsValueShownAsLabel = true,
                LabelBackColor = Color.Transparent,
                Font = new Font("Arial", 8, FontStyle.Regular),
                LabelForeColor = Color.Black
            };
            mutlulukSeries["PointWidth"] = "0.5";
            chart1.Series.Add(mutlulukSeries);

            // Sağlık grafiği
            var saglikSeries = new Series
            {
                Name = "Ortalama Sağlık",
                ChartType = SeriesChartType.Column,
                Color = Color.CornflowerBlue,
                BorderWidth = 1,
                IsValueShownAsLabel = true,
                LabelBackColor = Color.Transparent,
                Font = new Font("Arial", 8, FontStyle.Regular),
                LabelForeColor = Color.Black
            };
            saglikSeries["PointWidth"] = "0.5";
            chart2.Series.Add(saglikSeries);

            // Toplam ve ortalama hesaplamaları için değişkenler
            double toplamUretim = 0;
            double toplamMutluluk = 0;
            double toplamSaglik = 0;
            int veriSayisi = dt.Rows.Count;

            // Grafiklere veri ekleme
            foreach (DataRow row in dt.Rows)
            {
                DateTime tarih = Convert.ToDateTime(row["Tarih"]);
                double gunlukMutluluk = row["OrtakMutluluk"] != DBNull.Value ? Convert.ToDouble(row["OrtakMutluluk"]) : 0;
                double gunlukSaglik = row["OrtakSaglik"] != DBNull.Value ? Convert.ToDouble(row["OrtakSaglik"]) : 0;
                double gunlukUretim = row["OrtakUretim"] != DBNull.Value ? Convert.ToDouble(row["OrtakUretim"]) : 0;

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
            double ortalamaUretim = veriSayisi > 0 ? toplamUretim / veriSayisi : 0;
            double ortalamaMutluluk = veriSayisi > 0 ? toplamMutluluk / veriSayisi : 0;
            double ortalamaSaglik = veriSayisi > 0 ? toplamSaglik / veriSayisi : 0;

            // Label'lara düzgün formatlanmış değerleri yazdırma
            lbl_genelverimlilikort.Text = $" {ortalamaUretim:F1}";
            lbl_genelmutlulukort.Text = $" {ortalamaMutluluk:F1}";
            lbl_genelsaglikort.Text = $" {ortalamaSaglik:F1}";
        }

        private void ClearCharts()
        {
            chart3.Series.Clear();
            chart1.Series.Clear();
            chart2.Series.Clear();
        }

        private void btn_fabrikadurumu_Click(object sender, EventArgs e)
        {
            Fabrika_Durumu fabrika_durumuForm = new Fabrika_Durumu();
            fabrika_durumuForm.Show();
        }
        

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btn_calisandurumu_Click(object sender, EventArgs e)
        {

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
