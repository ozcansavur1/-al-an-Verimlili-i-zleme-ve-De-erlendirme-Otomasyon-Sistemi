using calısanformu;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace CalisanFormu
{
    public partial class Form1 : Form
    {
        // Bağlantı dizesi
        public static string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Veri_Tabani.mdf;Integrated Security=True;";
        public static int CalisanID;
        public static string TCNo;
        public Form1()
        {

            InitializeComponent();
            this.AcceptButton = btn_girisyap;




        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            // DataDirectory yolunu manuel olarak ayarlıyoruz
            AppDomain.CurrentDomain.SetData("DataDirectory", Application.StartupPath);

            // Veritabanını kontrol et ve oluştur
            CreateDatabaseIfNotExists();

            // Tabloyu kontrol et ve oluştur
            CreateTableIfNotExists();

            CreateWorkRecordsTableIfNotExists();

            CreatePermissionTableIfNotExists();

            

            



        }


        private void CreateDatabaseIfNotExists()
        {
            string databaseFilePath = Path.Combine(AppDomain.CurrentDomain.GetData("DataDirectory").ToString(), "Veri_Tabani.mdf");

            if (!File.Exists(databaseFilePath))
            {
                try
                {
                    // Veritabanı yoksa oluştur
                    string connectionStringMaster = @"Server=(LocalDB)\MSSQLLocalDB;Integrated Security=True;";
                    using (SqlConnection conn = new SqlConnection(connectionStringMaster))
                    {
                        conn.Open();
                        string createDbQuery = $"CREATE DATABASE Veri_Tabani ON (NAME = Veri_Tabani, FILENAME = '{databaseFilePath}')";
                        SqlCommand cmd = new SqlCommand(createDbQuery, conn);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Veritabanı başarıyla oluşturuldu.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı oluşturulamadı: " + ex.Message);
                }
            }
        }

        private void CreateTableIfNotExists()
        {
            // Kullanıcılar tablosunun oluşturulup oluşturulmadığını kontrol et
            string checkTableQuery = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Kullanıcılar') " +
                                     "BEGIN " +
                                     "CREATE TABLE [dbo].[Kullanıcılar] (" +
                                     "[CalisanID] INT PRIMARY KEY IDENTITY(1,1), " +
                                     "[TCNo] NVARCHAR(11) NOT NULL, " +
                                     "[Isim] NVARCHAR(50) NOT NULL, " +
                                     "[Soyisim] NVARCHAR(50) NOT NULL, " +
                                     "[DogumTarihi] DATE NOT NULL, " +
                                     "[TelefonNo] NVARCHAR(15) NOT NULL, " +
                                     "[Cinsiyet] NVARCHAR(10) NOT NULL, " +
                                     "[Pozisyon] NVARCHAR(50) NOT NULL, " +
                                     "[Sifre] NVARCHAR(255) NOT NULL, " +
                                     "[Rol] NVARCHAR(50) NOT NULL, " +
                                     "[IsActive] BIT NOT NULL DEFAULT 1" +
                                     ") END";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(checkTableQuery, conn);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    
                }
            }
        }


        private void btnGiris_Click(object sender, EventArgs e)
        {
            string tckimlikNo = txt_tckimlikno.Text.Trim();
            string sifre = txt_sifre.Text;

            // Alanların boş olup olmadığını kontrol et
            if (string.IsNullOrEmpty(tckimlikNo) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // TC Kimlik No'nun geçerli olup olmadığını kontrol et
            if (!IsValidTCKimlikNo(tckimlikNo))
            {
                MessageBox.Show("Lütfen geçerli bir 11 haneli TC Kimlik No girin.");
                return;
            }

            // Kullanıcı doğrulama işlemi
            string query = "SELECT COUNT(*), Rol, IsActive FROM [dbo].[Kullanıcılar] WHERE TCNo = @TCKimlikNo AND Sifre = @Sifre GROUP BY Rol, IsActive";

            using (SqlConnection conn = new SqlConnection(Form1.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TCKimlikNo", tckimlikNo);
                cmd.Parameters.AddWithValue("@Sifre", sifre);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0); // Kullanıcı var mı?
                        string rol = reader.GetString(1); // Kullanıcı rolü

                        // Null kontrolü ekliyoruz
                        bool isActive = reader.IsDBNull(2) ? true : reader.GetBoolean(2); // IsActive NULL ise true kabul et

                        if (result > 0)
                        {
                            if (!isActive)
                            {
                                MessageBox.Show("Bu kullanıcı devre dışı bırakılmış.");
                                return;
                            }

                            MessageBox.Show("Giriş başarılı.");
                            TCNo = tckimlikNo;

                            if (rol == "Çalışan")
                            {
                                kullanıcı_sayfası kullanici_sayfasiForm = new kullanıcı_sayfası();
                                kullanici_sayfasiForm.Show();
                            }
                            else if (rol == "Yönetici")
                            {
                                admin_sayfası admin_sayfasiForm = new admin_sayfası();
                                admin_sayfasiForm.Show();
                            }
                        }
                        else
                        {
                            MessageBox.Show("TC Kimlik No veya şifre hatalı.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı bulunamadı.");
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        
        private bool IsValidTCKimlikNo(string tckimlikNo)
        {
            
            if (tckimlikNo.Length != 11 || !long.TryParse(tckimlikNo, out _))
                return false;

            
            if (tckimlikNo[0] == '0')
                return false;

            
            return true;
        }




        private void CreateWorkRecordsTableIfNotExists()
        {
            // MesaiKayitlari tablosunun oluşturulup oluşturulmadığını kontrol et
            string checkTableQuery = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MesaiKayitlari') " +
                                     "BEGIN " +
                                     "CREATE TABLE [dbo].[MesaiKayitlari] (" +
                                     "[KayitID] INT PRIMARY KEY IDENTITY(1,1), " +
                                     "[CalisanID] INT NOT NULL, " +
                                     "[MesaiSaati] NVARCHAR(100) NOT NULL, " +
                                     "[UretilenParca] INT NOT NULL, " +
                                     "[GeriBildirim] NVARCHAR(255), " +
                                     "[GenelDurum] INT NOT NULL, " +
                                     "[SaglikDurumu] INT NOT NULL, " +
                                     "[Tarih] DATE NOT NULL" +
                                     ") END";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(checkTableQuery, conn);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Foreign Key kontrolü ve ekleme
                    string checkForeignKeyQuery = "IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_CalisanID') " +
                                                  "BEGIN " +
                                                  "ALTER TABLE [dbo].[MesaiKayitlari] " +
                                                  "ADD CONSTRAINT FK_CalisanID FOREIGN KEY (CalisanID) REFERENCES [dbo].[Kullanıcılar](CalisanID) " +
                                                  "END";

                    SqlCommand foreignKeyCmd = new SqlCommand(checkForeignKeyQuery, conn);
                    foreignKeyCmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Tablo oluşturulamadı: " + ex.Message);
                }
            }
        }

        private void CreatePermissionTableIfNotExists()
        {
            // İzinler tablosunun oluşturulup oluşturulmadığını kontrol et
            string checkTableQuery = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'İzinler') " +
                                     "BEGIN " +
                                     "CREATE TABLE [dbo].[İzinler] (" +
                                     "[İzinID] INT PRIMARY KEY IDENTITY(1,1), " +
                                     "[CalisanID] INT NOT NULL, " +
                                     "[IzinBaslangicTarihi] DATE NOT NULL, " +
                                     "[IzinBitisTarihi] DATE NOT NULL, " +
                                     "[IzinTuru] NVARCHAR(50) NOT NULL, " +
                                     "[Aciklama] NVARCHAR(255)" +
                                     ") END";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(checkTableQuery, conn);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Foreign Key kontrolü ve ekleme
                    string checkForeignKeyQuery = "IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_CalisanID') " +
                                                  "BEGIN " +
                                                  "ALTER TABLE [dbo].[İzinler] " +
                                                  "ADD CONSTRAINT FK_CalisanID FOREIGN KEY (CalisanID) REFERENCES [dbo].[Kullanıcılar](CalisanID) " +
                                                  "END";

                    SqlCommand foreignKeyCmd = new SqlCommand(checkForeignKeyQuery, conn);
                    foreignKeyCmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    
                }
            }
        }

        private void txt_tckimlikno_TextChanged(object sender, EventArgs e)
        {

        }

        private void hakkımızda_Click(object sender, EventArgs e)
        {
            hakkımızda hakkımızdaform = new hakkımızda();
            hakkımızdaform.Show();
        }

        private void lbl_tckimlikno_Click(object sender, EventArgs e)
        {

        }

        private void lbl_sifre_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }


        private void txt_sifre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}