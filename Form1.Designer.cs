namespace RevisiUCP1
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.lblStatusKoneksi = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpTanggal = new System.Windows.Forms.DateTimePicker();
            this.txtVolume = new System.Windows.Forms.TextBox();
            this.txtKeterangan = new System.Windows.Forms.TextBox();
            this.dgvDataHidrasi = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.lblTotalVolume = new System.Windows.Forms.Label();
            this.button7 = new System.Windows.Forms.Button();
            this.dtpCariTanggal = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataHidrasi)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(82, 29);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(193, 58);
            this.button1.TabIndex = 0;
            this.button1.Text = "Koneksi";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnKoneksi_Click);
            // 
            // lblStatusKoneksi
            // 
            this.lblStatusKoneksi.AutoSize = true;
            this.lblStatusKoneksi.Location = new System.Drawing.Point(75, 103);
            this.lblStatusKoneksi.Name = "lblStatusKoneksi";
            this.lblStatusKoneksi.Size = new System.Drawing.Size(239, 37);
            this.lblStatusKoneksi.TabIndex = 1;
            this.lblStatusKoneksi.Text = "Status Koneksi:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(93, 240);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 37);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tanggal ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(93, 332);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 37);
            this.label3.TabIndex = 3;
            this.label3.Text = "Volume";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(93, 426);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(182, 37);
            this.label4.TabIndex = 4;
            this.label4.Text = "Keterangan";
            // 
            // dtpTanggal
            // 
            this.dtpTanggal.Location = new System.Drawing.Point(427, 237);
            this.dtpTanggal.Name = "dtpTanggal";
            this.dtpTanggal.Size = new System.Drawing.Size(674, 44);
            this.dtpTanggal.TabIndex = 5;
            // 
            // txtVolume
            // 
            this.txtVolume.Location = new System.Drawing.Point(427, 329);
            this.txtVolume.Name = "txtVolume";
            this.txtVolume.Size = new System.Drawing.Size(674, 44);
            this.txtVolume.TabIndex = 6;
            // 
            // txtKeterangan
            // 
            this.txtKeterangan.Location = new System.Drawing.Point(427, 423);
            this.txtKeterangan.Name = "txtKeterangan";
            this.txtKeterangan.Size = new System.Drawing.Size(674, 44);
            this.txtKeterangan.TabIndex = 7;
            // 
            // dgvDataHidrasi
            // 
            this.dgvDataHidrasi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDataHidrasi.Location = new System.Drawing.Point(82, 597);
            this.dgvDataHidrasi.Name = "dgvDataHidrasi";
            this.dgvDataHidrasi.RowHeadersWidth = 123;
            this.dgvDataHidrasi.RowTemplate.Height = 46;
            this.dgvDataHidrasi.Size = new System.Drawing.Size(1950, 486);
            this.dgvDataHidrasi.TabIndex = 8;
            this.dgvDataHidrasi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDataHidrasi_CellClick);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1814, 127);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(218, 83);
            this.button2.TabIndex = 9;
            this.button2.Text = "Tampil Data";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnTampilSemua_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(1814, 197);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(218, 90);
            this.button3.TabIndex = 10;
            this.button3.Text = "Simpan";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1814, 275);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(218, 77);
            this.button4.TabIndex = 11;
            this.button4.Text = "Ubah";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.btnUbah_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(1814, 342);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(218, 89);
            this.button5.TabIndex = 12;
            this.button5.Text = "Hapus";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(1814, 423);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(218, 84);
            this.button6.TabIndex = 13;
            this.button6.Text = "Total Jumlah";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.btnHitungTotal_Click);
            // 
            // lblTotalVolume
            // 
            this.lblTotalVolume.AutoSize = true;
            this.lblTotalVolume.Location = new System.Drawing.Point(75, 1112);
            this.lblTotalVolume.Name = "lblTotalVolume";
            this.lblTotalVolume.Size = new System.Drawing.Size(98, 37);
            this.lblTotalVolume.TabIndex = 14;
            this.lblTotalVolume.Text = "Total:";
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(1244, 89);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(117, 57);
            this.button7.TabIndex = 16;
            this.button7.Text = "Cari";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.btnCari_Click);
            // 
            // dtpCariTanggal
            // 
            this.dtpCariTanggal.Location = new System.Drawing.Point(842, 96);
            this.dtpCariTanggal.Name = "dtpCariTanggal";
            this.dtpCariTanggal.Size = new System.Drawing.Size(356, 44);
            this.dtpCariTanggal.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(288F, 288F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(2266, 1352);
            this.Controls.Add(this.dtpCariTanggal);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.lblTotalVolume);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dgvDataHidrasi);
            this.Controls.Add(this.txtKeterangan);
            this.Controls.Add(this.txtVolume);
            this.Controls.Add(this.dtpTanggal);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblStatusKoneksi);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataHidrasi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblStatusKoneksi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTanggal;
        private System.Windows.Forms.TextBox txtKeterangan;
        private System.Windows.Forms.DataGridView dgvDataHidrasi;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        public System.Windows.Forms.TextBox txtVolume;
        private System.Windows.Forms.Label lblTotalVolume;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.DateTimePicker dtpCariTanggal;
    }
}

