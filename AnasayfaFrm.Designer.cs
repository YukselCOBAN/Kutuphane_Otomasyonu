namespace Kutuphane_Otomasyonu
{
    partial class AnasayfaFrm
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnUList = new System.Windows.Forms.Button();
            this.btnUEkleme = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnKList = new System.Windows.Forms.Button();
            this.btnKEkleme = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnEList = new System.Windows.Forms.Button();
            this.btnEIade = new System.Windows.Forms.Button();
            this.btnEVerme = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnGrafik = new System.Windows.Forms.Button();
            this.btnSiralama = new System.Windows.Forms.Button();
            this.buttonCikis = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnUList);
            this.groupBox1.Controls.Add(this.btnUEkleme);
            this.groupBox1.Location = new System.Drawing.Point(280, 88);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(327, 169);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = " Üye İşlemleri";
            // 
            // btnUList
            // 
            this.btnUList.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnUList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUList.Location = new System.Drawing.Point(18, 94);
            this.btnUList.Name = "btnUList";
            this.btnUList.Size = new System.Drawing.Size(271, 40);
            this.btnUList.TabIndex = 1;
            this.btnUList.Text = "Üye Listeleme İşlemleri";
            this.btnUList.UseVisualStyleBackColor = false;
            this.btnUList.Click += new System.EventHandler(this.btnUList_Click);
            // 
            // btnUEkleme
            // 
            this.btnUEkleme.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnUEkleme.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUEkleme.Location = new System.Drawing.Point(18, 36);
            this.btnUEkleme.Name = "btnUEkleme";
            this.btnUEkleme.Size = new System.Drawing.Size(271, 40);
            this.btnUEkleme.TabIndex = 0;
            this.btnUEkleme.Text = "Üye Ekleme İşlemleri";
            this.btnUEkleme.UseVisualStyleBackColor = false;
            this.btnUEkleme.Click += new System.EventHandler(this.btnUEkleme_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnKList);
            this.groupBox2.Controls.Add(this.btnKEkleme);
            this.groupBox2.Location = new System.Drawing.Point(675, 88);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(327, 169);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kitap İşlemleri";
            // 
            // btnKList
            // 
            this.btnKList.BackColor = System.Drawing.Color.Gold;
            this.btnKList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKList.Location = new System.Drawing.Point(23, 104);
            this.btnKList.Name = "btnKList";
            this.btnKList.Size = new System.Drawing.Size(271, 40);
            this.btnKList.TabIndex = 0;
            this.btnKList.Text = "Kitap Listeleme İşlemleri";
            this.btnKList.UseVisualStyleBackColor = false;
            this.btnKList.Click += new System.EventHandler(this.btnKList_Click);
            // 
            // btnKEkleme
            // 
            this.btnKEkleme.BackColor = System.Drawing.Color.Gold;
            this.btnKEkleme.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKEkleme.Location = new System.Drawing.Point(23, 36);
            this.btnKEkleme.Name = "btnKEkleme";
            this.btnKEkleme.Size = new System.Drawing.Size(271, 40);
            this.btnKEkleme.TabIndex = 1;
            this.btnKEkleme.Text = "Kitap Ekleme İşlemleri";
            this.btnKEkleme.UseVisualStyleBackColor = false;
            this.btnKEkleme.Click += new System.EventHandler(this.btnKEkleme_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnEList);
            this.groupBox3.Controls.Add(this.btnEIade);
            this.groupBox3.Controls.Add(this.btnEVerme);
            this.groupBox3.Location = new System.Drawing.Point(280, 290);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(317, 228);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Emanet Kitap İşlemleri";
            // 
            // btnEList
            // 
            this.btnEList.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEList.Location = new System.Drawing.Point(18, 98);
            this.btnEList.Name = "btnEList";
            this.btnEList.Size = new System.Drawing.Size(271, 40);
            this.btnEList.TabIndex = 4;
            this.btnEList.Text = "Emanet Kitap Listeleme İşlemleri";
            this.btnEList.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEList.UseVisualStyleBackColor = false;
            this.btnEList.Click += new System.EventHandler(this.btnEList_Click);
            // 
            // btnEIade
            // 
            this.btnEIade.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEIade.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEIade.Location = new System.Drawing.Point(18, 153);
            this.btnEIade.Name = "btnEIade";
            this.btnEIade.Size = new System.Drawing.Size(271, 40);
            this.btnEIade.TabIndex = 3;
            this.btnEIade.Text = "Emanet Kitap İade İşlemleri";
            this.btnEIade.UseVisualStyleBackColor = false;
            this.btnEIade.Click += new System.EventHandler(this.btnEIade_Click);
            // 
            // btnEVerme
            // 
            this.btnEVerme.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEVerme.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEVerme.Location = new System.Drawing.Point(18, 43);
            this.btnEVerme.Name = "btnEVerme";
            this.btnEVerme.Size = new System.Drawing.Size(271, 40);
            this.btnEVerme.TabIndex = 1;
            this.btnEVerme.Text = "Emanet Kitap Verme İşlemleri";
            this.btnEVerme.UseVisualStyleBackColor = false;
            this.btnEVerme.Click += new System.EventHandler(this.btnEVerme_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnGrafik);
            this.groupBox4.Controls.Add(this.btnSiralama);
            this.groupBox4.Location = new System.Drawing.Point(675, 349);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(327, 169);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Sıralama ve Grafikler";
            // 
            // btnGrafik
            // 
            this.btnGrafik.BackColor = System.Drawing.Color.YellowGreen;
            this.btnGrafik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGrafik.Location = new System.Drawing.Point(23, 93);
            this.btnGrafik.Name = "btnGrafik";
            this.btnGrafik.Size = new System.Drawing.Size(271, 40);
            this.btnGrafik.TabIndex = 2;
            this.btnGrafik.Text = "Grafikler";
            this.btnGrafik.UseVisualStyleBackColor = false;
            this.btnGrafik.Click += new System.EventHandler(this.btnGrafik_Click);
            // 
            // btnSiralama
            // 
            this.btnSiralama.BackColor = System.Drawing.Color.YellowGreen;
            this.btnSiralama.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiralama.Location = new System.Drawing.Point(23, 39);
            this.btnSiralama.Name = "btnSiralama";
            this.btnSiralama.Size = new System.Drawing.Size(271, 40);
            this.btnSiralama.TabIndex = 1;
            this.btnSiralama.Text = "Sıralama";
            this.btnSiralama.UseVisualStyleBackColor = false;
            this.btnSiralama.Click += new System.EventHandler(this.btnSiralama_Click);
            // 
            // buttonCikis
            // 
            this.buttonCikis.BackColor = System.Drawing.Color.Teal;
            this.buttonCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonCikis.Location = new System.Drawing.Point(835, 546);
            this.buttonCikis.Name = "buttonCikis";
            this.buttonCikis.Size = new System.Drawing.Size(167, 47);
            this.buttonCikis.TabIndex = 2;
            this.buttonCikis.Text = "Çıkış";
            this.buttonCikis.UseVisualStyleBackColor = false;
            this.buttonCikis.Click += new System.EventHandler(this.buttonCikis_Click);
            // 
            // AnasayfaFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Thistle;
            this.ClientSize = new System.Drawing.Size(1083, 681);
            this.Controls.Add(this.buttonCikis);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnasayfaFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Anasayfa";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnUList;
        private System.Windows.Forms.Button btnUEkleme;
        private System.Windows.Forms.Button btnKList;
        private System.Windows.Forms.Button btnKEkleme;
        private System.Windows.Forms.Button btnEIade;
        private System.Windows.Forms.Button btnEList;
        private System.Windows.Forms.Button btnEVerme;
        private System.Windows.Forms.Button btnGrafik;
        private System.Windows.Forms.Button btnSiralama;
        private System.Windows.Forms.Button buttonCikis;
    }
}

