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
    public partial class KitapListeleFrm : Form
    {
        public KitapListeleFrm()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-BVBMSMJ\\MSSQLSERVER01;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");

        DataSet daset = new DataSet();
        private void kitapListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from kitap ", baglanti);
            adtr.Fill(daset, "kitap");
            dataGridView1.DataSource = daset.Tables["kitap"];
            baglanti.Close();
        }
        private void textBoxBarkodAra_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["kitap"].Clear();
            baglanti.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("select *from kitap where barkodno like '%" + textBoxBarkodAra.Text + "%'", baglanti);
            adapter.Fill(daset, "kitap");
            dataGridView1.DataSource = daset.Tables["kitap"];
            baglanti.Close();
        }
        private void KitapListeleFrm_Load(object sender, EventArgs e)
        {
            kitapListele();
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bu kaydı silmek istediğinizden emin misiniz?", "Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                baglanti.Open();
                SqlCommand cmd = new SqlCommand("delete from kitap where barkodno = @barkodno", baglanti);
                SqlParameter sqlParameter = cmd.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
                cmd.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Silme işlemi gerçekleşti.");
                daset.Tables["kitap"].Clear();

                kitapListele();
                foreach (Control item in Controls)
                {
                    if (item is TextBox)
                    {
                        item.Text = "";
                    }
                }
            }
        }

        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update kitap set barkodno =@barkodno,kitapadi=@kitapadi,kitapyazari=@kitapyazari,yayinevi=@yayinevi,sayfasayisi=@sayfasayisi,kitapturu=@kitapturu,stoksayisi=@stoksayisi,rafno=@rafno,aciklama=@aciklama,kayittarihi=@kayittarihi where barkodno=@barkodno", baglanti);
            komut.Parameters.AddWithValue("@barkodno", textBoxBarkodNo.Text);
            komut.Parameters.AddWithValue("@kitapadi", textBoxKitapAdi.Text);
            komut.Parameters.AddWithValue("@kitapyazari", textBoxKYazari.Text);
            komut.Parameters.AddWithValue("@yayinevi", textBoxYEvi.Text);
            komut.Parameters.AddWithValue("@sayfasayisi", textBoxSayfaSayisi.Text);
            komut.Parameters.AddWithValue("@kitapturu", comboBoxTur.Text);
            komut.Parameters.AddWithValue("@stoksayisi", textBoxStok.Text);
            komut.Parameters.AddWithValue("@rafno", textBoxRafNo.Text);
            komut.Parameters.AddWithValue("@aciklama", textBoxAciklama.Text);

            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Güncelleme işlemi gerçekleşti.");
            daset.Tables["kitap"].Clear();
            kitapListele();
            foreach (Control item in Controls)
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
        }

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxBarkodNo_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sqlCommand = new SqlCommand("select *from kitap where barkodno = @barkodno", baglanti);
            sqlCommand.Parameters.AddWithValue("@barkodno", textBoxBarkodNo.Text);
            SqlDataReader reader = sqlCommand.ExecuteReader();
            if (reader.Read())
            {
                textBoxKitapAdi.Text = reader["kitapadi"].ToString();
                textBoxKYazari.Text = reader["kitapyazari"].ToString();
                textBoxYEvi.Text = reader["yayinevi"].ToString();
                textBoxSayfaSayisi.Text = reader["sayfasayisi"].ToString();
                comboBoxTur.Text = reader["kitapturu"].ToString();
                textBoxStok.Text = reader["stoksayisi"].ToString();
                textBoxRafNo.Text = reader["rafno"].ToString();
                textBoxAciklama.Text = reader["aciklama"].ToString();
            }
            else
            {
                // KAYIT YOKSA TEMİZLE
                textBoxKitapAdi.Clear();
                textBoxKYazari.Clear();
                textBoxYEvi.Clear();
                textBoxSayfaSayisi.Clear();
                comboBoxTur.Text = "";
                textBoxStok.Clear();
                textBoxRafNo.Clear();
                textBoxAciklama.Clear();
            }
            baglanti.Close();
        }
    }
}
