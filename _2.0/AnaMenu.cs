using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _2._0
{
    public partial class AnaMenu : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=DBHavaSavunmaSistemi;Integrated Security=True;TrustServerCertificate=True;");

        public AnaMenu()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void AnaMenu_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            FuzeAnaliz.Series["Füze Stok"].Points.Clear();
            FuzeAnaliz.Series["Füze Stok"].XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.String;
            FuzeAnaliz.Series["Füze Stok"].IsXValueIndexed = true;

            SqlCommand komut = new SqlCommand("select FUZE_ISIM, FUZE_STOK from DB_Fuze", baglanti);
            SqlDataReader rd = komut.ExecuteReader();

            while (rd.Read())
                FuzeAnaliz.Series["Füze Stok"].Points.AddXY(rd[0], rd[1]);

            rd.Close();
            baglanti.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnFuze_Click(object sender, EventArgs e)
        {
            FuzeMenu fm = new();
            fm.Show();
        }

        private void BtnRadar_Click(object sender, EventArgs e)
        {
            RadarMenu rdm = new();
            rdm.Show();
        }
    }
}
