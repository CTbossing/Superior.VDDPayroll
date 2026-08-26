using System;
using System.Linq;
using System.Windows.Forms;
using PayrollPH.Data;

namespace PayrollPH.Winforms
{
    public partial class FrmSelectPeriod : Form
    {
        public int SelectedYear { get; private set; }
        public int SelectedMonth { get; private set; }
        public int SelectedPeriod { get; private set; } // 0 = All, 1 = P1, 2 = P2
        public string SelectedBranch { get; private set; }   // null = All Branches
        public string SelectedDepartment { get; private set; } // null = All Departments
        public bool GroupByBranch { get; private set; }       // true = export each branch as a section

        private readonly PayrollDbContext _db;

        public FrmSelectPeriod(PayrollDbContext db)
        {
            _db = db;
            InitializeComponent();
            this.Icon = AppIcon.Default;
        }

        private void FrmSelectPeriod_Load(object sender, EventArgs e)
        {
            cboYear.Items.Clear();
            for (int y = DateTime.Now.Year - 2; y <= DateTime.Now.Year + 1; y++)
                cboYear.Items.Add(y);
            cboYear.SelectedItem = DateTime.Now.Year;

            cboMonth.Items.Clear();
            foreach (var m in new[] {
                "January","February","March","April","May","June",
                "July","August","September","October","November","December" })
                cboMonth.Items.Add(m);
            cboMonth.SelectedIndex = DateTime.Now.Month - 1;

            cboPeriod.Items.Clear();
            cboPeriod.Items.Add("All Periods");
            cboPeriod.Items.Add("Period 1");
            cboPeriod.Items.Add("Period 2");
            cboPeriod.SelectedIndex = 0;

            cboBranch.Items.Clear();
            cboBranch.Items.Add("All Branches");
            if (_db != null)
            {
                var branches = _db.Employees
                    .Where(emp => emp.Status != PayrollPH.Common.Enums.EmployeeStatus.Deleted
                               && !string.IsNullOrEmpty(emp.Branch))
                    .Select(emp => emp.Branch)
                    .Distinct()
                    .OrderBy(b => b)
                    .ToList();
                foreach (var b in branches)
                    cboBranch.Items.Add(b);
            }
            cboBranch.Items.Add("All (each branch)");
            cboBranch.SelectedIndex = 0;

            cboDepartment.Items.Clear();
            cboDepartment.Items.Add("All Departments");
            if (_db != null)
            {
                var departments = _db.Employees
                    .Where(emp => emp.Status != PayrollPH.Common.Enums.EmployeeStatus.Deleted
                               && !string.IsNullOrEmpty(emp.Department))
                    .Select(emp => emp.Department)
                    .Distinct()
                    .OrderBy(d => d)
                    .ToList();
                foreach (var d in departments)
                    cboDepartment.Items.Add(d);
            }
            cboDepartment.SelectedIndex = 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cboYear.SelectedItem == null || cboMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a year and month.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedYear = (int)cboYear.SelectedItem;
            SelectedMonth = cboMonth.SelectedIndex + 1;
            SelectedPeriod = cboPeriod.SelectedIndex;
            string branchSelection = cboBranch.SelectedItem?.ToString();
            GroupByBranch = branchSelection == "All (each branch)";
            SelectedBranch = (cboBranch.SelectedIndex <= 0 || GroupByBranch) ? null : branchSelection;
            SelectedDepartment = cboDepartment.SelectedIndex <= 0 ? null : cboDepartment.SelectedItem?.ToString();

            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
            => this.DialogResult = DialogResult.Cancel;
    }
}