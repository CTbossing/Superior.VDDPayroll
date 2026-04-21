using PayrollPH.Services.Auth;
using PayrollPH.WinForms;
using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // Clear any previous session on load
            UserSession.Clear();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;

            try
            {
                using var db = DbContextFactory.Create();
                var authService = new AuthService(db);
                var result = authService.Login(txtUserName.Text.Trim(), txtPassword.Text);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Populate session
                UserSession.Start(result.UserId, result.Username, result.RoleName,
                    result.EmployeeID, result.RoleId);

                // Open main form; when it closes, reshow the login form
                var mainForm = new FrmMain();
                mainForm.FormClosed += (s, args) =>
                {
                    txtUserName.Clear();
                    txtPassword.Clear();
                    this.Show();
                };

                this.Hide();
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}