namespace PayrollPH.Winforms
{
    partial class FrmContributionRates
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Text = "Contribution Rates Management";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ── Declare controls ──────────────────────────────────────────
            dgvSSS = new System.Windows.Forms.DataGridView();
            nudSSSYear = new System.Windows.Forms.NumericUpDown();
            nudPhilHealthYear = new System.Windows.Forms.NumericUpDown();
            nudPhilHealthRate = new System.Windows.Forms.NumericUpDown();
            nudPhilHealthMin = new System.Windows.Forms.NumericUpDown();
            nudPhilHealthMax = new System.Windows.Forms.NumericUpDown();
            nudPagIBIGYear = new System.Windows.Forms.NumericUpDown();
            nudPagIBIGRate = new System.Windows.Forms.NumericUpDown();
            nudPagIBIGMax = new System.Windows.Forms.NumericUpDown();
            lblPhilHealthPreview = new System.Windows.Forms.Label();
            lblPagIBIGPreview = new System.Windows.Forms.Label();
            btnSSSSave = new System.Windows.Forms.Button();
            btnSSSAddRow = new System.Windows.Forms.Button();
            btnSSSDeleteRow = new System.Windows.Forms.Button();
            btnPhilHealthSave = new System.Windows.Forms.Button();
            btnPagIBIGSave = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)dgvSSS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSSSYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGMax).BeginInit();
            this.SuspendLayout();

            // ── Header Panel ─────────────────────────────────────────────
            var pnlHeader = new System.Windows.Forms.Panel();
            pnlHeader.Left = 0; pnlHeader.Top = 0;
            pnlHeader.Width = 760; pnlHeader.Height = 50;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);

            var lblHeader = new System.Windows.Forms.Label();
            lblHeader.Text = "Contribution Rates Management";
            lblHeader.Left = 16; lblHeader.Top = 10; lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblHeader);

            // ── TabControl ────────────────────────────────────────────────
            var tabControl = new System.Windows.Forms.TabControl();
            tabControl.Left = 10; tabControl.Top = 58;
            tabControl.Width = 735; tabControl.Height = 450;
            tabControl.Font = new System.Drawing.Font("Segoe UI", 9f);

            // ════════════════════════════════════════════════════════════
            // SSS TAB
            // ════════════════════════════════════════════════════════════
            var tabSSS = new System.Windows.Forms.TabPage();
            tabSSS.Text = "SSS";
            tabSSS.Padding = new System.Windows.Forms.Padding(5);

            var lblSSSYear = new System.Windows.Forms.Label();
            lblSSSYear.Text = "Effective Year:"; lblSSSYear.Left = 5; lblSSSYear.Top = 10;
            lblSSSYear.AutoSize = true; lblSSSYear.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudSSSYear.Left = 115; nudSSSYear.Top = 8; nudSSSYear.Width = 80;
            nudSSSYear.Minimum = 2020; nudSSSYear.Maximum = 2100;
            nudSSSYear.DecimalPlaces = 0; nudSSSYear.Font = new System.Drawing.Font("Segoe UI", 9f);
            nudSSSYear.ValueChanged += new System.EventHandler(this.nudSSSYear_ValueChanged);

            var lblSSSNote = new System.Windows.Forms.Label();
            lblSSSNote.Text = "Employee Rate (%) is applied to MSC. Contribution = MSC × Rate.";
            lblSSSNote.Left = 210; lblSSSNote.Top = 12; lblSSSNote.AutoSize = true;
            lblSSSNote.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Italic);
            lblSSSNote.ForeColor = System.Drawing.Color.DimGray;

            // DataGridView for SSS brackets
            dgvSSS.Left = 5; dgvSSS.Top = 36; dgvSSS.Width = 710; dgvSSS.Height = 300;
            dgvSSS.AllowUserToAddRows = false;
            dgvSSS.AllowUserToDeleteRows = false;
            dgvSSS.MultiSelect = false;
            dgvSSS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSSS.RowHeadersVisible = false;
            dgvSSS.Font = new System.Drawing.Font("Segoe UI", 9f);
            dgvSSS.BackgroundColor = System.Drawing.Color.White;
            dgvSSS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            var colMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMin.HeaderText = "Min Salary (₱)"; colMin.Name = "colMinSalary";

            var colMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMax.HeaderText = "Max Salary (₱)"; colMax.Name = "colMaxSalary";

            var colMSC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMSC.HeaderText = "MSC (₱)"; colMSC.Name = "colMSC";

            var colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colRate.HeaderText = "Employee Rate (%)"; colRate.Name = "colRate";

            var colContrib = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colContrib.HeaderText = "Contribution (₱)"; colContrib.Name = "colContrib";
            colContrib.ReadOnly = true;

            dgvSSS.Columns.Add(colMin);
            dgvSSS.Columns.Add(colMax);
            dgvSSS.Columns.Add(colMSC);
            dgvSSS.Columns.Add(colRate);
            dgvSSS.Columns.Add(colContrib);

            btnSSSAddRow.Text = "+ Add Row"; btnSSSAddRow.Left = 5; btnSSSAddRow.Top = 343;
            btnSSSAddRow.Width = 100; btnSSSAddRow.Height = 28;
            btnSSSAddRow.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnSSSAddRow.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnSSSAddRow.ForeColor = System.Drawing.Color.White;
            btnSSSAddRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSSSAddRow.FlatAppearance.BorderSize = 0;
            btnSSSAddRow.Click += new System.EventHandler(this.btnSSSAddRow_Click);

            btnSSSDeleteRow.Text = "- Delete Row"; btnSSSDeleteRow.Left = 112; btnSSSDeleteRow.Top = 343;
            btnSSSDeleteRow.Width = 100; btnSSSDeleteRow.Height = 28;
            btnSSSDeleteRow.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnSSSDeleteRow.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnSSSDeleteRow.ForeColor = System.Drawing.Color.White;
            btnSSSDeleteRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSSSDeleteRow.FlatAppearance.BorderSize = 0;
            btnSSSDeleteRow.Click += new System.EventHandler(this.btnSSSDeleteRow_Click);

            btnSSSSave.Text = "💾 Save SSS Brackets"; btnSSSSave.Left = 560; btnSSSSave.Top = 343;
            btnSSSSave.Width = 155; btnSSSSave.Height = 28;
            btnSSSSave.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSSSSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSSSSave.ForeColor = System.Drawing.Color.White;
            btnSSSSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSSSSave.FlatAppearance.BorderSize = 0;
            btnSSSSave.Click += new System.EventHandler(this.btnSSSSave_Click);

            tabSSS.Controls.Add(lblSSSYear);
            tabSSS.Controls.Add(nudSSSYear);
            tabSSS.Controls.Add(lblSSSNote);
            tabSSS.Controls.Add(dgvSSS);
            tabSSS.Controls.Add(btnSSSAddRow);
            tabSSS.Controls.Add(btnSSSDeleteRow);
            tabSSS.Controls.Add(btnSSSSave);

            // ════════════════════════════════════════════════════════════
            // PHILHEALTH TAB
            // ════════════════════════════════════════════════════════════
            var tabPhilHealth = new System.Windows.Forms.TabPage();
            tabPhilHealth.Text = "PhilHealth";
            tabPhilHealth.Padding = new System.Windows.Forms.Padding(5);

            int lx = 20, fx = 220, fw = 150, rowH = 40;

            var lblPHYear = new System.Windows.Forms.Label();
            lblPHYear.Text = "Effective Year:"; lblPHYear.Left = lx; lblPHYear.Top = 20;
            lblPHYear.Width = 180; lblPHYear.AutoSize = false;
            lblPHYear.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudPhilHealthYear.Left = fx; nudPhilHealthYear.Top = 18; nudPhilHealthYear.Width = fw;
            nudPhilHealthYear.Minimum = 2020; nudPhilHealthYear.Maximum = 2100;
            nudPhilHealthYear.DecimalPlaces = 0; nudPhilHealthYear.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblPHRate = new System.Windows.Forms.Label();
            lblPHRate.Text = "Employee Rate (%):"; lblPHRate.Left = lx; lblPHRate.Top = 60;
            lblPHRate.Width = 180; lblPHRate.AutoSize = false;
            lblPHRate.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudPhilHealthRate.Left = fx; nudPhilHealthRate.Top = 58; nudPhilHealthRate.Width = fw;
            nudPhilHealthRate.Minimum = 0; nudPhilHealthRate.Maximum = 10;
            nudPhilHealthRate.DecimalPlaces = 2; nudPhilHealthRate.Increment = new decimal(0.25);
            nudPhilHealthRate.Font = new System.Drawing.Font("Segoe UI", 9f);
            nudPhilHealthRate.ValueChanged += new System.EventHandler(this.nudPhilHealthRate_ValueChanged);

            var lblPHRateNote = new System.Windows.Forms.Label();
            lblPHRateNote.Text = "e.g. 2.5 = 2.5% of monthly salary (employee share)";
            lblPHRateNote.Left = fx + fw + 10; lblPHRateNote.Top = 62; lblPHRateNote.AutoSize = true;
            lblPHRateNote.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Italic);
            lblPHRateNote.ForeColor = System.Drawing.Color.DimGray;

            var lblPHMin = new System.Windows.Forms.Label();
            lblPHMin.Text = "Minimum Contribution (₱):"; lblPHMin.Left = lx; lblPHMin.Top = 100;
            lblPHMin.Width = 180; lblPHMin.AutoSize = false;
            lblPHMin.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudPhilHealthMin.Left = fx; nudPhilHealthMin.Top = 98; nudPhilHealthMin.Width = fw;
            nudPhilHealthMin.Minimum = 0; nudPhilHealthMin.Maximum = 99999;
            nudPhilHealthMin.DecimalPlaces = 2; nudPhilHealthMin.Increment = 50;
            nudPhilHealthMin.ThousandsSeparator = true;
            nudPhilHealthMin.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblPHMax = new System.Windows.Forms.Label();
            lblPHMax.Text = "Maximum Contribution (₱):"; lblPHMax.Left = lx; lblPHMax.Top = 140;
            lblPHMax.Width = 180; lblPHMax.AutoSize = false;
            lblPHMax.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudPhilHealthMax.Left = fx; nudPhilHealthMax.Top = 138; nudPhilHealthMax.Width = fw;
            nudPhilHealthMax.Minimum = 0; nudPhilHealthMax.Maximum = 99999;
            nudPhilHealthMax.DecimalPlaces = 2; nudPhilHealthMax.Increment = 100;
            nudPhilHealthMax.ThousandsSeparator = true;
            nudPhilHealthMax.Font = new System.Drawing.Font("Segoe UI", 9f);

            lblPhilHealthPreview.Left = lx; lblPhilHealthPreview.Top = 185;
            lblPhilHealthPreview.Width = 400; lblPhilHealthPreview.AutoSize = false;
            lblPhilHealthPreview.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            lblPhilHealthPreview.ForeColor = System.Drawing.Color.FromArgb(0, 122, 204);

            btnPhilHealthSave.Text = "💾 Save PhilHealth Rate";
            btnPhilHealthSave.Left = fx; btnPhilHealthSave.Top = 220;
            btnPhilHealthSave.Width = 180; btnPhilHealthSave.Height = 32;
            btnPhilHealthSave.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnPhilHealthSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnPhilHealthSave.ForeColor = System.Drawing.Color.White;
            btnPhilHealthSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPhilHealthSave.FlatAppearance.BorderSize = 0;
            btnPhilHealthSave.Click += new System.EventHandler(this.btnPhilHealthSave_Click);

            tabPhilHealth.Controls.Add(lblPHYear); tabPhilHealth.Controls.Add(nudPhilHealthYear);
            tabPhilHealth.Controls.Add(lblPHRate); tabPhilHealth.Controls.Add(nudPhilHealthRate);
            tabPhilHealth.Controls.Add(lblPHRateNote);
            tabPhilHealth.Controls.Add(lblPHMin); tabPhilHealth.Controls.Add(nudPhilHealthMin);
            tabPhilHealth.Controls.Add(lblPHMax); tabPhilHealth.Controls.Add(nudPhilHealthMax);
            tabPhilHealth.Controls.Add(lblPhilHealthPreview);
            tabPhilHealth.Controls.Add(btnPhilHealthSave);

            // ════════════════════════════════════════════════════════════
            // PAG-IBIG TAB
            // ════════════════════════════════════════════════════════════
            var tabPagIBIG = new System.Windows.Forms.TabPage();
            tabPagIBIG.Text = "Pag-IBIG";
            tabPagIBIG.Padding = new System.Windows.Forms.Padding(5);

            var lblPIYear = new System.Windows.Forms.Label();
            lblPIYear.Text = "Effective Year:"; lblPIYear.Left = lx; lblPIYear.Top = 20;
            lblPIYear.Width = 180; lblPIYear.AutoSize = false;
            lblPIYear.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudPagIBIGYear.Left = fx; nudPagIBIGYear.Top = 18; nudPagIBIGYear.Width = fw;
            nudPagIBIGYear.Minimum = 2020; nudPagIBIGYear.Maximum = 2100;
            nudPagIBIGYear.DecimalPlaces = 0; nudPagIBIGYear.Font = new System.Drawing.Font("Segoe UI", 9f);

            var lblPIRate = new System.Windows.Forms.Label();
            lblPIRate.Text = "Employee Rate (%):"; lblPIRate.Left = lx; lblPIRate.Top = 60;
            lblPIRate.Width = 180; lblPIRate.AutoSize = false;
            lblPIRate.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudPagIBIGRate.Left = fx; nudPagIBIGRate.Top = 58; nudPagIBIGRate.Width = fw;
            nudPagIBIGRate.Minimum = 0; nudPagIBIGRate.Maximum = 10;
            nudPagIBIGRate.DecimalPlaces = 2; nudPagIBIGRate.Increment = new decimal(0.25);
            nudPagIBIGRate.Font = new System.Drawing.Font("Segoe UI", 9f);
            nudPagIBIGRate.ValueChanged += new System.EventHandler(this.nudPagIBIGRate_ValueChanged);

            var lblPIRateNote = new System.Windows.Forms.Label();
            lblPIRateNote.Text = "e.g. 2 = 2% of monthly salary";
            lblPIRateNote.Left = fx + fw + 10; lblPIRateNote.Top = 62; lblPIRateNote.AutoSize = true;
            lblPIRateNote.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Italic);
            lblPIRateNote.ForeColor = System.Drawing.Color.DimGray;

            var lblPIMax = new System.Windows.Forms.Label();
            lblPIMax.Text = "Maximum Contribution (₱):"; lblPIMax.Left = lx; lblPIMax.Top = 100;
            lblPIMax.Width = 180; lblPIMax.AutoSize = false;
            lblPIMax.Font = new System.Drawing.Font("Segoe UI", 9f);

            nudPagIBIGMax.Left = fx; nudPagIBIGMax.Top = 98; nudPagIBIGMax.Width = fw;
            nudPagIBIGMax.Minimum = 0; nudPagIBIGMax.Maximum = 99999;
            nudPagIBIGMax.DecimalPlaces = 2; nudPagIBIGMax.Increment = 100;
            nudPagIBIGMax.ThousandsSeparator = true;
            nudPagIBIGMax.Font = new System.Drawing.Font("Segoe UI", 9f);

            lblPagIBIGPreview.Left = lx; lblPagIBIGPreview.Top = 145;
            lblPagIBIGPreview.Width = 400; lblPagIBIGPreview.AutoSize = false;
            lblPagIBIGPreview.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            lblPagIBIGPreview.ForeColor = System.Drawing.Color.FromArgb(0, 122, 204);

            btnPagIBIGSave.Text = "💾 Save Pag-IBIG Rate";
            btnPagIBIGSave.Left = fx; btnPagIBIGSave.Top = 180;
            btnPagIBIGSave.Width = 180; btnPagIBIGSave.Height = 32;
            btnPagIBIGSave.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnPagIBIGSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnPagIBIGSave.ForeColor = System.Drawing.Color.White;
            btnPagIBIGSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPagIBIGSave.FlatAppearance.BorderSize = 0;
            btnPagIBIGSave.Click += new System.EventHandler(this.btnPagIBIGSave_Click);

            tabPagIBIG.Controls.Add(lblPIYear); tabPagIBIG.Controls.Add(nudPagIBIGYear);
            tabPagIBIG.Controls.Add(lblPIRate); tabPagIBIG.Controls.Add(nudPagIBIGRate);
            tabPagIBIG.Controls.Add(lblPIRateNote);
            tabPagIBIG.Controls.Add(lblPIMax); tabPagIBIG.Controls.Add(nudPagIBIGMax);
            tabPagIBIG.Controls.Add(lblPagIBIGPreview);
            tabPagIBIG.Controls.Add(btnPagIBIGSave);

            // ── Add tabs ──────────────────────────────────────────────────
            tabControl.TabPages.Add(tabSSS);
            tabControl.TabPages.Add(tabPhilHealth);
            tabControl.TabPages.Add(tabPagIBIG);

            // ── Close Button ──────────────────────────────────────────────
            btnClose.Text = "Close"; btnClose.Left = 650; btnClose.Top = 516;
            btnClose.Width = 95; btnClose.Height = 30;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnClose.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ── Add to Form ───────────────────────────────────────────────
            this.Controls.Add(pnlHeader);
            this.Controls.Add(tabControl);
            this.Controls.Add(btnClose);

            ((System.ComponentModel.ISupportInitialize)dgvSSS).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSSSYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGMax).EndInit();
            this.ResumeLayout(false);
        }

        // ── Control declarations ──────────────────────────────────────────
        private System.Windows.Forms.DataGridView dgvSSS;
        private System.Windows.Forms.NumericUpDown nudSSSYear;
        private System.Windows.Forms.NumericUpDown nudPhilHealthYear;
        private System.Windows.Forms.NumericUpDown nudPhilHealthRate;
        private System.Windows.Forms.NumericUpDown nudPhilHealthMin;
        private System.Windows.Forms.NumericUpDown nudPhilHealthMax;
        private System.Windows.Forms.NumericUpDown nudPagIBIGYear;
        private System.Windows.Forms.NumericUpDown nudPagIBIGRate;
        private System.Windows.Forms.NumericUpDown nudPagIBIGMax;
        private System.Windows.Forms.Label lblPhilHealthPreview;
        private System.Windows.Forms.Label lblPagIBIGPreview;
        private System.Windows.Forms.Button btnSSSSave;
        private System.Windows.Forms.Button btnSSSAddRow;
        private System.Windows.Forms.Button btnSSSDeleteRow;
        private System.Windows.Forms.Button btnPhilHealthSave;
        private System.Windows.Forms.Button btnPagIBIGSave;
        private System.Windows.Forms.Button btnClose;
    }
}