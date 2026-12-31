namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            lblLokasi = new Label();
            lblNamaKurir = new Label();
            label4 = new Label();
            btnPaketTersedia = new Button();
            btnPaketSaya = new Button();
            btnSerahTerima = new Button();
            btnHistory = new Button();
            btnProfil = new Button();
            label5 = new Label();
            panel1 = new Panel();
            lblPaketTersediaCount = new Label();
            label13Title = new Label();
            label6 = new Label();
            panel5 = new Panel();
            lblActivity1Time = new Label();
            lblActivity1Sub = new Label();
            lblActivity1 = new Label();
            panel6 = new Panel();
            lblActivity2Time = new Label();
            lblActivity2Sub = new Label();
            lblActivity2 = new Label();
            panel2 = new Panel();
            lblSedangDibawaCount = new Label();
            label16Title = new Label();
            panel3 = new Panel();
            lblSelesaiCount = new Label();
            label18Title = new Label();
            panel4 = new Panel();
            lblDititipkanCount = new Label();
            label20Title = new Label();
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(223, 32);
            label1.TabIndex = 0;
            label1.Text = "Kurir Leaderboard";
            // 
            // lblLokasi
            // 
            lblLokasi.AutoSize = true;
            lblLokasi.Location = new Point(12, 45);
            lblLokasi.Name = "lblLokasi";
            lblLokasi.Size = new Size(206, 25);
            lblLokasi.TabIndex = 1;
            lblLokasi.Text = "Sistem Ekspedisi - (Kota)";
            // 
            // lblNamaKurir
            // 
            lblNamaKurir.AutoSize = true;
            lblNamaKurir.Location = new Point(12, 87);
            lblNamaKurir.Name = "lblNamaKurir";
            lblNamaKurir.Size = new Size(99, 25);
            lblNamaKurir.TabIndex = 2;
            lblNamaKurir.Text = "(username)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 112);
            label4.Name = "label4";
            label4.Size = new Size(48, 25);
            label4.TabIndex = 3;
            label4.Text = "Kurir";
            // 
            // btnPaketTersedia
            // 
            btnPaketTersedia.Location = new Point(12, 150);
            btnPaketTersedia.Name = "btnPaketTersedia";
            btnPaketTersedia.Size = new Size(140, 34);
            btnPaketTersedia.TabIndex = 4;
            btnPaketTersedia.Text = "Paket Tersedia";
            btnPaketTersedia.UseVisualStyleBackColor = true;
            btnPaketTersedia.Click += btnPaketTersedia_Click;
            // 
            // btnPaketSaya
            // 
            btnPaketSaya.Location = new Point(158, 150);
            btnPaketSaya.Name = "btnPaketSaya";
            btnPaketSaya.Size = new Size(120, 34);
            btnPaketSaya.TabIndex = 5;
            btnPaketSaya.Text = "Paket Saya";
            btnPaketSaya.UseVisualStyleBackColor = true;
            btnPaketSaya.Click += btnPaketSaya_Click;
            // 
            // btnSerahTerima
            // 
            btnSerahTerima.Location = new Point(284, 150);
            btnSerahTerima.Name = "btnSerahTerima";
            btnSerahTerima.Size = new Size(130, 34);
            btnSerahTerima.TabIndex = 6;
            btnSerahTerima.Text = "Serah Terima";
            btnSerahTerima.UseVisualStyleBackColor = true;
            btnSerahTerima.Click += btnSerahTerima_Click;
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(420, 150);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(100, 34);
            btnHistory.TabIndex = 7;
            btnHistory.Text = "History";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnProfil
            // 
            btnProfil.Location = new Point(526, 150);
            btnProfil.Name = "btnProfil";
            btnProfil.Size = new Size(100, 34);
            btnProfil.TabIndex = 8;
            btnProfil.Text = "Profil Saya";
            btnProfil.UseVisualStyleBackColor = true;
            btnProfil.Click += btnProfil_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 198);
            label5.Name = "label5";
            label5.Size = new Size(231, 25);
            label5.TabIndex = 9;
            label5.Text = "Ringkasan pekerjaan hari ini";
            // 
            // panel1
            // 
            panel1.Controls.Add(label13Title);
            panel1.Controls.Add(lblPaketTersediaCount);
            panel1.Location = new Point(12, 226);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 150);
            panel1.TabIndex = 10;
            // 
            // lblPaketTersediaCount
            // 
            lblPaketTersediaCount.AutoSize = true;
            lblPaketTersediaCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaketTersediaCount.Location = new Point(16, 47);
            lblPaketTersediaCount.Name = "lblPaketTersediaCount";
            lblPaketTersediaCount.Size = new Size(41, 48);
            lblPaketTersediaCount.TabIndex = 0;
            lblPaketTersediaCount.Text = "0";
            // 
            // label13Title
            // 
            label13Title.AutoSize = true;
            label13Title.Location = new Point(18, 95);
            label13Title.Name = "label13Title";
            label13Title.Size = new Size(121, 25);
            label13Title.TabIndex = 1;
            label13Title.Text = "Paket tersedia";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 544);
            label6.Name = "label6";
            label6.Size = new Size(139, 25);
            label6.TabIndex = 11;
            label6.Text = "Recent Activities";
            // 
            // panel5
            // 
            panel5.Controls.Add(lblActivity1Time);
            panel5.Controls.Add(lblActivity1Sub);
            panel5.Controls.Add(lblActivity1);
            panel5.Location = new Point(12, 572);
            panel5.Name = "panel5";
            panel5.Size = new Size(606, 100);
            panel5.TabIndex = 12;
            // 
            // lblActivity1
            // 
            lblActivity1.AutoSize = true;
            lblActivity1.Location = new Point(18, 20);
            lblActivity1.Name = "lblActivity1";
            lblActivity1.Size = new Size(150, 25);
            lblActivity1.TabIndex = 0;
            lblActivity1.Text = "Belum ada aktivitas";
            // 
            // lblActivity1Sub
            // 
            lblActivity1Sub.AutoSize = true;
            lblActivity1Sub.Location = new Point(18, 54);
            lblActivity1Sub.Name = "lblActivity1Sub";
            lblActivity1Sub.Size = new Size(19, 25);
            lblActivity1Sub.TabIndex = 1;
            lblActivity1Sub.Text = "-";
            // 
            // lblActivity1Time
            // 
            lblActivity1Time.AutoSize = true;
            lblActivity1Time.Location = new Point(532, 36);
            lblActivity1Time.Name = "lblActivity1Time";
            lblActivity1Time.Size = new Size(19, 25);
            lblActivity1Time.TabIndex = 2;
            lblActivity1Time.Text = "-";
            // 
            // panel6
            // 
            panel6.Controls.Add(lblActivity2Time);
            panel6.Controls.Add(lblActivity2Sub);
            panel6.Controls.Add(lblActivity2);
            panel6.Location = new Point(10, 678);
            panel6.Name = "panel6";
            panel6.Size = new Size(606, 100);
            panel6.TabIndex = 13;
            // 
            // lblActivity2
            // 
            lblActivity2.AutoSize = true;
            lblActivity2.Location = new Point(18, 20);
            lblActivity2.Name = "lblActivity2";
            lblActivity2.Size = new Size(150, 25);
            lblActivity2.TabIndex = 0;
            lblActivity2.Text = "Belum ada aktivitas";
            // 
            // lblActivity2Sub
            // 
            lblActivity2Sub.AutoSize = true;
            lblActivity2Sub.Location = new Point(18, 54);
            lblActivity2Sub.Name = "lblActivity2Sub";
            lblActivity2Sub.Size = new Size(19, 25);
            lblActivity2Sub.TabIndex = 1;
            lblActivity2Sub.Text = "-";
            // 
            // lblActivity2Time
            // 
            lblActivity2Time.AutoSize = true;
            lblActivity2Time.Location = new Point(532, 36);
            lblActivity2Time.Name = "lblActivity2Time";
            lblActivity2Time.Size = new Size(19, 25);
            lblActivity2Time.TabIndex = 2;
            lblActivity2Time.Text = "-";
            // 
            // panel2
            // 
            panel2.Controls.Add(label16Title);
            panel2.Controls.Add(lblSedangDibawaCount);
            panel2.Location = new Point(318, 226);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 150);
            panel2.TabIndex = 14;
            // 
            // lblSedangDibawaCount
            // 
            lblSedangDibawaCount.AutoSize = true;
            lblSedangDibawaCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSedangDibawaCount.Location = new Point(16, 47);
            lblSedangDibawaCount.Name = "lblSedangDibawaCount";
            lblSedangDibawaCount.Size = new Size(41, 48);
            lblSedangDibawaCount.TabIndex = 0;
            lblSedangDibawaCount.Text = "0";
            // 
            // label16Title
            // 
            label16Title.AutoSize = true;
            label16Title.Location = new Point(18, 95);
            label16Title.Name = "label16Title";
            label16Title.Size = new Size(134, 25);
            label16Title.TabIndex = 1;
            label16Title.Text = "Sedang dibawa";
            // 
            // panel3
            // 
            panel3.Controls.Add(label18Title);
            panel3.Controls.Add(lblSelesaiCount);
            panel3.Location = new Point(318, 382);
            panel3.Name = "panel3";
            panel3.Size = new Size(300, 150);
            panel3.TabIndex = 15;
            // 
            // lblSelesaiCount
            // 
            lblSelesaiCount.AutoSize = true;
            lblSelesaiCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelesaiCount.Location = new Point(16, 47);
            lblSelesaiCount.Name = "lblSelesaiCount";
            lblSelesaiCount.Size = new Size(41, 48);
            lblSelesaiCount.TabIndex = 0;
            lblSelesaiCount.Text = "0";
            // 
            // label18Title
            // 
            label18Title.AutoSize = true;
            label18Title.Location = new Point(18, 95);
            label18Title.Name = "label18Title";
            label18Title.Size = new Size(117, 25);
            label18Title.TabIndex = 1;
            label18Title.Text = "Tugas Selesai";
            // 
            // panel4
            // 
            panel4.Controls.Add(label20Title);
            panel4.Controls.Add(lblDititipkanCount);
            panel4.Location = new Point(12, 382);
            panel4.Name = "panel4";
            panel4.Size = new Size(300, 150);
            panel4.TabIndex = 16;
            // 
            // lblDititipkanCount
            // 
            lblDititipkanCount.AutoSize = true;
            lblDititipkanCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDititipkanCount.Location = new Point(16, 47);
            lblDititipkanCount.Name = "lblDititipkanCount";
            lblDititipkanCount.Size = new Size(41, 48);
            lblDititipkanCount.TabIndex = 0;
            lblDititipkanCount.Text = "0";
            // 
            // label20Title
            // 
            label20Title.AutoSize = true;
            label20Title.Location = new Point(18, 95);
            label20Title.Name = "label20Title";
            label20Title.Size = new Size(141, 25);
            label20Title.TabIndex = 1;
            label20Title.Text = "Sudah dititipkan";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 800);
            Controls.Add(btnProfil);
            Controls.Add(btnHistory);
            Controls.Add(btnSerahTerima);
            Controls.Add(btnPaketSaya);
            Controls.Add(btnPaketTersedia);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(label6);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblNamaKurir);
            Controls.Add(lblLokasi);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard Kurir";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblLokasi;
        private Label lblNamaKurir;
        private Label label4;
        private Button btnPaketTersedia;
        private Button btnPaketSaya;
        private Button btnSerahTerima;
        private Button btnHistory;
        private Button btnProfil;
        private Label label5;
        private Panel panel1;
        private Label lblPaketTersediaCount;
        private Label label13Title;
        private Label label6;
        private Panel panel5;
        private Label lblActivity1Time;
        private Label lblActivity1Sub;
        private Label lblActivity1;
        private Panel panel6;
        private Label lblActivity2Time;
        private Label lblActivity2Sub;
        private Label lblActivity2;
        private Panel panel2;
        private Label lblSedangDibawaCount;
        private Label label16Title;
        private Panel panel3;
        private Label lblSelesaiCount;
        private Label label18Title;
        private Panel panel4;
        private Label lblDititipkanCount;
        private Label label20Title;
    }
}
