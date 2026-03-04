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
    public partial class KitapEkleFrm : Form
    {
        public KitapEkleFrm()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-BVBMSMJ\\MSSQLSERVER01;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into kitap(barkodno,kitapadi,kitapyazari,yayinevi,sayfasayisi,kitapturu,stoksayisi,rafno,aciklama,kayittarihi) values(@barkodno,@kitapadi,@kitapyazari,@yayinevi,@sayfasayisi,@kitapturu,@stoksayisi,@rafno,@aciklama,@kayittarihi)", baglanti);
            komut.Parameters.AddWithValue("@barkodno", textBoxBarkodNo.Text);
            komut.Parameters.AddWithValue("@kitapadi", textBoxKitapAdi.Text);
            komut.Parameters.AddWithValue("@kitapyazari", textBoxKYazari.Text);
            komut.Parameters.AddWithValue("@yayinevi", textBoxYEvi.Text);
            komut.Parameters.AddWithValue("@sayfasayisi", textBoxSayfaSayisi.Text);
            komut.Parameters.AddWithValue("@kitapturu", comboBoxTur.Text);
            komut.Parameters.AddWithValue("@stoksayisi", textBoxStok.Text);
            komut.Parameters.AddWithValue("@rafno", textBoxRafNo.Text);
            komut.Parameters.AddWithValue("@aciklama", textBoxAciklama.Text);
            komut.Parameters.AddWithValue("@kayittarihi", DateTime.Now.ToShortDateString());

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Kitap kaydı yapıldı. ");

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
