namespace WinFormsApp1
{
    partial class Serah_Terima_Paket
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblPilih = new Label();
            cmbPaket = new ComboBox();
            lblDetailTitle = new Label();
            lblDetail = new Label();
            lblNamaPenerima = new Label();
            txtNamaPenerima = new TextBox();
            lblCatatan = new Label();
            txtCatatan = new TextBox();
            btnKirimKonfirmasi = new Button();
            btnGagalKirim = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(337, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Serah Terima Paket";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(12, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(595, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Catat serah terima paket ke penerima, lalu kirim untuk konfirmasi gudang.";
            // 
            // lblPilih
            // 
            lblPilih.AutoSize = true;
            lblPilih.Location = new Point(12, 100);
            lblPilih.Name = "lblPilih";
            lblPilih.Size = new Size(96, 25);
            lblPilih.TabIndex = 2;
            lblPilih.Text = "Pilih Paket";
            // 
            // cmbPaket
            // 
            cmbPaket.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaket.FormattingEnabled = true;
            cmbPaket.Location = new Point(12, 128);
            cmbPaket.Name = "cmbPaket";
            cmbPaket.Size = new Size(760, 33);
            cmbPaket.TabIndex = 3;
            cmbPaket.SelectedIndexChanged += cmbPaket_SelectedIndexChanged;
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailTitle.Location = new Point(12, 175);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(106, 25);
            lblDetailTitle.TabIndex = 4;
            lblDetailTitle.Text = "Detail Paket";
            // 
            // lblDetail
            // 
            lblDetail.AutoSize = true;
            lblDetail.Location = new Point(12, 205);
            lblDetail.Name = "lblDetail";
            lblDetail.Size = new Size(240, 25);
            lblDetail.TabIndex = 5;
            lblDetail.Text = "Pilih paket untuk melihat detail.";
            // 
            // lblNamaPenerima
            // 
            lblNamaPenerima.AutoSize = true;
            lblNamaPenerima.Location = new Point(12, 360);
            lblNamaPenerima.Name = "lblNamaPenerima";
            lblNamaPenerima.Size = new Size(212, 25);
            lblNamaPenerima.TabIndex = 6;
            lblNamaPenerima.Text = "Nama Penerima (diserah)";
            // 
            // txtNamaPenerima
            // 
            txtNamaPenerima.Location = new Point(12, 388);
            txtNamaPenerima.Name = "txtNamaPenerima";
            txtNamaPenerima.Size = new Size(760, 31);
            txtNamaPenerima.TabIndex = 7;
            // 
            // lblCatatan
            // 
            lblCatatan.AutoSize = true;
            lblCatatan.Location = new Point(12, 432);
            lblCatatan.Name = "lblCatatan";
            lblCatatan.Size = new Size(72, 25);
            lblCatatan.TabIndex = 8;
            lblCatatan.Text = "Catatan";
            // 
            // txtCatatan
            // 
            txtCatatan.Location = new Point(12, 460);
            txtCatatan.Multiline = true;
            txtCatatan.Name = "txtCatatan";
            txtCatatan.Size = new Size(760, 90);
            txtCatatan.TabIndex = 9;
            // 
            // btnKirimKonfirmasi
            // 
            btnKirimKonfirmasi.Location = new Point(12, 565);
            btnKirimKonfirmasi.Name = "btnKirimKonfirmasi";
            btnKirimKonfirmasi.Size = new Size(300, 40);
            btnKirimKonfirmasi.TabIndex = 10;
            btnKirimKonfirmasi.Text = "Kirim ke Gudang untuk Konfirmasi";
            btnKirimKonfirmasi.UseVisualStyleBackColor = true;
            btnKirimKonfirmasi.Click += btnKirimKonfirmasi_Click;
            // 
            // btnGagalKirim
            // 
            btnGagalKirim.Location = new Point(318, 565);
            btnGagalKirim.Name = "btnGagalKirim";
            btnGagalKirim.Size = new Size(180, 40);
            btnGagalKirim.TabIndex = 11;
            btnGagalKirim.Text = "Laporkan Gagal Kirim";
            btnGagalKirim.UseVisualStyleBackColor = true;
            btnGagalKirim.Click += btnGagalKirim_Click;
            // 
            // Serah_Terima_Paket
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 630);
            Controls.Add(btnGagalKirim);
            Controls.Add(btnKirimKonfirmasi);
            Controls.Add(txtCatatan);
            Controls.Add(lblCatatan);
            Controls.Add(txtNamaPenerima);
            Controls.Add(lblNamaPenerima);
            Controls.Add(lblDetail);
            Controls.Add(lblDetailTitle);
            Controls.Add(cmbPaket);
            Controls.Add(lblPilih);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "Serah_Terima_Paket";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Serah Terima Paket";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblPilih;
        private ComboBox cmbPaket;
        private Label lblDetailTitle;
        private Label lblDetail;
        private Label lblNamaPenerima;
        private TextBox txtNamaPenerima;
        private Label lblCatatan;
        private TextBox txtCatatan;
        private Button btnKirimKonfirmasi;
        private Button btnGagalKirim;
    }
}
