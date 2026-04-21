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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 580);
            this.Text = "Employee Details";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int labelX = 20, fieldX = 170, rowH = 34, fieldW = 300;

            System.Windows.Forms.Label MakeLabel(string text, int y) =>
                new System.Windows.Forms.Label
                {
                    Text = text,
                    Left = labelX,
                    Top = y + 3,
                    Width = 145,
                    AutoSize = false,
                    Font = new System.Drawing.Font("Segoe UI", 9f)
                };

            System.Windows.Forms.TextBox MakeField(int y) =>
                new System.Windows.Forms.TextBox
                {
                    Left = fieldX,
                    Top = y,
                    Width = fieldW,
                    ReadOnly = true,
                    BackColor = System.Drawing.Color.WhiteSmoke,
                    Font = new System.Drawing.Font("Segoe UI", 9f)
                };

            // ── Personal Info ────────────────────────────────────────────────
            var grpPersonal = new System.Windows.Forms.GroupBox
            {
                Text = "Personal Information",
                Left = 10,
                Top = 10,
                Width = 490,
                Height = 175,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
            };

            int y = 22;
            var lblEmpNo = MakeLabel("Employee No.:", y);
            txtEmployeeNumber = MakeField(y); y += rowH;
            var lblFirst = MakeLabel("First Name:", y);
            txtFirstName = MakeField(y); y += rowH;
            var lblMiddle = MakeLabel("Middle Name:", y);
            txtMiddleName = MakeField(y); y += rowH;
            var lblSurname = MakeLabel("Surname:", y);
            txtSurname = MakeField(y); y += rowH;
            var lblBirth = MakeLabel("Birthdate:", y);
            txtBirthDate = MakeField(y);

            grpPersonal.Controls.AddRange(new System.Windows.Forms.Control[]
            { lblEmpNo, txtEmployeeNumber, lblFirst, txtFirstName,
              lblMiddle, txtMiddleName, lblSurname, txtSurname,
              lblBirth, txtBirthDate });

            // ── Employment Info ──────────────────────────────────────────────
            var grpEmployment = new System.Windows.Forms.GroupBox
            {
                Text = "Employment Information",
                Left = 10,
                Top = 195,
                Width = 490,
                Height = 175,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
            };

            y = 22;
            var lblDept = MakeLabel("Department:", y);
            txtDepartment = MakeField(y); y += rowH;
            var lblPos = MakeLabel("Position:", y);
            txtPosition = MakeField(y); y += rowH;
            var lblType = MakeLabel("Employee Type:", y);
            txtEmployeeType = MakeField(y); y += rowH;
            var lblTax = MakeLabel("Tax Status:", y);
            txtTaxStatus = MakeField(y); y += rowH;
            var lblActive = MakeLabel("Active:", y);
            chkIsActive = new System.Windows.Forms.CheckBox
            {
                Left = fieldX,
                Top = y,
                AutoSize = true,
                Enabled = false,
                Font = new System.Drawing.Font("Segoe UI", 9f)
            };

            grpEmployment.Controls.AddRange(new System.Windows.Forms.Control[]
            { lblDept, txtDepartment, lblPos, txtPosition,
              lblType, txtEmployeeType, lblTax, txtTaxStatus,
              lblActive, chkIsActive });

            // ── Compensation ─────────────────────────────────────────────────
            var grpComp = new System.Windows.Forms.GroupBox
            {
                Text = "Compensation & Leave Credits",
                Left = 10,
                Top = 380,
                Width = 490,
                Height = 145,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
            };

            y = 22;
            var lblSalary = MakeLabel("Monthly Salary:", y);
            txtSalary = MakeField(y); y += rowH;
            var lblRate = MakeLabel("Rate Per Day:", y);
            txtRatePerDay = MakeField(y); y += rowH;

            var lblVL = MakeLabel("VL Credits:", y);
            txtVLCredit = MakeField(y);
            txtVLCredit.Width = 130;

            var lblSL = new System.Windows.Forms.Label
            {
                Text = "SL Credits:",
                Left = fieldX + 145,
                Top = y + 3,
                Width = 80,
                AutoSize = false,
                Font = new System.Drawing.Font("Segoe UI", 9f)
            };
            txtSLCredit = MakeField(y);
            txtSLCredit.Left = fieldX + 225;
            txtSLCredit.Width = 130;

            grpComp.Controls.AddRange(new System.Windows.Forms.Control[]
            { lblSalary, txtSalary, lblRate, txtRatePerDay,
              lblVL, txtVLCredit, lblSL, txtSLCredit });

            // ── Close Button ─────────────────────────────────────────────────
            btnClose = new System.Windows.Forms.Button
            {
                Text = "Close",
                Left = 400,
                Top = 535,
                Width = 100,
                Height = 30,
                Font = new System.Drawing.Font("Segoe UI", 9f)
            };
            btnClose.Click += btnClose_Click;

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            { grpPersonal, grpEmployment, grpComp, btnClose });
        }

        #endregion

        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.TextBox txtEmployeeType;
        private System.Windows.Forms.TextBox txtTaxStatus;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.TextBox txtRatePerDay;
        private System.Windows.Forms.TextBox txtVLCredit;
        private System.Windows.Forms.TextBox txtSLCredit;
        private System.Windows.Forms.Button btnClose;
    }
}