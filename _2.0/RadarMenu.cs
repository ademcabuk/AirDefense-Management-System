using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace _2._0
{
    public partial class RadarMenu : Form
    {
        public RadarMenu()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=DBHavaSavunmaSistemi;Integrated Security=True;TrustServerCertificate=True;");

        private void RdrListele()
        {
            baglanti.Open();
            SqlCommand komut = new("select * from DB_Radar", baglanti);
            SqlDataAdapter da = new(komut);
            DataTable dt = new();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }
        private void RadarMenu_Load(object sender, EventArgs e)
        {
            RdrListele();

            baglanti.Open();
            SqlCommand komut = new("select FUZE_ISIM from DB_Fuze", baglanti);
            SqlDataReader rd = komut.ExecuteReader();
            while (rd.Read())
                cmbFuze.Items.Add(rd["FUZE_ISIM"].ToString());
            baglanti.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];
                txtID.Text = satir.Cells[0].Value?.ToString();

            }
        }

        private void btnImha_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) || string.IsNullOrWhiteSpace(cmbFuze.Text))
            {
                MessageBox.Show("Lütfen radar ID ve ateşlenecek füzeyi seçtiğinizden emin olunuz.", "Eksik Parametre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (baglanti.State == ConnectionState.Closed)
                baglanti.Open();

            try
            {
                SqlCommand komutRadar = new("SELECT RDR_Mesafe FROM DB_Radar WHERE ID=@rdrid", baglanti);
                komutRadar.Parameters.AddWithValue("@rdrid", int.Parse(txtID.Text));

                object mesafeSonucu = komutRadar.ExecuteScalar();
                if (mesafeSonucu == null)
                {
                    MessageBox.Show("Bu ID'ye ait bir radar tespit edilemedi.", "Hedef Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int mesafe = Convert.ToInt32(mesafeSonucu);

                SqlCommand komutFuze = new("SELECT FUZE_ID, FUZE_MENZIL, FUZE_STOK FROM DB_Fuze WHERE FUZE_ISIM=@isim", baglanti);
                komutFuze.Parameters.AddWithValue("@isim", cmbFuze.Text);

                int fuzeId = 0;
                using (SqlDataReader reader = komutFuze.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int fuzeMenzil = Convert.ToInt32(reader["FUZE_MENZIL"]);
                        int fuzeStok = Convert.ToInt32(reader["FUZE_STOK"]);
                        fuzeId = Convert.ToInt32(reader["FUZE_ID"]);

                        if (fuzeStok <= 0)
                        {
                            MessageBox.Show("Seçilen mühimmatın stoğu tükenmiştir!", "Kritik Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        if (mesafe > fuzeMenzil)
                        {
                            MessageBox.Show($"Hedef menzil dışında! (Hedef: {mesafe}km, Füze: {fuzeMenzil}km)", "Başarısız Kilitlenme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Veritabanında böyle bir füze bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                string imhaSorgusu = @"DELETE FROM DB_Radar WHERE ID = @rdrid; 
                               UPDATE DB_Fuze SET FUZE_STOK = FUZE_STOK - 1 WHERE FUZE_ID = @fuzeId;";

                SqlCommand komutImha = new SqlCommand(imhaSorgusu, baglanti);
                komutImha.Parameters.AddWithValue("@rdrid", int.Parse(txtID.Text));
                komutImha.Parameters.AddWithValue("@fuzeId", fuzeId);

                komutImha.ExecuteNonQuery();

                MessageBox.Show("Hedef başarıyla imha edildi!\nRadar temizlendi ve mühimmat stoğu güncellendi.", "Operasyon Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İmha sekansında kritik sistem hatası: " + ex.Message, "Sistem Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }

            RdrListele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Lütfen imha edilecek radarın ID'sini giriniz.", "Eksik Parametre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }

            try
            {
         
                SqlCommand komutRadar = new("SELECT RDR_Mesafe FROM DB_Radar WHERE ID=@rdrid", baglanti);
                komutRadar.Parameters.AddWithValue("@rdrid", int.Parse(txtID.Text));

                object mesafeSonucu = komutRadar.ExecuteScalar();

                if (mesafeSonucu == null)
                {
                    MessageBox.Show("Bu ID'ye ait bir radar tespit edilemedi.", "Hedef Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int mesafe = Convert.ToInt32(mesafeSonucu);

                SqlCommand komutFuze = new("exec enUygunFuze @mesafe", baglanti);
                komutFuze.Parameters.AddWithValue("@mesafe", mesafe);

                object secilenFuze = komutFuze.ExecuteScalar();

             
                if (secilenFuze == null || secilenFuze == DBNull.Value)
                {
                    MessageBox.Show("Bu menzile ulaşabilecek stokta mühimmat bulunamadı veya stok tükendi!", "Kritik Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; 
                }
                string imhaSorgusu = @"DELETE FROM DB_Radar WHERE ID = @rdrid;";

                SqlCommand komutImha = new SqlCommand(imhaSorgusu, baglanti);
                komutImha.Parameters.AddWithValue("@rdrid", int.Parse(txtID.Text));

                komutImha.ExecuteNonQuery();

                MessageBox.Show("Hedef başarıyla imha edildi!\nEn uygun mühimmat kullanıldı ve stok güncellendi.", "Operasyon Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İmha sekansında kritik sistem hatası: " + ex.Message, "Sistem Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
            RdrListele();
        }
    }
}
