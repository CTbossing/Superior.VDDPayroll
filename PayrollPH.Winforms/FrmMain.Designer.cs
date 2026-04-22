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
            mnuUsers = new System.Windows.Forms.ToolStripMenuItem();
            mnuEmployees = new System.Windows.Forms.ToolStripMenuItem();
            mnuPayroll = new System.Windows.Forms.ToolStripMenuItem();
            mnuHR = new System.Windows.Forms.ToolStripMenuItem();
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

            // ── MenuStrip ────────────────────────────────────────────────────
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            { mnuAdmin, mnuEmployees, mnuPayroll, mnuHR, mnuLogout });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1100, 24);
            menuStrip1.TabIndex = 0;

            mnuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuUsers });
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Text = "Admin";

            mnuUsers.Name = "mnuUsers";
            mnuUsers.Text = "Users";

            mnuEmployees.Name = "mnuEmployees";
            mnuEmployees.Text = "🔄 Refresh Employees";
            mnuEmployees.Click += mnuEmployees_Click;

            mnuPayroll.Name = "mnuPayroll";
            mnuPayroll.Text = "Payroll";

            mnuHR.Name = "mnuHR";
            mnuHR.Text = "HR";

            mnuLogout.Name = "mnuLogout";
            mnuLogout.Text = "Logout";
            mnuLogout.Click += mnuLogout_Click;

            // ── Top Panel (title + search bar) ───────────────────────────────
            pnlTop.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.Top = 24;
            pnlTop.Controls.AddRange(new System.Windows.Forms.Control[]
            { lblTitle, lblSearch, txtSearch, btnSearch, btnRefresh });

            lblTitle.Text = "Employee List";
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Left = 12;
            lblTitle.Top = 12;

            lblSearch.Text = "Search:";
            lblSearch.ForeColor = System.Drawing.Color.White;
            lblSearch.Font = new System.Drawing.Font("Segoe UI", 9f);
            lblSearch.AutoSize = true;
            lblSearch.Left = 300;
            lblSearch.Top = 16;

            txtSearch.Left = 355;
            txtSearch.Top = 13;
            txtSearch.Width = 200;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 9f);
            txtSearch.TextChanged += (s, e) => FilterGrid(txtSearch.Text);

            btnSearch.Text = "Search";
            btnSearch.Left = 562;
            btnSearch.Top = 12;
            btnSearch.Width = 75;
            btnSearch.Height = 26;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnSearch.BackColor = System.Drawing.Color.White;
            btnSearch.Click += (s, e) => FilterGrid(txtSearch.Text);

            btnRefresh.Text = "↻ Refresh";
            btnRefresh.Left = 645;
            btnRefresh.Top = 12;
            btnRefresh.Width = 80;
            btnRefresh.Height = 26;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnRefresh.BackColor = System.Drawing.Color.White;
            btnRefresh.Click += (s, e) => LoadEmployees();

            // ── DataGridView ─────────────────────────────────────────────────
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.ReadOnly = true;
            dgvEmployees.MultiSelect = false;
            dgvEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvEmployees.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.Font = new System.Drawing.Font("Segoe UI", 9f);
            dgvEmployees.BackgroundColor = System.Drawing.Color.White;
            dgvEmployees.GridColor = System.Drawing.Color.FromArgb(224, 224, 224);
            dgvEmployees.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                BackColor = System.Drawing.Color.FromArgb(240, 240, 240),
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(50, 50, 50)
            };
            dgvEmployees.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                BackColor = System.Drawing.Color.FromArgb(248, 248, 248)
            };
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.TabIndex = 1;
            dgvEmployees.CellContentClick += dgvEmployees_CellContentClick;

            // ── FrmMain ───────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 650);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            Text = "PayrollPH";

            Controls.Add(dgvEmployees);   // Fill — goes first so panel overlaps
            Controls.Add(pnlTop);         // Top panel sits above grid
            Controls.Add(menuStrip1);     // Menu at the very top

            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlTop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuAdmin;
        private System.Windows.Forms.ToolStripMenuItem mnuUsers;
        private System.Windows.Forms.ToolStripMenuItem mnuEmployees;
        private System.Windows.Forms.ToolStripMenuItem mnuPayroll;
        private System.Windows.Forms.ToolStripMenuItem mnuHR;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
    }
}
