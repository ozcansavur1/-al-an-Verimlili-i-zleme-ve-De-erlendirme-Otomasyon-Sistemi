using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using CalisanFormu;

namespace calısanformu
{
    public partial class Fabrika_Durumu :Form
    {
        public Fabrika_Durumu()
        {
            InitializeComponent();
        }



        private void Fabrika_Durumu_Load(object sender, EventArgs e)
        {
            string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Veri_Tabani.mdf;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Günlük üretim sorgusu (Bugün üretilen toplam parçayı alıyoruz)
                    string dailyProductionQuery = "SELECT SUM(UretilenParca) FROM MesaiKayitlari WHERE Tarih = CAST(GETDATE() AS DATE)";
                    SqlCommand dailyCmd = new SqlCommand(dailyProductionQuery, conn);
                    object dailyResult = dailyCmd.ExecuteScalar();
                    int dailyProduction = dailyResult != DBNull.Value ? Convert.ToInt32(dailyResult) : 0;
                    label2.Text = dailyProduction.ToString(); // Günlük üretim bilgisi label2'ye yazılıyor

                    // Toplam stok sorgusu
                    string totalStockQuery = "SELECT SUM(UretilenParca) FROM MesaiKayitlari";
                    SqlCommand totalCmd = new SqlCommand(totalStockQuery, conn);
                    object totalResult = totalCmd.ExecuteScalar();
                    int totalStock = totalResult != DBNull.Value ? Convert.ToInt32(totalResult) : 0;
                    label1.Text = totalStock.ToString(); // Toplam stok bilgisi label1'e yazılıyor

                    
                    chart1.Series.Clear();
                    var dailyProductionSeries = new System.Windows.Forms.DataVisualization.Charting.Series
                    {
                        Name = "Günlük Üretim",
                        ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
                        Color = Color.SeaGreen,
                        IsValueShownAsLabel = true
                    };
                    chart1.Series.Add(dailyProductionSeries);

                    // Günlük üretim verisini alıyoruz
                    string chart1Query = "SELECT Tarih, SUM(UretilenParca) FROM MesaiKayitlari GROUP BY Tarih ORDER BY Tarih ASC";
                    SqlCommand chart1Cmd = new SqlCommand(chart1Query, conn);
                    SqlDataReader reader = chart1Cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        DateTime date = reader.GetDateTime(0);
                        int production = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                        dailyProductionSeries.Points.AddXY(date.ToShortDateString(), production);
                    }
                    reader.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler alınamadı: " + ex.Message);
                }
            }
        }






        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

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
