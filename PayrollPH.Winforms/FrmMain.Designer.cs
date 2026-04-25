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
            dgvEmployees = new System.Windows.Forms.DataGridView();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            mnuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            mnuCreateUserAccount = new System.Windows.Forms.ToolStripMenuItem();
            mnuEmployees = new System.Windows.Forms.ToolStripMenuItem();
            mnuHR = new System.Windows.Forms.ToolStripMenuItem();
            mnuCreateAccount = new System.Windows.Forms.ToolStripMenuItem();
            mnuContributionRates = new System.Windows.Forms.ToolStripMenuItem();
            mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            pnlTop = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSearch = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            menuStrip1.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();

            // ── dgvEmployees ──────────────────────────────────────────────
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.BackgroundColor = System.Drawing.Color.White;
            dgvEmployees.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvEmployees.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvEmployees.GridColor = System.Drawing.Color.FromArgb(224, 224, 224);
            dgvEmployees.Location = new System.Drawing.Point(0, 74);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new System.Drawing.Size(1100, 576);
            dgvEmployees.TabIndex = 1;
            dgvEmployees.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployees_CellContentClick);

            // ── menuStrip1 ────────────────────────────────────────────────
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            { mnuAdmin, mnuEmployees, mnuHR, mnuLogout });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1100, 24);
            menuStrip1.TabIndex = 0;

            // ── mnuAdmin (SuperAdmin only) ────────────────────────────────
            mnuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            { mnuCreateUserAccount });
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Size = new System.Drawing.Size(55, 20);
            mnuAdmin.Text = "Admin";

            // ── mnuCreateUserAccount ──────────────────────────────────────
            mnuCreateUserAccount.Name = "mnuCreateUserAccount";
            mnuCreateUserAccount.Size = new System.Drawing.Size(185, 22);
            mnuCreateUserAccount.Text = "Create User Account";
            mnuCreateUserAccount.Click += new System.EventHandler(this.mnuCreateUserAccount_Click);

            // ── mnuEmployees ──────────────────────────────────────────────
            mnuEmployees.Name = "mnuEmployees";
            mnuEmployees.Size = new System.Drawing.Size(118, 20);
            mnuEmployees.Text = "Refresh Employees";
            mnuEmployees.Click += new System.EventHandler(this.mnuEmployees_Click);

            // ── mnuHR (SuperAdmin + HR) ───────────────────────────────────
            mnuHR.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            { mnuCreateAccount, mnuContributionRates });
            mnuHR.Name = "mnuHR";
            mnuHR.Size = new System.Drawing.Size(35, 20);
            mnuHR.Text = "HR";

            // ── mnuCreateAccount ──────────────────────────────────────────
            mnuCreateAccount.Name = "mnuCreateAccount";
            mnuCreateAccount.Size = new System.Drawing.Size(185, 22);
            mnuCreateAccount.Text = "Create Employee";
            mnuCreateAccount.Click += new System.EventHandler(this.mnuCreateAccount_Click);

            // ── mnuContributionRates ──────────────────────────────────────
            mnuContributionRates.Name = "mnuContributionRates";
            mnuContributionRates.Size = new System.Drawing.Size(185, 22);
            mnuContributionRates.Text = "Contribution Rates";
            mnuContributionRates.Click += new System.EventHandler(this.mnuContributionRates_Click);

            // ── mnuLogout ─────────────────────────────────────────────────
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new System.Drawing.Size(57, 20);
            mnuLogout.Text = "Logout";
            mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);

            // ── pnlTop ────────────────────────────────────────────────────
            pnlTop.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Location = new System.Drawing.Point(0, 24);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new System.Drawing.Size(1100, 50);
            pnlTop.TabIndex = 2;

            // ── lblTitle ──────────────────────────────────────────────────
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(12, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Employee List";

            // ── lblSearch ─────────────────────────────────────────────────
            lblSearch.AutoSize = true;
            lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSearch.ForeColor = System.Drawing.Color.White;
            lblSearch.Location = new System.Drawing.Point(300, 16);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search:";

            // ── txtSearch ─────────────────────────────────────────────────
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtSearch.Location = new System.Drawing.Point(355, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(200, 23);
            txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // ── btnSearch ─────────────────────────────────────────────────
            btnSearch.BackColor = System.Drawing.Color.White;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnSearch.Location = new System.Drawing.Point(562, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(75, 26);
            btnSearch.Text = "Search";
            btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // ── btnRefresh ────────────────────────────────────────────────
            btnRefresh.BackColor = System.Drawing.Color.White;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnRefresh.Location = new System.Drawing.Point(645, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(80, 26);
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // ── FrmMain ───────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 650);
            Controls.Add(dgvEmployees);
            Controls.Add(pnlTop);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "PayrollPH";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;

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
        private System.Windows.Forms.ToolStripMenuItem mnuEmployees;
        private System.Windows.Forms.ToolStripMenuItem mnuHR;
        private System.Windows.Forms.ToolStripMenuItem mnuCreateAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuContributionRates;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
    }
}