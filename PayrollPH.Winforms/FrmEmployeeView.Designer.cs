namespace PayrollPH.Winforms
{
    partial class FrmEmployeeView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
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
            this.lblSSSNo = new System.Windows.Forms.Label();
            this.txtSSSNumber = new System.Windows.Forms.TextBox();
            this.lblBirth = new System.Windows.Forms.Label();
            this.txtBirthDate = new System.Windows.Forms.TextBox();
            this.lblPhilHealthNo = new System.Windows.Forms.Label();
            this.txtPhilHealthNumber = new System.Windows.Forms.TextBox();
            this.lblCompany = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lblPagIBIGNo = new System.Windows.Forms.Label();
            this.txtPagIBIGNumber = new System.Windows.Forms.TextBox();
            this.lblDept = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblPos = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblBankAccount = new System.Windows.Forms.Label();
            this.txtBankAccount = new System.Windows.Forms.TextBox();
            this.grpEmployment = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.txtEmployeeType = new System.Windows.Forms.TextBox();
            this.lblTax = new System.Windows.Forms.Label();
            this.txtTaxStatus = new System.Windows.Forms.TextBox();
            this.lblEmpStatus = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.lblPayrollType = new System.Windows.Forms.Label();
            this.txtPayrollType = new System.Windows.Forms.TextBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.txtBranch = new System.Windows.Forms.TextBox();
            this.lblHireDate = new System.Windows.Forms.Label();
            this.txtHireDate = new System.Windows.Forms.TextBox();
            this.grpComp = new System.Windows.Forms.GroupBox();
            this.lblSal = new System.Windows.Forms.Label();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.txtRatePerDay = new System.Windows.Forms.TextBox();
            this.lblVL = new System.Windows.Forms.Label();
            this.txtVLCredit = new System.Windows.Forms.TextBox();
            this.lblSL = new System.Windows.Forms.Label();
            this.txtSLCredit = new System.Windows.Forms.TextBox();
            this.lblAllow = new System.Windows.Forms.Label();
            this.txtAllowance = new System.Windows.Forms.TextBox();
            this.lblLongevity = new System.Windows.Forms.Label();
            this.txtLongevityPay = new System.Windows.Forms.TextBox();
            this.lblGovBenefits = new System.Windows.Forms.Label();
            this.chkHasSSS = new System.Windows.Forms.CheckBox();
            this.chkHasPhilHealth = new System.Windows.Forms.CheckBox();
            this.chkHasPagIBIG = new System.Windows.Forms.CheckBox();
            this.lblPhilHealthDef = new System.Windows.Forms.Label();
            this.txtPhilHealthDefault = new System.Windows.Forms.TextBox();
            this.lblPagIBIGDef = new System.Windows.Forms.Label();
            this.txtPagIBIGDefault = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpPersonal.SuspendLayout();
            this.grpEmployment.SuspendLayout();
            this.grpComp.SuspendLayout();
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
            this.lblHeader.Size = new System.Drawing.Size(140, 21);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Employee Details";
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
            this.grpPersonal.Controls.Add(this.lblSSSNo);
            this.grpPersonal.Controls.Add(this.txtSSSNumber);
            this.grpPersonal.Controls.Add(this.lblBirth);
            this.grpPersonal.Controls.Add(this.txtBirthDate);
            this.grpPersonal.Controls.Add(this.lblPhilHealthNo);
            this.grpPersonal.Controls.Add(this.txtPhilHealthNumber);
            this.grpPersonal.Controls.Add(this.lblCompany);
            this.grpPersonal.Controls.Add(this.txtCompanyName);
            this.grpPersonal.Controls.Add(this.lblPagIBIGNo);
            this.grpPersonal.Controls.Add(this.txtPagIBIGNumber);
            this.grpPersonal.Controls.Add(this.lblDept);
            this.grpPersonal.Controls.Add(this.txtDepartment);
            this.grpPersonal.Controls.Add(this.lblPos);
            this.grpPersonal.Controls.Add(this.txtPosition);
            this.grpPersonal.Controls.Add(this.lblBankAccount);
            this.grpPersonal.Controls.Add(this.txtBankAccount);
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
            this.lblEmpNo.Text = "Employee No.";
            //
            // txtEmployeeNumber
            //
            this.txtEmployeeNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmployeeNumber.Location = new System.Drawing.Point(160, 24);
            this.txtEmployeeNumber.Name = "txtEmployeeNumber";
            this.txtEmployeeNumber.ReadOnly = true;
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
            this.lblFirst.Text = "First Name";
            //
            // txtFirstName
            //
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtFirstName.Location = new System.Drawing.Point(160, 56);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.ReadOnly = true;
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
            this.txtMiddleName.ReadOnly = true;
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
            this.lblSurname.Text = "Surname";
            //
            // txtSurname
            //
            this.txtSurname.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSurname.Location = new System.Drawing.Point(160, 88);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.ReadOnly = true;
            this.txtSurname.Size = new System.Drawing.Size(200, 27);
            this.txtSurname.TabIndex = 7;
            //
            // lblSSSNo
            //
            this.lblSSSNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSSSNo.Location = new System.Drawing.Point(368, 88);
            this.lblSSSNo.Name = "lblSSSNo";
            this.lblSSSNo.Size = new System.Drawing.Size(100, 27);
            this.lblSSSNo.TabIndex = 8;
            this.lblSSSNo.Text = "SSS No.";
            //
            // txtSSSNumber
            //
            this.txtSSSNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSSSNumber.Location = new System.Drawing.Point(472, 88);
            this.txtSSSNumber.Name = "txtSSSNumber";
            this.txtSSSNumber.ReadOnly = true;
            this.txtSSSNumber.Size = new System.Drawing.Size(115, 27);
            this.txtSSSNumber.TabIndex = 9;
            //
            // lblBirth
            //
            this.lblBirth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBirth.Location = new System.Drawing.Point(12, 120);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(145, 27);
            this.lblBirth.TabIndex = 10;
            this.lblBirth.Text = "Birth Date";
            //
            // txtBirthDate
            //
            this.txtBirthDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBirthDate.Location = new System.Drawing.Point(160, 120);
            this.txtBirthDate.Name = "txtBirthDate";
            this.txtBirthDate.ReadOnly = true;
            this.txtBirthDate.Size = new System.Drawing.Size(200, 27);
            this.txtBirthDate.TabIndex = 11;
            //
            // lblPhilHealthNo
            //
            this.lblPhilHealthNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhilHealthNo.Location = new System.Drawing.Point(368, 120);
            this.lblPhilHealthNo.Name = "lblPhilHealthNo";
            this.lblPhilHealthNo.Size = new System.Drawing.Size(100, 27);
            this.lblPhilHealthNo.TabIndex = 12;
            this.lblPhilHealthNo.Text = "PhilHealth No.";
            //
            // txtPhilHealthNumber
            //
            this.txtPhilHealthNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPhilHealthNumber.Location = new System.Drawing.Point(472, 120);
            this.txtPhilHealthNumber.Name = "txtPhilHealthNumber";
            this.txtPhilHealthNumber.ReadOnly = true;
            this.txtPhilHealthNumber.Size = new System.Drawing.Size(115, 27);
            this.txtPhilHealthNumber.TabIndex = 13;
            //
            // lblCompany
            //
            this.lblCompany.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCompany.Location = new System.Drawing.Point(12, 152);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(145, 27);
            this.lblCompany.TabIndex = 14;
            this.lblCompany.Text = "Company Name";
            //
            // txtCompanyName
            //
            this.txtCompanyName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCompanyName.Location = new System.Drawing.Point(160, 152);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.ReadOnly = true;
            this.txtCompanyName.Size = new System.Drawing.Size(200, 27);
            this.txtCompanyName.TabIndex = 15;
            //
            // lblPagIBIGNo
            //
            this.lblPagIBIGNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPagIBIGNo.Location = new System.Drawing.Point(368, 152);
            this.lblPagIBIGNo.Name = "lblPagIBIGNo";
            this.lblPagIBIGNo.Size = new System.Drawing.Size(100, 27);
            this.lblPagIBIGNo.TabIndex = 16;
            this.lblPagIBIGNo.Text = "Pag-IBIG No.";
            //
            // txtPagIBIGNumber
            //
            this.txtPagIBIGNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPagIBIGNumber.Location = new System.Drawing.Point(472, 152);
            this.txtPagIBIGNumber.Name = "txtPagIBIGNumber";
            this.txtPagIBIGNumber.ReadOnly = true;
            this.txtPagIBIGNumber.Size = new System.Drawing.Size(115, 27);
            this.txtPagIBIGNumber.TabIndex = 17;
            //
            // lblDept
            //
            this.lblDept.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDept.Location = new System.Drawing.Point(12, 184);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(145, 27);
            this.lblDept.TabIndex = 18;
            this.lblDept.Text = "Department";
            //
            // txtDepartment
            //
            this.txtDepartment.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDepartment.Location = new System.Drawing.Point(160, 184);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.ReadOnly = true;
            this.txtDepartment.Size = new System.Drawing.Size(200, 27);
            this.txtDepartment.TabIndex = 19;
            //
            // lblPos
            //
            this.lblPos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPos.Location = new System.Drawing.Point(368, 184);
            this.lblPos.Name = "lblPos";
            this.lblPos.Size = new System.Drawing.Size(100, 27);
            this.lblPos.TabIndex = 20;
            this.lblPos.Text = "Position";
            //
            // txtPosition
            //
            this.txtPosition.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPosition.Location = new System.Drawing.Point(472, 184);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.ReadOnly = true;
            this.txtPosition.Size = new System.Drawing.Size(115, 27);
            this.txtPosition.TabIndex = 21;
            //
            // lblBankAccount
            //
            this.lblBankAccount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBankAccount.Location = new System.Drawing.Point(12, 216);
            this.lblBankAccount.Name = "lblBankAccount";
            this.lblBankAccount.Size = new System.Drawing.Size(145, 27);
            this.lblBankAccount.TabIndex = 22;
            this.lblBankAccount.Text = "Bank Account";
            //
            // txtBankAccount
            //
            this.txtBankAccount.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBankAccount.Location = new System.Drawing.Point(160, 216);
            this.txtBankAccount.Name = "txtBankAccount";
            this.txtBankAccount.ReadOnly = true;
            this.txtBankAccount.Size = new System.Drawing.Size(200, 27);
            this.txtBankAccount.TabIndex = 23;
            //
            // grpEmployment
            //
            this.grpEmployment.Controls.Add(this.lblType);
            this.grpEmployment.Controls.Add(this.txtEmployeeType);
            this.grpEmployment.Controls.Add(this.lblTax);
            this.grpEmployment.Controls.Add(this.txtTaxStatus);
            this.grpEmployment.Controls.Add(this.lblEmpStatus);
            this.grpEmployment.Controls.Add(this.txtStatus);
            this.grpEmployment.Controls.Add(this.lblPayrollType);
            this.grpEmployment.Controls.Add(this.txtPayrollType);
            this.grpEmployment.Controls.Add(this.lblBranch);
            this.grpEmployment.Controls.Add(this.txtBranch);
            this.grpEmployment.Controls.Add(this.lblHireDate);
            this.grpEmployment.Controls.Add(this.txtHireDate);
            this.grpEmployment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEmployment.Location = new System.Drawing.Point(10, 318);
            this.grpEmployment.Name = "grpEmployment";
            this.grpEmployment.Size = new System.Drawing.Size(597, 130);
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
            this.lblType.Text = "Employee Type";
            //
            // txtEmployeeType
            //
            this.txtEmployeeType.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmployeeType.Location = new System.Drawing.Point(160, 24);
            this.txtEmployeeType.Name = "txtEmployeeType";
            this.txtEmployeeType.ReadOnly = true;
            this.txtEmployeeType.Size = new System.Drawing.Size(200, 27);
            this.txtEmployeeType.TabIndex = 1;
            //
            // lblTax
            //
            this.lblTax.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTax.Location = new System.Drawing.Point(368, 24);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(100, 27);
            this.lblTax.TabIndex = 2;
            this.lblTax.Text = "Tax Status";
            //
            // txtTaxStatus
            //
            this.txtTaxStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTaxStatus.Location = new System.Drawing.Point(472, 24);
            this.txtTaxStatus.Name = "txtTaxStatus";
            this.txtTaxStatus.ReadOnly = true;
            this.txtTaxStatus.Size = new System.Drawing.Size(115, 27);
            this.txtTaxStatus.TabIndex = 3;
            //
            // lblEmpStatus
            //
            this.lblEmpStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmpStatus.Location = new System.Drawing.Point(12, 56);
            this.lblEmpStatus.Name = "lblEmpStatus";
            this.lblEmpStatus.Size = new System.Drawing.Size(145, 27);
            this.lblEmpStatus.TabIndex = 4;
            this.lblEmpStatus.Text = "Employment Status";
            //
            // txtStatus
            //
            this.txtStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtStatus.ForeColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.txtStatus.Location = new System.Drawing.Point(160, 56);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(200, 27);
            this.txtStatus.TabIndex = 5;
            //
            // lblPayrollType
            //
            this.lblPayrollType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPayrollType.Location = new System.Drawing.Point(368, 56);
            this.lblPayrollType.Name = "lblPayrollType";
            this.lblPayrollType.Size = new System.Drawing.Size(100, 27);
            this.lblPayrollType.TabIndex = 6;
            this.lblPayrollType.Text = "Payroll Type";
            //
            // txtPayrollType
            //
            this.txtPayrollType.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPayrollType.Location = new System.Drawing.Point(472, 56);
            this.txtPayrollType.Name = "txtPayrollType";
            this.txtPayrollType.ReadOnly = true;
            this.txtPayrollType.Size = new System.Drawing.Size(115, 27);
            this.txtPayrollType.TabIndex = 7;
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
            // txtBranch
            //
            this.txtBranch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBranch.Location = new System.Drawing.Point(160, 88);
            this.txtBranch.Name = "txtBranch";
            this.txtBranch.ReadOnly = true;
            this.txtBranch.Size = new System.Drawing.Size(200, 27);
            this.txtBranch.TabIndex = 9;
            //
            // lblHireDate
            //
            this.lblHireDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHireDate.Location = new System.Drawing.Point(368, 88);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.Size = new System.Drawing.Size(100, 27);
            this.lblHireDate.TabIndex = 10;
            this.lblHireDate.Text = "Hire Date";
            //
            // txtHireDate
            //
            this.txtHireDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtHireDate.Location = new System.Drawing.Point(472, 88);
            this.txtHireDate.Name = "txtHireDate";
            this.txtHireDate.ReadOnly = true;
            this.txtHireDate.Size = new System.Drawing.Size(115, 27);
            this.txtHireDate.TabIndex = 11;
            //
            // grpComp
            //
            this.grpComp.Controls.Add(this.lblSal);
            this.grpComp.Controls.Add(this.txtSalary);
            this.grpComp.Controls.Add(this.lblRate);
            this.grpComp.Controls.Add(this.txtRatePerDay);
            this.grpComp.Controls.Add(this.lblVL);
            this.grpComp.Controls.Add(this.txtVLCredit);
            this.grpComp.Controls.Add(this.lblSL);
            this.grpComp.Controls.Add(this.txtSLCredit);
            this.grpComp.Controls.Add(this.lblAllow);
            this.grpComp.Controls.Add(this.txtAllowance);
            this.grpComp.Controls.Add(this.lblLongevity);
            this.grpComp.Controls.Add(this.txtLongevityPay);
            this.grpComp.Controls.Add(this.lblGovBenefits);
            this.grpComp.Controls.Add(this.chkHasSSS);
            this.grpComp.Controls.Add(this.chkHasPhilHealth);
            this.grpComp.Controls.Add(this.chkHasPagIBIG);
            this.grpComp.Controls.Add(this.lblPhilHealthDef);
            this.grpComp.Controls.Add(this.txtPhilHealthDefault);
            this.grpComp.Controls.Add(this.lblPagIBIGDef);
            this.grpComp.Controls.Add(this.txtPagIBIGDefault);
            this.grpComp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpComp.Location = new System.Drawing.Point(617, 56);
            this.grpComp.Name = "grpComp";
            this.grpComp.Size = new System.Drawing.Size(597, 222);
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
            this.lblSal.Text = "Monthly Salary";
            //
            // txtSalary
            //
            this.txtSalary.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSalary.Location = new System.Drawing.Point(160, 24);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.ReadOnly = true;
            this.txtSalary.Size = new System.Drawing.Size(200, 27);
            this.txtSalary.TabIndex = 1;
            //
            // lblRate
            //
            this.lblRate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRate.Location = new System.Drawing.Point(12, 56);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(145, 27);
            this.lblRate.TabIndex = 2;
            this.lblRate.Text = "Rate Per Day";
            //
            // txtRatePerDay
            //
            this.txtRatePerDay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtRatePerDay.Location = new System.Drawing.Point(160, 56);
            this.txtRatePerDay.Name = "txtRatePerDay";
            this.txtRatePerDay.ReadOnly = true;
            this.txtRatePerDay.Size = new System.Drawing.Size(200, 27);
            this.txtRatePerDay.TabIndex = 3;
            //
            // lblVL
            //
            this.lblVL.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVL.Location = new System.Drawing.Point(12, 88);
            this.lblVL.Name = "lblVL";
            this.lblVL.Size = new System.Drawing.Size(145, 27);
            this.lblVL.TabIndex = 4;
            this.lblVL.Text = "VL Credits";
            //
            // txtVLCredit
            //
            this.txtVLCredit.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtVLCredit.Location = new System.Drawing.Point(160, 88);
            this.txtVLCredit.Name = "txtVLCredit";
            this.txtVLCredit.ReadOnly = true;
            this.txtVLCredit.Size = new System.Drawing.Size(200, 27);
            this.txtVLCredit.TabIndex = 5;
            //
            // lblSL
            //
            this.lblSL.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSL.Location = new System.Drawing.Point(368, 88);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(100, 27);
            this.lblSL.TabIndex = 6;
            this.lblSL.Text = "SL Credits";
            //
            // txtSLCredit
            //
            this.txtSLCredit.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSLCredit.Location = new System.Drawing.Point(472, 88);
            this.txtSLCredit.Name = "txtSLCredit";
            this.txtSLCredit.ReadOnly = true;
            this.txtSLCredit.Size = new System.Drawing.Size(115, 27);
            this.txtSLCredit.TabIndex = 7;
            //
            // lblAllow
            //
            this.lblAllow.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAllow.Location = new System.Drawing.Point(12, 120);
            this.lblAllow.Name = "lblAllow";
            this.lblAllow.Size = new System.Drawing.Size(145, 27);
            this.lblAllow.TabIndex = 8;
            this.lblAllow.Text = "Daily Allow. Rate";
            //
            // txtAllowance
            //
            this.txtAllowance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAllowance.Location = new System.Drawing.Point(160, 120);
            this.txtAllowance.Name = "txtAllowance";
            this.txtAllowance.ReadOnly = true;
            this.txtAllowance.Size = new System.Drawing.Size(200, 27);
            this.txtAllowance.TabIndex = 9;
            //
            // lblLongevity
            //
            this.lblLongevity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLongevity.Location = new System.Drawing.Point(368, 120);
            this.lblLongevity.Name = "lblLongevity";
            this.lblLongevity.Size = new System.Drawing.Size(100, 27);
            this.lblLongevity.TabIndex = 10;
            this.lblLongevity.Text = "Longevity Pay";
            //
            // txtLongevityPay
            //
            this.txtLongevityPay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLongevityPay.Location = new System.Drawing.Point(472, 120);
            this.txtLongevityPay.Name = "txtLongevityPay";
            this.txtLongevityPay.ReadOnly = true;
            this.txtLongevityPay.Size = new System.Drawing.Size(115, 27);
            this.txtLongevityPay.TabIndex = 11;
            //
            // lblGovBenefits
            //
            this.lblGovBenefits.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGovBenefits.Location = new System.Drawing.Point(12, 152);
            this.lblGovBenefits.Name = "lblGovBenefits";
            this.lblGovBenefits.Size = new System.Drawing.Size(145, 27);
            this.lblGovBenefits.TabIndex = 12;
            this.lblGovBenefits.Text = "Gov. Benefits";
            //
            // chkHasSSS
            //
            this.chkHasSSS.AutoCheck = false;
            this.chkHasSSS.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHasSSS.Location = new System.Drawing.Point(160, 154);
            this.chkHasSSS.Name = "chkHasSSS";
            this.chkHasSSS.Size = new System.Drawing.Size(60, 24);
            this.chkHasSSS.TabIndex = 13;
            this.chkHasSSS.Text = "SSS";
            //
            // chkHasPhilHealth
            //
            this.chkHasPhilHealth.AutoCheck = false;
            this.chkHasPhilHealth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHasPhilHealth.Location = new System.Drawing.Point(230, 154);
            this.chkHasPhilHealth.Name = "chkHasPhilHealth";
            this.chkHasPhilHealth.Size = new System.Drawing.Size(100, 24);
            this.chkHasPhilHealth.TabIndex = 14;
            this.chkHasPhilHealth.Text = "PhilHealth";
            //
            // chkHasPagIBIG
            //
            this.chkHasPagIBIG.AutoCheck = false;
            this.chkHasPagIBIG.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHasPagIBIG.Location = new System.Drawing.Point(340, 154);
            this.chkHasPagIBIG.Name = "chkHasPagIBIG";
            this.chkHasPagIBIG.Size = new System.Drawing.Size(95, 24);
            this.chkHasPagIBIG.TabIndex = 15;
            this.chkHasPagIBIG.Text = "Pag-IBIG";
            //
            // lblPhilHealthDef
            //
            this.lblPhilHealthDef.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhilHealthDef.Location = new System.Drawing.Point(12, 184);
            this.lblPhilHealthDef.Name = "lblPhilHealthDef";
            this.lblPhilHealthDef.Size = new System.Drawing.Size(145, 27);
            this.lblPhilHealthDef.TabIndex = 16;
            this.lblPhilHealthDef.Text = "PhilHealth Default";
            //
            // txtPhilHealthDefault
            //
            this.txtPhilHealthDefault.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPhilHealthDefault.Location = new System.Drawing.Point(160, 184);
            this.txtPhilHealthDefault.Name = "txtPhilHealthDefault";
            this.txtPhilHealthDefault.ReadOnly = true;
            this.txtPhilHealthDefault.Size = new System.Drawing.Size(200, 27);
            this.txtPhilHealthDefault.TabIndex = 17;
            //
            // lblPagIBIGDef
            //
            this.lblPagIBIGDef.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPagIBIGDef.Location = new System.Drawing.Point(368, 184);
            this.lblPagIBIGDef.Name = "lblPagIBIGDef";
            this.lblPagIBIGDef.Size = new System.Drawing.Size(100, 27);
            this.lblPagIBIGDef.TabIndex = 18;
            this.lblPagIBIGDef.Text = "Pag-IBIG Default";
            //
            // txtPagIBIGDefault
            //
            this.txtPagIBIGDefault.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPagIBIGDefault.Location = new System.Drawing.Point(472, 184);
            this.txtPagIBIGDefault.Name = "txtPagIBIGDefault";
            this.txtPagIBIGDefault.ReadOnly = true;
            this.txtPagIBIGDefault.Size = new System.Drawing.Size(115, 27);
            this.txtPagIBIGDefault.TabIndex = 19;
            //
            // btnClose
            //
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1117, 458);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(97, 32);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // FrmEmployeeView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 502);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpPersonal);
            this.Controls.Add(this.grpEmployment);
            this.Controls.Add(this.grpComp);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmEmployeeView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Employee Details";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpPersonal.ResumeLayout(false);
            this.grpPersonal.PerformLayout();
            this.grpEmployment.ResumeLayout(false);
            this.grpEmployment.PerformLayout();
            this.grpComp.ResumeLayout(false);
            this.grpComp.PerformLayout();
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
        private System.Windows.Forms.Label lblSSSNo;
        private System.Windows.Forms.TextBox txtSSSNumber;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.Label lblPhilHealthNo;
        private System.Windows.Forms.TextBox txtPhilHealthNumber;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblPagIBIGNo;
        private System.Windows.Forms.TextBox txtPagIBIGNumber;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblPos;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblBankAccount;
        private System.Windows.Forms.TextBox txtBankAccount;
        private System.Windows.Forms.GroupBox grpEmployment;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtEmployeeType;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.TextBox txtTaxStatus;
        private System.Windows.Forms.Label lblEmpStatus;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Label lblPayrollType;
        private System.Windows.Forms.TextBox txtPayrollType;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.TextBox txtBranch;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.TextBox txtHireDate;
        private System.Windows.Forms.GroupBox grpComp;
        private System.Windows.Forms.Label lblSal;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TextBox txtRatePerDay;
        private System.Windows.Forms.Label lblVL;
        private System.Windows.Forms.TextBox txtVLCredit;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.TextBox txtSLCredit;
        private System.Windows.Forms.Label lblAllow;
        private System.Windows.Forms.TextBox txtAllowance;
        private System.Windows.Forms.Label lblLongevity;
        private System.Windows.Forms.TextBox txtLongevityPay;
        private System.Windows.Forms.Label lblGovBenefits;
        private System.Windows.Forms.CheckBox chkHasSSS;
        private System.Windows.Forms.CheckBox chkHasPhilHealth;
        private System.Windows.Forms.CheckBox chkHasPagIBIG;
        private System.Windows.Forms.Label lblPhilHealthDef;
        private System.Windows.Forms.TextBox txtPhilHealthDefault;
        private System.Windows.Forms.Label lblPagIBIGDef;
        private System.Windows.Forms.TextBox txtPagIBIGDefault;
        private System.Windows.Forms.Button btnClose;
    }
}
