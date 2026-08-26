using Microsoft.EntityFrameworkCore;
using PayrollPH.Common;
using PayrollPH.Data;
using PayrollPH.Services.Audit;
using PayrollPH.WinForms;
using System;
using System.ComponentModel;
using System.Data;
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
            this.Icon = AppIcon.Default;
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            _db = DbContextFactory.Create();

            ApplyRoleVisibility();

            this.Text = $"Payroll - {UserSession.UserName} ({UserSession.RoleName})";

            LoadEmployees();
        }

        // ── Role-based UI setup ────────────────────────────────────────────
        private void ApplyRoleVisibility()
        {
            string role = UserSession.RoleName;

            // Menu visibility
            mnuAdmin.Visible = Roles.CanAccessAdminMenu(role);
            mnuHR.Visible = Roles.CanManageEmployees(role);
            mnuPayroll.Visible = Roles.CanProcessPayroll(role);
        }

        // ── Column helper ──────────────────────────────────────────────────
        private void AddButtonColumns()
        {
            string role = UserSession.RoleName;

            // Edit button — SuperAdmin, HR
            if (!dgvEmployees.Columns.Contains("colEdit"))
            {
                var col = new DataGridViewButtonColumn
                {
                    Name = "colEdit",
                    HeaderText = "Edit",
                    Text = "Edit",
                    UseColumnTextForButtonValue = true,
                    Width = 70,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Visible = Roles.CanManageEmployees(role)
                };
                dgvEmployees.Columns.Add(col);
            }
            else
            {
                dgvEmployees.Columns["colEdit"].Visible = Roles.CanManageEmployees(role);
            }

            // View button — SuperAdmin, Admin, HR, Payroll
            if (!dgvEmployees.Columns.Contains("colActions"))
            {
                var col = new DataGridViewButtonColumn
                {
                    Name = "colActions",
                    HeaderText = "View",
                    Text = "View",
                    UseColumnTextForButtonValue = true,
                    Width = 70,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Visible = Roles.CanViewEmployee(role)
                };
                dgvEmployees.Columns.Add(col);
            }
            else
            {
                dgvEmployees.Columns["colActions"].Visible = Roles.CanViewEmployee(role);
            }

            // Payroll button — SuperAdmin, Payroll
            if (!dgvEmployees.Columns.Contains("colPayroll"))
            {
                var col = new DataGridViewButtonColumn
                {
                    Name = "colPayroll",
                    HeaderText = "Payroll",
                    Text = "Payroll",
                    UseColumnTextForButtonValue = true,
                    Width = 80,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Visible = Roles.CanProcessPayroll(role)
                };
                dgvEmployees.Columns.Add(col);
            }
            else
            {
                dgvEmployees.Columns["colPayroll"].Visible = Roles.CanProcessPayroll(role);
            }
        }

        // ── Load / Filter ──────────────────────────────────────────────────
        // Bound as a DataTable/DataView so the grid supports header-click
        // sorting on every column and in-memory keyword filtering.
        private void LoadEmployees()
        {
            var employees = _db.Employees
                .Where(e => e.Status != PayrollPH.Common.Enums.EmployeeStatus.Deleted)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.EmployeeNumber,
                    e.FirstName,
                    e.MiddleName,
                    e.Surname,
                    e.Branch,
                    e.Position,
                    e.EmployeeType,
                    e.Status,
                    e.UpdatedAt,
                    e.CreatedAt
                })
                .AsEnumerable()
                .Select(e => new
                {
                    e.EmployeeId,
                    e.EmployeeNumber,
                    // Surname-first display: "Dela Cruz, Juan Santos"
                    FullName = string.IsNullOrWhiteSpace(e.MiddleName)
                        ? $"{e.Surname}, {e.FirstName}"
                        : $"{e.Surname}, {e.FirstName} {e.MiddleName}",
                    Branch = e.Branch ?? string.Empty,
                    e.Position,
                    EmployeeType = e.EmployeeType.ToString(),
                    Status = e.Status.ToString(),
                    LastUpdated = e.UpdatedAt ?? e.CreatedAt
                })
                .ToList();

            var table = new DataTable();
            table.Columns.Add("EmployeeId", typeof(int));
            table.Columns.Add("EmployeeNumber", typeof(string));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("Branch", typeof(string));
            table.Columns.Add("Position", typeof(string));
            table.Columns.Add("EmployeeType", typeof(string));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("LastUpdated", typeof(DateTime));

            foreach (var e in employees)
                table.Rows.Add(e.EmployeeId, e.EmployeeNumber, e.FullName,
                    e.Branch, e.Position, e.EmployeeType, e.Status,
                    e.LastUpdated);

            dgvEmployees.DataSource = table.DefaultView;

            if (dgvEmployees.Columns.Contains("EmployeeId"))
                dgvEmployees.Columns["EmployeeId"].Visible = false;

            AddButtonColumns();

            // Default sort: full name (surname first), ascending
            if (dgvEmployees.Columns.Contains("FullName"))
                dgvEmployees.Sort(dgvEmployees.Columns["FullName"], ListSortDirection.Ascending);

            // Keep any active search applied after a reload
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                FilterGrid(txtSearch.Text);
        }

        private void FilterGrid(string keyword)
        {
            if (dgvEmployees.DataSource is not DataView view) return;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                view.RowFilter = string.Empty;
                return;
            }

            string kw = EscapeRowFilter(keyword.Trim());
            view.RowFilter =
                $"EmployeeNumber LIKE '%{kw}%' OR FullName LIKE '%{kw}%' OR " +
                $"Branch LIKE '%{kw}%' OR Position LIKE '%{kw}%'";
        }

        // Escape characters that are special in DataView.RowFilter LIKE patterns
        private static string EscapeRowFilter(string s) =>
            s.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");

        // ── Grid click handler ─────────────────────────────────────────────
        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvEmployees.Columns[e.ColumnIndex].Name;
            int employeeId = (int)dgvEmployees.Rows[e.RowIndex].Cells["EmployeeId"].Value;

            if (colName == "colEdit")
            {
                if (!Roles.CanManageEmployees(UserSession.RoleName))
                {
                    MessageBox.Show("You do not have permission to edit employee details.",
                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var db = DbContextFactory.Create();
                var frm = new FrmEditEmployee(db, employeeId);
                frm.ShowDialog(this);
                LoadEmployees();
            }
            else if (colName == "colActions")
            {
                if (!Roles.CanViewEmployee(UserSession.RoleName))
                {
                    MessageBox.Show("You do not have permission to view employee details.",
                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var db = DbContextFactory.Create();
                var frm = new FrmEmployeeView(db, employeeId);
                frm.ShowDialog(this);
                LoadEmployees();
            }
            else if (colName == "colPayroll")
            {
                if (!Roles.CanProcessPayroll(UserSession.RoleName))
                {
                    MessageBox.Show("You do not have permission to access payroll computation.",
                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var db = DbContextFactory.Create();
                var frm = new FrmPayrollComputation(db, employeeId);
                frm.ShowDialog(this);
            }
        }

        // ── Button / Menu handlers ─────────────────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e) => FilterGrid(txtSearch.Text);
        private void btnSearch_Click(object sender, EventArgs e) => FilterGrid(txtSearch.Text);
        private void btnRefresh_Click(object sender, EventArgs e) => LoadEmployees();
        private void mnuCutoffSettings_Click(object sender, EventArgs e)
        {
            if (!Roles.CanManageEmployees(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to manage cutoff settings.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = DbContextFactory.Create();
            var frm = new FrmCutoffSettings(db);
            frm.ShowDialog(this);
        }

        private void mnuContributionRates_Click(object sender, EventArgs e)
        {
            if (!Roles.CanManageEmployees(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to manage contribution rates.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = DbContextFactory.Create();
            var frm = new FrmContributionRates(db);
            frm.ShowDialog(this);
        }

        private void mnuCreateUserAccount_Click(object sender, EventArgs e)
        {
            if (!Roles.CanAccessAdminMenu(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to create user accounts.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = DbContextFactory.Create();
            var frm = new FrmCreateUserAccount(db);
            frm.ShowDialog(this);
        }

        private void mnuCreateAccount_Click(object sender, EventArgs e)
        {
            if (!Roles.CanManageEmployees(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to create employee accounts.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = DbContextFactory.Create();
            var frm = new FrmCreateEmployee(db);
            frm.ShowDialog(this);
            LoadEmployees();
        }


        private void mnuPayrollSummary_Click(object sender, EventArgs e)
        {
            if (!Roles.CanProcessPayroll(UserSession.RoleName) &&
                !Roles.CanAccessAdminMenu(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to export payroll summary.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var periodFrm = new FrmSelectPeriod(_db);
            if (periodFrm.ShowDialog(this) != DialogResult.OK) return;

            int year = periodFrm.SelectedYear;
            int month = periodFrm.SelectedMonth;
            int period = periodFrm.SelectedPeriod;
            string branch = periodFrm.SelectedBranch;
            string department = periodFrm.SelectedDepartment;
            bool groupByBranch = periodFrm.GroupByBranch;

            var records = _db.PayrollResults
                .Include(p => p.Employee)
                .Where(p => p.Year == year && p.Month == month)
                .Where(p => period == 0 || p.Period == period)
                .Select(p => new { p.Employee, Payroll = p })
                .AsEnumerable()
                .Where(x => x.Employee != null)
                .Where(x => branch == null || x.Employee.Branch == branch)
                .Where(x => department == null || x.Employee.Department == department)
                .Select(x => (x.Employee, x.Payroll))
                .OrderBy(x => x.Employee.Branch)
                .ThenBy(x => x.Employee.EmployeeNumber)
                .ThenBy(x => x.Payroll.Period)
                .ToList();

            if (records.Count == 0)
            {
                string fmsg = $"{new DateTime(year, month, 1):MMMM yyyy}";
                if (period > 0) fmsg += $" Period {period}";
                if (branch != null) fmsg += $" - {branch}";
                if (department != null) fmsg += $" ({department})";
                MessageBox.Show(
                    $"No payroll records found for {fmsg}.\n\n"
                    + "Please ensure payroll has been computed and saved.",
                    "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string periodTag = period == 0 ? "AllPeriods" : $"P{period}";
            string branchTag = branch == null ? "" : $"_{branch.Replace(" ", "")}";
            string defaultName = groupByBranch
                ? $"PayrollSummary_ByBranch_{year}{month:D2}_{periodTag}.pdf"
                : $"PayrollSummary_{year}{month:D2}_{periodTag}{branchTag}.pdf";
            using var saveDlg = new SaveFileDialog
            {
                Title = "Save Payroll Summary",
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = defaultName,
                DefaultExt = "pdf"
            };
            if (saveDlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                string pdfPath = groupByBranch
                    ? PayrollPH.Services.Export.PayrollSummaryByBranchExporter
                        .Export(records, year, month, saveDlg.FileName)
                    : PayrollPH.Services.Export.PayrollSummaryExporter
                        .Export(records, year, month, saveDlg.FileName);
                Cursor = Cursors.Default;

                var open = MessageBox.Show(
                    $"Payroll summary exported!\n\n"
                    + $"{records.Count} employee(s) for {new DateTime(year, month, 1):MMMM yyyy}\n\n"
                    + $"{pdfPath}\n\nOpen it now?",
                    "Exported", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (open == DialogResult.Yes)
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(pdfPath)
                        { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                if (PayrollPH.WinForms.AppSettings.EnableExportLogging)
                {
                    string logPath = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        "PayrollExportError.txt");
                    System.IO.File.WriteAllText(logPath,
                        $"Time: {DateTime.Now}\n"
                        + $"Message: {ex.Message}\n"
                        + $"Type: {ex.GetType().FullName}\n"
                        + $"Stack:\n{ex.StackTrace}\n"
                        + $"Inner: {ex.InnerException?.Message}\n"
                        + $"Inner Stack: {ex.InnerException?.StackTrace}");
                }
                MessageBox.Show($"Export error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuExportAllPayslips_Click(object sender, EventArgs e)
        {
            if (!Roles.CanProcessPayroll(UserSession.RoleName) &&
                !Roles.CanAccessAdminMenu(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to export payslips.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var periodFrm = new FrmSelectPeriod(_db);
            if (periodFrm.ShowDialog(this) != DialogResult.OK) return;

            int year = periodFrm.SelectedYear;
            int month = periodFrm.SelectedMonth;
            int period = periodFrm.SelectedPeriod;
            string branch = periodFrm.SelectedBranch;
            string department = periodFrm.SelectedDepartment;

            var records = _db.PayrollResults
                .Include(p => p.Employee)
                .Where(p => p.Year == year && p.Month == month)
                .Where(p => period == 0 || p.Period == period)
                .Select(p => new { p.Employee, Payroll = p })
                .AsEnumerable()
                .Where(x => x.Employee != null)
                .Where(x => branch == null || x.Employee.Branch == branch)
                .Where(x => department == null || x.Employee.Department == department)
                .Select(x => (x.Employee, x.Payroll))
                .OrderBy(x => x.Employee.EmployeeNumber)
                .ThenBy(x => x.Payroll.Period)
                .ToList();

            if (records.Count == 0)
            {
                string fmsg = $"{new DateTime(year, month, 1):MMMM yyyy}";
                if (period > 0) fmsg += $" Period {period}";
                if (branch != null) fmsg += $" - {branch}";
                if (department != null) fmsg += $" ({department})";
                MessageBox.Show(
                    $"No payroll records found for {fmsg}.\n\n"
                    + "Please ensure payroll has been computed and saved for this period.",
                    "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string periodTag = period == 0 ? "AllPeriods" : $"P{period}";
            string branchTag = branch == null ? "" : $"_{branch.Replace(" ", "")}";
            string defaultFileName = $"AllPayslips_{year}{month:D2}_{periodTag}{branchTag}.pdf";
            using var saveDlg = new SaveFileDialog
            {
                Title = "Save All Payslips PDF",
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = defaultFileName,
                DefaultExt = "pdf"
            };
            if (saveDlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                string pdfPath = PayrollPH.Services.Export.AllPayslipsPdfExporter
                    .Export(records, year, month, saveDlg.FileName);
                Cursor = Cursors.Default;

                var open = MessageBox.Show(
                    $"PDF exported successfully!\n\n"
                    + $"{records.Count} payslip(s) for {new DateTime(year, month, 1):MMMM yyyy}\n\n"
                    + $"{pdfPath}\n\nOpen it now?",
                    "Exported", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (open == DialogResult.Yes)
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(pdfPath)
                        { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                if (PayrollPH.WinForms.AppSettings.EnableExportLogging)
                {
                    string logPath2 = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        "PayrollExportError.txt");
                    System.IO.File.WriteAllText(logPath2,
                        $"Time: {DateTime.Now}\n"
                        + $"Message: {ex.Message}\n"
                        + $"Type: {ex.GetType().FullName}\n"
                        + $"Stack:\n{ex.StackTrace}\n"
                        + $"Inner: {ex.InnerException?.Message}\n"
                        + $"Inner Stack: {ex.InnerException?.StackTrace}");
                }
                MessageBox.Show($"Export error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuExportBdoBank_Click(object sender, EventArgs e)
        {
            if (!Roles.CanProcessPayroll(UserSession.RoleName) &&
                !Roles.CanAccessAdminMenu(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to export bank files.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var periodFrm = new FrmSelectPeriod(_db);
            if (periodFrm.ShowDialog(this) != DialogResult.OK) return;

            int year = periodFrm.SelectedYear;
            int month = periodFrm.SelectedMonth;
            int period = periodFrm.SelectedPeriod;
            string branch = periodFrm.SelectedBranch;
            string department = periodFrm.SelectedDepartment;

            var records = _db.PayrollResults
                .Include(p => p.Employee)
                .Where(p => p.Year == year && p.Month == month)
                .Where(p => period == 0 || p.Period == period)
                .Select(p => new { p.Employee, Payroll = p })
                .AsEnumerable()
                .Where(x => x.Employee != null)
                .Where(x => branch == null || x.Employee.Branch == branch)
                .Where(x => department == null || x.Employee.Department == department)
                .Select(x => (x.Employee, x.Payroll))
                .OrderBy(x => x.Employee.EmployeeNumber)
                .ThenBy(x => x.Payroll.Period)
                .ToList();

            if (records.Count == 0)
            {
                MessageBox.Show("No payroll records found for the selected period/branch/department.",
                    "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int missingBank = records.Count(r => string.IsNullOrWhiteSpace(r.Employee.BankAccount));
            if (missingBank > 0)
            {
                var proceed = MessageBox.Show(
                    $"{missingBank} employee(s) have no bank account number.\n\n"
                    + "Their ACCOUNT # column will be blank. Continue?",
                    "Missing Bank Accounts", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (proceed != DialogResult.Yes) return;
            }

            string periodTag = period == 0 ? "AllPeriods" : $"P{period}";
            string branchTag = branch == null ? "" : $"_{branch.Replace(" ", "")}";
            string defaultFileName = $"BDO_Upload_{year}{month:D2}_{periodTag}{branchTag}.xlsx";
            using var saveDlg = new SaveFileDialog
            {
                Title = "Save BDO Bank Upload File",
                Filter = "Excel File (*.xlsx)|*.xlsx",
                FileName = defaultFileName,
                DefaultExt = "xlsx"
            };
            if (saveDlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                string xlsxPath = PayrollPH.Services.Export.BdoBankExporter.Export(records, saveDlg.FileName);
                Cursor = Cursors.Default;
                var open = MessageBox.Show(
                    $"BDO bank file exported successfully!\n\n{records.Count} employee(s)\n\n{xlsxPath}\n\nOpen it now?",
                    "Exported", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (open == DialogResult.Yes)
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(xlsxPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Export error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuResetUserPassword_Click(object sender, EventArgs e)
        {
            if (!Roles.CanAccessAdminMenu(UserSession.RoleName))
            {
                MessageBox.Show("You do not have permission to reset passwords.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var frm = new FrmResetUserPassword();
            frm.ShowDialog(this);
        }

        private void mnuChangePassword_Click(object sender, EventArgs e)
        {
            var frm = new FrmChangePassword(UserSession.UserId);
            frm.ShowDialog(this);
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