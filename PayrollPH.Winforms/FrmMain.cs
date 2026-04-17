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
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            this.Hide();
            new FrmLogin().Show();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (UserSession.RoleName != "SuperAdmin")
            {
                mnuAdmin.Visible = false;
            }
            this.Text = $"PayrollPH - {UserSession.UserName} ({UserSession.RoleName})";
        }
    }
}
