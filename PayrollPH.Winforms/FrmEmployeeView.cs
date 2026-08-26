using PayrollPH.Data;
using PayrollPH.Data.Entities;
using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmEmployeeView : Form
    {
        private readonly PayrollDbContext _db;
        private readonly int _employeeId;
        private Employee _employee;

        // Parameterless ctor kept for Designer compatibility
        public FrmEmployeeView()
        {
            InitializeComponent();
            this.Icon = AppIcon.Default;
        }

        public FrmEmployeeView(PayrollDbContext db, int employeeId) : this()
        {
            _db = db;
            _employeeId = employeeId;
            this.Load += FrmEmployeeView_Load;
        }

        private void FrmEmployeeView_Load(object sender, EventArgs e)
        {
            _employee = _db.Employees.Find(_employeeId);

            if (_employee == null)
            {
                MessageBox.Show("Employee not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            PopulateFields();
        }

        private void PopulateFields()
        {
            this.Text = $"Employee Details - {_employee.EmployeeNumber}";

            txtEmployeeNumber.Text = _employee.EmployeeNumber;
            txtFirstName.Text = _employee.FirstName;
            txtMiddleName.Text = _employee.MiddleName;
            txtSurname.Text = _employee.Surname;
            txtBirthDate.Text = _employee.BirthDate?.ToString("yyyy-MM-dd") ?? "";
            txtSSSNumber.Text = string.IsNullOrWhiteSpace(_employee.SSSNumber) ? "-" : _employee.SSSNumber;
            txtPhilHealthNumber.Text = string.IsNullOrWhiteSpace(_employee.PhilHealthNumber) ? "-" : _employee.PhilHealthNumber;
            txtPagIBIGNumber.Text = string.IsNullOrWhiteSpace(_employee.PagIBIGNumber) ? "-" : _employee.PagIBIGNumber;
            txtCompanyName.Text = _employee.CompanyName ?? "-";
            txtDepartment.Text = _employee.Department;
            txtPosition.Text = _employee.Position;
            txtBankAccount.Text = string.IsNullOrWhiteSpace(_employee.BankAccount) ? "-" : _employee.BankAccount;
            txtEmployeeType.Text = _employee.EmployeeType.ToString();
            txtTaxStatus.Text = _employee.TaxStatus;
            txtStatus.Text = _employee.Status.ToString();
            txtPayrollType.Text = _employee.PayrollType == PayrollPH.Common.Enums.PayrollType.SemiMonthly
                ? "Semi-Monthly" : "Monthly";
            txtBranch.Text = string.IsNullOrWhiteSpace(_employee.Branch) ? "-" : _employee.Branch;
            txtHireDate.Text = _employee.HireDate == default ? "" : _employee.HireDate.ToString("yyyy-MM-dd");
            txtSalary.Text = _employee.MonthlyBasicSalary.ToString("N2");
            txtRatePerDay.Text = _employee.RatePerDay.ToString("N2");
            txtVLCredit.Text = _employee.VLCredit.ToString("N2");
            txtSLCredit.Text = _employee.SLCredit.ToString("N2");
            txtAllowance.Text = _employee.Allowance.ToString("N2");
            txtLongevityPay.Text = _employee.LongevityPay.ToString("N2");
            chkHasSSS.Checked = _employee.HasSSS;
            chkHasPhilHealth.Checked = _employee.HasPhilHealth;
            chkHasPagIBIG.Checked = _employee.HasPagIBIG;
            txtPhilHealthDefault.Text = _employee.PhilHealthDefault.ToString("N2");
            txtPagIBIGDefault.Text = _employee.PagIBIGDefault.ToString("N2");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}