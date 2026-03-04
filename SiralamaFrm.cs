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

namespace Kutuphane_Otomasyonu
{
    public partial class SiralamaFrm : Form
    {
        public SiralamaFrm()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-BVBMSMJ\\MSSQLSERVER01;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        private void SiralamaFrm_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from uye order by okunankitapsayisi desc", baglanti);
            adtr.Fill(daset, "uye");
            dataGridView1.DataSource = daset.Tables["uye"];
            baglanti.Close();
            labelEnCok.Text = "";
            labelEnAz.Text = "";
            labelEnCok.Text = daset.Tables["uye"].Rows[0]["adsoyad"].ToString().Trim()+" => ";
            labelEnCok.Text += daset.Tables["uye"].Rows[0]["okunankitapsayisi"].ToString();
            labelEnAz.Text = daset.Tables["uye"].Rows[dataGridView1.Rows.Count-2]["adsoyad"].ToString().Trim() + " => ";    //bir tanesi boş olduğu ve 0'dan başladığı için -2 'dir son satırdali
            labelEnAz.Text += daset.Tables["uye"].Rows[dataGridView1.Rows.Count - 2]["okunankitapsayisi"].ToString();
        }

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
