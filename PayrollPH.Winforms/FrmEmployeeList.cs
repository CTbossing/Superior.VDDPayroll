using PayrollPH.Data;
using PayrollPH.Services.Employees;
using PayrollPH.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmEmployeeList : Form
    {
        private readonly PayrollDbContext _db;
        private readonly EmployeeService _employeeService;

        public FrmEmployeeList(PayrollDbContext db)
        {
            InitializeComponent();
            _db = db;
            _employeeService = new EmployeeService(db);
            this.Load += FrmEmployeeList_Load;
        }

        private void FrmEmployeeList_Load(object sender, EventArgs e)
        {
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
                    e.EmploymentStatus,
                    e.EmployeeType,
                    e.MonthlyBasicSalary,
                    e.IsActive,
                    LastUpdated = e.UpdatedAt ?? e.CreatedAt
                })
                .OrderBy(e => e.EmployeeNumber)
                .ToList();

            dgvEmployees.DataSource = employees;

            if (!dgvEmployees.Columns.Contains("colActions"))
            {
                var btn = new DataGridViewButtonColumn
                {
                    Name = "colActions",
                    HeaderText = "Actions",
                    Text = "View",
                    UseColumnTextForButtonValue = true
                };
                dgvEmployees.Columns.Add(btn);
            }
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvEmployees.Columns[e.ColumnIndex].Name == "colActions")
            {
                int employeeId = (int)dgvEmployees.Rows[e.RowIndex].Cells["EmployeeId"].Value;
                using var db = DbContextFactory.Create();
                var frm = new FrmEmployeeView(db, employeeId);
                frm.ShowDialog(this);
                LoadEmployees(); // refresh list in case data changed
            }
        }
    }
}