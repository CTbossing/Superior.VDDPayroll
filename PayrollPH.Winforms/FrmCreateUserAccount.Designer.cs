namespace PayrollPH.Winforms
{
    partial class FrmCreateUserAccount
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 420);
            this.Text = "Create User Account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ── Declare controls ──────────────────────────────────────────
            txtEmployeeNumber = new System.Windows.Forms.TextBox();
            btnLookup = new System.Windows.Forms.Button();
            lblEmployeeInfo = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            cboRole = new System.Windows.Forms.ComboBox();
            lblDefaultPassword = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ── Header Panel ─────────────────────────────────────────────
            var pnlHeader = new System.Windows.Forms.Panel();
            pnlHeader.Left = 0; pnlHeader.Top = 0;
            pnlHeader.Width = 560; pnlHeader.Height = 52;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);

            var lblHeader = new System.Windows.Forms.Label();
            lblHeader.Text = "Create User Account";
            lblHeader.Left = 16; lblHeader.Top = 12; lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblHeader);

            // ════════════════════════════════════════════════════════════
            // EMPLOYEE LOOKUP GROUP
            // ════════════════════════════════════════════════════════════
            var grpEmployee = new System.Windows.Forms.GroupBox();
            grpEmployee.Text = "Employee Lookup";
            grpEmployee.Left = 10; grpEmployee.Top = 62;
            grpEmployee.Width = 535; grpEmployee.Height = 110;
            grpEmployee.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            var lblEmpNo = new System.Windows.Forms.Label();
            lblEmpNo.Text = "Employee No. *"; lblEmpNo.Left = 12; lblEmpNo.Top = 28;
            lblEmpNo.Width = 130; lblEmpNo.AutoSize = false;
            lblEmpNo.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtEmployeeNumber.Left = 150; txtEmployeeNumber.Top = 26;
            txtEmployeeNumber.Width = 180; txtEmployeeNumber.Font = new System.Drawing.Font("Segoe UI", 9f);
            txtEmployeeNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtEmployeeNumber.Leave += new System.EventHandler(this.txtEmployeeNumber_Leave);

            btnLookup.Text = "Lookup";
            btnLookup.Left = 340; btnLookup.Top = 25;
            btnLookup.Width = 80; btnLookup.Height = 26;
            btnLookup.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnLookup.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnLookup.ForeColor = System.Drawing.Color.White;
            btnLookup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLookup.FlatAppearance.BorderSize = 0;
            btnLookup.Click += new System.EventHandler(this.btnLookup_Click);

            lblEmployeeInfo.Left = 12; lblEmployeeInfo.Top = 62;
            lblEmployeeInfo.Width = 508; lblEmployeeInfo.Height = 34;
            lblEmployeeInfo.AutoSize = false;
            lblEmployeeInfo.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            lblEmployeeInfo.ForeColor = System.Drawing.Color.Gray;
            lblEmployeeInfo.Text = "Enter employee number and click Lookup.";

            grpEmployee.Controls.Add(lblEmpNo);
            grpEmployee.Controls.Add(txtEmployeeNumber);
            grpEmployee.Controls.Add(btnLookup);
            grpEmployee.Controls.Add(lblEmployeeInfo);

            // ════════════════════════════════════════════════════════════
            // ACCOUNT DETAILS GROUP
            // ════════════════════════════════════════════════════════════
            var grpAccount = new System.Windows.Forms.GroupBox();
            grpAccount.Text = "Account Details";
            grpAccount.Left = 10; grpAccount.Top = 182;
            grpAccount.Width = 535; grpAccount.Height = 150;
            grpAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            int lx = 12, fx = 150, fw = 250;

            var lblUsername = new System.Windows.Forms.Label();
            lblUsername.Text = "Username *"; lblUsername.Left = lx; lblUsername.Top = 28;
            lblUsername.Width = 130; lblUsername.AutoSize = false;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtUsername.Left = fx; txtUsername.Top = 26; txtUsername.Width = fw;
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblRole = new System.Windows.Forms.Label();
            lblRole.Text = "Role *"; lblRole.Left = lx; lblRole.Top = 62;
            lblRole.Width = 130; lblRole.AutoSize = false;
            lblRole.Font = new System.Drawing.Font("Segoe UI", 9f);

            cboRole.Left = fx; cboRole.Top = 60; cboRole.Width = fw;
            cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboRole.Font = new System.Drawing.Font("Segoe UI", 9f);

            lblDefaultPassword.Left = lx; lblDefaultPassword.Top = 100;
            lblDefaultPassword.Width = 500; lblDefaultPassword.AutoSize = false;
            lblDefaultPassword.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Italic);
            lblDefaultPassword.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);

            var lblPasswordNote = new System.Windows.Forms.Label();
            lblPasswordNote.Text = "(changeable in appsettings.json)";
            lblPasswordNote.Left = lx; lblPasswordNote.Top = 118;
            lblPasswordNote.AutoSize = true;
            lblPasswordNote.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Italic);
            lblPasswordNote.ForeColor = System.Drawing.Color.Gray;

            grpAccount.Controls.Add(lblUsername);
            grpAccount.Controls.Add(txtUsername);
            grpAccount.Controls.Add(lblRole);
            grpAccount.Controls.Add(cboRole);
            grpAccount.Controls.Add(lblDefaultPassword);
            grpAccount.Controls.Add(lblPasswordNote);

            // ── Buttons ───────────────────────────────────────────────────
            btnSave.Text = "Create Account";
            btnSave.Left = 340; btnSave.Top = 350;
            btnSave.Width = 130; btnSave.Height = 36;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += new System.EventHandler(this.btnSave_Click);

            btnCancel.Text = "Cancel";
            btnCancel.Left = 478; btnCancel.Top = 350;
            btnCancel.Width = 68; btnCancel.Height = 36;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ── Add to Form ───────────────────────────────────────────────
            this.Controls.Add(pnlHeader);
            this.Controls.Add(grpEmployee);
            this.Controls.Add(grpAccount);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
        }

        // ── Control declarations ──────────────────────────────────────────
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.Button btnLookup;
        private System.Windows.Forms.Label lblEmployeeInfo;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Label lblDefaultPassword;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}