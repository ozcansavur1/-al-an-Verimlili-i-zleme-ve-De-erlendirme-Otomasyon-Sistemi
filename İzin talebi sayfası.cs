using calısanformu;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CalisanFormu
{
    public partial class İzin_talebi_sayfası : Form
    {
        public İzin_talebi_sayfası()
        {
            InitializeComponent();
            this.AcceptButton = btn_kaydet;

        }

        // İzin talebini veritabanına kaydetmek için metod
        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Formdaki değerleri al
                DateTime izinBaslangic = dateTimePicker1.Value;
                DateTime izinBitis = dateTimePicker2.Value;
                string izinTuru = comboBox1.SelectedItem?.ToString();
                string aciklama = textBox1.Text.Trim();

                // TC Kimlik numarası (Form1'den)
                string tckimlikNo = Form1.TCNo;

                // Hata kontrolleri
                if (izinBaslangic.Date < DateTime.Today)
                {
                    MessageBox.Show("İzin başlangıç tarihi bugünden daha eski olamaz.");
                    return;
                }

                if (izinBitis.Date < izinBaslangic.Date)
                {
                    MessageBox.Show("İzin bitiş tarihi, izin başlangıç tarihinden önce olamaz.");
                    return;
                }

                if (izinBitis.Date == izinBaslangic.Date)
                {
                    MessageBox.Show("İzin başlangıç ve bitiş tarihi aynı gün olamaz.");
                    return;
                }

                if (string.IsNullOrEmpty(izinTuru))
                {
                    MessageBox.Show("Lütfen bir izin türü seçin.");
                    return;
                }

                if (string.IsNullOrEmpty(aciklama))
                {
                    MessageBox.Show("Açıklama alanı boş bırakılamaz.");
                    return;
                }

                if (string.IsNullOrEmpty(tckimlikNo))
                {
                    MessageBox.Show("TC Kimlik numarası boş. Lütfen giriş yapın.");
                    return;
                }

                // Veritabanı bağlantısı
                using (SqlConnection conn = new SqlConnection(Form1.connectionString))
                {
                    conn.Open();

                    // Önce CalisanID'yi al
                    string getCalisanIdQuery = "SELECT CalisanID FROM Kullanıcılar WHERE TCNo = @TCNo";
                    SqlCommand getCalisanIdCmd = new SqlCommand(getCalisanIdQuery, conn);
                    getCalisanIdCmd.Parameters.AddWithValue("@TCNo", tckimlikNo);

                    object calisanIdObj = getCalisanIdCmd.ExecuteScalar();

                    if (calisanIdObj == null)
                    {
                        MessageBox.Show("Geçerli bir kullanıcı bulunamadı. Lütfen sistem yöneticisiyle iletişime geçin.");
                        return;
                    }

                    int calisanId = Convert.ToInt32(calisanIdObj);

                    // İzin kaydını ekle
                    string query = "INSERT INTO İzinler (CalisanID, IzinBaslangicTarihi, IzinBitisTarihi, IzinTuru, Aciklama) " +
                                   "VALUES (@CalisanID, @IzinBaslangicTarihi, @IzinBitisTarihi, @IzinTuru, @Aciklama)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CalisanID", calisanId);
                    cmd.Parameters.AddWithValue("@IzinBaslangicTarihi", izinBaslangic);
                    cmd.Parameters.AddWithValue("@IzinBitisTarihi", izinBitis);
                    cmd.Parameters.AddWithValue("@IzinTuru", izinTuru);
                    cmd.Parameters.AddWithValue("@Aciklama", aciklama);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("İzin talebiniz başarıyla kaydedildi.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        // Form yüklendiğinde izin türleri doldurulabilir (örnek)
        private void İzin_talebi_sayfası_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txt_izindurumu izin_durumuForm = new txt_izindurumu();
            izin_durumuForm.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
            this.Hide();
        }
    }
}
