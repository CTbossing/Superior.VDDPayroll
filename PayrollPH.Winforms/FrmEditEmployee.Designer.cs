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
            pnlHeader = new Panel();
            lblHeader = new Label();
            grpPersonal = new GroupBox();
            lblEmpNo = new Label();
            txtEmployeeNumber = new TextBox();
            lblFirst = new Label();
            txtFirstName = new TextBox();
            lblMiddle = new Label();
            txtMiddleName = new TextBox();
            lblSurname = new Label();
            txtSurname = new TextBox();
            lblBirth = new Label();
            dtpBirthDate = new DateTimePicker();
            lblCompany = new Label();
            cboCompanyName = new ComboBox();
            lblDept = new Label();
            txtDepartment = new TextBox();
            lblPos = new Label();
            txtPosition = new TextBox();
            lblBankAccount = new Label();
            txtBankAccount = new TextBox();
            lblSSSNo = new Label();
            txtSSSNumber = new TextBox();
            lblPhilHealthNo = new Label();
            txtPhilHealthNumber = new TextBox();
            lblPagIBIGNo = new Label();
            txtPagIBIGNumber = new TextBox();
            grpEmployment = new GroupBox();
            lblType = new Label();
            cboEmployeeType = new ComboBox();
            lblTax = new Label();
            cboTaxStatus = new ComboBox();
            lblEmpStatus = new Label();
            cboStatus = new ComboBox();
            lblPayrollType = new Label();
            cboPayrollType = new ComboBox();
            lblHireDate = new Label();
            dtpHireDate = new DateTimePicker();
            lblBranch = new Label();
            cboBranch = new ComboBox();
            grpComp = new GroupBox();
            lblSal = new Label();
            nudSalary = new NumericUpDown();
            lblRate = new Label();
            nudRatePerDay = new NumericUpDown();
            lblVL = new Label();
            nudVL = new NumericUpDown();
            lblSL = new Label();
            nudSL = new NumericUpDown();
            lblAllow = new Label();
            nudAllowance = new NumericUpDown();
            lblLongevity = new Label();
            nudLongevityPay = new NumericUpDown();
            lblGovBenefits = new Label();
            chkHasSSS = new CheckBox();
            chkHasPhilHealth = new CheckBox();
            chkHasPagIBIG = new CheckBox();
            lblPhilHealthDef = new Label();
            nudPhilHealthDefault = new NumericUpDown();
            lblPagIBIGDef = new Label();
            nudPagIBIGDefault = new NumericUpDown();
            grpRemarks = new GroupBox();
            txtRemarks = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            pnlHeader.SuspendLayout();
            grpPersonal.SuspendLayout();
            grpEmployment.SuspendLayout();
            grpComp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRatePerDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAllowance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLongevityPay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthDefault).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGDefault).BeginInit();
            grpRemarks.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1224, 48);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(14, 12);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(177, 21);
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
            grpPersonal.Controls.Add(lblCompany);
            grpPersonal.Controls.Add(cboCompanyName);
            grpPersonal.Controls.Add(lblDept);
            grpPersonal.Controls.Add(txtDepartment);
            grpPersonal.Controls.Add(lblPos);
            grpPersonal.Controls.Add(txtPosition);
            grpPersonal.Controls.Add(lblBankAccount);
            grpPersonal.Controls.Add(txtBankAccount);
            grpPersonal.Controls.Add(lblSSSNo);
            grpPersonal.Controls.Add(txtSSSNumber);
            grpPersonal.Controls.Add(lblPhilHealthNo);
            grpPersonal.Controls.Add(txtPhilHealthNumber);
            grpPersonal.Controls.Add(lblPagIBIGNo);
            grpPersonal.Controls.Add(txtPagIBIGNumber);
            grpPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpPersonal.Location = new Point(10, 56);
            grpPersonal.Name = "grpPersonal";
            grpPersonal.Size = new Size(597, 254);
            grpPersonal.TabIndex = 1;
            grpPersonal.TabStop = false;
            grpPersonal.Text = "Personal Information";
            // 
            // lblEmpNo
            // 
            lblEmpNo.Font = new Font("Segoe UI", 10F);
            lblEmpNo.Location = new Point(12, 24);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(145, 27);
            lblEmpNo.TabIndex = 0;
            lblEmpNo.Text = "Employee No.";
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.CharacterCasing = CharacterCasing.Upper;
            txtEmployeeNumber.Font = new Font("Segoe UI", 11F);
            txtEmployeeNumber.Location = new Point(160, 24);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(200, 27);
            txtEmployeeNumber.TabIndex = 1;
            // 
            // lblFirst
            // 
            lblFirst.Font = new Font("Segoe UI", 10F);
            lblFirst.Location = new Point(12, 56);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(145, 27);
            lblFirst.TabIndex = 2;
            lblFirst.Text = "First Name *";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(160, 56);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(200, 27);
            txtFirstName.TabIndex = 3;
            // 
            // lblMiddle
            // 
            lblMiddle.Font = new Font("Segoe UI", 10F);
            lblMiddle.Location = new Point(368, 56);
            lblMiddle.Name = "lblMiddle";
            lblMiddle.Size = new Size(100, 27);
            lblMiddle.TabIndex = 4;
            lblMiddle.Text = "Middle Name";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 11F);
            txtMiddleName.Location = new Point(472, 56);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(115, 27);
            txtMiddleName.TabIndex = 5;
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 10F);
            lblSurname.Location = new Point(12, 88);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(145, 27);
            lblSurname.TabIndex = 6;
            lblSurname.Text = "Surname *";
            // 
            // txtSurname
            // 
            txtSurname.Font = new Font("Segoe UI", 11F);
            txtSurname.Location = new Point(160, 88);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(200, 27);
            txtSurname.TabIndex = 7;
            // 
            // lblBirth
            // 
            lblBirth.Font = new Font("Segoe UI", 10F);
            lblBirth.Location = new Point(12, 120);
            lblBirth.Name = "lblBirth";
            lblBirth.Size = new Size(145, 27);
            lblBirth.TabIndex = 8;
            lblBirth.Text = "Birth Date";
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Font = new Font("Segoe UI", 11F);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(160, 120);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(200, 27);
            dtpBirthDate.TabIndex = 9;
            // 
            // lblCompany
            // 
            lblCompany.Font = new Font("Segoe UI", 10F);
            lblCompany.Location = new Point(12, 152);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(145, 27);
            lblCompany.TabIndex = 10;
            lblCompany.Text = "Company Name";
            // 
            // cboCompanyName
            //
            cboCompanyName.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCompanyName.Font = new Font("Segoe UI", 11F);
            cboCompanyName.Location = new Point(160, 152);
            cboCompanyName.Name = "cboCompanyName";
            cboCompanyName.Size = new Size(200, 28);
            cboCompanyName.TabIndex = 11;
            // 
            // lblDept
            // 
            lblDept.Font = new Font("Segoe UI", 10F);
            lblDept.Location = new Point(12, 184);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(145, 27);
            lblDept.TabIndex = 12;
            lblDept.Text = "Department *";
            // 
            // txtDepartment
            // 
            txtDepartment.Font = new Font("Segoe UI", 11F);
            txtDepartment.Location = new Point(160, 184);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(200, 27);
            txtDepartment.TabIndex = 13;
            // 
            // lblPos
            // 
            lblPos.Font = new Font("Segoe UI", 10F);
            lblPos.Location = new Point(368, 184);
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(100, 27);
            lblPos.TabIndex = 14;
            lblPos.Text = "Position *";
            // 
            // txtPosition
            // 
            txtPosition.Font = new Font("Segoe UI", 11F);
            txtPosition.Location = new Point(472, 184);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(115, 27);
            txtPosition.TabIndex = 15;
            // 
            // lblBankAccount
            // 
            lblBankAccount.Font = new Font("Segoe UI", 10F);
            lblBankAccount.Location = new Point(12, 216);
            lblBankAccount.Name = "lblBankAccount";
            lblBankAccount.Size = new Size(145, 27);
            lblBankAccount.TabIndex = 16;
            lblBankAccount.Text = "Bank Account";
            // 
            // txtBankAccount
            // 
            txtBankAccount.Font = new Font("Segoe UI", 11F);
            txtBankAccount.Location = new Point(160, 216);
            txtBankAccount.Name = "txtBankAccount";
            txtBankAccount.Size = new Size(200, 27);
            txtBankAccount.TabIndex = 17;
            // 
            // lblSSSNo
            // 
            lblSSSNo.Font = new Font("Segoe UI", 10F);
            lblSSSNo.Location = new Point(368, 88);
            lblSSSNo.Name = "lblSSSNo";
            lblSSSNo.Size = new Size(100, 27);
            lblSSSNo.TabIndex = 18;
            lblSSSNo.Text = "SSS No.";
            // 
            // txtSSSNumber
            // 
            txtSSSNumber.Font = new Font("Segoe UI", 11F);
            txtSSSNumber.Location = new Point(472, 88);
            txtSSSNumber.Name = "txtSSSNumber";
            txtSSSNumber.Size = new Size(115, 27);
            txtSSSNumber.TabIndex = 19;
            // 
            // lblPhilHealthNo
            // 
            lblPhilHealthNo.Font = new Font("Segoe UI", 10F);
            lblPhilHealthNo.Location = new Point(368, 120);
            lblPhilHealthNo.Name = "lblPhilHealthNo";
            lblPhilHealthNo.Size = new Size(100, 27);
            lblPhilHealthNo.TabIndex = 20;
            lblPhilHealthNo.Text = "PhilHealth No.";
            // 
            // txtPhilHealthNumber
            // 
            txtPhilHealthNumber.Font = new Font("Segoe UI", 11F);
            txtPhilHealthNumber.Location = new Point(472, 120);
            txtPhilHealthNumber.Name = "txtPhilHealthNumber";
            txtPhilHealthNumber.Size = new Size(115, 27);
            txtPhilHealthNumber.TabIndex = 21;
            // 
            // lblPagIBIGNo
            // 
            lblPagIBIGNo.Font = new Font("Segoe UI", 10F);
            lblPagIBIGNo.Location = new Point(368, 152);
            lblPagIBIGNo.Name = "lblPagIBIGNo";
            lblPagIBIGNo.Size = new Size(100, 27);
            lblPagIBIGNo.TabIndex = 22;
            lblPagIBIGNo.Text = "Pag-IBIG No.";
            // 
            // txtPagIBIGNumber
            // 
            txtPagIBIGNumber.Font = new Font("Segoe UI", 11F);
            txtPagIBIGNumber.Location = new Point(472, 152);
            txtPagIBIGNumber.Name = "txtPagIBIGNumber";
            txtPagIBIGNumber.Size = new Size(115, 27);
            txtPagIBIGNumber.TabIndex = 23;
            // 
            // grpEmployment
            // 
            grpEmployment.Controls.Add(lblType);
            grpEmployment.Controls.Add(cboEmployeeType);
            grpEmployment.Controls.Add(lblTax);
            grpEmployment.Controls.Add(cboTaxStatus);
            grpEmployment.Controls.Add(lblEmpStatus);
            grpEmployment.Controls.Add(cboStatus);
            grpEmployment.Controls.Add(lblPayrollType);
            grpEmployment.Controls.Add(cboPayrollType);
            grpEmployment.Controls.Add(lblHireDate);
            grpEmployment.Controls.Add(dtpHireDate);
            grpEmployment.Controls.Add(lblBranch);
            grpEmployment.Controls.Add(cboBranch);
            grpEmployment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEmployment.Location = new Point(10, 318);
            grpEmployment.Name = "grpEmployment";
            grpEmployment.Size = new Size(597, 130);
            grpEmployment.TabIndex = 2;
            grpEmployment.TabStop = false;
            grpEmployment.Text = "Employment Details";
            // 
            // lblType
            // 
            lblType.Font = new Font("Segoe UI", 10F);
            lblType.Location = new Point(12, 24);
            lblType.Name = "lblType";
            lblType.Size = new Size(145, 27);
            lblType.TabIndex = 0;
            lblType.Text = "Employee Type *";
            // 
            // cboEmployeeType
            // 
            cboEmployeeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployeeType.Font = new Font("Segoe UI", 11F);
            cboEmployeeType.Location = new Point(160, 24);
            cboEmployeeType.Name = "cboEmployeeType";
            cboEmployeeType.Size = new Size(200, 28);
            cboEmployeeType.TabIndex = 1;
            // 
            // lblTax
            // 
            lblTax.Font = new Font("Segoe UI", 10F);
            lblTax.Location = new Point(368, 24);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(100, 27);
            lblTax.TabIndex = 2;
            lblTax.Text = "Tax Status *";
            // 
            // cboTaxStatus
            // 
            cboTaxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTaxStatus.Font = new Font("Segoe UI", 11F);
            cboTaxStatus.Location = new Point(472, 24);
            cboTaxStatus.Name = "cboTaxStatus";
            cboTaxStatus.Size = new Size(115, 28);
            cboTaxStatus.TabIndex = 3;
            // 
            // lblEmpStatus
            // 
            lblEmpStatus.Font = new Font("Segoe UI", 10F);
            lblEmpStatus.Location = new Point(12, 56);
            lblEmpStatus.Name = "lblEmpStatus";
            lblEmpStatus.Size = new Size(145, 27);
            lblEmpStatus.TabIndex = 4;
            lblEmpStatus.Text = "Employment Status *";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 11F);
            cboStatus.Location = new Point(160, 56);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 28);
            cboStatus.TabIndex = 5;
            // 
            // lblPayrollType
            // 
            lblPayrollType.Font = new Font("Segoe UI", 10F);
            lblPayrollType.Location = new Point(368, 56);
            lblPayrollType.Name = "lblPayrollType";
            lblPayrollType.Size = new Size(100, 27);
            lblPayrollType.TabIndex = 6;
            lblPayrollType.Text = "Payroll Type";
            // 
            // cboPayrollType
            // 
            cboPayrollType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayrollType.Font = new Font("Segoe UI", 11F);
            cboPayrollType.Location = new Point(472, 56);
            cboPayrollType.Name = "cboPayrollType";
            cboPayrollType.Size = new Size(115, 28);
            cboPayrollType.TabIndex = 7;
            // 
            // lblHireDate
            // 
            lblHireDate.Font = new Font("Segoe UI", 10F);
            lblHireDate.Location = new Point(368, 88);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.Size = new Size(100, 27);
            lblHireDate.TabIndex = 8;
            lblHireDate.Text = "Hire Date";
            // 
            // dtpHireDate
            // 
            dtpHireDate.Font = new Font("Segoe UI", 11F);
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dtpHireDate.Location = new Point(472, 88);
            dtpHireDate.Name = "dtpHireDate";
            dtpHireDate.Size = new Size(115, 27);
            dtpHireDate.TabIndex = 9;
            // 
            // lblBranch
            // 
            lblBranch.Font = new Font("Segoe UI", 10F);
            lblBranch.Location = new Point(12, 88);
            lblBranch.Name = "lblBranch";
            lblBranch.Size = new Size(145, 27);
            lblBranch.TabIndex = 10;
            lblBranch.Text = "Branch";
            // 
            // cboBranch
            //
            cboBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBranch.Font = new Font("Segoe UI", 11F);
            cboBranch.Location = new Point(160, 88);
            cboBranch.Name = "cboBranch";
            cboBranch.Size = new Size(200, 28);
            cboBranch.TabIndex = 11;
            // 
            // grpComp
            // 
            grpComp.Controls.Add(lblSal);
            grpComp.Controls.Add(nudSalary);
            grpComp.Controls.Add(lblRate);
            grpComp.Controls.Add(nudRatePerDay);
            grpComp.Controls.Add(lblVL);
            grpComp.Controls.Add(nudVL);
            grpComp.Controls.Add(lblSL);
            grpComp.Controls.Add(nudSL);
            grpComp.Controls.Add(lblAllow);
            grpComp.Controls.Add(nudAllowance);
            grpComp.Controls.Add(lblLongevity);
            grpComp.Controls.Add(nudLongevityPay);
            grpComp.Controls.Add(lblGovBenefits);
            grpComp.Controls.Add(chkHasSSS);
            grpComp.Controls.Add(chkHasPhilHealth);
            grpComp.Controls.Add(chkHasPagIBIG);
            grpComp.Controls.Add(lblPhilHealthDef);
            grpComp.Controls.Add(nudPhilHealthDefault);
            grpComp.Controls.Add(lblPagIBIGDef);
            grpComp.Controls.Add(nudPagIBIGDefault);
            grpComp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpComp.Location = new Point(617, 56);
            grpComp.Name = "grpComp";
            grpComp.Size = new Size(597, 222);
            grpComp.TabIndex = 3;
            grpComp.TabStop = false;
            grpComp.Text = "Compensation & Leave Credits";
            // 
            // lblSal
            // 
            lblSal.Font = new Font("Segoe UI", 10F);
            lblSal.Location = new Point(12, 24);
            lblSal.Name = "lblSal";
            lblSal.Size = new Size(145, 27);
            lblSal.TabIndex = 0;
            lblSal.Text = "Monthly Salary *";
            // 
            // nudSalary
            // 
            nudSalary.DecimalPlaces = 2;
            nudSalary.Font = new Font("Segoe UI", 11F);
            nudSalary.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            nudSalary.Location = new Point(160, 24);
            nudSalary.Name = "nudSalary";
            nudSalary.Size = new Size(200, 27);
            nudSalary.TabIndex = 1;
            nudSalary.ThousandsSeparator = true;
            // 
            // lblRate
            // 
            lblRate.Font = new Font("Segoe UI", 10F);
            lblRate.Location = new Point(12, 56);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(145, 27);
            lblRate.TabIndex = 2;
            lblRate.Text = "Rate Per Day";
            // 
            // nudRatePerDay
            // 
            nudRatePerDay.DecimalPlaces = 2;
            nudRatePerDay.Font = new Font("Segoe UI", 11F);
            nudRatePerDay.Location = new Point(160, 56);
            nudRatePerDay.Name = "nudRatePerDay";
            nudRatePerDay.Size = new Size(200, 27);
            nudRatePerDay.TabIndex = 3;
            nudRatePerDay.ThousandsSeparator = true;
            // 
            // lblVL
            // 
            lblVL.Font = new Font("Segoe UI", 10F);
            lblVL.Location = new Point(12, 88);
            lblVL.Name = "lblVL";
            lblVL.Size = new Size(145, 27);
            lblVL.TabIndex = 4;
            lblVL.Text = "VL Credits";
            // 
            // nudVL
            // 
            nudVL.DecimalPlaces = 2;
            nudVL.Font = new Font("Segoe UI", 11F);
            nudVL.Location = new Point(160, 88);
            nudVL.Name = "nudVL";
            nudVL.Size = new Size(200, 27);
            nudVL.TabIndex = 5;
            // 
            // lblSL
            // 
            lblSL.Font = new Font("Segoe UI", 10F);
            lblSL.Location = new Point(368, 88);
            lblSL.Name = "lblSL";
            lblSL.Size = new Size(100, 27);
            lblSL.TabIndex = 6;
            lblSL.Text = "SL Credits";
            // 
            // nudSL
            // 
            nudSL.DecimalPlaces = 2;
            nudSL.Font = new Font("Segoe UI", 11F);
            nudSL.Location = new Point(472, 88);
            nudSL.Name = "nudSL";
            nudSL.Size = new Size(115, 27);
            nudSL.TabIndex = 7;
            // 
            // lblAllow
            // 
            lblAllow.Font = new Font("Segoe UI", 10F);
            lblAllow.Location = new Point(12, 120);
            lblAllow.Name = "lblAllow";
            lblAllow.Size = new Size(145, 27);
            lblAllow.TabIndex = 8;
            lblAllow.Text = "Daily Allow. Rate";
            // 
            // nudAllowance
            // 
            nudAllowance.DecimalPlaces = 2;
            nudAllowance.Font = new Font("Segoe UI", 11F);
            nudAllowance.Location = new Point(160, 120);
            nudAllowance.Name = "nudAllowance";
            nudAllowance.Size = new Size(200, 27);
            nudAllowance.TabIndex = 9;
            nudAllowance.ThousandsSeparator = true;
            // 
            // lblLongevity
            // 
            lblLongevity.Font = new Font("Segoe UI", 10F);
            lblLongevity.Location = new Point(368, 120);
            lblLongevity.Name = "lblLongevity";
            lblLongevity.Size = new Size(100, 27);
            lblLongevity.TabIndex = 10;
            lblLongevity.Text = "Longevity Pay";
            // 
            // nudLongevityPay
            // 
            nudLongevityPay.DecimalPlaces = 2;
            nudLongevityPay.Font = new Font("Segoe UI", 11F);
            nudLongevityPay.Location = new Point(472, 120);
            nudLongevityPay.Name = "nudLongevityPay";
            nudLongevityPay.Size = new Size(115, 27);
            nudLongevityPay.TabIndex = 11;
            nudLongevityPay.ThousandsSeparator = true;
            // 
            // lblGovBenefits
            // 
            lblGovBenefits.Font = new Font("Segoe UI", 10F);
            lblGovBenefits.Location = new Point(12, 152);
            lblGovBenefits.Name = "lblGovBenefits";
            lblGovBenefits.Size = new Size(145, 27);
            lblGovBenefits.TabIndex = 12;
            lblGovBenefits.Text = "Gov. Benefits";
            // 
            // chkHasSSS
            // 
            chkHasSSS.Checked = true;
            chkHasSSS.CheckState = CheckState.Checked;
            chkHasSSS.Font = new Font("Segoe UI", 10F);
            chkHasSSS.Location = new Point(160, 154);
            chkHasSSS.Name = "chkHasSSS";
            chkHasSSS.Size = new Size(60, 24);
            chkHasSSS.TabIndex = 13;
            chkHasSSS.Text = "SSS";
            // 
            // chkHasPhilHealth
            // 
            chkHasPhilHealth.Checked = true;
            chkHasPhilHealth.CheckState = CheckState.Checked;
            chkHasPhilHealth.Font = new Font("Segoe UI", 10F);
            chkHasPhilHealth.Location = new Point(230, 154);
            chkHasPhilHealth.Name = "chkHasPhilHealth";
            chkHasPhilHealth.Size = new Size(100, 24);
            chkHasPhilHealth.TabIndex = 14;
            chkHasPhilHealth.Text = "PhilHealth";
            // 
            // chkHasPagIBIG
            // 
            chkHasPagIBIG.Checked = true;
            chkHasPagIBIG.CheckState = CheckState.Checked;
            chkHasPagIBIG.Font = new Font("Segoe UI", 10F);
            chkHasPagIBIG.Location = new Point(340, 154);
            chkHasPagIBIG.Name = "chkHasPagIBIG";
            chkHasPagIBIG.Size = new Size(95, 24);
            chkHasPagIBIG.TabIndex = 15;
            chkHasPagIBIG.Text = "Pag-IBIG";
            // 
            // lblPhilHealthDef
            // 
            lblPhilHealthDef.Font = new Font("Segoe UI", 10F);
            lblPhilHealthDef.Location = new Point(12, 184);
            lblPhilHealthDef.Name = "lblPhilHealthDef";
            lblPhilHealthDef.Size = new Size(145, 27);
            lblPhilHealthDef.TabIndex = 16;
            lblPhilHealthDef.Text = "PhilHealth Default";
            // 
            // nudPhilHealthDefault
            // 
            nudPhilHealthDefault.DecimalPlaces = 2;
            nudPhilHealthDefault.Font = new Font("Segoe UI", 11F);
            nudPhilHealthDefault.Location = new Point(160, 184);
            nudPhilHealthDefault.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPhilHealthDefault.Name = "nudPhilHealthDefault";
            nudPhilHealthDefault.Size = new Size(200, 27);
            nudPhilHealthDefault.TabIndex = 17;
            nudPhilHealthDefault.ThousandsSeparator = true;
            // 
            // lblPagIBIGDef
            // 
            lblPagIBIGDef.Font = new Font("Segoe UI", 10F);
            lblPagIBIGDef.Location = new Point(368, 184);
            lblPagIBIGDef.Name = "lblPagIBIGDef";
            lblPagIBIGDef.Size = new Size(100, 27);
            lblPagIBIGDef.TabIndex = 18;
            lblPagIBIGDef.Text = "Pag-IBIG Default";
            // 
            // nudPagIBIGDefault
            // 
            nudPagIBIGDefault.DecimalPlaces = 2;
            nudPagIBIGDefault.Font = new Font("Segoe UI", 11F);
            nudPagIBIGDefault.Location = new Point(472, 184);
            nudPagIBIGDefault.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPagIBIGDefault.Name = "nudPagIBIGDefault";
            nudPagIBIGDefault.Size = new Size(115, 27);
            nudPagIBIGDefault.TabIndex = 19;
            nudPagIBIGDefault.ThousandsSeparator = true;
            // 
            // grpRemarks
            // 
            grpRemarks.Controls.Add(txtRemarks);
            grpRemarks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpRemarks.Location = new Point(617, 286);
            grpRemarks.Name = "grpRemarks";
            grpRemarks.Size = new Size(597, 116);
            grpRemarks.TabIndex = 4;
            grpRemarks.TabStop = false;
            grpRemarks.Text = "Edit Remarks *  (required — reason for editing)";
            // 
            // txtRemarks
            // 
            txtRemarks.Font = new Font("Segoe UI", 11F);
            txtRemarks.Location = new Point(12, 26);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(569, 72);
            txtRemarks.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(979, 458);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 32);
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
            btnCancel.Location = new Point(1117, 458);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(97, 32);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmEditEmployee
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 502);
            Controls.Add(pnlHeader);
            Controls.Add(grpPersonal);
            Controls.Add(grpEmployment);
            Controls.Add(grpComp);
            Controls.Add(grpRemarks);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEditEmployee";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Employee";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpPersonal.ResumeLayout(false);
            grpPersonal.PerformLayout();
            grpEmployment.ResumeLayout(false);
            grpEmployment.PerformLayout();
            grpComp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRatePerDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAllowance).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLongevityPay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthDefault).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGDefault).EndInit();
            grpRemarks.ResumeLayout(false);
            grpRemarks.PerformLayout();
            ResumeLayout(false);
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
        private System.Windows.Forms.ComboBox cboCompanyName;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblPos;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblBankAccount;
        private System.Windows.Forms.TextBox txtBankAccount;
        private System.Windows.Forms.Label lblSSSNo;
        private System.Windows.Forms.TextBox txtSSSNumber;
        private System.Windows.Forms.Label lblPhilHealthNo;
        private System.Windows.Forms.TextBox txtPhilHealthNumber;
        private System.Windows.Forms.Label lblPagIBIGNo;
        private System.Windows.Forms.TextBox txtPagIBIGNumber;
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
        private System.Windows.Forms.ComboBox cboBranch;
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
