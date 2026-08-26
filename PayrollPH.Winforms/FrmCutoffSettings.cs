using System;
using System.Windows.Forms;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Contributions;
using PayrollPH.WinForms;

namespace PayrollPH.Winforms
{
    public partial class FrmCutoffSettings : Form
    {
        private readonly CutoffService _svc;

        public FrmCutoffSettings(PayrollDbContext db)
        {
            InitializeComponent();
            this.Icon = AppIcon.Default;
            _svc = new CutoffService(db);
            Load += FrmCutoffSettings_Load;
        }

        private void FrmCutoffSettings_Load(object sender, EventArgs e)
        {
            var s = _svc.Get();
            nudP1Start.Value = Clamp(s.Period1StartDay);
            nudP1End.Value = Clamp(s.Period1EndDay);
            nudP2Start.Value = Clamp(s.Period2StartDay);
            nudP2End.Value = Clamp(s.Period2EndDay);
            UpdatePreview();
        }

        private decimal Clamp(int d) => Math.Min(Math.Max(d, 1), 31);

        private void OnValueChanged(object sender, EventArgs e) => UpdatePreview();

        private void UpdatePreview()
        {
            int p1s = (int)nudP1Start.Value, p1e = (int)nudP1End.Value;
            int p2s = (int)nudP2Start.Value, p2e = (int)nudP2End.Value;

            string p1 = p1s > p1e
                ? $"Day {p1s} (previous month) to Day {p1e}"
                : $"Day {p1s} to Day {p1e}";
            string p2 = p2s > p2e
                ? $"Day {p2s} (previous month) to Day {p2e}"
                : $"Day {p2s} to Day {p2e}";

            lblPreview.Text = $"Period 1:  {p1}\r\nPeriod 2:  {p2}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var setting = new CutoffSetting
                {
                    Period1StartDay = (int)nudP1Start.Value,
                    Period1EndDay = (int)nudP1End.Value,
                    Period2StartDay = (int)nudP2Start.Value,
                    Period2EndDay = (int)nudP2End.Value
                };
                _svc.Save(setting, UserSession.UserId);

                MessageBox.Show("Cutoff period settings saved successfully.\r\n\r\n"
                    + "These will apply to new payroll computations.",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving cutoff settings:\r\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
            => this.DialogResult = DialogResult.Cancel;
    }
}