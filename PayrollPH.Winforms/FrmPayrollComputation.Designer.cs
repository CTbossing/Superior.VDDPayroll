using System.Drawing;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    partial class FrmPayrollComputation
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tipInfo = new ToolTip(components);
            chkAllowanceTaxable = new CheckBox();
            lblHelpHoliday = new Label();
            lblHelpSpecialHoliday = new Label();
            lblHelpND = new Label();
            lblHelpRegOT = new Label();
            lblHelpRstOT = new Label();
            lblHelpHolOT = new Label();
            lblHelpHolRstOT = new Label();
            lblHelpSHolOT = new Label();
            chkWithholdingTax = new CheckBox();
            lblEmpName = new Label();
            lblEmpNo = new Label();
            lblDept = new Label();
            lblPosition = new Label();
            lblSalary = new Label();
            lblRateDay = new Label();
            lblTaxStatus = new Label();
            lblStatus = new Label();
            lblPayrollType = new Label();
            pnlEmp = new Panel();
            lblSalLbl = new Label();
            lblRateLbl = new Label();
            lblTaxLbl = new Label();
            lblTypeLbl = new Label();
            pnlPeriod = new Panel();
            lblPeriodLbl = new Label();
            cboYear = new ComboBox();
            cboMonth = new ComboBox();
            lblPeriodTo = new Label();
            cboPeriod = new ComboBox();
            lblPeriodInfo = new Label();
            lblStatusPeriod = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            grpBasic = new GroupBox();
            lblDP = new Label();
            nudDaysPresent = new NumericUpDown();
            lblBasicPay = new Label();
            lblAW = new Label();
            nudAllowanceDays = new NumericUpDown();
            lblAWRes = new Label();
            lblOtherEarnLbl = new Label();
            nudOtherEarning = new NumericUpDown();
            chkOtherEarningTaxable = new CheckBox();
            grpPremium = new GroupBox();
            lblLP = new Label();
            lblLongevityPay = new Label();
            lblHH = new Label();
            nudHolidayHours = new NumericUpDown();
            lblHolidayPay = new Label();
            lblSHH = new Label();
            nudSpecialHolidayHours = new NumericUpDown();
            lblSpecialHolidayPay = new Label();
            lblND = new Label();
            nudNDHours = new NumericUpDown();
            lblNDPay = new Label();
            grpOT = new GroupBox();
            lblReg = new Label();
            nudRegOTHours = new NumericUpDown();
            lblRegOTPay = new Label();
            lblRst = new Label();
            nudRstOTHours = new NumericUpDown();
            lblRstOTPay = new Label();
            lblHOT = new Label();
            nudHolOTHours = new NumericUpDown();
            lblHolOTPay = new Label();
            lblHolRst = new Label();
            nudHolRstOTHours = new NumericUpDown();
            lblHolRstOTPay = new Label();
            lblSHolOT = new Label();
            nudSHolOTHours = new NumericUpDown();
            lblSHolOTPay = new Label();
            grpGovDed = new GroupBox();
            lblSSSTxt = new Label();
            txtSSS = new TextBox();
            lblRefLbl = new Label();
            txtSSSRefund = new TextBox();
            lblPHTxt = new Label();
            txtPhilHealth = new TextBox();
            lblRefNote = new Label();
            lblPIBTxt = new Label();
            txtPagIBIG = new TextBox();
            btnResetContributions = new Button();
            lblWHTax = new Label();
            txtWithholdingTax = new TextBox();
            lblAutoTax = new Label();
            grpLoans = new GroupBox();
            lblSLTxt = new Label();
            txtSSSLoan = new TextBox();
            lblSAdjTxt = new Label();
            txtSSSAdjustment = new TextBox();
            lblCATxt = new Label();
            txtCashAdvance = new TextBox();
            lblMLTxt = new Label();
            txtMealLodging = new TextBox();
            grpAdj = new GroupBox();
            lblEATxt = new Label();
            txtEarnAdjust = new TextBox();
            lblDATxt = new Label();
            txtDeductAdjust = new TextBox();
            grpSummary = new GroupBox();
            lblGrossLbl = new Label();
            lblGrossPay = new Label();
            lblTotalLbl = new Label();
            lblTotalDed = new Label();
            pnlSep = new Panel();
            lblNPLbl = new Label();
            lblNetPay = new Label();
            grpRemarks = new GroupBox();
            txtRemarks = new TextBox();
            lblRemarks = new Label();
            btnCompute = new Button();
            btnSave = new Button();
            btnExport = new Button();
            btnClose = new Button();
            lblPeriodFromLbl = new Label();
            lblPeriodToLbl = new Label();
            pnlEmp.SuspendLayout();
            pnlPeriod.SuspendLayout();
            grpBasic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDaysPresent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAllowanceDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOtherEarning).BeginInit();
            grpPremium.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHolidayHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSpecialHolidayHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNDHours).BeginInit();
            grpOT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRegOTHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRstOTHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHolOTHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHolRstOTHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSHolOTHours).BeginInit();
            grpGovDed.SuspendLayout();
            grpLoans.SuspendLayout();
            grpAdj.SuspendLayout();
            grpSummary.SuspendLayout();
            grpRemarks.SuspendLayout();
            SuspendLayout();
            // 
            // tipInfo
            // 
            tipInfo.AutoPopDelay = 20000;
            tipInfo.InitialDelay = 200;
            tipInfo.ReshowDelay = 100;
            // 
            // chkAllowanceTaxable
            // 
            chkAllowanceTaxable.Checked = true;
            chkAllowanceTaxable.CheckState = CheckState.Checked;
            chkAllowanceTaxable.Font = new Font("Segoe UI", 9F);
            chkAllowanceTaxable.Location = new Point(157, 41);
            chkAllowanceTaxable.Name = "chkAllowanceTaxable";
            chkAllowanceTaxable.Size = new Size(75, 20);
            chkAllowanceTaxable.TabIndex = 4;
            chkAllowanceTaxable.Text = "Taxable";
            tipInfo.SetToolTip(chkAllowanceTaxable, "Checked: the allowance is included in taxable income\r\nfor withholding tax.\r\nUnchecked: the allowance is paid but not taxed.");
            // 
            // lblHelpHoliday
            // 
            lblHelpHoliday.Cursor = Cursors.Help;
            lblHelpHoliday.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpHoliday.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpHoliday.Location = new Point(197, 41);
            lblHelpHoliday.Name = "lblHelpHoliday";
            lblHelpHoliday.Size = new Size(18, 22);
            lblHelpHoliday.TabIndex = 11;
            lblHelpHoliday.Text = "?";
            lblHelpHoliday.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpHoliday, "Regular Holiday Pay = Holiday Hours × Hourly Rate × +100%\r\n(Premium above regular pay, per Art. 94 Labor Code)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // lblHelpSpecialHoliday
            // 
            lblHelpSpecialHoliday.Cursor = Cursors.Help;
            lblHelpSpecialHoliday.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpSpecialHoliday.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpSpecialHoliday.Location = new Point(197, 65);
            lblHelpSpecialHoliday.Name = "lblHelpSpecialHoliday";
            lblHelpSpecialHoliday.Size = new Size(18, 22);
            lblHelpSpecialHoliday.TabIndex = 16;
            lblHelpSpecialHoliday.Text = "?";
            lblHelpSpecialHoliday.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpSpecialHoliday, "Special Holiday Pay = Hours × Hourly Rate × +30%\r\n(Premium above regular pay, per RA 9492)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // lblHelpND
            // 
            lblHelpND.Cursor = Cursors.Help;
            lblHelpND.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpND.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpND.Location = new Point(197, 89);
            lblHelpND.Name = "lblHelpND";
            lblHelpND.Size = new Size(18, 22);
            lblHelpND.TabIndex = 18;
            lblHelpND.Text = "?";
            lblHelpND.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpND, "Night Differential = ND Hours × Hourly Rate × +10%\r\n(Night differential premium per Art. 86, between 10 PM – 6 AM)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // lblHelpRegOT
            // 
            lblHelpRegOT.Cursor = Cursors.Help;
            lblHelpRegOT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpRegOT.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpRegOT.Location = new Point(197, 17);
            lblHelpRegOT.Name = "lblHelpRegOT";
            lblHelpRegOT.Size = new Size(18, 22);
            lblHelpRegOT.TabIndex = 11;
            lblHelpRegOT.Text = "?";
            lblHelpRegOT.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpRegOT, "Regular OT Pay = OT Hours × Hourly Rate × +25%\r\n(OT premium per Art. 87 Labor Code)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // lblHelpRstOT
            // 
            lblHelpRstOT.Cursor = Cursors.Help;
            lblHelpRstOT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpRstOT.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpRstOT.Location = new Point(197, 41);
            lblHelpRstOT.Name = "lblHelpRstOT";
            lblHelpRstOT.Size = new Size(18, 22);
            lblHelpRstOT.TabIndex = 12;
            lblHelpRstOT.Text = "?";
            lblHelpRstOT.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpRstOT, "Rest Day OT Pay = OT Hours × Hourly Rate × 169%\r\n(130% rest day rate × 1.30 OT premium, Art. 93)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // lblHelpHolOT
            // 
            lblHelpHolOT.Cursor = Cursors.Help;
            lblHelpHolOT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpHolOT.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpHolOT.Location = new Point(197, 65);
            lblHelpHolOT.Name = "lblHelpHolOT";
            lblHelpHolOT.Size = new Size(18, 22);
            lblHelpHolOT.TabIndex = 13;
            lblHelpHolOT.Text = "?";
            lblHelpHolOT.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpHolOT, "Reg. Holiday OT Pay = OT Hours × Hourly Rate × 260%\r\n(200% holiday rate × 1.30 OT premium, Art. 94)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // lblHelpHolRstOT
            // 
            lblHelpHolRstOT.Cursor = Cursors.Help;
            lblHelpHolRstOT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpHolRstOT.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpHolRstOT.Location = new Point(197, 89);
            lblHelpHolRstOT.Name = "lblHelpHolRstOT";
            lblHelpHolRstOT.Size = new Size(18, 22);
            lblHelpHolRstOT.TabIndex = 22;
            lblHelpHolRstOT.Text = "?";
            lblHelpHolRstOT.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpHolRstOT, "Reg. Holiday on Rest Day OT = OT Hours × Hourly Rate × 338%\r\n(260% holiday-rest day rate × 1.30 OT premium)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // lblHelpSHolOT
            // 
            lblHelpSHolOT.Cursor = Cursors.Help;
            lblHelpSHolOT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHelpSHolOT.ForeColor = Color.FromArgb(0, 122, 204);
            lblHelpSHolOT.Location = new Point(197, 113);
            lblHelpSHolOT.Name = "lblHelpSHolOT";
            lblHelpSHolOT.Size = new Size(18, 22);
            lblHelpSHolOT.TabIndex = 26;
            lblHelpSHolOT.Text = "?";
            lblHelpSHolOT.TextAlign = ContentAlignment.MiddleCenter;
            tipInfo.SetToolTip(lblHelpSHolOT, "Special Holiday OT = OT Hours × Hourly Rate × 169%\r\n(130% special holiday rate × 1.30 OT premium, RA 9492)\r\nHourly Rate = Rate per Day ÷ 8");
            // 
            // chkWithholdingTax
            // 
            chkWithholdingTax.Checked = true;
            chkWithholdingTax.CheckState = CheckState.Checked;
            chkWithholdingTax.Font = new Font("Segoe UI", 9F);
            chkWithholdingTax.Location = new Point(246, 88);
            chkWithholdingTax.Name = "chkWithholdingTax";
            chkWithholdingTax.Size = new Size(82, 22);
            chkWithholdingTax.TabIndex = 20;
            chkWithholdingTax.Text = "Compute";
            tipInfo.SetToolTip(chkWithholdingTax, "Checked: withholding tax is included in deductions.\r\nUnchecked: withholding tax is skipped (zero) for this period.");
            chkWithholdingTax.CheckedChanged += chkWithholdingTax_CheckedChanged;
            // 
            // lblEmpName
            // 
            lblEmpName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblEmpName.ForeColor = Color.White;
            lblEmpName.Location = new Point(12, 6);
            lblEmpName.Name = "lblEmpName";
            lblEmpName.Size = new Size(357, 24);
            lblEmpName.TabIndex = 0;
            // 
            // lblEmpNo
            // 
            lblEmpNo.Font = new Font("Segoe UI", 9F);
            lblEmpNo.ForeColor = Color.White;
            lblEmpNo.Location = new Point(12, 34);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(163, 20);
            lblEmpNo.TabIndex = 1;
            // 
            // lblDept
            // 
            lblDept.Font = new Font("Segoe UI", 9F);
            lblDept.ForeColor = Color.White;
            lblDept.Location = new Point(12, 56);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(383, 20);
            lblDept.TabIndex = 3;
            // 
            // lblPosition
            // 
            lblPosition.Font = new Font("Segoe UI", 9F);
            lblPosition.ForeColor = Color.White;
            lblPosition.Location = new Point(156, 34);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(239, 20);
            lblPosition.TabIndex = 2;
            // 
            // lblSalary
            // 
            lblSalary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalary.ForeColor = Color.White;
            lblSalary.Location = new Point(490, 12);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(200, 20);
            lblSalary.TabIndex = 5;
            lblSalary.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRateDay
            // 
            lblRateDay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRateDay.ForeColor = Color.White;
            lblRateDay.Location = new Point(490, 36);
            lblRateDay.Name = "lblRateDay";
            lblRateDay.Size = new Size(200, 20);
            lblRateDay.TabIndex = 7;
            lblRateDay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTaxStatus
            // 
            lblTaxStatus.Font = new Font("Segoe UI", 9F);
            lblTaxStatus.ForeColor = Color.White;
            lblTaxStatus.Location = new Point(489, 58);
            lblTaxStatus.Name = "lblTaxStatus";
            lblTaxStatus.Size = new Size(80, 20);
            lblTaxStatus.TabIndex = 9;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(0, 150, 80);
            lblStatus.Location = new Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 0);
            lblStatus.TabIndex = 12;
            lblStatus.Visible = false;
            // 
            // lblPayrollType
            // 
            lblPayrollType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPayrollType.ForeColor = Color.Yellow;
            lblPayrollType.Location = new Point(617, 58);
            lblPayrollType.Name = "lblPayrollType";
            lblPayrollType.Size = new Size(130, 20);
            lblPayrollType.TabIndex = 11;
            // 
            // pnlEmp
            // 
            pnlEmp.BackColor = Color.FromArgb(0, 122, 204);
            pnlEmp.Controls.Add(lblEmpName);
            pnlEmp.Controls.Add(lblEmpNo);
            pnlEmp.Controls.Add(lblPosition);
            pnlEmp.Controls.Add(lblDept);
            pnlEmp.Controls.Add(lblSalLbl);
            pnlEmp.Controls.Add(lblSalary);
            pnlEmp.Controls.Add(lblRateLbl);
            pnlEmp.Controls.Add(lblRateDay);
            pnlEmp.Controls.Add(lblTaxLbl);
            pnlEmp.Controls.Add(lblTaxStatus);
            pnlEmp.Controls.Add(lblTypeLbl);
            pnlEmp.Controls.Add(lblPayrollType);
            pnlEmp.Controls.Add(lblStatus);
            pnlEmp.Location = new Point(0, 0);
            pnlEmp.Name = "pnlEmp";
            pnlEmp.Size = new Size(1100, 82);
            pnlEmp.TabIndex = 0;
            // 
            // lblSalLbl
            // 
            lblSalLbl.Font = new Font("Segoe UI", 9F);
            lblSalLbl.ForeColor = Color.White;
            lblSalLbl.Location = new Point(395, 12);
            lblSalLbl.Name = "lblSalLbl";
            lblSalLbl.Size = new Size(99, 20);
            lblSalLbl.TabIndex = 4;
            lblSalLbl.Text = "Monthly Salary :";
            // 
            // lblRateLbl
            // 
            lblRateLbl.Font = new Font("Segoe UI", 9F);
            lblRateLbl.ForeColor = Color.White;
            lblRateLbl.Location = new Point(395, 36);
            lblRateLbl.Name = "lblRateLbl";
            lblRateLbl.Size = new Size(74, 20);
            lblRateLbl.TabIndex = 6;
            lblRateLbl.Text = "Rate / Day :";
            // 
            // lblTaxLbl
            // 
            lblTaxLbl.Font = new Font("Segoe UI", 9F);
            lblTaxLbl.ForeColor = Color.White;
            lblTaxLbl.Location = new Point(395, 58);
            lblTaxLbl.Name = "lblTaxLbl";
            lblTaxLbl.Size = new Size(74, 20);
            lblTaxLbl.TabIndex = 8;
            lblTaxLbl.Text = "Tax Status :";
            // 
            // lblTypeLbl
            // 
            lblTypeLbl.Font = new Font("Segoe UI", 9F);
            lblTypeLbl.ForeColor = Color.White;
            lblTypeLbl.Location = new Point(576, 58);
            lblTypeLbl.Name = "lblTypeLbl";
            lblTypeLbl.Size = new Size(50, 20);
            lblTypeLbl.TabIndex = 10;
            lblTypeLbl.Text = "Type :";
            // 
            // pnlPeriod
            // 
            pnlPeriod.BackColor = Color.FromArgb(245, 245, 245);
            pnlPeriod.Controls.Add(lblPeriodLbl);
            pnlPeriod.Controls.Add(cboYear);
            pnlPeriod.Controls.Add(cboMonth);
            pnlPeriod.Controls.Add(lblPeriodTo);
            pnlPeriod.Controls.Add(cboPeriod);
            pnlPeriod.Controls.Add(lblPeriodInfo);
            pnlPeriod.Controls.Add(lblStatusPeriod);
            pnlPeriod.Location = new Point(0, 82);
            pnlPeriod.Name = "pnlPeriod";
            pnlPeriod.Size = new Size(1100, 44);
            pnlPeriod.TabIndex = 1;
            // 
            // lblPeriodLbl
            // 
            lblPeriodLbl.AutoSize = true;
            lblPeriodLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeriodLbl.Location = new Point(12, 13);
            lblPeriodLbl.Name = "lblPeriodLbl";
            lblPeriodLbl.Size = new Size(89, 15);
            lblPeriodLbl.TabIndex = 0;
            lblPeriodLbl.Text = "Payroll Period :";
            // 
            // cboYear
            // 
            cboYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYear.Font = new Font("Segoe UI", 9F);
            cboYear.Location = new Point(104, 11);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(80, 23);
            cboYear.TabIndex = 1;
            // 
            // cboMonth
            // 
            cboMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonth.Font = new Font("Segoe UI", 9F);
            cboMonth.Location = new Point(192, 11);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(118, 23);
            cboMonth.TabIndex = 2;
            // 
            // lblPeriodTo
            // 
            lblPeriodTo.AutoSize = true;
            lblPeriodTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeriodTo.Location = new Point(320, 13);
            lblPeriodTo.Name = "lblPeriodTo";
            lblPeriodTo.Size = new Size(49, 15);
            lblPeriodTo.TabIndex = 3;
            lblPeriodTo.Text = "Period :";
            // 
            // cboPeriod
            // 
            cboPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriod.Font = new Font("Segoe UI", 9F);
            cboPeriod.Location = new Point(374, 11);
            cboPeriod.Name = "cboPeriod";
            cboPeriod.Size = new Size(108, 23);
            cboPeriod.TabIndex = 4;
            // 
            // lblPeriodInfo
            // 
            lblPeriodInfo.Font = new Font("Segoe UI", 9F);
            lblPeriodInfo.ForeColor = Color.DimGray;
            lblPeriodInfo.Location = new Point(487, 13);
            lblPeriodInfo.Name = "lblPeriodInfo";
            lblPeriodInfo.Size = new Size(203, 20);
            lblPeriodInfo.TabIndex = 5;
            lblPeriodInfo.Text = "Covered:  -";
            // 
            // lblStatusPeriod
            // 
            lblStatusPeriod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusPeriod.ForeColor = Color.FromArgb(0, 150, 80);
            lblStatusPeriod.Location = new Point(696, 14);
            lblStatusPeriod.Name = "lblStatusPeriod";
            lblStatusPeriod.Size = new Size(121, 20);
            lblStatusPeriod.TabIndex = 6;
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(0, 0);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(200, 23);
            dtpStart.TabIndex = 0;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(0, 0);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(200, 23);
            dtpEnd.TabIndex = 0;
            // 
            // grpBasic
            // 
            grpBasic.Controls.Add(lblDP);
            grpBasic.Controls.Add(nudDaysPresent);
            grpBasic.Controls.Add(lblBasicPay);
            grpBasic.Controls.Add(lblAW);
            grpBasic.Controls.Add(nudAllowanceDays);
            grpBasic.Controls.Add(chkAllowanceTaxable);
            grpBasic.Controls.Add(lblAWRes);
            grpBasic.Controls.Add(lblOtherEarnLbl);
            grpBasic.Controls.Add(nudOtherEarning);
            grpBasic.Controls.Add(chkOtherEarningTaxable);
            grpBasic.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpBasic.Location = new Point(10, 134);
            grpBasic.Name = "grpBasic";
            grpBasic.Size = new Size(359, 94);
            grpBasic.TabIndex = 2;
            grpBasic.TabStop = false;
            grpBasic.Text = "1. Basic Pay";
            // 
            // lblDP
            // 
            lblDP.Font = new Font("Segoe UI", 9F);
            lblDP.Location = new Point(12, 18);
            lblDP.Name = "lblDP";
            lblDP.Size = new Size(108, 20);
            lblDP.TabIndex = 0;
            lblDP.Text = "Days Present :";
            // 
            // nudDaysPresent
            // 
            nudDaysPresent.DecimalPlaces = 2;
            nudDaysPresent.Font = new Font("Segoe UI", 9F);
            nudDaysPresent.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDaysPresent.Location = new Point(123, 16);
            nudDaysPresent.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            nudDaysPresent.Name = "nudDaysPresent";
            nudDaysPresent.Size = new Size(70, 23);
            nudDaysPresent.TabIndex = 1;
            nudDaysPresent.ValueChanged += nudDaysPresent_ValueChanged;
            // 
            // lblBasicPay
            // 
            lblBasicPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBasicPay.Location = new Point(256, 18);
            lblBasicPay.Name = "lblBasicPay";
            lblBasicPay.Size = new Size(96, 20);
            lblBasicPay.TabIndex = 2;
            lblBasicPay.Text = "₱0.00";
            lblBasicPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAW
            // 
            lblAW.Font = new Font("Segoe UI", 9F);
            lblAW.Location = new Point(12, 42);
            lblAW.Name = "lblAW";
            lblAW.Size = new Size(79, 20);
            lblAW.TabIndex = 3;
            lblAW.Text = "Allow. Days :";
            // 
            // nudAllowanceDays
            // 
            nudAllowanceDays.DecimalPlaces = 1;
            nudAllowanceDays.Font = new Font("Segoe UI", 9F);
            nudAllowanceDays.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudAllowanceDays.Location = new Point(94, 40);
            nudAllowanceDays.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            nudAllowanceDays.Name = "nudAllowanceDays";
            nudAllowanceDays.Size = new Size(57, 23);
            nudAllowanceDays.TabIndex = 2;
            nudAllowanceDays.ValueChanged += nudAllowanceDays_ValueChanged;
            // 
            // lblAWRes
            // 
            lblAWRes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAWRes.Location = new Point(256, 42);
            lblAWRes.Name = "lblAWRes";
            lblAWRes.Size = new Size(96, 20);
            lblAWRes.TabIndex = 5;
            lblAWRes.Text = "₱0.00";
            lblAWRes.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOtherEarnLbl
            // 
            lblOtherEarnLbl.Font = new Font("Segoe UI", 9F);
            lblOtherEarnLbl.Location = new Point(12, 66);
            lblOtherEarnLbl.Name = "lblOtherEarnLbl";
            lblOtherEarnLbl.Size = new Size(108, 20);
            lblOtherEarnLbl.TabIndex = 6;
            lblOtherEarnLbl.Text = "Other Earning :";
            // 
            // nudOtherEarning
            // 
            nudOtherEarning.DecimalPlaces = 2;
            nudOtherEarning.Font = new Font("Segoe UI", 9F);
            nudOtherEarning.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudOtherEarning.Location = new Point(123, 64);
            nudOtherEarning.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudOtherEarning.Name = "nudOtherEarning";
            nudOtherEarning.Size = new Size(70, 23);
            nudOtherEarning.TabIndex = 3;
            nudOtherEarning.ThousandsSeparator = true;
            // 
            // chkOtherEarningTaxable
            // 
            chkOtherEarningTaxable.Font = new Font("Segoe UI", 9F);
            chkOtherEarningTaxable.Location = new Point(285, 66);
            chkOtherEarningTaxable.Name = "chkOtherEarningTaxable";
            chkOtherEarningTaxable.Size = new Size(67, 20);
            chkOtherEarningTaxable.TabIndex = 7;
            chkOtherEarningTaxable.Text = "Taxable";
            // 
            // grpPremium
            // 
            grpPremium.Controls.Add(lblLP);
            grpPremium.Controls.Add(lblLongevityPay);
            grpPremium.Controls.Add(lblHH);
            grpPremium.Controls.Add(nudHolidayHours);
            grpPremium.Controls.Add(lblHelpHoliday);
            grpPremium.Controls.Add(lblHolidayPay);
            grpPremium.Controls.Add(lblSHH);
            grpPremium.Controls.Add(nudSpecialHolidayHours);
            grpPremium.Controls.Add(lblHelpSpecialHoliday);
            grpPremium.Controls.Add(lblSpecialHolidayPay);
            grpPremium.Controls.Add(lblND);
            grpPremium.Controls.Add(nudNDHours);
            grpPremium.Controls.Add(lblHelpND);
            grpPremium.Controls.Add(lblNDPay);
            grpPremium.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpPremium.Location = new Point(10, 234);
            grpPremium.Name = "grpPremium";
            grpPremium.Size = new Size(359, 118);
            grpPremium.TabIndex = 3;
            grpPremium.TabStop = false;
            grpPremium.Text = "2. Premium Pay";
            // 
            // lblLP
            // 
            lblLP.Font = new Font("Segoe UI", 9F);
            lblLP.Location = new Point(12, 18);
            lblLP.Name = "lblLP";
            lblLP.Size = new Size(108, 20);
            lblLP.TabIndex = 0;
            lblLP.Text = "Longevity Pay :";
            // 
            // lblLongevityPay
            // 
            lblLongevityPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLongevityPay.Location = new Point(197, 18);
            lblLongevityPay.Name = "lblLongevityPay";
            lblLongevityPay.Size = new Size(155, 20);
            lblLongevityPay.TabIndex = 1;
            lblLongevityPay.Text = "₱0.00";
            lblLongevityPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHH
            // 
            lblHH.Font = new Font("Segoe UI", 9F);
            lblHH.Location = new Point(12, 42);
            lblHH.Name = "lblHH";
            lblHH.Size = new Size(108, 20);
            lblHH.TabIndex = 2;
            lblHH.Text = "Holiday Hours :";
            // 
            // nudHolidayHours
            // 
            nudHolidayHours.DecimalPlaces = 2;
            nudHolidayHours.Font = new Font("Segoe UI", 9F);
            nudHolidayHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudHolidayHours.Location = new Point(123, 40);
            nudHolidayHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudHolidayHours.Name = "nudHolidayHours";
            nudHolidayHours.Size = new Size(70, 23);
            nudHolidayHours.TabIndex = 3;
            // 
            // lblHolidayPay
            // 
            lblHolidayPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHolidayPay.Location = new Point(256, 42);
            lblHolidayPay.Name = "lblHolidayPay";
            lblHolidayPay.Size = new Size(96, 20);
            lblHolidayPay.TabIndex = 4;
            lblHolidayPay.Text = "₱0.00";
            lblHolidayPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSHH
            // 
            lblSHH.Font = new Font("Segoe UI", 9F);
            lblSHH.Location = new Point(12, 66);
            lblSHH.Name = "lblSHH";
            lblSHH.Size = new Size(108, 20);
            lblSHH.TabIndex = 14;
            lblSHH.Text = "Special Hol. Hours :";
            // 
            // nudSpecialHolidayHours
            // 
            nudSpecialHolidayHours.DecimalPlaces = 2;
            nudSpecialHolidayHours.Font = new Font("Segoe UI", 9F);
            nudSpecialHolidayHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudSpecialHolidayHours.Location = new Point(123, 64);
            nudSpecialHolidayHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudSpecialHolidayHours.Name = "nudSpecialHolidayHours";
            nudSpecialHolidayHours.Size = new Size(70, 23);
            nudSpecialHolidayHours.TabIndex = 15;
            // 
            // lblSpecialHolidayPay
            // 
            lblSpecialHolidayPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSpecialHolidayPay.Location = new Point(256, 66);
            lblSpecialHolidayPay.Name = "lblSpecialHolidayPay";
            lblSpecialHolidayPay.Size = new Size(96, 20);
            lblSpecialHolidayPay.TabIndex = 17;
            lblSpecialHolidayPay.Text = "₱0.00";
            lblSpecialHolidayPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblND
            // 
            lblND.Font = new Font("Segoe UI", 9F);
            lblND.Location = new Point(12, 90);
            lblND.Name = "lblND";
            lblND.Size = new Size(108, 20);
            lblND.TabIndex = 5;
            lblND.Text = "Night Diff. Hours :";
            // 
            // nudNDHours
            // 
            nudNDHours.DecimalPlaces = 2;
            nudNDHours.Font = new Font("Segoe UI", 9F);
            nudNDHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudNDHours.Location = new Point(123, 88);
            nudNDHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudNDHours.Name = "nudNDHours";
            nudNDHours.Size = new Size(70, 23);
            nudNDHours.TabIndex = 4;
            // 
            // lblNDPay
            // 
            lblNDPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNDPay.Location = new Point(256, 90);
            lblNDPay.Name = "lblNDPay";
            lblNDPay.Size = new Size(96, 20);
            lblNDPay.TabIndex = 6;
            lblNDPay.Text = "₱0.00";
            lblNDPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grpOT
            // 
            grpOT.Controls.Add(lblReg);
            grpOT.Controls.Add(nudRegOTHours);
            grpOT.Controls.Add(lblHelpRegOT);
            grpOT.Controls.Add(lblRegOTPay);
            grpOT.Controls.Add(lblRst);
            grpOT.Controls.Add(nudRstOTHours);
            grpOT.Controls.Add(lblHelpRstOT);
            grpOT.Controls.Add(lblRstOTPay);
            grpOT.Controls.Add(lblHOT);
            grpOT.Controls.Add(nudHolOTHours);
            grpOT.Controls.Add(lblHelpHolOT);
            grpOT.Controls.Add(lblHolOTPay);
            grpOT.Controls.Add(lblHolRst);
            grpOT.Controls.Add(nudHolRstOTHours);
            grpOT.Controls.Add(lblHelpHolRstOT);
            grpOT.Controls.Add(lblHolRstOTPay);
            grpOT.Controls.Add(lblSHolOT);
            grpOT.Controls.Add(nudSHolOTHours);
            grpOT.Controls.Add(lblHelpSHolOT);
            grpOT.Controls.Add(lblSHolOTPay);
            grpOT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpOT.Location = new Point(10, 358);
            grpOT.Name = "grpOT";
            grpOT.Size = new Size(359, 142);
            grpOT.TabIndex = 4;
            grpOT.TabStop = false;
            grpOT.Text = "3. Overtime Pay";
            // 
            // lblReg
            // 
            lblReg.Font = new Font("Segoe UI", 9F);
            lblReg.Location = new Point(12, 18);
            lblReg.Name = "lblReg";
            lblReg.Size = new Size(108, 20);
            lblReg.TabIndex = 0;
            lblReg.Text = "Regular OT Hours :";
            // 
            // nudRegOTHours
            // 
            nudRegOTHours.DecimalPlaces = 2;
            nudRegOTHours.Font = new Font("Segoe UI", 9F);
            nudRegOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRegOTHours.Location = new Point(123, 16);
            nudRegOTHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudRegOTHours.Name = "nudRegOTHours";
            nudRegOTHours.Size = new Size(70, 23);
            nudRegOTHours.TabIndex = 5;
            // 
            // lblRegOTPay
            // 
            lblRegOTPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegOTPay.Location = new Point(256, 18);
            lblRegOTPay.Name = "lblRegOTPay";
            lblRegOTPay.Size = new Size(96, 20);
            lblRegOTPay.TabIndex = 6;
            lblRegOTPay.Text = "₱0.00";
            lblRegOTPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRst
            // 
            lblRst.Font = new Font("Segoe UI", 9F);
            lblRst.Location = new Point(12, 42);
            lblRst.Name = "lblRst";
            lblRst.Size = new Size(108, 20);
            lblRst.TabIndex = 7;
            lblRst.Text = "Rest Day OT Hours :";
            // 
            // nudRstOTHours
            // 
            nudRstOTHours.DecimalPlaces = 2;
            nudRstOTHours.Font = new Font("Segoe UI", 9F);
            nudRstOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRstOTHours.Location = new Point(123, 40);
            nudRstOTHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudRstOTHours.Name = "nudRstOTHours";
            nudRstOTHours.Size = new Size(70, 23);
            nudRstOTHours.TabIndex = 6;
            // 
            // lblRstOTPay
            // 
            lblRstOTPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRstOTPay.Location = new Point(256, 42);
            lblRstOTPay.Name = "lblRstOTPay";
            lblRstOTPay.Size = new Size(96, 20);
            lblRstOTPay.TabIndex = 8;
            lblRstOTPay.Text = "₱0.00";
            lblRstOTPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHOT
            // 
            lblHOT.Font = new Font("Segoe UI", 9F);
            lblHOT.Location = new Point(12, 66);
            lblHOT.Name = "lblHOT";
            lblHOT.Size = new Size(108, 20);
            lblHOT.TabIndex = 9;
            lblHOT.Text = "Reg. Hol. OT Hrs :";
            // 
            // nudHolOTHours
            // 
            nudHolOTHours.DecimalPlaces = 2;
            nudHolOTHours.Font = new Font("Segoe UI", 9F);
            nudHolOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudHolOTHours.Location = new Point(123, 64);
            nudHolOTHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudHolOTHours.Name = "nudHolOTHours";
            nudHolOTHours.Size = new Size(70, 23);
            nudHolOTHours.TabIndex = 7;
            // 
            // lblHolOTPay
            // 
            lblHolOTPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHolOTPay.Location = new Point(256, 66);
            lblHolOTPay.Name = "lblHolOTPay";
            lblHolOTPay.Size = new Size(96, 20);
            lblHolOTPay.TabIndex = 10;
            lblHolOTPay.Text = "₱0.00";
            lblHolOTPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHolRst
            // 
            lblHolRst.Font = new Font("Segoe UI", 9F);
            lblHolRst.Location = new Point(12, 90);
            lblHolRst.Name = "lblHolRst";
            lblHolRst.Size = new Size(108, 20);
            lblHolRst.TabIndex = 20;
            lblHolRst.Text = "Hol. Rest Day OT :";
            // 
            // nudHolRstOTHours
            // 
            nudHolRstOTHours.DecimalPlaces = 2;
            nudHolRstOTHours.Font = new Font("Segoe UI", 9F);
            nudHolRstOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudHolRstOTHours.Location = new Point(123, 88);
            nudHolRstOTHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudHolRstOTHours.Name = "nudHolRstOTHours";
            nudHolRstOTHours.Size = new Size(70, 23);
            nudHolRstOTHours.TabIndex = 21;
            // 
            // lblHolRstOTPay
            // 
            lblHolRstOTPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHolRstOTPay.Location = new Point(256, 90);
            lblHolRstOTPay.Name = "lblHolRstOTPay";
            lblHolRstOTPay.Size = new Size(96, 20);
            lblHolRstOTPay.TabIndex = 23;
            lblHolRstOTPay.Text = "₱0.00";
            lblHolRstOTPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSHolOT
            // 
            lblSHolOT.Font = new Font("Segoe UI", 9F);
            lblSHolOT.Location = new Point(12, 114);
            lblSHolOT.Name = "lblSHolOT";
            lblSHolOT.Size = new Size(108, 20);
            lblSHolOT.TabIndex = 24;
            lblSHolOT.Text = "Spec. Hol. OT Hrs :";
            // 
            // nudSHolOTHours
            // 
            nudSHolOTHours.DecimalPlaces = 2;
            nudSHolOTHours.Font = new Font("Segoe UI", 9F);
            nudSHolOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudSHolOTHours.Location = new Point(123, 112);
            nudSHolOTHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudSHolOTHours.Name = "nudSHolOTHours";
            nudSHolOTHours.Size = new Size(70, 23);
            nudSHolOTHours.TabIndex = 25;
            // 
            // lblSHolOTPay
            // 
            lblSHolOTPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSHolOTPay.Location = new Point(256, 114);
            lblSHolOTPay.Name = "lblSHolOTPay";
            lblSHolOTPay.Size = new Size(96, 20);
            lblSHolOTPay.TabIndex = 27;
            lblSHolOTPay.Text = "₱0.00";
            lblSHolOTPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grpGovDed
            // 
            grpGovDed.Controls.Add(lblSSSTxt);
            grpGovDed.Controls.Add(txtSSS);
            grpGovDed.Controls.Add(lblRefLbl);
            grpGovDed.Controls.Add(txtSSSRefund);
            grpGovDed.Controls.Add(lblPHTxt);
            grpGovDed.Controls.Add(txtPhilHealth);
            grpGovDed.Controls.Add(lblRefNote);
            grpGovDed.Controls.Add(lblPIBTxt);
            grpGovDed.Controls.Add(txtPagIBIG);
            grpGovDed.Controls.Add(btnResetContributions);
            grpGovDed.Controls.Add(lblWHTax);
            grpGovDed.Controls.Add(txtWithholdingTax);
            grpGovDed.Controls.Add(chkWithholdingTax);
            grpGovDed.Controls.Add(lblAutoTax);
            grpGovDed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpGovDed.Location = new Point(377, 134);
            grpGovDed.Name = "grpGovDed";
            grpGovDed.Size = new Size(473, 118);
            grpGovDed.TabIndex = 6;
            grpGovDed.TabStop = false;
            grpGovDed.Text = "4. Government Deductions";
            // 
            // lblSSSTxt
            // 
            lblSSSTxt.Font = new Font("Segoe UI", 9F);
            lblSSSTxt.Location = new Point(12, 18);
            lblSSSTxt.Name = "lblSSSTxt";
            lblSSSTxt.Size = new Size(105, 20);
            lblSSSTxt.TabIndex = 0;
            lblSSSTxt.Text = "SSS :";
            // 
            // txtSSS
            // 
            txtSSS.Font = new Font("Segoe UI", 9F);
            txtSSS.Location = new Point(139, 16);
            txtSSS.Name = "txtSSS";
            txtSSS.Size = new Size(100, 23);
            txtSSS.TabIndex = 10;
            txtSSS.TextAlign = HorizontalAlignment.Right;
            // 
            // lblRefLbl
            // 
            lblRefLbl.Font = new Font("Segoe UI", 9F);
            lblRefLbl.Location = new Point(246, 18);
            lblRefLbl.Name = "lblRefLbl";
            lblRefLbl.Size = new Size(110, 20);
            lblRefLbl.TabIndex = 11;
            lblRefLbl.Text = "SSS Refund :";
            // 
            // txtSSSRefund
            // 
            txtSSSRefund.Font = new Font("Segoe UI", 9F);
            txtSSSRefund.Location = new Point(358, 16);
            txtSSSRefund.Name = "txtSSSRefund";
            txtSSSRefund.Size = new Size(100, 23);
            txtSSSRefund.TabIndex = 11;
            txtSSSRefund.TextAlign = HorizontalAlignment.Right;
            // 
            // lblPHTxt
            // 
            lblPHTxt.Font = new Font("Segoe UI", 9F);
            lblPHTxt.Location = new Point(12, 42);
            lblPHTxt.Name = "lblPHTxt";
            lblPHTxt.Size = new Size(105, 20);
            lblPHTxt.TabIndex = 12;
            lblPHTxt.Text = "PhilHealth :";
            // 
            // txtPhilHealth
            // 
            txtPhilHealth.Font = new Font("Segoe UI", 9F);
            txtPhilHealth.Location = new Point(139, 40);
            txtPhilHealth.Name = "txtPhilHealth";
            txtPhilHealth.Size = new Size(100, 23);
            txtPhilHealth.TabIndex = 12;
            txtPhilHealth.TextAlign = HorizontalAlignment.Right;
            // 
            // lblRefNote
            // 
            lblRefNote.Font = new Font("Segoe UI", 8F);
            lblRefNote.ForeColor = Color.Gray;
            lblRefNote.Location = new Point(246, 42);
            lblRefNote.Name = "lblRefNote";
            lblRefNote.Size = new Size(130, 16);
            lblRefNote.TabIndex = 13;
            lblRefNote.Text = "(reduces deduction)";
            // 
            // lblPIBTxt
            // 
            lblPIBTxt.Font = new Font("Segoe UI", 9F);
            lblPIBTxt.Location = new Point(12, 66);
            lblPIBTxt.Name = "lblPIBTxt";
            lblPIBTxt.Size = new Size(105, 20);
            lblPIBTxt.TabIndex = 14;
            lblPIBTxt.Text = "Pag-IBIG :";
            // 
            // txtPagIBIG
            // 
            txtPagIBIG.Font = new Font("Segoe UI", 9F);
            txtPagIBIG.Location = new Point(139, 64);
            txtPagIBIG.Name = "txtPagIBIG";
            txtPagIBIG.Size = new Size(100, 23);
            txtPagIBIG.TabIndex = 13;
            txtPagIBIG.TextAlign = HorizontalAlignment.Right;
            // 
            // btnResetContributions
            // 
            btnResetContributions.BackColor = Color.FromArgb(230, 230, 230);
            btnResetContributions.FlatStyle = FlatStyle.Flat;
            btnResetContributions.Font = new Font("Segoe UI", 8F);
            btnResetContributions.Location = new Point(320, 61);
            btnResetContributions.Name = "btnResetContributions";
            btnResetContributions.Size = new Size(138, 26);
            btnResetContributions.TabIndex = 15;
            btnResetContributions.Text = "↺ Reset to Default";
            btnResetContributions.UseVisualStyleBackColor = false;
            btnResetContributions.Click += btnResetContributions_Click;
            // 
            // lblWHTax
            // 
            lblWHTax.Font = new Font("Segoe UI", 9F);
            lblWHTax.Location = new Point(12, 90);
            lblWHTax.Name = "lblWHTax";
            lblWHTax.Size = new Size(105, 20);
            lblWHTax.TabIndex = 16;
            lblWHTax.Text = "Withholding Tax :";
            // 
            // txtWithholdingTax
            // 
            txtWithholdingTax.Font = new Font("Segoe UI", 9F);
            txtWithholdingTax.Location = new Point(139, 88);
            txtWithholdingTax.Name = "txtWithholdingTax";
            txtWithholdingTax.Size = new Size(100, 23);
            txtWithholdingTax.TabIndex = 14;
            txtWithholdingTax.TextAlign = HorizontalAlignment.Right;
            // 
            // lblAutoTax
            // 
            lblAutoTax.Font = new Font("Segoe UI", 7.5F);
            lblAutoTax.ForeColor = Color.Gray;
            lblAutoTax.Location = new Point(334, 92);
            lblAutoTax.Name = "lblAutoTax";
            lblAutoTax.Size = new Size(130, 16);
            lblAutoTax.TabIndex = 17;
            lblAutoTax.Text = "(auto-computed)";
            // 
            // grpLoans
            // 
            grpLoans.Controls.Add(lblSLTxt);
            grpLoans.Controls.Add(txtSSSLoan);
            grpLoans.Controls.Add(lblSAdjTxt);
            grpLoans.Controls.Add(txtSSSAdjustment);
            grpLoans.Controls.Add(lblCATxt);
            grpLoans.Controls.Add(txtCashAdvance);
            grpLoans.Controls.Add(lblMLTxt);
            grpLoans.Controls.Add(txtMealLodging);
            grpLoans.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpLoans.Location = new Point(377, 258);
            grpLoans.Name = "grpLoans";
            grpLoans.Size = new Size(473, 70);
            grpLoans.TabIndex = 7;
            grpLoans.TabStop = false;
            grpLoans.Text = "5. Loans & Other Deductions";
            // 
            // lblSLTxt
            // 
            lblSLTxt.Font = new Font("Segoe UI", 9F);
            lblSLTxt.Location = new Point(12, 18);
            lblSLTxt.Name = "lblSLTxt";
            lblSLTxt.Size = new Size(105, 20);
            lblSLTxt.TabIndex = 0;
            lblSLTxt.Text = "SSS Loan :";
            // 
            // txtSSSLoan
            // 
            txtSSSLoan.Font = new Font("Segoe UI", 9F);
            txtSSSLoan.Location = new Point(139, 16);
            txtSSSLoan.Name = "txtSSSLoan";
            txtSSSLoan.Size = new Size(100, 23);
            txtSSSLoan.TabIndex = 14;
            txtSSSLoan.TextAlign = HorizontalAlignment.Right;
            // 
            // lblSAdjTxt
            // 
            lblSAdjTxt.Font = new Font("Segoe UI", 9F);
            lblSAdjTxt.Location = new Point(246, 18);
            lblSAdjTxt.Name = "lblSAdjTxt";
            lblSAdjTxt.Size = new Size(110, 20);
            lblSAdjTxt.TabIndex = 15;
            lblSAdjTxt.Text = "SSS Adjustment :";
            // 
            // txtSSSAdjustment
            // 
            txtSSSAdjustment.Font = new Font("Segoe UI", 9F);
            txtSSSAdjustment.Location = new Point(358, 16);
            txtSSSAdjustment.Name = "txtSSSAdjustment";
            txtSSSAdjustment.Size = new Size(100, 23);
            txtSSSAdjustment.TabIndex = 15;
            txtSSSAdjustment.TextAlign = HorizontalAlignment.Right;
            // 
            // lblCATxt
            // 
            lblCATxt.Font = new Font("Segoe UI", 9F);
            lblCATxt.Location = new Point(12, 42);
            lblCATxt.Name = "lblCATxt";
            lblCATxt.Size = new Size(105, 20);
            lblCATxt.TabIndex = 16;
            lblCATxt.Text = "Cash Advance/Vale :";
            // 
            // txtCashAdvance
            // 
            txtCashAdvance.Font = new Font("Segoe UI", 9F);
            txtCashAdvance.Location = new Point(139, 40);
            txtCashAdvance.Name = "txtCashAdvance";
            txtCashAdvance.Size = new Size(100, 23);
            txtCashAdvance.TabIndex = 16;
            txtCashAdvance.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMLTxt
            // 
            lblMLTxt.Font = new Font("Segoe UI", 9F);
            lblMLTxt.Location = new Point(246, 42);
            lblMLTxt.Name = "lblMLTxt";
            lblMLTxt.Size = new Size(110, 20);
            lblMLTxt.TabIndex = 17;
            lblMLTxt.Text = "Meal & Lodging :";
            // 
            // txtMealLodging
            // 
            txtMealLodging.Font = new Font("Segoe UI", 9F);
            txtMealLodging.Location = new Point(358, 40);
            txtMealLodging.Name = "txtMealLodging";
            txtMealLodging.Size = new Size(100, 23);
            txtMealLodging.TabIndex = 17;
            txtMealLodging.TextAlign = HorizontalAlignment.Right;
            // 
            // grpAdj
            // 
            grpAdj.Controls.Add(lblEATxt);
            grpAdj.Controls.Add(txtEarnAdjust);
            grpAdj.Controls.Add(lblDATxt);
            grpAdj.Controls.Add(txtDeductAdjust);
            grpAdj.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpAdj.Location = new Point(377, 334);
            grpAdj.Name = "grpAdj";
            grpAdj.Size = new Size(473, 46);
            grpAdj.TabIndex = 8;
            grpAdj.TabStop = false;
            grpAdj.Text = "6. Adjustments";
            // 
            // lblEATxt
            // 
            lblEATxt.Font = new Font("Segoe UI", 9F);
            lblEATxt.Location = new Point(12, 18);
            lblEATxt.Name = "lblEATxt";
            lblEATxt.Size = new Size(105, 20);
            lblEATxt.TabIndex = 0;
            lblEATxt.Text = "Earn Adjustment :";
            // 
            // txtEarnAdjust
            // 
            txtEarnAdjust.Font = new Font("Segoe UI", 9F);
            txtEarnAdjust.Location = new Point(139, 16);
            txtEarnAdjust.Name = "txtEarnAdjust";
            txtEarnAdjust.Size = new Size(100, 23);
            txtEarnAdjust.TabIndex = 18;
            txtEarnAdjust.TextAlign = HorizontalAlignment.Right;
            // 
            // lblDATxt
            // 
            lblDATxt.Font = new Font("Segoe UI", 9F);
            lblDATxt.Location = new Point(246, 18);
            lblDATxt.Name = "lblDATxt";
            lblDATxt.Size = new Size(110, 20);
            lblDATxt.TabIndex = 19;
            lblDATxt.Text = "Deduction Adjust :";
            // 
            // txtDeductAdjust
            // 
            txtDeductAdjust.Font = new Font("Segoe UI", 9F);
            txtDeductAdjust.Location = new Point(358, 16);
            txtDeductAdjust.Name = "txtDeductAdjust";
            txtDeductAdjust.Size = new Size(100, 23);
            txtDeductAdjust.TabIndex = 19;
            txtDeductAdjust.TextAlign = HorizontalAlignment.Right;
            // 
            // grpSummary
            // 
            grpSummary.Controls.Add(lblGrossLbl);
            grpSummary.Controls.Add(lblGrossPay);
            grpSummary.Controls.Add(lblTotalLbl);
            grpSummary.Controls.Add(lblTotalDed);
            grpSummary.Controls.Add(pnlSep);
            grpSummary.Controls.Add(lblNPLbl);
            grpSummary.Controls.Add(lblNetPay);
            grpSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpSummary.Location = new Point(377, 386);
            grpSummary.Name = "grpSummary";
            grpSummary.Size = new Size(473, 134);
            grpSummary.TabIndex = 9;
            grpSummary.TabStop = false;
            grpSummary.Text = "Summary";
            // 
            // lblGrossLbl
            // 
            lblGrossLbl.Font = new Font("Segoe UI", 9F);
            lblGrossLbl.Location = new Point(12, 18);
            lblGrossLbl.Name = "lblGrossLbl";
            lblGrossLbl.Size = new Size(109, 20);
            lblGrossLbl.TabIndex = 0;
            lblGrossLbl.Text = "Gross Pay :";
            // 
            // lblGrossPay
            // 
            lblGrossPay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrossPay.ForeColor = Color.FromArgb(0, 122, 204);
            lblGrossPay.Location = new Point(305, 18);
            lblGrossPay.Name = "lblGrossPay";
            lblGrossPay.Size = new Size(141, 20);
            lblGrossPay.TabIndex = 1;
            lblGrossPay.Text = "₱0.00";
            lblGrossPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalLbl
            // 
            lblTotalLbl.Font = new Font("Segoe UI", 9F);
            lblTotalLbl.Location = new Point(12, 42);
            lblTotalLbl.Name = "lblTotalLbl";
            lblTotalLbl.Size = new Size(109, 20);
            lblTotalLbl.TabIndex = 2;
            lblTotalLbl.Text = "Total Deductions :";
            // 
            // lblTotalDed
            // 
            lblTotalDed.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalDed.ForeColor = Color.Crimson;
            lblTotalDed.Location = new Point(305, 42);
            lblTotalDed.Name = "lblTotalDed";
            lblTotalDed.Size = new Size(141, 20);
            lblTotalDed.TabIndex = 3;
            lblTotalDed.Text = "₱0.00";
            lblTotalDed.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlSep
            // 
            pnlSep.BackColor = Color.Silver;
            pnlSep.Location = new Point(14, 68);
            pnlSep.Name = "pnlSep";
            pnlSep.Size = new Size(431, 1);
            pnlSep.TabIndex = 4;
            // 
            // lblNPLbl
            // 
            lblNPLbl.Font = new Font("Segoe UI", 9F);
            lblNPLbl.Location = new Point(12, 74);
            lblNPLbl.Name = "lblNPLbl";
            lblNPLbl.Size = new Size(80, 50);
            lblNPLbl.TabIndex = 5;
            lblNPLbl.Text = "NET PAY :";
            // 
            // lblNetPay
            // 
            lblNetPay.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNetPay.ForeColor = Color.FromArgb(0, 150, 80);
            lblNetPay.Location = new Point(38, 74);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(403, 50);
            lblNetPay.TabIndex = 6;
            lblNetPay.Text = "₱0.00";
            lblNetPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grpRemarks
            // 
            grpRemarks.Controls.Add(txtRemarks);
            grpRemarks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpRemarks.Location = new Point(10, 506);
            grpRemarks.Name = "grpRemarks";
            grpRemarks.Size = new Size(359, 86);
            grpRemarks.TabIndex = 5;
            grpRemarks.TabStop = false;
            grpRemarks.Text = "Remarks";
            // 
            // txtRemarks
            // 
            txtRemarks.Font = new Font("Segoe UI", 9F);
            txtRemarks.Location = new Point(12, 20);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(333, 56);
            txtRemarks.TabIndex = 20;
            // 
            // lblRemarks
            // 
            lblRemarks.Location = new Point(0, 0);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(0, 0);
            lblRemarks.TabIndex = 10;
            // 
            // btnCompute
            // 
            btnCompute.BackColor = Color.FromArgb(0, 122, 204);
            btnCompute.FlatAppearance.BorderSize = 0;
            btnCompute.FlatStyle = FlatStyle.Flat;
            btnCompute.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCompute.ForeColor = Color.White;
            btnCompute.Location = new Point(395, 543);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(102, 34);
            btnCompute.TabIndex = 11;
            btnCompute.Text = "Compute";
            btnCompute.UseVisualStyleBackColor = false;
            btnCompute.Click += btnCompute_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.Enabled = false;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(505, 543);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(109, 34);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(108, 117, 125);
            btnExport.Enabled = false;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(622, 543);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(105, 34);
            btnExport.TabIndex = 13;
            btnExport.Text = "Export PDF";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(220, 53, 69);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(735, 543);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 34);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblPeriodFromLbl
            // 
            lblPeriodFromLbl.Location = new Point(0, 0);
            lblPeriodFromLbl.Name = "lblPeriodFromLbl";
            lblPeriodFromLbl.Size = new Size(100, 23);
            lblPeriodFromLbl.TabIndex = 0;
            // 
            // lblPeriodToLbl
            // 
            lblPeriodToLbl.Location = new Point(0, 0);
            lblPeriodToLbl.Name = "lblPeriodToLbl";
            lblPeriodToLbl.Size = new Size(100, 23);
            lblPeriodToLbl.TabIndex = 0;
            // 
            // FrmPayrollComputation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 592);
            Controls.Add(pnlEmp);
            Controls.Add(pnlPeriod);
            Controls.Add(grpBasic);
            Controls.Add(grpPremium);
            Controls.Add(grpOT);
            Controls.Add(grpRemarks);
            Controls.Add(grpGovDed);
            Controls.Add(grpLoans);
            Controls.Add(grpAdj);
            Controls.Add(grpSummary);
            Controls.Add(lblRemarks);
            Controls.Add(btnCompute);
            Controls.Add(btnSave);
            Controls.Add(btnExport);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPayrollComputation";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Payroll Computation";
            pnlEmp.ResumeLayout(false);
            pnlPeriod.ResumeLayout(false);
            pnlPeriod.PerformLayout();
            grpBasic.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudDaysPresent).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAllowanceDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOtherEarning).EndInit();
            grpPremium.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudHolidayHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSpecialHolidayHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNDHours).EndInit();
            grpOT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudRegOTHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRstOTHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHolOTHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHolRstOTHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSHolOTHours).EndInit();
            grpGovDed.ResumeLayout(false);
            grpGovDed.PerformLayout();
            grpLoans.ResumeLayout(false);
            grpLoans.PerformLayout();
            grpAdj.ResumeLayout(false);
            grpAdj.PerformLayout();
            grpSummary.ResumeLayout(false);
            grpRemarks.ResumeLayout(false);
            grpRemarks.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblEmpName, lblEmpNo, lblDept, lblPosition;
        private Label lblSalary, lblRateDay, lblTaxStatus, lblStatus, lblPayrollType;
        private Label lblSalLbl, lblRateLbl, lblTaxLbl, lblTypeLbl;
        private Label lblPeriodFromLbl, lblPeriodToLbl, lblStatusPeriod, lblPeriodInfo;
        private Panel pnlEmp, pnlPeriod;
        private Label lblPeriodLbl, lblPeriodTo;
        private ComboBox cboYear, cboMonth, cboPeriod;
        private DateTimePicker dtpStart, dtpEnd;
        private GroupBox grpBasic, grpPremium, grpOT, grpGovDed, grpLoans, grpAdj, grpSummary, grpRemarks;
        private NumericUpDown nudOtherEarning;
        private CheckBox chkOtherEarningTaxable;
        private Label lblOtherEarnLbl;
        private Label lblDP, lblAW, lblAWRes;
        private CheckBox chkAllowanceTaxable, chkWithholdingTax;
        private Label lblHelpHoliday, lblHelpSpecialHoliday, lblHelpRegOT, lblHelpRstOT, lblHelpHolOT, lblHelpHolRstOT, lblHelpSHolOT, lblHelpND;
        private ToolTip tipInfo;
        private Label lblLP, lblHH, lblSHH, lblND;
        private Label lblReg, lblRst, lblHOT, lblHolRst, lblSHolOT;
        private Label lblSSSTxt, lblRefLbl, lblPHTxt, lblRefNote, lblPIBTxt, lblWHTax;
        private Label lblSLTxt, lblSAdjTxt, lblCATxt, lblMLTxt;
        private Label lblEATxt, lblDATxt;
        private Label lblGrossLbl, lblTotalLbl, lblNPLbl;
        private Panel pnlSep;
        private NumericUpDown nudDaysPresent, nudAllowanceDays, nudHolidayHours, nudSpecialHolidayHours, nudNDHours;
        private NumericUpDown nudRegOTHours, nudRstOTHours, nudHolOTHours, nudHolRstOTHours, nudSHolOTHours;
        private TextBox txtSSS, txtPhilHealth, txtPagIBIG, txtSSSRefund, txtWithholdingTax;
        private TextBox txtSSSLoan, txtCashAdvance, txtSSSAdjustment, txtMealLodging;
        private TextBox txtEarnAdjust, txtDeductAdjust, txtRemarks;
        private Label lblBasicPay, lblLongevityPay, lblHolidayPay, lblSpecialHolidayPay, lblNDPay;
        private Label lblRegOTPay, lblRstOTPay, lblHolOTPay, lblHolRstOTPay, lblSHolOTPay;
        private Label lblGrossPay, lblTotalDed, lblNetPay, lblRemarks;
        private Button btnCompute, btnSave, btnExport, btnClose, btnResetContributions;
        private Label lblAutoTax;
    }
}