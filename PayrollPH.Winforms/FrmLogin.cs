using Microsoft.EntityFrameworkCore;
using PayrollPH.Services.Audit;
using PayrollPH.Services.Auth;
using PayrollPH.Services.Security;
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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
            string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            using var db = DbContextFactory.Create();

            var user = db.Users
            .Include(u => u.Role)
            .SingleOrDefault(u => u.UserName == txtUserName.Text);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            if (!user.IsActive)
            {
                MessageBox.Show("Account is inactive.");
                return;
            }

            //  PASSWORD CHECK
            if (!PasswordHasher.Verify(txtPassword.Text, user.PasswordHash))
            {
                //MessageBox.Show(PasswordHasher.Hash("Montech22"));

                MessageBox.Show("Invalid username or password.");
                return;
            }
            UserSession.Start(user.UserId, user.UserName, user.Role.RoleName, user.EmployeeId, user.RoleId);

            //  AUDIT LOGIN
            var audit = new AuditService(db);
            audit.Log(

                "LOGIN_SUCCESS",
                "User login",
                user.EmployeeId,
                user.UserId,
                "User Logged in"
            
            );

            // OPEN MAIN FORM
            this.Hide();
            new FrmMain().Show();

        }

    }
}
