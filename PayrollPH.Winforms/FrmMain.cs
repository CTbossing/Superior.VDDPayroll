using PayrollPH.Data;
using PayrollPH.Services.Audit;
using PayrollPH.WinForms;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmMain : Form
    {
        private PayrollDbContext _db;

        public FrmMain()
        {
            InitializeComponent();
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (UserSession.RoleName != "SuperAdmin")
                mnuAdmin.Visible = false;

            this.Text = $"PayrollPH - {UserSession.UserName} ({UserSession.RoleName})";

            _db = DbContextFactory.Create();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            var employees = _db.Employees
                .Select(e => new
                {
                    e.EmployeeId,
                    e.EmployeeNumber,
                    FullName = string.IsNullOrWhiteSpace(e.MiddleName)
                        ? $"{e.FirstName} {e.Surname}"
                        : $"{e.FirstName} {e.MiddleName} {e.Surname}",
                    e.Department,
                    e.Position,
                    EmployeeType = e.EmployeeType.ToString(),
                    e.MonthlyBasicSalary,
                    e.IsActive,
                    LastUpdated = e.UpdatedAt ?? e.CreatedAt
                })
                .OrderBy(e => e.EmployeeNumber)
                .ToList();

            dgvEmployees.DataSource = employees;

            // Hide the internal ID column from the user
            if (dgvEmployees.Columns.Contains("EmployeeId"))
                dgvEmployees.Columns["EmployeeId"].Visible = false;

            // Add View button column only once
            if (!dgvEmployees.Columns.Contains("colActions"))
            {
                var btn = new DataGridViewButtonColumn
                {
                    Name = "colActions",
                    HeaderText = "Actions",
                    Text = "View",
                    UseColumnTextForButtonValue = true,
                    Width = 70
                };
                dgvEmployees.Columns.Add(btn);
            }
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvEmployees.Columns[e.ColumnIndex].Name == "colActions")
            {
                int employeeId = (int)dgvEmployees.Rows[e.RowIndex].Cells["EmployeeId"].Value;
                using var db = DbContextFactory.Create();
                var frm = new FrmEmployeeView(db, employeeId);
                frm.ShowDialog(this);
                LoadEmployees(); // refresh after viewing/editing
            }
        }

        private void FilterGrid(string keyword)
        {
            if (dgvEmployees.DataSource == null) return;

            // Reload fresh data then filter in-memory
            var employees = _db.Employees
                .Select(e => new
                {
                    e.EmployeeId,
                    e.EmployeeNumber,
                    FullName = string.IsNullOrWhiteSpace(e.MiddleName)
                        ? $"{e.FirstName} {e.Surname}"
                        : $"{e.FirstName} {e.MiddleName} {e.Surname}",
                    e.Department,
                    e.Position,
                    EmployeeType = e.EmployeeType.ToString(),
                    e.MonthlyBasicSalary,
                    e.IsActive,
                    LastUpdated = e.UpdatedAt ?? e.CreatedAt
                })
                .OrderBy(e => e.EmployeeNumber)
                .ToList();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.ToLower();
                employees = employees
                    .Where(e =>
                        (e.EmployeeNumber?.ToLower().Contains(kw) ?? false) ||
                        (e.FullName?.ToLower().Contains(kw) ?? false) ||
                        (e.Department?.ToLower().Contains(kw) ?? false) ||
                        (e.Position?.ToLower().Contains(kw) ?? false))
                    .ToList();
            }

            dgvEmployees.DataSource = employees;

            if (dgvEmployees.Columns.Contains("EmployeeId"))
                dgvEmployees.Columns["EmployeeId"].Visible = false;

            if (!dgvEmployees.Columns.Contains("colActions"))
            {
                var btn = new DataGridViewButtonColumn
                {
                    Name = "colActions",
                    HeaderText = "Actions",
                    Text = "View",
                    UseColumnTextForButtonValue = true,
                    Width = 70
                };
                dgvEmployees.Columns.Add(btn);
            }
        }

        private void mnuEmployees_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            using var db = DbContextFactory.Create();
            var auditService = new AuditService(db);
            auditService.Log(
                "LOGOUT_SUCCESS",
                "User logout",
                UserSession.EmployeeId,
                UserSession.UserId,
                "User Logged out"
            );

            UserSession.Clear();
            _db?.Dispose();
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
