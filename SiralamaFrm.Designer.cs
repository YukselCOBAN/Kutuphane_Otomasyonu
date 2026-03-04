namespace Kutuphane_Otomasyonu
{
    partial class SiralamaFrm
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
            this.buttonIptal = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelEnCok = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelEnAz = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(86, 139);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(792, 401);
            this.dataGridView1.TabIndex = 0;
            // 
            // buttonIptal
            // 
            this.buttonIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.buttonIptal.Location = new System.Drawing.Point(752, 564);
            this.buttonIptal.Name = "buttonIptal";
            this.buttonIptal.Size = new System.Drawing.Size(126, 43);
            this.buttonIptal.TabIndex = 1;
            this.buttonIptal.Text = "İptal";
            this.buttonIptal.UseVisualStyleBackColor = false;
            this.buttonIptal.Click += new System.EventHandler(this.buttonIptal_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(393, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "En Çok Kitap Okuyan Üye";
            // 
            // labelEnCok
            // 
            this.labelEnCok.AutoSize = true;
            this.labelEnCok.Location = new System.Drawing.Point(582, 37);
            this.labelEnCok.Name = "labelEnCok";
            this.labelEnCok.Size = new System.Drawing.Size(0, 16);
            this.labelEnCok.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(393, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "En Az Kitap Okuyan Üye";
            // 
            // labelEnAz
            // 
            this.labelEnAz.AutoSize = true;
            this.labelEnAz.Location = new System.Drawing.Point(572, 82);
            this.labelEnAz.Name = "labelEnAz";
            this.labelEnAz.Size = new System.Drawing.Size(0, 16);
            this.labelEnAz.TabIndex = 5;
            // 
            // SiralamaFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(230)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(963, 644);
            this.Controls.Add(this.labelEnAz);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.labelEnCok);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonIptal);
            this.Controls.Add(this.dataGridView1);
            this.Name = "SiralamaFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sıralama Sayfası";
            this.Load += new System.EventHandler(this.SiralamaFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonIptal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelEnCok;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelEnAz;
    }
}