using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan password wajib diisi.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!UserRepository.TryLogin(username, password, out string error))
            {
                MessageBox.Show(error, "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form1 dashboard = new Form1();
            dashboard.FormClosed += (s, args) =>
            {
                if (Session.IsLoggingOut)
                {
                    Session.IsLoggingOut = false;
                    return;
                }
                this.Close();
            };
            dashboard.Show();
            this.Hide();
        }
    }
}
