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
            txtEmployeeNumber = new TextBox(); txtFirstName = new TextBox();
            txtMiddleName = new TextBox(); txtSurname = new TextBox();
            dtpBirthDate = new DateTimePicker(); txtDepartment = new TextBox();
            txtPosition = new TextBox(); cboEmployeeType = new ComboBox();
            cboTaxStatus = new ComboBox(); cboStatus = new ComboBox();
            cboPayrollType = new ComboBox(); dtpHireDate = new DateTimePicker();
            nudSalary = new NumericUpDown(); nudRatePerDay = new NumericUpDown();
            nudVL = new NumericUpDown(); nudSL = new NumericUpDown();
            nudAllowance = new NumericUpDown(); nudLongevityPay = new NumericUpDown();
            txtRemarks = new TextBox(); btnSave = new Button(); btnCancel = new Button();
            pnlHeader = new Panel(); lblHeader = new Label();
            grpPersonal = new GroupBox(); grpEmployment = new GroupBox();
            grpComp = new GroupBox(); grpRemarks = new GroupBox();
            txtCompanyName = new TextBox();
            txtBankAccount = new TextBox(); txtBranch = new TextBox();
            chkHasSSS = new CheckBox(); chkHasPhilHealth = new CheckBox(); chkHasPagIBIG = new CheckBox();
            nudPhilHealthDefault = new NumericUpDown(); nudPagIBIGDefault = new NumericUpDown();

            foreach (var n in new[] { nudSalary, nudRatePerDay, nudVL, nudSL, nudAllowance, nudLongevityPay })
                ((System.ComponentModel.ISupportInitialize)n).BeginInit();
            SuspendLayout();

            var f9 = new System.Drawing.Font("Segoe UI", 9F);
            var f9b = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            int lx = 12, lw = 145, fx = 160, fw = 200, rLx = 368, rLw = 100, rFx = 472, rFw = 115;
            int ch = 20, rh = 22, pad = 18;

            System.Windows.Forms.Control Lbl(string t, int x, int y, int w = 145) =>
                new Label { Text = t, Left = x, Top = y + 2, Width = w, Height = ch, Font = f9, AutoSize = false };
            void Pos(System.Windows.Forms.Control c, int x, int y, int w) { c.Left = x; c.Top = y; c.Width = w; c.Height = ch; }

            // ── Header ────────────────────────────────────────────────────
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            pnlHeader.Location = new System.Drawing.Point(0, 0); pnlHeader.Size = new System.Drawing.Size(620, 48);
            lblHeader.AutoSize = true; lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White; lblHeader.Location = new System.Drawing.Point(14, 12);
            lblHeader.Text = "Edit Employee Details"; pnlHeader.Controls.Add(lblHeader);

            // ── grpPersonal ───────────────────────────────────────────────
            txtEmployeeNumber.Font = f9; txtEmployeeNumber.CharacterCasing = CharacterCasing.Upper;
            Pos(txtEmployeeNumber, fx, pad, fw); txtEmployeeNumber.TabIndex = 1;
            txtFirstName.Font = f9; Pos(txtFirstName, fx, pad + rh, fw); txtFirstName.TabIndex = 3;
            txtMiddleName.Font = f9; Pos(txtMiddleName, rFx, pad + rh, rFw); txtMiddleName.TabIndex = 5;
            txtSurname.Font = f9; Pos(txtSurname, fx, pad + rh * 2, fw); txtSurname.TabIndex = 7;
            dtpBirthDate.Font = f9; dtpBirthDate.Format = DateTimePickerFormat.Short;
            Pos(dtpBirthDate, fx, pad + rh * 3, fw); dtpBirthDate.TabIndex = 9;
            txtCompanyName.Font = f9; Pos(txtCompanyName, fx, pad + rh * 4, fw); txtCompanyName.TabIndex = 10;
            txtDepartment.Font = f9; Pos(txtDepartment, fx, pad + rh * 5, fw); txtDepartment.TabIndex = 11;
            txtPosition.Font = f9; Pos(txtPosition, rFx, pad + rh * 5, rFw); txtPosition.TabIndex = 13;
            txtBankAccount.Font = f9; Pos(txtBankAccount, fx, pad + rh * 6, fw); txtBankAccount.TabIndex = 15; txtBankAccount.Name = "txtBankAccount";

            int grpPH = pad + rh * 6 + ch + 10;
            grpPersonal.Text = "Personal Information"; grpPersonal.Font = f9b;
            grpPersonal.Location = new System.Drawing.Point(10, 56); grpPersonal.Size = new System.Drawing.Size(597, grpPH);
            grpPersonal.Controls.AddRange(new System.Windows.Forms.Control[]{
                Lbl("Employee No.",lx,pad), txtEmployeeNumber,
                Lbl("First Name *",lx,pad+rh), txtFirstName, Lbl("Middle Name",rLx,pad+rh,rLw), txtMiddleName,
                Lbl("Surname *",lx,pad+rh*2), txtSurname,
                Lbl("Birth Date",lx,pad+rh*3), dtpBirthDate,
                Lbl("Company Name",lx,pad+rh*4), txtCompanyName,
                Lbl("Department *",lx,pad+rh*5), txtDepartment, Lbl("Position *",rLx,pad+rh*5,rLw), txtPosition,
                Lbl("Bank Account",lx,pad+rh*6), txtBankAccount,
            });

            // ── grpEmployment ─────────────────────────────────────────────
            cboEmployeeType.DropDownStyle = ComboBoxStyle.DropDownList; cboEmployeeType.Font = f9;
            Pos(cboEmployeeType, fx, pad, fw); cboEmployeeType.TabIndex = 1;
            cboTaxStatus.DropDownStyle = ComboBoxStyle.DropDownList; cboTaxStatus.Font = f9;
            Pos(cboTaxStatus, rFx, pad, rFw); cboTaxStatus.TabIndex = 3;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList; cboStatus.Font = f9; cboStatus.Name = "cboStatus";
            Pos(cboStatus, fx, pad + rh, fw); cboStatus.TabIndex = 5;
            cboPayrollType.DropDownStyle = ComboBoxStyle.DropDownList; cboPayrollType.Font = f9; cboPayrollType.Name = "cboPayrollType";
            Pos(cboPayrollType, rFx, pad + rh, rFw); cboPayrollType.TabIndex = 7;
            dtpHireDate.Font = f9; dtpHireDate.Format = DateTimePickerFormat.Short; dtpHireDate.Name = "dtpHireDate";
            Pos(dtpHireDate, fx, pad + rh * 2, fw); dtpHireDate.TabIndex = 9;
            txtBranch.Font = f9; Pos(txtBranch, rFx, pad + rh * 2, rFw); txtBranch.TabIndex = 11; txtBranch.Name = "txtBranch";

            int grpEH = pad + rh * 3 + ch + 10, grpETop = 56 + grpPH + 6;
            grpEmployment.Text = "Employment Details"; grpEmployment.Font = f9b;
            grpEmployment.Location = new System.Drawing.Point(10, grpETop); grpEmployment.Size = new System.Drawing.Size(597, grpEH);
            grpEmployment.Controls.AddRange(new System.Windows.Forms.Control[]{
                Lbl("Employee Type *",lx,pad), cboEmployeeType, Lbl("Tax Status *",rLx,pad,rLw), cboTaxStatus,
                Lbl("Employment Status *",lx,pad+rh), cboStatus, Lbl("Payroll Type",rLx,pad+rh,rLw), cboPayrollType,
                Lbl("Hire Date",lx,pad+rh*2), dtpHireDate, Lbl("Branch",rLx,pad+rh*2,rLw), txtBranch,
            });

            // ── grpComp ───────────────────────────────────────────────────
            nudSalary.DecimalPlaces = 2; nudSalary.Font = f9; nudSalary.ThousandsSeparator = true; nudSalary.Increment = 500;
            Pos(nudSalary, fx, pad, fw); nudSalary.TabIndex = 1; nudSalary.ValueChanged += nudSalary_ValueChanged;
            nudRatePerDay.DecimalPlaces = 2; nudRatePerDay.Font = f9; nudRatePerDay.ThousandsSeparator = true;
            Pos(nudRatePerDay, fx, pad + rh, fw); nudRatePerDay.TabIndex = 3;
            nudRatePerDay.ValueChanged += nudRatePerDay_ValueChanged;
            nudVL.DecimalPlaces = 2; nudVL.Font = f9; Pos(nudVL, fx, pad + rh * 2, fw); nudVL.TabIndex = 5;
            nudSL.DecimalPlaces = 2; nudSL.Font = f9; Pos(nudSL, rFx, pad + rh * 2, rFw); nudSL.TabIndex = 7;
            nudAllowance.DecimalPlaces = 2; nudAllowance.Font = f9; nudAllowance.ThousandsSeparator = true; nudAllowance.Name = "nudAllowance";
            Pos(nudAllowance, fx, pad + rh * 3, fw); nudAllowance.TabIndex = 9;
            nudLongevityPay.DecimalPlaces = 2; nudLongevityPay.Font = f9; nudLongevityPay.ThousandsSeparator = true; nudLongevityPay.Name = "nudLongevityPay";
            Pos(nudLongevityPay, rFx, pad + rh * 3, rFw); nudLongevityPay.TabIndex = 11;
            var f8b = new System.Drawing.Font("Segoe UI", 8.5F);
            chkHasSSS.Text = "SSS"; chkHasSSS.Font = f8b; chkHasSSS.Checked = true; chkHasSSS.Name = "chkHasSSS";
            chkHasSSS.Left = fx; chkHasSSS.Top = pad + rh * 4; chkHasSSS.Width = 60; chkHasSSS.Height = ch;
            chkHasPhilHealth.Text = "PhilHealth"; chkHasPhilHealth.Font = f8b; chkHasPhilHealth.Checked = true; chkHasPhilHealth.Name = "chkHasPhilHealth";
            chkHasPhilHealth.Left = fx + 65; chkHasPhilHealth.Top = pad + rh * 4; chkHasPhilHealth.Width = 95; chkHasPhilHealth.Height = ch;
            chkHasPagIBIG.Text = "Pag-IBIG"; chkHasPagIBIG.Font = f8b; chkHasPagIBIG.Checked = true; chkHasPagIBIG.Name = "chkHasPagIBIG";
            chkHasPagIBIG.Left = fx + 165; chkHasPagIBIG.Top = pad + rh * 4; chkHasPagIBIG.Width = 90; chkHasPagIBIG.Height = ch;

            nudPhilHealthDefault.Font = f9; nudPhilHealthDefault.DecimalPlaces = 2; nudPhilHealthDefault.Maximum = 100000; nudPhilHealthDefault.ThousandsSeparator = true;
            Pos(nudPhilHealthDefault, fx, pad + rh * 5, fw); nudPhilHealthDefault.Name = "nudPhilHealthDefault"; nudPhilHealthDefault.TabIndex = 20;
            nudPagIBIGDefault.Font = f9; nudPagIBIGDefault.DecimalPlaces = 2; nudPagIBIGDefault.Maximum = 100000; nudPagIBIGDefault.ThousandsSeparator = true;
            Pos(nudPagIBIGDefault, rFx, pad + rh * 5, rFw); nudPagIBIGDefault.Name = "nudPagIBIGDefault"; nudPagIBIGDefault.TabIndex = 21;

            int grpCH = pad + rh * 5 + ch + 10, grpCTop = grpETop + grpEH + 6;
            grpComp.Text = "Compensation & Leave Credits"; grpComp.Font = f9b;
            grpComp.Location = new System.Drawing.Point(10, grpCTop); grpComp.Size = new System.Drawing.Size(597, grpCH);
            grpComp.Controls.AddRange(new System.Windows.Forms.Control[]{
                Lbl("Monthly Salary *",lx,pad), nudSalary,
                Lbl("Rate Per Day",lx,pad+rh), nudRatePerDay,
                Lbl("VL Credits",lx,pad+rh*2), nudVL, Lbl("SL Credits",rLx,pad+rh*2,rLw), nudSL,
                Lbl("Daily Allow. Rate",lx,pad+rh*3), nudAllowance, Lbl("Longevity Pay",rLx,pad+rh*3,rLw), nudLongevityPay,
                Lbl("Gov. Benefits",lx,pad+rh*4), chkHasSSS, chkHasPhilHealth, chkHasPagIBIG,
                Lbl("PhilHealth Default",lx,pad+rh*5), nudPhilHealthDefault, Lbl("Pag-IBIG Default",rLx,pad+rh*5,rLw), nudPagIBIGDefault,
            });

            // ── grpRemarks ────────────────────────────────────────────────
            txtRemarks.Font = f9; txtRemarks.Multiline = true; txtRemarks.Name = "txtRemarks";
            txtRemarks.Location = new System.Drawing.Point(12, 18); txtRemarks.Size = new System.Drawing.Size(569, 44); txtRemarks.TabIndex = 1;
            int grpRTop = grpCTop + grpCH + 6;
            grpRemarks.Text = "Edit Remarks *  (required — reason for editing)"; grpRemarks.Font = f9b;
            grpRemarks.Location = new System.Drawing.Point(10, grpRTop); grpRemarks.Size = new System.Drawing.Size(597, 74);
            grpRemarks.Controls.Add(txtRemarks);

            // ── Buttons ───────────────────────────────────────────────────
            int btnTop = grpRTop + 74 + 8;
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69); btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = f9b; btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(372, btnTop); btnSave.Size = new System.Drawing.Size(130, 30);
            btnSave.Text = "Save Changes"; btnSave.Click += btnSave_Click;
            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69); btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = f9; btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(510, btnTop); btnCancel.Size = new System.Drawing.Size(97, 30);
            btnCancel.Text = "Cancel"; btnCancel.Click += btnCancel_Click;

            // ── Form ──────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(620, btnTop + 30 + 10);
            Controls.AddRange(new System.Windows.Forms.Control[] { pnlHeader, grpPersonal, grpEmployment, grpComp, grpRemarks, btnSave, btnCancel });
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent; Text = "Edit Employee"; Name = "FrmEditEmployee";

            foreach (var n in new[] { nudSalary, nudRatePerDay, nudVL, nudSL, nudAllowance, nudLongevityPay })
                ((System.ComponentModel.ISupportInitialize)n).EndInit();
            ResumeLayout(false);
        }

        private TextBox txtEmployeeNumber, txtFirstName, txtMiddleName, txtSurname, txtCompanyName, txtDepartment, txtPosition, txtRemarks;
        private System.Windows.Forms.TextBox txtBankAccount, txtBranch;
        private System.Windows.Forms.CheckBox chkHasSSS, chkHasPhilHealth, chkHasPagIBIG;
        private System.Windows.Forms.NumericUpDown nudPhilHealthDefault, nudPagIBIGDefault;
        private DateTimePicker dtpBirthDate, dtpHireDate;
        private ComboBox cboEmployeeType, cboTaxStatus, cboStatus, cboPayrollType;
        private NumericUpDown nudSalary, nudRatePerDay, nudVL, nudSL, nudAllowance, nudLongevityPay;
        private Button btnSave, btnCancel;
        private System.Windows.Forms.Panel pnlHeader; private System.Windows.Forms.Label lblHeader;
        private GroupBox grpPersonal, grpEmployment, grpComp, grpRemarks;
        private Label lblActive, lblEmpNo, lblFirst, lblMiddle, lblSurname, lblBirth, lblDept, lblPos;
        private Label lblType, lblTax, lblSal, lblRate, lblAutoCalc, lblVL, lblSL;
    }
}