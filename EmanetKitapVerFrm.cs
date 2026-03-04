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
    public partial class EmanetKitapVerFrm : Form
    {
        public EmanetKitapVerFrm()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-BVBMSMJ\\MSSQLSERVER01;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        private void buttonİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sepetListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from sepet",baglanti);
            adtr.Fill(daset, "sepet");
            dataGridView1.DataSource = daset.Tables["sepet"];
            baglanti.Close();

        }
        private void buttonEkle_Click(object sender, EventArgs e)
        {
            int ekleAdet = int.Parse(textBoxKitapSayisi.Text);

            if (ekleAdet <= 0)
            {
                MessageBox.Show("Eklemek istediğiniz kitap sayısı sıfır veya negatif olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            baglanti.Open();
            SqlCommand stokKomut = new SqlCommand("select stoksayisi from kitap where barkodno=@barkodno", baglanti);
            stokKomut.Parameters.AddWithValue("@barkodno", textBoxBarkodNo.Text);
            object stokObj = stokKomut.ExecuteScalar();
            int stok = (stokObj != DBNull.Value && stokObj != null) ? Convert.ToInt32(stokObj) : 0;
            baglanti.Close();

            if (ekleAdet > stok)
            {
                MessageBox.Show($"Sepete eklemek istediğiniz kitap sayısı stoktan fazla! Stok: {stok}", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into sepet(barkodno,kitapadi,yazari,yayinevi,sayfasayisi,kitapsayisi,teslimtarihi,iadetarihi) values(@barkodno,@kitapadi,@yazari,@yayinevi,@sayfasayisi,@kitapsayisi,@teslimtarihi,@iadetarihi)", baglanti);
            komut.Parameters.AddWithValue("@barkodno", textBoxBarkodNo.Text);
            komut.Parameters.AddWithValue("@kitapadi", textBoxKAdi.Text);
            komut.Parameters.AddWithValue("@yazari", textBoxYazar.Text);
            komut.Parameters.AddWithValue("@yayinevi", textBoxYEvi.Text);
            komut.Parameters.AddWithValue("@sayfasayisi", textBoxSayfaSayisi.Text);
            komut.Parameters.AddWithValue("@kitapsayisi", ekleAdet);
            komut.Parameters.AddWithValue("@teslimtarihi", dateTimePickerTeslimT.Text);
            komut.Parameters.AddWithValue("@iadetarihi", dateTimePickerIadeT.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Kitap(lar) sepete eklendi.", "Ekleme İşlemi");

            daset.Tables["sepet"].Clear();
            sepetListele();
            lblSepetKitapS.Text = "";
            kitapSayisi();

            foreach (Control item in groupBoxKitapBilgi.Controls)
            {
                if (item is TextBox && item != textBoxKitapSayisi)
                {
                    item.Text = "";
                }
            }
        }

        private void kitapSayisi()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select sum(kitapsayisi) from sepet", baglanti);
            object result = komut.ExecuteScalar();
            int toplam = (result != DBNull.Value && result != null) ? Convert.ToInt32(result) : 0;

            lblSepetKitapS.Text = toplam.ToString();
            baglanti.Close();
        }

        private void EmanetKitapVerFrm_Load(object sender, EventArgs e)
        {
            sepetListele();
            kitapSayisi();
        }

        private void textBoxTC_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxTC.Text))
            {
                textBoxAdSoyad.Clear();
                textBoxYas.Clear();
                textBoxTel.Clear();
                lblKayitliKitapS.Text = "0";
                return;
            }

            baglanti.Open();

            SqlCommand komut = new SqlCommand("select * from uye where tc = @tc", baglanti);
            komut.Parameters.AddWithValue("@tc", textBoxTC.Text);
            SqlDataReader read = komut.ExecuteReader();

            if (read.Read())
            {
                textBoxAdSoyad.Text = read["adsoyad"].ToString();
                textBoxYas.Text = read["yas"].ToString();
                textBoxTel.Text = read["telefon"].ToString();
            }
            else
            {
                textBoxAdSoyad.Clear();
                textBoxYas.Clear();
                textBoxTel.Clear();
            }

            read.Close(); 

            SqlCommand komut2 = new SqlCommand("select sum(kitapsayisi) from emanetkitaplar where tc = @tc", baglanti);
            komut2.Parameters.AddWithValue("@tc", textBoxTC.Text);
            object result = komut2.ExecuteScalar();
            lblKayitliKitapS.Text = (result != DBNull.Value && result != null) ? result.ToString() : "0";

            baglanti.Close();
        }

        private void textBoxBarkodNo_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "select * from kitap where barkodno = @barkod", baglanti);

            komut.Parameters.AddWithValue("@barkod", textBoxBarkodNo.Text);

            SqlDataReader reader = komut.ExecuteReader();

            if (reader.Read())
            {
                textBoxKAdi.Text = reader["kitapadi"].ToString();
                textBoxYazar.Text = reader["kitapyazari"].ToString();
                textBoxYEvi.Text = reader["yayinevi"].ToString();
                textBoxSayfaSayisi.Text = reader["sayfasayisi"].ToString();
            }
            else
            {
                textBoxKAdi.Clear();
                textBoxYazar.Clear();
                textBoxYEvi.Clear();
                textBoxSayfaSayisi.Clear();
            }

            reader.Close();
            baglanti.Close();
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bu kaydı silmek istediğinizden emin misiniz ? ","Uyarı",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                baglanti.Open();
                SqlCommand sqlCommand = new SqlCommand("delete from sepet where barkodno = '" + dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString() + "'", baglanti);
                sqlCommand.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Silme işlemi yapıldı.", "Silme İşlemi");
                daset.Tables["sepet"].Clear();
                sepetListele();
                lblSepetKitapS.Text = "";
                kitapSayisi();
            }
        }

        private void buttonTeslimEt_Click(object sender, EventArgs e)
        {
           
            if (lblSepetKitapS.Text !="")
            {
                if ((lblKayitliKitapS.Text == "" && int.Parse(lblSepetKitapS.Text)<=3) || (lblKayitliKitapS.Text !="" && (int.Parse(lblKayitliKitapS.Text)+int.Parse(lblSepetKitapS.Text)<=3)))
                {
                    if(textBoxTC.Text !="" && textBoxAdSoyad.Text !="" && textBoxYas.Text != "" && textBoxTel.Text !="")
                    {
                        for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                        {
                            int sepettekiAdet = int.Parse(dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString());
                            string barkod = dataGridView1.Rows[i].Cells["barkodno"].Value.ToString();
                            string kitapAdi = dataGridView1.Rows[i].Cells["kitapadi"].Value.ToString();

                            baglanti.Open();

                            SqlCommand stokKomut = new SqlCommand("select stoksayisi from kitap where barkodno=@barkodno", baglanti);
                            stokKomut.Parameters.AddWithValue("@barkodno", barkod);
                            int stok = Convert.ToInt32(stokKomut.ExecuteScalar());

                            if (sepettekiAdet > stok)
                            {
                                baglanti.Close();
                                MessageBox.Show($"{kitapAdi} kitabının stok miktarı yetersiz! Stok: {stok}", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            SqlCommand komut = new SqlCommand(
                                "insert into emanetkitaplar(tc,adsoyad,yas,telefon,barkodno,kitapadi,yazari,yayinevi,sayfasayisi,kitapsayisi,teslimtarihi,iadetarihi) " +
                                "values(@tc,@adsoyad,@yas,@telefon,@barkodno,@kitapadi,@yazari,@yayinevi,@sayfasayisi,@kitapsayisi,@teslimtarihi,@iadetarihi)", baglanti);

                            komut.Parameters.AddWithValue("@tc", textBoxTC.Text);
                            komut.Parameters.AddWithValue("@adsoyad", textBoxAdSoyad.Text);
                            komut.Parameters.AddWithValue("@yas", textBoxYas.Text);
                            komut.Parameters.AddWithValue("@telefon", textBoxTel.Text);
                            komut.Parameters.AddWithValue("@barkodno", barkod);
                            komut.Parameters.AddWithValue("@kitapadi", kitapAdi);
                            komut.Parameters.AddWithValue("@yazari", dataGridView1.Rows[i].Cells["yazari"].Value.ToString());
                            komut.Parameters.AddWithValue("@yayinevi", dataGridView1.Rows[i].Cells["yayinevi"].Value.ToString());
                            komut.Parameters.AddWithValue("@sayfasayisi", dataGridView1.Rows[i].Cells["sayfasayisi"].Value.ToString());
                            komut.Parameters.AddWithValue("@kitapsayisi", sepettekiAdet);
                            komut.Parameters.AddWithValue("@teslimtarihi", dataGridView1.Rows[i].Cells["teslimtarihi"].Value.ToString());
                            komut.Parameters.AddWithValue("@iadetarihi", dataGridView1.Rows[i].Cells["iadetarihi"].Value.ToString());
                            komut.ExecuteNonQuery();

                            SqlCommand komut2 = new SqlCommand(
                                "update uye set okunankitapsayisi = okunankitapsayisi + @adet where tc=@tc", baglanti);
                            komut2.Parameters.AddWithValue("@adet", sepettekiAdet);
                            komut2.Parameters.AddWithValue("@tc", textBoxTC.Text);
                            komut2.ExecuteNonQuery();

                            SqlCommand komut3 = new SqlCommand(
                                "update kitap set stoksayisi = stoksayisi - @adet where barkodno=@barkodno", baglanti);
                            komut3.Parameters.AddWithValue("@adet", sepettekiAdet);
                            komut3.Parameters.AddWithValue("@barkodno", barkod);
                            komut3.ExecuteNonQuery();

                            baglanti.Close();
                        }

                        baglanti.Open();
                        SqlCommand komut4 = new SqlCommand("delete from sepet",baglanti);
                        komut4.ExecuteNonQuery();
                        baglanti.Close();

                        MessageBox.Show("Kitap(lar) emanet edildi.");
                        daset.Tables["sepet"].Clear();
                        sepetListele();
                        textBoxTC.Text = "";

                        lblSepetKitapS.Text = "";
                        kitapSayisi();

                        lblKayitliKitapS.Text = "";

                    }
                    else
                    {
                        MessageBox.Show("Önce üyeyi seçmeniz gerekir ! ","Uyarı");
                    }
                }
                else
                {
                    MessageBox.Show("Emanet kitap sayısı 3'ten fazla olamaz !","Uyarı");
                }

            }
            else
            {
                MessageBox.Show("Önce sepete kitap ekleyiniz ! ","Uyarı");
            }
        }
    }
}
