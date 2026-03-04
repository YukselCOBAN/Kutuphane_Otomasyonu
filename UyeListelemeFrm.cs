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
    public partial class UyeListelemeFrm : Form
    {
        public UyeListelemeFrm()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-BVBMSMJ\\MSSQLSERVER01;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");
        private void textBoxTC_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sqlCommand = new SqlCommand("select *from uye where tc like '%"+textBoxTC.Text+"%'", baglanti);
            SqlDataReader reader = sqlCommand.ExecuteReader();
            if (reader.Read())
            {
                textBoxAdSoyad.Text = reader["adsoyad"].ToString();
                textBoxYas.Text = reader["yas"].ToString();
                comboBoxCinsiyet.Text = reader["cinsiyet"].ToString();
                textBoxTel.Text = reader["telefon"].ToString();
                textBoxAdres.Text = reader["adres"].ToString();
                textBoxEmail.Text = reader["email"].ToString();
                textBoxOkunanKitapS.Text = reader["okunankitapsayisi"].ToString();
            }
            else
            {
                // Kayıt yoksa temizle
                textBoxAdSoyad.Clear();
                textBoxYas.Clear();
                comboBoxCinsiyet.Text = "";
                textBoxTel.Clear();
                textBoxAdres.Clear();
                textBoxEmail.Clear();
                textBoxOkunanKitapS.Clear();
            }

            baglanti.Close();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxTC.Text = dataGridView1.CurrentRow.Cells["tc"].Value.ToString();
        }

        DataSet daset = new DataSet();
        private void textBoxAraTc_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["uye"].Clear();
            baglanti.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("select *from uye where tc like '%"+textBoxAraTc.Text+"%'",baglanti);
            adapter.Fill(daset,"uye");
            dataGridView1.DataSource = daset.Tables["uye"];
            baglanti.Close();
        }

        private void buttonİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bu kaydı silmek istediğinizden emin misiniz?","Sil",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                baglanti.Open();
                SqlCommand cmd = new SqlCommand("delete from uye where tc = @tc", baglanti);
                SqlParameter sqlParameter = cmd.Parameters.AddWithValue("@tc", dataGridView1.CurrentRow.Cells["tc"].Value.ToString());
                cmd.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Silme işlemi gerçekleşti.");
                daset.Tables["uye"].Clear();

                uyeListele();
                foreach (Control item in Controls)
                {
                    if (item is TextBox)
                    {
                        item.Text = "";
                    }
                }
            }
        }

        private void uyeListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from uye ",baglanti);
            adtr.Fill(daset, "uye");
            dataGridView1.DataSource = daset.Tables["uye"];
            baglanti.Close();
        }
        private void UyeListelemeFrm_Load(object sender, EventArgs e)
        {
            uyeListele();      
        }

        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update uye set adsoyad = @adsoyad,yas = @yas,cinsiyet=@cinsiyet,telefon=@telefon,adres=@adres,email=@email,okunankitapsayisi=@okunankitapsayisi where tc = @tc",baglanti);
            komut.Parameters.AddWithValue("@tc",textBoxTC.Text);
            komut.Parameters.AddWithValue("@adsoyad", textBoxAdSoyad.Text);
            komut.Parameters.AddWithValue("@yas", textBoxYas.Text);
            komut.Parameters.AddWithValue("@cinsiyet", comboBoxCinsiyet.Text);
            komut.Parameters.AddWithValue("@telefon", textBoxTel.Text);
            komut.Parameters.AddWithValue("@adres", textBoxAdres.Text);
            komut.Parameters.AddWithValue("@email", textBoxEmail.Text);
            komut.Parameters.AddWithValue("@okunankitapsayisi", int.Parse(textBoxOkunanKitapS.Text));
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Güncelleme işlemi gerçekleşti.");

            daset.Tables["uye"].Clear();
            uyeListele();
            foreach (Control item in Controls)
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
        }
    }
}
