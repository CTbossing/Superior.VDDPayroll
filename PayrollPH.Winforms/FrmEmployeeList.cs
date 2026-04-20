using PayrollPH.Data;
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

        public FrmEmployeeList(PayrollDbContext db)
        {
            InitializeComponent();
            _db = db;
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
                    FullName = string.IsNullOrWhiteSpace(e.MiddleName) ? $"{e.FirstName} {e.Surname}" : $"{e.FirstName} {e.MiddleName} {e.Surname}",
                    e.Department,
                    e.Position,
                    e.EmploymentStatus,
                    e.IsActive,
                    LastUpdated = e.UpdatedAt ?? e.CreatedAt
                })
                .OrderBy(e => e.EmployeeNumber)
                .ToList();
            dgvEmployees.DataSource = employees;
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
