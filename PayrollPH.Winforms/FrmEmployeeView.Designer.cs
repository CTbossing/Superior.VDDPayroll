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
            txtBirthDate = new TextBox();
            lblSSSNo = new Label();
            txtSSSNumber = new TextBox();
            lblPhilHealthNo = new Label();
            txtPhilHealthNumber = new TextBox();
            lblPagIBIGNo = new Label();
            txtPagIBIGNumber = new TextBox();
            grpEmployment = new GroupBox();
            lblCompany = new Label();
            txtCompanyName = new TextBox();
            lblDept = new Label();
            txtDepartment = new TextBox();
            lblPos = new Label();
            txtPosition = new TextBox();
            lblType = new Label();
            txtEmployeeType = new TextBox();
            lblTax = new Label();
            txtTaxStatus = new TextBox();
            lblHireDate = new Label();
            txtHireDate = new TextBox();
            lblActive = new Label();
            lblActiveStatus = new Label();
            grpComp = new GroupBox();
            lblSalary = new Label();
            txtSalary = new TextBox();
            lblRate = new Label();
            txtRatePerDay = new TextBox();
            lblVL = new Label();
            txtVLCredit = new TextBox();
            lblSL = new Label();
            txtSLCredit = new TextBox();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            grpPersonal.SuspendLayout();
            grpEmployment.SuspendLayout();
            grpComp.SuspendLayout();
            SuspendLayout();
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
            lblHeader.Location = new Point(16, 14);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(158, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Employee Details";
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
            grpPersonal.Controls.Add(txtBirthDate);
            grpPersonal.Controls.Add(lblSSSNo);
            grpPersonal.Controls.Add(txtSSSNumber);
            grpPersonal.Controls.Add(lblPhilHealthNo);
            grpPersonal.Controls.Add(txtPhilHealthNumber);
            grpPersonal.Controls.Add(lblPagIBIGNo);
            grpPersonal.Controls.Add(txtPagIBIGNumber);
            grpPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpPersonal.Location = new Point(10, 62);
            grpPersonal.Name = "grpPersonal";
            grpPersonal.Size = new Size(597, 302);
            grpPersonal.TabIndex = 1;
            grpPersonal.TabStop = false;
            grpPersonal.Text = "Personal Information";
            //
            // lblEmpNo
            //
            lblEmpNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmpNo.ForeColor = Color.FromArgb(70, 70, 70);
            lblEmpNo.Location = new Point(12, 24);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(165, 27);
            lblEmpNo.TabIndex = 0;
            lblEmpNo.Text = "Employee No.:";
            //
            // txtEmployeeNumber
            //
            txtEmployeeNumber.BackColor = Color.FromArgb(245, 247, 250);
            txtEmployeeNumber.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeNumber.Font = new Font("Segoe UI", 11F);
            txtEmployeeNumber.Location = new Point(180, 24);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.ReadOnly = true;
            txtEmployeeNumber.Size = new Size(395, 27);
            txtEmployeeNumber.TabIndex = 1;
            //
            // lblFirst
            //
            lblFirst.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFirst.ForeColor = Color.FromArgb(70, 70, 70);
            lblFirst.Location = new Point(12, 58);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(165, 27);
            lblFirst.TabIndex = 2;
            lblFirst.Text = "First Name:";
            //
            // txtFirstName
            //
            txtFirstName.BackColor = Color.FromArgb(245, 247, 250);
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(180, 58);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.ReadOnly = true;
            txtFirstName.Size = new Size(395, 27);
            txtFirstName.TabIndex = 3;
            //
            // lblMiddle
            //
            lblMiddle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMiddle.ForeColor = Color.FromArgb(70, 70, 70);
            lblMiddle.Location = new Point(12, 92);
            lblMiddle.Name = "lblMiddle";
            lblMiddle.Size = new Size(165, 27);
            lblMiddle.TabIndex = 4;
            lblMiddle.Text = "Middle Name:";
            //
            // txtMiddleName
            //
            txtMiddleName.BackColor = Color.FromArgb(245, 247, 250);
            txtMiddleName.BorderStyle = BorderStyle.FixedSingle;
            txtMiddleName.Font = new Font("Segoe UI", 11F);
            txtMiddleName.Location = new Point(180, 92);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.ReadOnly = true;
            txtMiddleName.Size = new Size(395, 27);
            txtMiddleName.TabIndex = 5;
            //
            // lblSurname
            //
            lblSurname.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSurname.ForeColor = Color.FromArgb(70, 70, 70);
            lblSurname.Location = new Point(12, 126);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(165, 27);
            lblSurname.TabIndex = 6;
            lblSurname.Text = "Surname:";
            //
            // txtSurname
            //
            txtSurname.BackColor = Color.FromArgb(245, 247, 250);
            txtSurname.BorderStyle = BorderStyle.FixedSingle;
            txtSurname.Font = new Font("Segoe UI", 11F);
            txtSurname.Location = new Point(180, 126);
            txtSurname.Name = "txtSurname";
            txtSurname.ReadOnly = true;
            txtSurname.Size = new Size(395, 27);
            txtSurname.TabIndex = 7;
            //
            // lblBirth
            //
            lblBirth.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBirth.ForeColor = Color.FromArgb(70, 70, 70);
            lblBirth.Location = new Point(12, 160);
            lblBirth.Name = "lblBirth";
            lblBirth.Size = new Size(165, 27);
            lblBirth.TabIndex = 8;
            lblBirth.Text = "Birthdate:";
            //
            // txtBirthDate
            //
            txtBirthDate.BackColor = Color.FromArgb(245, 247, 250);
            txtBirthDate.BorderStyle = BorderStyle.FixedSingle;
            txtBirthDate.Font = new Font("Segoe UI", 11F);
            txtBirthDate.Location = new Point(180, 160);
            txtBirthDate.Name = "txtBirthDate";
            txtBirthDate.ReadOnly = true;
            txtBirthDate.Size = new Size(395, 27);
            txtBirthDate.TabIndex = 9;
            //
            // lblSSSNo
            //
            lblSSSNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSSSNo.ForeColor = Color.FromArgb(70, 70, 70);
            lblSSSNo.Location = new Point(12, 194);
            lblSSSNo.Name = "lblSSSNo";
            lblSSSNo.Size = new Size(165, 27);
            lblSSSNo.TabIndex = 10;
            lblSSSNo.Text = "SSS Number:";
            //
            // txtSSSNumber
            //
            txtSSSNumber.BackColor = Color.FromArgb(245, 247, 250);
            txtSSSNumber.BorderStyle = BorderStyle.FixedSingle;
            txtSSSNumber.Font = new Font("Segoe UI", 11F);
            txtSSSNumber.Location = new Point(180, 194);
            txtSSSNumber.Name = "txtSSSNumber";
            txtSSSNumber.ReadOnly = true;
            txtSSSNumber.Size = new Size(395, 27);
            txtSSSNumber.TabIndex = 11;
            //
            // lblPhilHealthNo
            //
            lblPhilHealthNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhilHealthNo.ForeColor = Color.FromArgb(70, 70, 70);
            lblPhilHealthNo.Location = new Point(12, 228);
            lblPhilHealthNo.Name = "lblPhilHealthNo";
            lblPhilHealthNo.Size = new Size(165, 27);
            lblPhilHealthNo.TabIndex = 12;
            lblPhilHealthNo.Text = "PhilHealth Number:";
            //
            // txtPhilHealthNumber
            //
            txtPhilHealthNumber.BackColor = Color.FromArgb(245, 247, 250);
            txtPhilHealthNumber.BorderStyle = BorderStyle.FixedSingle;
            txtPhilHealthNumber.Font = new Font("Segoe UI", 11F);
            txtPhilHealthNumber.Location = new Point(180, 228);
            txtPhilHealthNumber.Name = "txtPhilHealthNumber";
            txtPhilHealthNumber.ReadOnly = true;
            txtPhilHealthNumber.Size = new Size(395, 27);
            txtPhilHealthNumber.TabIndex = 13;
            //
            // lblPagIBIGNo
            //
            lblPagIBIGNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPagIBIGNo.ForeColor = Color.FromArgb(70, 70, 70);
            lblPagIBIGNo.Location = new Point(12, 262);
            lblPagIBIGNo.Name = "lblPagIBIGNo";
            lblPagIBIGNo.Size = new Size(165, 27);
            lblPagIBIGNo.TabIndex = 14;
            lblPagIBIGNo.Text = "Pag-IBIG Number:";
            //
            // txtPagIBIGNumber
            //
            txtPagIBIGNumber.BackColor = Color.FromArgb(245, 247, 250);
            txtPagIBIGNumber.BorderStyle = BorderStyle.FixedSingle;
            txtPagIBIGNumber.Font = new Font("Segoe UI", 11F);
            txtPagIBIGNumber.Location = new Point(180, 262);
            txtPagIBIGNumber.Name = "txtPagIBIGNumber";
            txtPagIBIGNumber.ReadOnly = true;
            txtPagIBIGNumber.Size = new Size(395, 27);
            txtPagIBIGNumber.TabIndex = 15;
            //
            // grpEmployment
            //
            grpEmployment.Controls.Add(lblCompany);
            grpEmployment.Controls.Add(txtCompanyName);
            grpEmployment.Controls.Add(lblDept);
            grpEmployment.Controls.Add(txtDepartment);
            grpEmployment.Controls.Add(lblPos);
            grpEmployment.Controls.Add(txtPosition);
            grpEmployment.Controls.Add(lblType);
            grpEmployment.Controls.Add(txtEmployeeType);
            grpEmployment.Controls.Add(lblTax);
            grpEmployment.Controls.Add(txtTaxStatus);
            grpEmployment.Controls.Add(lblHireDate);
            grpEmployment.Controls.Add(txtHireDate);
            grpEmployment.Controls.Add(lblActive);
            grpEmployment.Controls.Add(lblActiveStatus);
            grpEmployment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEmployment.Location = new Point(10, 372);
            grpEmployment.Name = "grpEmployment";
            grpEmployment.Size = new Size(597, 268);
            grpEmployment.TabIndex = 2;
            grpEmployment.TabStop = false;
            grpEmployment.Text = "Employment Information";
            //
            // lblCompany
            //
            lblCompany.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCompany.ForeColor = Color.FromArgb(70, 70, 70);
            lblCompany.Location = new Point(12, 24);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(165, 27);
            lblCompany.TabIndex = 0;
            lblCompany.Text = "Company:";
            //
            // txtCompanyName
            //
            txtCompanyName.BackColor = Color.FromArgb(245, 247, 250);
            txtCompanyName.BorderStyle = BorderStyle.FixedSingle;
            txtCompanyName.Font = new Font("Segoe UI", 11F);
            txtCompanyName.Location = new Point(180, 24);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.ReadOnly = true;
            txtCompanyName.Size = new Size(395, 27);
            txtCompanyName.TabIndex = 1;
            //
            // lblDept
            //
            lblDept.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDept.ForeColor = Color.FromArgb(70, 70, 70);
            lblDept.Location = new Point(12, 58);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(165, 27);
            lblDept.TabIndex = 2;
            lblDept.Text = "Department:";
            //
            // txtDepartment
            //
            txtDepartment.BackColor = Color.FromArgb(245, 247, 250);
            txtDepartment.BorderStyle = BorderStyle.FixedSingle;
            txtDepartment.Font = new Font("Segoe UI", 11F);
            txtDepartment.Location = new Point(180, 58);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.ReadOnly = true;
            txtDepartment.Size = new Size(395, 27);
            txtDepartment.TabIndex = 3;
            //
            // lblPos
            //
            lblPos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPos.ForeColor = Color.FromArgb(70, 70, 70);
            lblPos.Location = new Point(12, 92);
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(165, 27);
            lblPos.TabIndex = 4;
            lblPos.Text = "Position:";
            //
            // txtPosition
            //
            txtPosition.BackColor = Color.FromArgb(245, 247, 250);
            txtPosition.BorderStyle = BorderStyle.FixedSingle;
            txtPosition.Font = new Font("Segoe UI", 11F);
            txtPosition.Location = new Point(180, 92);
            txtPosition.Name = "txtPosition";
            txtPosition.ReadOnly = true;
            txtPosition.Size = new Size(395, 27);
            txtPosition.TabIndex = 5;
            //
            // lblType
            //
            lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblType.ForeColor = Color.FromArgb(70, 70, 70);
            lblType.Location = new Point(12, 126);
            lblType.Name = "lblType";
            lblType.Size = new Size(165, 27);
            lblType.TabIndex = 6;
            lblType.Text = "Employee Type:";
            //
            // txtEmployeeType
            //
            txtEmployeeType.BackColor = Color.FromArgb(245, 247, 250);
            txtEmployeeType.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeType.Font = new Font("Segoe UI", 11F);
            txtEmployeeType.Location = new Point(180, 126);
            txtEmployeeType.Name = "txtEmployeeType";
            txtEmployeeType.ReadOnly = true;
            txtEmployeeType.Size = new Size(395, 27);
            txtEmployeeType.TabIndex = 7;
            //
            // lblTax
            //
            lblTax.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTax.ForeColor = Color.FromArgb(70, 70, 70);
            lblTax.Location = new Point(12, 160);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(165, 27);
            lblTax.TabIndex = 8;
            lblTax.Text = "Tax Status:";
            //
            // txtTaxStatus
            //
            txtTaxStatus.BackColor = Color.FromArgb(245, 247, 250);
            txtTaxStatus.BorderStyle = BorderStyle.FixedSingle;
            txtTaxStatus.Font = new Font("Segoe UI", 11F);
            txtTaxStatus.Location = new Point(180, 160);
            txtTaxStatus.Name = "txtTaxStatus";
            txtTaxStatus.ReadOnly = true;
            txtTaxStatus.Size = new Size(395, 27);
            txtTaxStatus.TabIndex = 9;
            //
            // lblHireDate
            //
            lblHireDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHireDate.ForeColor = Color.FromArgb(70, 70, 70);
            lblHireDate.Location = new Point(12, 194);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.Size = new Size(165, 27);
            lblHireDate.TabIndex = 10;
            lblHireDate.Text = "Hire Date:";
            //
            // txtHireDate
            //
            txtHireDate.BackColor = Color.FromArgb(245, 247, 250);
            txtHireDate.BorderStyle = BorderStyle.FixedSingle;
            txtHireDate.Font = new Font("Segoe UI", 11F);
            txtHireDate.Location = new Point(180, 194);
            txtHireDate.Name = "txtHireDate";
            txtHireDate.ReadOnly = true;
            txtHireDate.Size = new Size(395, 27);
            txtHireDate.TabIndex = 11;
            //
            // lblActive
            //
            lblActive.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblActive.ForeColor = Color.FromArgb(70, 70, 70);
            lblActive.Location = new Point(12, 228);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(165, 27);
            lblActive.TabIndex = 12;
            lblActive.Text = "Employment Status:";
            //
            // lblActiveStatus
            //
            lblActiveStatus.AutoSize = true;
            lblActiveStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblActiveStatus.ForeColor = Color.FromArgb(0, 122, 204);
            lblActiveStatus.Location = new Point(180, 230);
            lblActiveStatus.Name = "lblActiveStatus";
            lblActiveStatus.Size = new Size(0, 20);
            lblActiveStatus.TabIndex = 13;
            //
            // grpComp
            //
            grpComp.Controls.Add(lblSalary);
            grpComp.Controls.Add(txtSalary);
            grpComp.Controls.Add(lblRate);
            grpComp.Controls.Add(txtRatePerDay);
            grpComp.Controls.Add(lblVL);
            grpComp.Controls.Add(txtVLCredit);
            grpComp.Controls.Add(lblSL);
            grpComp.Controls.Add(txtSLCredit);
            grpComp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpComp.Location = new Point(10, 648);
            grpComp.Name = "grpComp";
            grpComp.Size = new Size(597, 132);
            grpComp.TabIndex = 3;
            grpComp.TabStop = false;
            grpComp.Text = "Compensation & Leave Credits";
            //
            // lblSalary
            //
            lblSalary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSalary.ForeColor = Color.FromArgb(70, 70, 70);
            lblSalary.Location = new Point(12, 24);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(165, 27);
            lblSalary.TabIndex = 0;
            lblSalary.Text = "Monthly Salary:";
            //
            // txtSalary
            //
            txtSalary.BackColor = Color.FromArgb(245, 247, 250);
            txtSalary.BorderStyle = BorderStyle.FixedSingle;
            txtSalary.Font = new Font("Segoe UI", 11F);
            txtSalary.Location = new Point(180, 24);
            txtSalary.Name = "txtSalary";
            txtSalary.ReadOnly = true;
            txtSalary.Size = new Size(395, 27);
            txtSalary.TabIndex = 1;
            //
            // lblRate
            //
            lblRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRate.ForeColor = Color.FromArgb(70, 70, 70);
            lblRate.Location = new Point(12, 58);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(165, 27);
            lblRate.TabIndex = 2;
            lblRate.Text = "Rate Per Day:";
            //
            // txtRatePerDay
            //
            txtRatePerDay.BackColor = Color.FromArgb(245, 247, 250);
            txtRatePerDay.BorderStyle = BorderStyle.FixedSingle;
            txtRatePerDay.Font = new Font("Segoe UI", 11F);
            txtRatePerDay.Location = new Point(180, 58);
            txtRatePerDay.Name = "txtRatePerDay";
            txtRatePerDay.ReadOnly = true;
            txtRatePerDay.Size = new Size(395, 27);
            txtRatePerDay.TabIndex = 3;
            //
            // lblVL
            //
            lblVL.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVL.ForeColor = Color.FromArgb(70, 70, 70);
            lblVL.Location = new Point(12, 92);
            lblVL.Name = "lblVL";
            lblVL.Size = new Size(165, 27);
            lblVL.TabIndex = 4;
            lblVL.Text = "VL Credits:";
            //
            // txtVLCredit
            //
            txtVLCredit.BackColor = Color.FromArgb(245, 247, 250);
            txtVLCredit.BorderStyle = BorderStyle.FixedSingle;
            txtVLCredit.Font = new Font("Segoe UI", 11F);
            txtVLCredit.Location = new Point(180, 92);
            txtVLCredit.Name = "txtVLCredit";
            txtVLCredit.ReadOnly = true;
            txtVLCredit.Size = new Size(185, 27);
            txtVLCredit.TabIndex = 5;
            //
            // lblSL
            //
            lblSL.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSL.ForeColor = Color.FromArgb(70, 70, 70);
            lblSL.Location = new Point(380, 92);
            lblSL.Name = "lblSL";
            lblSL.Size = new Size(85, 27);
            lblSL.TabIndex = 6;
            lblSL.Text = "SL Credits:";
            //
            // txtSLCredit
            //
            txtSLCredit.BackColor = Color.FromArgb(245, 247, 250);
            txtSLCredit.BorderStyle = BorderStyle.FixedSingle;
            txtSLCredit.Font = new Font("Segoe UI", 11F);
            txtSLCredit.Location = new Point(470, 92);
            txtSLCredit.Name = "txtSLCredit";
            txtSLCredit.ReadOnly = true;
            txtSLCredit.Size = new Size(105, 27);
            txtSLCredit.TabIndex = 7;
            //
            // btnClose
            //
            btnClose.BackColor = Color.FromArgb(0, 122, 204);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(510, 790);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(97, 32);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            //
            // FrmEmployeeView
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(620, 834);
            Controls.Add(pnlHeader);
            Controls.Add(grpPersonal);
            Controls.Add(grpEmployment);
            Controls.Add(grpComp);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEmployeeView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Employee Details";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpPersonal.ResumeLayout(false);
            grpPersonal.PerformLayout();
            grpEmployment.ResumeLayout(false);
            grpEmployment.PerformLayout();
            grpComp.ResumeLayout(false);
            grpComp.PerformLayout();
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
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.Label lblSSSNo;
        private System.Windows.Forms.TextBox txtSSSNumber;
        private System.Windows.Forms.Label lblPhilHealthNo;
        private System.Windows.Forms.TextBox txtPhilHealthNumber;
        private System.Windows.Forms.Label lblPagIBIGNo;
        private System.Windows.Forms.TextBox txtPagIBIGNumber;
        private System.Windows.Forms.GroupBox grpEmployment;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblPos;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtEmployeeType;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.TextBox txtTaxStatus;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.TextBox txtHireDate;
        private System.Windows.Forms.Label lblActive;
        private System.Windows.Forms.Label lblActiveStatus;
        private System.Windows.Forms.GroupBox grpComp;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TextBox txtRatePerDay;
        private System.Windows.Forms.Label lblVL;
        private System.Windows.Forms.TextBox txtVLCredit;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.TextBox txtSLCredit;
        private System.Windows.Forms.Button btnClose;
    }
}
