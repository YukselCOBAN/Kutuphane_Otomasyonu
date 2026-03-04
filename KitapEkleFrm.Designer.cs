namespace Kutuphane_Otomasyonu
{
    partial class KitapEkleFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxBarkodNo = new System.Windows.Forms.TextBox();
            this.textBoxKitapAdi = new System.Windows.Forms.TextBox();
            this.textBoxKYazari = new System.Windows.Forms.TextBox();
            this.textBoxYEvi = new System.Windows.Forms.TextBox();
            this.textBoxSayfaSayisi = new System.Windows.Forms.TextBox();
            this.textBoxStok = new System.Windows.Forms.TextBox();
            this.textBoxRafNo = new System.Windows.Forms.TextBox();
            this.textBoxAciklama = new System.Windows.Forms.TextBox();
            this.labelBarkod = new System.Windows.Forms.Label();
            this.labelKAdi = new System.Windows.Forms.Label();
            this.labelYazar = new System.Windows.Forms.Label();
            this.labelYEvi = new System.Windows.Forms.Label();
            this.labelSSayisi = new System.Windows.Forms.Label();
            this.labelTur = new System.Windows.Forms.Label();
            this.labelRafNo = new System.Windows.Forms.Label();
            this.labelStokS = new System.Windows.Forms.Label();
            this.labelAciklama = new System.Windows.Forms.Label();
            this.buttonEkle = new System.Windows.Forms.Button();
            this.buttonIptal = new System.Windows.Forms.Button();
            this.comboBoxTur = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // textBoxBarkodNo
            // 
            this.textBoxBarkodNo.Location = new System.Drawing.Point(174, 44);
            this.textBoxBarkodNo.Name = "textBoxBarkodNo";
            this.textBoxBarkodNo.Size = new System.Drawing.Size(193, 22);
            this.textBoxBarkodNo.TabIndex = 0;
            // 
            // textBoxKitapAdi
            // 
            this.textBoxKitapAdi.Location = new System.Drawing.Point(174, 83);
            this.textBoxKitapAdi.Name = "textBoxKitapAdi";
            this.textBoxKitapAdi.Size = new System.Drawing.Size(193, 22);
            this.textBoxKitapAdi.TabIndex = 1;
            // 
            // textBoxKYazari
            // 
            this.textBoxKYazari.Location = new System.Drawing.Point(174, 122);
            this.textBoxKYazari.Name = "textBoxKYazari";
            this.textBoxKYazari.Size = new System.Drawing.Size(193, 22);
            this.textBoxKYazari.TabIndex = 2;
            // 
            // textBoxYEvi
            // 
            this.textBoxYEvi.Location = new System.Drawing.Point(174, 161);
            this.textBoxYEvi.Name = "textBoxYEvi";
            this.textBoxYEvi.Size = new System.Drawing.Size(193, 22);
            this.textBoxYEvi.TabIndex = 3;
            // 
            // textBoxSayfaSayisi
            // 
            this.textBoxSayfaSayisi.Location = new System.Drawing.Point(174, 200);
            this.textBoxSayfaSayisi.Name = "textBoxSayfaSayisi";
            this.textBoxSayfaSayisi.Size = new System.Drawing.Size(193, 22);
            this.textBoxSayfaSayisi.TabIndex = 4;
            // 
            // textBoxStok
            // 
            this.textBoxStok.Location = new System.Drawing.Point(174, 278);
            this.textBoxStok.Name = "textBoxStok";
            this.textBoxStok.Size = new System.Drawing.Size(193, 22);
            this.textBoxStok.TabIndex = 6;
            // 
            // textBoxRafNo
            // 
            this.textBoxRafNo.Location = new System.Drawing.Point(174, 317);
            this.textBoxRafNo.Name = "textBoxRafNo";
            this.textBoxRafNo.Size = new System.Drawing.Size(193, 22);
            this.textBoxRafNo.TabIndex = 7;
            // 
            // textBoxAciklama
            // 
            this.textBoxAciklama.Location = new System.Drawing.Point(174, 356);
            this.textBoxAciklama.Name = "textBoxAciklama";
            this.textBoxAciklama.Size = new System.Drawing.Size(193, 22);
            this.textBoxAciklama.TabIndex = 8;
            // 
            // labelBarkod
            // 
            this.labelBarkod.AutoSize = true;
            this.labelBarkod.Location = new System.Drawing.Point(53, 47);
            this.labelBarkod.Name = "labelBarkod";
            this.labelBarkod.Size = new System.Drawing.Size(105, 16);
            this.labelBarkod.TabIndex = 10;
            this.labelBarkod.Text = "Kitap Barkod No";
            // 
            // labelKAdi
            // 
            this.labelKAdi.AutoSize = true;
            this.labelKAdi.Location = new System.Drawing.Point(98, 86);
            this.labelKAdi.Name = "labelKAdi";
            this.labelKAdi.Size = new System.Drawing.Size(60, 16);
            this.labelKAdi.TabIndex = 11;
            this.labelKAdi.Text = "Kitap Adı";
            // 
            // labelYazar
            // 
            this.labelYazar.AutoSize = true;
            this.labelYazar.Location = new System.Drawing.Point(113, 125);
            this.labelYazar.Name = "labelYazar";
            this.labelYazar.Size = new System.Drawing.Size(45, 16);
            this.labelYazar.TabIndex = 12;
            this.labelYazar.Text = "Yazarı";
            // 
            // labelYEvi
            // 
            this.labelYEvi.AutoSize = true;
            this.labelYEvi.Location = new System.Drawing.Point(95, 164);
            this.labelYEvi.Name = "labelYEvi";
            this.labelYEvi.Size = new System.Drawing.Size(63, 16);
            this.labelYEvi.TabIndex = 13;
            this.labelYEvi.Text = "Yayın Evi";
            // 
            // labelSSayisi
            // 
            this.labelSSayisi.AutoSize = true;
            this.labelSSayisi.Location = new System.Drawing.Point(76, 203);
            this.labelSSayisi.Name = "labelSSayisi";
            this.labelSSayisi.Size = new System.Drawing.Size(82, 16);
            this.labelSSayisi.TabIndex = 14;
            this.labelSSayisi.Text = "Sayfa Sayısı";
            // 
            // labelTur
            // 
            this.labelTur.AutoSize = true;
            this.labelTur.Location = new System.Drawing.Point(124, 242);
            this.labelTur.Name = "labelTur";
            this.labelTur.Size = new System.Drawing.Size(34, 16);
            this.labelTur.TabIndex = 15;
            this.labelTur.Text = "Türü";
            // 
            // labelRafNo
            // 
            this.labelRafNo.AutoSize = true;
            this.labelRafNo.Location = new System.Drawing.Point(109, 320);
            this.labelRafNo.Name = "labelRafNo";
            this.labelRafNo.Size = new System.Drawing.Size(49, 16);
            this.labelRafNo.TabIndex = 16;
            this.labelRafNo.Text = "Raf No";
            // 
            // labelStokS
            // 
            this.labelStokS.AutoSize = true;
            this.labelStokS.Location = new System.Drawing.Point(84, 281);
            this.labelStokS.Name = "labelStokS";
            this.labelStokS.Size = new System.Drawing.Size(74, 16);
            this.labelStokS.TabIndex = 17;
            this.labelStokS.Text = "Stok Sayısı";
            // 
            // labelAciklama
            // 
            this.labelAciklama.AutoSize = true;
            this.labelAciklama.Location = new System.Drawing.Point(95, 359);
            this.labelAciklama.Name = "labelAciklama";
            this.labelAciklama.Size = new System.Drawing.Size(63, 16);
            this.labelAciklama.TabIndex = 18;
            this.labelAciklama.Text = "Açıklama";
            // 
            // buttonEkle
            // 
            this.buttonEkle.BackColor = System.Drawing.Color.HotPink;
            this.buttonEkle.Location = new System.Drawing.Point(91, 398);
            this.buttonEkle.Name = "buttonEkle";
            this.buttonEkle.Size = new System.Drawing.Size(141, 47);
            this.buttonEkle.TabIndex = 19;
            this.buttonEkle.Text = "Ekle";
            this.buttonEkle.UseVisualStyleBackColor = false;
            this.buttonEkle.Click += new System.EventHandler(this.buttonEkle_Click);
            // 
            // buttonIptal
            // 
            this.buttonIptal.BackColor = System.Drawing.Color.CornflowerBlue;
            this.buttonIptal.Location = new System.Drawing.Point(266, 398);
            this.buttonIptal.Name = "buttonIptal";
            this.buttonIptal.Size = new System.Drawing.Size(141, 47);
            this.buttonIptal.TabIndex = 20;
            this.buttonIptal.Text = "İptal";
            this.buttonIptal.UseVisualStyleBackColor = false;
            this.buttonIptal.Click += new System.EventHandler(this.buttonIptal_Click);
            // 
            // comboBoxTur
            // 
            this.comboBoxTur.FormattingEnabled = true;
            this.comboBoxTur.Items.AddRange(new object[] {
            "Çocuk Kitapları",
            "Hikaye",
            "Roman",
            "Klasik Eserler",
            "Oyun Kitapları",
            "Masal Kitapları",
            "Otobiyagrafik Eserler",
            "Makale",
            "Dergi",
            "Şiir Kitapları"});
            this.comboBoxTur.Location = new System.Drawing.Point(174, 242);
            this.comboBoxTur.Name = "comboBoxTur";
            this.comboBoxTur.Size = new System.Drawing.Size(193, 24);
            this.comboBoxTur.TabIndex = 21;
            // 
            // KitapEkleFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(494, 485);
            this.Controls.Add(this.comboBoxTur);
            this.Controls.Add(this.buttonIptal);
            this.Controls.Add(this.buttonEkle);
            this.Controls.Add(this.labelAciklama);
            this.Controls.Add(this.labelStokS);
            this.Controls.Add(this.labelRafNo);
            this.Controls.Add(this.labelTur);
            this.Controls.Add(this.labelSSayisi);
            this.Controls.Add(this.labelYEvi);
            this.Controls.Add(this.labelYazar);
            this.Controls.Add(this.labelKAdi);
            this.Controls.Add(this.labelBarkod);
            this.Controls.Add(this.textBoxAciklama);
            this.Controls.Add(this.textBoxRafNo);
            this.Controls.Add(this.textBoxStok);
            this.Controls.Add(this.textBoxSayfaSayisi);
            this.Controls.Add(this.textBoxYEvi);
            this.Controls.Add(this.textBoxKYazari);
            this.Controls.Add(this.textBoxKitapAdi);
            this.Controls.Add(this.textBoxBarkodNo);
            this.Name = "KitapEkleFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitap Ekleme Sayfası";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxBarkodNo;
        private System.Windows.Forms.TextBox textBoxKitapAdi;
        private System.Windows.Forms.TextBox textBoxKYazari;
        private System.Windows.Forms.TextBox textBoxYEvi;
        private System.Windows.Forms.TextBox textBoxSayfaSayisi;
        private System.Windows.Forms.TextBox textBoxStok;
        private System.Windows.Forms.TextBox textBoxRafNo;
        private System.Windows.Forms.TextBox textBoxAciklama;
        private System.Windows.Forms.Label labelBarkod;
        private System.Windows.Forms.Label labelKAdi;
        private System.Windows.Forms.Label labelYazar;
        private System.Windows.Forms.Label labelYEvi;
        private System.Windows.Forms.Label labelSSayisi;
        private System.Windows.Forms.Label labelTur;
        private System.Windows.Forms.Label labelRafNo;
        private System.Windows.Forms.Label labelStokS;
        private System.Windows.Forms.Label labelAciklama;
        private System.Windows.Forms.Button buttonEkle;
        private System.Windows.Forms.Button buttonIptal;
        private System.Windows.Forms.ComboBox comboBoxTur;
    }
}