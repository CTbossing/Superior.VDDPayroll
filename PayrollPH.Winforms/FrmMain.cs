using PayrollPH.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PayrollPH.Services.Audit;
using PayrollPH.Data;

namespace PayrollPH.Winforms
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (UserSession.RoleName != "SuperAdmin")
            {
                mnuAdmin.Visible = false;
            }
            this.Text = $"PayrollPH - {UserSession.UserName} ({UserSession.RoleName})";
        }

        private void mnuEmployees_Click(object sender, EventArgs e)
        {
            using var db = DbContextFactory.Create();
            var frm = new FrmEmployeeList(db);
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
            this.Close(); // FrmLogin's FormClosed handler will reshow itself
        }
    }
}