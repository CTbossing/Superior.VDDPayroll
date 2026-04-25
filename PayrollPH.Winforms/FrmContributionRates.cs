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
            dgvSSS.Rows.Add(0, 0, 0, "4.50", 0);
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
                nudPhilHealthRate.Value = 2.5m;
                nudPhilHealthMin.Value = 250m;
                nudPhilHealthMax.Value = 2500m;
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

        // ── Helpers ───────────────────────────────────────────────────────
        private static decimal ParseDecimal(object val)
        {
            if (val == null) return 0;
            string s = val.ToString().Replace(",", "").Trim();
            return decimal.TryParse(s, out decimal d) ? d : 0;
        }

        private static List<SSSBracket> GetDefaultSSSBrackets(int year)
        {
            // 2024 SSS bracket defaults
            var brackets = new List<SSSBracket>();
            decimal[] mins = {
                0, 4250, 4750, 5250, 5750, 6250, 6750, 7250, 7750, 8250,
                8750, 9250, 9750, 10250, 10750, 11250, 11750, 12250, 12750,
                13250, 13750, 14250, 14750, 15250, 15750, 16250, 16750, 17250,
                17750, 18250, 18750, 19250, 19750
            };
            decimal[] mscs = {
                4000, 4500, 5000, 5500, 6000, 6500, 7000, 7500, 8000, 8500,
                9000, 9500, 10000, 10500, 11000, 11500, 12000, 12500, 13000,
                13500, 14000, 14500, 15000, 15500, 16000, 16500, 17000, 17500,
                18000, 18500, 19000, 19500, 20000
            };

            for (int i = 0; i < mins.Length; i++)
            {
                brackets.Add(new SSSBracket
                {
                    MinSalary = mins[i],
                    MaxSalary = i < mins.Length - 1 ? mins[i + 1] - 0.01m : 0,
                    MSC = mscs[i],
                    EmployeeRate = 0.045m,
                    EffectiveYear = year
                });
            }
            return brackets;
        }
    }
}