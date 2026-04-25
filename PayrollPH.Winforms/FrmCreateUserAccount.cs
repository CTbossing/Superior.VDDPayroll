using Microsoft.Extensions.Configuration;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Audit;
using PayrollPH.Services.Security;
using PayrollPH.WinForms;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmCreateUserAccount : Form
    {
        private readonly PayrollDbContext _db;
        private readonly string _defaultPassword;

        public FrmCreateUserAccount() { InitializeComponent(); }

        public FrmCreateUserAccount(PayrollDbContext db) : this()
        {
            _db = db;

            // Read default password directly from appsettings.json
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _defaultPassword = config["AppSettings:DefaultPassword"] ?? "Welcome@123";

            this.Load += FrmCreateUserAccount_Load;
        }

        private void FrmCreateUserAccount_Load(object sender, EventArgs e)
        {
            // Populate roles dropdown — exclude Employee role (no login)
            var roles = _db.Roles
                .Where(r => r.RoleName != "Employee")
                .OrderBy(r => r.RoleName)
                .ToList();

            cboRole.DisplayMember = "RoleName";
            cboRole.ValueMember   = "RoleId";
            cboRole.DataSource    = roles;

            // Show default password info
            lblDefaultPassword.Text = $"Default password: {AppSettings.DefaultPassword}";
        }

        private void txtEmployeeNumber_Leave(object sender, EventArgs e)
        {
            LookupEmployee();
        }

        private void btnLookup_Click(object sender, EventArgs e)
        {
            LookupEmployee();
        }

        private void LookupEmployee()
        {
            string empNo = txtEmployeeNumber.Text.Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(empNo)) return;

            var employee = _db.Employees
                .FirstOrDefault(emp => emp.EmployeeNumber == empNo && emp.IsActive);

            if (employee == null)
            {
                lblEmployeeInfo.Text      = "No active employee found with that number.";
                lblEmployeeInfo.ForeColor = System.Drawing.Color.Red;
                txtUsername.Clear();
                return;
            }

            // Check if this employee already has a user account
            bool hasAccount = _db.Users.Any(u => u.EmployeeId == employee.EmployeeId);
            if (hasAccount)
            {
                lblEmployeeInfo.Text      = $"{employee.FullName} already has a user account.";
                lblEmployeeInfo.ForeColor = System.Drawing.Color.OrangeRed;
                txtUsername.Clear();
                return;
            }

            lblEmployeeInfo.Text      = $"{employee.FullName} — {employee.Department} | {employee.Position}";
            lblEmployeeInfo.ForeColor = System.Drawing.Color.FromArgb(0, 130, 0);

            // Auto-suggest username: firstname.surname (lowercase, no spaces)
            string suggested = $"{employee.FirstName.ToLower()}.{employee.Surname.ToLower()}"
                .Replace(" ", "");
            txtUsername.Text = suggested;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                string empNo = txtEmployeeNumber.Text.Trim().ToUpper();
                var employee = _db.Employees
                    .First(emp => emp.EmployeeNumber == empNo && emp.IsActive);

                var role = (Role)cboRole.SelectedItem;

                var user = new User
                {
                    UserName     = txtUsername.Text.Trim().ToLower(),
                    PasswordHash = PasswordHasher.Hash(AppSettings.DefaultPassword),
                    IsActive     = true,
                    EmployeeId   = employee.EmployeeId,
                    RoleId       = role.RoleId,
                    CreatedAt    = DateTime.Now
                };

                _db.Users.Add(user);
                _db.SaveChanges();

                // Audit log
                var audit = new AuditService(_db);
                audit.Log(
                    "USER_CREATED",
                    "User Account",
                    employee.EmployeeId,
                    UserSession.UserId,
                    $"User account created for {employee.FullName} " +
                    $"({employee.EmployeeNumber}) with role {role.RoleName}"
                );

                MessageBox.Show(
                    $"User account created successfully!\n\n" +
                    $"Employee : {employee.FullName}\n" +
                    $"Username : {user.UserName}\n" +
                    $"Role     : {role.RoleName}\n" +
                    $"Password : {AppSettings.DefaultPassword}\n\n" +
                    $"Please inform the user to change their password upon first login.",
                    "Account Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating user account:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeNumber.Text))
            { ShowWarning("Employee Number is required."); txtEmployeeNumber.Focus(); return false; }

            string empNo = txtEmployeeNumber.Text.Trim().ToUpper();
            var employee = _db.Employees
                .FirstOrDefault(emp => emp.EmployeeNumber == empNo && emp.IsActive);

            if (employee == null)
            { ShowWarning("No active employee found with that employee number."); txtEmployeeNumber.Focus(); return false; }

            bool hasAccount = _db.Users.Any(u => u.EmployeeId == employee.EmployeeId);
            if (hasAccount)
            { ShowWarning($"{employee.FullName} already has a user account."); txtEmployeeNumber.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            { ShowWarning("Username is required."); txtUsername.Focus(); return false; }

            // Check duplicate username
            string username = txtUsername.Text.Trim().ToLower();
            bool userExists = _db.Users.Any(u => u.UserName == username);
            if (userExists)
            { ShowWarning($"Username '{username}' is already taken."); txtUsername.Focus(); return false; }

            if (cboRole.SelectedItem == null)
            { ShowWarning("Please select a role."); cboRole.Focus(); return false; }

            return true;
        }

        private static void ShowWarning(string msg) =>
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}