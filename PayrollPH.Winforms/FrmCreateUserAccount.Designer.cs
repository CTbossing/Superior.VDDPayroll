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
            txtEmployeeNumber.Font = new Font("Segoe UI", 11F);
            txtEmployeeNumber.Location = new Point(105, 16);
            txtEmployeeNumber.Margin = new Padding(2, 2, 2, 2);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(127, 27);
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
            btnLookup.Location = new Point(238, 15);
            btnLookup.Margin = new Padding(2, 2, 2, 2);
            btnLookup.Name = "btnLookup";
            btnLookup.Size = new Size(56, 28);
            btnLookup.TabIndex = 2;
            btnLookup.Text = "Lookup";
            btnLookup.UseVisualStyleBackColor = false;
            btnLookup.Click += btnLookup_Click;
            // 
            // lblEmployeeInfo
            // 
            lblEmployeeInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmployeeInfo.ForeColor = Color.Gray;
            lblEmployeeInfo.Location = new Point(8, 47);
            lblEmployeeInfo.Margin = new Padding(2, 0, 2, 0);
            lblEmployeeInfo.Name = "lblEmployeeInfo";
            lblEmployeeInfo.Size = new Size(356, 20);
            lblEmployeeInfo.TabIndex = 3;
            lblEmployeeInfo.Text = "Enter employee number and click Lookup.";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(105, 16);
            txtUsername.Margin = new Padding(2, 2, 2, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(176, 27);
            txtUsername.TabIndex = 1;
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 11F);
            cboRole.Location = new Point(105, 51);
            cboRole.Margin = new Padding(2, 2, 2, 2);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(176, 28);
            cboRole.TabIndex = 3;
            // 
            // lblDefaultPassword
            // 
            lblDefaultPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblDefaultPassword.ForeColor = Color.FromArgb(100, 100, 100);
            lblDefaultPassword.Location = new Point(9, 89);
            lblDefaultPassword.Margin = new Padding(2, 0, 2, 0);
            lblDefaultPassword.Name = "lblDefaultPassword";
            lblDefaultPassword.Size = new Size(350, 14);
            lblDefaultPassword.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(233, 235);
            btnSave.Margin = new Padding(2, 2, 2, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 22);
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
            btnCancel.Location = new Point(328, 235);
            btnCancel.Margin = new Padding(2, 2, 2, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(54, 22);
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
            pnlHeader.Margin = new Padding(2, 2, 2, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(392, 31);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(11, 7);
            lblHeader.Margin = new Padding(2, 0, 2, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(186, 25);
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
            grpEmployee.Location = new Point(7, 37);
            grpEmployee.Margin = new Padding(2, 2, 2, 2);
            grpEmployee.Name = "grpEmployee";
            grpEmployee.Padding = new Padding(2, 2, 2, 2);
            grpEmployee.Size = new Size(374, 66);
            grpEmployee.TabIndex = 1;
            grpEmployee.TabStop = false;
            grpEmployee.Text = "Employee Lookup";
            // 
            // lblEmpNo
            // 
            lblEmpNo.Font = new Font("Segoe UI", 10F);
            lblEmpNo.Location = new Point(8, 17);
            lblEmpNo.Margin = new Padding(2, 0, 2, 0);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(91, 26);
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
            grpAccount.Location = new Point(7, 109);
            grpAccount.Margin = new Padding(2, 2, 2, 2);
            grpAccount.Name = "grpAccount";
            grpAccount.Padding = new Padding(2, 2, 2, 2);
            grpAccount.Size = new Size(374, 122);
            grpAccount.TabIndex = 2;
            grpAccount.TabStop = false;
            grpAccount.Text = "Account Details";
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(8, 17);
            lblUsername.Margin = new Padding(2, 0, 2, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(91, 26);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username *";
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 10F);
            lblRole.Location = new Point(8, 52);
            lblRole.Margin = new Padding(2, 0, 2, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(91, 27);
            lblRole.TabIndex = 2;
            lblRole.Text = "Role *";
            // 
            // lblPasswordNote
            // 
            lblPasswordNote.AutoSize = true;
            lblPasswordNote.Font = new Font("Segoe UI", 7.5F, FontStyle.Italic);
            lblPasswordNote.ForeColor = Color.Gray;
            lblPasswordNote.Location = new Point(8, 104);
            lblPasswordNote.Margin = new Padding(2, 0, 2, 0);
            lblPasswordNote.Name = "lblPasswordNote";
            lblPasswordNote.Size = new Size(142, 12);
            lblPasswordNote.TabIndex = 5;
            lblPasswordNote.Text = "(changeable in appsettings.json)";
            // 
            // FrmCreateUserAccount
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(391, 264);
            Controls.Add(pnlHeader);
            Controls.Add(grpEmployee);
            Controls.Add(grpAccount);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Margin = new Padding(2, 2, 2, 2);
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