using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;
using System.Security.Cryptography.X509Certificates;

namespace _2._0
{
    public partial class Admin : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=DBHavaSavunmaSistemi;Integrated Security=True;TrustServerCertificate=True;");
        public Admin()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void PcrLogin_MouseClick(object sender, MouseEventArgs e)
        {
            

        }

        private void TxtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void PcrLogin_Click(object sender, EventArgs e)
        {

        }

        private void PcrLogin_Click_1(object sender, EventArgs e)
        {

        }

        private void bnLogin_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new(" select * from DB_Personel where PRS_ID=@id and PRS_SIFRE=@sifre", baglanti);
            komut.Parameters.AddWithValue("@id", int.Parse(TxtId.Text));
            komut.Parameters.AddWithValue("@sifre", TxtPass.Text);
            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read())
            {
                string adSoyad = dr["PRS_ADSOYAD"].ToString();
                bool yetki = Convert.ToBoolean(dr["PRS_YETKI"]);
                if (!yetki)
                {
                    baglanti.Close();
                    MessageBox.Show($"Sayın {adSoyad} giriş için yetkiniz bulunmuyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show($"Giriş Başarılı! Hoş geldin, {adSoyad}.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AnaMenu ana = new();
                ana.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı ID veya Şifre girdiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            baglanti.Close();
        }
    }
}
