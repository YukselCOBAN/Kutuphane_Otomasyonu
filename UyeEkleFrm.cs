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
    public partial class UyeEkleFrm : Form
    {
        public UyeEkleFrm()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-BVBMSMJ\\MSSQLSERVER01;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");


        private void buttonİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void buttonEkle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into uye(tc,adsoyad,yas,cinsiyet,telefon,adres,email,okunankitapsayisi) values(@tc,@adsoyad,@yas,@cinsiyet,@telefon,@adres,@email,@okunankitapsayisi)", baglanti);

            komut.Parameters.AddWithValue("@tc", textBoxTC.Text);
            komut.Parameters.AddWithValue("@adsoyad", textBoxAdSoyad.Text);
            komut.Parameters.AddWithValue("@yas", textBoxYas.Text);
            komut.Parameters.AddWithValue("@cinsiyet", comboBoxCinsiyet.Text);
            komut.Parameters.AddWithValue("@telefon", textBoxTel.Text);
            komut.Parameters.AddWithValue("@adres", textBoxAdres.Text);
            komut.Parameters.AddWithValue("@email", textBoxEmail.Text);
            komut.Parameters.AddWithValue("@okunankitapsayisi", int.Parse(textBoxOkunanKitapS.Text));

            komut.ExecuteNonQuery();

            baglanti.Close();
            MessageBox.Show("Üye kaydı yapıldı. ");


            foreach (Control item in Controls)
            {
                if(item is TextBox)
                {
                    if(item != textBoxOkunanKitapS)
                    { 
                        item.Text = "";
                    }
                }
            }
        }

        private void UyeEkleFrm_Load(object sender, EventArgs e)
        {
            comboBoxCinsiyet.SelectedIndex = 0;
        }
    }
}
