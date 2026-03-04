namespace Kutuphane_Otomasyonu
{
    partial class KitapListeleFrm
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
            this.comboBoxTur = new System.Windows.Forms.ComboBox();
            this.buttonIptal = new System.Windows.Forms.Button();
            this.buttonGuncelle = new System.Windows.Forms.Button();
            this.labelAciklama = new System.Windows.Forms.Label();
            this.labelStokS = new System.Windows.Forms.Label();
            this.labelRafNo = new System.Windows.Forms.Label();
            this.labelTur = new System.Windows.Forms.Label();
            this.labelSSayisi = new System.Windows.Forms.Label();
            this.labelYEvi = new System.Windows.Forms.Label();
            this.labelYazar = new System.Windows.Forms.Label();
            this.labelKAdi = new System.Windows.Forms.Label();
            this.labelBarkod = new System.Windows.Forms.Label();
            this.textBoxAciklama = new System.Windows.Forms.TextBox();
            this.textBoxRafNo = new System.Windows.Forms.TextBox();
            this.textBoxStok = new System.Windows.Forms.TextBox();
            this.textBoxSayfaSayisi = new System.Windows.Forms.TextBox();
            this.textBoxYEvi = new System.Windows.Forms.TextBox();
            this.textBoxKYazari = new System.Windows.Forms.TextBox();
            this.textBoxKitapAdi = new System.Windows.Forms.TextBox();
            this.textBoxBarkodNo = new System.Windows.Forms.TextBox();
            this.buttonSil = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxBarkodAra = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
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
            this.comboBoxTur.Location = new System.Drawing.Point(160, 314);
            this.comboBoxTur.Name = "comboBoxTur";
            this.comboBoxTur.Size = new System.Drawing.Size(193, 24);
            this.comboBoxTur.TabIndex = 41;
            // 
            // buttonIptal
            // 
            this.buttonIptal.BackColor = System.Drawing.Color.OrangeRed;
            this.buttonIptal.Location = new System.Drawing.Point(252, 470);
            this.buttonIptal.Name = "buttonIptal";
            this.buttonIptal.Size = new System.Drawing.Size(141, 47);
            this.buttonIptal.TabIndex = 40;
            this.buttonIptal.Text = "İptal";
            this.buttonIptal.UseVisualStyleBackColor = false;
            this.buttonIptal.Click += new System.EventHandler(this.buttonIptal_Click);
            // 
            // buttonGuncelle
            // 
            this.buttonGuncelle.BackColor = System.Drawing.Color.Cyan;
            this.buttonGuncelle.Location = new System.Drawing.Point(77, 470);
            this.buttonGuncelle.Name = "buttonGuncelle";
            this.buttonGuncelle.Size = new System.Drawing.Size(141, 47);
            this.buttonGuncelle.TabIndex = 39;
            this.buttonGuncelle.Text = "Güncelle";
            this.buttonGuncelle.UseVisualStyleBackColor = false;
            this.buttonGuncelle.Click += new System.EventHandler(this.buttonGuncelle_Click);
            // 
            // labelAciklama
            // 
            this.labelAciklama.AutoSize = true;
            this.labelAciklama.Location = new System.Drawing.Point(81, 431);
            this.labelAciklama.Name = "labelAciklama";
            this.labelAciklama.Size = new System.Drawing.Size(63, 16);
            this.labelAciklama.TabIndex = 38;
            this.labelAciklama.Text = "Açıklama";
            // 
            // labelStokS
            // 
            this.labelStokS.AutoSize = true;
            this.labelStokS.Location = new System.Drawing.Point(70, 353);
            this.labelStokS.Name = "labelStokS";
            this.labelStokS.Size = new System.Drawing.Size(74, 16);
            this.labelStokS.TabIndex = 37;
            this.labelStokS.Text = "Stok Sayısı";
            // 
            // labelRafNo
            // 
            this.labelRafNo.AutoSize = true;
            this.labelRafNo.Location = new System.Drawing.Point(95, 392);
            this.labelRafNo.Name = "labelRafNo";
            this.labelRafNo.Size = new System.Drawing.Size(49, 16);
            this.labelRafNo.TabIndex = 36;
            this.labelRafNo.Text = "Raf No";
            // 
            // labelTur
            // 
            this.labelTur.AutoSize = true;
            this.labelTur.Location = new System.Drawing.Point(110, 314);
            this.labelTur.Name = "labelTur";
            this.labelTur.Size = new System.Drawing.Size(34, 16);
            this.labelTur.TabIndex = 35;
            this.labelTur.Text = "Türü";
            // 
            // labelSSayisi
            // 
            this.labelSSayisi.AutoSize = true;
            this.labelSSayisi.Location = new System.Drawing.Point(62, 275);
            this.labelSSayisi.Name = "labelSSayisi";
            this.labelSSayisi.Size = new System.Drawing.Size(82, 16);
            this.labelSSayisi.TabIndex = 34;
            this.labelSSayisi.Text = "Sayfa Sayısı";
            // 
            // labelYEvi
            // 
            this.labelYEvi.AutoSize = true;
            this.labelYEvi.Location = new System.Drawing.Point(81, 236);
            this.labelYEvi.Name = "labelYEvi";
            this.labelYEvi.Size = new System.Drawing.Size(63, 16);
            this.labelYEvi.TabIndex = 33;
            this.labelYEvi.Text = "Yayın Evi";
            // 
            // labelYazar
            // 
            this.labelYazar.AutoSize = true;
            this.labelYazar.Location = new System.Drawing.Point(99, 197);
            this.labelYazar.Name = "labelYazar";
            this.labelYazar.Size = new System.Drawing.Size(45, 16);
            this.labelYazar.TabIndex = 32;
            this.labelYazar.Text = "Yazarı";
            // 
            // labelKAdi
            // 
            this.labelKAdi.AutoSize = true;
            this.labelKAdi.Location = new System.Drawing.Point(84, 158);
            this.labelKAdi.Name = "labelKAdi";
            this.labelKAdi.Size = new System.Drawing.Size(60, 16);
            this.labelKAdi.TabIndex = 31;
            this.labelKAdi.Text = "Kitap Adı";
            // 
            // labelBarkod
            // 
            this.labelBarkod.AutoSize = true;
            this.labelBarkod.Location = new System.Drawing.Point(39, 119);
            this.labelBarkod.Name = "labelBarkod";
            this.labelBarkod.Size = new System.Drawing.Size(105, 16);
            this.labelBarkod.TabIndex = 30;
            this.labelBarkod.Text = "Kitap Barkod No";
            // 
            // textBoxAciklama
            // 
            this.textBoxAciklama.Location = new System.Drawing.Point(160, 428);
            this.textBoxAciklama.Name = "textBoxAciklama";
            this.textBoxAciklama.Size = new System.Drawing.Size(193, 22);
            this.textBoxAciklama.TabIndex = 29;
            // 
            // textBoxRafNo
            // 
            this.textBoxRafNo.Location = new System.Drawing.Point(160, 389);
            this.textBoxRafNo.Name = "textBoxRafNo";
            this.textBoxRafNo.Size = new System.Drawing.Size(193, 22);
            this.textBoxRafNo.TabIndex = 28;
            // 
            // textBoxStok
            // 
            this.textBoxStok.Location = new System.Drawing.Point(160, 350);
            this.textBoxStok.Name = "textBoxStok";
            this.textBoxStok.Size = new System.Drawing.Size(193, 22);
            this.textBoxStok.TabIndex = 27;
            // 
            // textBoxSayfaSayisi
            // 
            this.textBoxSayfaSayisi.Location = new System.Drawing.Point(160, 272);
            this.textBoxSayfaSayisi.Name = "textBoxSayfaSayisi";
            this.textBoxSayfaSayisi.Size = new System.Drawing.Size(193, 22);
            this.textBoxSayfaSayisi.TabIndex = 26;
            // 
            // textBoxYEvi
            // 
            this.textBoxYEvi.Location = new System.Drawing.Point(160, 233);
            this.textBoxYEvi.Name = "textBoxYEvi";
            this.textBoxYEvi.Size = new System.Drawing.Size(193, 22);
            this.textBoxYEvi.TabIndex = 25;
            // 
            // textBoxKYazari
            // 
            this.textBoxKYazari.Location = new System.Drawing.Point(160, 194);
            this.textBoxKYazari.Name = "textBoxKYazari";
            this.textBoxKYazari.Size = new System.Drawing.Size(193, 22);
            this.textBoxKYazari.TabIndex = 24;
            // 
            // textBoxKitapAdi
            // 
            this.textBoxKitapAdi.Location = new System.Drawing.Point(160, 155);
            this.textBoxKitapAdi.Name = "textBoxKitapAdi";
            this.textBoxKitapAdi.Size = new System.Drawing.Size(193, 22);
            this.textBoxKitapAdi.TabIndex = 23;
            // 
            // textBoxBarkodNo
            // 
            this.textBoxBarkodNo.Location = new System.Drawing.Point(160, 116);
            this.textBoxBarkodNo.Name = "textBoxBarkodNo";
            this.textBoxBarkodNo.Size = new System.Drawing.Size(193, 22);
            this.textBoxBarkodNo.TabIndex = 22;
            this.textBoxBarkodNo.TextChanged += new System.EventHandler(this.textBoxBarkodNo_TextChanged);
            // 
            // buttonSil
            // 
            this.buttonSil.BackColor = System.Drawing.Color.LimeGreen;
            this.buttonSil.Location = new System.Drawing.Point(771, 539);
            this.buttonSil.Name = "buttonSil";
            this.buttonSil.Size = new System.Drawing.Size(141, 47);
            this.buttonSil.TabIndex = 42;
            this.buttonSil.Text = "Sil";
            this.buttonSil.UseVisualStyleBackColor = false;
            this.buttonSil.Click += new System.EventHandler(this.buttonSil_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(417, 90);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(879, 427);
            this.dataGridView1.TabIndex = 43;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(657, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 16);
            this.label1.TabIndex = 45;
            this.label1.Text = "BARKOD NO ARA";
            // 
            // textBoxBarkodAra
            // 
            this.textBoxBarkodAra.Location = new System.Drawing.Point(794, 38);
            this.textBoxBarkodAra.Name = "textBoxBarkodAra";
            this.textBoxBarkodAra.Size = new System.Drawing.Size(193, 22);
            this.textBoxBarkodAra.TabIndex = 44;
            this.textBoxBarkodAra.TextChanged += new System.EventHandler(this.textBoxBarkodAra_TextChanged);
            // 
            // KitapListeleFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Khaki;
            this.ClientSize = new System.Drawing.Size(1328, 617);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxBarkodAra);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.buttonSil);
            this.Controls.Add(this.comboBoxTur);
            this.Controls.Add(this.buttonIptal);
            this.Controls.Add(this.buttonGuncelle);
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
            this.Name = "KitapListeleFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitap Listeleme Sayfası";
            this.Load += new System.EventHandler(this.KitapListeleFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxTur;
        private System.Windows.Forms.Button buttonIptal;
        private System.Windows.Forms.Button buttonGuncelle;
        private System.Windows.Forms.Label labelAciklama;
        private System.Windows.Forms.Label labelStokS;
        private System.Windows.Forms.Label labelRafNo;
        private System.Windows.Forms.Label labelTur;
        private System.Windows.Forms.Label labelSSayisi;
        private System.Windows.Forms.Label labelYEvi;
        private System.Windows.Forms.Label labelYazar;
        private System.Windows.Forms.Label labelKAdi;
        private System.Windows.Forms.Label labelBarkod;
        private System.Windows.Forms.TextBox textBoxAciklama;
        private System.Windows.Forms.TextBox textBoxRafNo;
        private System.Windows.Forms.TextBox textBoxStok;
        private System.Windows.Forms.TextBox textBoxSayfaSayisi;
        private System.Windows.Forms.TextBox textBoxYEvi;
        private System.Windows.Forms.TextBox textBoxKYazari;
        private System.Windows.Forms.TextBox textBoxKitapAdi;
        private System.Windows.Forms.TextBox textBoxBarkodNo;
        private System.Windows.Forms.Button buttonSil;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxBarkodAra;
    }
}