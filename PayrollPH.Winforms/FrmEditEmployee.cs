using PayrollPH.Common.Enums;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Employees;
using PayrollPH.WinForms;
using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmEditEmployee : Form
    {
        private readonly PayrollDbContext _db;
        private readonly int _employeeId;
        private readonly EmployeeService _employeeService;
        private Employee _employee;

        public FrmEditEmployee() { InitializeComponent(); }

        public FrmEditEmployee(PayrollDbContext db, int employeeId) : this()
        {
            _db = db;
            _employeeId = employeeId;
            _employeeService = new EmployeeService(db);
            this.Load += FrmEditEmployee_Load;
        }

        private void FrmEditEmployee_Load(object sender, EventArgs e)
        {
            _employee = _db.Employees.Find(_employeeId);

            if (_employee == null)
            {
                MessageBox.Show("Employee not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Populate dropdowns
            cboEmployeeType.Items.Clear();
            cboEmployeeType.Items.Add("Regular");
            cboEmployeeType.Items.Add("Contractual");

            cboTaxStatus.Items.Clear();
            cboTaxStatus.Items.AddRange(new object[]
            { "S", "S1", "S2", "S3", "S4", "ME", "ME1", "ME2", "ME3", "ME4" });

            cboCompanyName.Items.Clear();
            cboCompanyName.Items.AddRange(EmployeeOptions.Companies);

            cboBranch.Items.Clear();
            cboBranch.Items.AddRange(EmployeeOptions.Branches);

            cboStatus.Items.Clear();
            cboStatus.Items.Add("Active");
            cboStatus.Items.Add("Inactive");
            cboStatus.Items.Add("Retired");
            cboStatus.Items.Add("Deleted");

            cboPayrollType.Items.Clear();
            cboPayrollType.Items.Add("Semi-Monthly");
            cboPayrollType.Items.Add("Monthly");

            nudSalary.Maximum = 9_999_999;
            nudRatePerDay.Maximum = 999_999;
            nudAllowance.Maximum = 999_999;
            nudLongevityPay.Maximum = 999_999;
            nudVL.Maximum = 999;
            nudSL.Maximum = 999;

            PopulateFields();
        }

        private void PopulateFields()
        {
            this.Text = $"Edit Employee — {_employee.EmployeeNumber}";

            txtEmployeeNumber.Text = _employee.EmployeeNumber;
            txtFirstName.Text = _employee.FirstName;
            txtMiddleName.Text = _employee.MiddleName ?? string.Empty;
            txtSurname.Text = _employee.Surname;

            if (_employee.BirthDate.HasValue)
                dtpBirthDate.Value = _employee.BirthDate.Value;

            SelectComboValue(cboCompanyName, _employee.CompanyName);
            txtDepartment.Text = _employee.Department;
            txtPosition.Text = _employee.Position;

            cboEmployeeType.SelectedIndex =
                _employee.EmployeeType == EmployeeType.Regular ? 0 : 1;

            cboTaxStatus.SelectedItem = _employee.TaxStatus;
            if (cboTaxStatus.SelectedIndex < 0)
                cboTaxStatus.SelectedIndex = 0;

            nudSalary.Value = _employee.MonthlyBasicSalary;
            nudRatePerDay.Value = _employee.RatePerDay;
            nudVL.Value = _employee.VLCredit;
            nudSL.Value = _employee.SLCredit;
            cboStatus.SelectedItem = _employee.Status.ToString();
            if (cboStatus.SelectedIndex < 0) cboStatus.SelectedIndex = 0;

            cboPayrollType.SelectedIndex = _employee.PayrollType ==
                PayrollPH.Common.Enums.PayrollType.SemiMonthly ? 0 : 1;

            dtpHireDate.Value = _employee.HireDate == default
                ? DateTime.Today : _employee.HireDate;

            nudAllowance.Value = _employee.Allowance;
            nudLongevityPay.Value = _employee.LongevityPay;

            // Branch — HR/SuperAdmin only
            bool canManage = PayrollPH.Common.Roles.CanManageEmployees(UserSession.RoleName);
            cboBranch.Enabled = canManage;
            SelectComboValue(cboBranch, _employee.Branch);
            txtBankAccount.Enabled = canManage;
            txtBankAccount.Text = _employee.BankAccount ?? string.Empty;

            txtSSSNumber.Text = _employee.SSSNumber ?? string.Empty;
            txtPhilHealthNumber.Text = _employee.PhilHealthNumber ?? string.Empty;
            txtPagIBIGNumber.Text = _employee.PagIBIGNumber ?? string.Empty;

            chkHasSSS.Checked = _employee.HasSSS;
            chkHasPhilHealth.Checked = _employee.HasPhilHealth;
            chkHasPagIBIG.Checked = _employee.HasPagIBIG;
            nudPhilHealthDefault.Value = Math.Min(_employee.PhilHealthDefault, nudPhilHealthDefault.Maximum);
            nudPagIBIGDefault.Value = Math.Min(_employee.PagIBIGDefault, nudPagIBIGDefault.Maximum);

            txtRemarks.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                _employee.EmployeeNumber = txtEmployeeNumber.Text.Trim().ToUpper();
                _employee.FirstName = txtFirstName.Text.Trim();
                _employee.MiddleName = string.IsNullOrWhiteSpace(txtMiddleName.Text)
                                                ? null
                                                : txtMiddleName.Text.Trim();
                _employee.Surname = txtSurname.Text.Trim();
                _employee.BirthDate = dtpBirthDate.Value.Date;
                _employee.CompanyName = cboCompanyName.SelectedItem?.ToString();
                _employee.Department = txtDepartment.Text.Trim();
                _employee.Position = txtPosition.Text.Trim();
                _employee.EmployeeType = cboEmployeeType.SelectedIndex == 0
                                                ? EmployeeType.Regular
                                                : EmployeeType.Contractual;
                _employee.TaxStatus = cboTaxStatus.SelectedItem?.ToString();
                _employee.MonthlyBasicSalary = nudSalary.Value;
                _employee.RatePerDay = nudRatePerDay.Value;
                _employee.Allowance = nudAllowance.Value;
                _employee.LongevityPay = nudLongevityPay.Value;
                _employee.VLCredit = nudVL.Value;
                _employee.SLCredit = nudSL.Value;
                _employee.HireDate = dtpHireDate.Value.Date;
                if (cboBranch.Enabled) _employee.Branch = cboBranch.SelectedItem?.ToString();
                if (txtBankAccount.Enabled) _employee.BankAccount = txtBankAccount.Text.Trim();
                _employee.SSSNumber = txtSSSNumber.Text.Trim();
                _employee.PhilHealthNumber = txtPhilHealthNumber.Text.Trim();
                _employee.PagIBIGNumber = txtPagIBIGNumber.Text.Trim();
                _employee.HasSSS = chkHasSSS.Checked;
                _employee.HasPhilHealth = chkHasPhilHealth.Checked;
                _employee.HasPagIBIG = chkHasPagIBIG.Checked;
                _employee.PhilHealthDefault = nudPhilHealthDefault.Value;
                _employee.PagIBIGDefault = nudPagIBIGDefault.Value;
                _employee.PayrollType = cboPayrollType.SelectedIndex == 0
                    ? PayrollPH.Common.Enums.PayrollType.SemiMonthly
                    : PayrollPH.Common.Enums.PayrollType.Monthly;
                _employee.Status = Enum.Parse<PayrollPH.Common.Enums.EmployeeStatus>(cboStatus.SelectedItem.ToString());
                _employee.UpdatedAt = DateTime.Now;

                _employeeService.UpdateEmployee(
                    _employee,
                    UserSession.UserId,
                    UserSession.EmployeeId,
                    txtRemarks.Text.Trim());

                MessageBox.Show(
                    $"Employee updated successfully!\n\n{_employee.FullName}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating employee:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeNumber.Text))
            { ShowWarning("Employee Number is required."); txtEmployeeNumber.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            { ShowWarning("First Name is required."); txtFirstName.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            { ShowWarning("Surname is required."); txtSurname.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtDepartment.Text))
            { ShowWarning("Department is required."); txtDepartment.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            { ShowWarning("Position is required."); txtPosition.Focus(); return false; }

            if (nudSalary.Value <= 0)
            { ShowWarning("Monthly Basic Salary must be greater than zero."); nudSalary.Focus(); return false; }

            if (nudRatePerDay.Value <= 0)
            { ShowWarning("Rate Per Day must be greater than zero."); nudRatePerDay.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtRemarks.Text))
            { ShowWarning("Remarks is required. Please explain why you are editing this record."); txtRemarks.Focus(); return false; }

            // Check duplicate employee number — exclude current employee
            bool exists = _db.Employees.Any(emp =>
                emp.EmployeeNumber == txtEmployeeNumber.Text.Trim().ToUpper() &&
                emp.EmployeeId != _employeeId);
            if (exists)
            { ShowWarning($"Employee Number '{txtEmployeeNumber.Text.Trim().ToUpper()}' is already used by another employee."); txtEmployeeNumber.Focus(); return false; }

            return true;
        }

        private static void ShowWarning(string msg) =>
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        /// <summary>
        /// Selects the given value in a DropDownList combo; a legacy value not in
        /// the fixed list is appended so the record still displays correctly.
        /// </summary>
        private static void SelectComboValue(ComboBox combo, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                combo.SelectedIndex = -1;
                return;
            }

            combo.SelectedItem = value;
            if (combo.SelectedIndex < 0)
            {
                combo.Items.Add(value);
                combo.SelectedItem = value;
            }
        }
    }
}