namespace PayrollPH.Winforms
{
    partial class FrmEditEmployee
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
            txtFirstName = new TextBox();
            txtMiddleName = new TextBox();
            txtSurname = new TextBox();
            dtpBirthDate = new DateTimePicker();
            txtDepartment = new TextBox();
            txtPosition = new TextBox();
            cboEmployeeType = new ComboBox();
            cboTaxStatus = new ComboBox();
            nudSalary = new NumericUpDown();
            nudRatePerDay = new NumericUpDown();
            nudVL = new NumericUpDown();
            nudSL = new NumericUpDown();
            chkIsActive = new CheckBox();
            txtRemarks = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            pnlHeader = new Panel();
            lblHeader = new Label();
            grpPersonal = new GroupBox();
            lblEmpNo = new Label();
            lblFirst = new Label();
            lblMiddle = new Label();
            lblSurname = new Label();
            lblBirth = new Label();
            lblDept = new Label();
            lblPos = new Label();
            grpEmployment = new GroupBox();
            lblType = new Label();
            lblTax = new Label();
            lblActive = new Label();
            grpComp = new GroupBox();
            lblSal = new Label();
            lblRate = new Label();
            lblAutoCalc = new Label();
            lblVL = new Label();
            lblSL = new Label();
            grpRemarks = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)nudSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRatePerDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).BeginInit();
            pnlHeader.SuspendLayout();
            grpPersonal.SuspendLayout();
            grpEmployment.SuspendLayout();
            grpComp.SuspendLayout();
            grpRemarks.SuspendLayout();
            SuspendLayout();
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.CharacterCasing = CharacterCasing.Upper;
            txtEmployeeNumber.Font = new Font("Segoe UI", 9F);
            txtEmployeeNumber.Location = new Point(160, 26);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(190, 31);
            txtEmployeeNumber.TabIndex = 1;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9F);
            txtFirstName.Location = new Point(160, 60);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(190, 31);
            txtFirstName.TabIndex = 3;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 9F);
            txtMiddleName.Location = new Point(468, 60);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(118, 31);
            txtMiddleName.TabIndex = 5;
            // 
            // txtSurname
            // 
            txtSurname.Font = new Font("Segoe UI", 9F);
            txtSurname.Location = new Point(160, 94);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(190, 31);
            txtSurname.TabIndex = 7;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Font = new Font("Segoe UI", 9F);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(160, 128);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(190, 31);
            dtpBirthDate.TabIndex = 9;
            // 
            // txtDepartment
            // 
            txtDepartment.Font = new Font("Segoe UI", 9F);
            txtDepartment.Location = new Point(160, 162);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(190, 31);
            txtDepartment.TabIndex = 11;
            // 
            // txtPosition
            // 
            txtPosition.Font = new Font("Segoe UI", 9F);
            txtPosition.Location = new Point(468, 162);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(118, 31);
            txtPosition.TabIndex = 13;
            // 
            // cboEmployeeType
            // 
            cboEmployeeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployeeType.Font = new Font("Segoe UI", 9F);
            cboEmployeeType.Location = new Point(160, 26);
            cboEmployeeType.Name = "cboEmployeeType";
            cboEmployeeType.Size = new Size(190, 33);
            cboEmployeeType.TabIndex = 1;
            // 
            // cboTaxStatus
            // 
            cboTaxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTaxStatus.Font = new Font("Segoe UI", 9F);
            cboTaxStatus.Location = new Point(468, 26);
            cboTaxStatus.Name = "cboTaxStatus";
            cboTaxStatus.Size = new Size(118, 33);
            cboTaxStatus.TabIndex = 3;
            // 
            // nudSalary
            // 
            nudSalary.DecimalPlaces = 2;
            nudSalary.Font = new Font("Segoe UI", 9F);
            nudSalary.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            nudSalary.Location = new Point(160, 26);
            nudSalary.Name = "nudSalary";
            nudSalary.Size = new Size(190, 31);
            nudSalary.TabIndex = 1;
            nudSalary.ThousandsSeparator = true;
            nudSalary.ValueChanged += nudSalary_ValueChanged;
            // 
            // nudRatePerDay
            // 
            nudRatePerDay.DecimalPlaces = 2;
            nudRatePerDay.Font = new Font("Segoe UI", 9F);
            nudRatePerDay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudRatePerDay.Location = new Point(160, 60);
            nudRatePerDay.Name = "nudRatePerDay";
            nudRatePerDay.Size = new Size(190, 31);
            nudRatePerDay.TabIndex = 3;
            nudRatePerDay.ThousandsSeparator = true;
            // 
            // nudVL
            // 
            nudVL.DecimalPlaces = 2;
            nudVL.Font = new Font("Segoe UI", 9F);
            nudVL.Location = new Point(160, 94);
            nudVL.Name = "nudVL";
            nudVL.Size = new Size(190, 31);
            nudVL.TabIndex = 6;
            // 
            // nudSL
            // 
            nudSL.DecimalPlaces = 2;
            nudSL.Font = new Font("Segoe UI", 9F);
            nudSL.Location = new Point(468, 94);
            nudSL.Name = "nudSL";
            nudSL.Size = new Size(118, 31);
            nudSL.TabIndex = 8;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Font = new Font("Segoe UI", 9F);
            chkIsActive.Location = new Point(160, 62);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(186, 29);
            chkIsActive.TabIndex = 5;
            chkIsActive.Text = "Employee is Active";
            // 
            // txtRemarks
            // 
            txtRemarks.Font = new Font("Segoe UI", 9F);
            txtRemarks.ForeColor = Color.FromArgb(40, 40, 40);
            txtRemarks.Location = new Point(10, 22);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(570, 52);
            txtRemarks.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(342, 578);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 36);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save Changes";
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
            btnCancel.Location = new Point(491, 578);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(105, 36);
            btnCancel.TabIndex = 6;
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
            pnlHeader.Size = new Size(620, 52);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(16, 12);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(277, 36);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Edit Employee Details";
            // 
            // grpPersonal
            // 
            grpPersonal.Controls.Add(lblEmpNo);
            grpPersonal.Controls.Add(txtEmployeeNumber);
            grpPersonal.Controls.Add(lblFirst);
            grpPersonal.Controls.Add(txtFirstName);
            grpPersonal.Controls.Add(lblMiddle);
            grpPersonal.Controls.Add(txtMiddleName);
            grpPersonal.Controls.Add(lblSurname);
            grpPersonal.Controls.Add(txtSurname);
            grpPersonal.Controls.Add(lblBirth);
            grpPersonal.Controls.Add(dtpBirthDate);
            grpPersonal.Controls.Add(lblDept);
            grpPersonal.Controls.Add(txtDepartment);
            grpPersonal.Controls.Add(lblPos);
            grpPersonal.Controls.Add(txtPosition);
            grpPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpPersonal.Location = new Point(10, 62);
            grpPersonal.Name = "grpPersonal";
            grpPersonal.Size = new Size(595, 168);
            grpPersonal.TabIndex = 1;
            grpPersonal.TabStop = false;
            grpPersonal.Text = "Personal Information";
            // 
            // lblEmpNo
            // 
            lblEmpNo.Font = new Font("Segoe UI", 9F);
            lblEmpNo.Location = new Point(12, 28);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(145, 23);
            lblEmpNo.TabIndex = 0;
            lblEmpNo.Text = "Employee No. *";
            // 
            // lblFirst
            // 
            lblFirst.Font = new Font("Segoe UI", 9F);
            lblFirst.Location = new Point(12, 62);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(145, 23);
            lblFirst.TabIndex = 2;
            lblFirst.Text = "First Name *";
            // 
            // lblMiddle
            // 
            lblMiddle.Font = new Font("Segoe UI", 9F);
            lblMiddle.Location = new Point(365, 62);
            lblMiddle.Name = "lblMiddle";
            lblMiddle.Size = new Size(100, 23);
            lblMiddle.TabIndex = 4;
            lblMiddle.Text = "Middle Name";
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 9F);
            lblSurname.Location = new Point(12, 96);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(145, 23);
            lblSurname.TabIndex = 6;
            lblSurname.Text = "Surname *";
            // 
            // lblBirth
            // 
            lblBirth.Font = new Font("Segoe UI", 9F);
            lblBirth.Location = new Point(12, 130);
            lblBirth.Name = "lblBirth";
            lblBirth.Size = new Size(145, 23);
            lblBirth.TabIndex = 8;
            lblBirth.Text = "Birth Date";
            // 
            // lblDept
            // 
            lblDept.Font = new Font("Segoe UI", 9F);
            lblDept.Location = new Point(12, 164);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(145, 23);
            lblDept.TabIndex = 10;
            lblDept.Text = "Department *";
            // 
            // lblPos
            // 
            lblPos.Font = new Font("Segoe UI", 9F);
            lblPos.Location = new Point(365, 164);
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(100, 23);
            lblPos.TabIndex = 12;
            lblPos.Text = "Position *";
            // 
            // grpEmployment
            // 
            grpEmployment.Controls.Add(lblType);
            grpEmployment.Controls.Add(cboEmployeeType);
            grpEmployment.Controls.Add(lblTax);
            grpEmployment.Controls.Add(cboTaxStatus);
            grpEmployment.Controls.Add(lblActive);
            grpEmployment.Controls.Add(chkIsActive);
            grpEmployment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEmployment.Location = new Point(10, 240);
            grpEmployment.Name = "grpEmployment";
            grpEmployment.Size = new Size(595, 97);
            grpEmployment.TabIndex = 2;
            grpEmployment.TabStop = false;
            grpEmployment.Text = "Employment Details";
            // 
            // lblType
            // 
            lblType.Font = new Font("Segoe UI", 9F);
            lblType.Location = new Point(12, 28);
            lblType.Name = "lblType";
            lblType.Size = new Size(145, 23);
            lblType.TabIndex = 0;
            lblType.Text = "Employee Type *";
            // 
            // lblTax
            // 
            lblTax.Font = new Font("Segoe UI", 9F);
            lblTax.Location = new Point(365, 28);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(100, 23);
            lblTax.TabIndex = 2;
            lblTax.Text = "Tax Status *";
            // 
            // lblActive
            // 
            lblActive.Font = new Font("Segoe UI", 9F);
            lblActive.Location = new Point(12, 63);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(145, 23);
            lblActive.TabIndex = 4;
            lblActive.Text = "Active Status";
            // 
            // grpComp
            // 
            grpComp.Controls.Add(lblSal);
            grpComp.Controls.Add(nudSalary);
            grpComp.Controls.Add(lblRate);
            grpComp.Controls.Add(nudRatePerDay);
            grpComp.Controls.Add(lblAutoCalc);
            grpComp.Controls.Add(lblVL);
            grpComp.Controls.Add(nudVL);
            grpComp.Controls.Add(lblSL);
            grpComp.Controls.Add(nudSL);
            grpComp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpComp.Location = new Point(10, 336);
            grpComp.Name = "grpComp";
            grpComp.Size = new Size(595, 140);
            grpComp.TabIndex = 3;
            grpComp.TabStop = false;
            grpComp.Text = "Compensation & Leave Credits";
            // 
            // lblSal
            // 
            lblSal.Font = new Font("Segoe UI", 9F);
            lblSal.Location = new Point(12, 28);
            lblSal.Name = "lblSal";
            lblSal.Size = new Size(145, 23);
            lblSal.TabIndex = 0;
            lblSal.Text = "Monthly Salary *";
            // 
            // lblRate
            // 
            lblRate.Font = new Font("Segoe UI", 9F);
            lblRate.Location = new Point(12, 62);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(145, 23);
            lblRate.TabIndex = 2;
            lblRate.Text = "Rate Per Day *";
            // 
            // lblAutoCalc
            // 
            lblAutoCalc.AutoSize = true;
            lblAutoCalc.Font = new Font("Segoe UI", 7.5F, FontStyle.Italic);
            lblAutoCalc.ForeColor = Color.Gray;
            lblAutoCalc.Location = new Point(160, 64);
            lblAutoCalc.Name = "lblAutoCalc";
            lblAutoCalc.Size = new Size(228, 20);
            lblAutoCalc.TabIndex = 4;
            lblAutoCalc.Text = "(auto-computed from salary ÷ 22)";
            // 
            // lblVL
            // 
            lblVL.Font = new Font("Segoe UI", 9F);
            lblVL.Location = new Point(12, 96);
            lblVL.Name = "lblVL";
            lblVL.Size = new Size(145, 23);
            lblVL.TabIndex = 5;
            lblVL.Text = "VL Credits";
            // 
            // lblSL
            // 
            lblSL.Font = new Font("Segoe UI", 9F);
            lblSL.Location = new Point(365, 96);
            lblSL.Name = "lblSL";
            lblSL.Size = new Size(100, 23);
            lblSL.TabIndex = 7;
            lblSL.Text = "SL Credits";
            // 
            // grpRemarks
            // 
            grpRemarks.Controls.Add(txtRemarks);
            grpRemarks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpRemarks.ForeColor = Color.FromArgb(180, 0, 0);
            grpRemarks.Location = new Point(10, 486);
            grpRemarks.Name = "grpRemarks";
            grpRemarks.Size = new Size(595, 80);
            grpRemarks.TabIndex = 4;
            grpRemarks.TabStop = false;
            grpRemarks.Text = "Edit Remarks *  (required — reason for editing)";
            // 
            // FrmEditEmployee
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 700);
            Controls.Add(pnlHeader);
            Controls.Add(grpPersonal);
            Controls.Add(grpEmployment);
            Controls.Add(grpComp);
            Controls.Add(grpRemarks);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEditEmployee";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Employee";
            ((System.ComponentModel.ISupportInitialize)nudSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRatePerDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpPersonal.ResumeLayout(false);
            grpPersonal.PerformLayout();
            grpEmployment.ResumeLayout(false);
            grpEmployment.PerformLayout();
            grpComp.ResumeLayout(false);
            grpComp.PerformLayout();
            grpRemarks.ResumeLayout(false);
            grpRemarks.PerformLayout();
            ResumeLayout(false);
        }

        // ── Control declarations ──────────────────────────────────────────
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.ComboBox cboEmployeeType;
        private System.Windows.Forms.ComboBox cboTaxStatus;
        private System.Windows.Forms.NumericUpDown nudSalary;
        private System.Windows.Forms.NumericUpDown nudRatePerDay;
        private System.Windows.Forms.NumericUpDown nudVL;
        private System.Windows.Forms.NumericUpDown nudSL;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private Panel pnlHeader;
        private Label lblHeader;
        private GroupBox grpPersonal;
        private Label lblEmpNo;
        private Label lblFirst;
        private Label lblMiddle;
        private Label lblSurname;
        private Label lblBirth;
        private Label lblDept;
        private Label lblPos;
        private GroupBox grpEmployment;
        private Label lblType;
        private Label lblTax;
        private Label lblActive;
        private GroupBox grpComp;
        private Label lblSal;
        private Label lblRate;
        private Label lblAutoCalc;
        private Label lblVL;
        private Label lblSL;
        private GroupBox grpRemarks;
    }
}