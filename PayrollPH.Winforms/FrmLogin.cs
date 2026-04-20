using PayrollPH.Services.Auth;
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
            lblMessage.Text = string.Empty;

            using var db = DbContextFactory.Create();
            var authService = new AuthService(db);

            var result = authService.Login(txtUserName.Text, txtPassword.Text);

            if (!result.IsSuccess)
            {
                lblMessage.Text = result.Message;
                return;
            }

            UserSession.Start(result.UserId, result.Username, result.RoleName, result.EmployeeID);

            this.Hide();
            new FrmMain().Show();
        }

    }
}
