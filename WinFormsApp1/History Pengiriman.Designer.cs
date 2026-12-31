namespace WinFormsApp1
{
    partial class History_Pengiriman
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
            lblDari = new Label();
            dtpDari = new DateTimePicker();
            lblSampai = new Label();
            dtpSampai = new DateTimePicker();
            btnTampilkan = new Button();
            dgvHistory = new DataGridView();
            btnCetakPdf = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(330, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "History Pengiriman";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(12, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(402, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Riwayat pengiriman/serah terima paket Anda.";
            // 
            // lblDari
            // 
            lblDari.AutoSize = true;
            lblDari.Location = new Point(12, 100);
            lblDari.Name = "lblDari";
            lblDari.Size = new Size(44, 25);
            lblDari.TabIndex = 2;
            lblDari.Text = "Dari";
            // 
            // dtpDari
            // 
            dtpDari.Format = DateTimePickerFormat.Short;
            dtpDari.Location = new Point(62, 96);
            dtpDari.Name = "dtpDari";
            dtpDari.Size = new Size(150, 31);
            dtpDari.TabIndex = 3;
            // 
            // lblSampai
            // 
            lblSampai.AutoSize = true;
            lblSampai.Location = new Point(230, 100);
            lblSampai.Name = "lblSampai";
            lblSampai.Size = new Size(67, 25);
            lblSampai.TabIndex = 4;
            lblSampai.Text = "Sampai";
            // 
            // dtpSampai
            // 
            dtpSampai.Format = DateTimePickerFormat.Short;
            dtpSampai.Location = new Point(303, 96);
            dtpSampai.Name = "dtpSampai";
            dtpSampai.Size = new Size(150, 31);
            dtpSampai.TabIndex = 5;
            // 
            // btnTampilkan
            // 
            btnTampilkan.Location = new Point(470, 94);
            btnTampilkan.Name = "btnTampilkan";
            btnTampilkan.Size = new Size(110, 34);
            btnTampilkan.TabIndex = 6;
            btnTampilkan.Text = "Tampilkan";
            btnTampilkan.UseVisualStyleBackColor = true;
            btnTampilkan.Click += btnTampilkan_Click;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new Point(12, 140);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersWidth = 62;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1100, 380);
            dgvHistory.TabIndex = 7;
            // 
            // btnCetakPdf
            // 
            btnCetakPdf.Location = new Point(12, 530);
            btnCetakPdf.Name = "btnCetakPdf";
            btnCetakPdf.Size = new Size(180, 36);
            btnCetakPdf.TabIndex = 8;
            btnCetakPdf.Text = "Cetak Laporan PDF";
            btnCetakPdf.UseVisualStyleBackColor = true;
            btnCetakPdf.Click += btnCetakPdf_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(198, 530);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 36);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // History_Pengiriman
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1124, 581);
            Controls.Add(btnRefresh);
            Controls.Add(btnCetakPdf);
            Controls.Add(dgvHistory);
            Controls.Add(btnTampilkan);
            Controls.Add(dtpSampai);
            Controls.Add(lblSampai);
            Controls.Add(dtpDari);
            Controls.Add(lblDari);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "History_Pengiriman";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "History Pengiriman";
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblDari;
        private DateTimePicker dtpDari;
        private Label lblSampai;
        private DateTimePicker dtpSampai;
        private Button btnTampilkan;
        private DataGridView dgvHistory;
        private Button btnCetakPdf;
        private Button btnRefresh;
    }
}
