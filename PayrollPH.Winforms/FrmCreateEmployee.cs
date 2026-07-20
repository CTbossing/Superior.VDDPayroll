using PayrollPH.Common.Enums;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Employees;
using PayrollPH.WinForms;
using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmCreateEmployee : Form
    {
        private readonly PayrollDbContext _db;
        private readonly EmployeeService _employeeService;

        public FrmCreateEmployee() { InitializeComponent(); }

        public FrmCreateEmployee(PayrollDbContext db) : this()
        {
            _db = db;
            _employeeService = new EmployeeService(db);
            this.Load += FrmCreateEmployee_Load;
        }

        private void FrmCreateEmployee_Load(object sender, EventArgs e)
        {
            // Populate dropdowns
            cboEmployeeType.Items.Clear();
            cboEmployeeType.Items.Add("Regular");
            cboEmployeeType.Items.Add("Contractual");
            cboEmployeeType.SelectedIndex = 0;

            cboTaxStatus.Items.Clear();
            cboTaxStatus.Items.AddRange(new object[]
            { "S", "S1", "S2", "S3", "S4", "ME", "ME1", "ME2", "ME3", "ME4" });
            cboTaxStatus.SelectedIndex = 0;

            cboCompanyName.Items.Clear();
            cboCompanyName.Items.AddRange(EmployeeOptions.Companies);

            cboBranchCreate.Items.Clear();
            cboBranchCreate.Items.AddRange(EmployeeOptions.Branches);

            dtpBirthDate.Value = DateTime.Today.AddYears(-20);
            dtpBirthDate.MaxDate = DateTime.Today;

            cboPayrollType.Items.Clear();
            cboPayrollType.Items.Add("Semi-Monthly");
            cboPayrollType.Items.Add("Monthly");
            cboPayrollType.SelectedIndex = 0; // Semi-Monthly default

            dtpHireDate.Value = DateTime.Today;
            dtpHireDate.MaxDate = DateTime.Today;

            nudSalary.Maximum = 9_999_999;
            nudRatePerDay.Maximum = 999_999;
            nudAllowance.Maximum = 999_999;
            nudLongevityPay.Maximum = 999_999;
            nudVL.Maximum = 999;
            nudSL.Maximum = 999;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                var employee = new Employee
                {
                    EmployeeNumber = txtEmployeeNumber.Text.Trim().ToUpper(),
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = string.IsNullOrWhiteSpace(txtMiddleName.Text)
                                            ? null
                                            : txtMiddleName.Text.Trim(),
                    Surname = txtSurname.Text.Trim(),
                    BirthDate = dtpBirthDate.Value.Date,
                    CompanyName = cboCompanyName.SelectedItem?.ToString(),
                    Department = txtDepartment.Text.Trim(),
                    Position = txtPosition.Text.Trim(),
                    EmployeeType = cboEmployeeType.SelectedIndex == 0
                                            ? EmployeeType.Regular
                                            : EmployeeType.Contractual,
                    Status = PayrollPH.Common.Enums.EmployeeStatus.Active,
                    MonthlyBasicSalary = nudSalary.Value,
                    RatePerDay = nudRatePerDay.Value,
                    TaxStatus = cboTaxStatus.SelectedItem?.ToString(),
                    VLCredit = nudVL.Value,
                    SLCredit = nudSL.Value,
                    PayrollType = cboPayrollType.SelectedIndex == 0
                                    ? PayrollPH.Common.Enums.PayrollType.SemiMonthly
                                    : PayrollPH.Common.Enums.PayrollType.Monthly,
                    HireDate = dtpHireDate.Value.Date,
                    Allowance = nudAllowance.Value,
                    LongevityPay = nudLongevityPay.Value,
                    Branch = cboBranchCreate.SelectedItem?.ToString(),
                    BankAccount = txtBankAccount.Text.Trim(),
                    SSSNumber = txtSSSNumber.Text.Trim(),
                    PhilHealthNumber = txtPhilHealthNumber.Text.Trim(),
                    PagIBIGNumber = txtPagIBIGNumber.Text.Trim(),
                    HasSSS = chkHasSSS.Checked,
                    HasPhilHealth = chkHasPhilHealth.Checked,
                    HasPagIBIG = chkHasPagIBIG.Checked,
                    PhilHealthDefault = nudPhilHealthDefault.Value,
                    PagIBIGDefault = nudPagIBIGDefault.Value,
                };

                int newId = _employeeService.CreateEmployee(
                    employee,
                    UserSession.UserId,
                    UserSession.EmployeeId);

                MessageBox.Show(
                    $"Employee created successfully!\n\nEmployee No: {employee.EmployeeNumber}\nName: {employee.FirstName} {employee.Surname}\nID: {newId}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating employee:\n{ex.Message}", "Error",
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

            // Check duplicate employee number
            bool exists = _db.Employees.Any(emp =>
                emp.EmployeeNumber == txtEmployeeNumber.Text.Trim().ToUpper());
            if (exists)
            { ShowWarning($"Employee Number '{txtEmployeeNumber.Text.Trim().ToUpper()}' already exists."); txtEmployeeNumber.Focus(); return false; }

            return true;
        }

        private static void ShowWarning(string msg) =>
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}