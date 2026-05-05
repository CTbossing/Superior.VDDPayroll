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
            lblEmpName = new Label();
            lblEmpNo = new Label();
            lblDept = new Label();
            lblPosition = new Label();
            lblSalary = new Label();
            lblRateDay = new Label();
            lblTaxStatus = new Label();
            lblStatus = new Label();
            cboYear = new ComboBox();
            cboMonth = new ComboBox();
            nudDaysPresent = new NumericUpDown();
            nudOTHours = new NumericUpDown();
            nudVL = new NumericUpDown();
            nudSL = new NumericUpDown();
            nudEL = new NumericUpDown();
            txtSSS = new TextBox();
            txtPhilHealth = new TextBox();
            txtPagIBIG = new TextBox();
            txtWithholdingTax = new TextBox();
            txtOtherDeductions = new TextBox();
            txtRemarks = new TextBox();
            lblBasicPay = new Label();
            lblOTPay = new Label();
            lblLeavePay = new Label();
            lblGrossPay = new Label();
            lblTotalDeductions = new Label();
            lblNetPay = new Label();
            btnCompute = new Button();
            btnSave = new Button();
            btnExport = new Button();
            btnClose = new Button();
            btnResetContributions = new Button();
            pnlEmp = new Panel();
            lblSalaryLabel = new Label();
            lblRateDayLabel = new Label();
            lblTaxLabel = new Label();
            pnlPeriod = new Panel();
            lblPeriodLabel = new Label();
            grpAtt = new GroupBox();
            lblDaysPresent = new Label();
            lblOTHours = new Label();
            lblVLUsed = new Label();
            lblSLUsed = new Label();
            lblELUsed = new Label();
            grpCont = new GroupBox();
            lblNote = new Label();
            lblSSS = new Label();
            lblPH = new Label();
            lblPag = new Label();
            lblWT = new Label();
            lblOD = new Label();
            lblRemarks = new Label();
            grpEarn = new GroupBox();
            lblBasicPayLbl = new Label();
            lblOTPayLbl = new Label();
            lblLeavePayLbl = new Label();
            sepEarn = new Panel();
            lblGrossPayLbl = new Label();
            grpDed = new GroupBox();
            lblTDLbl = new Label();
            grpNet = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)nudDaysPresent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOTHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEL).BeginInit();
            pnlEmp.SuspendLayout();
            pnlPeriod.SuspendLayout();
            grpAtt.SuspendLayout();
            grpCont.SuspendLayout();
            grpEarn.SuspendLayout();
            grpDed.SuspendLayout();
            grpNet.SuspendLayout();
            SuspendLayout();
            // 
            // lblEmpName
            // 
            lblEmpName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblEmpName.ForeColor = Color.White;
            lblEmpName.Location = new Point(12, 8);
            lblEmpName.Name = "lblEmpName";
            lblEmpName.Size = new Size(480, 23);
            lblEmpName.TabIndex = 0;
            // 
            // lblEmpNo
            // 
            lblEmpNo.Font = new Font("Segoe UI", 9F);
            lblEmpNo.ForeColor = Color.White;
            lblEmpNo.Location = new Point(12, 36);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(200, 23);
            lblEmpNo.TabIndex = 1;
            // 
            // lblDept
            // 
            lblDept.Font = new Font("Segoe UI", 9F);
            lblDept.ForeColor = Color.White;
            lblDept.Location = new Point(12, 56);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(360, 23);
            lblDept.TabIndex = 2;
            // 
            // lblPosition
            // 
            lblPosition.Font = new Font("Segoe UI", 9F);
            lblPosition.ForeColor = Color.White;
            lblPosition.Location = new Point(220, 36);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(260, 23);
            lblPosition.TabIndex = 3;
            // 
            // lblSalary
            // 
            lblSalary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalary.ForeColor = Color.White;
            lblSalary.Location = new Point(765, 14);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(160, 23);
            lblSalary.TabIndex = 5;
            lblSalary.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRateDay
            // 
            lblRateDay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRateDay.ForeColor = Color.White;
            lblRateDay.Location = new Point(765, 38);
            lblRateDay.Name = "lblRateDay";
            lblRateDay.Size = new Size(160, 23);
            lblRateDay.TabIndex = 7;
            lblRateDay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTaxStatus
            // 
            lblTaxStatus.Font = new Font("Segoe UI", 9F);
            lblTaxStatus.ForeColor = Color.White;
            lblTaxStatus.Location = new Point(765, 62);
            lblTaxStatus.Name = "lblTaxStatus";
            lblTaxStatus.Size = new Size(160, 23);
            lblTaxStatus.TabIndex = 9;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Location = new Point(365, 13);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(300, 23);
            lblStatus.TabIndex = 3;
            // 
            // cboYear
            // 
            cboYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYear.Font = new Font("Segoe UI", 9F);
            cboYear.Location = new Point(140, 10);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(80, 23);
            cboYear.TabIndex = 1;
            cboYear.SelectedIndexChanged += cboYear_SelectedIndexChanged;
            // 
            // cboMonth
            // 
            cboMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonth.Font = new Font("Segoe UI", 9F);
            cboMonth.Location = new Point(230, 10);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(120, 23);
            cboMonth.TabIndex = 2;
            cboMonth.SelectedIndexChanged += cboMonth_SelectedIndexChanged;
            // 
            // nudDaysPresent
            // 
            nudDaysPresent.DecimalPlaces = 2;
            nudDaysPresent.Font = new Font("Segoe UI", 9F);
            nudDaysPresent.Location = new Point(180, 26);
            nudDaysPresent.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            nudDaysPresent.Name = "nudDaysPresent";
            nudDaysPresent.Size = new Size(130, 23);
            nudDaysPresent.TabIndex = 1;
            // 
            // nudOTHours
            // 
            nudOTHours.DecimalPlaces = 2;
            nudOTHours.Font = new Font("Segoe UI", 9F);
            nudOTHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudOTHours.Location = new Point(180, 60);
            nudOTHours.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudOTHours.Name = "nudOTHours";
            nudOTHours.Size = new Size(130, 23);
            nudOTHours.TabIndex = 3;
            // 
            // nudVL
            // 
            nudVL.DecimalPlaces = 2;
            nudVL.Font = new Font("Segoe UI", 9F);
            nudVL.Location = new Point(180, 94);
            nudVL.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudVL.Name = "nudVL";
            nudVL.Size = new Size(130, 23);
            nudVL.TabIndex = 5;
            // 
            // nudSL
            // 
            nudSL.DecimalPlaces = 2;
            nudSL.Font = new Font("Segoe UI", 9F);
            nudSL.Location = new Point(180, 128);
            nudSL.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudSL.Name = "nudSL";
            nudSL.Size = new Size(130, 23);
            nudSL.TabIndex = 7;
            // 
            // nudEL
            // 
            nudEL.DecimalPlaces = 2;
            nudEL.Font = new Font("Segoe UI", 9F);
            nudEL.Location = new Point(180, 162);
            nudEL.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudEL.Name = "nudEL";
            nudEL.Size = new Size(130, 23);
            nudEL.TabIndex = 9;
            // 
            // txtSSS
            // 
            txtSSS.Font = new Font("Segoe UI", 9F);
            txtSSS.Location = new Point(180, 26);
            txtSSS.Name = "txtSSS";
            txtSSS.Size = new Size(130, 23);
            txtSSS.TabIndex = 2;
            txtSSS.TextAlign = HorizontalAlignment.Right;
            // 
            // txtPhilHealth
            // 
            txtPhilHealth.Font = new Font("Segoe UI", 9F);
            txtPhilHealth.Location = new Point(180, 60);
            txtPhilHealth.Name = "txtPhilHealth";
            txtPhilHealth.Size = new Size(130, 23);
            txtPhilHealth.TabIndex = 4;
            txtPhilHealth.TextAlign = HorizontalAlignment.Right;
            // 
            // txtPagIBIG
            // 
            txtPagIBIG.Font = new Font("Segoe UI", 9F);
            txtPagIBIG.Location = new Point(180, 94);
            txtPagIBIG.Name = "txtPagIBIG";
            txtPagIBIG.Size = new Size(130, 23);
            txtPagIBIG.TabIndex = 6;
            txtPagIBIG.TextAlign = HorizontalAlignment.Right;
            // 
            // txtWithholdingTax
            // 
            txtWithholdingTax.BackColor = Color.FromArgb(240, 240, 240);
            txtWithholdingTax.Font = new Font("Segoe UI", 9F);
            txtWithholdingTax.Location = new Point(180, 128);
            txtWithholdingTax.Name = "txtWithholdingTax";
            txtWithholdingTax.ReadOnly = true;
            txtWithholdingTax.Size = new Size(130, 23);
            txtWithholdingTax.TabIndex = 8;
            txtWithholdingTax.TextAlign = HorizontalAlignment.Right;
            // 
            // txtOtherDeductions
            // 
            txtOtherDeductions.Font = new Font("Segoe UI", 9F);
            txtOtherDeductions.Location = new Point(180, 162);
            txtOtherDeductions.Name = "txtOtherDeductions";
            txtOtherDeductions.Size = new Size(130, 23);
            txtOtherDeductions.TabIndex = 10;
            txtOtherDeductions.TextAlign = HorizontalAlignment.Right;
            // 
            // txtRemarks
            // 
            txtRemarks.Font = new Font("Segoe UI", 9F);
            txtRemarks.Location = new Point(12, 638);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(933, 23);
            txtRemarks.TabIndex = 5;
            // 
            // lblBasicPay
            // 
            lblBasicPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBasicPay.Location = new Point(260, 30);
            lblBasicPay.Name = "lblBasicPay";
            lblBasicPay.Size = new Size(200, 23);
            lblBasicPay.TabIndex = 1;
            lblBasicPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOTPay
            // 
            lblOTPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOTPay.Location = new Point(260, 64);
            lblOTPay.Name = "lblOTPay";
            lblOTPay.Size = new Size(200, 23);
            lblOTPay.TabIndex = 3;
            lblOTPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLeavePay
            // 
            lblLeavePay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLeavePay.Location = new Point(260, 98);
            lblLeavePay.Name = "lblLeavePay";
            lblLeavePay.Size = new Size(200, 23);
            lblLeavePay.TabIndex = 5;
            lblLeavePay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGrossPay
            // 
            lblGrossPay.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGrossPay.ForeColor = Color.FromArgb(0, 122, 204);
            lblGrossPay.Location = new Point(240, 138);
            lblGrossPay.Name = "lblGrossPay";
            lblGrossPay.Size = new Size(220, 23);
            lblGrossPay.TabIndex = 8;
            lblGrossPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalDeductions
            // 
            lblTotalDeductions.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalDeductions.ForeColor = Color.Crimson;
            lblTotalDeductions.Location = new Point(250, 26);
            lblTotalDeductions.Name = "lblTotalDeductions";
            lblTotalDeductions.Size = new Size(210, 23);
            lblTotalDeductions.TabIndex = 1;
            lblTotalDeductions.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNetPay
            // 
            lblNetPay.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNetPay.ForeColor = Color.FromArgb(0, 150, 80);
            lblNetPay.Location = new Point(10, 20);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(452, 65);
            lblNetPay.TabIndex = 0;
            lblNetPay.Text = "₱0.00";
            lblNetPay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCompute
            // 
            btnCompute.BackColor = Color.FromArgb(0, 122, 204);
            btnCompute.FlatAppearance.BorderSize = 0;
            btnCompute.FlatStyle = FlatStyle.Flat;
            btnCompute.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCompute.ForeColor = Color.White;
            btnCompute.Location = new Point(465, 565);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(108, 40);
            btnCompute.TabIndex = 9;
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
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(581, 565);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(108, 40);
            btnSave.TabIndex = 10;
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
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(697, 565);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 40);
            btnExport.TabIndex = 11;
            btnExport.Text = "Export .docx";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(220, 53, 69);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(825, 565);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(108, 40);
            btnClose.TabIndex = 12;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnResetContributions
            // 
            btnResetContributions.BackColor = Color.FromArgb(225, 225, 225);
            btnResetContributions.Font = new Font("Segoe UI", 8.5F);
            btnResetContributions.Location = new Point(12, 205);
            btnResetContributions.Name = "btnResetContributions";
            btnResetContributions.Size = new Size(155, 26);
            btnResetContributions.TabIndex = 11;
            btnResetContributions.Text = "↺ Reset to Default";
            btnResetContributions.UseVisualStyleBackColor = false;
            btnResetContributions.Click += btnResetContributions_Click;
            // 
            // pnlEmp
            // 
            pnlEmp.BackColor = Color.FromArgb(0, 122, 204);
            pnlEmp.Controls.Add(lblEmpName);
            pnlEmp.Controls.Add(lblEmpNo);
            pnlEmp.Controls.Add(lblDept);
            pnlEmp.Controls.Add(lblPosition);
            pnlEmp.Controls.Add(lblSalaryLabel);
            pnlEmp.Controls.Add(lblSalary);
            pnlEmp.Controls.Add(lblRateDayLabel);
            pnlEmp.Controls.Add(lblRateDay);
            pnlEmp.Controls.Add(lblTaxLabel);
            pnlEmp.Controls.Add(lblTaxStatus);
            pnlEmp.Location = new Point(0, 0);
            pnlEmp.Name = "pnlEmp";
            pnlEmp.Size = new Size(960, 85);
            pnlEmp.TabIndex = 0;
            // 
            // lblSalaryLabel
            // 
            lblSalaryLabel.Font = new Font("Segoe UI", 9F);
            lblSalaryLabel.ForeColor = Color.White;
            lblSalaryLabel.Location = new Point(620, 14);
            lblSalaryLabel.Name = "lblSalaryLabel";
            lblSalaryLabel.Size = new Size(140, 23);
            lblSalaryLabel.TabIndex = 4;
            lblSalaryLabel.Text = "Monthly Salary :";
            // 
            // lblRateDayLabel
            // 
            lblRateDayLabel.Font = new Font("Segoe UI", 9F);
            lblRateDayLabel.ForeColor = Color.White;
            lblRateDayLabel.Location = new Point(620, 38);
            lblRateDayLabel.Name = "lblRateDayLabel";
            lblRateDayLabel.Size = new Size(140, 23);
            lblRateDayLabel.TabIndex = 6;
            lblRateDayLabel.Text = "Rate / Day :";
            // 
            // lblTaxLabel
            // 
            lblTaxLabel.Font = new Font("Segoe UI", 9F);
            lblTaxLabel.ForeColor = Color.White;
            lblTaxLabel.Location = new Point(620, 62);
            lblTaxLabel.Name = "lblTaxLabel";
            lblTaxLabel.Size = new Size(140, 23);
            lblTaxLabel.TabIndex = 8;
            lblTaxLabel.Text = "Tax Status :";
            // 
            // pnlPeriod
            // 
            pnlPeriod.BackColor = Color.FromArgb(245, 245, 245);
            pnlPeriod.Controls.Add(lblPeriodLabel);
            pnlPeriod.Controls.Add(cboYear);
            pnlPeriod.Controls.Add(cboMonth);
            pnlPeriod.Controls.Add(lblStatus);
            pnlPeriod.Location = new Point(0, 85);
            pnlPeriod.Name = "pnlPeriod";
            pnlPeriod.Size = new Size(960, 44);
            pnlPeriod.TabIndex = 1;
            // 
            // lblPeriodLabel
            // 
            lblPeriodLabel.AutoSize = true;
            lblPeriodLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeriodLabel.Location = new Point(12, 13);
            lblPeriodLabel.Name = "lblPeriodLabel";
            lblPeriodLabel.Size = new Size(89, 15);
            lblPeriodLabel.TabIndex = 0;
            lblPeriodLabel.Text = "Payroll Period :";
            // 
            // grpAtt
            // 
            grpAtt.Controls.Add(lblDaysPresent);
            grpAtt.Controls.Add(nudDaysPresent);
            grpAtt.Controls.Add(lblOTHours);
            grpAtt.Controls.Add(nudOTHours);
            grpAtt.Controls.Add(lblVLUsed);
            grpAtt.Controls.Add(nudVL);
            grpAtt.Controls.Add(lblSLUsed);
            grpAtt.Controls.Add(nudSL);
            grpAtt.Controls.Add(lblELUsed);
            grpAtt.Controls.Add(nudEL);
            grpAtt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpAtt.Location = new Point(10, 140);
            grpAtt.Name = "grpAtt";
            grpAtt.Size = new Size(440, 215);
            grpAtt.TabIndex = 2;
            grpAtt.TabStop = false;
            grpAtt.Text = "Attendance & Leave";
            // 
            // lblDaysPresent
            // 
            lblDaysPresent.Font = new Font("Segoe UI", 9F);
            lblDaysPresent.Location = new Point(12, 28);
            lblDaysPresent.Name = "lblDaysPresent";
            lblDaysPresent.Size = new Size(140, 23);
            lblDaysPresent.TabIndex = 0;
            lblDaysPresent.Text = "Days Present :";
            // 
            // lblOTHours
            // 
            lblOTHours.Font = new Font("Segoe UI", 9F);
            lblOTHours.Location = new Point(12, 62);
            lblOTHours.Name = "lblOTHours";
            lblOTHours.Size = new Size(140, 23);
            lblOTHours.TabIndex = 2;
            lblOTHours.Text = "OT Hours :";
            // 
            // lblVLUsed
            // 
            lblVLUsed.Font = new Font("Segoe UI", 9F);
            lblVLUsed.Location = new Point(12, 96);
            lblVLUsed.Name = "lblVLUsed";
            lblVLUsed.Size = new Size(140, 23);
            lblVLUsed.TabIndex = 4;
            lblVLUsed.Text = "VL Used (days) :";
            // 
            // lblSLUsed
            // 
            lblSLUsed.Font = new Font("Segoe UI", 9F);
            lblSLUsed.Location = new Point(12, 130);
            lblSLUsed.Name = "lblSLUsed";
            lblSLUsed.Size = new Size(140, 23);
            lblSLUsed.TabIndex = 6;
            lblSLUsed.Text = "SL Used (days) :";
            // 
            // lblELUsed
            // 
            lblELUsed.Font = new Font("Segoe UI", 9F);
            lblELUsed.Location = new Point(12, 164);
            lblELUsed.Name = "lblELUsed";
            lblELUsed.Size = new Size(140, 23);
            lblELUsed.TabIndex = 8;
            lblELUsed.Text = "EL Used (days) :";
            // 
            // grpCont
            // 
            grpCont.Controls.Add(lblNote);
            grpCont.Controls.Add(lblSSS);
            grpCont.Controls.Add(txtSSS);
            grpCont.Controls.Add(lblPH);
            grpCont.Controls.Add(txtPhilHealth);
            grpCont.Controls.Add(lblPag);
            grpCont.Controls.Add(txtPagIBIG);
            grpCont.Controls.Add(lblWT);
            grpCont.Controls.Add(txtWithholdingTax);
            grpCont.Controls.Add(lblOD);
            grpCont.Controls.Add(txtOtherDeductions);
            grpCont.Controls.Add(btnResetContributions);
            grpCont.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpCont.Location = new Point(10, 365);
            grpCont.Name = "grpCont";
            grpCont.Size = new Size(440, 245);
            grpCont.TabIndex = 3;
            grpCont.TabStop = false;
            grpCont.Text = "Contributions & Deductions";
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.Font = new Font("Segoe UI", 7.5F);
            lblNote.ForeColor = Color.Gray;
            lblNote.Location = new Point(210, 2);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(105, 12);
            lblNote.TabIndex = 0;
            lblNote.Text = "(auto-filled — editable)";
            // 
            // lblSSS
            // 
            lblSSS.Font = new Font("Segoe UI", 9F);
            lblSSS.Location = new Point(12, 28);
            lblSSS.Name = "lblSSS";
            lblSSS.Size = new Size(140, 23);
            lblSSS.TabIndex = 1;
            lblSSS.Text = "SSS :";
            // 
            // lblPH
            // 
            lblPH.Font = new Font("Segoe UI", 9F);
            lblPH.Location = new Point(12, 62);
            lblPH.Name = "lblPH";
            lblPH.Size = new Size(140, 23);
            lblPH.TabIndex = 3;
            lblPH.Text = "PhilHealth :";
            // 
            // lblPag
            // 
            lblPag.Font = new Font("Segoe UI", 9F);
            lblPag.Location = new Point(12, 96);
            lblPag.Name = "lblPag";
            lblPag.Size = new Size(140, 23);
            lblPag.TabIndex = 5;
            lblPag.Text = "Pag-IBIG :";
            // 
            // lblWT
            // 
            lblWT.Font = new Font("Segoe UI", 9F);
            lblWT.Location = new Point(12, 130);
            lblWT.Name = "lblWT";
            lblWT.Size = new Size(160, 23);
            lblWT.TabIndex = 7;
            lblWT.Text = "Withholding Tax :";
            // 
            // lblOD
            // 
            lblOD.Font = new Font("Segoe UI", 9F);
            lblOD.Location = new Point(12, 164);
            lblOD.Name = "lblOD";
            lblOD.Size = new Size(160, 23);
            lblOD.TabIndex = 9;
            lblOD.Text = "Other Deductions :";
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Font = new Font("Segoe UI", 9F);
            lblRemarks.Location = new Point(12, 613);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(58, 15);
            lblRemarks.TabIndex = 4;
            lblRemarks.Text = "Remarks :";
            // 
            // grpEarn
            // 
            grpEarn.Controls.Add(lblBasicPayLbl);
            grpEarn.Controls.Add(lblBasicPay);
            grpEarn.Controls.Add(lblOTPayLbl);
            grpEarn.Controls.Add(lblOTPay);
            grpEarn.Controls.Add(lblLeavePayLbl);
            grpEarn.Controls.Add(lblLeavePay);
            grpEarn.Controls.Add(sepEarn);
            grpEarn.Controls.Add(lblGrossPayLbl);
            grpEarn.Controls.Add(lblGrossPay);
            grpEarn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEarn.Location = new Point(465, 140);
            grpEarn.Name = "grpEarn";
            grpEarn.Size = new Size(480, 210);
            grpEarn.TabIndex = 6;
            grpEarn.TabStop = false;
            grpEarn.Text = "Earnings";
            // 
            // lblBasicPayLbl
            // 
            lblBasicPayLbl.Font = new Font("Segoe UI", 9F);
            lblBasicPayLbl.Location = new Point(12, 30);
            lblBasicPayLbl.Name = "lblBasicPayLbl";
            lblBasicPayLbl.Size = new Size(140, 23);
            lblBasicPayLbl.TabIndex = 0;
            lblBasicPayLbl.Text = "Basic Pay :";
            // 
            // lblOTPayLbl
            // 
            lblOTPayLbl.Font = new Font("Segoe UI", 9F);
            lblOTPayLbl.Location = new Point(12, 64);
            lblOTPayLbl.Name = "lblOTPayLbl";
            lblOTPayLbl.Size = new Size(140, 23);
            lblOTPayLbl.TabIndex = 2;
            lblOTPayLbl.Text = "OT Pay :";
            // 
            // lblLeavePayLbl
            // 
            lblLeavePayLbl.Font = new Font("Segoe UI", 9F);
            lblLeavePayLbl.Location = new Point(12, 98);
            lblLeavePayLbl.Name = "lblLeavePayLbl";
            lblLeavePayLbl.Size = new Size(140, 23);
            lblLeavePayLbl.TabIndex = 4;
            lblLeavePayLbl.Text = "Leave Pay :";
            // 
            // sepEarn
            // 
            sepEarn.BackColor = Color.Silver;
            sepEarn.Location = new Point(10, 132);
            sepEarn.Name = "sepEarn";
            sepEarn.Size = new Size(452, 1);
            sepEarn.TabIndex = 6;
            // 
            // lblGrossPayLbl
            // 
            lblGrossPayLbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrossPayLbl.Location = new Point(12, 140);
            lblGrossPayLbl.Name = "lblGrossPayLbl";
            lblGrossPayLbl.Size = new Size(160, 23);
            lblGrossPayLbl.TabIndex = 7;
            lblGrossPayLbl.Text = "GROSS PAY :";
            // 
            // grpDed
            // 
            grpDed.Controls.Add(lblTDLbl);
            grpDed.Controls.Add(lblTotalDeductions);
            grpDed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDed.Location = new Point(465, 360);
            grpDed.Name = "grpDed";
            grpDed.Size = new Size(480, 70);
            grpDed.TabIndex = 7;
            grpDed.TabStop = false;
            grpDed.Text = "Total Deductions";
            // 
            // lblTDLbl
            // 
            lblTDLbl.Font = new Font("Segoe UI", 9F);
            lblTDLbl.Location = new Point(12, 28);
            lblTDLbl.Name = "lblTDLbl";
            lblTDLbl.Size = new Size(160, 23);
            lblTDLbl.TabIndex = 0;
            lblTDLbl.Text = "Total Deductions :";
            // 
            // grpNet
            // 
            grpNet.Controls.Add(lblNetPay);
            grpNet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpNet.Location = new Point(465, 440);
            grpNet.Name = "grpNet";
            grpNet.Size = new Size(480, 110);
            grpNet.TabIndex = 8;
            grpNet.TabStop = false;
            grpNet.Text = "Net Pay";
            // 
            // FrmPayrollComputation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 711);
            Controls.Add(pnlEmp);
            Controls.Add(pnlPeriod);
            Controls.Add(grpAtt);
            Controls.Add(grpCont);
            Controls.Add(lblRemarks);
            Controls.Add(txtRemarks);
            Controls.Add(grpEarn);
            Controls.Add(grpDed);
            Controls.Add(grpNet);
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
            ((System.ComponentModel.ISupportInitialize)nudDaysPresent).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOTHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVL).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEL).EndInit();
            pnlEmp.ResumeLayout(false);
            pnlPeriod.ResumeLayout(false);
            pnlPeriod.PerformLayout();
            grpAtt.ResumeLayout(false);
            grpCont.ResumeLayout(false);
            grpCont.PerformLayout();
            grpEarn.ResumeLayout(false);
            grpDed.ResumeLayout(false);
            grpNet.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        // ── Control declarations ──────────────────────────────────────────
        private System.Windows.Forms.Label lblEmpName, lblEmpNo, lblDept, lblPosition;
        private System.Windows.Forms.Label lblSalary, lblRateDay, lblTaxStatus, lblStatus;
        private System.Windows.Forms.ComboBox cboYear, cboMonth;
        private System.Windows.Forms.NumericUpDown nudDaysPresent, nudOTHours, nudVL, nudSL, nudEL;
        private System.Windows.Forms.TextBox txtSSS, txtPhilHealth, txtPagIBIG;
        private System.Windows.Forms.TextBox txtWithholdingTax, txtOtherDeductions, txtRemarks;
        private System.Windows.Forms.Label lblBasicPay, lblOTPay, lblLeavePay, lblGrossPay;
        private System.Windows.Forms.Label lblTotalDeductions, lblNetPay;
        private System.Windows.Forms.Button btnCompute, btnSave, btnExport, btnClose, btnResetContributions;
        private Panel pnlEmp;
        private Label lblSalaryLabel;
        private Label lblRateDayLabel;
        private Label lblTaxLabel;
        private Panel pnlPeriod;
        private Label lblPeriodLabel;
        private GroupBox grpAtt;
        private Label lblDaysPresent;
        private Label lblOTHours;
        private Label lblVLUsed;
        private Label lblSLUsed;
        private Label lblELUsed;
        private GroupBox grpCont;
        private Label lblNote;
        private Label lblSSS;
        private Label lblPH;
        private Label lblPag;
        private Label lblWT;
        private Label lblOD;
        private Label lblRemarks;
        private GroupBox grpEarn;
        private Label lblBasicPayLbl;
        private Label lblOTPayLbl;
        private Label lblLeavePayLbl;
        private Panel sepEarn;
        private Label lblGrossPayLbl;
        private GroupBox grpDed;
        private Label lblTDLbl;
        private GroupBox grpNet;
    }
}