using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Payroll;
using PayrollPH.WinForms;
using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmPayrollComputation : Form
    {
        private readonly PayrollDbContext _db;
        private readonly int _employeeId;
        private Employee _employee;
        private PayrollResult _computed;

        public FrmPayrollComputation() { InitializeComponent(); }

        public FrmPayrollComputation(PayrollDbContext db, int employeeId) : this()
        {
            _db = db;
            _employeeId = employeeId;
            this.Load += FrmPayrollComputation_Load;
        }

        private void FrmPayrollComputation_Load(object sender, EventArgs e)
        {
            _employee = _db.Employees.Find(_employeeId);
            if (_employee == null)
            {
                MessageBox.Show("Employee not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Employee banner
            lblEmpName.Text = _employee.FullName;
            lblEmpNo.Text = _employee.EmployeeNumber;
            lblDept.Text = _employee.Department;
            lblPosition.Text = _employee.Position;
            lblSalary.Text = $"₱{_employee.MonthlyBasicSalary:N2}";
            lblRateDay.Text = $"₱{_employee.RatePerDay:N2}";
            lblTaxStatus.Text = _employee.TaxStatus;

            // ── Detach events during setup ─────────────────────────────
            cboYear.SelectedIndexChanged -= cboYear_SelectedIndexChanged;
            cboMonth.SelectedIndexChanged -= cboMonth_SelectedIndexChanged;

            // ── Populate year items ────────────────────────────────────
            cboYear.Items.Clear();
            for (int yr = DateTime.Now.Year - 2; yr <= DateTime.Now.Year + 1; yr++)
                cboYear.Items.Add(yr);

            // ── Populate month items ───────────────────────────────────
            cboMonth.Items.Clear();
            string[] monthNames = {
                "January","February","March","April","May","June",
                "July","August","September","October","November","December"
            };
            foreach (var mn in monthNames)
                cboMonth.Items.Add(mn);

            // ── Set default period = current month/year ────────────────
            cboYear.SelectedItem = DateTime.Now.Year;
            cboMonth.SelectedIndex = DateTime.Now.Month - 1;

            // ── Reattach events ────────────────────────────────────────
            cboYear.SelectedIndexChanged += cboYear_SelectedIndexChanged;
            cboMonth.SelectedIndexChanged += cboMonth_SelectedIndexChanged;

            PreFillContributions();
            LoadExistingPayroll();
        }

        private int SelectedMonth => cboMonth.SelectedIndex + 1; // convert 0-based to 1-based
        private int SelectedYear => cboYear.SelectedItem != null ? (int)cboYear.SelectedItem : DateTime.Now.Year;

        private void PreFillContributions()
        {
            if (_employee == null) return;
            txtSSS.Text = PayrollService.ComputeSSS(_employee.MonthlyBasicSalary).ToString("N2");
            txtPhilHealth.Text = PayrollService.ComputePhilHealth(_employee.MonthlyBasicSalary).ToString("N2");
            txtPagIBIG.Text = PayrollService.ComputePagIBIG(_employee.MonthlyBasicSalary).ToString("N2");
        }

        private void LoadExistingPayroll()
        {
            if (cboYear.SelectedItem == null || cboMonth.SelectedIndex < 0) return;

            var svc = new PayrollService(_db);
            var existing = svc.GetExisting(_employeeId, SelectedYear, SelectedMonth);
            if (existing == null)
            {
                // Reset to defaults for new period
                nudDaysPresent.Value = 0;
                nudOTHours.Value = 0;
                nudVL.Value = 0;
                nudSL.Value = 0;
                nudEL.Value = 0;
                txtOtherDeductions.Text = "0.00";
                txtWithholdingTax.Text = "0.00";
                txtRemarks.Text = string.Empty;
                lblBasicPay.Text = "₱0.00";
                lblOTPay.Text = "₱0.00";
                lblLeavePay.Text = "₱0.00";
                lblGrossPay.Text = "₱0.00";
                lblTotalDeductions.Text = "₱0.00";
                lblNetPay.Text = "₱0.00";
                lblStatus.Text = string.Empty;
                btnSave.Enabled = false;
                PreFillContributions();
                return;
            }

            // Populate inputs
            nudDaysPresent.Value = Math.Min(existing.DaysPresent, nudDaysPresent.Maximum);
            nudOTHours.Value = Math.Min(existing.OTHours, nudOTHours.Maximum);
            nudVL.Value = Math.Min(existing.VLUsed, nudVL.Maximum);
            nudSL.Value = Math.Min(existing.SLUsed, nudSL.Maximum);
            nudEL.Value = Math.Min(existing.ELUsed, nudEL.Maximum);
            txtSSS.Text = existing.SSS.ToString("N2");
            txtPhilHealth.Text = existing.PhilHealth.ToString("N2");
            txtPagIBIG.Text = existing.PagIBIG.ToString("N2");
            txtWithholdingTax.Text = existing.WithholdingTax.ToString("N2");
            txtOtherDeductions.Text = existing.OtherDeductions.ToString("N2");
            txtRemarks.Text = existing.Remarks ?? string.Empty;

            DisplayResults(existing);

            bool locked = existing.Status == PayrollStatus.Locked;
            lblStatus.Text = $"Status: {existing.Status}";
            lblStatus.ForeColor = locked
                ? System.Drawing.Color.Red
                : System.Drawing.Color.DarkGreen;
            btnSave.Enabled = !locked;
            btnExport.Enabled = true;
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e) => LoadExistingPayroll();
        private void cboMonth_SelectedIndexChanged(object sender, EventArgs e) => LoadExistingPayroll();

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
                var svc = new PayrollService(_db);
                decimal otherDed = ParseDecimal(txtOtherDeductions.Text);

                _computed = svc.Compute(
                    _employee,
                    SelectedYear, SelectedMonth,
                    nudDaysPresent.Value,
                    nudOTHours.Value,
                    nudVL.Value, nudSL.Value, nudEL.Value,
                    otherDed,
                    txtRemarks.Text.Trim()
                );

                // Allow manual override of contributions
                decimal sss = ParseDecimal(txtSSS.Text);
                decimal philHealth = ParseDecimal(txtPhilHealth.Text);
                decimal pagIBIG = ParseDecimal(txtPagIBIG.Text);

                _computed.SSS = sss;
                _computed.PhilHealth = philHealth;
                _computed.PagIBIG = pagIBIG;
                _computed.OtherDeductions = otherDed;
                _computed.TotalDeductions = sss + philHealth + pagIBIG
                                          + _computed.WithholdingTax + otherDed;
                _computed.NetPay = _computed.GrossPay - _computed.TotalDeductions;

                txtWithholdingTax.Text = _computed.WithholdingTax.ToString("N2");
                DisplayResults(_computed);
                btnSave.Enabled = true;
                lblStatus.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Computation error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_computed == null)
            {
                MessageBox.Show("Please click Compute first before saving.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var svc = new PayrollService(_db);
                var saved = svc.Save(_computed, UserSession.UserId, UserSession.EmployeeId);

                MessageBox.Show(
                    $"Payroll saved successfully!\n\nNet Pay: ₱{saved.NetPay:N2}",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblStatus.Text = $"Status: {saved.Status}";
                lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
                btnExport.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var svc = new PayrollService(_db);
            var existing = svc.GetExisting(_employeeId, SelectedYear, SelectedMonth);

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
                FileName = $"PayrollSlip_{_employee.EmployeeNumber}_{existing.Year}{existing.Month:D2}.pdf",
                DefaultExt = "pdf"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string outputFolder = System.IO.Path.GetDirectoryName(dlg.FileName);
                string exportPath = PayrollPH.Services.Export.PayrollSlipExporter
                    .Export(_employee, existing, outputFolder);

                var open = MessageBox.Show(this,
                    $"Payroll slip exported!\n\n{exportPath}\n\nOpen it now?",
                    "Exported", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (open == DialogResult.Yes)
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(exportPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Export error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // ✅ Restore focus after nested dialogs inside a ShowDialog form
                this.Activate();
                this.BringToFront();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnResetContributions_Click(object sender, EventArgs e)
        {
            PreFillContributions();
            txtWithholdingTax.Text = "0.00";
            txtOtherDeductions.Text = "0.00";
        }

        private void DisplayResults(PayrollResult r)
        {
            lblBasicPay.Text = $"₱{r.BasicPay:N2}";
            lblOTPay.Text = $"₱{r.OTPay:N2}";
            lblLeavePay.Text = $"₱{r.LeavePay:N2}";
            lblGrossPay.Text = $"₱{r.GrossPay:N2}";
            txtSSS.Text = r.SSS.ToString("N2");
            txtPhilHealth.Text = r.PhilHealth.ToString("N2");
            txtPagIBIG.Text = r.PagIBIG.ToString("N2");
            txtWithholdingTax.Text = r.WithholdingTax.ToString("N2");
            txtOtherDeductions.Text = r.OtherDeductions.ToString("N2");
            lblTotalDeductions.Text = $"₱{r.TotalDeductions:N2}";
            lblNetPay.Text = $"₱{r.NetPay:N2}";
        }

        private static decimal ParseDecimal(string text)
        {
            text = text.Replace(",", "").Trim();
            return decimal.TryParse(text, out decimal val) ? val : 0m;
        }
    }
}