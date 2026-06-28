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
            this.components = new System.ComponentModel.Container();

            // ── Form ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 600);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Employee Details";
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            // ── Header ────────────────────────────────────────────────────
            var pnlHeader = new System.Windows.Forms.Panel();
            pnlHeader.Left = 0;
            pnlHeader.Top = 0;
            pnlHeader.Width = 620;
            pnlHeader.Height = 52;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);

            var lblHeader = new System.Windows.Forms.Label();
            lblHeader.Text = "Employee Details";
            lblHeader.Left = 16;
            lblHeader.Top = 14;
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblHeader);

            // ── Helper lambdas ────────────────────────────────────────────
            int lx = 12, fx = 180, fw = 395;

            System.Windows.Forms.Label MakeLbl(string text, int y) =>
                new System.Windows.Forms.Label
                {
                    Text = text,
                    Left = lx,
                    Top = y + 3,
                    Width = 165,
                    AutoSize = false,
                    Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(70, 70, 70)
                };

            System.Windows.Forms.TextBox MakeField(int y) =>
                new System.Windows.Forms.TextBox
                {
                    Left = fx,
                    Top = y,
                    Width = fw,
                    ReadOnly = true,
                    BackColor = System.Drawing.Color.FromArgb(245, 247, 250),
                    Font = new System.Drawing.Font("Segoe UI", 9f),
                    BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
                };

            // ── Group: Personal Information ───────────────────────────────
            var grpPersonal = new System.Windows.Forms.GroupBox
            {
                Text = "Personal Information",
                Left = 10,
                Top = 62,
                Width = 597,
                Height = 160,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
            };

            int y = 22;
            var lblEmpNo = MakeLbl("Employee No.:", y); txtEmployeeNumber = MakeField(y); y += 26;
            var lblFirst = MakeLbl("First Name:", y); txtFirstName = MakeField(y); y += 26;
            var lblMiddle = MakeLbl("Middle Name:", y); txtMiddleName = MakeField(y); y += 26;
            var lblSurname = MakeLbl("Surname:", y); txtSurname = MakeField(y); y += 26;
            var lblBirth = MakeLbl("Birthdate:", y); txtBirthDate = MakeField(y);

            grpPersonal.Controls.AddRange(new System.Windows.Forms.Control[]
            { lblEmpNo, txtEmployeeNumber, lblFirst, txtFirstName,
              lblMiddle, txtMiddleName, lblSurname, txtSurname,
              lblBirth, txtBirthDate });

            // ── Group: Employment Information ─────────────────────────────
            var grpEmployment = new System.Windows.Forms.GroupBox
            {
                Text = "Employment Information",
                Left = 10,
                Top = 232,
                Width = 597,
                Height = 162,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
            };

            y = 22;
            var lblCompany = MakeLbl("Company:", y); txtCompanyName = MakeField(y); y += 26;
            var lblDept = MakeLbl("Department:", y); txtDepartment = MakeField(y); y += 26;
            var lblPos = MakeLbl("Position:", y); txtPosition = MakeField(y); y += 26;
            var lblType = MakeLbl("Employee Type:", y); txtEmployeeType = MakeField(y); y += 26;
            var lblTax = MakeLbl("Tax Status:", y); txtTaxStatus = MakeField(y); y += 26;
            var lblActive = MakeLbl("Employment Status:", y);
            lblActiveStatus = new System.Windows.Forms.Label
            {
                Left = fx,
                Top = y,
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 122, 204)
            };

            grpEmployment.Controls.AddRange(new System.Windows.Forms.Control[]
            { lblCompany, txtCompanyName, lblDept, txtDepartment, lblPos, txtPosition,
              lblType, txtEmployeeType, lblTax, txtTaxStatus,
              lblActive, lblActiveStatus });

            // ── Group: Compensation & Leave Credits ───────────────────────
            var grpComp = new System.Windows.Forms.GroupBox
            {
                Text = "Compensation & Leave Credits",
                Left = 10,
                Top = 404,
                Width = 597,
                Height = 110,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
            };

            y = 22;
            var lblSalary = MakeLbl("Monthly Salary:", y); txtSalary = MakeField(y); y += 26;
            var lblRate = MakeLbl("Rate Per Day:", y); txtRatePerDay = MakeField(y); y += 26;

            var lblVL = MakeLbl("VL Credits:", y);
            txtVLCredit = MakeField(y);
            txtVLCredit.Width = 185;

            var lblSL = new System.Windows.Forms.Label
            {
                Text = "SL Credits:",
                Left = fx + 200,
                Top = y + 3,
                Width = 85,
                AutoSize = false,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(70, 70, 70)
            };
            txtSLCredit = MakeField(y);
            txtSLCredit.Left = fx + 290;
            txtSLCredit.Width = 105;

            grpComp.Controls.AddRange(new System.Windows.Forms.Control[]
            { lblSalary, txtSalary, lblRate, txtRatePerDay,
              lblVL, txtVLCredit, lblSL, txtSLCredit });

            // ── Close button ──────────────────────────────────────────────
            btnClose = new System.Windows.Forms.Button
            {
                Text = "Close",
                Left = 510,
                Top = 554,
                Width = 97,
                Height = 30,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += btnClose_Click;

            // ── Add to form ───────────────────────────────────────────────
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            { pnlHeader, grpPersonal, grpEmployment, grpComp, btnClose });
        }

        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.TextBox txtEmployeeType;
        private System.Windows.Forms.TextBox txtTaxStatus;
        private System.Windows.Forms.Label lblActiveStatus;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.TextBox txtRatePerDay;
        private System.Windows.Forms.TextBox txtVLCredit;
        private System.Windows.Forms.TextBox txtSLCredit;
        private System.Windows.Forms.Button btnClose;
    }
}