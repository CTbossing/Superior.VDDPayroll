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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.grpPersonal = new System.Windows.Forms.GroupBox();
            this.lblEmpNo = new System.Windows.Forms.Label();
            this.txtEmployeeNumber = new System.Windows.Forms.TextBox();
            this.lblFirst = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddle = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblSurname = new System.Windows.Forms.Label();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblCompany = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lblDept = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblPos = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblBankAccount = new System.Windows.Forms.Label();
            this.txtBankAccount = new System.Windows.Forms.TextBox();
            this.grpEmployment = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboEmployeeType = new System.Windows.Forms.ComboBox();
            this.lblTax = new System.Windows.Forms.Label();
            this.cboTaxStatus = new System.Windows.Forms.ComboBox();
            this.lblPayrollType = new System.Windows.Forms.Label();
            this.cboPayrollType = new System.Windows.Forms.ComboBox();
            this.lblHireDate = new System.Windows.Forms.Label();
            this.dtpHireDate = new System.Windows.Forms.DateTimePicker();
            this.lblBranch = new System.Windows.Forms.Label();
            this.txtBranchCreate = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.grpComp = new System.Windows.Forms.GroupBox();
            this.lblSal = new System.Windows.Forms.Label();
            this.nudSalary = new System.Windows.Forms.NumericUpDown();
            this.lblAutoCalc = new System.Windows.Forms.Label();
            this.lblRate = new System.Windows.Forms.Label();
            this.nudRatePerDay = new System.Windows.Forms.NumericUpDown();
            this.lblVL = new System.Windows.Forms.Label();
            this.nudVL = new System.Windows.Forms.NumericUpDown();
            this.lblSL = new System.Windows.Forms.Label();
            this.nudSL = new System.Windows.Forms.NumericUpDown();
            this.lblAllow = new System.Windows.Forms.Label();
            this.nudAllowance = new System.Windows.Forms.NumericUpDown();
            this.lblLongevity = new System.Windows.Forms.Label();
            this.nudLongevityPay = new System.Windows.Forms.NumericUpDown();
            this.lblGovBenefits = new System.Windows.Forms.Label();
            this.chkHasSSS = new System.Windows.Forms.CheckBox();
            this.chkHasPhilHealth = new System.Windows.Forms.CheckBox();
            this.chkHasPagIBIG = new System.Windows.Forms.CheckBox();
            this.lblPhilHealthDef = new System.Windows.Forms.Label();
            this.nudPhilHealthDefault = new System.Windows.Forms.NumericUpDown();
            this.lblPagIBIGDef = new System.Windows.Forms.Label();
            this.nudPagIBIGDefault = new System.Windows.Forms.NumericUpDown();
            this.lblReq = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpPersonal.SuspendLayout();
            this.grpEmployment.SuspendLayout();
            this.grpComp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRatePerDay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAllowance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLongevityPay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhilHealthDefault)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPagIBIGDefault)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(620, 48);
            this.pnlHeader.TabIndex = 0;
            //
            // lblHeader
            //
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(14, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(166, 21);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Create New Employee";
            //
            // grpPersonal
            //
            this.grpPersonal.Controls.Add(this.lblEmpNo);
            this.grpPersonal.Controls.Add(this.txtEmployeeNumber);
            this.grpPersonal.Controls.Add(this.lblFirst);
            this.grpPersonal.Controls.Add(this.txtFirstName);
            this.grpPersonal.Controls.Add(this.lblMiddle);
            this.grpPersonal.Controls.Add(this.txtMiddleName);
            this.grpPersonal.Controls.Add(this.lblSurname);
            this.grpPersonal.Controls.Add(this.txtSurname);
            this.grpPersonal.Controls.Add(this.lblBirth);
            this.grpPersonal.Controls.Add(this.dtpBirthDate);
            this.grpPersonal.Controls.Add(this.lblCompany);
            this.grpPersonal.Controls.Add(this.txtCompanyName);
            this.grpPersonal.Controls.Add(this.lblDept);
            this.grpPersonal.Controls.Add(this.txtDepartment);
            this.grpPersonal.Controls.Add(this.lblPos);
            this.grpPersonal.Controls.Add(this.txtPosition);
            this.grpPersonal.Controls.Add(this.lblBankAccount);
            this.grpPersonal.Controls.Add(this.txtBankAccount);
            this.grpPersonal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPersonal.Location = new System.Drawing.Point(10, 56);
            this.grpPersonal.Name = "grpPersonal";
            this.grpPersonal.Size = new System.Drawing.Size(597, 180);
            this.grpPersonal.TabIndex = 1;
            this.grpPersonal.TabStop = false;
            this.grpPersonal.Text = "Personal Information";
            //
            // lblEmpNo
            //
            this.lblEmpNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpNo.Location = new System.Drawing.Point(12, 20);
            this.lblEmpNo.Name = "lblEmpNo";
            this.lblEmpNo.Size = new System.Drawing.Size(145, 20);
            this.lblEmpNo.TabIndex = 0;
            this.lblEmpNo.Text = "Employee No. *";
            //
            // txtEmployeeNumber
            //
            this.txtEmployeeNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtEmployeeNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmployeeNumber.Location = new System.Drawing.Point(160, 18);
            this.txtEmployeeNumber.Name = "txtEmployeeNumber";
            this.txtEmployeeNumber.Size = new System.Drawing.Size(200, 20);
            this.txtEmployeeNumber.TabIndex = 1;
            //
            // lblFirst
            //
            this.lblFirst.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFirst.Location = new System.Drawing.Point(12, 42);
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.Size = new System.Drawing.Size(145, 20);
            this.lblFirst.TabIndex = 2;
            this.lblFirst.Text = "First Name *";
            //
            // txtFirstName
            //
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFirstName.Location = new System.Drawing.Point(160, 40);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(200, 20);
            this.txtFirstName.TabIndex = 3;
            //
            // lblMiddle
            //
            this.lblMiddle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMiddle.Location = new System.Drawing.Point(368, 42);
            this.lblMiddle.Name = "lblMiddle";
            this.lblMiddle.Size = new System.Drawing.Size(100, 20);
            this.lblMiddle.TabIndex = 4;
            this.lblMiddle.Text = "Middle Name";
            //
            // txtMiddleName
            //
            this.txtMiddleName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMiddleName.Location = new System.Drawing.Point(472, 40);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(115, 20);
            this.txtMiddleName.TabIndex = 5;
            //
            // lblSurname
            //
            this.lblSurname.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSurname.Location = new System.Drawing.Point(12, 64);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(145, 20);
            this.lblSurname.TabIndex = 6;
            this.lblSurname.Text = "Surname *";
            //
            // txtSurname
            //
            this.txtSurname.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSurname.Location = new System.Drawing.Point(160, 62);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(200, 20);
            this.txtSurname.TabIndex = 7;
            //
            // lblBirth
            //
            this.lblBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBirth.Location = new System.Drawing.Point(12, 86);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(145, 20);
            this.lblBirth.TabIndex = 8;
            this.lblBirth.Text = "Birth Date";
            //
            // dtpBirthDate
            //
            this.dtpBirthDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(160, 84);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(200, 23);
            this.dtpBirthDate.TabIndex = 9;
            //
            // lblCompany
            //
            this.lblCompany.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompany.Location = new System.Drawing.Point(12, 108);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(145, 20);
            this.lblCompany.TabIndex = 10;
            this.lblCompany.Text = "Company Name";
            //
            // txtCompanyName
            //
            this.txtCompanyName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCompanyName.Location = new System.Drawing.Point(160, 106);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(200, 20);
            this.txtCompanyName.TabIndex = 11;
            //
            // lblDept
            //
            this.lblDept.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDept.Location = new System.Drawing.Point(12, 130);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(145, 20);
            this.lblDept.TabIndex = 12;
            this.lblDept.Text = "Department *";
            //
            // txtDepartment
            //
            this.txtDepartment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDepartment.Location = new System.Drawing.Point(160, 128);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(200, 20);
            this.txtDepartment.TabIndex = 13;
            //
            // lblPos
            //
            this.lblPos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPos.Location = new System.Drawing.Point(368, 130);
            this.lblPos.Name = "lblPos";
            this.lblPos.Size = new System.Drawing.Size(100, 20);
            this.lblPos.TabIndex = 14;
            this.lblPos.Text = "Position *";
            //
            // txtPosition
            //
            this.txtPosition.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPosition.Location = new System.Drawing.Point(472, 128);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(115, 20);
            this.txtPosition.TabIndex = 15;
            //
            // lblBankAccount
            //
            this.lblBankAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBankAccount.Location = new System.Drawing.Point(12, 152);
            this.lblBankAccount.Name = "lblBankAccount";
            this.lblBankAccount.Size = new System.Drawing.Size(145, 20);
            this.lblBankAccount.TabIndex = 16;
            this.lblBankAccount.Text = "Bank Account";
            //
            // txtBankAccount
            //
            this.txtBankAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBankAccount.Location = new System.Drawing.Point(160, 150);
            this.txtBankAccount.Name = "txtBankAccount";
            this.txtBankAccount.Size = new System.Drawing.Size(200, 20);
            this.txtBankAccount.TabIndex = 17;
            //
            // grpEmployment
            //
            this.grpEmployment.Controls.Add(this.lblType);
            this.grpEmployment.Controls.Add(this.cboEmployeeType);
            this.grpEmployment.Controls.Add(this.lblTax);
            this.grpEmployment.Controls.Add(this.cboTaxStatus);
            this.grpEmployment.Controls.Add(this.lblPayrollType);
            this.grpEmployment.Controls.Add(this.cboPayrollType);
            this.grpEmployment.Controls.Add(this.lblHireDate);
            this.grpEmployment.Controls.Add(this.dtpHireDate);
            this.grpEmployment.Controls.Add(this.lblBranch);
            this.grpEmployment.Controls.Add(this.txtBranchCreate);
            this.grpEmployment.Controls.Add(this.lblNote);
            this.grpEmployment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEmployment.Location = new System.Drawing.Point(10, 242);
            this.grpEmployment.Name = "grpEmployment";
            this.grpEmployment.Size = new System.Drawing.Size(597, 110);
            this.grpEmployment.TabIndex = 2;
            this.grpEmployment.TabStop = false;
            this.grpEmployment.Text = "Employment Details";
            //
            // lblType
            //
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblType.Location = new System.Drawing.Point(12, 20);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(145, 20);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Employee Type *";
            //
            // cboEmployeeType
            //
            this.cboEmployeeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmployeeType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboEmployeeType.Location = new System.Drawing.Point(160, 18);
            this.cboEmployeeType.Name = "cboEmployeeType";
            this.cboEmployeeType.Size = new System.Drawing.Size(200, 23);
            this.cboEmployeeType.TabIndex = 1;
            //
            // lblTax
            //
            this.lblTax.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTax.Location = new System.Drawing.Point(368, 20);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(100, 20);
            this.lblTax.TabIndex = 2;
            this.lblTax.Text = "Tax Status *";
            //
            // cboTaxStatus
            //
            this.cboTaxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTaxStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTaxStatus.Location = new System.Drawing.Point(472, 18);
            this.cboTaxStatus.Name = "cboTaxStatus";
            this.cboTaxStatus.Size = new System.Drawing.Size(115, 23);
            this.cboTaxStatus.TabIndex = 3;
            //
            // lblPayrollType
            //
            this.lblPayrollType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPayrollType.Location = new System.Drawing.Point(12, 42);
            this.lblPayrollType.Name = "lblPayrollType";
            this.lblPayrollType.Size = new System.Drawing.Size(145, 20);
            this.lblPayrollType.TabIndex = 4;
            this.lblPayrollType.Text = "Payroll Type *";
            //
            // cboPayrollType
            //
            this.cboPayrollType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayrollType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboPayrollType.Location = new System.Drawing.Point(160, 40);
            this.cboPayrollType.Name = "cboPayrollType";
            this.cboPayrollType.Size = new System.Drawing.Size(200, 23);
            this.cboPayrollType.TabIndex = 5;
            //
            // lblHireDate
            //
            this.lblHireDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHireDate.Location = new System.Drawing.Point(368, 42);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.Size = new System.Drawing.Size(100, 20);
            this.lblHireDate.TabIndex = 6;
            this.lblHireDate.Text = "Hire Date *";
            //
            // dtpHireDate
            //
            this.dtpHireDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpHireDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHireDate.Location = new System.Drawing.Point(472, 40);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new System.Drawing.Size(115, 23);
            this.dtpHireDate.TabIndex = 7;
            //
            // lblBranch
            //
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBranch.Location = new System.Drawing.Point(12, 64);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(145, 20);
            this.lblBranch.TabIndex = 8;
            this.lblBranch.Text = "Branch";
            //
            // txtBranchCreate
            //
            this.txtBranchCreate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBranchCreate.Location = new System.Drawing.Point(160, 62);
            this.txtBranchCreate.Name = "txtBranchCreate";
            this.txtBranchCreate.Size = new System.Drawing.Size(200, 20);
            this.txtBranchCreate.TabIndex = 9;
            //
            // lblNote
            //
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.Gray;
            this.lblNote.Location = new System.Drawing.Point(12, 86);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(560, 16);
            this.lblNote.TabIndex = 10;
            this.lblNote.Text = "Status defaults to Active. Longevity pay activates after 2 years of employment.";
            //
            // grpComp
            //
            this.grpComp.Controls.Add(this.lblSal);
            this.grpComp.Controls.Add(this.nudSalary);
            this.grpComp.Controls.Add(this.lblAutoCalc);
            this.grpComp.Controls.Add(this.lblRate);
            this.grpComp.Controls.Add(this.nudRatePerDay);
            this.grpComp.Controls.Add(this.lblVL);
            this.grpComp.Controls.Add(this.nudVL);
            this.grpComp.Controls.Add(this.lblSL);
            this.grpComp.Controls.Add(this.nudSL);
            this.grpComp.Controls.Add(this.lblAllow);
            this.grpComp.Controls.Add(this.nudAllowance);
            this.grpComp.Controls.Add(this.lblLongevity);
            this.grpComp.Controls.Add(this.nudLongevityPay);
            this.grpComp.Controls.Add(this.lblGovBenefits);
            this.grpComp.Controls.Add(this.chkHasSSS);
            this.grpComp.Controls.Add(this.chkHasPhilHealth);
            this.grpComp.Controls.Add(this.chkHasPagIBIG);
            this.grpComp.Controls.Add(this.lblPhilHealthDef);
            this.grpComp.Controls.Add(this.nudPhilHealthDefault);
            this.grpComp.Controls.Add(this.lblPagIBIGDef);
            this.grpComp.Controls.Add(this.nudPagIBIGDefault);
            this.grpComp.Controls.Add(this.lblReq);
            this.grpComp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpComp.Location = new System.Drawing.Point(10, 358);
            this.grpComp.Name = "grpComp";
            this.grpComp.Size = new System.Drawing.Size(597, 176);
            this.grpComp.TabIndex = 3;
            this.grpComp.TabStop = false;
            this.grpComp.Text = "Compensation & Leave Credits";
            //
            // lblSal
            //
            this.lblSal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSal.Location = new System.Drawing.Point(12, 20);
            this.lblSal.Name = "lblSal";
            this.lblSal.Size = new System.Drawing.Size(145, 20);
            this.lblSal.TabIndex = 0;
            this.lblSal.Text = "Monthly Salary *";
            //
            // nudSalary
            //
            this.nudSalary.DecimalPlaces = 2;
            this.nudSalary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudSalary.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudSalary.Location = new System.Drawing.Point(160, 18);
            this.nudSalary.Name = "nudSalary";
            this.nudSalary.Size = new System.Drawing.Size(200, 23);
            this.nudSalary.TabIndex = 1;
            this.nudSalary.ThousandsSeparator = true;
            this.nudSalary.ValueChanged += new System.EventHandler(this.nudSalary_ValueChanged);
            //
            // lblAutoCalc
            //
            this.lblAutoCalc.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblAutoCalc.ForeColor = System.Drawing.Color.Gray;
            this.lblAutoCalc.Location = new System.Drawing.Point(364, 21);
            this.lblAutoCalc.Name = "lblAutoCalc";
            this.lblAutoCalc.Size = new System.Drawing.Size(90, 20);
            this.lblAutoCalc.TabIndex = 2;
            this.lblAutoCalc.Text = "(auto ÷22)";
            //
            // lblRate
            //
            this.lblRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRate.Location = new System.Drawing.Point(12, 42);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(145, 20);
            this.lblRate.TabIndex = 3;
            this.lblRate.Text = "Rate Per Day *";
            //
            // nudRatePerDay
            //
            this.nudRatePerDay.DecimalPlaces = 2;
            this.nudRatePerDay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudRatePerDay.Location = new System.Drawing.Point(160, 40);
            this.nudRatePerDay.Name = "nudRatePerDay";
            this.nudRatePerDay.Size = new System.Drawing.Size(200, 23);
            this.nudRatePerDay.TabIndex = 4;
            this.nudRatePerDay.ThousandsSeparator = true;
            //
            // lblVL
            //
            this.lblVL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVL.Location = new System.Drawing.Point(12, 64);
            this.lblVL.Name = "lblVL";
            this.lblVL.Size = new System.Drawing.Size(145, 20);
            this.lblVL.TabIndex = 5;
            this.lblVL.Text = "VL Credits";
            //
            // nudVL
            //
            this.nudVL.DecimalPlaces = 2;
            this.nudVL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudVL.Location = new System.Drawing.Point(160, 62);
            this.nudVL.Name = "nudVL";
            this.nudVL.Size = new System.Drawing.Size(200, 23);
            this.nudVL.TabIndex = 6;
            //
            // lblSL
            //
            this.lblSL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSL.Location = new System.Drawing.Point(368, 64);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(100, 20);
            this.lblSL.TabIndex = 7;
            this.lblSL.Text = "SL Credits";
            //
            // nudSL
            //
            this.nudSL.DecimalPlaces = 2;
            this.nudSL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudSL.Location = new System.Drawing.Point(472, 62);
            this.nudSL.Name = "nudSL";
            this.nudSL.Size = new System.Drawing.Size(115, 23);
            this.nudSL.TabIndex = 8;
            //
            // lblAllow
            //
            this.lblAllow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAllow.Location = new System.Drawing.Point(12, 86);
            this.lblAllow.Name = "lblAllow";
            this.lblAllow.Size = new System.Drawing.Size(145, 20);
            this.lblAllow.TabIndex = 9;
            this.lblAllow.Text = "Daily Allow. Rate";
            //
            // nudAllowance
            //
            this.nudAllowance.DecimalPlaces = 2;
            this.nudAllowance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudAllowance.Location = new System.Drawing.Point(160, 84);
            this.nudAllowance.Name = "nudAllowance";
            this.nudAllowance.Size = new System.Drawing.Size(200, 23);
            this.nudAllowance.TabIndex = 10;
            this.nudAllowance.ThousandsSeparator = true;
            //
            // lblLongevity
            //
            this.lblLongevity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLongevity.Location = new System.Drawing.Point(368, 86);
            this.lblLongevity.Name = "lblLongevity";
            this.lblLongevity.Size = new System.Drawing.Size(100, 20);
            this.lblLongevity.TabIndex = 11;
            this.lblLongevity.Text = "Longevity Pay";
            //
            // nudLongevityPay
            //
            this.nudLongevityPay.DecimalPlaces = 2;
            this.nudLongevityPay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudLongevityPay.Location = new System.Drawing.Point(472, 84);
            this.nudLongevityPay.Name = "nudLongevityPay";
            this.nudLongevityPay.Size = new System.Drawing.Size(115, 23);
            this.nudLongevityPay.TabIndex = 12;
            this.nudLongevityPay.ThousandsSeparator = true;
            //
            // lblGovBenefits
            //
            this.lblGovBenefits.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGovBenefits.Location = new System.Drawing.Point(12, 108);
            this.lblGovBenefits.Name = "lblGovBenefits";
            this.lblGovBenefits.Size = new System.Drawing.Size(145, 20);
            this.lblGovBenefits.TabIndex = 13;
            this.lblGovBenefits.Text = "Gov. Benefits";
            //
            // chkHasSSS
            //
            this.chkHasSSS.Checked = true;
            this.chkHasSSS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHasSSS.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkHasSSS.Location = new System.Drawing.Point(160, 106);
            this.chkHasSSS.Name = "chkHasSSS";
            this.chkHasSSS.Size = new System.Drawing.Size(60, 20);
            this.chkHasSSS.TabIndex = 14;
            this.chkHasSSS.Text = "SSS";
            //
            // chkHasPhilHealth
            //
            this.chkHasPhilHealth.Checked = true;
            this.chkHasPhilHealth.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHasPhilHealth.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkHasPhilHealth.Location = new System.Drawing.Point(225, 106);
            this.chkHasPhilHealth.Name = "chkHasPhilHealth";
            this.chkHasPhilHealth.Size = new System.Drawing.Size(95, 20);
            this.chkHasPhilHealth.TabIndex = 15;
            this.chkHasPhilHealth.Text = "PhilHealth";
            //
            // chkHasPagIBIG
            //
            this.chkHasPagIBIG.Checked = true;
            this.chkHasPagIBIG.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHasPagIBIG.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkHasPagIBIG.Location = new System.Drawing.Point(325, 106);
            this.chkHasPagIBIG.Name = "chkHasPagIBIG";
            this.chkHasPagIBIG.Size = new System.Drawing.Size(90, 20);
            this.chkHasPagIBIG.TabIndex = 16;
            this.chkHasPagIBIG.Text = "Pag-IBIG";
            //
            // lblPhilHealthDef
            //
            this.lblPhilHealthDef.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhilHealthDef.Location = new System.Drawing.Point(12, 130);
            this.lblPhilHealthDef.Name = "lblPhilHealthDef";
            this.lblPhilHealthDef.Size = new System.Drawing.Size(145, 20);
            this.lblPhilHealthDef.TabIndex = 17;
            this.lblPhilHealthDef.Text = "PhilHealth Default";
            //
            // nudPhilHealthDefault
            //
            this.nudPhilHealthDefault.DecimalPlaces = 2;
            this.nudPhilHealthDefault.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudPhilHealthDefault.Location = new System.Drawing.Point(160, 128);
            this.nudPhilHealthDefault.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudPhilHealthDefault.Name = "nudPhilHealthDefault";
            this.nudPhilHealthDefault.Size = new System.Drawing.Size(200, 23);
            this.nudPhilHealthDefault.TabIndex = 18;
            this.nudPhilHealthDefault.ThousandsSeparator = true;
            //
            // lblPagIBIGDef
            //
            this.lblPagIBIGDef.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPagIBIGDef.Location = new System.Drawing.Point(368, 130);
            this.lblPagIBIGDef.Name = "lblPagIBIGDef";
            this.lblPagIBIGDef.Size = new System.Drawing.Size(100, 20);
            this.lblPagIBIGDef.TabIndex = 19;
            this.lblPagIBIGDef.Text = "Pag-IBIG Default";
            //
            // nudPagIBIGDefault
            //
            this.nudPagIBIGDefault.DecimalPlaces = 2;
            this.nudPagIBIGDefault.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudPagIBIGDefault.Location = new System.Drawing.Point(472, 128);
            this.nudPagIBIGDefault.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudPagIBIGDefault.Name = "nudPagIBIGDefault";
            this.nudPagIBIGDefault.Size = new System.Drawing.Size(115, 23);
            this.nudPagIBIGDefault.TabIndex = 20;
            this.nudPagIBIGDefault.ThousandsSeparator = true;
            //
            // lblReq
            //
            this.lblReq.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblReq.ForeColor = System.Drawing.Color.Gray;
            this.lblReq.Location = new System.Drawing.Point(12, 152);
            this.lblReq.Name = "lblReq";
            this.lblReq.Size = new System.Drawing.Size(560, 16);
            this.lblReq.TabIndex = 21;
            this.lblReq.Text = "* Required  |  Rate Per Day auto-calculated from Monthly Salary ÷ 22";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(372, 542);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 30);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save Employee";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(510, 542);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(97, 30);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // FrmCreateEmployee
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 582);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpPersonal);
            this.Controls.Add(this.grpEmployment);
            this.Controls.Add(this.grpComp);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmCreateEmployee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create Employee";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpPersonal.ResumeLayout(false);
            this.grpPersonal.PerformLayout();
            this.grpEmployment.ResumeLayout(false);
            this.grpEmployment.PerformLayout();
            this.grpComp.ResumeLayout(false);
            this.grpComp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRatePerDay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAllowance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLongevityPay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhilHealthDefault)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPagIBIGDefault)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox grpPersonal;
        private System.Windows.Forms.Label lblEmpNo;
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.Label lblFirst;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddle;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblPos;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblBankAccount;
        private System.Windows.Forms.TextBox txtBankAccount;
        private System.Windows.Forms.GroupBox grpEmployment;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboEmployeeType;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.ComboBox cboTaxStatus;
        private System.Windows.Forms.Label lblPayrollType;
        private System.Windows.Forms.ComboBox cboPayrollType;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.TextBox txtBranchCreate;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.GroupBox grpComp;
        private System.Windows.Forms.Label lblSal;
        private System.Windows.Forms.NumericUpDown nudSalary;
        private System.Windows.Forms.Label lblAutoCalc;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.NumericUpDown nudRatePerDay;
        private System.Windows.Forms.Label lblVL;
        private System.Windows.Forms.NumericUpDown nudVL;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.NumericUpDown nudSL;
        private System.Windows.Forms.Label lblAllow;
        private System.Windows.Forms.NumericUpDown nudAllowance;
        private System.Windows.Forms.Label lblLongevity;
        private System.Windows.Forms.NumericUpDown nudLongevityPay;
        private System.Windows.Forms.Label lblGovBenefits;
        private System.Windows.Forms.CheckBox chkHasSSS;
        private System.Windows.Forms.CheckBox chkHasPhilHealth;
        private System.Windows.Forms.CheckBox chkHasPagIBIG;
        private System.Windows.Forms.Label lblPhilHealthDef;
        private System.Windows.Forms.NumericUpDown nudPhilHealthDefault;
        private System.Windows.Forms.Label lblPagIBIGDef;
        private System.Windows.Forms.NumericUpDown nudPagIBIGDefault;
        private System.Windows.Forms.Label lblReq;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
