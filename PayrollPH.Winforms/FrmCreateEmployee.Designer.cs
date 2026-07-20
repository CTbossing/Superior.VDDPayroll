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
            this.cboCompanyName = new System.Windows.Forms.ComboBox();
            this.lblDept = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblPos = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblBankAccount = new System.Windows.Forms.Label();
            this.txtBankAccount = new System.Windows.Forms.TextBox();
            this.lblSSSNo = new System.Windows.Forms.Label();
            this.txtSSSNumber = new System.Windows.Forms.TextBox();
            this.lblPhilHealthNo = new System.Windows.Forms.Label();
            this.txtPhilHealthNumber = new System.Windows.Forms.TextBox();
            this.lblPagIBIGNo = new System.Windows.Forms.Label();
            this.txtPagIBIGNumber = new System.Windows.Forms.TextBox();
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
            this.cboBranchCreate = new System.Windows.Forms.ComboBox();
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
            this.pnlHeader.Size = new System.Drawing.Size(1224, 48);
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
            this.grpPersonal.Controls.Add(this.cboCompanyName);
            this.grpPersonal.Controls.Add(this.lblDept);
            this.grpPersonal.Controls.Add(this.txtDepartment);
            this.grpPersonal.Controls.Add(this.lblPos);
            this.grpPersonal.Controls.Add(this.txtPosition);
            this.grpPersonal.Controls.Add(this.lblBankAccount);
            this.grpPersonal.Controls.Add(this.txtBankAccount);
            this.grpPersonal.Controls.Add(this.lblSSSNo);
            this.grpPersonal.Controls.Add(this.txtSSSNumber);
            this.grpPersonal.Controls.Add(this.lblPhilHealthNo);
            this.grpPersonal.Controls.Add(this.txtPhilHealthNumber);
            this.grpPersonal.Controls.Add(this.lblPagIBIGNo);
            this.grpPersonal.Controls.Add(this.txtPagIBIGNumber);
            this.grpPersonal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPersonal.Location = new System.Drawing.Point(10, 56);
            this.grpPersonal.Name = "grpPersonal";
            this.grpPersonal.Size = new System.Drawing.Size(597, 254);
            this.grpPersonal.TabIndex = 1;
            this.grpPersonal.TabStop = false;
            this.grpPersonal.Text = "Personal Information";
            //
            // lblEmpNo
            //
            this.lblEmpNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmpNo.Location = new System.Drawing.Point(12, 24);
            this.lblEmpNo.Name = "lblEmpNo";
            this.lblEmpNo.Size = new System.Drawing.Size(145, 27);
            this.lblEmpNo.TabIndex = 0;
            this.lblEmpNo.Text = "Employee No. *";
            //
            // txtEmployeeNumber
            //
            this.txtEmployeeNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtEmployeeNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmployeeNumber.Location = new System.Drawing.Point(160, 24);
            this.txtEmployeeNumber.Name = "txtEmployeeNumber";
            this.txtEmployeeNumber.Size = new System.Drawing.Size(200, 27);
            this.txtEmployeeNumber.TabIndex = 1;
            //
            // lblFirst
            //
            this.lblFirst.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFirst.Location = new System.Drawing.Point(12, 56);
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.Size = new System.Drawing.Size(145, 27);
            this.lblFirst.TabIndex = 2;
            this.lblFirst.Text = "First Name *";
            //
            // txtFirstName
            //
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtFirstName.Location = new System.Drawing.Point(160, 56);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(200, 27);
            this.txtFirstName.TabIndex = 3;
            //
            // lblMiddle
            //
            this.lblMiddle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMiddle.Location = new System.Drawing.Point(368, 56);
            this.lblMiddle.Name = "lblMiddle";
            this.lblMiddle.Size = new System.Drawing.Size(100, 27);
            this.lblMiddle.TabIndex = 4;
            this.lblMiddle.Text = "Middle Name";
            //
            // txtMiddleName
            //
            this.txtMiddleName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMiddleName.Location = new System.Drawing.Point(472, 56);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(115, 27);
            this.txtMiddleName.TabIndex = 5;
            //
            // lblSurname
            //
            this.lblSurname.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSurname.Location = new System.Drawing.Point(12, 88);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(145, 27);
            this.lblSurname.TabIndex = 6;
            this.lblSurname.Text = "Surname *";
            //
            // txtSurname
            //
            this.txtSurname.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSurname.Location = new System.Drawing.Point(160, 88);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(200, 27);
            this.txtSurname.TabIndex = 7;
            //
            // lblBirth
            //
            this.lblBirth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBirth.Location = new System.Drawing.Point(12, 120);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(145, 27);
            this.lblBirth.TabIndex = 8;
            this.lblBirth.Text = "Birth Date";
            //
            // dtpBirthDate
            //
            this.dtpBirthDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(160, 120);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(200, 27);
            this.dtpBirthDate.TabIndex = 9;
            //
            // lblCompany
            //
            this.lblCompany.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCompany.Location = new System.Drawing.Point(12, 152);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(145, 27);
            this.lblCompany.TabIndex = 10;
            this.lblCompany.Text = "Company Name";
            //
            // cboCompanyName
            //
            this.cboCompanyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCompanyName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboCompanyName.Location = new System.Drawing.Point(160, 152);
            this.cboCompanyName.Name = "cboCompanyName";
            this.cboCompanyName.Size = new System.Drawing.Size(200, 28);
            this.cboCompanyName.TabIndex = 11;
            //
            // lblDept
            //
            this.lblDept.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDept.Location = new System.Drawing.Point(12, 184);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(145, 27);
            this.lblDept.TabIndex = 12;
            this.lblDept.Text = "Department *";
            //
            // txtDepartment
            //
            this.txtDepartment.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDepartment.Location = new System.Drawing.Point(160, 184);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(200, 27);
            this.txtDepartment.TabIndex = 13;
            //
            // lblPos
            //
            this.lblPos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPos.Location = new System.Drawing.Point(368, 184);
            this.lblPos.Name = "lblPos";
            this.lblPos.Size = new System.Drawing.Size(100, 27);
            this.lblPos.TabIndex = 14;
            this.lblPos.Text = "Position *";
            //
            // txtPosition
            //
            this.txtPosition.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPosition.Location = new System.Drawing.Point(472, 184);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(115, 27);
            this.txtPosition.TabIndex = 15;
            //
            // lblBankAccount
            //
            this.lblBankAccount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBankAccount.Location = new System.Drawing.Point(12, 216);
            this.lblBankAccount.Name = "lblBankAccount";
            this.lblBankAccount.Size = new System.Drawing.Size(145, 27);
            this.lblBankAccount.TabIndex = 16;
            this.lblBankAccount.Text = "Bank Account";
            //
            // txtBankAccount
            //
            this.txtBankAccount.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBankAccount.Location = new System.Drawing.Point(160, 216);
            this.txtBankAccount.Name = "txtBankAccount";
            this.txtBankAccount.Size = new System.Drawing.Size(200, 27);
            this.txtBankAccount.TabIndex = 17;
            //
            // lblSSSNo
            //
            this.lblSSSNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSSSNo.Location = new System.Drawing.Point(368, 88);
            this.lblSSSNo.Name = "lblSSSNo";
            this.lblSSSNo.Size = new System.Drawing.Size(100, 27);
            this.lblSSSNo.TabIndex = 18;
            this.lblSSSNo.Text = "SSS No.";
            //
            // txtSSSNumber
            //
            this.txtSSSNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSSSNumber.Location = new System.Drawing.Point(472, 88);
            this.txtSSSNumber.Name = "txtSSSNumber";
            this.txtSSSNumber.Size = new System.Drawing.Size(115, 27);
            this.txtSSSNumber.TabIndex = 19;
            //
            // lblPhilHealthNo
            //
            this.lblPhilHealthNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhilHealthNo.Location = new System.Drawing.Point(368, 120);
            this.lblPhilHealthNo.Name = "lblPhilHealthNo";
            this.lblPhilHealthNo.Size = new System.Drawing.Size(100, 27);
            this.lblPhilHealthNo.TabIndex = 20;
            this.lblPhilHealthNo.Text = "PhilHealth No.";
            //
            // txtPhilHealthNumber
            //
            this.txtPhilHealthNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPhilHealthNumber.Location = new System.Drawing.Point(472, 120);
            this.txtPhilHealthNumber.Name = "txtPhilHealthNumber";
            this.txtPhilHealthNumber.Size = new System.Drawing.Size(115, 27);
            this.txtPhilHealthNumber.TabIndex = 21;
            //
            // lblPagIBIGNo
            //
            this.lblPagIBIGNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPagIBIGNo.Location = new System.Drawing.Point(368, 152);
            this.lblPagIBIGNo.Name = "lblPagIBIGNo";
            this.lblPagIBIGNo.Size = new System.Drawing.Size(100, 27);
            this.lblPagIBIGNo.TabIndex = 22;
            this.lblPagIBIGNo.Text = "Pag-IBIG No.";
            //
            // txtPagIBIGNumber
            //
            this.txtPagIBIGNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPagIBIGNumber.Location = new System.Drawing.Point(472, 152);
            this.txtPagIBIGNumber.Name = "txtPagIBIGNumber";
            this.txtPagIBIGNumber.Size = new System.Drawing.Size(115, 27);
            this.txtPagIBIGNumber.TabIndex = 23;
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
            this.grpEmployment.Controls.Add(this.cboBranchCreate);
            this.grpEmployment.Controls.Add(this.lblNote);
            this.grpEmployment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEmployment.Location = new System.Drawing.Point(10, 318);
            this.grpEmployment.Name = "grpEmployment";
            this.grpEmployment.Size = new System.Drawing.Size(597, 152);
            this.grpEmployment.TabIndex = 2;
            this.grpEmployment.TabStop = false;
            this.grpEmployment.Text = "Employment Details";
            //
            // lblType
            //
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblType.Location = new System.Drawing.Point(12, 24);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(145, 27);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Employee Type *";
            //
            // cboEmployeeType
            //
            this.cboEmployeeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmployeeType.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboEmployeeType.Location = new System.Drawing.Point(160, 24);
            this.cboEmployeeType.Name = "cboEmployeeType";
            this.cboEmployeeType.Size = new System.Drawing.Size(200, 28);
            this.cboEmployeeType.TabIndex = 1;
            //
            // lblTax
            //
            this.lblTax.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTax.Location = new System.Drawing.Point(368, 24);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(100, 27);
            this.lblTax.TabIndex = 2;
            this.lblTax.Text = "Tax Status *";
            //
            // cboTaxStatus
            //
            this.cboTaxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTaxStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboTaxStatus.Location = new System.Drawing.Point(472, 24);
            this.cboTaxStatus.Name = "cboTaxStatus";
            this.cboTaxStatus.Size = new System.Drawing.Size(115, 28);
            this.cboTaxStatus.TabIndex = 3;
            //
            // lblPayrollType
            //
            this.lblPayrollType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPayrollType.Location = new System.Drawing.Point(12, 56);
            this.lblPayrollType.Name = "lblPayrollType";
            this.lblPayrollType.Size = new System.Drawing.Size(145, 27);
            this.lblPayrollType.TabIndex = 4;
            this.lblPayrollType.Text = "Payroll Type *";
            //
            // cboPayrollType
            //
            this.cboPayrollType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayrollType.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboPayrollType.Location = new System.Drawing.Point(160, 56);
            this.cboPayrollType.Name = "cboPayrollType";
            this.cboPayrollType.Size = new System.Drawing.Size(200, 28);
            this.cboPayrollType.TabIndex = 5;
            //
            // lblHireDate
            //
            this.lblHireDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHireDate.Location = new System.Drawing.Point(368, 56);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.Size = new System.Drawing.Size(100, 27);
            this.lblHireDate.TabIndex = 6;
            this.lblHireDate.Text = "Hire Date *";
            //
            // dtpHireDate
            //
            this.dtpHireDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpHireDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHireDate.Location = new System.Drawing.Point(472, 56);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new System.Drawing.Size(115, 27);
            this.dtpHireDate.TabIndex = 7;
            //
            // lblBranch
            //
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBranch.Location = new System.Drawing.Point(12, 88);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(145, 27);
            this.lblBranch.TabIndex = 8;
            this.lblBranch.Text = "Branch";
            //
            // cboBranchCreate
            //
            this.cboBranchCreate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranchCreate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboBranchCreate.Location = new System.Drawing.Point(160, 88);
            this.cboBranchCreate.Name = "cboBranchCreate";
            this.cboBranchCreate.Size = new System.Drawing.Size(200, 28);
            this.cboBranchCreate.TabIndex = 9;
            //
            // lblNote
            //
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.Gray;
            this.lblNote.Location = new System.Drawing.Point(12, 122);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(575, 20);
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
            this.grpComp.Location = new System.Drawing.Point(617, 56);
            this.grpComp.Name = "grpComp";
            this.grpComp.Size = new System.Drawing.Size(597, 248);
            this.grpComp.TabIndex = 3;
            this.grpComp.TabStop = false;
            this.grpComp.Text = "Compensation & Leave Credits";
            //
            // lblSal
            //
            this.lblSal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSal.Location = new System.Drawing.Point(12, 24);
            this.lblSal.Name = "lblSal";
            this.lblSal.Size = new System.Drawing.Size(145, 27);
            this.lblSal.TabIndex = 0;
            this.lblSal.Text = "Monthly Salary *";
            //
            // nudSalary
            //
            this.nudSalary.DecimalPlaces = 2;
            this.nudSalary.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudSalary.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudSalary.Location = new System.Drawing.Point(160, 24);
            this.nudSalary.Name = "nudSalary";
            this.nudSalary.Size = new System.Drawing.Size(200, 27);
            this.nudSalary.TabIndex = 1;
            this.nudSalary.ThousandsSeparator = true;
            //
            // lblAutoCalc
            //
            this.lblAutoCalc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblAutoCalc.ForeColor = System.Drawing.Color.Gray;
            this.lblAutoCalc.Location = new System.Drawing.Point(366, 28);
            this.lblAutoCalc.Name = "lblAutoCalc";
            this.lblAutoCalc.Size = new System.Drawing.Size(100, 20);
            this.lblAutoCalc.TabIndex = 2;
            this.lblAutoCalc.Text = "";
            //
            // lblRate
            //
            this.lblRate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRate.Location = new System.Drawing.Point(12, 56);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(145, 27);
            this.lblRate.TabIndex = 3;
            this.lblRate.Text = "Rate Per Day *";
            //
            // nudRatePerDay
            //
            this.nudRatePerDay.DecimalPlaces = 2;
            this.nudRatePerDay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudRatePerDay.Location = new System.Drawing.Point(160, 56);
            this.nudRatePerDay.Name = "nudRatePerDay";
            this.nudRatePerDay.Size = new System.Drawing.Size(200, 27);
            this.nudRatePerDay.TabIndex = 4;
            this.nudRatePerDay.ThousandsSeparator = true;
            //
            // lblVL
            //
            this.lblVL.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVL.Location = new System.Drawing.Point(12, 88);
            this.lblVL.Name = "lblVL";
            this.lblVL.Size = new System.Drawing.Size(145, 27);
            this.lblVL.TabIndex = 5;
            this.lblVL.Text = "VL Credits";
            //
            // nudVL
            //
            this.nudVL.DecimalPlaces = 2;
            this.nudVL.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudVL.Location = new System.Drawing.Point(160, 88);
            this.nudVL.Name = "nudVL";
            this.nudVL.Size = new System.Drawing.Size(200, 27);
            this.nudVL.TabIndex = 6;
            //
            // lblSL
            //
            this.lblSL.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSL.Location = new System.Drawing.Point(368, 88);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(100, 27);
            this.lblSL.TabIndex = 7;
            this.lblSL.Text = "SL Credits";
            //
            // nudSL
            //
            this.nudSL.DecimalPlaces = 2;
            this.nudSL.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudSL.Location = new System.Drawing.Point(472, 88);
            this.nudSL.Name = "nudSL";
            this.nudSL.Size = new System.Drawing.Size(115, 27);
            this.nudSL.TabIndex = 8;
            //
            // lblAllow
            //
            this.lblAllow.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAllow.Location = new System.Drawing.Point(12, 120);
            this.lblAllow.Name = "lblAllow";
            this.lblAllow.Size = new System.Drawing.Size(145, 27);
            this.lblAllow.TabIndex = 9;
            this.lblAllow.Text = "Daily Allow. Rate";
            //
            // nudAllowance
            //
            this.nudAllowance.DecimalPlaces = 2;
            this.nudAllowance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudAllowance.Location = new System.Drawing.Point(160, 120);
            this.nudAllowance.Name = "nudAllowance";
            this.nudAllowance.Size = new System.Drawing.Size(200, 27);
            this.nudAllowance.TabIndex = 10;
            this.nudAllowance.ThousandsSeparator = true;
            //
            // lblLongevity
            //
            this.lblLongevity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLongevity.Location = new System.Drawing.Point(368, 120);
            this.lblLongevity.Name = "lblLongevity";
            this.lblLongevity.Size = new System.Drawing.Size(100, 27);
            this.lblLongevity.TabIndex = 11;
            this.lblLongevity.Text = "Longevity Pay";
            //
            // nudLongevityPay
            //
            this.nudLongevityPay.DecimalPlaces = 2;
            this.nudLongevityPay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudLongevityPay.Location = new System.Drawing.Point(472, 120);
            this.nudLongevityPay.Name = "nudLongevityPay";
            this.nudLongevityPay.Size = new System.Drawing.Size(115, 27);
            this.nudLongevityPay.TabIndex = 12;
            this.nudLongevityPay.ThousandsSeparator = true;
            //
            // lblGovBenefits
            //
            this.lblGovBenefits.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGovBenefits.Location = new System.Drawing.Point(12, 152);
            this.lblGovBenefits.Name = "lblGovBenefits";
            this.lblGovBenefits.Size = new System.Drawing.Size(145, 27);
            this.lblGovBenefits.TabIndex = 13;
            this.lblGovBenefits.Text = "Gov. Benefits";
            //
            // chkHasSSS
            //
            this.chkHasSSS.Checked = true;
            this.chkHasSSS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHasSSS.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHasSSS.Location = new System.Drawing.Point(160, 154);
            this.chkHasSSS.Name = "chkHasSSS";
            this.chkHasSSS.Size = new System.Drawing.Size(60, 24);
            this.chkHasSSS.TabIndex = 14;
            this.chkHasSSS.Text = "SSS";
            //
            // chkHasPhilHealth
            //
            this.chkHasPhilHealth.Checked = true;
            this.chkHasPhilHealth.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHasPhilHealth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHasPhilHealth.Location = new System.Drawing.Point(230, 154);
            this.chkHasPhilHealth.Name = "chkHasPhilHealth";
            this.chkHasPhilHealth.Size = new System.Drawing.Size(100, 24);
            this.chkHasPhilHealth.TabIndex = 15;
            this.chkHasPhilHealth.Text = "PhilHealth";
            //
            // chkHasPagIBIG
            //
            this.chkHasPagIBIG.Checked = true;
            this.chkHasPagIBIG.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHasPagIBIG.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHasPagIBIG.Location = new System.Drawing.Point(340, 154);
            this.chkHasPagIBIG.Name = "chkHasPagIBIG";
            this.chkHasPagIBIG.Size = new System.Drawing.Size(95, 24);
            this.chkHasPagIBIG.TabIndex = 16;
            this.chkHasPagIBIG.Text = "Pag-IBIG";
            //
            // lblPhilHealthDef
            //
            this.lblPhilHealthDef.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhilHealthDef.Location = new System.Drawing.Point(12, 184);
            this.lblPhilHealthDef.Name = "lblPhilHealthDef";
            this.lblPhilHealthDef.Size = new System.Drawing.Size(145, 27);
            this.lblPhilHealthDef.TabIndex = 17;
            this.lblPhilHealthDef.Text = "PhilHealth Default";
            //
            // nudPhilHealthDefault
            //
            this.nudPhilHealthDefault.DecimalPlaces = 2;
            this.nudPhilHealthDefault.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudPhilHealthDefault.Location = new System.Drawing.Point(160, 184);
            this.nudPhilHealthDefault.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudPhilHealthDefault.Name = "nudPhilHealthDefault";
            this.nudPhilHealthDefault.Size = new System.Drawing.Size(200, 27);
            this.nudPhilHealthDefault.TabIndex = 18;
            this.nudPhilHealthDefault.ThousandsSeparator = true;
            //
            // lblPagIBIGDef
            //
            this.lblPagIBIGDef.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPagIBIGDef.Location = new System.Drawing.Point(368, 184);
            this.lblPagIBIGDef.Name = "lblPagIBIGDef";
            this.lblPagIBIGDef.Size = new System.Drawing.Size(100, 27);
            this.lblPagIBIGDef.TabIndex = 19;
            this.lblPagIBIGDef.Text = "Pag-IBIG Default";
            //
            // nudPagIBIGDefault
            //
            this.nudPagIBIGDefault.DecimalPlaces = 2;
            this.nudPagIBIGDefault.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudPagIBIGDefault.Location = new System.Drawing.Point(472, 184);
            this.nudPagIBIGDefault.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudPagIBIGDefault.Name = "nudPagIBIGDefault";
            this.nudPagIBIGDefault.Size = new System.Drawing.Size(115, 27);
            this.nudPagIBIGDefault.TabIndex = 20;
            this.nudPagIBIGDefault.ThousandsSeparator = true;
            //
            // lblReq
            //
            this.lblReq.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblReq.ForeColor = System.Drawing.Color.Gray;
            this.lblReq.Location = new System.Drawing.Point(12, 216);
            this.lblReq.Name = "lblReq";
            this.lblReq.Size = new System.Drawing.Size(575, 20);
            this.lblReq.TabIndex = 21;
            this.lblReq.Text = "* Required";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(979, 480);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 32);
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
            this.btnCancel.Location = new System.Drawing.Point(1117, 480);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(97, 32);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // FrmCreateEmployee
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 524);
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
        private System.Windows.Forms.Label lblPayrollType;
        private System.Windows.Forms.ComboBox cboPayrollType;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.ComboBox cboBranchCreate;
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
