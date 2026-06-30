namespace PayrollPH.Winforms
{
    partial class FrmCreateEmployee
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
            cboPayrollType = new ComboBox();
            dtpHireDate = new DateTimePicker();
            nudSalary = new NumericUpDown();
            nudRatePerDay = new NumericUpDown();
            nudVL = new NumericUpDown();
            nudSL = new NumericUpDown();
            nudAllowance = new NumericUpDown();
            nudLongevityPay = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            pnlHeader = new Panel();
            lblHeader = new Label();
            grpPersonal = new GroupBox();
            grpEmployment = new GroupBox();
            grpComp = new GroupBox();
            txtCompanyName = new TextBox();
            txtBankAccount = new TextBox(); txtBranchCreate = new TextBox();
            chkHasSSS = new CheckBox(); chkHasPhilHealth = new CheckBox(); chkHasPagIBIG = new CheckBox();
            nudPhilHealthDefault = new NumericUpDown(); nudPagIBIGDefault = new NumericUpDown();

            foreach (var n in new[] { nudSalary, nudRatePerDay, nudVL, nudSL, nudAllowance, nudLongevityPay })
                ((System.ComponentModel.ISupportInitialize)n).BeginInit();
            SuspendLayout();

            var f9 = new System.Drawing.Font("Segoe UI", 9F);
            var f9b = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            var f8i = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            var clrGray = System.Drawing.Color.Gray;

            // Layout constants — compact: ch=20 control height, rh=22 row step
            int lx = 12, lw = 145, fx = 160, fw = 200, rLx = 368, rLw = 100, rFx = 472, rFw = 115;
            int ch = 20, rh = 22, pad = 18;

            System.Windows.Forms.Control Lbl(string t, int x, int y, int w = 145) =>
                new Label { Text = t, Left = x, Top = y + 2, Width = w, Height = ch, Font = f9, AutoSize = false };
            System.Windows.Forms.Control Fld(System.Windows.Forms.Control c, int x, int y, int w)
            {
                c.Left = x; c.Top = y; c.Width = w; c.Height = ch; return c;
            }

            // ── Header ────────────────────────────────────────────────────
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Size = new System.Drawing.Size(620, 48);
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            lblHeader.Location = new System.Drawing.Point(14, 12);
            lblHeader.Text = "Create New Employee";
            pnlHeader.Controls.Add(lblHeader);

            // ── grpPersonal (5 rows) ──────────────────────────────────────
            int y = pad;
            txtEmployeeNumber.Font = f9; txtEmployeeNumber.CharacterCasing = CharacterCasing.Upper;
            Fld(txtEmployeeNumber, fx, y, fw); txtEmployeeNumber.TabIndex = 1;

            y += rh;
            Fld(txtFirstName, fx, y, fw); txtFirstName.Font = f9; txtFirstName.TabIndex = 3;
            Fld(txtMiddleName, rFx, y, rFw); txtMiddleName.Font = f9; txtMiddleName.TabIndex = 5;

            y += rh;
            Fld(txtSurname, fx, y, fw); txtSurname.Font = f9; txtSurname.TabIndex = 7;

            y += rh;
            dtpBirthDate.Font = f9; dtpBirthDate.Format = DateTimePickerFormat.Short;
            Fld(dtpBirthDate, fx, y, fw); dtpBirthDate.TabIndex = 9;

            y += rh;
            txtCompanyName.Font = f9; Fld(txtCompanyName, fx, y, fw); txtCompanyName.TabIndex = 10;

            y += rh;
            Fld(txtDepartment, fx, y, fw); txtDepartment.Font = f9; txtDepartment.TabIndex = 11;
            Fld(txtPosition, rFx, y, rFw); txtPosition.Font = f9; txtPosition.TabIndex = 13;

            y += rh;
            txtBankAccount.Font = f9; Fld(txtBankAccount, fx, y, fw); txtBankAccount.TabIndex = 15; txtBankAccount.Name = "txtBankAccount";

            int r0 = pad, grpPH = pad + rh * 6 + ch + 10;
            grpPersonal.Text = "Personal Information"; grpPersonal.Font = f9b;
            grpPersonal.Location = new System.Drawing.Point(10, 56);
            grpPersonal.Size = new System.Drawing.Size(597, grpPH);
            grpPersonal.Controls.AddRange(new System.Windows.Forms.Control[] {
                Lbl("Employee No. *",lx,r0), txtEmployeeNumber,
                Lbl("First Name *",lx,r0+rh), txtFirstName,
                Lbl("Middle Name",rLx,r0+rh,rLw), txtMiddleName,
                Lbl("Surname *",lx,r0+rh*2), txtSurname,
                Lbl("Birth Date",lx,r0+rh*3), dtpBirthDate,
                Lbl("Company Name",lx,r0+rh*4), txtCompanyName,
                Lbl("Department *",lx,r0+rh*5), txtDepartment,
                Lbl("Position *",rLx,r0+rh*5,rLw), txtPosition,
                Lbl("Bank Account",lx,r0+rh*6), txtBankAccount,
            });

            // ── grpEmployment (2 rows) ────────────────────────────────────
            y = pad;
            cboEmployeeType.DropDownStyle = ComboBoxStyle.DropDownList; cboEmployeeType.Font = f9;
            Fld(cboEmployeeType, fx, y, fw); cboEmployeeType.TabIndex = 1;
            cboTaxStatus.DropDownStyle = ComboBoxStyle.DropDownList; cboTaxStatus.Font = f9;
            Fld(cboTaxStatus, rFx, y, rFw); cboTaxStatus.TabIndex = 3;

            y += rh;
            cboPayrollType.DropDownStyle = ComboBoxStyle.DropDownList; cboPayrollType.Font = f9; cboPayrollType.Name = "cboPayrollType";
            Fld(cboPayrollType, fx, y, fw); cboPayrollType.TabIndex = 5;
            dtpHireDate.Font = f9; dtpHireDate.Format = DateTimePickerFormat.Short; dtpHireDate.Name = "dtpHireDate";
            Fld(dtpHireDate, rFx, y, rFw); dtpHireDate.TabIndex = 7;

            y += rh;
            txtBranchCreate.Font = f9; Fld(txtBranchCreate, fx, y, fw); txtBranchCreate.TabIndex = 8; txtBranchCreate.Name = "txtBranchCreate";

            y += rh;
            var lblNote2 = new Label
            {
                Text = "Status defaults to Active. Longevity pay activates after 2 years of employment.",
                Left = lx,
                Top = y + 2,
                Width = 560,
                Height = 16,
                Font = f8i,
                ForeColor = clrGray,
                AutoSize = false
            };

            int r1 = pad, grpEH = pad + rh * 3 + 16 + 10;
            int grpETop = 56 + grpPH + 6;
            grpEmployment.Text = "Employment Details"; grpEmployment.Font = f9b;
            grpEmployment.Location = new System.Drawing.Point(10, grpETop);
            grpEmployment.Size = new System.Drawing.Size(597, grpEH);
            grpEmployment.Controls.AddRange(new System.Windows.Forms.Control[] {
                Lbl("Employee Type *",lx,r1), cboEmployeeType,
                Lbl("Tax Status *",rLx,r1,rLw), cboTaxStatus,
                Lbl("Payroll Type *",lx,r1+rh), cboPayrollType,
                Lbl("Hire Date *",rLx,r1+rh,rLw), dtpHireDate,
                Lbl("Branch",lx,r1+rh*2), txtBranchCreate,
                lblNote2,
            });

            // ── grpComp (4 rows) ──────────────────────────────────────────
            y = pad;
            nudSalary.DecimalPlaces = 2; nudSalary.Font = f9; nudSalary.ThousandsSeparator = true; nudSalary.Increment = 500;
            Fld(nudSalary, fx, y, fw); nudSalary.TabIndex = 1; nudSalary.ValueChanged += nudSalary_ValueChanged;
            var lblAutoC = new Label { Text = "(auto ÷22)", Left = fx + fw + 4, Top = y + 3, Width = 90, Font = f8i, ForeColor = clrGray, AutoSize = false };

            y += rh;
            nudRatePerDay.DecimalPlaces = 2; nudRatePerDay.Font = f9; nudRatePerDay.ThousandsSeparator = true;
            Fld(nudRatePerDay, fx, y, fw); nudRatePerDay.TabIndex = 3;

            y += rh;
            nudVL.DecimalPlaces = 2; nudVL.Font = f9; Fld(nudVL, fx, y, fw); nudVL.TabIndex = 5;
            nudSL.DecimalPlaces = 2; nudSL.Font = f9; Fld(nudSL, rFx, y, rFw); nudSL.TabIndex = 7;

            y += rh;
            nudAllowance.DecimalPlaces = 2; nudAllowance.Font = f9; nudAllowance.ThousandsSeparator = true; nudAllowance.Name = "nudAllowance";
            Fld(nudAllowance, fx, y, fw); nudAllowance.TabIndex = 9;
            nudLongevityPay.DecimalPlaces = 2; nudLongevityPay.Font = f9; nudLongevityPay.ThousandsSeparator = true; nudLongevityPay.Name = "nudLongevityPay";
            Fld(nudLongevityPay, rFx, y, rFw); nudLongevityPay.TabIndex = 11;

            y += rh;
            var f8cc = new System.Drawing.Font("Segoe UI", 8.5F);
            chkHasSSS.Text = "SSS"; chkHasSSS.Font = f8cc; chkHasSSS.Checked = true; chkHasSSS.Name = "chkHasSSS";
            chkHasSSS.Left = fx; chkHasSSS.Top = y; chkHasSSS.Width = 60; chkHasSSS.Height = ch;
            chkHasPhilHealth.Text = "PhilHealth"; chkHasPhilHealth.Font = f8cc; chkHasPhilHealth.Checked = true; chkHasPhilHealth.Name = "chkHasPhilHealth";
            chkHasPhilHealth.Left = fx + 65; chkHasPhilHealth.Top = y; chkHasPhilHealth.Width = 95; chkHasPhilHealth.Height = ch;
            chkHasPagIBIG.Text = "Pag-IBIG"; chkHasPagIBIG.Font = f8cc; chkHasPagIBIG.Checked = true; chkHasPagIBIG.Name = "chkHasPagIBIG";
            chkHasPagIBIG.Left = fx + 165; chkHasPagIBIG.Top = y; chkHasPagIBIG.Width = 90; chkHasPagIBIG.Height = ch;

            y += rh;
            nudPhilHealthDefault.Font = f9; nudPhilHealthDefault.DecimalPlaces = 2; nudPhilHealthDefault.Maximum = 100000; nudPhilHealthDefault.ThousandsSeparator = true;
            Fld(nudPhilHealthDefault, fx, y, fw); nudPhilHealthDefault.Name = "nudPhilHealthDefault"; nudPhilHealthDefault.TabIndex = 20;
            nudPagIBIGDefault.Font = f9; nudPagIBIGDefault.DecimalPlaces = 2; nudPagIBIGDefault.Maximum = 100000; nudPagIBIGDefault.ThousandsSeparator = true;
            Fld(nudPagIBIGDefault, rFx, y, rFw); nudPagIBIGDefault.Name = "nudPagIBIGDefault"; nudPagIBIGDefault.TabIndex = 21;

            y += rh;
            var lblReq2 = new Label
            {
                Text = "* Required  |  Rate Per Day auto-calculated from Monthly Salary ÷ 22",
                Left = lx,
                Top = y + 2,
                Width = 560,
                Height = 16,
                Font = f8i,
                ForeColor = clrGray,
                AutoSize = false
            };

            int r2 = pad, grpCH = pad + rh * 6 + 16 + 10;
            int grpCTop = grpETop + grpEH + 6;
            grpComp.Text = "Compensation & Leave Credits"; grpComp.Font = f9b;
            grpComp.Location = new System.Drawing.Point(10, grpCTop);
            grpComp.Size = new System.Drawing.Size(597, grpCH);
            grpComp.Controls.AddRange(new System.Windows.Forms.Control[] {
                Lbl("Monthly Salary *",lx,r2), nudSalary, lblAutoC,
                Lbl("Rate Per Day *",lx,r2+rh), nudRatePerDay,
                Lbl("VL Credits",lx,r2+rh*2), nudVL,
                Lbl("SL Credits",rLx,r2+rh*2,rLw), nudSL,
                Lbl("Daily Allow. Rate",lx,r2+rh*3), nudAllowance,
                Lbl("Longevity Pay",rLx,r2+rh*3,rLw), nudLongevityPay,
                Lbl("Gov. Benefits",lx,r2+rh*4), chkHasSSS, chkHasPhilHealth, chkHasPagIBIG,
                Lbl("PhilHealth Default",lx,r2+rh*5), nudPhilHealthDefault, Lbl("Pag-IBIG Default",rLx,r2+rh*5,rLw), nudPagIBIGDefault,
                lblReq2,
            });

            // ── Buttons ───────────────────────────────────────────────────
            int btnTop = grpCTop + grpCH + 8;
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = f9b; btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(372, btnTop); btnSave.Size = new System.Drawing.Size(130, 30);
            btnSave.Text = "Save Employee"; btnSave.Click += btnSave_Click;

            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = f9; btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(510, btnTop); btnCancel.Size = new System.Drawing.Size(97, 30);
            btnCancel.Text = "Cancel"; btnCancel.Click += btnCancel_Click;

            // ── Form ──────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(620, btnTop + 30 + 10);
            Controls.AddRange(new System.Windows.Forms.Control[] { pnlHeader, grpPersonal, grpEmployment, grpComp, btnSave, btnCancel });
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent; Text = "Create Employee"; Name = "FrmCreateEmployee";

            foreach (var n in new[] { nudSalary, nudRatePerDay, nudVL, nudSL, nudAllowance, nudLongevityPay })
                ((System.ComponentModel.ISupportInitialize)n).EndInit();
            ResumeLayout(false);
        }

        private TextBox txtEmployeeNumber, txtFirstName, txtMiddleName, txtSurname, txtCompanyName, txtDepartment, txtPosition, txtBankAccount, txtBranchCreate;
        private DateTimePicker dtpBirthDate, dtpHireDate;
        private ComboBox cboEmployeeType, cboTaxStatus, cboPayrollType;
        private NumericUpDown nudSalary, nudRatePerDay, nudVL, nudSL, nudAllowance, nudLongevityPay;
        private Button btnSave, btnCancel;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private GroupBox grpPersonal, grpEmployment, grpComp;
        private CheckBox chkHasSSS, chkHasPhilHealth, chkHasPagIBIG;
        private NumericUpDown nudPhilHealthDefault, nudPagIBIGDefault;
        private Label lblEmpNo, lblFirst, lblMiddle, lblSurname, lblBirth, lblDept, lblPos;
        private Label lblType, lblTax, lblNote, lblSal, lblRate, lblAutoCalc, lblVL, lblSL, lblReq;
    }
}