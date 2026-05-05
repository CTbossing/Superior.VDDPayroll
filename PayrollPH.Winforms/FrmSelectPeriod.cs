using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    public partial class FrmSelectPeriod : Form
    {
        public int SelectedYear { get; private set; }
        public int SelectedMonth { get; private set; }

        public FrmSelectPeriod() { InitializeComponent(); }

        private void FrmSelectPeriod_Load(object sender, EventArgs e)
        {
            // Populate years
            cboYear.Items.Clear();
            for (int y = DateTime.Now.Year - 2; y <= DateTime.Now.Year + 1; y++)
                cboYear.Items.Add(y);
            cboYear.SelectedItem = DateTime.Now.Year;

            // Populate months
            cboMonth.Items.Clear();
            string[] months = {
                "January","February","March","April","May","June",
                "July","August","September","October","November","December"
            };
            foreach (var m in months) cboMonth.Items.Add(m);
            cboMonth.SelectedIndex = DateTime.Now.Month - 1;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cboYear.SelectedItem == null || cboMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a year and month.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedYear = (int)cboYear.SelectedItem;
            SelectedMonth = cboMonth.SelectedIndex + 1;
            this.DialogResult = DialogResult.OK;
            // ✅ No Close() needed — setting DialogResult on a ShowDialog form closes it automatically
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            // ✅ No Close() needed
        }
    }
}