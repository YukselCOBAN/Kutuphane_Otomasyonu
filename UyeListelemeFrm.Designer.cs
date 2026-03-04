namespace Kutuphane_Otomasyonu
{
    partial class UyeListelemeFrm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonİptal = new System.Windows.Forms.Button();
            this.buttonGuncelle = new System.Windows.Forms.Button();
            this.comboBoxCinsiyet = new System.Windows.Forms.ComboBox();
            this.labelOkunanKitapS = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelAdres = new System.Windows.Forms.Label();
            this.labelTel = new System.Windows.Forms.Label();
            this.labelCinsiyet = new System.Windows.Forms.Label();
            this.labelYas = new System.Windows.Forms.Label();
            this.labelAdSoyad = new System.Windows.Forms.Label();
            this.labelTC = new System.Windows.Forms.Label();
            this.textBoxOkunanKitapS = new System.Windows.Forms.TextBox();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.textBoxAdres = new System.Windows.Forms.TextBox();
            this.textBoxTel = new System.Windows.Forms.TextBox();
            this.textBoxYas = new System.Windows.Forms.TextBox();
            this.textBoxAdSoyad = new System.Windows.Forms.TextBox();
            this.textBoxTC = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxAraTc = new System.Windows.Forms.TextBox();
            this.buttonSil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(413, 103);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(693, 442);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // buttonİptal
            // 
            this.buttonİptal.BackColor = System.Drawing.Color.CadetBlue;
            this.buttonİptal.Location = new System.Drawing.Point(228, 493);
            this.buttonİptal.Name = "buttonİptal";
            this.buttonİptal.Size = new System.Drawing.Size(166, 52);
            this.buttonİptal.TabIndex = 36;
            this.buttonİptal.Text = "İptal";
            this.buttonİptal.UseVisualStyleBackColor = false;
            this.buttonİptal.Click += new System.EventHandler(this.buttonİptal_Click);
            // 
            // buttonGuncelle
            // 
            this.buttonGuncelle.BackColor = System.Drawing.Color.Tomato;
            this.buttonGuncelle.Location = new System.Drawing.Point(46, 493);
            this.buttonGuncelle.Name = "buttonGuncelle";
            this.buttonGuncelle.Size = new System.Drawing.Size(166, 52);
            this.buttonGuncelle.TabIndex = 35;
            this.buttonGuncelle.Text = "Güncelle";
            this.buttonGuncelle.UseVisualStyleBackColor = false;
            this.buttonGuncelle.Click += new System.EventHandler(this.buttonGuncelle_Click);
            // 
            // comboBoxCinsiyet
            // 
            this.comboBoxCinsiyet.Items.AddRange(new object[] {
            "Kadın",
            "Erkek"});
            this.comboBoxCinsiyet.Location = new System.Drawing.Point(159, 247);
            this.comboBoxCinsiyet.Name = "comboBoxCinsiyet";
            this.comboBoxCinsiyet.Size = new System.Drawing.Size(193, 24);
            this.comboBoxCinsiyet.TabIndex = 37;
            // 
            // labelOkunanKitapS
            // 
            this.labelOkunanKitapS.AutoSize = true;
            this.labelOkunanKitapS.Location = new System.Drawing.Point(11, 442);
            this.labelOkunanKitapS.Name = "labelOkunanKitapS";
            this.labelOkunanKitapS.Size = new System.Drawing.Size(126, 16);
            this.labelOkunanKitapS.TabIndex = 34;
            this.labelOkunanKitapS.Text = "Okunan Kitap Sayısı";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(83, 394);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(54, 16);
            this.labelEmail.TabIndex = 33;
            this.labelEmail.Text = "E-posta";
            // 
            // labelAdres
            // 
            this.labelAdres.AutoSize = true;
            this.labelAdres.Location = new System.Drawing.Point(94, 346);
            this.labelAdres.Name = "labelAdres";
            this.labelAdres.Size = new System.Drawing.Size(43, 16);
            this.labelAdres.TabIndex = 32;
            this.labelAdres.Text = "Adres";
            // 
            // labelTel
            // 
            this.labelTel.AutoSize = true;
            this.labelTel.Location = new System.Drawing.Point(84, 298);
            this.labelTel.Name = "labelTel";
            this.labelTel.Size = new System.Drawing.Size(53, 16);
            this.labelTel.TabIndex = 31;
            this.labelTel.Text = "Telefon";
            // 
            // labelCinsiyet
            // 
            this.labelCinsiyet.AutoSize = true;
            this.labelCinsiyet.Location = new System.Drawing.Point(83, 250);
            this.labelCinsiyet.Name = "labelCinsiyet";
            this.labelCinsiyet.Size = new System.Drawing.Size(54, 16);
            this.labelCinsiyet.TabIndex = 30;
            this.labelCinsiyet.Text = "Cinsiyet";
            // 
            // labelYas
            // 
            this.labelYas.AutoSize = true;
            this.labelYas.Location = new System.Drawing.Point(106, 202);
            this.labelYas.Name = "labelYas";
            this.labelYas.Size = new System.Drawing.Size(31, 16);
            this.labelYas.TabIndex = 29;
            this.labelYas.Text = "Yaş";
            // 
            // labelAdSoyad
            // 
            this.labelAdSoyad.AutoSize = true;
            this.labelAdSoyad.Location = new System.Drawing.Point(70, 154);
            this.labelAdSoyad.Name = "labelAdSoyad";
            this.labelAdSoyad.Size = new System.Drawing.Size(67, 16);
            this.labelAdSoyad.TabIndex = 28;
            this.labelAdSoyad.Text = "Ad Soyad";
            // 
            // labelTC
            // 
            this.labelTC.AutoSize = true;
            this.labelTC.Location = new System.Drawing.Point(112, 106);
            this.labelTC.Name = "labelTC";
            this.labelTC.Size = new System.Drawing.Size(25, 16);
            this.labelTC.TabIndex = 27;
            this.labelTC.Text = "TC";
            // 
            // textBoxOkunanKitapS
            // 
            this.textBoxOkunanKitapS.Location = new System.Drawing.Point(159, 441);
            this.textBoxOkunanKitapS.Name = "textBoxOkunanKitapS";
            this.textBoxOkunanKitapS.Size = new System.Drawing.Size(193, 22);
            this.textBoxOkunanKitapS.TabIndex = 26;
            this.textBoxOkunanKitapS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Location = new System.Drawing.Point(159, 393);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(193, 22);
            this.textBoxEmail.TabIndex = 25;
            // 
            // textBoxAdres
            // 
            this.textBoxAdres.Location = new System.Drawing.Point(159, 345);
            this.textBoxAdres.Name = "textBoxAdres";
            this.textBoxAdres.Size = new System.Drawing.Size(193, 22);
            this.textBoxAdres.TabIndex = 24;
            // 
            // textBoxTel
            // 
            this.textBoxTel.Location = new System.Drawing.Point(159, 297);
            this.textBoxTel.Name = "textBoxTel";
            this.textBoxTel.Size = new System.Drawing.Size(193, 22);
            this.textBoxTel.TabIndex = 23;
            // 
            // textBoxYas
            // 
            this.textBoxYas.Location = new System.Drawing.Point(159, 199);
            this.textBoxYas.Name = "textBoxYas";
            this.textBoxYas.Size = new System.Drawing.Size(193, 22);
            this.textBoxYas.TabIndex = 22;
            // 
            // textBoxAdSoyad
            // 
            this.textBoxAdSoyad.Location = new System.Drawing.Point(159, 151);
            this.textBoxAdSoyad.Name = "textBoxAdSoyad";
            this.textBoxAdSoyad.Size = new System.Drawing.Size(193, 22);
            this.textBoxAdSoyad.TabIndex = 21;
            // 
            // textBoxTC
            // 
            this.textBoxTC.Location = new System.Drawing.Point(159, 103);
            this.textBoxTC.Name = "textBoxTC";
            this.textBoxTC.Size = new System.Drawing.Size(193, 22);
            this.textBoxTC.TabIndex = 20;
            this.textBoxTC.TextChanged += new System.EventHandler(this.textBoxTC_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(386, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 39;
            this.label1.Text = "TC ARA";
            // 
            // textBoxAraTc
            // 
            this.textBoxAraTc.Location = new System.Drawing.Point(465, 39);
            this.textBoxAraTc.Name = "textBoxAraTc";
            this.textBoxAraTc.Size = new System.Drawing.Size(193, 22);
            this.textBoxAraTc.TabIndex = 38;
            this.textBoxAraTc.TextChanged += new System.EventHandler(this.textBoxAraTc_TextChanged);
            // 
            // buttonSil
            // 
            this.buttonSil.BackColor = System.Drawing.Color.Crimson;
            this.buttonSil.Location = new System.Drawing.Point(689, 572);
            this.buttonSil.Name = "buttonSil";
            this.buttonSil.Size = new System.Drawing.Size(166, 52);
            this.buttonSil.TabIndex = 40;
            this.buttonSil.Text = "Sil";
            this.buttonSil.UseVisualStyleBackColor = false;
            this.buttonSil.Click += new System.EventHandler(this.buttonSil_Click);
            // 
            // UyeListelemeFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumPurple;
            this.ClientSize = new System.Drawing.Size(1137, 647);
            this.Controls.Add(this.buttonSil);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxAraTc);
            this.Controls.Add(this.buttonİptal);
            this.Controls.Add(this.buttonGuncelle);
            this.Controls.Add(this.comboBoxCinsiyet);
            this.Controls.Add(this.labelOkunanKitapS);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.labelAdres);
            this.Controls.Add(this.labelTel);
            this.Controls.Add(this.labelCinsiyet);
            this.Controls.Add(this.labelYas);
            this.Controls.Add(this.labelAdSoyad);
            this.Controls.Add(this.labelTC);
            this.Controls.Add(this.textBoxOkunanKitapS);
            this.Controls.Add(this.textBoxEmail);
            this.Controls.Add(this.textBoxAdres);
            this.Controls.Add(this.textBoxTel);
            this.Controls.Add(this.textBoxYas);
            this.Controls.Add(this.textBoxAdSoyad);
            this.Controls.Add(this.textBoxTC);
            this.Controls.Add(this.dataGridView1);
            this.Name = "UyeListelemeFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Üye Listeleme Sayfası";
            this.Load += new System.EventHandler(this.UyeListelemeFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonİptal;
        private System.Windows.Forms.Button buttonGuncelle;
        private System.Windows.Forms.ComboBox comboBoxCinsiyet;
        private System.Windows.Forms.Label labelOkunanKitapS;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelAdres;
        private System.Windows.Forms.Label labelTel;
        private System.Windows.Forms.Label labelCinsiyet;
        private System.Windows.Forms.Label labelYas;
        private System.Windows.Forms.Label labelAdSoyad;
        private System.Windows.Forms.Label labelTC;
        private System.Windows.Forms.TextBox textBoxOkunanKitapS;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.TextBox textBoxAdres;
        private System.Windows.Forms.TextBox textBoxTel;
        private System.Windows.Forms.TextBox textBoxYas;
        private System.Windows.Forms.TextBox textBoxAdSoyad;
        private System.Windows.Forms.TextBox textBoxTC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxAraTc;
        private System.Windows.Forms.Button buttonSil;
    }
}