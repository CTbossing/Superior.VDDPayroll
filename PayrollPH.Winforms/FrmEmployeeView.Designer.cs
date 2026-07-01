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
            grpPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpPersonal.Location = new Point(10, 62);
            grpPersonal.Name = "grpPersonal";
            grpPersonal.Size = new Size(597, 160);
            grpPersonal.TabIndex = 1;
            grpPersonal.TabStop = false;
            grpPersonal.Text = "Personal Information";
            // 
            // lblEmpNo
            // 
            lblEmpNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpNo.ForeColor = Color.FromArgb(70, 70, 70);
            lblEmpNo.Location = new Point(12, 25);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(165, 23);
            lblEmpNo.TabIndex = 0;
            lblEmpNo.Text = "Employee No.:";
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.BackColor = Color.FromArgb(245, 247, 250);
            txtEmployeeNumber.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeNumber.Font = new Font("Segoe UI", 9F);
            txtEmployeeNumber.Location = new Point(180, 22);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.ReadOnly = true;
            txtEmployeeNumber.Size = new Size(395, 23);
            txtEmployeeNumber.TabIndex = 1;
            // 
            // lblFirst
            // 
            lblFirst.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFirst.ForeColor = Color.FromArgb(70, 70, 70);
            lblFirst.Location = new Point(12, 51);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(165, 23);
            lblFirst.TabIndex = 2;
            lblFirst.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = Color.FromArgb(245, 247, 250);
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 9F);
            txtFirstName.Location = new Point(180, 48);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.ReadOnly = true;
            txtFirstName.Size = new Size(395, 23);
            txtFirstName.TabIndex = 3;
            // 
            // lblMiddle
            // 
            lblMiddle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMiddle.ForeColor = Color.FromArgb(70, 70, 70);
            lblMiddle.Location = new Point(12, 77);
            lblMiddle.Name = "lblMiddle";
            lblMiddle.Size = new Size(165, 23);
            lblMiddle.TabIndex = 4;
            lblMiddle.Text = "Middle Name:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.BackColor = Color.FromArgb(245, 247, 250);
            txtMiddleName.BorderStyle = BorderStyle.FixedSingle;
            txtMiddleName.Font = new Font("Segoe UI", 9F);
            txtMiddleName.Location = new Point(180, 74);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.ReadOnly = true;
            txtMiddleName.Size = new Size(395, 23);
            txtMiddleName.TabIndex = 5;
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSurname.ForeColor = Color.FromArgb(70, 70, 70);
            lblSurname.Location = new Point(12, 103);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(165, 23);
            lblSurname.TabIndex = 6;
            lblSurname.Text = "Surname:";
            // 
            // txtSurname
            // 
            txtSurname.BackColor = Color.FromArgb(245, 247, 250);
            txtSurname.BorderStyle = BorderStyle.FixedSingle;
            txtSurname.Font = new Font("Segoe UI", 9F);
            txtSurname.Location = new Point(180, 100);
            txtSurname.Name = "txtSurname";
            txtSurname.ReadOnly = true;
            txtSurname.Size = new Size(395, 23);
            txtSurname.TabIndex = 7;
            // 
            // lblBirth
            // 
            lblBirth.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBirth.ForeColor = Color.FromArgb(70, 70, 70);
            lblBirth.Location = new Point(12, 129);
            lblBirth.Name = "lblBirth";
            lblBirth.Size = new Size(165, 23);
            lblBirth.TabIndex = 8;
            lblBirth.Text = "Birthdate:";
            // 
            // txtBirthDate
            // 
            txtBirthDate.BackColor = Color.FromArgb(245, 247, 250);
            txtBirthDate.BorderStyle = BorderStyle.FixedSingle;
            txtBirthDate.Font = new Font("Segoe UI", 9F);
            txtBirthDate.Location = new Point(180, 126);
            txtBirthDate.Name = "txtBirthDate";
            txtBirthDate.ReadOnly = true;
            txtBirthDate.Size = new Size(395, 23);
            txtBirthDate.TabIndex = 9;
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
            grpEmployment.Controls.Add(lblActive);
            grpEmployment.Controls.Add(lblActiveStatus);
            grpEmployment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEmployment.Location = new Point(10, 232);
            grpEmployment.Name = "grpEmployment";
            grpEmployment.Size = new Size(597, 187);
            grpEmployment.TabIndex = 2;
            grpEmployment.TabStop = false;
            grpEmployment.Text = "Employment Information";
            // 
            // lblCompany
            // 
            lblCompany.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCompany.ForeColor = Color.FromArgb(70, 70, 70);
            lblCompany.Location = new Point(12, 25);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(165, 23);
            lblCompany.TabIndex = 0;
            lblCompany.Text = "Company:";
            // 
            // txtCompanyName
            // 
            txtCompanyName.BackColor = Color.FromArgb(245, 247, 250);
            txtCompanyName.BorderStyle = BorderStyle.FixedSingle;
            txtCompanyName.Font = new Font("Segoe UI", 9F);
            txtCompanyName.Location = new Point(180, 22);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.ReadOnly = true;
            txtCompanyName.Size = new Size(395, 23);
            txtCompanyName.TabIndex = 1;
            // 
            // lblDept
            // 
            lblDept.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDept.ForeColor = Color.FromArgb(70, 70, 70);
            lblDept.Location = new Point(12, 51);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(165, 23);
            lblDept.TabIndex = 2;
            lblDept.Text = "Department:";
            // 
            // txtDepartment
            // 
            txtDepartment.BackColor = Color.FromArgb(245, 247, 250);
            txtDepartment.BorderStyle = BorderStyle.FixedSingle;
            txtDepartment.Font = new Font("Segoe UI", 9F);
            txtDepartment.Location = new Point(180, 48);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.ReadOnly = true;
            txtDepartment.Size = new Size(395, 23);
            txtDepartment.TabIndex = 3;
            // 
            // lblPos
            // 
            lblPos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPos.ForeColor = Color.FromArgb(70, 70, 70);
            lblPos.Location = new Point(12, 77);
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(165, 23);
            lblPos.TabIndex = 4;
            lblPos.Text = "Position:";
            // 
            // txtPosition
            // 
            txtPosition.BackColor = Color.FromArgb(245, 247, 250);
            txtPosition.BorderStyle = BorderStyle.FixedSingle;
            txtPosition.Font = new Font("Segoe UI", 9F);
            txtPosition.Location = new Point(180, 74);
            txtPosition.Name = "txtPosition";
            txtPosition.ReadOnly = true;
            txtPosition.Size = new Size(395, 23);
            txtPosition.TabIndex = 5;
            // 
            // lblType
            // 
            lblType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblType.ForeColor = Color.FromArgb(70, 70, 70);
            lblType.Location = new Point(12, 103);
            lblType.Name = "lblType";
            lblType.Size = new Size(165, 23);
            lblType.TabIndex = 6;
            lblType.Text = "Employee Type:";
            // 
            // txtEmployeeType
            // 
            txtEmployeeType.BackColor = Color.FromArgb(245, 247, 250);
            txtEmployeeType.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeType.Font = new Font("Segoe UI", 9F);
            txtEmployeeType.Location = new Point(180, 100);
            txtEmployeeType.Name = "txtEmployeeType";
            txtEmployeeType.ReadOnly = true;
            txtEmployeeType.Size = new Size(395, 23);
            txtEmployeeType.TabIndex = 7;
            // 
            // lblTax
            // 
            lblTax.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTax.ForeColor = Color.FromArgb(70, 70, 70);
            lblTax.Location = new Point(12, 129);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(165, 23);
            lblTax.TabIndex = 8;
            lblTax.Text = "Tax Status:";
            // 
            // txtTaxStatus
            // 
            txtTaxStatus.BackColor = Color.FromArgb(245, 247, 250);
            txtTaxStatus.BorderStyle = BorderStyle.FixedSingle;
            txtTaxStatus.Font = new Font("Segoe UI", 9F);
            txtTaxStatus.Location = new Point(180, 126);
            txtTaxStatus.Name = "txtTaxStatus";
            txtTaxStatus.ReadOnly = true;
            txtTaxStatus.Size = new Size(395, 23);
            txtTaxStatus.TabIndex = 9;
            // 
            // lblActive
            // 
            lblActive.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblActive.ForeColor = Color.FromArgb(70, 70, 70);
            lblActive.Location = new Point(12, 155);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(165, 23);
            lblActive.TabIndex = 10;
            lblActive.Text = "Employment Status:";
            // 
            // lblActiveStatus
            // 
            lblActiveStatus.AutoSize = true;
            lblActiveStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblActiveStatus.ForeColor = Color.FromArgb(0, 122, 204);
            lblActiveStatus.Location = new Point(180, 152);
            lblActiveStatus.Name = "lblActiveStatus";
            lblActiveStatus.Size = new Size(0, 15);
            lblActiveStatus.TabIndex = 11;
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
            grpComp.Location = new Point(10, 425);
            grpComp.Name = "grpComp";
            grpComp.Size = new Size(597, 110);
            grpComp.TabIndex = 3;
            grpComp.TabStop = false;
            grpComp.Text = "Compensation & Leave Credits";
            // 
            // lblSalary
            // 
            lblSalary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalary.ForeColor = Color.FromArgb(70, 70, 70);
            lblSalary.Location = new Point(12, 25);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(165, 23);
            lblSalary.TabIndex = 0;
            lblSalary.Text = "Monthly Salary:";
            // 
            // txtSalary
            // 
            txtSalary.BackColor = Color.FromArgb(245, 247, 250);
            txtSalary.BorderStyle = BorderStyle.FixedSingle;
            txtSalary.Font = new Font("Segoe UI", 9F);
            txtSalary.Location = new Point(180, 22);
            txtSalary.Name = "txtSalary";
            txtSalary.ReadOnly = true;
            txtSalary.Size = new Size(395, 23);
            txtSalary.TabIndex = 1;
            // 
            // lblRate
            // 
            lblRate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRate.ForeColor = Color.FromArgb(70, 70, 70);
            lblRate.Location = new Point(12, 51);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(165, 23);
            lblRate.TabIndex = 2;
            lblRate.Text = "Rate Per Day:";
            // 
            // txtRatePerDay
            // 
            txtRatePerDay.BackColor = Color.FromArgb(245, 247, 250);
            txtRatePerDay.BorderStyle = BorderStyle.FixedSingle;
            txtRatePerDay.Font = new Font("Segoe UI", 9F);
            txtRatePerDay.Location = new Point(180, 48);
            txtRatePerDay.Name = "txtRatePerDay";
            txtRatePerDay.ReadOnly = true;
            txtRatePerDay.Size = new Size(395, 23);
            txtRatePerDay.TabIndex = 3;
            // 
            // lblVL
            // 
            lblVL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVL.ForeColor = Color.FromArgb(70, 70, 70);
            lblVL.Location = new Point(12, 77);
            lblVL.Name = "lblVL";
            lblVL.Size = new Size(165, 23);
            lblVL.TabIndex = 4;
            lblVL.Text = "VL Credits:";
            // 
            // txtVLCredit
            // 
            txtVLCredit.BackColor = Color.FromArgb(245, 247, 250);
            txtVLCredit.BorderStyle = BorderStyle.FixedSingle;
            txtVLCredit.Font = new Font("Segoe UI", 9F);
            txtVLCredit.Location = new Point(180, 74);
            txtVLCredit.Name = "txtVLCredit";
            txtVLCredit.ReadOnly = true;
            txtVLCredit.Size = new Size(185, 23);
            txtVLCredit.TabIndex = 5;
            // 
            // lblSL
            // 
            lblSL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSL.ForeColor = Color.FromArgb(70, 70, 70);
            lblSL.Location = new Point(380, 77);
            lblSL.Name = "lblSL";
            lblSL.Size = new Size(85, 23);
            lblSL.TabIndex = 6;
            lblSL.Text = "SL Credits:";
            // 
            // txtSLCredit
            // 
            txtSLCredit.BackColor = Color.FromArgb(245, 247, 250);
            txtSLCredit.BorderStyle = BorderStyle.FixedSingle;
            txtSLCredit.Font = new Font("Segoe UI", 9F);
            txtSLCredit.Location = new Point(470, 74);
            txtSLCredit.Name = "txtSLCredit";
            txtSLCredit.ReadOnly = true;
            txtSLCredit.Size = new Size(105, 23);
            txtSLCredit.TabIndex = 7;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(0, 122, 204);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(510, 554);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(97, 30);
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
            ClientSize = new Size(620, 600);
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
