namespace WinFormsApp1
{
    partial class Profil_Saya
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
            panelProfile = new Panel();
            panelAvatar = new Panel();
            lblAvatar = new Label();
            lblNamaLabel = new Label();
            lblNama = new Label();
            lblUsernameLabel = new Label();
            lblUsername = new Label();
            lblHpLabel = new Label();
            lblHp = new Label();
            lblEmailLabel = new Label();
            lblEmail = new Label();
            lblCabangLabel = new Label();
            lblCabang = new Label();
            lblKendaraanLabel = new Label();
            lblKendaraan = new Label();
            lblTotalLabel = new Label();
            lblTotal = new Label();
            lblRatingLabel = new Label();
            lblRating = new Label();
            btnEditProfil = new Button();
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
            panelProfile.Controls.Add(btnEditProfil);
            panelProfile.Controls.Add(lblRating);
            panelProfile.Controls.Add(lblRatingLabel);
            panelProfile.Controls.Add(lblTotal);
            panelProfile.Controls.Add(lblTotalLabel);
            panelProfile.Controls.Add(lblKendaraan);
            panelProfile.Controls.Add(lblKendaraanLabel);
            panelProfile.Controls.Add(lblCabang);
            panelProfile.Controls.Add(lblCabangLabel);
            panelProfile.Controls.Add(lblEmail);
            panelProfile.Controls.Add(lblEmailLabel);
            panelProfile.Controls.Add(lblHp);
            panelProfile.Controls.Add(lblHpLabel);
            panelProfile.Controls.Add(lblUsername);
            panelProfile.Controls.Add(lblUsernameLabel);
            panelProfile.Controls.Add(lblNama);
            panelProfile.Controls.Add(lblNamaLabel);
            panelProfile.Controls.Add(panelAvatar);
            panelProfile.Location = new Point(12, 100);
            panelProfile.Name = "panelProfile";
            panelProfile.Size = new Size(776, 400);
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
            lblNama.Size = new Size(108, 25);
            lblNama.TabIndex = 2;
            lblNama.Text = "(nama kurir)";
            // 
            // lblUsernameLabel
            // 
            lblUsernameLabel.AutoSize = true;
            lblUsernameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsernameLabel.Location = new Point(170, 55);
            lblUsernameLabel.Name = "lblUsernameLabel";
            lblUsernameLabel.Size = new Size(128, 25);
            lblUsernameLabel.TabIndex = 3;
            lblUsernameLabel.Text = "Username / ID";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(360, 55);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(99, 25);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "(username)";
            // 
            // lblHpLabel
            // 
            lblHpLabel.AutoSize = true;
            lblHpLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHpLabel.Location = new Point(170, 90);
            lblHpLabel.Name = "lblHpLabel";
            lblHpLabel.Size = new Size(69, 25);
            lblHpLabel.TabIndex = 5;
            lblHpLabel.Text = "No. HP";
            // 
            // lblHp
            // 
            lblHp.AutoSize = true;
            lblHp.Location = new Point(360, 90);
            lblHp.Name = "lblHp";
            lblHp.Size = new Size(148, 25);
            lblHp.TabIndex = 6;
            lblHp.Text = "(08xx-xxxx-xxxx)";
            // 
            // lblEmailLabel
            // 
            lblEmailLabel.AutoSize = true;
            lblEmailLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailLabel.Location = new Point(170, 125);
            lblEmailLabel.Name = "lblEmailLabel";
            lblEmailLabel.Size = new Size(58, 25);
            lblEmailLabel.TabIndex = 7;
            lblEmailLabel.Text = "Email";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(360, 125);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(171, 25);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "(email@contoh.com)";
            // 
            // lblCabangLabel
            // 
            lblCabangLabel.AutoSize = true;
            lblCabangLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCabangLabel.Location = new Point(20, 175);
            lblCabangLabel.Name = "lblCabangLabel";
            lblCabangLabel.Size = new Size(74, 25);
            lblCabangLabel.TabIndex = 9;
            lblCabangLabel.Text = "Cabang";
            // 
            // lblCabang
            // 
            lblCabang.AutoSize = true;
            lblCabang.Location = new Point(220, 175);
            lblCabang.Name = "lblCabang";
            lblCabang.Size = new Size(167, 25);
            lblCabang.TabIndex = 10;
            lblCabang.Text = "(Cabang - Gudang)";
            // 
            // lblKendaraanLabel
            // 
            lblKendaraanLabel.AutoSize = true;
            lblKendaraanLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKendaraanLabel.Location = new Point(20, 210);
            lblKendaraanLabel.Name = "lblKendaraanLabel";
            lblKendaraanLabel.Size = new Size(101, 25);
            lblKendaraanLabel.TabIndex = 11;
            lblKendaraanLabel.Text = "Kendaraan";
            // 
            // lblKendaraan
            // 
            lblKendaraan.AutoSize = true;
            lblKendaraan.Location = new Point(220, 210);
            lblKendaraan.Name = "lblKendaraan";
            lblKendaraan.Size = new Size(127, 25);
            lblKendaraan.TabIndex = 12;
            lblKendaraan.Text = "(Motor - Plat)";
            // 
            // lblTotalLabel
            // 
            lblTotalLabel.AutoSize = true;
            lblTotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalLabel.Location = new Point(20, 245);
            lblTotalLabel.Name = "lblTotalLabel";
            lblTotalLabel.Size = new Size(171, 25);
            lblTotalLabel.TabIndex = 13;
            lblTotalLabel.Text = "Total Paket Selesai";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(220, 245);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(22, 25);
            lblTotal.TabIndex = 14;
            lblTotal.Text = "0";
            // 
            // lblRatingLabel
            // 
            lblRatingLabel.AutoSize = true;
            lblRatingLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRatingLabel.Location = new Point(20, 280);
            lblRatingLabel.Name = "lblRatingLabel";
            lblRatingLabel.Size = new Size(64, 25);
            lblRatingLabel.TabIndex = 15;
            lblRatingLabel.Text = "Rating";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(220, 280);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(71, 25);
            lblRating.TabIndex = 16;
            lblRating.Text = "0.0 / 5.0";
            // 
            // btnEditProfil
            // 
            btnEditProfil.Location = new Point(20, 340);
            btnEditProfil.Name = "btnEditProfil";
            btnEditProfil.Size = new Size(200, 34);
            btnEditProfil.TabIndex = 17;
            btnEditProfil.Text = "Edit Profil";
            btnEditProfil.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(230, 340);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 34);
            btnLogout.TabIndex = 18;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // Profil_Saya
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 520);
            Controls.Add(panelProfile);
            Controls.Add(labelSubtitle);
            Controls.Add(labelTitle);
            Name = "Profil_Saya";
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
        private Label lblHpLabel;
        private Label lblHp;
        private Label lblEmailLabel;
        private Label lblEmail;
        private Label lblCabangLabel;
        private Label lblCabang;
        private Label lblKendaraanLabel;
        private Label lblKendaraan;
        private Label lblTotalLabel;
        private Label lblTotal;
        private Label lblRatingLabel;
        private Label lblRating;
        private Button btnEditProfil;
        private Button btnLogout;
    }
}
