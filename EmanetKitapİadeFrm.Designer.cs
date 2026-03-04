namespace Kutuphane_Otomasyonu
{
    partial class EmanetKitapİadeFrm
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
            this.buttonTeslimAl = new System.Windows.Forms.Button();
            this.buttonIptal = new System.Windows.Forms.Button();
            this.textBoxTcAra = new System.Windows.Forms.TextBox();
            this.textBoxBarkodNoAra = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(74, 135);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(862, 355);
            this.dataGridView1.TabIndex = 0;
            // 
            // buttonTeslimAl
            // 
            this.buttonTeslimAl.BackColor = System.Drawing.Color.YellowGreen;
            this.buttonTeslimAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonTeslimAl.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonTeslimAl.Location = new System.Drawing.Point(619, 518);
            this.buttonTeslimAl.Name = "buttonTeslimAl";
            this.buttonTeslimAl.Size = new System.Drawing.Size(138, 47);
            this.buttonTeslimAl.TabIndex = 1;
            this.buttonTeslimAl.Text = "Teslim Al";
            this.buttonTeslimAl.UseVisualStyleBackColor = false;
            this.buttonTeslimAl.Click += new System.EventHandler(this.buttonTeslimAl_Click);
            // 
            // buttonIptal
            // 
            this.buttonIptal.BackColor = System.Drawing.Color.Gold;
            this.buttonIptal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonIptal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonIptal.Location = new System.Drawing.Point(798, 518);
            this.buttonIptal.Name = "buttonIptal";
            this.buttonIptal.Size = new System.Drawing.Size(138, 47);
            this.buttonIptal.TabIndex = 3;
            this.buttonIptal.Text = "İptal";
            this.buttonIptal.UseVisualStyleBackColor = false;
            this.buttonIptal.Click += new System.EventHandler(this.buttonIptal_Click);
            // 
            // textBoxTcAra
            // 
            this.textBoxTcAra.Location = new System.Drawing.Point(428, 75);
            this.textBoxTcAra.Name = "textBoxTcAra";
            this.textBoxTcAra.Size = new System.Drawing.Size(159, 22);
            this.textBoxTcAra.TabIndex = 4;
            this.textBoxTcAra.TextChanged += new System.EventHandler(this.textBoxTcAra_TextChanged);
            // 
            // textBoxBarkodNoAra
            // 
            this.textBoxBarkodNoAra.Location = new System.Drawing.Point(777, 75);
            this.textBoxBarkodNoAra.Name = "textBoxBarkodNoAra";
            this.textBoxBarkodNoAra.Size = new System.Drawing.Size(159, 22);
            this.textBoxBarkodNoAra.TabIndex = 5;
            this.textBoxBarkodNoAra.TextChanged += new System.EventHandler(this.textBoxBarkodNoAra_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(356, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "TC Ara";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(661, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Barkod No Ara";
            // 
            // EmanetKitapİadeFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Salmon;
            this.ClientSize = new System.Drawing.Size(1014, 612);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxBarkodNoAra);
            this.Controls.Add(this.textBoxTcAra);
            this.Controls.Add(this.buttonIptal);
            this.Controls.Add(this.buttonTeslimAl);
            this.Controls.Add(this.dataGridView1);
            this.Name = "EmanetKitapİadeFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Emanet Kitap İade Sayfası";
            this.Load += new System.EventHandler(this.EmanetKitapİadeFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonTeslimAl;
        private System.Windows.Forms.Button buttonIptal;
        private System.Windows.Forms.TextBox textBoxTcAra;
        private System.Windows.Forms.TextBox textBoxBarkodNoAra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}