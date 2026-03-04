using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kutuphane_Otomasyonu
{
    public partial class AnasayfaFrm : Form
    {
        public AnasayfaFrm()
        {
            InitializeComponent();

            this.BackgroundImage = Image.FromFile(@"C:\Users\Yuksel\Downloads\arkaPlan.jpg");

          
            this.BackgroundImageLayout = ImageLayout.Stretch; 

            groupBox1.BackColor = Color.Transparent;
            groupBox2.BackColor = Color.Transparent;
            groupBox3.BackColor = Color.Transparent;
            groupBox4.BackColor = Color.Transparent;

            groupBox1.ForeColor = Color.Black;
            groupBox1.Font = new Font("Segoe UI", 12, FontStyle.Bold); 

            groupBox2.ForeColor = Color.Black; 
            groupBox2.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            groupBox3.ForeColor = Color.Black;
            groupBox3.Font = new Font("Segoe UI", 12, FontStyle.Bold); 

            groupBox4.ForeColor = Color.Black;
            groupBox4.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            buttonCikis.ForeColor = Color.Black;
            buttonCikis.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            this.DoubleBuffered = true;
        }
        private void btnUEkleme_Click(object sender, EventArgs e)
        {
            UyeEkleFrm uyeEkleFrm = new UyeEkleFrm();
            uyeEkleFrm.ShowDialog();
        }

        private void btnUList_Click(object sender, EventArgs e)
        {
            UyeListelemeFrm uyeListelemeFrm = new UyeListelemeFrm();
            uyeListelemeFrm.ShowDialog();
        }

        private void btnKEkleme_Click(object sender, EventArgs e)
        {
            KitapEkleFrm kitapEkleFrm = new KitapEkleFrm();
            kitapEkleFrm.ShowDialog();
        }

        private void btnKList_Click(object sender, EventArgs e)
        {
            KitapListeleFrm kitapListeleFrm = new KitapListeleFrm();
            kitapListeleFrm.ShowDialog();
        }

        private void btnEVerme_Click(object sender, EventArgs e)
        {
            EmanetKitapVerFrm emanetKitapVerFrm = new EmanetKitapVerFrm();
            emanetKitapVerFrm.ShowDialog();
        }

        private void buttonCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEList_Click(object sender, EventArgs e)
        {
            EmanetKitapListeleFrm emanetKitapListeleFrm = new EmanetKitapListeleFrm();
            emanetKitapListeleFrm.ShowDialog();
        }

        private void btnEIade_Click(object sender, EventArgs e)
        {
            EmanetKitapİadeFrm emanetKitapİadeFrm = new EmanetKitapİadeFrm();
            emanetKitapİadeFrm.ShowDialog();
        }

        private void btnSiralama_Click(object sender, EventArgs e)
        {
            SiralamaFrm sirala = new SiralamaFrm();
            sirala.ShowDialog();
        }

        private void btnGrafik_Click(object sender, EventArgs e)
        {
            Grafik grafik = new Grafik();
            grafik.ShowDialog();
        }
    }
}
