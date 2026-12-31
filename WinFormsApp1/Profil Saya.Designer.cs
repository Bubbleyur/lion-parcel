namespace WinFormsApp1
{
    partial class Profil_Saya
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
            panelProfile = new Panel();
            panelAvatar = new Panel();
            lblAvatar = new Label();
            lblNamaLabel = new Label();
            lblNama = new Label();
            lblUsernameLabel = new Label();
            lblUsername = new Label();
            lblRoleLabel = new Label();
            lblRole = new Label();
            lblCabangLabel = new Label();
            lblCabang = new Label();
            lblNoTelpLokasiLabel = new Label();
            lblNoTelpLokasi = new Label();
            lblPerformaLabel = new Label();
            lblPerforma = new Label();
            lblTerakhirBekerjaLabel = new Label();
            lblTerakhirBekerja = new Label();
            lblTotalLabel = new Label();
            lblTotal = new Label();
            btnRefresh = new Button();
            btnLogout = new Button();
            panelProfile.SuspendLayout();
            panelAvatar.SuspendLayout();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(178, 48);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Profil Saya";
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Location = new Point(12, 60);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(214, 25);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Informasi akun kurir Anda";
            // 
            // panelProfile
            // 
            panelProfile.Controls.Add(btnLogout);
            panelProfile.Controls.Add(btnRefresh);
            panelProfile.Controls.Add(lblTotal);
            panelProfile.Controls.Add(lblTotalLabel);
            panelProfile.Controls.Add(lblTerakhirBekerja);
            panelProfile.Controls.Add(lblTerakhirBekerjaLabel);
            panelProfile.Controls.Add(lblPerforma);
            panelProfile.Controls.Add(lblPerformaLabel);
            panelProfile.Controls.Add(lblNoTelpLokasi);
            panelProfile.Controls.Add(lblNoTelpLokasiLabel);
            panelProfile.Controls.Add(lblCabang);
            panelProfile.Controls.Add(lblCabangLabel);
            panelProfile.Controls.Add(lblRole);
            panelProfile.Controls.Add(lblRoleLabel);
            panelProfile.Controls.Add(lblUsername);
            panelProfile.Controls.Add(lblUsernameLabel);
            panelProfile.Controls.Add(lblNama);
            panelProfile.Controls.Add(lblNamaLabel);
            panelProfile.Controls.Add(panelAvatar);
            panelProfile.Location = new Point(12, 100);
            panelProfile.Name = "panelProfile";
            panelProfile.Size = new Size(776, 420);
            panelProfile.TabIndex = 2;
            // 
            // panelAvatar
            // 
            panelAvatar.BorderStyle = BorderStyle.FixedSingle;
            panelAvatar.Controls.Add(lblAvatar);
            panelAvatar.Location = new Point(20, 20);
            panelAvatar.Name = "panelAvatar";
            panelAvatar.Size = new Size(120, 120);
            panelAvatar.TabIndex = 0;
            // 
            // lblAvatar
            // 
            lblAvatar.AutoSize = true;
            lblAvatar.Location = new Point(38, 47);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(45, 25);
            lblAvatar.TabIndex = 0;
            lblAvatar.Text = "Foto";
            // 
            // lblNamaLabel
            // 
            lblNamaLabel.AutoSize = true;
            lblNamaLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNamaLabel.Location = new Point(170, 20);
            lblNamaLabel.Name = "lblNamaLabel";
            lblNamaLabel.Size = new Size(59, 25);
            lblNamaLabel.TabIndex = 1;
            lblNamaLabel.Text = "Nama";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(360, 20);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(19, 25);
            lblNama.TabIndex = 2;
            lblNama.Text = "-";
            // 
            // lblUsernameLabel
            // 
            lblUsernameLabel.AutoSize = true;
            lblUsernameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsernameLabel.Location = new Point(170, 55);
            lblUsernameLabel.Name = "lblUsernameLabel";
            lblUsernameLabel.Size = new Size(97, 25);
            lblUsernameLabel.TabIndex = 3;
            lblUsernameLabel.Text = "Username";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(360, 55);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(19, 25);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "-";
            // 
            // lblRoleLabel
            // 
            lblRoleLabel.AutoSize = true;
            lblRoleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoleLabel.Location = new Point(170, 90);
            lblRoleLabel.Name = "lblRoleLabel";
            lblRoleLabel.Size = new Size(49, 25);
            lblRoleLabel.TabIndex = 5;
            lblRoleLabel.Text = "Role";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(360, 90);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(19, 25);
            lblRole.TabIndex = 6;
            lblRole.Text = "-";
            // 
            // lblCabangLabel
            // 
            lblCabangLabel.AutoSize = true;
            lblCabangLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCabangLabel.Location = new Point(170, 125);
            lblCabangLabel.Name = "lblCabangLabel";
            lblCabangLabel.Size = new Size(152, 25);
            lblCabangLabel.TabIndex = 7;
            lblCabangLabel.Text = "Cabang / Lokasi";
            // 
            // lblCabang
            // 
            lblCabang.AutoSize = true;
            lblCabang.Location = new Point(360, 125);
            lblCabang.Name = "lblCabang";
            lblCabang.Size = new Size(19, 25);
            lblCabang.TabIndex = 8;
            lblCabang.Text = "-";
            // 
            // lblNoTelpLokasiLabel
            // 
            lblNoTelpLokasiLabel.AutoSize = true;
            lblNoTelpLokasiLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNoTelpLokasiLabel.Location = new Point(20, 175);
            lblNoTelpLokasiLabel.Name = "lblNoTelpLokasiLabel";
            lblNoTelpLokasiLabel.Size = new Size(131, 25);
            lblNoTelpLokasiLabel.TabIndex = 9;
            lblNoTelpLokasiLabel.Text = "No. Telp Lokasi";
            // 
            // lblNoTelpLokasi
            // 
            lblNoTelpLokasi.AutoSize = true;
            lblNoTelpLokasi.Location = new Point(220, 175);
            lblNoTelpLokasi.Name = "lblNoTelpLokasi";
            lblNoTelpLokasi.Size = new Size(19, 25);
            lblNoTelpLokasi.TabIndex = 10;
            lblNoTelpLokasi.Text = "-";
            // 
            // lblPerformaLabel
            // 
            lblPerformaLabel.AutoSize = true;
            lblPerformaLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPerformaLabel.Location = new Point(20, 210);
            lblPerformaLabel.Name = "lblPerformaLabel";
            lblPerformaLabel.Size = new Size(137, 25);
            lblPerformaLabel.TabIndex = 11;
            lblPerformaLabel.Text = "Performa Kurir";
            // 
            // lblPerforma
            // 
            lblPerforma.AutoSize = true;
            lblPerforma.Location = new Point(220, 210);
            lblPerforma.Name = "lblPerforma";
            lblPerforma.Size = new Size(19, 25);
            lblPerforma.TabIndex = 12;
            lblPerforma.Text = "-";
            // 
            // lblTerakhirBekerjaLabel
            // 
            lblTerakhirBekerjaLabel.AutoSize = true;
            lblTerakhirBekerjaLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTerakhirBekerjaLabel.Location = new Point(20, 245);
            lblTerakhirBekerjaLabel.Name = "lblTerakhirBekerjaLabel";
            lblTerakhirBekerjaLabel.Size = new Size(145, 25);
            lblTerakhirBekerjaLabel.TabIndex = 13;
            lblTerakhirBekerjaLabel.Text = "Terakhir Bekerja";
            // 
            // lblTerakhirBekerja
            // 
            lblTerakhirBekerja.AutoSize = true;
            lblTerakhirBekerja.Location = new Point(220, 245);
            lblTerakhirBekerja.Name = "lblTerakhirBekerja";
            lblTerakhirBekerja.Size = new Size(19, 25);
            lblTerakhirBekerja.TabIndex = 14;
            lblTerakhirBekerja.Text = "-";
            // 
            // lblTotalLabel
            // 
            lblTotalLabel.AutoSize = true;
            lblTotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalLabel.Location = new Point(20, 280);
            lblTotalLabel.Name = "lblTotalLabel";
            lblTotalLabel.Size = new Size(171, 25);
            lblTotalLabel.TabIndex = 15;
            lblTotalLabel.Text = "Total Paket Selesai";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(220, 280);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(22, 25);
            lblTotal.TabIndex = 16;
            lblTotal.Text = "0";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(20, 340);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 34);
            btnRefresh.TabIndex = 17;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(150, 340);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 34);
            btnLogout.TabIndex = 18;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // Profil_Saya
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 540);
            Controls.Add(panelProfile);
            Controls.Add(labelSubtitle);
            Controls.Add(labelTitle);
            Name = "Profil_Saya";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Profil Saya";
            panelProfile.ResumeLayout(false);
            panelProfile.PerformLayout();
            panelAvatar.ResumeLayout(false);
            panelAvatar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelSubtitle;
        private Panel panelProfile;
        private Panel panelAvatar;
        private Label lblAvatar;
        private Label lblNamaLabel;
        private Label lblNama;
        private Label lblUsernameLabel;
        private Label lblUsername;
        private Label lblRoleLabel;
        private Label lblRole;
        private Label lblCabangLabel;
        private Label lblCabang;
        private Label lblNoTelpLokasiLabel;
        private Label lblNoTelpLokasi;
        private Label lblPerformaLabel;
        private Label lblPerforma;
        private Label lblTerakhirBekerjaLabel;
        private Label lblTerakhirBekerja;
        private Label lblTotalLabel;
        private Label lblTotal;
        private Button btnRefresh;
        private Button btnLogout;
    }
}
