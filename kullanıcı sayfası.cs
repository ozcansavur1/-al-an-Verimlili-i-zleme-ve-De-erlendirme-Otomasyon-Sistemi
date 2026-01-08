using CalisanFormu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calısanformu
{
    public partial class kullanıcı_sayfası : BaseForm
    {
        public kullanıcı_sayfası()
        {
            InitializeComponent();
            this.AcceptButton = btn_kaydet;
        }

        private void lbl_tckimlikno_Click(object sender, EventArgs e)
        {

        }

        private void kullanıcı_sayfası_Load(object sender, EventArgs e)
        {
            LoadUserName();

            CustomizeTrackBar(trackBar1);
            CustomizeTrackBar(trackBar2);

            // TrackBar'a sayılar ekle
            AddTrackBarLabels(trackBar1, 0, 10); // trackBar1 için 1'den 10'a kadar
            AddTrackBarLabels(trackBar2, 0, 10); // trackBar2 için 1'den 10'a kadar

            
            

        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Formdaki değerleri al
                string mesaiSaati = combobox_mesaisaati.SelectedItem?.ToString();
                string parcaSayisiText = txt_parcasayisi.Text.Trim();
                int genelDurum = trackBar1.Value;
                int saglikDurumu = trackBar2.Value;
                string geriBildirim = textBox1.Text.Trim(); // Geri bildirim isteğe bağlı

                // Hata kontrolleri
                if (string.IsNullOrEmpty(mesaiSaati))
                {
                    MessageBox.Show("Lütfen bir mesai saati seçin.");
                    return;
                }

                if (string.IsNullOrEmpty(parcaSayisiText) || !int.TryParse(parcaSayisiText, out int uretimParca) || uretimParca < 0)
                {
                    MessageBox.Show("Üretilen parça sayısı sadece pozitif bir sayı olmalı ve boş bırakılamaz.");
                    return;
                }

                if (genelDurum == 0)
                {
                    MessageBox.Show("Genel durum için bir değer seçmelisiniz.");
                    return;
                }

                if (saglikDurumu == 0)
                {
                    MessageBox.Show("Sağlık durumu için bir değer seçmelisiniz.");
                    return;
                }

                DateTime tarih = DateTime.Now;

                // TCNo bilgisini al (Form1'den veya başka bir kaynaktan)
                string tckimlikNo = Form1.TCNo; // Giriş yapan kullanıcının TC Kimlik No'su

                if (string.IsNullOrEmpty(tckimlikNo))
                {
                    MessageBox.Show("TC Kimlik numarası boş. Lütfen giriş yapın.");
                    return;
                }

                // Veritabanı işlemleri
                using (SqlConnection conn = new SqlConnection(Form1.connectionString)) // Form1'deki bağlantıyı kullan
                {
                    conn.Open();

                    // Önce CalisanID'yi al
                    string getCalisanIdQuery = "SELECT CalisanID FROM Kullanıcılar WHERE TCNo = @TCNo";
                    SqlCommand getCalisanIdCmd = new SqlCommand(getCalisanIdQuery, conn);
                    getCalisanIdCmd.Parameters.AddWithValue("@TCNo", tckimlikNo);

                    object calisanIdObj = getCalisanIdCmd.ExecuteScalar();

                    // Eğer çalışan bulunamazsa
                    if (calisanIdObj == null)
                    {
                        MessageBox.Show("Geçerli bir kullanıcı bulunamadı. Lütfen sistem yöneticisiyle iletişime geçin.");
                        return;
                    }

                    int calisanId = Convert.ToInt32(calisanIdObj); // Çalışan ID'sini al

                    string checkRecordQuery = "SELECT COUNT(*) FROM MesaiKayitlari " +
                                      "WHERE CalisanID = (SELECT CalisanID FROM Kullanıcılar WHERE TCNo = @TCNo) " +
                                      "AND CONVERT(DATE, Tarih) = @Tarih";

                    SqlCommand checkCmd = new SqlCommand(checkRecordQuery, conn);
                    checkCmd.Parameters.AddWithValue("@TCNo", tckimlikNo);
                    checkCmd.Parameters.AddWithValue("@Tarih", tarih.Date);

                    int recordCount = (int)checkCmd.ExecuteScalar();

                    if (recordCount > 0)
                    {
                        MessageBox.Show("Bu tarih için zaten veri kaydettiniz.");
                        return;
                    }

                    // Mesai kaydını ekle
                    string query = "INSERT INTO MesaiKayitlari (CalisanID, MesaiSaati, UretilenParca, GeriBildirim, GenelDurum, SaglikDurumu, Tarih) " +
                                   "VALUES (@CalisanID, @MesaiSaati, @UretilenParca, @GeriBildirim, @GenelDurum, @SaglikDurumu, @Tarih)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CalisanID", calisanId);
                    cmd.Parameters.AddWithValue("@MesaiSaati", mesaiSaati);
                    cmd.Parameters.AddWithValue("@UretilenParca", uretimParca);
                    cmd.Parameters.AddWithValue("@GeriBildirim", geriBildirim);
                    cmd.Parameters.AddWithValue("@GenelDurum", genelDurum);
                    cmd.Parameters.AddWithValue("@SaglikDurumu", saglikDurumu);
                    cmd.Parameters.AddWithValue("@Tarih", tarih);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Veri başarıyla kaydedildi.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void AddTrackBarLabels(TrackBar trackBar, int min, int max)
        {
            // TrackBar'ın altında sayılar göstermek için bir Panel ekleyin
            Panel labelPanel = new Panel
            {
                Size = new Size(trackBar.Width, 30),  // Panel yüksekliğini 30 piksele yükseltin
                Location = new Point(trackBar.Left, trackBar.Bottom), // TrackBar'ın altına yerleştir
                BackColor = Color.White // Şeffaf arka plan
            };
            this.Controls.Add(labelPanel);

            // Min'den Max'e kadar olan değerler için etiketler oluştur
            int labelWidth = trackBar.Width / (max - min + 1);  // Eşit aralıklı etiket genişliği

            for (int i = min; i <= max; i++)
            {
                Label label = new Label
                {
                    Text = i.ToString(),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(labelWidth, 20),  // Her bir Label için eşit genişlik
                    Location = new Point((i - min) * labelWidth, 5),  // TrackBar altında düzgün yerleşim
                    ForeColor = Color.Black // Yazı rengi
                };
                labelPanel.Controls.Add(label);
            }
        }
        private void LoadUserName()
        {
            try
            {
                // TCKimlikNo'yu al (Form1'den veya ilgili kaynaktan)
                string tckimlikNo = Form1.TCNo; // TC Kimlik No'su giriş yapan kullanıcıdan alınmıştı

                if (string.IsNullOrEmpty(tckimlikNo))
                {
                    label6.Text = "Kullanıcı kimliği boş.";
                    return;
                }

                using (SqlConnection conn = new SqlConnection(Form1.connectionString))
                {
                    conn.Open();

                    // Kullanıcı adı için sorgu
                    string query = "SELECT Isim, Soyisim FROM Kullanıcılar WHERE TCNo = @TCNo";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TCNo", tckimlikNo);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Kullanıcı ismi ve soyismi
                        string isim = reader["Isim"].ToString();
                        string soyisim = reader["Soyisim"].ToString();

                        label6.Text = "Merhaba, " + isim + " " + soyisim;
                    }
                    else
                    {
                        label6.Text = "Kullanıcı bulunamadı.";
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                label6.Text = "Bir hata oluştu: " + ex.Message;
            }
        }






        private void button1_Click(object sender, EventArgs e)
        {
            İzin_talebi_sayfası izin_Talebi_SayfasıForm = new İzin_talebi_sayfası();
            izin_Talebi_SayfasıForm.Show();
        }

        private void txt_sifre_TextChanged(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
