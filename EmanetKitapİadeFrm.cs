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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Kutuphane_Otomasyonu
{
    public partial class EmanetKitapİadeFrm : Form
    {
        public EmanetKitapİadeFrm()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-BVBMSMJ\\MSSQLSERVER01;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        private void emanetListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from EmanetKitaplar", baglanti);
            adtr.Fill(daset, "EmanetKitaplar");
            dataGridView1.DataSource = daset.Tables["EmanetKitaplar"];
            baglanti.Close();
        }
        private void EmanetKitapİadeFrm_Load(object sender, EventArgs e)
        {
            emanetListele();
        }

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxTcAra_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["EmanetKitaplar"].Clear();
            baglanti.Open();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select *from EmanetKitaplar where tc like '%"+textBoxTcAra.Text+"%'",baglanti);
            sqlDataAdapter.Fill(daset,"EmanetKitaplar");
            baglanti.Close();
            if(textBoxTcAra.Text == "")
            {
                daset.Tables["EmanetKitaplar"].Clear();
                emanetListele();
            }
        }

        private void textBoxBarkodNoAra_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["EmanetKitaplar"].Clear();
            baglanti.Open();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select *from EmanetKitaplar where barkodno like '%" + textBoxBarkodNoAra.Text + "%'", baglanti);
            sqlDataAdapter.Fill(daset, "EmanetKitaplar");
            baglanti.Close();
            if (textBoxBarkodNoAra.Text == "")
            {
                daset.Tables["EmanetKitaplar"].Clear();
                emanetListele();
            }
        }

        private void buttonTeslimAl_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from EmanetKitaplar where tc = @tc and barkodno = @barkodno", baglanti);
            komut.Parameters.AddWithValue("@tc", dataGridView1.CurrentRow.Cells["tc"].Value.ToString());
            komut.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
            komut.ExecuteNonQuery();

            SqlCommand komut2 = new SqlCommand("update kitap set stoksayisi = stoksayisi + '" + dataGridView1.CurrentRow.Cells["kitapsayisi"].Value.ToString() +"'where barkodno = @barkodno", baglanti);
            komut2.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
            komut2.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap(lar) iade edildi.","Bilgi");

            daset.Tables["EmanetKitaplar"].Clear();
            emanetListele();
        }
    }
}
