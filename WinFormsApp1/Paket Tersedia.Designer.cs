namespace WinFormsApp1
{
    partial class Paket_Tersedia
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
            lblInfo = new Label();
            dgvPaket = new DataGridView();
            btnLihatDetail = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPaket).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(377, 48);
            label1.TabIndex = 0;
            label1.Text = "Daftar Paket Tersedia";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(12, 60);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(430, 25);
            lblInfo.TabIndex = 1;
            lblInfo.Text = "Paket di lokasi Anda yang siap diambil/diantar.";
            // 
            // dgvPaket
            // 
            dgvPaket.AllowUserToAddRows = false;
            dgvPaket.AllowUserToDeleteRows = false;
            dgvPaket.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPaket.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaket.Location = new Point(12, 100);
            dgvPaket.MultiSelect = false;
            dgvPaket.Name = "dgvPaket";
            dgvPaket.ReadOnly = true;
            dgvPaket.RowHeadersWidth = 62;
            dgvPaket.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPaket.Size = new Size(960, 360);
            dgvPaket.TabIndex = 2;
            // 
            // btnLihatDetail
            // 
            btnLihatDetail.Location = new Point(12, 470);
            btnLihatDetail.Name = "btnLihatDetail";
            btnLihatDetail.Size = new Size(150, 36);
            btnLihatDetail.TabIndex = 3;
            btnLihatDetail.Text = "Lihat Detail";
            btnLihatDetail.UseVisualStyleBackColor = true;
            btnLihatDetail.Click += btnLihatDetail_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(168, 470);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 36);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Paket_Tersedia
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 521);
            Controls.Add(btnRefresh);
            Controls.Add(btnLihatDetail);
            Controls.Add(dgvPaket);
            Controls.Add(lblInfo);
            Controls.Add(label1);
            Name = "Paket_Tersedia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paket Tersedia";
            ((System.ComponentModel.ISupportInitialize)dgvPaket).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblInfo;
        private DataGridView dgvPaket;
        private Button btnLihatDetail;
        private Button btnRefresh;
    }
}
