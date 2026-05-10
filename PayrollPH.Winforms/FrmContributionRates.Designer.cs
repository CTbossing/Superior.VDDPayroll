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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dgvSSS = new DataGridView();
            colMin = new DataGridViewTextBoxColumn();
            colMax = new DataGridViewTextBoxColumn();
            colMSC = new DataGridViewTextBoxColumn();
            colRate = new DataGridViewTextBoxColumn();
            colContrib = new DataGridViewTextBoxColumn();
            nudSSSYear = new NumericUpDown();
            nudPhilHealthYear = new NumericUpDown();
            nudPhilHealthRate = new NumericUpDown();
            nudPhilHealthMin = new NumericUpDown();
            nudPhilHealthMax = new NumericUpDown();
            nudPagIBIGYear = new NumericUpDown();
            nudPagIBIGRate = new NumericUpDown();
            nudPagIBIGMax = new NumericUpDown();
            lblPhilHealthPreview = new Label();
            lblPagIBIGPreview = new Label();
            btnSSSSave = new Button();
            btnSSSAddRow = new Button();
            btnSSSDeleteRow = new Button();
            btnPhilHealthSave = new Button();
            btnPagIBIGSave = new Button();
            btnClose = new Button();
            tabWithholdingTax = new TabPage();
            lblTaxNote = new Label();
            lblTaxYear = new Label();
            nudTaxYear = new NumericUpDown();
            btnSaveTax = new Button();
            btnResetTax = new Button();
            dgvTax = new DataGridView();
            colTaxMin = new DataGridViewTextBoxColumn();
            colTaxMax = new DataGridViewTextBoxColumn();
            colTaxBase = new DataGridViewTextBoxColumn();
            colTaxRate = new DataGridViewTextBoxColumn();
            pnlHeader = new Panel();
            lblHeader = new Label();
            tabControl = new TabControl();
            tabSSS = new TabPage();
            lblSSSYear = new Label();
            lblSSSNote = new Label();
            tabPhilHealth = new TabPage();
            lblPHYear = new Label();
            lblPHRate = new Label();
            lblPHRateNote = new Label();
            lblPHMin = new Label();
            lblPHMax = new Label();
            tabPagIBIG = new TabPage();
            lblPIYear = new Label();
            lblPIRate = new Label();
            lblPIRateNote = new Label();
            lblPIMax = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSSS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSSSYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGMax).BeginInit();
            tabWithholdingTax.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTaxYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTax).BeginInit();
            pnlHeader.SuspendLayout();
            tabControl.SuspendLayout();
            tabSSS.SuspendLayout();
            tabPhilHealth.SuspendLayout();
            tabPagIBIG.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSSS
            // 
            dgvSSS.AllowUserToAddRows = false;
            dgvSSS.AllowUserToDeleteRows = false;
            dgvSSS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSSS.BackgroundColor = Color.White;
            dgvSSS.ColumnHeadersHeight = 34;
            dgvSSS.Columns.AddRange(new DataGridViewColumn[] { colMin, colMax, colMSC, colRate, colContrib });
            dgvSSS.Font = new Font("Segoe UI", 9F);
            dgvSSS.Location = new Point(5, 36);
            dgvSSS.MultiSelect = false;
            dgvSSS.Name = "dgvSSS";
            dgvSSS.RowHeadersVisible = false;
            dgvSSS.RowHeadersWidth = 62;
            dgvSSS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSSS.Size = new Size(795, 300);
            dgvSSS.TabIndex = 3;
            // 
            // colMin
            // 
            colMin.HeaderText = "Min Salary (₱)";
            colMin.MinimumWidth = 8;
            colMin.Name = "colMin";
            // 
            // colMax
            // 
            colMax.HeaderText = "Max Salary (₱)";
            colMax.MinimumWidth = 8;
            colMax.Name = "colMax";
            // 
            // colMSC
            // 
            colMSC.HeaderText = "MSC (₱)";
            colMSC.MinimumWidth = 8;
            colMSC.Name = "colMSC";
            // 
            // colRate
            // 
            colRate.HeaderText = "Employee Rate (%)";
            colRate.MinimumWidth = 8;
            colRate.Name = "colRate";
            // 
            // colContrib
            // 
            colContrib.HeaderText = "Contribution (₱)";
            colContrib.MinimumWidth = 8;
            colContrib.Name = "colContrib";
            colContrib.ReadOnly = true;
            // 
            // nudSSSYear
            // 
            nudSSSYear.Font = new Font("Segoe UI", 9F);
            nudSSSYear.Location = new Point(132, 3);
            nudSSSYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudSSSYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudSSSYear.Name = "nudSSSYear";
            nudSSSYear.Size = new Size(104, 31);
            nudSSSYear.TabIndex = 1;
            nudSSSYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            nudSSSYear.ValueChanged += nudSSSYear_ValueChanged;
            // 
            // nudPhilHealthYear
            // 
            nudPhilHealthYear.Font = new Font("Segoe UI", 9F);
            nudPhilHealthYear.Location = new Point(220, 18);
            nudPhilHealthYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudPhilHealthYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudPhilHealthYear.Name = "nudPhilHealthYear";
            nudPhilHealthYear.Size = new Size(150, 31);
            nudPhilHealthYear.TabIndex = 1;
            nudPhilHealthYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // nudPhilHealthRate
            // 
            nudPhilHealthRate.DecimalPlaces = 2;
            nudPhilHealthRate.Font = new Font("Segoe UI", 9F);
            nudPhilHealthRate.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudPhilHealthRate.Location = new Point(220, 58);
            nudPhilHealthRate.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPhilHealthRate.Name = "nudPhilHealthRate";
            nudPhilHealthRate.Size = new Size(150, 31);
            nudPhilHealthRate.TabIndex = 3;
            nudPhilHealthRate.ValueChanged += nudPhilHealthRate_ValueChanged;
            // 
            // nudPhilHealthMin
            // 
            nudPhilHealthMin.DecimalPlaces = 2;
            nudPhilHealthMin.Font = new Font("Segoe UI", 9F);
            nudPhilHealthMin.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudPhilHealthMin.Location = new Point(220, 98);
            nudPhilHealthMin.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPhilHealthMin.Name = "nudPhilHealthMin";
            nudPhilHealthMin.Size = new Size(150, 31);
            nudPhilHealthMin.TabIndex = 6;
            nudPhilHealthMin.ThousandsSeparator = true;
            // 
            // nudPhilHealthMax
            // 
            nudPhilHealthMax.DecimalPlaces = 2;
            nudPhilHealthMax.Font = new Font("Segoe UI", 9F);
            nudPhilHealthMax.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudPhilHealthMax.Location = new Point(220, 138);
            nudPhilHealthMax.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPhilHealthMax.Name = "nudPhilHealthMax";
            nudPhilHealthMax.Size = new Size(150, 31);
            nudPhilHealthMax.TabIndex = 8;
            nudPhilHealthMax.ThousandsSeparator = true;
            // 
            // nudPagIBIGYear
            // 
            nudPagIBIGYear.Font = new Font("Segoe UI", 9F);
            nudPagIBIGYear.Location = new Point(220, 18);
            nudPagIBIGYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudPagIBIGYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudPagIBIGYear.Name = "nudPagIBIGYear";
            nudPagIBIGYear.Size = new Size(150, 31);
            nudPagIBIGYear.TabIndex = 1;
            nudPagIBIGYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // nudPagIBIGRate
            // 
            nudPagIBIGRate.DecimalPlaces = 2;
            nudPagIBIGRate.Font = new Font("Segoe UI", 9F);
            nudPagIBIGRate.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudPagIBIGRate.Location = new Point(220, 58);
            nudPagIBIGRate.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPagIBIGRate.Name = "nudPagIBIGRate";
            nudPagIBIGRate.Size = new Size(150, 31);
            nudPagIBIGRate.TabIndex = 3;
            nudPagIBIGRate.ValueChanged += nudPagIBIGRate_ValueChanged;
            // 
            // nudPagIBIGMax
            // 
            nudPagIBIGMax.DecimalPlaces = 2;
            nudPagIBIGMax.Font = new Font("Segoe UI", 9F);
            nudPagIBIGMax.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudPagIBIGMax.Location = new Point(220, 98);
            nudPagIBIGMax.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPagIBIGMax.Name = "nudPagIBIGMax";
            nudPagIBIGMax.Size = new Size(150, 31);
            nudPagIBIGMax.TabIndex = 6;
            nudPagIBIGMax.ThousandsSeparator = true;
            // 
            // lblPhilHealthPreview
            // 
            lblPhilHealthPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhilHealthPreview.ForeColor = Color.FromArgb(0, 122, 204);
            lblPhilHealthPreview.Location = new Point(20, 185);
            lblPhilHealthPreview.Name = "lblPhilHealthPreview";
            lblPhilHealthPreview.Size = new Size(400, 23);
            lblPhilHealthPreview.TabIndex = 9;
            // 
            // lblPagIBIGPreview
            // 
            lblPagIBIGPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPagIBIGPreview.ForeColor = Color.FromArgb(0, 122, 204);
            lblPagIBIGPreview.Location = new Point(20, 145);
            lblPagIBIGPreview.Name = "lblPagIBIGPreview";
            lblPagIBIGPreview.Size = new Size(400, 23);
            lblPagIBIGPreview.TabIndex = 7;
            // 
            // btnSSSSave
            // 
            btnSSSSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSSSSave.FlatAppearance.BorderSize = 0;
            btnSSSSave.FlatStyle = FlatStyle.Flat;
            btnSSSSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSSSSave.ForeColor = Color.White;
            btnSSSSave.Location = new Point(640, 343);
            btnSSSSave.Name = "btnSSSSave";
            btnSSSSave.Size = new Size(155, 35);
            btnSSSSave.TabIndex = 6;
            btnSSSSave.Text = "💾 Save SSS Brackets";
            btnSSSSave.UseVisualStyleBackColor = false;
            btnSSSSave.Click += btnSSSSave_Click;
            // 
            // btnSSSAddRow
            // 
            btnSSSAddRow.BackColor = Color.FromArgb(0, 122, 204);
            btnSSSAddRow.FlatAppearance.BorderSize = 0;
            btnSSSAddRow.FlatStyle = FlatStyle.Flat;
            btnSSSAddRow.Font = new Font("Segoe UI", 9F);
            btnSSSAddRow.ForeColor = Color.White;
            btnSSSAddRow.Location = new Point(5, 343);
            btnSSSAddRow.Name = "btnSSSAddRow";
            btnSSSAddRow.Size = new Size(100, 35);
            btnSSSAddRow.TabIndex = 4;
            btnSSSAddRow.Text = "+ Add Row";
            btnSSSAddRow.UseVisualStyleBackColor = false;
            btnSSSAddRow.Click += btnSSSAddRow_Click;
            // 
            // btnSSSDeleteRow
            // 
            btnSSSDeleteRow.BackColor = Color.FromArgb(220, 53, 69);
            btnSSSDeleteRow.FlatAppearance.BorderSize = 0;
            btnSSSDeleteRow.FlatStyle = FlatStyle.Flat;
            btnSSSDeleteRow.Font = new Font("Segoe UI", 9F);
            btnSSSDeleteRow.ForeColor = Color.White;
            btnSSSDeleteRow.Location = new Point(112, 343);
            btnSSSDeleteRow.Name = "btnSSSDeleteRow";
            btnSSSDeleteRow.Size = new Size(100, 35);
            btnSSSDeleteRow.TabIndex = 5;
            btnSSSDeleteRow.Text = "- Delete Row";
            btnSSSDeleteRow.UseVisualStyleBackColor = false;
            btnSSSDeleteRow.Click += btnSSSDeleteRow_Click;
            // 
            // btnPhilHealthSave
            // 
            btnPhilHealthSave.BackColor = Color.FromArgb(40, 167, 69);
            btnPhilHealthSave.FlatAppearance.BorderSize = 0;
            btnPhilHealthSave.FlatStyle = FlatStyle.Flat;
            btnPhilHealthSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPhilHealthSave.ForeColor = Color.White;
            btnPhilHealthSave.Location = new Point(220, 220);
            btnPhilHealthSave.Name = "btnPhilHealthSave";
            btnPhilHealthSave.Size = new Size(180, 32);
            btnPhilHealthSave.TabIndex = 10;
            btnPhilHealthSave.Text = "💾 Save PhilHealth Rate";
            btnPhilHealthSave.UseVisualStyleBackColor = false;
            btnPhilHealthSave.Click += btnPhilHealthSave_Click;
            // 
            // btnPagIBIGSave
            // 
            btnPagIBIGSave.BackColor = Color.FromArgb(40, 167, 69);
            btnPagIBIGSave.FlatAppearance.BorderSize = 0;
            btnPagIBIGSave.FlatStyle = FlatStyle.Flat;
            btnPagIBIGSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPagIBIGSave.ForeColor = Color.White;
            btnPagIBIGSave.Location = new Point(220, 180);
            btnPagIBIGSave.Name = "btnPagIBIGSave";
            btnPagIBIGSave.Size = new Size(180, 32);
            btnPagIBIGSave.TabIndex = 8;
            btnPagIBIGSave.Text = "💾 Save Pag-IBIG Rate";
            btnPagIBIGSave.UseVisualStyleBackColor = false;
            btnPagIBIGSave.Click += btnPagIBIGSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(220, 53, 69);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(654, 510);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(155, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // tabWithholdingTax
            // 
            tabWithholdingTax.Controls.Add(lblTaxNote);
            tabWithholdingTax.Controls.Add(lblTaxYear);
            tabWithholdingTax.Controls.Add(nudTaxYear);
            tabWithholdingTax.Controls.Add(btnSaveTax);
            tabWithholdingTax.Controls.Add(btnResetTax);
            tabWithholdingTax.Controls.Add(dgvTax);
            tabWithholdingTax.Location = new Point(4, 34);
            tabWithholdingTax.Name = "tabWithholdingTax";
            tabWithholdingTax.Padding = new Padding(5);
            tabWithholdingTax.Size = new Size(808, 412);
            tabWithholdingTax.TabIndex = 3;
            tabWithholdingTax.Text = "Withholding Tax";
            // 
            // lblTaxNote
            // 
            lblTaxNote.AutoSize = true;
            lblTaxNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblTaxNote.ForeColor = Color.DimGray;
            lblTaxNote.Location = new Point(5, 8);
            lblTaxNote.Name = "lblTaxNote";
            lblTaxNote.Size = new Size(746, 23);
            lblTaxNote.TabIndex = 0;
            lblTaxNote.Text = "BIR TRAIN Law (RA 10963) — Editable annual brackets. Changes apply on next payroll computation.";
            // 
            // lblTaxYear
            // 
            lblTaxYear.AutoSize = true;
            lblTaxYear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTaxYear.Location = new Point(5, 40);
            lblTaxYear.Name = "lblTaxYear";
            lblTaxYear.Size = new Size(138, 25);
            lblTaxYear.TabIndex = 1;
            lblTaxYear.Text = "Effective Year :";
            // 
            // nudTaxYear
            // 
            nudTaxYear.Font = new Font("Segoe UI", 9F);
            nudTaxYear.Location = new Point(150, 38);
            nudTaxYear.Maximum = new decimal(new int[] { 2099, 0, 0, 0 });
            nudTaxYear.Minimum = new decimal(new int[] { 2023, 0, 0, 0 });
            nudTaxYear.Name = "nudTaxYear";
            nudTaxYear.Size = new Size(80, 31);
            nudTaxYear.TabIndex = 1;
            nudTaxYear.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            nudTaxYear.ValueChanged += nudTaxYear_ValueChanged;
            // 
            // btnSaveTax
            // 
            btnSaveTax.BackColor = Color.FromArgb(40, 167, 69);
            btnSaveTax.FlatAppearance.BorderSize = 0;
            btnSaveTax.FlatStyle = FlatStyle.Flat;
            btnSaveTax.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveTax.ForeColor = Color.White;
            btnSaveTax.Location = new Point(600, 36);
            btnSaveTax.Name = "btnSaveTax";
            btnSaveTax.Size = new Size(100, 33);
            btnSaveTax.TabIndex = 2;
            btnSaveTax.Text = "Save Brackets";
            btnSaveTax.UseVisualStyleBackColor = false;
            btnSaveTax.Click += btnSaveTax_Click;
            // 
            // btnResetTax
            // 
            btnResetTax.BackColor = Color.FromArgb(108, 117, 125);
            btnResetTax.FlatAppearance.BorderSize = 0;
            btnResetTax.FlatStyle = FlatStyle.Flat;
            btnResetTax.Font = new Font("Segoe UI", 9F);
            btnResetTax.ForeColor = Color.White;
            btnResetTax.Location = new Point(706, 36);
            btnResetTax.Name = "btnResetTax";
            btnResetTax.Size = new Size(95, 33);
            btnResetTax.TabIndex = 2;
            btnResetTax.Text = "Reset Default";
            btnResetTax.UseVisualStyleBackColor = false;
            btnResetTax.Click += btnResetTax_Click;
            // 
            // dgvTax
            // 
            dgvTax.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTax.BackgroundColor = Color.White;
            dgvTax.ColumnHeadersHeight = 34;
            dgvTax.Columns.AddRange(new DataGridViewColumn[] { colTaxMin, colTaxMax, colTaxBase, colTaxRate });
            dgvTax.Font = new Font("Segoe UI", 9F);
            dgvTax.Location = new Point(5, 85);
            dgvTax.Name = "dgvTax";
            dgvTax.RowHeadersVisible = false;
            dgvTax.RowHeadersWidth = 62;
            dgvTax.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTax.Size = new Size(795, 276);
            dgvTax.TabIndex = 3;
            // 
            // colTaxMin
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxMin.DefaultCellStyle = dataGridViewCellStyle1;
            colTaxMin.FillWeight = 80F;
            colTaxMin.HeaderText = "Annual Income From (₱)";
            colTaxMin.MinimumWidth = 8;
            colTaxMin.Name = "colTaxMin";
            // 
            // colTaxMax
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxMax.DefaultCellStyle = dataGridViewCellStyle2;
            colTaxMax.HeaderText = "Annual Income To (₱)  (0 = No Limit)";
            colTaxMax.MinimumWidth = 8;
            colTaxMax.Name = "colTaxMax";
            // 
            // colTaxBase
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxBase.DefaultCellStyle = dataGridViewCellStyle3;
            colTaxBase.FillWeight = 80F;
            colTaxBase.HeaderText = "Base Tax (₱)";
            colTaxBase.MinimumWidth = 8;
            colTaxBase.Name = "colTaxBase";
            // 
            // colTaxRate
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxRate.DefaultCellStyle = dataGridViewCellStyle4;
            colTaxRate.FillWeight = 50F;
            colTaxRate.HeaderText = "Rate (%)";
            colTaxRate.MinimumWidth = 8;
            colTaxRate.Name = "colTaxRate";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(839, 50);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(16, 10);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(414, 36);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Contribution Rates Management";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabSSS);
            tabControl.Controls.Add(tabPhilHealth);
            tabControl.Controls.Add(tabPagIBIG);
            tabControl.Controls.Add(tabWithholdingTax);
            tabControl.Font = new Font("Segoe UI", 9F);
            tabControl.Location = new Point(10, 58);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(816, 450);
            tabControl.TabIndex = 1;
            // 
            // tabSSS
            // 
            tabSSS.Controls.Add(lblSSSYear);
            tabSSS.Controls.Add(nudSSSYear);
            tabSSS.Controls.Add(lblSSSNote);
            tabSSS.Controls.Add(dgvSSS);
            tabSSS.Controls.Add(btnSSSAddRow);
            tabSSS.Controls.Add(btnSSSDeleteRow);
            tabSSS.Controls.Add(btnSSSSave);
            tabSSS.Location = new Point(4, 34);
            tabSSS.Name = "tabSSS";
            tabSSS.Padding = new Padding(5);
            tabSSS.Size = new Size(808, 412);
            tabSSS.TabIndex = 0;
            tabSSS.Text = "SSS";
            // 
            // lblSSSYear
            // 
            lblSSSYear.AutoSize = true;
            lblSSSYear.Font = new Font("Segoe UI", 9F);
            lblSSSYear.Location = new Point(5, 10);
            lblSSSYear.Name = "lblSSSYear";
            lblSSSYear.Size = new Size(119, 25);
            lblSSSYear.TabIndex = 0;
            lblSSSYear.Text = "Effective Year:";
            // 
            // lblSSSNote
            // 
            lblSSSNote.AutoSize = true;
            lblSSSNote.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblSSSNote.ForeColor = Color.DimGray;
            lblSSSNote.Location = new Point(347, 8);
            lblSSSNote.Name = "lblSSSNote";
            lblSSSNote.Size = new Size(461, 21);
            lblSSSNote.TabIndex = 2;
            lblSSSNote.Text = "Employee Rate (%) is applied to MSC. Contribution = MSC × Rate.";
            // 
            // tabPhilHealth
            // 
            tabPhilHealth.Controls.Add(lblPHYear);
            tabPhilHealth.Controls.Add(nudPhilHealthYear);
            tabPhilHealth.Controls.Add(lblPHRate);
            tabPhilHealth.Controls.Add(nudPhilHealthRate);
            tabPhilHealth.Controls.Add(lblPHRateNote);
            tabPhilHealth.Controls.Add(lblPHMin);
            tabPhilHealth.Controls.Add(nudPhilHealthMin);
            tabPhilHealth.Controls.Add(lblPHMax);
            tabPhilHealth.Controls.Add(nudPhilHealthMax);
            tabPhilHealth.Controls.Add(lblPhilHealthPreview);
            tabPhilHealth.Controls.Add(btnPhilHealthSave);
            tabPhilHealth.Location = new Point(4, 34);
            tabPhilHealth.Name = "tabPhilHealth";
            tabPhilHealth.Padding = new Padding(5);
            tabPhilHealth.Size = new Size(808, 412);
            tabPhilHealth.TabIndex = 1;
            tabPhilHealth.Text = "PhilHealth";
            // 
            // lblPHYear
            // 
            lblPHYear.Font = new Font("Segoe UI", 9F);
            lblPHYear.Location = new Point(20, 20);
            lblPHYear.Name = "lblPHYear";
            lblPHYear.Size = new Size(180, 23);
            lblPHYear.TabIndex = 0;
            lblPHYear.Text = "Effective Year:";
            // 
            // lblPHRate
            // 
            lblPHRate.Font = new Font("Segoe UI", 9F);
            lblPHRate.Location = new Point(20, 60);
            lblPHRate.Name = "lblPHRate";
            lblPHRate.Size = new Size(180, 23);
            lblPHRate.TabIndex = 2;
            lblPHRate.Text = "Employee Rate (%):";
            // 
            // lblPHRateNote
            // 
            lblPHRateNote.AutoSize = true;
            lblPHRateNote.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblPHRateNote.ForeColor = Color.DimGray;
            lblPHRateNote.Location = new Point(393, 68);
            lblPHRateNote.Name = "lblPHRateNote";
            lblPHRateNote.Size = new Size(361, 21);
            lblPHRateNote.TabIndex = 4;
            lblPHRateNote.Text = "e.g. 2.5 = 2.5% of monthly salary (employee share)";
            // 
            // lblPHMin
            // 
            lblPHMin.Font = new Font("Segoe UI", 9F);
            lblPHMin.Location = new Point(20, 100);
            lblPHMin.Name = "lblPHMin";
            lblPHMin.Size = new Size(180, 23);
            lblPHMin.TabIndex = 5;
            lblPHMin.Text = "Minimum Contribution (₱):";
            // 
            // lblPHMax
            // 
            lblPHMax.Font = new Font("Segoe UI", 9F);
            lblPHMax.Location = new Point(20, 140);
            lblPHMax.Name = "lblPHMax";
            lblPHMax.Size = new Size(180, 23);
            lblPHMax.TabIndex = 7;
            lblPHMax.Text = "Maximum Contribution (₱):";
            // 
            // tabPagIBIG
            // 
            tabPagIBIG.Controls.Add(lblPIYear);
            tabPagIBIG.Controls.Add(nudPagIBIGYear);
            tabPagIBIG.Controls.Add(lblPIRate);
            tabPagIBIG.Controls.Add(nudPagIBIGRate);
            tabPagIBIG.Controls.Add(lblPIRateNote);
            tabPagIBIG.Controls.Add(lblPIMax);
            tabPagIBIG.Controls.Add(nudPagIBIGMax);
            tabPagIBIG.Controls.Add(lblPagIBIGPreview);
            tabPagIBIG.Controls.Add(btnPagIBIGSave);
            tabPagIBIG.Location = new Point(4, 34);
            tabPagIBIG.Name = "tabPagIBIG";
            tabPagIBIG.Padding = new Padding(5);
            tabPagIBIG.Size = new Size(808, 412);
            tabPagIBIG.TabIndex = 2;
            tabPagIBIG.Text = "Pag-IBIG";
            // 
            // lblPIYear
            // 
            lblPIYear.Font = new Font("Segoe UI", 9F);
            lblPIYear.Location = new Point(20, 20);
            lblPIYear.Name = "lblPIYear";
            lblPIYear.Size = new Size(180, 23);
            lblPIYear.TabIndex = 0;
            lblPIYear.Text = "Effective Year:";
            // 
            // lblPIRate
            // 
            lblPIRate.Font = new Font("Segoe UI", 9F);
            lblPIRate.Location = new Point(20, 60);
            lblPIRate.Name = "lblPIRate";
            lblPIRate.Size = new Size(180, 23);
            lblPIRate.TabIndex = 2;
            lblPIRate.Text = "Employee Rate (%):";
            // 
            // lblPIRateNote
            // 
            lblPIRateNote.AutoSize = true;
            lblPIRateNote.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblPIRateNote.ForeColor = Color.DimGray;
            lblPIRateNote.Location = new Point(376, 63);
            lblPIRateNote.Name = "lblPIRateNote";
            lblPIRateNote.Size = new Size(213, 21);
            lblPIRateNote.TabIndex = 4;
            lblPIRateNote.Text = "e.g. 2 = 2% of monthly salary";
            // 
            // lblPIMax
            // 
            lblPIMax.Font = new Font("Segoe UI", 9F);
            lblPIMax.Location = new Point(20, 100);
            lblPIMax.Name = "lblPIMax";
            lblPIMax.Size = new Size(180, 23);
            lblPIMax.TabIndex = 5;
            lblPIMax.Text = "Maximum Contribution (₱):";
            // 
            // FrmContributionRates
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 560);
            Controls.Add(pnlHeader);
            Controls.Add(tabControl);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmContributionRates";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Contribution Rates Management";
            ((System.ComponentModel.ISupportInitialize)dgvSSS).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSSSYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPhilHealthMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPagIBIGMax).EndInit();
            tabWithholdingTax.ResumeLayout(false);
            tabWithholdingTax.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTaxYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTax).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabControl.ResumeLayout(false);
            tabSSS.ResumeLayout(false);
            tabSSS.PerformLayout();
            tabPhilHealth.ResumeLayout(false);
            tabPhilHealth.PerformLayout();
            tabPagIBIG.ResumeLayout(false);
            tabPagIBIG.PerformLayout();
            ResumeLayout(false);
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
        private DataGridViewTextBoxColumn colMin;
        private DataGridViewTextBoxColumn colMax;
        private DataGridViewTextBoxColumn colMSC;
        private DataGridViewTextBoxColumn colRate;
        private DataGridViewTextBoxColumn colContrib;
        private Panel pnlHeader;
        private TabPage tabWithholdingTax;
        private System.Windows.Forms.DataGridView dgvTax;
        private DataGridViewTextBoxColumn colTaxMin, colTaxMax, colTaxBase, colTaxRate;
        private Label lblTaxYear; private NumericUpDown nudTaxYear;
        private Button btnSaveTax, btnResetTax;
        private Label lblTaxNote;
        private Label lblHeader;
        private TabControl tabControl;
        private TabPage tabSSS;
        private Label lblSSSYear;
        private Label lblSSSNote;
        private TabPage tabPhilHealth;
        private Label lblPHYear;
        private Label lblPHRate;
        private Label lblPHRateNote;
        private Label lblPHMin;
        private Label lblPHMax;
        private TabPage tabPagIBIG;
        private Label lblPIYear;
        private Label lblPIRate;
        private Label lblPIRateNote;
        private Label lblPIMax;
    }
}