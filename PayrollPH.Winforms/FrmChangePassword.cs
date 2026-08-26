using PayrollPH.Services.Security;
using PayrollPH.WinForms;
using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmChangePassword : Form
    {
        private readonly int _userId;

        public FrmChangePassword(int userId)
        {
            InitializeComponent();
            this.Icon = AppIcon.Default;
            _userId = userId;
            lblUsername.Text = $"Changing password for:  {UserSession.UserName}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // ── Validate ──────────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
            {
                MessageBox.Show("Please enter your current password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrentPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Please enter a new password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (txtNewPassword.Text.Length < 8)
            {
                MessageBox.Show("New password must be at least 8 characters.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("New password and confirmation do not match.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            // ── Verify current password ───────────────────────────────────
            try
            {
                using var db = DbContextFactory.Create();
                var user = db.Users.Find(_userId);

                if (user == null)
                {
                    MessageBox.Show("User not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!PasswordHasher.Verify(txtCurrentPassword.Text, user.PasswordHash))
                {
                    MessageBox.Show("Current password is incorrect.",
                        "Incorrect Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCurrentPassword.Clear();
                    txtCurrentPassword.Focus();
                    return;
                }

                // ── Save new password ─────────────────────────────────────
                user.PasswordHash = PasswordHasher.Hash(txtNewPassword.Text);
                db.SaveChanges();

                MessageBox.Show("Password changed successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            char mask = chkShowPassword.Checked ? '\0' : '*';
            txtCurrentPassword.PasswordChar = mask;
            txtNewPassword.PasswordChar = mask;
            txtConfirmPassword.PasswordChar = mask;
        }
    }
}