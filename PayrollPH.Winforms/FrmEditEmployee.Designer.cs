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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 760);
            this.Text = "Edit Employee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ── Declare controls ──────────────────────────────────────────
            txtEmployeeNumber = new System.Windows.Forms.TextBox();
            txtFirstName = new System.Windows.Forms.TextBox();
            txtMiddleName = new System.Windows.Forms.TextBox();
            txtSurname = new System.Windows.Forms.TextBox();
            dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            txtDepartment = new System.Windows.Forms.TextBox();
            txtPosition = new System.Windows.Forms.TextBox();
            cboEmployeeType = new System.Windows.Forms.ComboBox();
            cboTaxStatus = new System.Windows.Forms.ComboBox();
            nudSalary = new System.Windows.Forms.NumericUpDown();
            nudRatePerDay = new System.Windows.Forms.NumericUpDown();
            nudVL = new System.Windows.Forms.NumericUpDown();
            nudSL = new System.Windows.Forms.NumericUpDown();
            chkIsActive = new System.Windows.Forms.CheckBox();
            txtRemarks = new System.Windows.Forms.TextBox();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)nudSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRatePerDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).BeginInit();
            this.SuspendLayout();

            // ════════════════════════════════════════════════════════════
            // HEADER PANEL
            // ════════════════════════════════════════════════════════════
            var pnlHeader = new System.Windows.Forms.Panel();
            pnlHeader.Left = 0;
            pnlHeader.Top = 0;
            pnlHeader.Width = 620;
            pnlHeader.Height = 52;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);

            var lblHeader = new System.Windows.Forms.Label();
            lblHeader.Text = "Edit Employee Details";
            lblHeader.Left = 16;
            lblHeader.Top = 12;
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblHeader);

            // ════════════════════════════════════════════════════════════
            // PERSONAL INFORMATION GROUP
            // ════════════════════════════════════════════════════════════
            var grpPersonal = new System.Windows.Forms.GroupBox();
            grpPersonal.Text = "Personal Information";
            grpPersonal.Left = 10;
            grpPersonal.Top = 62;
            grpPersonal.Width = 595;
            grpPersonal.Height = 195;
            grpPersonal.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            int lx = 12, fx = 160, fw = 190;

            var lblEmpNo = new System.Windows.Forms.Label();
            lblEmpNo.Text = "Employee No. *"; lblEmpNo.Left = lx; lblEmpNo.Top = 28;
            lblEmpNo.Width = 145; lblEmpNo.AutoSize = false;
            lblEmpNo.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtEmployeeNumber.Left = fx; txtEmployeeNumber.Top = 26; txtEmployeeNumber.Width = fw;
            txtEmployeeNumber.Font = new System.Drawing.Font("Segoe UI", 9f);
            txtEmployeeNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;

            var lblFirst = new System.Windows.Forms.Label();
            lblFirst.Text = "First Name *"; lblFirst.Left = lx; lblFirst.Top = 62;
            lblFirst.Width = 145; lblFirst.AutoSize = false;
            lblFirst.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtFirstName.Left = fx; txtFirstName.Top = 60; txtFirstName.Width = fw;
            txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblMiddle = new System.Windows.Forms.Label();
            lblMiddle.Text = "Middle Name"; lblMiddle.Left = 365; lblMiddle.Top = 62;
            lblMiddle.Width = 100; lblMiddle.AutoSize = false;
            lblMiddle.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtMiddleName.Left = 468; txtMiddleName.Top = 60; txtMiddleName.Width = 118;
            txtMiddleName.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblSurname = new System.Windows.Forms.Label();
            lblSurname.Text = "Surname *"; lblSurname.Left = lx; lblSurname.Top = 96;
            lblSurname.Width = 145; lblSurname.AutoSize = false;
            lblSurname.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtSurname.Left = fx; txtSurname.Top = 94; txtSurname.Width = fw;
            txtSurname.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblBirth = new System.Windows.Forms.Label();
            lblBirth.Text = "Birth Date"; lblBirth.Left = lx; lblBirth.Top = 130;
            lblBirth.Width = 145; lblBirth.AutoSize = false;
            lblBirth.Font = new System.Drawing.Font("Segoe UI", 9f);

            dtpBirthDate.Left = fx; dtpBirthDate.Top = 128; dtpBirthDate.Width = fw;
            dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpBirthDate.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblDept = new System.Windows.Forms.Label();
            lblDept.Text = "Department *"; lblDept.Left = lx; lblDept.Top = 164;
            lblDept.Width = 145; lblDept.AutoSize = false;
            lblDept.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtDepartment.Left = fx; txtDepartment.Top = 162; txtDepartment.Width = fw;
            txtDepartment.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblPos = new System.Windows.Forms.Label();
            lblPos.Text = "Position *"; lblPos.Left = 365; lblPos.Top = 164;
            lblPos.Width = 100; lblPos.AutoSize = false;
            lblPos.Font = new System.Drawing.Font("Segoe UI", 9f);

            txtPosition.Left = 468; txtPosition.Top = 162; txtPosition.Width = 118;
            txtPosition.Font = new System.Drawing.Font("Segoe UI", 9f);

            grpPersonal.Controls.Add(lblEmpNo); grpPersonal.Controls.Add(txtEmployeeNumber);
            grpPersonal.Controls.Add(lblFirst); grpPersonal.Controls.Add(txtFirstName);
            grpPersonal.Controls.Add(lblMiddle); grpPersonal.Controls.Add(txtMiddleName);
            grpPersonal.Controls.Add(lblSurname); grpPersonal.Controls.Add(txtSurname);
            grpPersonal.Controls.Add(lblBirth); grpPersonal.Controls.Add(dtpBirthDate);
            grpPersonal.Controls.Add(lblDept); grpPersonal.Controls.Add(txtDepartment);
            grpPersonal.Controls.Add(lblPos); grpPersonal.Controls.Add(txtPosition);

            // ════════════════════════════════════════════════════════════
            // EMPLOYMENT DETAILS GROUP
            // ════════════════════════════════════════════════════════════
            var grpEmployment = new System.Windows.Forms.GroupBox();
            grpEmployment.Text = "Employment Details";
            grpEmployment.Left = 10;
            grpEmployment.Top = 267;
            grpEmployment.Width = 595;
            grpEmployment.Height = 100;
            grpEmployment.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            var lblType = new System.Windows.Forms.Label();
            lblType.Text = "Employee Type *"; lblType.Left = lx; lblType.Top = 28;
            lblType.Width = 145; lblType.AutoSize = false;
            lblType.Font = new System.Drawing.Font("Segoe UI", 9f);

            cboEmployeeType.Left = fx; cboEmployeeType.Top = 26; cboEmployeeType.Width = fw;
            cboEmployeeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboEmployeeType.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblTax = new System.Windows.Forms.Label();
            lblTax.Text = "Tax Status *"; lblTax.Left = 365; lblTax.Top = 28;
            lblTax.Width = 100; lblTax.AutoSize = false;
            lblTax.Font = new System.Drawing.Font("Segoe UI", 9f);

            cboTaxStatus.Left = 468; cboTaxStatus.Top = 26; cboTaxStatus.Width = 118;
            cboTaxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTaxStatus.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblActive = new System.Windows.Forms.Label();
            lblActive.Text = "Active Status"; lblActive.Left = lx; lblActive.Top = 64;
            lblActive.Width = 145; lblActive.AutoSize = false;
            lblActive.Font = new System.Drawing.Font("Segoe UI", 9f);

            chkIsActive.Text = "Employee is Active";
            chkIsActive.Left = fx; chkIsActive.Top = 62; chkIsActive.AutoSize = true;
            chkIsActive.Font = new System.Drawing.Font("Segoe UI", 9f);

            grpEmployment.Controls.Add(lblType); grpEmployment.Controls.Add(cboEmployeeType);
            grpEmployment.Controls.Add(lblTax); grpEmployment.Controls.Add(cboTaxStatus);
            grpEmployment.Controls.Add(lblActive); grpEmployment.Controls.Add(chkIsActive);

            // ════════════════════════════════════════════════════════════
            // COMPENSATION & LEAVE CREDITS GROUP
            // ════════════════════════════════════════════════════════════
            var grpComp = new System.Windows.Forms.GroupBox();
            grpComp.Text = "Compensation & Leave Credits";
            grpComp.Left = 10;
            grpComp.Top = 377;
            grpComp.Width = 595;
            grpComp.Height = 155;
            grpComp.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            var lblSal = new System.Windows.Forms.Label();
            lblSal.Text = "Monthly Salary *"; lblSal.Left = lx; lblSal.Top = 28;
            lblSal.Width = 145; lblSal.AutoSize = false;
            lblSal.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudSalary.Left = fx; nudSalary.Top = 26; nudSalary.Width = fw;
            nudSalary.DecimalPlaces = 2; nudSalary.Increment = 500;
            nudSalary.ThousandsSeparator = true;
            nudSalary.Font = new System.Drawing.Font("Segoe UI", 9f);
            nudSalary.ValueChanged += new System.EventHandler(this.nudSalary_ValueChanged);

            var lblRate = new System.Windows.Forms.Label();
            lblRate.Text = "Rate Per Day *"; lblRate.Left = lx; lblRate.Top = 62;
            lblRate.Width = 145; lblRate.AutoSize = false;
            lblRate.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudRatePerDay.Left = fx; nudRatePerDay.Top = 60; nudRatePerDay.Width = fw;
            nudRatePerDay.DecimalPlaces = 2; nudRatePerDay.Increment = 100;
            nudRatePerDay.ThousandsSeparator = true;
            nudRatePerDay.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblAutoCalc = new System.Windows.Forms.Label();
            lblAutoCalc.Text = "(auto-computed from salary ÷ 22)";
            lblAutoCalc.Left = fx + fw + 6; lblAutoCalc.Top = 64; lblAutoCalc.AutoSize = true;
            lblAutoCalc.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Italic);
            lblAutoCalc.ForeColor = System.Drawing.Color.Gray;

            var lblVL = new System.Windows.Forms.Label();
            lblVL.Text = "VL Credits"; lblVL.Left = lx; lblVL.Top = 96;
            lblVL.Width = 145; lblVL.AutoSize = false;
            lblVL.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudVL.Left = fx; nudVL.Top = 94; nudVL.Width = fw;
            nudVL.DecimalPlaces = 2; nudVL.Increment = 1;
            nudVL.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblSL = new System.Windows.Forms.Label();
            lblSL.Text = "SL Credits"; lblSL.Left = 365; lblSL.Top = 96;
            lblSL.Width = 100; lblSL.AutoSize = false;
            lblSL.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudSL.Left = 468; nudSL.Top = 94; nudSL.Width = 118;
            nudSL.DecimalPlaces = 2; nudSL.Increment = 1;
            nudSL.Font = new System.Drawing.Font("Segoe UI", 9f);

            grpComp.Controls.Add(lblSal); grpComp.Controls.Add(nudSalary);
            grpComp.Controls.Add(lblRate); grpComp.Controls.Add(nudRatePerDay);
            grpComp.Controls.Add(lblAutoCalc);
            grpComp.Controls.Add(lblVL); grpComp.Controls.Add(nudVL);
            grpComp.Controls.Add(lblSL); grpComp.Controls.Add(nudSL);

            // ════════════════════════════════════════════════════════════
            // REMARKS GROUP
            // ════════════════════════════════════════════════════════════
            var grpRemarks = new System.Windows.Forms.GroupBox();
            grpRemarks.Text = "Edit Remarks *  (required — reason for editing)";
            grpRemarks.Left = 10;
            grpRemarks.Top = 542;
            grpRemarks.Width = 595;
            grpRemarks.Height = 90;
            grpRemarks.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            grpRemarks.ForeColor = System.Drawing.Color.FromArgb(180, 0, 0);

            txtRemarks.Left = 10;
            txtRemarks.Top = 22;
            txtRemarks.Width = 570;
            txtRemarks.Height = 52;
            txtRemarks.Multiline = true;
            txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtRemarks.Font = new System.Drawing.Font("Segoe UI", 9f);
            txtRemarks.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);

            grpRemarks.Controls.Add(txtRemarks);

            // ════════════════════════════════════════════════════════════
            // BUTTONS
            // ════════════════════════════════════════════════════════════
            btnSave.Text = "Save Changes";
            btnSave.Left = 390;
            btnSave.Top = 645;
            btnSave.Width = 140;
            btnSave.Height = 36;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += new System.EventHandler(this.btnSave_Click);

            btnCancel.Text = "Cancel";
            btnCancel.Left = 540;
            btnCancel.Top = 645;
            btnCancel.Width = 65;
            btnCancel.Height = 36;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ════════════════════════════════════════════════════════════
            // ADD ALL TO FORM
            // ════════════════════════════════════════════════════════════
            this.Controls.Add(pnlHeader);
            this.Controls.Add(grpPersonal);
            this.Controls.Add(grpEmployment);
            this.Controls.Add(grpComp);
            this.Controls.Add(grpRemarks);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            ((System.ComponentModel.ISupportInitialize)nudSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRatePerDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).EndInit();
            this.ResumeLayout(false);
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
    }
}