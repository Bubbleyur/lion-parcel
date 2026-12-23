namespace WinFormsApp1
{
    partial class Paket_Saya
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
            labelTitle = new Label();
            labelSubtitle = new Label();
            btnFilterSemua = new Button();
            btnFilterSedang = new Button();
            btnFilterDititipkan = new Button();
            btnFilterSelesai = new Button();
            panel1 = new Panel();
            lblKode1 = new Label();
            lblStatus1 = new Label();
            lblNama1 = new Label();
            lblAsal1Label = new Label();
            lblAsal1 = new Label();
            lblTujuan1Label = new Label();
            lblTujuan1 = new Label();
            lblPenerima1Label = new Label();
            lblPenerima1 = new Label();
            lblBerat1Label = new Label();
            lblBerat1 = new Label();
            lblLayanan1Label = new Label();
            lblLayanan1 = new Label();
            btnDetail1 = new Button();
            btnSerah1 = new Button();
            btnTitip1 = new Button();
            panel2 = new Panel();
            lblKode2 = new Label();
            lblStatus2 = new Label();
            lblNama2 = new Label();
            lblAsal2Label = new Label();
            lblAsal2 = new Label();
            lblTujuan2Label = new Label();
            lblTujuan2 = new Label();
            lblPenerima2Label = new Label();
            lblPenerima2 = new Label();
            lblBerat2Label = new Label();
            lblBerat2 = new Label();
            lblLayanan2Label = new Label();
            lblLayanan2 = new Label();
            btnDetail2 = new Button();
            btnSerah2 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(182, 48);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Paket Saya";
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Location = new Point(12, 60);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(405, 25);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Daftar paket yang menjadi tanggung jawab Anda";
            // 
            // btnFilterSemua
            // 
            btnFilterSemua.Location = new Point(12, 95);
            btnFilterSemua.Name = "btnFilterSemua";
            btnFilterSemua.Size = new Size(80, 34);
            btnFilterSemua.TabIndex = 2;
            btnFilterSemua.Text = "Semua";
            btnFilterSemua.UseVisualStyleBackColor = true;
            // 
            // btnFilterSedang
            // 
            btnFilterSedang.Location = new Point(98, 95);
            btnFilterSedang.Name = "btnFilterSedang";
            btnFilterSedang.Size = new Size(140, 34);
            btnFilterSedang.TabIndex = 3;
            btnFilterSedang.Text = "Sedang Dibawa";
            btnFilterSedang.UseVisualStyleBackColor = true;
            // 
            // btnFilterDititipkan
            // 
            btnFilterDititipkan.Location = new Point(244, 95);
            btnFilterDititipkan.Name = "btnFilterDititipkan";
            btnFilterDititipkan.Size = new Size(110, 34);
            btnFilterDititipkan.TabIndex = 4;
            btnFilterDititipkan.Text = "Dititipkan";
            btnFilterDititipkan.UseVisualStyleBackColor = true;
            // 
            // btnFilterSelesai
            // 
            btnFilterSelesai.Location = new Point(360, 95);
            btnFilterSelesai.Name = "btnFilterSelesai";
            btnFilterSelesai.Size = new Size(90, 34);
            btnFilterSelesai.TabIndex = 5;
            btnFilterSelesai.Text = "Selesai";
            btnFilterSelesai.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnTitip1);
            panel1.Controls.Add(btnSerah1);
            panel1.Controls.Add(btnDetail1);
            panel1.Controls.Add(lblLayanan1);
            panel1.Controls.Add(lblLayanan1Label);
            panel1.Controls.Add(lblBerat1);
            panel1.Controls.Add(lblBerat1Label);
            panel1.Controls.Add(lblPenerima1);
            panel1.Controls.Add(lblPenerima1Label);
            panel1.Controls.Add(lblTujuan1);
            panel1.Controls.Add(lblTujuan1Label);
            panel1.Controls.Add(lblAsal1);
            panel1.Controls.Add(lblAsal1Label);
            panel1.Controls.Add(lblNama1);
            panel1.Controls.Add(lblStatus1);
            panel1.Controls.Add(lblKode1);
            panel1.Location = new Point(12, 140);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 260);
            panel1.TabIndex = 6;
            // 
            // lblKode1
            // 
            lblKode1.AutoSize = true;
            lblKode1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKode1.Location = new Point(13, 11);
            lblKode1.Name = "lblKode1";
            lblKode1.Size = new Size(71, 25);
            lblKode1.TabIndex = 0;
            lblKode1.Text = "PKT-001";
            // 
            // lblStatus1
            // 
            lblStatus1.AutoSize = true;
            lblStatus1.Location = new Point(580, 11);
            lblStatus1.Name = "lblStatus1";
            lblStatus1.Size = new Size(183, 25);
            lblStatus1.TabIndex = 1;
            lblStatus1.Text = "Status: Sedang Dibawa";
            // 
            // lblNama1
            // 
            lblNama1.AutoSize = true;
            lblNama1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNama1.Location = new Point(3, 36);
            lblNama1.Name = "lblNama1";
            lblNama1.Size = new Size(251, 48);
            lblNama1.TabIndex = 2;
            lblNama1.Text = "(namabarang)";
            // 
            // lblAsal1Label
            // 
            lblAsal1Label.AutoSize = true;
            lblAsal1Label.Location = new Point(13, 90);
            lblAsal1Label.Name = "lblAsal1Label";
            lblAsal1Label.Size = new Size(42, 25);
            lblAsal1Label.TabIndex = 3;
            lblAsal1Label.Text = "Asal";
            // 
            // lblAsal1
            // 
            lblAsal1.AutoSize = true;
            lblAsal1.Location = new Point(200, 90);
            lblAsal1.Name = "lblAsal1";
            lblAsal1.Size = new Size(185, 25);
            lblAsal1.TabIndex = 4;
            lblAsal1.Text = "Cabang A - Gudang B";
            // 
            // lblTujuan1Label
            // 
            lblTujuan1Label.AutoSize = true;
            lblTujuan1Label.Location = new Point(13, 115);
            lblTujuan1Label.Name = "lblTujuan1Label";
            lblTujuan1Label.Size = new Size(63, 25);
            lblTujuan1Label.TabIndex = 5;
            lblTujuan1Label.Text = "Tujuan";
            // 
            // lblTujuan1
            // 
            lblTujuan1.AutoSize = true;
            lblTujuan1.Location = new Point(200, 115);
            lblTujuan1.Name = "lblTujuan1";
            lblTujuan1.Size = new Size(240, 25);
            lblTujuan1.TabIndex = 6;
            lblTujuan1.Text = "Jl. Mawar No. 10, Surabaya";
            // 
            // lblPenerima1Label
            // 
            lblPenerima1Label.AutoSize = true;
            lblPenerima1Label.Location = new Point(13, 140);
            lblPenerima1Label.Name = "lblPenerima1Label";
            lblPenerima1Label.Size = new Size(86, 25);
            lblPenerima1Label.TabIndex = 7;
            lblPenerima1Label.Text = "Penerima";
            // 
            // lblPenerima1
            // 
            lblPenerima1.AutoSize = true;
            lblPenerima1.Location = new Point(200, 140);
            lblPenerima1.Name = "lblPenerima1";
            lblPenerima1.Size = new Size(279, 25);
            lblPenerima1.TabIndex = 8;
            lblPenerima1.Text = "Budi Santoso (0812-3456-7890)";
            // 
            // lblBerat1Label
            // 
            lblBerat1Label.AutoSize = true;
            lblBerat1Label.Location = new Point(13, 165);
            lblBerat1Label.Name = "lblBerat1Label";
            lblBerat1Label.Size = new Size(52, 25);
            lblBerat1Label.TabIndex = 9;
            lblBerat1Label.Text = "Berat";
            // 
            // lblBerat1
            // 
            lblBerat1.AutoSize = true;
            lblBerat1.Location = new Point(200, 165);
            lblBerat1.Name = "lblBerat1";
            lblBerat1.Size = new Size(47, 25);
            lblBerat1.TabIndex = 10;
            lblBerat1.Text = "2 kg";
            // 
            // lblLayanan1Label
            // 
            lblLayanan1Label.AutoSize = true;
            lblLayanan1Label.Location = new Point(13, 190);
            lblLayanan1Label.Name = "lblLayanan1Label";
            lblLayanan1Label.Size = new Size(76, 25);
            lblLayanan1Label.TabIndex = 11;
            lblLayanan1Label.Text = "Layanan";
            // 
            // lblLayanan1
            // 
            lblLayanan1.AutoSize = true;
            lblLayanan1.Location = new Point(200, 190);
            lblLayanan1.Name = "lblLayanan1";
            lblLayanan1.Size = new Size(84, 25);
            lblLayanan1.TabIndex = 12;
            lblLayanan1.Text = "Next Day";
            // 
            // btnDetail1
            // 
            btnDetail1.Location = new Point(13, 218);
            btnDetail1.Name = "btnDetail1";
            btnDetail1.Size = new Size(240, 34);
            btnDetail1.TabIndex = 13;
            btnDetail1.Text = "Lihat Detail";
            btnDetail1.UseVisualStyleBackColor = true;
            // 
            // btnSerah1
            // 
            btnSerah1.Location = new Point(259, 218);
            btnSerah1.Name = "btnSerah1";
            btnSerah1.Size = new Size(250, 34);
            btnSerah1.TabIndex = 14;
            btnSerah1.Text = "Serah Terima";
            btnSerah1.UseVisualStyleBackColor = true;
            // 
            // btnTitip1
            // 
            btnTitip1.Location = new Point(515, 218);
            btnTitip1.Name = "btnTitip1";
            btnTitip1.Size = new Size(248, 34);
            btnTitip1.TabIndex = 15;
            btnTitip1.Text = "Titipkan";
            btnTitip1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnSerah2);
            panel2.Controls.Add(btnDetail2);
            panel2.Controls.Add(lblLayanan2);
            panel2.Controls.Add(lblLayanan2Label);
            panel2.Controls.Add(lblBerat2);
            panel2.Controls.Add(lblBerat2Label);
            panel2.Controls.Add(lblPenerima2);
            panel2.Controls.Add(lblPenerima2Label);
            panel2.Controls.Add(lblTujuan2);
            panel2.Controls.Add(lblTujuan2Label);
            panel2.Controls.Add(lblAsal2);
            panel2.Controls.Add(lblAsal2Label);
            panel2.Controls.Add(lblNama2);
            panel2.Controls.Add(lblStatus2);
            panel2.Controls.Add(lblKode2);
            panel2.Location = new Point(12, 410);
            panel2.Name = "panel2";
            panel2.Size = new Size(776, 260);
            panel2.TabIndex = 7;
            // 
            // lblKode2
            // 
            lblKode2.AutoSize = true;
            lblKode2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKode2.Location = new Point(13, 11);
            lblKode2.Name = "lblKode2";
            lblKode2.Size = new Size(71, 25);
            lblKode2.TabIndex = 0;
            lblKode2.Text = "PKT-002";
            // 
            // lblStatus2
            // 
            lblStatus2.AutoSize = true;
            lblStatus2.Location = new Point(610, 11);
            lblStatus2.Name = "lblStatus2";
            lblStatus2.Size = new Size(153, 25);
            lblStatus2.TabIndex = 1;
            lblStatus2.Text = "Status: Dititipkan";
            // 
            // lblNama2
            // 
            lblNama2.AutoSize = true;
            lblNama2.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNama2.Location = new Point(3, 36);
            lblNama2.Name = "lblNama2";
            lblNama2.Size = new Size(251, 48);
            lblNama2.TabIndex = 2;
            lblNama2.Text = "(namabarang)";
            // 
            // lblAsal2Label
            // 
            lblAsal2Label.AutoSize = true;
            lblAsal2Label.Location = new Point(13, 90);
            lblAsal2Label.Name = "lblAsal2Label";
            lblAsal2Label.Size = new Size(42, 25);
            lblAsal2Label.TabIndex = 3;
            lblAsal2Label.Text = "Asal";
            // 
            // lblAsal2
            // 
            lblAsal2.AutoSize = true;
            lblAsal2.Location = new Point(200, 90);
            lblAsal2.Name = "lblAsal2";
            lblAsal2.Size = new Size(185, 25);
            lblAsal2.TabIndex = 4;
            lblAsal2.Text = "Cabang A - Gudang B";
            // 
            // lblTujuan2Label
            // 
            lblTujuan2Label.AutoSize = true;
            lblTujuan2Label.Location = new Point(13, 115);
            lblTujuan2Label.Name = "lblTujuan2Label";
            lblTujuan2Label.Size = new Size(63, 25);
            lblTujuan2Label.TabIndex = 5;
            lblTujuan2Label.Text = "Tujuan";
            // 
            // lblTujuan2
            // 
            lblTujuan2.AutoSize = true;
            lblTujuan2.Location = new Point(200, 115);
            lblTujuan2.Name = "lblTujuan2";
            lblTujuan2.Size = new Size(238, 25);
            lblTujuan2.TabIndex = 6;
            lblTujuan2.Text = "Jl. Melati No. 5, Sidoarjo";
            // 
            // lblPenerima2Label
            // 
            lblPenerima2Label.AutoSize = true;
            lblPenerima2Label.Location = new Point(13, 140);
            lblPenerima2Label.Name = "lblPenerima2Label";
            lblPenerima2Label.Size = new Size(86, 25);
            lblPenerima2Label.TabIndex = 7;
            lblPenerima2Label.Text = "Penerima";
            // 
            // lblPenerima2
            // 
            lblPenerima2.AutoSize = true;
            lblPenerima2.Location = new Point(200, 140);
            lblPenerima2.Name = "lblPenerima2";
            lblPenerima2.Size = new Size(262, 25);
            lblPenerima2.TabIndex = 8;
            lblPenerima2.Text = "Siti Aminah (0813-1111-2222)";
            // 
            // lblBerat2Label
            // 
            lblBerat2Label.AutoSize = true;
            lblBerat2Label.Location = new Point(13, 165);
            lblBerat2Label.Name = "lblBerat2Label";
            lblBerat2Label.Size = new Size(52, 25);
            lblBerat2Label.TabIndex = 9;
            lblBerat2Label.Text = "Berat";
            // 
            // lblBerat2
            // 
            lblBerat2.AutoSize = true;
            lblBerat2.Location = new Point(200, 165);
            lblBerat2.Name = "lblBerat2";
            lblBerat2.Size = new Size(47, 25);
            lblBerat2.TabIndex = 10;
            lblBerat2.Text = "1 kg";
            // 
            // lblLayanan2Label
            // 
            lblLayanan2Label.AutoSize = true;
            lblLayanan2Label.Location = new Point(13, 190);
            lblLayanan2Label.Name = "lblLayanan2Label";
            lblLayanan2Label.Size = new Size(76, 25);
            lblLayanan2Label.TabIndex = 11;
            lblLayanan2Label.Text = "Layanan";
            // 
            // lblLayanan2
            // 
            lblLayanan2.AutoSize = true;
            lblLayanan2.Location = new Point(200, 190);
            lblLayanan2.Name = "lblLayanan2";
            lblLayanan2.Size = new Size(69, 25);
            lblLayanan2.TabIndex = 12;
            lblLayanan2.Text = "Reguler";
            // 
            // btnDetail2
            // 
            btnDetail2.Location = new Point(13, 218);
            btnDetail2.Name = "btnDetail2";
            btnDetail2.Size = new Size(370, 34);
            btnDetail2.TabIndex = 13;
            btnDetail2.Text = "Lihat Detail";
            btnDetail2.UseVisualStyleBackColor = true;
            // 
            // btnSerah2
            // 
            btnSerah2.Location = new Point(389, 218);
            btnSerah2.Name = "btnSerah2";
            btnSerah2.Size = new Size(374, 34);
            btnSerah2.TabIndex = 14;
            btnSerah2.Text = "Serah Terima";
            btnSerah2.UseVisualStyleBackColor = true;
            // 
            // Paket_Saya
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 690);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnFilterSelesai);
            Controls.Add(btnFilterDititipkan);
            Controls.Add(btnFilterSedang);
            Controls.Add(btnFilterSemua);
            Controls.Add(labelSubtitle);
            Controls.Add(labelTitle);
            Name = "Paket_Saya";
            Text = "Paket Saya";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelSubtitle;
        private Button btnFilterSemua;
        private Button btnFilterSedang;
        private Button btnFilterDititipkan;
        private Button btnFilterSelesai;
        private Panel panel1;
        private Label lblKode1;
        private Label lblStatus1;
        private Label lblNama1;
        private Label lblAsal1Label;
        private Label lblAsal1;
        private Label lblTujuan1Label;
        private Label lblTujuan1;
        private Label lblPenerima1Label;
        private Label lblPenerima1;
        private Label lblBerat1Label;
        private Label lblBerat1;
        private Label lblLayanan1Label;
        private Label lblLayanan1;
        private Button btnDetail1;
        private Button btnSerah1;
        private Button btnTitip1;
        private Panel panel2;
        private Label lblKode2;
        private Label lblStatus2;
        private Label lblNama2;
        private Label lblAsal2Label;
        private Label lblAsal2;
        private Label lblTujuan2Label;
        private Label lblTujuan2;
        private Label lblPenerima2Label;
        private Label lblPenerima2;
        private Label lblBerat2Label;
        private Label lblBerat2;
        private Label lblLayanan2Label;
        private Label lblLayanan2;
        private Button btnDetail2;
        private Button btnSerah2;
    }
}
