namespace WinFormsApp1
{
    partial class Paket_Saya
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
            labelTitle = new Label();
            labelSubtitle = new Label();
            btnFilterSemua = new Button();
            btnFilterSedang = new Button();
            btnFilterDititipkan = new Button();
            btnFilterSelesai = new Button();
            dgvPaket = new DataGridView();
            btnDetail = new Button();
            btnSerah = new Button();
            btnTitip = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPaket).BeginInit();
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
            btnFilterSemua.Click += btnSemua_Click;
            // 
            // btnFilterSedang
            // 
            btnFilterSedang.Location = new Point(98, 95);
            btnFilterSedang.Name = "btnFilterSedang";
            btnFilterSedang.Size = new Size(140, 34);
            btnFilterSedang.TabIndex = 3;
            btnFilterSedang.Text = "Sedang Dibawa";
            btnFilterSedang.UseVisualStyleBackColor = true;
            btnFilterSedang.Click += btnSedang_Click;
            // 
            // btnFilterDititipkan
            // 
            btnFilterDititipkan.Location = new Point(244, 95);
            btnFilterDititipkan.Name = "btnFilterDititipkan";
            btnFilterDititipkan.Size = new Size(110, 34);
            btnFilterDititipkan.TabIndex = 4;
            btnFilterDititipkan.Text = "Dititipkan";
            btnFilterDititipkan.UseVisualStyleBackColor = true;
            btnFilterDititipkan.Click += btnDititipkan_Click;
            // 
            // btnFilterSelesai
            // 
            btnFilterSelesai.Location = new Point(360, 95);
            btnFilterSelesai.Name = "btnFilterSelesai";
            btnFilterSelesai.Size = new Size(90, 34);
            btnFilterSelesai.TabIndex = 5;
            btnFilterSelesai.Text = "Selesai";
            btnFilterSelesai.UseVisualStyleBackColor = true;
            btnFilterSelesai.Click += btnSelesai_Click;
            // 
            // dgvPaket
            // 
            dgvPaket.AllowUserToAddRows = false;
            dgvPaket.AllowUserToDeleteRows = false;
            dgvPaket.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPaket.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaket.Location = new Point(12, 140);
            dgvPaket.MultiSelect = false;
            dgvPaket.Name = "dgvPaket";
            dgvPaket.ReadOnly = true;
            dgvPaket.RowHeadersWidth = 62;
            dgvPaket.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPaket.Size = new Size(1100, 380);
            dgvPaket.TabIndex = 6;
            // 
            // btnDetail
            // 
            btnDetail.Location = new Point(12, 530);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(130, 36);
            btnDetail.TabIndex = 7;
            btnDetail.Text = "Lihat Detail";
            btnDetail.UseVisualStyleBackColor = true;
            btnDetail.Click += btnLihatDetail_Click;
            // 
            // btnSerah
            // 
            btnSerah.Location = new Point(148, 530);
            btnSerah.Name = "btnSerah";
            btnSerah.Size = new Size(130, 36);
            btnSerah.TabIndex = 8;
            btnSerah.Text = "Serah Terima";
            btnSerah.UseVisualStyleBackColor = true;
            btnSerah.Click += btnSerahTerima_Click;
            // 
            // btnTitip
            // 
            btnTitip.Location = new Point(284, 530);
            btnTitip.Name = "btnTitip";
            btnTitip.Size = new Size(130, 36);
            btnTitip.TabIndex = 9;
            btnTitip.Text = "Titipkan";
            btnTitip.UseVisualStyleBackColor = true;
            btnTitip.Click += btnTitipkan_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(420, 530);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 36);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Paket_Saya
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1124, 581);
            Controls.Add(btnRefresh);
            Controls.Add(btnTitip);
            Controls.Add(btnSerah);
            Controls.Add(btnDetail);
            Controls.Add(dgvPaket);
            Controls.Add(btnFilterSelesai);
            Controls.Add(btnFilterDititipkan);
            Controls.Add(btnFilterSedang);
            Controls.Add(btnFilterSemua);
            Controls.Add(labelSubtitle);
            Controls.Add(labelTitle);
            Name = "Paket_Saya";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paket Saya";
            ((System.ComponentModel.ISupportInitialize)dgvPaket).EndInit();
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
        private DataGridView dgvPaket;
        private Button btnDetail;
        private Button btnSerah;
        private Button btnTitip;
        private Button btnRefresh;
    }
}
