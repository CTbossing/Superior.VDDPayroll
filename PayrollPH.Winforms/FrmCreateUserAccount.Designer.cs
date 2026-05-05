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
            txtEmployeeNumber = new TextBox();
            btnLookup = new Button();
            lblEmployeeInfo = new Label();
            txtUsername = new TextBox();
            cboRole = new ComboBox();
            lblDefaultPassword = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            pnlHeader = new Panel();
            lblHeader = new Label();
            grpEmployee = new GroupBox();
            lblEmpNo = new Label();
            grpAccount = new GroupBox();
            lblUsername = new Label();
            lblRole = new Label();
            lblPasswordNote = new Label();
            pnlHeader.SuspendLayout();
            grpEmployee.SuspendLayout();
            grpAccount.SuspendLayout();
            SuspendLayout();
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.CharacterCasing = CharacterCasing.Upper;
            txtEmployeeNumber.Font = new Font("Segoe UI", 9F);
            txtEmployeeNumber.Location = new Point(150, 26);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(180, 31);
            txtEmployeeNumber.TabIndex = 1;
            txtEmployeeNumber.Leave += txtEmployeeNumber_Leave;
            // 
            // btnLookup
            // 
            btnLookup.BackColor = Color.FromArgb(0, 122, 204);
            btnLookup.FlatAppearance.BorderSize = 0;
            btnLookup.FlatStyle = FlatStyle.Flat;
            btnLookup.Font = new Font("Segoe UI", 9F);
            btnLookup.ForeColor = Color.White;
            btnLookup.Location = new Point(340, 25);
            btnLookup.Name = "btnLookup";
            btnLookup.Size = new Size(80, 34);
            btnLookup.TabIndex = 2;
            btnLookup.Text = "Lookup";
            btnLookup.UseVisualStyleBackColor = false;
            btnLookup.Click += btnLookup_Click;
            // 
            // lblEmployeeInfo
            // 
            lblEmployeeInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmployeeInfo.ForeColor = Color.Gray;
            lblEmployeeInfo.Location = new Point(12, 62);
            lblEmployeeInfo.Name = "lblEmployeeInfo";
            lblEmployeeInfo.Size = new Size(508, 34);
            lblEmployeeInfo.TabIndex = 3;
            lblEmployeeInfo.Text = "Enter employee number and click Lookup.";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 9F);
            txtUsername.Location = new Point(150, 26);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(250, 31);
            txtUsername.TabIndex = 1;
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 9F);
            cboRole.Location = new Point(150, 60);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(250, 33);
            cboRole.TabIndex = 3;
            // 
            // lblDefaultPassword
            // 
            lblDefaultPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblDefaultPassword.ForeColor = Color.FromArgb(100, 100, 100);
            lblDefaultPassword.Location = new Point(12, 100);
            lblDefaultPassword.Name = "lblDefaultPassword";
            lblDefaultPassword.Size = new Size(500, 23);
            lblDefaultPassword.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(333, 350);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 36);
            btnSave.TabIndex = 3;
            btnSave.Text = "Create Account";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(469, 350);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(77, 36);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(560, 52);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(16, 12);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(261, 36);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Create User Account";
            // 
            // grpEmployee
            // 
            grpEmployee.Controls.Add(lblEmpNo);
            grpEmployee.Controls.Add(txtEmployeeNumber);
            grpEmployee.Controls.Add(btnLookup);
            grpEmployee.Controls.Add(lblEmployeeInfo);
            grpEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEmployee.Location = new Point(10, 62);
            grpEmployee.Name = "grpEmployee";
            grpEmployee.Size = new Size(535, 110);
            grpEmployee.TabIndex = 1;
            grpEmployee.TabStop = false;
            grpEmployee.Text = "Employee Lookup";
            // 
            // lblEmpNo
            // 
            lblEmpNo.Font = new Font("Segoe UI", 9F);
            lblEmpNo.Location = new Point(12, 28);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(130, 23);
            lblEmpNo.TabIndex = 0;
            lblEmpNo.Text = "Employee No. *";
            // 
            // grpAccount
            // 
            grpAccount.Controls.Add(lblUsername);
            grpAccount.Controls.Add(txtUsername);
            grpAccount.Controls.Add(lblRole);
            grpAccount.Controls.Add(cboRole);
            grpAccount.Controls.Add(lblDefaultPassword);
            grpAccount.Controls.Add(lblPasswordNote);
            grpAccount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpAccount.Location = new Point(10, 182);
            grpAccount.Name = "grpAccount";
            grpAccount.Size = new Size(535, 150);
            grpAccount.TabIndex = 2;
            grpAccount.TabStop = false;
            grpAccount.Text = "Account Details";
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 9F);
            lblUsername.Location = new Point(12, 28);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(130, 23);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username *";
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 9F);
            lblRole.Location = new Point(12, 62);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(130, 23);
            lblRole.TabIndex = 2;
            lblRole.Text = "Role *";
            // 
            // lblPasswordNote
            // 
            lblPasswordNote.AutoSize = true;
            lblPasswordNote.Font = new Font("Segoe UI", 7.5F, FontStyle.Italic);
            lblPasswordNote.ForeColor = Color.Gray;
            lblPasswordNote.Location = new Point(12, 118);
            lblPasswordNote.Name = "lblPasswordNote";
            lblPasswordNote.Size = new Size(214, 20);
            lblPasswordNote.TabIndex = 5;
            lblPasswordNote.Text = "(changeable in appsettings.json)";
            // 
            // FrmCreateUserAccount
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(558, 406);
            Controls.Add(pnlHeader);
            Controls.Add(grpEmployee);
            Controls.Add(grpAccount);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCreateUserAccount";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create User Account";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpEmployee.ResumeLayout(false);
            grpEmployee.PerformLayout();
            grpAccount.ResumeLayout(false);
            grpAccount.PerformLayout();
            ResumeLayout(false);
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
        private Panel pnlHeader;
        private Label lblHeader;
        private GroupBox grpEmployee;
        private Label lblEmpNo;
        private GroupBox grpAccount;
        private Label lblUsername;
        private Label lblRole;
        private Label lblPasswordNote;
    }
}