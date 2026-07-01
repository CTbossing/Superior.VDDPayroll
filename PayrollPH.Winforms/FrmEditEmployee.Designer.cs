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
            this.lblEmpStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblPayrollType = new System.Windows.Forms.Label();
            this.cboPayrollType = new System.Windows.Forms.ComboBox();
            this.lblHireDate = new System.Windows.Forms.Label();
            this.dtpHireDate = new System.Windows.Forms.DateTimePicker();
            this.lblBranch = new System.Windows.Forms.Label();
            this.txtBranch = new System.Windows.Forms.TextBox();
            this.grpComp = new System.Windows.Forms.GroupBox();
            this.lblSal = new System.Windows.Forms.Label();
            this.nudSalary = new System.Windows.Forms.NumericUpDown();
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
            this.grpRemarks = new System.Windows.Forms.GroupBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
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
            this.grpRemarks.SuspendLayout();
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
            this.lblHeader.Size = new System.Drawing.Size(168, 21);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Edit Employee Details";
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
            this.lblEmpNo.Text = "Employee No.";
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
            this.lblFirst.Location = new System.Drawing.Point(12, 40);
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
            this.lblMiddle.Location = new System.Drawing.Point(368, 40);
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
            this.lblSurname.Location = new System.Drawing.Point(12, 62);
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
            this.lblBirth.Location = new System.Drawing.Point(12, 84);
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
            this.lblCompany.Location = new System.Drawing.Point(12, 106);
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
            this.lblDept.Location = new System.Drawing.Point(12, 128);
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
            this.lblPos.Location = new System.Drawing.Point(368, 128);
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
            this.lblBankAccount.Location = new System.Drawing.Point(12, 150);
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
            this.grpEmployment.Controls.Add(this.lblEmpStatus);
            this.grpEmployment.Controls.Add(this.cboStatus);
            this.grpEmployment.Controls.Add(this.lblPayrollType);
            this.grpEmployment.Controls.Add(this.cboPayrollType);
            this.grpEmployment.Controls.Add(this.lblHireDate);
            this.grpEmployment.Controls.Add(this.dtpHireDate);
            this.grpEmployment.Controls.Add(this.lblBranch);
            this.grpEmployment.Controls.Add(this.txtBranch);
            this.grpEmployment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEmployment.Location = new System.Drawing.Point(10, 242);
            this.grpEmployment.Name = "grpEmployment";
            this.grpEmployment.Size = new System.Drawing.Size(597, 114);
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
            // lblEmpStatus
            //
            this.lblEmpStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpStatus.Location = new System.Drawing.Point(12, 42);
            this.lblEmpStatus.Name = "lblEmpStatus";
            this.lblEmpStatus.Size = new System.Drawing.Size(145, 20);
            this.lblEmpStatus.TabIndex = 4;
            this.lblEmpStatus.Text = "Employment Status *";
            //
            // cboStatus
            //
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboStatus.Location = new System.Drawing.Point(160, 40);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(200, 23);
            this.cboStatus.TabIndex = 5;
            //
            // lblPayrollType
            //
            this.lblPayrollType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPayrollType.Location = new System.Drawing.Point(368, 42);
            this.lblPayrollType.Name = "lblPayrollType";
            this.lblPayrollType.Size = new System.Drawing.Size(100, 20);
            this.lblPayrollType.TabIndex = 6;
            this.lblPayrollType.Text = "Payroll Type";
            //
            // cboPayrollType
            //
            this.cboPayrollType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayrollType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboPayrollType.Location = new System.Drawing.Point(472, 40);
            this.cboPayrollType.Name = "cboPayrollType";
            this.cboPayrollType.Size = new System.Drawing.Size(115, 23);
            this.cboPayrollType.TabIndex = 7;
            //
            // lblHireDate
            //
            this.lblHireDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHireDate.Location = new System.Drawing.Point(12, 64);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.Size = new System.Drawing.Size(145, 20);
            this.lblHireDate.TabIndex = 8;
            this.lblHireDate.Text = "Hire Date";
            //
            // dtpHireDate
            //
            this.dtpHireDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpHireDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHireDate.Location = new System.Drawing.Point(160, 62);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new System.Drawing.Size(200, 23);
            this.dtpHireDate.TabIndex = 9;
            //
            // lblBranch
            //
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBranch.Location = new System.Drawing.Point(368, 64);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(100, 20);
            this.lblBranch.TabIndex = 10;
            this.lblBranch.Text = "Branch";
            //
            // txtBranch
            //
            this.txtBranch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBranch.Location = new System.Drawing.Point(472, 62);
            this.txtBranch.Name = "txtBranch";
            this.txtBranch.Size = new System.Drawing.Size(115, 20);
            this.txtBranch.TabIndex = 11;
            //
            // grpComp
            //
            this.grpComp.Controls.Add(this.lblSal);
            this.grpComp.Controls.Add(this.nudSalary);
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
            this.grpComp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpComp.Location = new System.Drawing.Point(10, 362);
            this.grpComp.Name = "grpComp";
            this.grpComp.Size = new System.Drawing.Size(597, 158);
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
            // lblRate
            //
            this.lblRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRate.Location = new System.Drawing.Point(12, 42);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(145, 20);
            this.lblRate.TabIndex = 2;
            this.lblRate.Text = "Rate Per Day";
            //
            // nudRatePerDay
            //
            this.nudRatePerDay.DecimalPlaces = 2;
            this.nudRatePerDay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudRatePerDay.Location = new System.Drawing.Point(160, 40);
            this.nudRatePerDay.Name = "nudRatePerDay";
            this.nudRatePerDay.Size = new System.Drawing.Size(200, 23);
            this.nudRatePerDay.TabIndex = 3;
            this.nudRatePerDay.ThousandsSeparator = true;
            this.nudRatePerDay.ValueChanged += new System.EventHandler(this.nudRatePerDay_ValueChanged);
            //
            // lblVL
            //
            this.lblVL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVL.Location = new System.Drawing.Point(12, 64);
            this.lblVL.Name = "lblVL";
            this.lblVL.Size = new System.Drawing.Size(145, 20);
            this.lblVL.TabIndex = 4;
            this.lblVL.Text = "VL Credits";
            //
            // nudVL
            //
            this.nudVL.DecimalPlaces = 2;
            this.nudVL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudVL.Location = new System.Drawing.Point(160, 62);
            this.nudVL.Name = "nudVL";
            this.nudVL.Size = new System.Drawing.Size(200, 23);
            this.nudVL.TabIndex = 5;
            //
            // lblSL
            //
            this.lblSL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSL.Location = new System.Drawing.Point(368, 64);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(100, 20);
            this.lblSL.TabIndex = 6;
            this.lblSL.Text = "SL Credits";
            //
            // nudSL
            //
            this.nudSL.DecimalPlaces = 2;
            this.nudSL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudSL.Location = new System.Drawing.Point(472, 62);
            this.nudSL.Name = "nudSL";
            this.nudSL.Size = new System.Drawing.Size(115, 23);
            this.nudSL.TabIndex = 7;
            //
            // lblAllow
            //
            this.lblAllow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAllow.Location = new System.Drawing.Point(12, 86);
            this.lblAllow.Name = "lblAllow";
            this.lblAllow.Size = new System.Drawing.Size(145, 20);
            this.lblAllow.TabIndex = 8;
            this.lblAllow.Text = "Daily Allow. Rate";
            //
            // nudAllowance
            //
            this.nudAllowance.DecimalPlaces = 2;
            this.nudAllowance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudAllowance.Location = new System.Drawing.Point(160, 84);
            this.nudAllowance.Name = "nudAllowance";
            this.nudAllowance.Size = new System.Drawing.Size(200, 23);
            this.nudAllowance.TabIndex = 9;
            this.nudAllowance.ThousandsSeparator = true;
            //
            // lblLongevity
            //
            this.lblLongevity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLongevity.Location = new System.Drawing.Point(368, 86);
            this.lblLongevity.Name = "lblLongevity";
            this.lblLongevity.Size = new System.Drawing.Size(100, 20);
            this.lblLongevity.TabIndex = 10;
            this.lblLongevity.Text = "Longevity Pay";
            //
            // nudLongevityPay
            //
            this.nudLongevityPay.DecimalPlaces = 2;
            this.nudLongevityPay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudLongevityPay.Location = new System.Drawing.Point(472, 84);
            this.nudLongevityPay.Name = "nudLongevityPay";
            this.nudLongevityPay.Size = new System.Drawing.Size(115, 23);
            this.nudLongevityPay.TabIndex = 11;
            this.nudLongevityPay.ThousandsSeparator = true;
            //
            // lblGovBenefits
            //
            this.lblGovBenefits.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGovBenefits.Location = new System.Drawing.Point(12, 108);
            this.lblGovBenefits.Name = "lblGovBenefits";
            this.lblGovBenefits.Size = new System.Drawing.Size(145, 20);
            this.lblGovBenefits.TabIndex = 12;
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
            this.chkHasSSS.TabIndex = 13;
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
            this.chkHasPhilHealth.TabIndex = 14;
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
            this.chkHasPagIBIG.TabIndex = 15;
            this.chkHasPagIBIG.Text = "Pag-IBIG";
            //
            // lblPhilHealthDef
            //
            this.lblPhilHealthDef.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhilHealthDef.Location = new System.Drawing.Point(12, 130);
            this.lblPhilHealthDef.Name = "lblPhilHealthDef";
            this.lblPhilHealthDef.Size = new System.Drawing.Size(145, 20);
            this.lblPhilHealthDef.TabIndex = 16;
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
            this.nudPhilHealthDefault.TabIndex = 17;
            this.nudPhilHealthDefault.ThousandsSeparator = true;
            //
            // lblPagIBIGDef
            //
            this.lblPagIBIGDef.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPagIBIGDef.Location = new System.Drawing.Point(368, 130);
            this.lblPagIBIGDef.Name = "lblPagIBIGDef";
            this.lblPagIBIGDef.Size = new System.Drawing.Size(100, 20);
            this.lblPagIBIGDef.TabIndex = 18;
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
            this.nudPagIBIGDefault.TabIndex = 19;
            this.nudPagIBIGDefault.ThousandsSeparator = true;
            //
            // grpRemarks
            //
            this.grpRemarks.Controls.Add(this.txtRemarks);
            this.grpRemarks.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpRemarks.Location = new System.Drawing.Point(10, 526);
            this.grpRemarks.Name = "grpRemarks";
            this.grpRemarks.Size = new System.Drawing.Size(597, 74);
            this.grpRemarks.TabIndex = 4;
            this.grpRemarks.TabStop = false;
            this.grpRemarks.Text = "Edit Remarks *  (required — reason for editing)";
            //
            // txtRemarks
            //
            this.txtRemarks.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRemarks.Location = new System.Drawing.Point(12, 18);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(569, 44);
            this.txtRemarks.TabIndex = 1;
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(372, 608);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 30);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save Changes";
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
            this.btnCancel.Location = new System.Drawing.Point(510, 608);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(97, 30);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // FrmEditEmployee
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 648);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpPersonal);
            this.Controls.Add(this.grpEmployment);
            this.Controls.Add(this.grpComp);
            this.Controls.Add(this.grpRemarks);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmEditEmployee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Employee";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpPersonal.ResumeLayout(false);
            this.grpPersonal.PerformLayout();
            this.grpEmployment.ResumeLayout(false);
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
            this.grpRemarks.ResumeLayout(false);
            this.grpRemarks.PerformLayout();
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
        private System.Windows.Forms.Label lblEmpStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblPayrollType;
        private System.Windows.Forms.ComboBox cboPayrollType;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.TextBox txtBranch;
        private System.Windows.Forms.GroupBox grpComp;
        private System.Windows.Forms.Label lblSal;
        private System.Windows.Forms.NumericUpDown nudSalary;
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
        private System.Windows.Forms.GroupBox grpRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
