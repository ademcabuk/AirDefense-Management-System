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
    public partial class FuzeMenu : Form
    {
        public FuzeMenu()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=DBHavaSavunmaSistemi;Integrated Security=True;TrustServerCertificate=True;");
        private void FuzeListele()
        {
            baglanti.Open();
            SqlCommand komut = new("select * from DB_Fuze", baglanti);
            SqlDataAdapter da = new(komut);
            DataTable dt = new();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }
        private void FuzeMenu_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            FuzeListele();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void listele_Click(object sender, EventArgs e)
        {
            FuzeListele();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

                ttxtID.Text = satir.Cells[0].Value?.ToString();
                txtIsim.Text = satir.Cells[1].Value?.ToString();
                txtMenzil.Text = satir.Cells[2].Value?.ToString();
                txtAlan.Text = satir.Cells[3].Value?.ToString();
                txtStok.Text = satir.Cells[4].Value?.ToString();
                txtMaliyet.Text = satir.Cells[5].Value?.ToString();
            }
        }

        private void txtKaydet_Click(object sender, EventArgs e)
        {
        
            if (string.IsNullOrWhiteSpace(txtIsim.Text) ||
                string.IsNullOrWhiteSpace(txtMaliyet.Text) ||
                string.IsNullOrWhiteSpace(txtAlan.Text) ||
                string.IsNullOrWhiteSpace(txtMenzil.Text) ||
                string.IsNullOrWhiteSpace(txtStok.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Eksik Veri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int menzil, alan, stok;
            decimal maliyet;
            if (!int.TryParse(txtMenzil.Text, out menzil) ||
                !int.TryParse(txtAlan.Text, out alan) ||
                !int.TryParse(txtStok.Text, out stok) ||
                !decimal.TryParse(txtMaliyet.Text, out maliyet))
            {
                MessageBox.Show("Lütfen Menzil, Etki Alanı, Stok ve Maliyet kısımlarına sadece geçerli sayılar girin!", "Hatalı Veri Formatı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into DB_Fuze (FUZE_ISIM, FUZE_MENZIL, FUZE_ETKIALAN, FUZE_STOK, FUZE_MALIYET) values (@isim, @menzil, @alan, @stok, @maliyet)", baglanti);

            komut.Parameters.AddWithValue("@isim", txtIsim.Text);
            komut.Parameters.AddWithValue("@menzil", menzil);
            komut.Parameters.AddWithValue("@alan", alan);
            komut.Parameters.AddWithValue("@stok", stok);
            komut.Parameters.AddWithValue("@maliyet", maliyet);

            komut.ExecuteNonQuery();
            baglanti.Close();
            FuzeListele();
            MessageBox.Show("Yeni füze başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    
}
