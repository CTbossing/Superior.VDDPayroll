using PayrollPH.Services.Security;
using PayrollPH.WinForms;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmResetUserPassword : Form
    {
        public FrmResetUserPassword()
        {
            InitializeComponent();
            this.Icon = AppIcon.Default;
            this.Load += FrmResetUserPassword_Load;
        }

        private void FrmResetUserPassword_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            using var db = DbContextFactory.Create();
            var users = db.Users
                .Where(u => u.IsActive)
                .OrderBy(u => u.UserName)
                .Select(u => new { u.UserId, u.UserName })
                .ToList();

            cboUsers.Items.Clear();
            foreach (var u in users)
                cboUsers.Items.Add(new UserItem { UserId = u.UserId, UserName = u.UserName });

            cboUsers.DisplayMember = "UserName";
            cboUsers.ValueMember = "UserId";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (cboUsers.SelectedItem == null)
            {
                MessageBox.Show("Please select a user account to reset.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = (UserItem)cboUsers.SelectedItem;

            var confirm = MessageBox.Show(
                $"Reset password for '{selected.UserName}'?\n\n"
                + $"New password will be set to the default password:\n\"{AppSettings.DefaultPassword}\"",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = DbContextFactory.Create();
                var user = db.Users.Find(selected.UserId);

                if (user == null)
                {
                    MessageBox.Show("User not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                user.PasswordHash = PasswordHasher.Hash(AppSettings.DefaultPassword);
                db.SaveChanges();

                MessageBox.Show(
                    $"Password for '{selected.UserName}' has been reset successfully.\n\n"
                    + $"They can now log in using the default password.",
                    "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        // ── Helper class for ComboBox items ───────────────────────────────
        private class UserItem
        {
            public int UserId { get; set; }
            public string UserName { get; set; }
            public override string ToString() => UserName;
        }
    }
}