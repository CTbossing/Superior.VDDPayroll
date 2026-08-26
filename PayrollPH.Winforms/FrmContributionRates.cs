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

        public FrmContributionRates() { InitializeComponent(); this.Icon = AppIcon.Default; }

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

            LoadSSS();
            LoadPhilHealth();
            LoadPagIBIG();
            LoadWithholdingTax();
        }

        // ══════════════════════════════════════════════════════════════════
        // SSS TAB
        // ══════════════════════════════════════════════════════════════════
        private void LoadSSS()
        {
            var setting = _svc.GetSetting("SSS");
            if (setting != null)
            {
                nudSSSRate.Value = setting.Rate * 100m;
                if (setting.EffectiveYear > 0) nudSSSYear.Value = setting.EffectiveYear;
            }
            else
            {
                nudSSSRate.Value = 5m; // 2025 default employee share
            }
            UpdateSSSPreview();
        }

        private void nudSSSYear_ValueChanged(object sender, EventArgs e) => LoadSSS();

        private void nudSSSRate_ValueChanged(object sender, EventArgs e) => UpdateSSSPreview();

        private void UpdateSSSPreview()
        {
            decimal sample = 30_000m;
            decimal contrib = Math.Round(sample * (nudSSSRate.Value / 100m), 2);
            lblSSSPreview.Text = $"Sample (₱30,000 salary): ₱{contrib:N2}";
        }

        private void btnSSSSave_Click(object sender, EventArgs e)
        {
            try
            {
                var setting = new ContributionSetting
                {
                    ContributionType = "SSS",
                    Rate = nudSSSRate.Value / 100m,
                    MinAmount = 0,
                    MaxAmount = 0,
                    EffectiveYear = (int)nudSSSYear.Value
                };

                _svc.SaveSetting(setting, UserSession.UserId);

                MessageBox.Show("SSS rate saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving SSS rate:\n{ex.Message}", "Error",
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
                nudPagIBIGMax.Value = 100m;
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

    }
}