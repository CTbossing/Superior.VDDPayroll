namespace PayrollPH.Winforms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvEmployees = new DataGridView();
            menuStrip1 = new MenuStrip();
            mnuAdmin = new ToolStripMenuItem();
            mnuCreateUserAccount = new ToolStripMenuItem();
            mnuResetUserPassword = new ToolStripMenuItem();
            mnuPayroll = new ToolStripMenuItem();
            mnuExportAllPayslips = new ToolStripMenuItem();
            mnuPayrollSummary = new ToolStripMenuItem();
            mnuExportBdoBank = new ToolStripMenuItem();
            mnuHR = new ToolStripMenuItem();
            mnuCreateAccount = new ToolStripMenuItem();
            mnuContributionRates = new ToolStripMenuItem();
            mnuCutoffSettings = new ToolStripMenuItem();
            mnuMyAccount = new ToolStripMenuItem();
            mnuChangePassword = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            pnlTop = new Panel();
            lblTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            menuStrip1.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.AllowUserToResizeRows = false;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.BackgroundColor = Color.White;
            dgvEmployees.BorderStyle = BorderStyle.None;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Dock = DockStyle.Fill;
            dgvEmployees.Font = new Font("Segoe UI", 9F);
            dgvEmployees.GridColor = Color.FromArgb(224, 224, 224);
            dgvEmployees.Location = new Point(0, 74);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.ShowCellToolTips = false;
            dgvEmployees.ShowEditingIcon = false;
            dgvEmployees.Size = new Size(1100, 576);
            dgvEmployees.TabIndex = 1;
            dgvEmployees.CellContentClick += dgvEmployees_CellContentClick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuAdmin, mnuPayroll, mnuHR, mnuMyAccount, mnuLogout });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1100, 24);
            menuStrip1.TabIndex = 0;
            // 
            // mnuAdmin
            // 
            mnuAdmin.DropDownItems.AddRange(new ToolStripItem[] { mnuCreateUserAccount, mnuResetUserPassword });
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Size = new Size(55, 20);
            mnuAdmin.Text = "Admin";
            // 
            // mnuCreateUserAccount
            // 
            mnuCreateUserAccount.Name = "mnuCreateUserAccount";
            mnuCreateUserAccount.Size = new Size(185, 22);
            mnuCreateUserAccount.Text = "Create User Account";
            mnuCreateUserAccount.Click += mnuCreateUserAccount_Click;
            // 
            // mnuResetUserPassword
            // 
            mnuResetUserPassword.Name = "mnuResetUserPassword";
            mnuResetUserPassword.Size = new Size(185, 22);
            mnuResetUserPassword.Text = "Reset User Password";
            mnuResetUserPassword.Click += mnuResetUserPassword_Click;
            // 
            // mnuPayroll
            // 
            mnuPayroll.DropDownItems.AddRange(new ToolStripItem[] { mnuExportAllPayslips, mnuPayrollSummary, mnuExportBdoBank });
            mnuPayroll.Name = "mnuPayroll";
            mnuPayroll.Size = new Size(55, 20);
            mnuPayroll.Text = "Payroll";
            // 
            // mnuExportAllPayslips
            // 
            mnuExportAllPayslips.Name = "mnuExportAllPayslips";
            mnuExportAllPayslips.Size = new Size(185, 22);
            mnuExportAllPayslips.Text = "Export All Payslips (PDF)";
            mnuExportAllPayslips.Click += mnuExportAllPayslips_Click;
            // 
            // mnuPayrollSummary
            // 
            mnuPayrollSummary.Name = "mnuPayrollSummary";
            mnuPayrollSummary.Size = new Size(185, 22);
            mnuPayrollSummary.Text = "Export Payroll Summary (PDF)";
            mnuPayrollSummary.Click += mnuPayrollSummary_Click;
            // 
            // mnuExportBdoBank
            // 
            mnuExportBdoBank.Name = "mnuExportBdoBank";
            mnuExportBdoBank.Size = new Size(185, 22);
            mnuExportBdoBank.Text = "Export BDO Bank File (Excel)";
            mnuExportBdoBank.Click += mnuExportBdoBank_Click;
            // 
            // mnuHR
            // 
            mnuHR.DropDownItems.AddRange(new ToolStripItem[] { mnuCreateAccount, mnuContributionRates, mnuCutoffSettings });
            mnuHR.Name = "mnuHR";
            mnuHR.Size = new Size(35, 20);
            mnuHR.Text = "HR";
            // 
            // mnuCreateAccount
            // 
            mnuCreateAccount.Name = "mnuCreateAccount";
            mnuCreateAccount.Size = new Size(185, 22);
            mnuCreateAccount.Text = "Create Employee";
            mnuCreateAccount.Click += mnuCreateAccount_Click;
            // 
            // mnuContributionRates
            // 
            mnuContributionRates.Name = "mnuContributionRates";
            mnuContributionRates.Size = new Size(185, 22);
            mnuContributionRates.Text = "Contribution Rates";
            mnuContributionRates.Click += mnuContributionRates_Click;
            // 
            // mnuCutoffSettings
            // 
            mnuCutoffSettings.Name = "mnuCutoffSettings";
            mnuCutoffSettings.Size = new Size(180, 22);
            mnuCutoffSettings.Text = "Pay Period Cutoff";
            mnuCutoffSettings.Click += mnuCutoffSettings_Click;
            // 
            // mnuMyAccount
            // 
            mnuMyAccount.DropDownItems.AddRange(new ToolStripItem[] { mnuChangePassword });
            mnuMyAccount.Name = "mnuMyAccount";
            mnuMyAccount.Size = new Size(80, 20);
            mnuMyAccount.Text = "My Account";
            // 
            // mnuChangePassword
            // 
            mnuChangePassword.Name = "mnuChangePassword";
            mnuChangePassword.Size = new Size(185, 22);
            mnuChangePassword.Text = "Change Password";
            mnuChangePassword.Click += mnuChangePassword_Click;
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(57, 20);
            mnuLogout.Text = "Logout";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(0, 122, 204);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 24);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1100, 50);
            pnlTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(12, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(129, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Employee List";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = false;
            lblSearch.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.ForeColor = Color.White;
            lblSearch.Location = new Point(pnlTop.Width - 440, 16);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(52, 20);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Location = new Point(pnlTop.Width - 382, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnSearch.BackColor = Color.White;
            btnSearch.Font = new Font("Segoe UI", 9F);
            btnSearch.Location = new Point(pnlTop.Width - 176, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 26);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnRefresh.BackColor = Color.White;
            btnRefresh.Font = new Font("Segoe UI", 9F);
            btnRefresh.Location = new Point(pnlTop.Width - 90, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 26);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            MinimumSize = new Size(900, 500);
            Controls.Add(dgvEmployees);
            Controls.Add(pnlTop);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PayrollPH";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuAdmin;
        private System.Windows.Forms.ToolStripMenuItem mnuCreateUserAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuResetUserPassword;
        private System.Windows.Forms.ToolStripMenuItem mnuPayroll;
        private System.Windows.Forms.ToolStripMenuItem mnuExportAllPayslips;
        private System.Windows.Forms.ToolStripMenuItem mnuPayrollSummary;
        private System.Windows.Forms.ToolStripMenuItem mnuExportBdoBank;
        private System.Windows.Forms.ToolStripMenuItem mnuHR;
        private System.Windows.Forms.ToolStripMenuItem mnuCreateAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuContributionRates;
        private System.Windows.Forms.ToolStripMenuItem mnuCutoffSettings;
        private System.Windows.Forms.ToolStripMenuItem mnuMyAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuChangePassword;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
    }
}