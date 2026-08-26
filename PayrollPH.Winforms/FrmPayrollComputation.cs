using Microsoft.EntityFrameworkCore;
using PayrollPH.Common.Enums;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Payroll;
using PayrollPH.WinForms;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmPayrollComputation : Form
    {
        private readonly PayrollDbContext _db;
        private System.Collections.Generic.List<PayrollPH.Data.Entities.WithholdingTaxBracket> _taxBrackets;
        private readonly int _employeeId;
        private Employee _employee;
        private PayrollResult _computed;

        public FrmPayrollComputation() { InitializeComponent(); this.Icon = AppIcon.Default; }
        public FrmPayrollComputation(PayrollDbContext db, int employeeId) : this()
        {
            _db = db;
            _employeeId = employeeId;
            this.Load += FrmPayrollComputation_Load;
        }

        private void FrmPayrollComputation_Load(object sender, EventArgs e)
        {
            // AsNoTracking forces a fresh DB read — bypasses EF Core identity map cache
            // Important: HireDate, PayrollType changes in FrmEditEmployee must reflect immediately
            _employee = _db.Employees
                .AsNoTracking()
                .FirstOrDefault(e => e.EmployeeId == _employeeId);
            if (_employee == null)
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); return;
            }

            lblEmpName.Text = _employee.FullName;
            lblEmpNo.Text = _employee.EmployeeNumber;
            lblDept.Text = _employee.Department;
            lblPosition.Text = _employee.Position;
            lblSalary.Text = $"₱{_employee.MonthlyBasicSalary:N2}";
            lblRateDay.Text = $"₱{_employee.RatePerDay:N2}";
            lblTaxStatus.Text = _employee.TaxStatus;
            lblPayrollType.Text = _employee.PayrollType == PayrollType.SemiMonthly
                ? "Semi-Monthly" : "Monthly";

            // Suppress events during setup
            cboYear.SelectedIndexChanged -= OnPeriodChanged;
            cboMonth.SelectedIndexChanged -= OnPeriodChanged;
            cboPeriod.SelectedIndexChanged -= OnPeriodChanged;

            cboYear.Items.Clear();
            for (int yr = DateTime.Now.Year - 2; yr <= DateTime.Now.Year + 1; yr++)
                cboYear.Items.Add(yr);

            string[] months = { "January","February","March","April","May","June",
                "July","August","September","October","November","December" };
            cboMonth.Items.Clear();
            foreach (var m in months) cboMonth.Items.Add(m);

            cboPeriod.Items.Clear();
            if (_employee.PayrollType == PayrollType.SemiMonthly)
            {
                cboPeriod.Items.Add("Period 1");
                cboPeriod.Items.Add("Period 2");
                cboPeriod.Visible = true;
                lblPeriodLbl.Visible = true;
            }
            else
            {
                cboPeriod.Items.Add("Full Month");
                cboPeriod.Visible = false;
                lblPeriodLbl.Visible = false;
            }

            cboYear.SelectedItem = DateTime.Now.Year;
            cboMonth.SelectedIndex = DateTime.Now.Month - 1;
            cboPeriod.SelectedIndex = 0;

            cboYear.SelectedIndexChanged += OnPeriodChanged;
            cboMonth.SelectedIndexChanged += OnPeriodChanged;
            cboPeriod.SelectedIndexChanged += OnPeriodChanged;

            LoadTaxBrackets();
            PreFillContributions();
            UpdatePeriodDates();
            UpdateLongevityDisplay();
            LoadExistingPayroll();
        }

        // ── Period helpers ─────────────────────────────────────────────────

        private int SelectedYear => cboYear.SelectedItem != null ? (int)cboYear.SelectedItem : DateTime.Now.Year;
        private int SelectedMonth => cboMonth.SelectedIndex + 1;
        private int SelectedPeriod => cboPeriod.SelectedIndex + 1;

        private void OnPeriodChanged(object sender, EventArgs e)
        {
            UpdatePeriodDates();
            UpdateLongevityDisplay();
            LoadExistingPayroll();
        }

        private void UpdatePeriodDates()
        {
            if (cboYear.SelectedItem == null || cboMonth.SelectedIndex < 0) return;
            int y = SelectedYear, m = SelectedMonth;
            int daysInMonth = DateTime.DaysInMonth(y, m);

            var cutoffSvc = new PayrollPH.Services.Contributions.CutoffService(_db);

            if (_employee.PayrollType == PayrollType.SemiMonthly)
            {
                // Use the global cutoff configuration (may wrap across months)
                var (start, end) = cutoffSvc.ResolvePeriod(y, m, SelectedPeriod);
                dtpStart.Value = start;
                dtpEnd.Value = end;
            }
            else
            {
                // Monthly: whole calendar month
                dtpStart.Value = new DateTime(y, m, 1);
                dtpEnd.Value = new DateTime(y, m, daysInMonth);
            }

            lblPeriodInfo.Text = $"Covered:  {dtpStart.Value:MMM d, yyyy}  -  {dtpEnd.Value:MMM d, yyyy}";
        }

        private void LoadTaxBrackets()
        {
            int year = DateTime.Now.Year;
            _taxBrackets = _db.WithholdingTaxBrackets
                .Where(b => b.EffectiveYear == year)
                .OrderBy(b => b.OrderIndex)
                .ToList();
            // Fall back to previous year if current year not seeded
            if (_taxBrackets.Count == 0)
                _taxBrackets = _db.WithholdingTaxBrackets
                    .OrderByDescending(b => b.EffectiveYear)
                    .ThenBy(b => b.OrderIndex)
                    .ToList();
        }

        private decimal _sssRate = 0.05m, _phRate = 0.025m, _piRate = 0.02m, _piMax = 100m;

        private void LoadContributionRates()
        {
            var svc = new PayrollPH.Services.Contributions.ContributionService(_db);
            var sss = svc.GetSetting("SSS");
            if (sss != null) _sssRate = sss.Rate;
            var ph = svc.GetSetting("PhilHealth");
            if (ph != null) _phRate = ph.Rate;
            var pi = svc.GetSetting("PagIBIG");
            if (pi != null) { _piRate = pi.Rate; if (pi.MaxAmount > 0) _piMax = pi.MaxAmount; }
        }

        /// <summary>Recompute SSS / PhilHealth / Pag-IBIG from salary using current DB rates,
        /// honoring the benefit flags and the semi-monthly divisor. Writes into the fields.</summary>
        private void RecomputeMandatoryContributions()
        {
            if (_employee == null) return;

            // SSS is based on Basic Pay for THIS period (Days Present × Daily Rate), not monthly salary.
            decimal basicPay = Math.Round(_employee.RatePerDay * nudDaysPresent.Value, 2);
            txtSSS.Text = _employee.HasSSS
                ? Math.Round(PayrollService.ComputeSSS(basicPay, _sssRate), 2).ToString("N2") : "0.00";
            txtSSS.Enabled = _employee.HasSSS;

            // PhilHealth & Pag-IBIG: deducted ONCE per month.
            //  - Monthly payroll: always the full amount.
            //  - Semi-Monthly: deducted only in Period 2 (full amount); Period 1 = 0.00.
            bool deductMonthlyContribs =
                _employee.PayrollType != PayrollType.SemiMonthly || SelectedPeriod == 2;

            // PhilHealth: fixed Default Value overrides computation when > 0
            if (!_employee.HasPhilHealth || !deductMonthlyContribs)
                txtPhilHealth.Text = "0.00";
            else if (_employee.PhilHealthDefault > 0m)
                txtPhilHealth.Text = Math.Round(_employee.PhilHealthDefault, 2).ToString("N2");
            else
                txtPhilHealth.Text = Math.Round(PayrollService.ComputePhilHealth(_employee.MonthlyBasicSalary, _phRate), 2).ToString("N2");
            txtPhilHealth.Enabled = _employee.HasPhilHealth && deductMonthlyContribs;

            // Pag-IBIG: fixed Default Value overrides computation when > 0
            if (!_employee.HasPagIBIG || !deductMonthlyContribs)
                txtPagIBIG.Text = "0.00";
            else if (_employee.PagIBIGDefault > 0m)
                txtPagIBIG.Text = Math.Round(_employee.PagIBIGDefault, 2).ToString("N2");
            else
                txtPagIBIG.Text = Math.Round(PayrollService.ComputePagIBIG(_employee.MonthlyBasicSalary, _piRate, _piMax), 2).ToString("N2");
            txtPagIBIG.Enabled = _employee.HasPagIBIG && deductMonthlyContribs;
        }

        private void nudDaysPresent_ValueChanged(object sender, EventArgs e)
        {
            if (_employee == null) return;
            // Live-update SSS as Days Present changes (SSS = Basic Pay × rate)
            if (_employee.HasSSS)
            {
                decimal basicPay = Math.Round(_employee.RatePerDay * nudDaysPresent.Value, 2);
                txtSSS.Text = Math.Round(PayrollService.ComputeSSS(basicPay, _sssRate), 2).ToString("N2");
            }
        }

        private void PreFillContributions()
        {
            if (_employee == null) return;
            LoadContributionRates();
            RecomputeMandatoryContributions();
            decimal divisor = _employee.PayrollType == PayrollType.SemiMonthly ? 2m : 1m;
            decimal estTaxable = Math.Max(0m, (_employee.MonthlyBasicSalary / divisor)
                - D(txtSSS.Text) - D(txtPhilHealth.Text) - D(txtPagIBIG.Text));
            if (chkWithholdingTax.Checked)
                txtWithholdingTax.Text = PayrollService.ComputeWithholdingTax(estTaxable, _employee.PayrollType, _taxBrackets).ToString("N2");
        }

        private void UpdateLongevityDisplay()
        {
            if (_employee == null) return;

            if (_employee.LongevityPay <= 0)
            {
                lblLongevityPay.Text = "₱0.00  (N/A)";
                return;
            }

            bool isLastPeriod =
                _employee.PayrollType == PayrollType.Monthly ||
                (_employee.PayrollType == PayrollType.SemiMonthly && SelectedPeriod == 2);

            if (!isLastPeriod)
            {
                lblLongevityPay.Text = "₱0.00  (Period 1)";
                return;
            }
            if (_employee.Status != PayrollPH.Common.Enums.EmployeeStatus.Active)
            {
                lblLongevityPay.Text = "₱0.00  (Inactive)";
                return;
            }
            if (_employee.HireDate == default)
            {
                lblLongevityPay.Text = "₱0.00  (No HireDate)";
                return;
            }

            DateTime periodEnd = dtpEnd.Value.Date;
            double years = (periodEnd - _employee.HireDate).TotalDays / 365.25;
            int tiers = (int)(years / 2);

            if (tiers < 1)
            {
                lblLongevityPay.Text = $"₱0.00  ({years:F1} yrs — needs 2)";
                return;
            }

            decimal amount = 100m + tiers * 50m;
            lblLongevityPay.Text = $"₱{amount:N2}  ({years:F1} yrs)";
        }

        private void LoadExistingPayroll()
        {
            if (cboYear.SelectedItem == null || cboMonth.SelectedIndex < 0) return;

            var svc = new PayrollService(_db);
            var existing = svc.GetExisting(_employeeId, SelectedYear, SelectedMonth, SelectedPeriod);

            if (existing == null)
            {
                ResetInputs();
                PreFillContributions();
                nudAllowanceDays.Value = nudDaysPresent.Value;
                chkAllowanceTaxable.Checked = true;
                nudOtherEarning.Value = 0;
                chkOtherEarningTaxable.Checked = false;
                UpdateAllowanceLabel();
                return;
            }

            // Populate inputs from existing
            nudDaysPresent.Value = Math.Min(existing.DaysPresent, nudDaysPresent.Maximum);
            nudAllowanceDays.Value = Math.Min(existing.AllowanceDays, nudAllowanceDays.Maximum);
            nudOtherEarning.Value = Math.Min(existing.OtherEarning, nudOtherEarning.Maximum);
            chkOtherEarningTaxable.Checked = existing.OtherEarningTaxable;

            nudHolidayHours.Value = Math.Min(existing.HolidayHours, nudHolidayHours.Maximum);
            nudSpecialHolidayHours.Value = Math.Min(existing.SpecialHolidayHours, nudSpecialHolidayHours.Maximum);
            nudNDHours.Value = Math.Min(existing.NightDifferentialHours, nudNDHours.Maximum);

            nudRegOTHours.Value = Math.Min(existing.RegularOTHours, nudRegOTHours.Maximum);
            nudRstOTHours.Value = Math.Min(existing.RestdayOTHours, nudRstOTHours.Maximum);
            nudHolOTHours.Value = Math.Min(existing.HolidayOTHours, nudHolOTHours.Maximum);
            nudHolRstOTHours.Value = Math.Min(existing.HolidayRestdayOTHours, nudHolRstOTHours.Maximum);
            nudSHolOTHours.Value = Math.Min(existing.SpecialHolidayOTHours, nudSHolOTHours.Maximum);

            txtSSS.Text = existing.SSS.ToString("N2");
            txtPhilHealth.Text = existing.PhilHealth.ToString("N2");
            txtPagIBIG.Text = existing.PagIBIG.ToString("N2");
            txtSSSRefund.Text = existing.SSSRefund.ToString("N2");
            txtWithholdingTax.Text = existing.WithholdingTax.ToString("N2");

            txtSSSLoan.Text = existing.SSSLoan.ToString("N2");
            txtCashAdvance.Text = existing.CashAdvance.ToString("N2");
            txtSSSAdjustment.Text = existing.SSSAdjustment.ToString("N2");
            txtMealLodging.Text = existing.MealLodging.ToString("N2");

            txtEarnAdjust.Text = existing.EarnAdjustment.ToString("N2");
            txtDeductAdjust.Text = existing.DeductionAdjustment.ToString("N2");

            txtRemarks.Text = existing.Remarks ?? string.Empty;

            dtpStart.Value = existing.PeriodStart;
            dtpEnd.Value = existing.PeriodEnd;

            DisplayResults(existing);
            bool locked = existing.Status == PayrollStatus.Locked;
            lblStatus.Text = $"Status: {existing.Status}";
            lblStatus.ForeColor = locked ? System.Drawing.Color.Red : System.Drawing.Color.DarkGreen;
            btnSave.Enabled = !locked;
            btnExport.Enabled = true;
        }

        private void ResetInputs()
        {
            nudDaysPresent.Value = 0; nudAllowanceDays.Value = 0;
            chkAllowanceTaxable.Checked = true;
            nudOtherEarning.Value = 0; chkOtherEarningTaxable.Checked = false;
            nudHolidayHours.Value = 0; nudSpecialHolidayHours.Value = 0; nudNDHours.Value = 0;
            nudRegOTHours.Value = 0; nudRstOTHours.Value = 0; nudHolOTHours.Value = 0;
            nudHolRstOTHours.Value = 0; nudSHolOTHours.Value = 0;
            txtSSSRefund.Text = "0.00";
            chkWithholdingTax.Checked = true;
            txtWithholdingTax.Text = "0.00";
            lblAWRes.Text = "₱0.00";
            UpdateAllowanceLabel();
            txtSSSLoan.Text = "0.00"; txtCashAdvance.Text = "0.00";
            txtSSSAdjustment.Text = "0.00"; txtMealLodging.Text = "0.00";
            txtEarnAdjust.Text = "0.00"; txtDeductAdjust.Text = "0.00";
            txtRemarks.Text = string.Empty;
            lblBasicPay.Text = "₱0.00";
            UpdateLongevityDisplay();
            lblHolidayPay.Text = "₱0.00"; lblSpecialHolidayPay.Text = "₱0.00"; lblNDPay.Text = "₱0.00";
            lblRegOTPay.Text = "₱0.00"; lblRstOTPay.Text = "₱0.00"; lblHolOTPay.Text = "₱0.00";
            lblHolRstOTPay.Text = "₱0.00"; lblSHolOTPay.Text = "₱0.00";
            lblGrossPay.Text = "₱0.00"; lblTotalDed.Text = "₱0.00"; lblNetPay.Text = "₱0.00";
            lblStatus.Text = string.Empty;
            btnSave.Enabled = false; btnExport.Enabled = false;
        }

        // ── Compute ────────────────────────────────────────────────────────

        private void btnCompute_Click(object sender, EventArgs e)
        {
            if (cboYear.SelectedItem == null || cboMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a payroll period.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Always recompute mandatory contributions from current DB rates on Compute
                LoadContributionRates();
                RecomputeMandatoryContributions();
                decimal divisor = _employee.PayrollType == PayrollType.SemiMonthly ? 2m : 1m;
                decimal estTaxable = Math.Max(0m, (_employee.MonthlyBasicSalary / divisor)
                    - D(txtSSS.Text) - D(txtPhilHealth.Text) - D(txtPagIBIG.Text));
                if (chkWithholdingTax.Checked)
                    txtWithholdingTax.Text = PayrollService.ComputeWithholdingTax(estTaxable, _employee.PayrollType, _taxBrackets).ToString("N2");

                var inp = BuildInputs();
                var svc = new PayrollService(_db);
                _computed = svc.Compute(_employee, SelectedYear, SelectedMonth, inp);

                DisplayResults(_computed);
                btnSave.Enabled = true;
                lblStatus.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Computation error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private PayrollInputs BuildInputs() => new PayrollInputs
        {
            Period = SelectedPeriod,
            PeriodStart = dtpStart.Value.Date,
            PeriodEnd = dtpEnd.Value.Date,
            DaysPresent = nudDaysPresent.Value,
            AllowanceDays = nudAllowanceDays.Value,
            Allowance = _employee != null ? Math.Round(_employee.Allowance * nudAllowanceDays.Value, 2) : 0m,
            AllowanceTaxable = chkAllowanceTaxable.Checked,
            OtherEarning = nudOtherEarning.Value,
            OtherEarningTaxable = chkOtherEarningTaxable.Checked,
            HolidayHours = nudHolidayHours.Value,
            SpecialHolidayHours = nudSpecialHolidayHours.Value,
            NightDifferentialHours = nudNDHours.Value,
            RegularOTHours = nudRegOTHours.Value,
            RestdayOTHours = nudRstOTHours.Value,
            HolidayOTHours = nudHolOTHours.Value,
            HolidayRestdayOTHours = nudHolRstOTHours.Value,
            SpecialHolidayOTHours = nudSHolOTHours.Value,
            SSS = D(txtSSS.Text),
            PhilHealth = D(txtPhilHealth.Text),
            PagIBIG = D(txtPagIBIG.Text),
            SSSRefund = D(txtSSSRefund.Text),
            ApplyWithholdingTax = chkWithholdingTax.Checked,
            WithholdingTax = chkWithholdingTax.Checked ? D(txtWithholdingTax.Text) : 0m,
            SSSLoan = D(txtSSSLoan.Text),
            CashAdvance = D(txtCashAdvance.Text),
            SSSAdjustment = D(txtSSSAdjustment.Text),
            MealLodging = D(txtMealLodging.Text),
            EarnAdjustment = D(txtEarnAdjust.Text),
            DeductionAdjustment = D(txtDeductAdjust.Text),
            Remarks = txtRemarks.Text.Trim()
        };

        private void UpdateAllowanceLabel()
        {
            if (_employee == null) return;
            decimal days = nudAllowanceDays.Value;
            decimal rate = _employee.Allowance;
            lblAWRes.Text = $"₱{Math.Round(rate * days, 2):N2}";
        }

        private void nudAllowanceDays_ValueChanged(object sender, EventArgs e) => UpdateAllowanceLabel();

        private void chkWithholdingTax_CheckedChanged(object sender, EventArgs e)
        {
            txtWithholdingTax.Enabled = chkWithholdingTax.Checked;
            if (!chkWithholdingTax.Checked)
                txtWithholdingTax.Text = "0.00";
        }

        private void DisplayResults(PayrollResult r)
        {
            if (chkWithholdingTax.Checked)
                txtWithholdingTax.Text = r.WithholdingTax.ToString("N2");
            txtWithholdingTax.Enabled = chkWithholdingTax.Checked;
            lblBasicPay.Text = $"₱{r.BasicPay:N2}";
            lblAWRes.Text = $"₱{r.Allowance:N2}";
            if (r.LongevityPay > 0)
                lblLongevityPay.Text = $"₱{r.LongevityPay:N2}";
            else
                UpdateLongevityDisplay(); // re-show N/A or period reason
            lblHolidayPay.Text = $"₱{r.HolidayPay:N2}";
            lblSpecialHolidayPay.Text = $"₱{r.SpecialHolidayPay:N2}";
            lblNDPay.Text = $"₱{r.NightDifferentialPay:N2}";
            lblRegOTPay.Text = $"₱{r.RegularOTPay:N2}";
            lblRstOTPay.Text = $"₱{r.RestdayOTPay:N2}";
            lblHolOTPay.Text = $"₱{r.HolidayOTPay:N2}";
            lblHolRstOTPay.Text = $"₱{r.HolidayRestdayOTPay:N2}";
            lblSHolOTPay.Text = $"₱{r.SpecialHolidayOTPay:N2}";
            lblGrossPay.Text = $"₱{r.GrossPay:N2}";
            lblTotalDed.Text = $"₱{r.TotalDeductions:N2}";
            lblNetPay.Text = $"₱{r.NetPay:N2}";
        }

        // ── Save ───────────────────────────────────────────────────────────

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_computed == null)
            {
                MessageBox.Show("Please click Compute first.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                var svc = new PayrollService(_db);
                var saved = svc.Save(_computed, UserSession.UserId, UserSession.EmployeeId);
                MessageBox.Show($"Payroll saved!\n\nNet Pay: ₱{saved.NetPay:N2}",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = $"Status: {saved.Status}";
                lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
                btnExport.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Export ─────────────────────────────────────────────────────────

        private void btnExport_Click(object sender, EventArgs e)
        {
            var svc = new PayrollService(_db);
            var existing = svc.GetExisting(_employeeId, SelectedYear, SelectedMonth, SelectedPeriod);

            if (existing == null)
            {
                MessageBox.Show("Please save the payroll record before exporting.",
                    "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title = "Save Payroll Slip",
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"PayrollSlip_{_employee.EmployeeNumber}_{existing.Year}{existing.Month:D2}_P{existing.Period}.pdf",
                DefaultExt = "pdf"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string folder = System.IO.Path.GetDirectoryName(dlg.FileName);
                string path = PayrollPH.Services.Export.PayrollSlipExporter
                    .Export(_employee, existing, folder);

                var open = MessageBox.Show(this,
                    $"Exported!\n\n{path}\n\nOpen it now?",
                    "Exported", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (open == DialogResult.Yes)
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Export error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Activate(); this.BringToFront();
            }
        }

        private void btnResetContributions_Click(object sender, EventArgs e) => PreFillContributions();
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private static decimal D(string s)
        {
            s = s.Replace(",", "").Trim();
            return decimal.TryParse(s, out decimal v) ? v : 0m;
        }
    }
}