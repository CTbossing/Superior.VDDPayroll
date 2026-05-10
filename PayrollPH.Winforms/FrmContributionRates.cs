using System.Linq;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Contributions;
using PayrollPH.WinForms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmContributionRates : Form
    {
        private readonly PayrollDbContext _db;
        private readonly ContributionService _svc;

        public FrmContributionRates() { InitializeComponent(); }

        public FrmContributionRates(PayrollDbContext db) : this()
        {
            _db = db;
            _svc = new ContributionService(db);
            this.Load += FrmContributionRates_Load;
        }

        private void FrmContributionRates_Load(object sender, EventArgs e)
        {
            // Default year = current year
            nudSSSYear.Value = DateTime.Now.Year;
            nudPhilHealthYear.Value = DateTime.Now.Year;
            nudPagIBIGYear.Value = DateTime.Now.Year;

            LoadSSSBrackets();
            LoadPhilHealth();
            LoadPagIBIG();
            LoadWithholdingTax();
        }

        // ══════════════════════════════════════════════════════════════════
        // SSS TAB
        // ══════════════════════════════════════════════════════════════════
        private void LoadSSSBrackets()
        {
            var brackets = _svc.GetSSSBrackets((int)nudSSSYear.Value);

            // If no DB records yet, load hardcoded defaults
            if (brackets.Count == 0)
                brackets = GetDefaultSSSBrackets((int)nudSSSYear.Value);

            dgvSSS.Rows.Clear();
            foreach (var b in brackets)
            {
                dgvSSS.Rows.Add(
                    b.MinSalary,
                    b.MaxSalary == 0 ? "No Limit" : b.MaxSalary.ToString("N2"),
                    b.MSC,
                    (b.EmployeeRate * 100).ToString("N2"),
                    Math.Round(b.MSC * b.EmployeeRate, 2)
                );
            }
        }

        private void nudSSSYear_ValueChanged(object sender, EventArgs e) => LoadSSSBrackets();

        private void btnSSSAddRow_Click(object sender, EventArgs e)
        {
            dgvSSS.Rows.Add(0, 0, 0, "5.00", 0);
        }

        private void btnSSSDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvSSS.SelectedRows.Count > 0)
                dgvSSS.Rows.Remove(dgvSSS.SelectedRows[0]);
        }

        private void btnSSSSave_Click(object sender, EventArgs e)
        {
            try
            {
                var brackets = new List<SSSBracket>();
                foreach (DataGridViewRow row in dgvSSS.Rows)
                {
                    if (row.IsNewRow) continue;

                    decimal minSalary = ParseDecimal(row.Cells[0].Value);
                    string maxStr = row.Cells[1].Value?.ToString() ?? "0";
                    decimal maxSalary = maxStr.ToLower() == "no limit" ? 0 : ParseDecimal(row.Cells[1].Value);
                    decimal msc = ParseDecimal(row.Cells[2].Value);
                    decimal rate = ParseDecimal(row.Cells[3].Value) / 100m;

                    brackets.Add(new SSSBracket
                    {
                        MinSalary = minSalary,
                        MaxSalary = maxSalary,
                        MSC = msc,
                        EmployeeRate = rate
                    });
                }

                _svc.SaveSSSBrackets(brackets, (int)nudSSSYear.Value, UserSession.UserId);

                MessageBox.Show("SSS brackets saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadSSSBrackets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving SSS brackets:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════════════════════════════════════════
        // PHILHEALTH TAB
        // ══════════════════════════════════════════════════════════════════
        private void LoadPhilHealth()
        {
            var setting = _svc.GetSetting("PhilHealth");
            if (setting != null)
            {
                nudPhilHealthRate.Value = setting.Rate * 100m;
                nudPhilHealthMin.Value = setting.MinAmount;
                nudPhilHealthMax.Value = setting.MaxAmount;
            }
            else
            {
                // Hardcoded defaults
                nudPhilHealthRate.Value = 2.5m;  // 2025: employee share = 2.5% of 5% total
                nudPhilHealthMin.Value = 500m;   // 2025: floor (₱10,000 salary × 5% / 2)
                nudPhilHealthMax.Value = 5000m;  // 2025: ceiling (₱100,000 salary × 5% / 2)
            }
        }

        private void btnPhilHealthSave_Click(object sender, EventArgs e)
        {
            try
            {
                var setting = new ContributionSetting
                {
                    ContributionType = "PhilHealth",
                    Rate = nudPhilHealthRate.Value / 100m,
                    MinAmount = nudPhilHealthMin.Value,
                    MaxAmount = nudPhilHealthMax.Value,
                    EffectiveYear = (int)nudPhilHealthYear.Value
                };

                _svc.SaveSetting(setting, UserSession.UserId);

                MessageBox.Show("PhilHealth rate saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving PhilHealth rate:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void nudPhilHealthRate_ValueChanged(object sender, EventArgs e)
        {
            // Live preview of sample contribution (based on 30,000 sample salary)
            decimal sample = 30_000m;
            decimal contrib = sample * (nudPhilHealthRate.Value / 100m);
            // PhilHealth 2025: 5% total, split 50/50. Employee share = 2.5% of salary
            // Floor: ₱10,000 → min ₱500. Ceiling: ₱100,000 → max ₱5,000
            decimal clamped = Math.Max(10_000m, Math.Min(100_000m, sample));
            contrib = clamped * (nudPhilHealthRate.Value / 100m);
            if (contrib < nudPhilHealthMin.Value) contrib = nudPhilHealthMin.Value;
            if (contrib > nudPhilHealthMax.Value) contrib = nudPhilHealthMax.Value;
            lblPhilHealthPreview.Text = $"Sample (₱30,000 salary): ₱{contrib:N2}";
        }

        // ══════════════════════════════════════════════════════════════════
        // PAG-IBIG TAB
        // ══════════════════════════════════════════════════════════════════
        private void LoadPagIBIG()
        {
            var setting = _svc.GetSetting("PagIBIG");
            if (setting != null)
            {
                nudPagIBIGRate.Value = setting.Rate * 100m;
                nudPagIBIGMax.Value = setting.MaxAmount;
            }
            else
            {
                // Hardcoded defaults
                nudPagIBIGRate.Value = 2m;
                nudPagIBIGMax.Value = 200m;
            }
        }

        private void btnPagIBIGSave_Click(object sender, EventArgs e)
        {
            try
            {
                var setting = new ContributionSetting
                {
                    ContributionType = "PagIBIG",
                    Rate = nudPagIBIGRate.Value / 100m,
                    MinAmount = 0,
                    MaxAmount = nudPagIBIGMax.Value,
                    EffectiveYear = (int)nudPagIBIGYear.Value
                };

                _svc.SaveSetting(setting, UserSession.UserId);

                MessageBox.Show("Pag-IBIG rate saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving Pag-IBIG rate:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void nudPagIBIGRate_ValueChanged(object sender, EventArgs e)
        {
            decimal sample = 30_000m;
            decimal contrib = Math.Min(sample * (nudPagIBIGRate.Value / 100m), nudPagIBIGMax.Value);
            lblPagIBIGPreview.Text = $"Sample (₱30,000 salary): ₱{contrib:N2}";
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        // ══════════════════════════════════════════════════════════════════
        // WITHHOLDING TAX TAB — Editable, stored in DB
        // ══════════════════════════════════════════════════════════════════
        private static readonly (decimal Min, decimal Max, decimal Base, decimal Rate)[] _defaultBrackets =
        {
            (          0,   250_000,        0,   0.0000m),
            (    250_000,   400_000,        0,   0.1500m),
            (    400_000,   800_000,   22_500,   0.2000m),
            (    800_000, 2_000_000,  102_500,   0.2500m),
            (  2_000_000, 8_000_000,  402_500,   0.3000m),
            (  8_000_000,          0, 2_202_500, 0.3500m),
        };

        private void LoadWithholdingTax()
        {
            int year = (int)nudTaxYear.Value;
            dgvTax.Rows.Clear();

            var brackets = _db.WithholdingTaxBrackets
                .Where(b => b.EffectiveYear == year)
                .OrderBy(b => b.OrderIndex)
                .ToList();

            if (brackets.Count == 0)
            {
                // Show defaults without saving
                foreach (var (min, max, bas, rate) in _defaultBrackets)
                    dgvTax.Rows.Add(min, max == 0 ? 0 : max, bas, rate * 100m);
            }
            else
            {
                foreach (var b in brackets)
                    dgvTax.Rows.Add(b.MinIncome, b.MaxIncome, b.BaseTax, b.Rate * 100m);
            }
        }

        private void btnSaveTax_Click(object sender, EventArgs e)
        {
            int year = (int)nudTaxYear.Value;

            // Validate rows
            for (int i = 0; i < dgvTax.Rows.Count; i++)
            {
                var row = dgvTax.Rows[i];
                if (row.IsNewRow) continue;
                if (!decimal.TryParse(row.Cells[0].Value?.ToString(), out _) ||
                    !decimal.TryParse(row.Cells[1].Value?.ToString(), out _) ||
                    !decimal.TryParse(row.Cells[2].Value?.ToString(), out _) ||
                    !decimal.TryParse(row.Cells[3].Value?.ToString(), out _))
                {
                    MessageBox.Show($"Row {i + 1} has invalid values. All fields must be numeric.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Remove existing for this year
            var existing = _db.WithholdingTaxBrackets.Where(b => b.EffectiveYear == year).ToList();
            _db.WithholdingTaxBrackets.RemoveRange(existing);

            // Save new rows
            int idx = 1;
            foreach (DataGridViewRow row in dgvTax.Rows)
            {
                if (row.IsNewRow) continue;
                _db.WithholdingTaxBrackets.Add(new PayrollPH.Data.Entities.WithholdingTaxBracket
                {
                    EffectiveYear = year,
                    OrderIndex = idx++,
                    MinIncome = decimal.Parse(row.Cells[0].Value?.ToString() ?? "0"),
                    MaxIncome = decimal.Parse(row.Cells[1].Value?.ToString() ?? "0"),
                    BaseTax = decimal.Parse(row.Cells[2].Value?.ToString() ?? "0"),
                    Rate = decimal.Parse(row.Cells[3].Value?.ToString() ?? "0") / 100m,
                });
            }
            _db.SaveChanges();
            MessageBox.Show($"Withholding tax brackets for {year} saved successfully.",
                "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnResetTax_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Reset to TRAIN Law 2023 default brackets?",
                "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            dgvTax.Rows.Clear();
            foreach (var (min, max, bas, rate) in _defaultBrackets)
                dgvTax.Rows.Add(min, max == 0 ? 0 : max, bas, rate * 100m);
        }

        private void nudTaxYear_ValueChanged(object sender, EventArgs e)
            => LoadWithholdingTax();

        // ── Helpers ───────────────────────────────────────────────────────
        private static decimal ParseDecimal(object val)
        {
            if (val == null) return 0;
            string s = val.ToString().Replace(",", "").Trim();
            return decimal.TryParse(s, out decimal d) ? d : 0;
        }

        private static List<SSSBracket> GetDefaultSSSBrackets(int year)
        {
            // 2025 SSS brackets — SSS Circular 2024-006
            // Employee share: 5% of MSC | Min MSC: ₱5,000 | Max MSC: ₱35,000
            var brackets = new List<SSSBracket>();

            // MSC increments of ₱500 from ₱5,000 to ₱35,000
            // Range midpoints: salary < 5250 → MSC 5000, salary < 5750 → MSC 5500, etc.
            decimal[] mins = {
                0,     5250,  5750,  6250,  6750,  7250,  7750,  8250,  8750,  9250,
                9750,  10250, 10750, 11250, 11750, 12250, 12750, 13250, 13750, 14250,
                14750, 15250, 15750, 16250, 16750, 17250, 17750, 18250, 18750, 19250,
                19750, 20250, 20750, 21250, 21750, 22250, 22750, 23250, 23750, 24250,
                24750, 25250, 25750, 26250, 26750, 27250, 27750, 28250, 28750, 29250,
                29750, 30250, 30750, 31250, 31750, 32250, 32750, 33250, 33750, 34250,
                34750
            };
            decimal[] mscs = {
                5000,  5500,  6000,  6500,  7000,  7500,  8000,  8500,  9000,  9500,
                10000, 10500, 11000, 11500, 12000, 12500, 13000, 13500, 14000, 14500,
                15000, 15500, 16000, 16500, 17000, 17500, 18000, 18500, 19000, 19500,
                20000, 20500, 21000, 21500, 22000, 22500, 23000, 23500, 24000, 24500,
                25000, 25500, 26000, 26500, 27000, 27500, 28000, 28500, 29000, 29500,
                30000, 30500, 31000, 31500, 32000, 32500, 33000, 33500, 34000, 34500,
                35000
            };

            for (int i = 0; i < mins.Length; i++)
            {
                brackets.Add(new SSSBracket
                {
                    MinSalary = mins[i],
                    MaxSalary = i < mins.Length - 1 ? mins[i + 1] - 0.01m : 0,
                    MSC = mscs[i],
                    EmployeeRate = 0.05m,  // 2025: 5%
                    EffectiveYear = year
                });
            }
            return brackets;
        }
    }
}