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
            // Layout reference (not used in code, just documentation):
            // pad=16 ch=20 rh=24 | Left col: LX=10 LW=528 | Right col: RX=548 RW=528
            // contentTop=134 | grpBH=70 grpPH=94 grpOH=94 grpRH=74
            // grpGH=94 grpLH=70 grpAH=46 grpSH=134 | btnY=506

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
            pnlPeriod = new Panel();
            lblPeriodLbl = new Label();
            lblPeriodTo = new Label();
            cboYear = new ComboBox();
            cboMonth = new ComboBox();
            cboPeriod = new ComboBox();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            grpBasic = new GroupBox();
            grpPremium = new GroupBox();
            grpOT = new GroupBox();
            grpGovDed = new GroupBox();
            grpLoans = new GroupBox();
            grpAdj = new GroupBox();
            grpSummary = new GroupBox();
            grpRemarks = new GroupBox();
            nudDaysPresent = new NumericUpDown();
            nudAllowanceDays = new NumericUpDown();
            lblAWRateHint = new Label();
            nudHolidayHours = new NumericUpDown();
            nudNDHours = new NumericUpDown();
            nudRegOTHours = new NumericUpDown();
            nudRstOTHours = new NumericUpDown();
            nudHolOTHours = new NumericUpDown();
            txtSSS = new TextBox();
            txtPhilHealth = new TextBox();
            txtPagIBIG = new TextBox();
            txtSSSRefund = new TextBox();
            txtWithholdingTax = new TextBox();
            lblWHTax = new Label();
            txtSSSLoan = new TextBox();
            txtCashAdvance = new TextBox();
            txtSSSAdjustment = new TextBox();
            txtMealLodging = new TextBox();
            txtEarnAdjust = new TextBox();
            txtDeductAdjust = new TextBox();
            txtRemarks = new TextBox();
            lblBasicPay = new Label();
            lblLongevityPay = new Label();
            lblHolidayPay = new Label();
            lblNDPay = new Label();
            lblRegOTPay = new Label();
            lblRstOTPay = new Label();
            lblHolOTPay = new Label();
            lblGrossPay = new Label();
            lblTotalDed = new Label();
            lblNetPay = new Label();
            lblRemarks = new Label();
            nudOtherEarning = new NumericUpDown();
            chkOtherEarningTaxable = new CheckBox();
            lblOtherEarnLbl = new Label();
            btnCompute = new Button();
            btnSave = new Button();
            btnExport = new Button();
            btnClose = new Button();
            btnResetContributions = new Button();
            lblSalLbl = new Label();
            lblRateLbl = new Label();
            lblTaxLbl = new Label();
            lblTypeLbl = new Label();
            lblPeriodFromLbl = new Label();
            lblPeriodToLbl = new Label();
            lblStatusPeriod = new Label();
            lblDP = new Label();
            lblAW = new Label();
            lblAWRes = new Label();
            lblLP = new Label();
            lblHH = new Label();
            lblND = new Label();
            lblReg = new Label();
            lblRst = new Label();
            lblHOT = new Label();
            lblSSSTxt = new Label();
            lblRefLbl = new Label();
            lblPHTxt = new Label();
            lblRefNote = new Label();
            lblPIBTxt = new Label();
            lblSLTxt = new Label();
            lblSAdjTxt = new Label();
            lblCATxt = new Label();
            lblMLTxt = new Label();
            lblEATxt = new Label();
            lblDATxt = new Label();
            lblGrossLbl = new Label();
            lblTotalLbl = new Label();
            lblNPLbl = new Label();
            pnlSep = new Panel();

            ((System.ComponentModel.ISupportInitialize)nudDaysPresent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOtherEarning).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAllowanceDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHolidayHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNDHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRegOTHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRstOTHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHolOTHours).BeginInit();
            pnlEmp.SuspendLayout();
            pnlPeriod.SuspendLayout();
            grpBasic.SuspendLayout();
            grpPremium.SuspendLayout();
            grpOT.SuspendLayout();
            grpGovDed.SuspendLayout();
            grpLoans.SuspendLayout();
            grpAdj.SuspendLayout();
            grpSummary.SuspendLayout();
            grpRemarks.SuspendLayout();
            SuspendLayout();

            Font f9 = new Font("Segoe UI", 9F);
            Font f9b = new Font("Segoe UI", 9F, FontStyle.Bold);
            Font f8 = new Font("Segoe UI", 8F);
            Font f10b = new Font("Segoe UI", 10F, FontStyle.Bold);
            Font f20b = new Font("Segoe UI", 20F, FontStyle.Bold);
            Color blue = Color.FromArgb(0, 122, 204);
            Color dkgreen = Color.FromArgb(0, 150, 80);
            Color crimson = Color.Crimson;
            Color silver = Color.Silver;
            Color gray = Color.Gray;

            // ── pnlEmp ────────────────────────────────────────────────────
            lblEmpName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblEmpName.ForeColor = Color.White;
            lblEmpName.Location = new Point(12, 6);
            lblEmpName.Size = new Size(500, 24);
            lblEmpName.Name = "lblEmpName";

            lblEmpNo.Font = f9; lblEmpNo.ForeColor = Color.White;
            lblEmpNo.Location = new Point(12, 34); lblEmpNo.Size = new Size(200, 20); lblEmpNo.Name = "lblEmpNo";

            lblPosition.Font = f9; lblPosition.ForeColor = Color.White;
            lblPosition.Location = new Point(220, 34); lblPosition.Size = new Size(240, 20); lblPosition.Name = "lblPosition";

            lblDept.Font = f9; lblDept.ForeColor = Color.White;
            lblDept.Location = new Point(12, 56); lblDept.Size = new Size(360, 20); lblDept.Name = "lblDept";

            lblSalLbl.Text = "Monthly Salary :"; lblSalLbl.Left = 620; lblSalLbl.Top = 12;
            lblSalLbl.Width = 140; lblSalLbl.Height = 20; lblSalLbl.Font = f9; lblSalLbl.ForeColor = Color.White; lblSalLbl.AutoSize = false;

            lblSalary.Font = f9b; lblSalary.ForeColor = Color.White;
            lblSalary.Location = new Point(764, 12); lblSalary.Size = new Size(200, 20);
            lblSalary.TextAlign = ContentAlignment.MiddleRight; lblSalary.Name = "lblSalary";

            lblRateLbl.Text = "Rate / Day :"; lblRateLbl.Left = 620; lblRateLbl.Top = 36;
            lblRateLbl.Width = 140; lblRateLbl.Height = 20; lblRateLbl.Font = f9; lblRateLbl.ForeColor = Color.White; lblRateLbl.AutoSize = false;

            lblRateDay.Font = f9b; lblRateDay.ForeColor = Color.White;
            lblRateDay.Location = new Point(764, 36); lblRateDay.Size = new Size(200, 20);
            lblRateDay.TextAlign = ContentAlignment.MiddleRight; lblRateDay.Name = "lblRateDay";

            lblTaxLbl.Text = "Tax Status :"; lblTaxLbl.Left = 620; lblTaxLbl.Top = 58;
            lblTaxLbl.Width = 100; lblTaxLbl.Height = 20; lblTaxLbl.Font = f9; lblTaxLbl.ForeColor = Color.White; lblTaxLbl.AutoSize = false;

            lblTaxStatus.Font = f9; lblTaxStatus.ForeColor = Color.White;
            lblTaxStatus.Location = new Point(724, 58); lblTaxStatus.Size = new Size(80, 20); lblTaxStatus.Name = "lblTaxStatus";

            lblTypeLbl.Text = "Type :"; lblTypeLbl.Left = 810; lblTypeLbl.Top = 58;
            lblTypeLbl.Width = 50; lblTypeLbl.Height = 20; lblTypeLbl.Font = f9; lblTypeLbl.ForeColor = Color.White; lblTypeLbl.AutoSize = false;

            lblPayrollType.Font = f9b; lblPayrollType.ForeColor = Color.Yellow;
            lblPayrollType.Location = new Point(862, 58); lblPayrollType.Size = new Size(130, 20); lblPayrollType.Name = "lblPayrollType";

            lblStatus.Font = f9b; lblStatus.ForeColor = dkgreen; lblStatus.AutoSize = false;
            lblStatus.Location = new Point(0, 0); lblStatus.Size = new Size(0, 0); lblStatus.Visible = false; lblStatus.Name = "lblStatus";

            pnlEmp.BackColor = blue;
            pnlEmp.Location = new Point(0, 0); pnlEmp.Size = new Size(1100, 82); pnlEmp.Name = "pnlEmp";
            pnlEmp.Controls.AddRange(new Control[] {
                lblEmpName, lblEmpNo, lblPosition, lblDept,
                lblSalLbl, lblSalary, lblRateLbl, lblRateDay,
                lblTaxLbl, lblTaxStatus, lblTypeLbl, lblPayrollType, lblStatus });

            // ── pnlPeriod ─────────────────────────────────────────────────
            lblPeriodLbl.Text = "Payroll Period :"; lblPeriodLbl.AutoSize = true;
            lblPeriodLbl.Font = f9b; lblPeriodLbl.Location = new Point(12, 13); lblPeriodLbl.Name = "lblPeriodLbl";

            cboYear.DropDownStyle = ComboBoxStyle.DropDownList; cboYear.Font = f9;
            cboYear.Location = new Point(130, 11); cboYear.Size = new Size(80, 20); cboYear.Name = "cboYear";

            cboMonth.DropDownStyle = ComboBoxStyle.DropDownList; cboMonth.Font = f9;
            cboMonth.Location = new Point(218, 11); cboMonth.Size = new Size(118, 20); cboMonth.Name = "cboMonth";

            lblPeriodTo.Text = "Period :"; lblPeriodTo.AutoSize = true;
            lblPeriodTo.Font = f9b; lblPeriodTo.Location = new Point(346, 13); lblPeriodTo.Name = "lblPeriodTo";

            cboPeriod.DropDownStyle = ComboBoxStyle.DropDownList; cboPeriod.Font = f9;
            cboPeriod.Location = new Point(400, 11); cboPeriod.Size = new Size(175, 20); cboPeriod.Name = "cboPeriod";

            lblPeriodFromLbl.Text = "From :"; lblPeriodFromLbl.AutoSize = true;
            lblPeriodFromLbl.Font = f9b; lblPeriodFromLbl.Location = new Point(585, 13);

            dtpStart.Font = f9; dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(628, 11); dtpStart.Size = new Size(110, 20); dtpStart.Name = "dtpStart";

            lblPeriodToLbl.Text = "To :"; lblPeriodToLbl.AutoSize = true;
            lblPeriodToLbl.Font = f9b; lblPeriodToLbl.Location = new Point(744, 13);

            dtpEnd.Font = f9; dtpEnd.Format = DateTimePickerFormat.Short;
            dtpEnd.Location = new Point(772, 11); dtpEnd.Size = new Size(110, 20); dtpEnd.Name = "dtpEnd";

            lblStatusPeriod.Font = f9b; lblStatusPeriod.ForeColor = dkgreen; lblStatusPeriod.AutoSize = false;
            lblStatusPeriod.Location = new Point(900, 13); lblStatusPeriod.Size = new Size(180, 20); lblStatusPeriod.Name = "lblStatusPeriod";

            pnlPeriod.BackColor = Color.FromArgb(245, 245, 245);
            pnlPeriod.Location = new Point(0, 82); pnlPeriod.Size = new Size(1100, 44); pnlPeriod.Name = "pnlPeriod";
            pnlPeriod.Controls.AddRange(new Control[] {
                lblPeriodLbl, cboYear, cboMonth, lblPeriodTo, cboPeriod,
                lblPeriodFromLbl, dtpStart, lblPeriodToLbl, dtpEnd, lblStatusPeriod });

            // ── grpBasic (top=134 h=70) ────────────────────────────────────
            lblDP.Text = "Days Present :"; lblDP.Left = 12; lblDP.Top = 18;
            lblDP.Width = 175; lblDP.Height = 20; lblDP.Font = f9; lblDP.AutoSize = false;

            nudDaysPresent.Left = 190; nudDaysPresent.Top = 16; nudDaysPresent.Width = 120; nudDaysPresent.Height = 20;
            nudDaysPresent.Font = f9; nudDaysPresent.DecimalPlaces = 2; nudDaysPresent.Maximum = 31; nudDaysPresent.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDaysPresent.Name = "nudDaysPresent"; nudDaysPresent.TabIndex = 1;

            lblBasicPay.Left = 318; lblBasicPay.Top = 18; lblBasicPay.Width = 196; lblBasicPay.Height = 20;
            lblBasicPay.Font = f9b; lblBasicPay.TextAlign = ContentAlignment.MiddleRight;
            lblBasicPay.Text = "₱0.00"; lblBasicPay.AutoSize = false; lblBasicPay.Name = "lblBasicPay";

            lblAW.Text = "Allow. Days :"; lblAW.Left = 12; lblAW.Top = 42;
            lblAW.Width = 130; lblAW.Height = 20; lblAW.Font = f9; lblAW.AutoSize = false;

            nudAllowanceDays.Left = 146; nudAllowanceDays.Top = 40; nudAllowanceDays.Width = 70; nudAllowanceDays.Height = 20;
            nudAllowanceDays.Font = f9; nudAllowanceDays.DecimalPlaces = 1; nudAllowanceDays.Maximum = 31; nudAllowanceDays.Increment = 0.5m;
            nudAllowanceDays.Name = "nudAllowanceDays"; nudAllowanceDays.TabIndex = 2;
            nudAllowanceDays.ValueChanged += nudAllowanceDays_ValueChanged;

            lblAWRateHint.Left = 224; lblAWRateHint.Top = 42; lblAWRateHint.Width = 90; lblAWRateHint.Height = 18;
            lblAWRateHint.Font = new Font("Segoe UI", 7.5F, FontStyle.Italic); lblAWRateHint.ForeColor = System.Drawing.Color.Gray;
            lblAWRateHint.Text = "₱0.00/day × 0"; lblAWRateHint.AutoSize = false;

            lblAWRes.Left = 318; lblAWRes.Top = 42; lblAWRes.Width = 196; lblAWRes.Height = 20;
            lblAWRes.Font = f9b; lblAWRes.TextAlign = ContentAlignment.MiddleRight;
            lblAWRes.Text = "₱0.00"; lblAWRes.AutoSize = false;

            lblOtherEarnLbl.Text = "Other Earning :"; lblOtherEarnLbl.Left = 12; lblOtherEarnLbl.Top = 66;
            lblOtherEarnLbl.Width = 175; lblOtherEarnLbl.Height = 20; lblOtherEarnLbl.Font = f9; lblOtherEarnLbl.AutoSize = false;

            nudOtherEarning.Left = 190; nudOtherEarning.Top = 64; nudOtherEarning.Width = 120; nudOtherEarning.Height = 20;
            nudOtherEarning.Font = f9; nudOtherEarning.DecimalPlaces = 2; nudOtherEarning.Maximum = 999999; nudOtherEarning.Increment = 100;
            nudOtherEarning.ThousandsSeparator = true; nudOtherEarning.Name = "nudOtherEarning"; nudOtherEarning.TabIndex = 3;

            chkOtherEarningTaxable.Text = "Taxable"; chkOtherEarningTaxable.Left = 318; chkOtherEarningTaxable.Top = 65;
            chkOtherEarningTaxable.Width = 90; chkOtherEarningTaxable.Height = 20; chkOtherEarningTaxable.Font = f9;
            chkOtherEarningTaxable.Checked = false; chkOtherEarningTaxable.Name = "chkOtherEarningTaxable";

            grpBasic.Text = "1. Basic Pay"; grpBasic.Font = f9b;
            grpBasic.Location = new Point(10, 134); grpBasic.Size = new Size(528, 94); grpBasic.Name = "grpBasic";
            grpBasic.Controls.AddRange(new Control[] { lblDP, nudDaysPresent, lblBasicPay, lblAW, nudAllowanceDays, lblAWRateHint, lblAWRes,
                lblOtherEarnLbl, nudOtherEarning, chkOtherEarningTaxable });

            // ── grpPremium (top=278 h=94) ──────────────────────────────────
            lblLP.Text = "Longevity Pay :"; lblLP.Left = 12; lblLP.Top = 18;
            lblLP.Width = 175; lblLP.Height = 20; lblLP.Font = f9; lblLP.AutoSize = false;

            lblLongevityPay.Left = 318; lblLongevityPay.Top = 18; lblLongevityPay.Width = 196; lblLongevityPay.Height = 20;
            lblLongevityPay.Font = f9b; lblLongevityPay.TextAlign = ContentAlignment.MiddleRight;
            lblLongevityPay.Text = "₱0.00"; lblLongevityPay.AutoSize = false; lblLongevityPay.Name = "lblLongevityPay";

            lblHH.Text = "Holiday Hours :"; lblHH.Left = 12; lblHH.Top = 42;
            lblHH.Width = 175; lblHH.Height = 20; lblHH.Font = f9; lblHH.AutoSize = false;

            nudHolidayHours.Left = 190; nudHolidayHours.Top = 40; nudHolidayHours.Width = 120; nudHolidayHours.Height = 20;
            nudHolidayHours.Font = f9; nudHolidayHours.DecimalPlaces = 2; nudHolidayHours.Maximum = 300; nudHolidayHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudHolidayHours.Name = "nudHolidayHours"; nudHolidayHours.TabIndex = 3;

            lblHolidayPay.Left = 318; lblHolidayPay.Top = 42; lblHolidayPay.Width = 196; lblHolidayPay.Height = 20;
            lblHolidayPay.Font = f9b; lblHolidayPay.TextAlign = ContentAlignment.MiddleRight;
            lblHolidayPay.Text = "₱0.00"; lblHolidayPay.AutoSize = false; lblHolidayPay.Name = "lblHolidayPay";

            lblND.Text = "Night Diff. Hours :"; lblND.Left = 12; lblND.Top = 66;
            lblND.Width = 175; lblND.Height = 20; lblND.Font = f9; lblND.AutoSize = false;

            nudNDHours.Left = 190; nudNDHours.Top = 64; nudNDHours.Width = 120; nudNDHours.Height = 20;
            nudNDHours.Font = f9; nudNDHours.DecimalPlaces = 2; nudNDHours.Maximum = 300; nudNDHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudNDHours.Name = "nudNDHours"; nudNDHours.TabIndex = 4;

            lblNDPay.Left = 318; lblNDPay.Top = 66; lblNDPay.Width = 196; lblNDPay.Height = 20;
            lblNDPay.Font = f9b; lblNDPay.TextAlign = ContentAlignment.MiddleRight;
            lblNDPay.Text = "₱0.00"; lblNDPay.AutoSize = false; lblNDPay.Name = "lblNDPay";

            grpPremium.Text = "2. Premium Pay"; grpPremium.Font = f9b;
            grpPremium.Location = new Point(10, 234); grpPremium.Size = new Size(528, 94); grpPremium.Name = "grpPremium";
            grpPremium.Controls.AddRange(new Control[] {
                lblLP, lblLongevityPay, lblHH, nudHolidayHours, lblHolidayPay, lblND, nudNDHours, lblNDPay });

            // ── grpOT (top=310 h=94) ──────────────────────────────────────
            lblReg.Text = "Regular OT Hours :"; lblReg.Left = 12; lblReg.Top = 18;
            lblReg.Width = 175; lblReg.Height = 20; lblReg.Font = f9; lblReg.AutoSize = false;

            nudRegOTHours.Left = 190; nudRegOTHours.Top = 16; nudRegOTHours.Width = 120; nudRegOTHours.Height = 20;
            nudRegOTHours.Font = f9; nudRegOTHours.DecimalPlaces = 2; nudRegOTHours.Maximum = 300; nudRegOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRegOTHours.Name = "nudRegOTHours"; nudRegOTHours.TabIndex = 5;

            lblRegOTPay.Left = 318; lblRegOTPay.Top = 18; lblRegOTPay.Width = 196; lblRegOTPay.Height = 20;
            lblRegOTPay.Font = f9b; lblRegOTPay.TextAlign = ContentAlignment.MiddleRight;
            lblRegOTPay.Text = "₱0.00"; lblRegOTPay.AutoSize = false; lblRegOTPay.Name = "lblRegOTPay";

            lblRst.Text = "Rest Day OT Hours :"; lblRst.Left = 12; lblRst.Top = 42;
            lblRst.Width = 175; lblRst.Height = 20; lblRst.Font = f9; lblRst.AutoSize = false;

            nudRstOTHours.Left = 190; nudRstOTHours.Top = 40; nudRstOTHours.Width = 120; nudRstOTHours.Height = 20;
            nudRstOTHours.Font = f9; nudRstOTHours.DecimalPlaces = 2; nudRstOTHours.Maximum = 300; nudRstOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRstOTHours.Name = "nudRstOTHours"; nudRstOTHours.TabIndex = 6;

            lblRstOTPay.Left = 318; lblRstOTPay.Top = 42; lblRstOTPay.Width = 196; lblRstOTPay.Height = 20;
            lblRstOTPay.Font = f9b; lblRstOTPay.TextAlign = ContentAlignment.MiddleRight;
            lblRstOTPay.Text = "₱0.00"; lblRstOTPay.AutoSize = false; lblRstOTPay.Name = "lblRstOTPay";

            lblHOT.Text = "Holiday OT Hours :"; lblHOT.Left = 12; lblHOT.Top = 66;
            lblHOT.Width = 175; lblHOT.Height = 20; lblHOT.Font = f9; lblHOT.AutoSize = false;

            nudHolOTHours.Left = 190; nudHolOTHours.Top = 64; nudHolOTHours.Width = 120; nudHolOTHours.Height = 20;
            nudHolOTHours.Font = f9; nudHolOTHours.DecimalPlaces = 2; nudHolOTHours.Maximum = 300; nudHolOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudHolOTHours.Name = "nudHolOTHours"; nudHolOTHours.TabIndex = 7;

            lblHolOTPay.Left = 318; lblHolOTPay.Top = 66; lblHolOTPay.Width = 196; lblHolOTPay.Height = 20;
            lblHolOTPay.Font = f9b; lblHolOTPay.TextAlign = ContentAlignment.MiddleRight;
            lblHolOTPay.Text = "₱0.00"; lblHolOTPay.AutoSize = false; lblHolOTPay.Name = "lblHolOTPay";

            grpOT.Text = "3. Overtime Pay"; grpOT.Font = f9b;
            grpOT.Location = new Point(10, 334); grpOT.Size = new Size(528, 94); grpOT.Name = "grpOT";
            grpOT.Controls.AddRange(new Control[] {
                lblReg, nudRegOTHours, lblRegOTPay,
                lblRst, nudRstOTHours, lblRstOTPay,
                lblHOT, nudHolOTHours, lblHolOTPay });

            // ── grpRemarks (top=410 h=74) ──────────────────────────────────
            txtRemarks.Font = f9; txtRemarks.Multiline = true; txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Location = new Point(12, 20); txtRemarks.Size = new Size(504, 44);
            txtRemarks.Name = "txtRemarks"; txtRemarks.TabIndex = 20;

            lblRemarks.Text = ""; lblRemarks.AutoSize = false;
            lblRemarks.Size = new Size(0, 0); lblRemarks.Name = "lblRemarks";

            grpRemarks.Text = "Remarks"; grpRemarks.Font = f9b;
            grpRemarks.Location = new Point(10, 434); grpRemarks.Size = new Size(528, 74); grpRemarks.Name = "grpRemarks";
            grpRemarks.Controls.Add(txtRemarks);

            // ── grpGovDed (top=134 h=94) ───────────────────────────────────
            lblSSSTxt.Text = "SSS :"; lblSSSTxt.Left = 12; lblSSSTxt.Top = 18;
            lblSSSTxt.Width = 146; lblSSSTxt.Height = 20; lblSSSTxt.Font = f9; lblSSSTxt.AutoSize = false;

            txtSSS.Left = 160; txtSSS.Top = 16; txtSSS.Width = 140; txtSSS.Height = 20;
            txtSSS.Font = f9; txtSSS.TextAlign = HorizontalAlignment.Right; txtSSS.Name = "txtSSS"; txtSSS.TabIndex = 10;

            lblRefLbl.Text = "SSS Refund :"; lblRefLbl.Left = 308; lblRefLbl.Top = 18;
            lblRefLbl.Width = 110; lblRefLbl.Height = 20; lblRefLbl.Font = f9; lblRefLbl.AutoSize = false;

            txtSSSRefund.Left = 420; txtSSSRefund.Top = 16; txtSSSRefund.Width = 100; txtSSSRefund.Height = 20;
            txtSSSRefund.Font = f9; txtSSSRefund.TextAlign = HorizontalAlignment.Right; txtSSSRefund.Name = "txtSSSRefund"; txtSSSRefund.TabIndex = 11;

            lblPHTxt.Text = "PhilHealth :"; lblPHTxt.Left = 12; lblPHTxt.Top = 42;
            lblPHTxt.Width = 146; lblPHTxt.Height = 20; lblPHTxt.Font = f9; lblPHTxt.AutoSize = false;

            txtPhilHealth.Left = 160; txtPhilHealth.Top = 40; txtPhilHealth.Width = 140; txtPhilHealth.Height = 20;
            txtPhilHealth.Font = f9; txtPhilHealth.TextAlign = HorizontalAlignment.Right; txtPhilHealth.Name = "txtPhilHealth"; txtPhilHealth.TabIndex = 12;

            lblRefNote.Text = "(reduces deduction)"; lblRefNote.Left = 308; lblRefNote.Top = 42;
            lblRefNote.Width = 130; lblRefNote.Height = 16; lblRefNote.Font = f8; lblRefNote.ForeColor = gray; lblRefNote.AutoSize = false;

            lblPIBTxt.Text = "Pag-IBIG :"; lblPIBTxt.Left = 12; lblPIBTxt.Top = 66;
            lblPIBTxt.Width = 146; lblPIBTxt.Height = 20; lblPIBTxt.Font = f9; lblPIBTxt.AutoSize = false;

            txtPagIBIG.Left = 160; txtPagIBIG.Top = 64; txtPagIBIG.Width = 140; txtPagIBIG.Height = 20;
            txtPagIBIG.Font = f9; txtPagIBIG.TextAlign = HorizontalAlignment.Right; txtPagIBIG.Name = "txtPagIBIG"; txtPagIBIG.TabIndex = 13;

            // Withholding Tax row (row 4 of grpGovDed at y=90)
            lblWHTax.Text = "Withholding Tax :"; lblWHTax.Left = 12; lblWHTax.Top = 90;
            lblWHTax.Width = 146; lblWHTax.Height = 20; lblWHTax.Font = f9; lblWHTax.AutoSize = false;
            txtWithholdingTax.Left = 160; txtWithholdingTax.Top = 88; txtWithholdingTax.Width = 140; txtWithholdingTax.Height = 20;
            txtWithholdingTax.Font = f9; txtWithholdingTax.TextAlign = HorizontalAlignment.Right;
            txtWithholdingTax.Name = "txtWithholdingTax"; txtWithholdingTax.TabIndex = 14;
            var lblAutoTax = new Label(); lblAutoTax.Text = "(auto-computed, editable)";
            lblAutoTax.Left = 308; lblAutoTax.Top = 90; lblAutoTax.Width = 180; lblAutoTax.Height = 16;
            lblAutoTax.Font = new Font("Segoe UI", 7.5F); lblAutoTax.ForeColor = gray; lblAutoTax.AutoSize = false;

            btnResetContributions.BackColor = Color.FromArgb(230, 230, 230);
            btnResetContributions.Font = f8; btnResetContributions.FlatStyle = FlatStyle.Flat;
            btnResetContributions.FlatAppearance.BorderSize = 1;
            btnResetContributions.Location = new Point(308, 64); btnResetContributions.Size = new Size(138, 20);
            btnResetContributions.Text = "\u21ba Reset to Default"; btnResetContributions.Name = "btnResetContributions";
            btnResetContributions.Click += btnResetContributions_Click;

            grpGovDed.Text = "4. Government Deductions"; grpGovDed.Font = f9b;
            grpGovDed.Location = new Point(548, 134); grpGovDed.Size = new Size(528, 118); grpGovDed.Name = "grpGovDed";
            grpGovDed.Controls.AddRange(new Control[] {
                lblSSSTxt, txtSSS, lblRefLbl, txtSSSRefund,
                lblPHTxt, txtPhilHealth, lblRefNote, lblPIBTxt, txtPagIBIG, btnResetContributions,
                lblWHTax, txtWithholdingTax, lblAutoTax });

            // ── grpLoans (top=234 h=70) ────────────────────────────────────
            lblSLTxt.Text = "SSS Loan :"; lblSLTxt.Left = 12; lblSLTxt.Top = 18;
            lblSLTxt.Width = 146; lblSLTxt.Height = 20; lblSLTxt.Font = f9; lblSLTxt.AutoSize = false;

            txtSSSLoan.Left = 160; txtSSSLoan.Top = 16; txtSSSLoan.Width = 140; txtSSSLoan.Height = 20;
            txtSSSLoan.Font = f9; txtSSSLoan.TextAlign = HorizontalAlignment.Right; txtSSSLoan.Name = "txtSSSLoan"; txtSSSLoan.TabIndex = 14;

            lblSAdjTxt.Text = "SSS Adjustment :"; lblSAdjTxt.Left = 308; lblSAdjTxt.Top = 18;
            lblSAdjTxt.Width = 110; lblSAdjTxt.Height = 20; lblSAdjTxt.Font = f9; lblSAdjTxt.AutoSize = false;

            txtSSSAdjustment.Left = 420; txtSSSAdjustment.Top = 16; txtSSSAdjustment.Width = 100; txtSSSAdjustment.Height = 20;
            txtSSSAdjustment.Font = f9; txtSSSAdjustment.TextAlign = HorizontalAlignment.Right; txtSSSAdjustment.Name = "txtSSSAdjustment"; txtSSSAdjustment.TabIndex = 15;

            lblCATxt.Text = "Cash Advance/Vale :"; lblCATxt.Left = 12; lblCATxt.Top = 42;
            lblCATxt.Width = 146; lblCATxt.Height = 20; lblCATxt.Font = f9; lblCATxt.AutoSize = false;

            txtCashAdvance.Left = 160; txtCashAdvance.Top = 40; txtCashAdvance.Width = 140; txtCashAdvance.Height = 20;
            txtCashAdvance.Font = f9; txtCashAdvance.TextAlign = HorizontalAlignment.Right; txtCashAdvance.Name = "txtCashAdvance"; txtCashAdvance.TabIndex = 16;

            lblMLTxt.Text = "Meal & Lodging :"; lblMLTxt.Left = 308; lblMLTxt.Top = 42;
            lblMLTxt.Width = 110; lblMLTxt.Height = 20; lblMLTxt.Font = f9; lblMLTxt.AutoSize = false;

            txtMealLodging.Left = 420; txtMealLodging.Top = 40; txtMealLodging.Width = 100; txtMealLodging.Height = 20;
            txtMealLodging.Font = f9; txtMealLodging.TextAlign = HorizontalAlignment.Right; txtMealLodging.Name = "txtMealLodging"; txtMealLodging.TabIndex = 17;

            grpLoans.Text = "5. Loans & Other Deductions"; grpLoans.Font = f9b;
            grpLoans.Location = new Point(548, 258); grpLoans.Size = new Size(528, 70); grpLoans.Name = "grpLoans";
            grpLoans.Controls.AddRange(new Control[] {
                lblSLTxt, txtSSSLoan, lblSAdjTxt, txtSSSAdjustment,
                lblCATxt, txtCashAdvance, lblMLTxt, txtMealLodging });

            // ── grpAdj (top=310 h=46) ─────────────────────────────────────
            lblEATxt.Text = "Earn Adjustment :"; lblEATxt.Left = 12; lblEATxt.Top = 18;
            lblEATxt.Width = 146; lblEATxt.Height = 20; lblEATxt.Font = f9; lblEATxt.AutoSize = false;

            txtEarnAdjust.Left = 160; txtEarnAdjust.Top = 16; txtEarnAdjust.Width = 140; txtEarnAdjust.Height = 20;
            txtEarnAdjust.Font = f9; txtEarnAdjust.TextAlign = HorizontalAlignment.Right; txtEarnAdjust.Name = "txtEarnAdjust"; txtEarnAdjust.TabIndex = 18;

            lblDATxt.Text = "Deduction Adjust :"; lblDATxt.Left = 308; lblDATxt.Top = 18;
            lblDATxt.Width = 110; lblDATxt.Height = 20; lblDATxt.Font = f9; lblDATxt.AutoSize = false;

            txtDeductAdjust.Left = 420; txtDeductAdjust.Top = 16; txtDeductAdjust.Width = 100; txtDeductAdjust.Height = 20;
            txtDeductAdjust.Font = f9; txtDeductAdjust.TextAlign = HorizontalAlignment.Right; txtDeductAdjust.Name = "txtDeductAdjust"; txtDeductAdjust.TabIndex = 19;

            grpAdj.Text = "6. Adjustments"; grpAdj.Font = f9b;
            grpAdj.Location = new Point(548, 334); grpAdj.Size = new Size(528, 46); grpAdj.Name = "grpAdj";
            grpAdj.Controls.AddRange(new Control[] { lblEATxt, txtEarnAdjust, lblDATxt, txtDeductAdjust });

            // ── grpSummary (top=362 h=134) ────────────────────────────────
            lblGrossLbl.Text = "Gross Pay :"; lblGrossLbl.Left = 12; lblGrossLbl.Top = 18;
            lblGrossLbl.Width = 150; lblGrossLbl.Height = 20; lblGrossLbl.Font = f9; lblGrossLbl.AutoSize = false;

            lblGrossPay.Left = 280; lblGrossPay.Top = 18; lblGrossPay.Width = 240; lblGrossPay.Height = 20;
            lblGrossPay.Font = f10b; lblGrossPay.ForeColor = blue; lblGrossPay.TextAlign = ContentAlignment.MiddleRight;
            lblGrossPay.Text = "₱0.00"; lblGrossPay.AutoSize = false; lblGrossPay.Name = "lblGrossPay";

            lblTotalLbl.Text = "Total Deductions :"; lblTotalLbl.Left = 12; lblTotalLbl.Top = 42;
            lblTotalLbl.Width = 150; lblTotalLbl.Height = 20; lblTotalLbl.Font = f9; lblTotalLbl.AutoSize = false;

            lblTotalDed.Left = 280; lblTotalDed.Top = 42; lblTotalDed.Width = 240; lblTotalDed.Height = 20;
            lblTotalDed.Font = f10b; lblTotalDed.ForeColor = crimson; lblTotalDed.TextAlign = ContentAlignment.MiddleRight;
            lblTotalDed.Text = "₱0.00"; lblTotalDed.AutoSize = false; lblTotalDed.Name = "lblTotalDed";

            pnlSep.BackColor = silver; pnlSep.Left = 10; pnlSep.Top = 68; pnlSep.Width = 502; pnlSep.Height = 1;

            lblNPLbl.Text = "NET PAY :"; lblNPLbl.Left = 12; lblNPLbl.Top = 74;
            lblNPLbl.Width = 80; lblNPLbl.Height = 50; lblNPLbl.Font = f9; lblNPLbl.AutoSize = false;

            lblNetPay.Left = 10; lblNetPay.Top = 74; lblNetPay.Width = 502; lblNetPay.Height = 50;
            lblNetPay.Font = f20b; lblNetPay.ForeColor = dkgreen; lblNetPay.TextAlign = ContentAlignment.MiddleRight;
            lblNetPay.Text = "₱0.00"; lblNetPay.AutoSize = false; lblNetPay.Name = "lblNetPay";

            grpSummary.Text = "Summary"; grpSummary.Font = f9b;
            grpSummary.Location = new Point(548, 386); grpSummary.Size = new Size(528, 134); grpSummary.Name = "grpSummary";
            grpSummary.Controls.AddRange(new Control[] {
                lblGrossLbl, lblGrossPay, lblTotalLbl, lblTotalDed, pnlSep, lblNPLbl, lblNetPay });

            // ── Buttons (btnY=506) ─────────────────────────────────────────
            btnCompute.BackColor = blue; btnCompute.FlatStyle = FlatStyle.Flat; btnCompute.FlatAppearance.BorderSize = 0;
            btnCompute.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnCompute.ForeColor = Color.White;
            btnCompute.Location = new Point(570, 530); btnCompute.Size = new Size(115, 34);
            btnCompute.Text = "Compute"; btnCompute.Name = "btnCompute"; btnCompute.Click += btnCompute_Click;

            btnSave.BackColor = Color.FromArgb(40, 167, 69); btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(693, 530); btnSave.Size = new Size(115, 34);
            btnSave.Text = "Save"; btnSave.Enabled = false; btnSave.Name = "btnSave"; btnSave.Click += btnSave_Click;

            btnExport.BackColor = Color.FromArgb(108, 117, 125); btnExport.FlatStyle = FlatStyle.Flat; btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(816, 530); btnExport.Size = new Size(115, 34);
            btnExport.Text = "Export PDF"; btnExport.Enabled = false; btnExport.Name = "btnExport"; btnExport.Click += btnExport_Click;

            btnClose.BackColor = Color.FromArgb(220, 53, 69); btnClose.FlatStyle = FlatStyle.Flat; btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(939, 530); btnClose.Size = new Size(115, 34);
            btnClose.Text = "Close"; btnClose.Name = "btnClose"; btnClose.Click += btnClose_Click;

            // ── Form ──────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 576);
            Controls.AddRange(new Control[] {
                pnlEmp, pnlPeriod,
                grpBasic, grpPremium, grpOT, grpRemarks,
                grpGovDed, grpLoans, grpAdj, grpSummary,
                lblRemarks,
                btnCompute, btnSave, btnExport, btnClose });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FrmPayrollComputation"; Text = "Payroll Computation";

            ((System.ComponentModel.ISupportInitialize)nudDaysPresent).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOtherEarning).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAllowanceDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHolidayHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNDHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRegOTHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRstOTHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHolOTHours).EndInit();
            pnlEmp.ResumeLayout(false);
            pnlPeriod.ResumeLayout(false);
            grpBasic.ResumeLayout(false);
            grpPremium.ResumeLayout(false);
            grpOT.ResumeLayout(false);
            grpGovDed.ResumeLayout(false);
            grpLoans.ResumeLayout(false);
            grpAdj.ResumeLayout(false);
            grpSummary.ResumeLayout(false);
            grpRemarks.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Label lblEmpName, lblEmpNo, lblDept, lblPosition;
        private Label lblSalary, lblRateDay, lblTaxStatus, lblStatus, lblPayrollType;
        private Label lblSalLbl, lblRateLbl, lblTaxLbl, lblTypeLbl;
        private Label lblPeriodFromLbl, lblPeriodToLbl, lblStatusPeriod;
        private Panel pnlEmp, pnlPeriod;
        private Label lblPeriodLbl, lblPeriodTo;
        private ComboBox cboYear, cboMonth, cboPeriod;
        private DateTimePicker dtpStart, dtpEnd;
        private GroupBox grpBasic, grpPremium, grpOT, grpGovDed, grpLoans, grpAdj, grpSummary, grpRemarks;
        private NumericUpDown nudOtherEarning;
        private CheckBox chkOtherEarningTaxable;
        private Label lblOtherEarnLbl;
        private Label lblDP, lblAW, lblAWRes, lblAWRateHint;
        private Label lblLP, lblHH, lblND;
        private Label lblReg, lblRst, lblHOT;
        private Label lblSSSTxt, lblRefLbl, lblPHTxt, lblRefNote, lblPIBTxt, lblWHTax;
        private Label lblSLTxt, lblSAdjTxt, lblCATxt, lblMLTxt;
        private Label lblEATxt, lblDATxt;
        private Label lblGrossLbl, lblTotalLbl, lblNPLbl;
        private Panel pnlSep;
        private NumericUpDown nudDaysPresent, nudAllowanceDays, nudHolidayHours, nudNDHours;
        private NumericUpDown nudRegOTHours, nudRstOTHours, nudHolOTHours;
        private TextBox txtSSS, txtPhilHealth, txtPagIBIG, txtSSSRefund, txtWithholdingTax;
        private TextBox txtSSSLoan, txtCashAdvance, txtSSSAdjustment, txtMealLodging;
        private TextBox txtEarnAdjust, txtDeductAdjust, txtRemarks;
        private Label lblBasicPay, lblLongevityPay, lblHolidayPay, lblNDPay;
        private Label lblRegOTPay, lblRstOTPay, lblHolOTPay;
        private Label lblGrossPay, lblTotalDed, lblNetPay, lblRemarks;
        private Button btnCompute, btnSave, btnExport, btnClose, btnResetContributions;
    }
}