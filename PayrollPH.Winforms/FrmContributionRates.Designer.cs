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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            nudSSSYear = new NumericUpDown();
            nudSSSRate = new NumericUpDown();
            lblSSSRateNote = new Label();
            lblSSSPreview = new Label();
            lblSSSRateLbl = new Label();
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
            lblSSSNote = new Label();
            ((System.ComponentModel.ISupportInitialize)nudSSSYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSSSRate).BeginInit();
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
            // nudSSSYear
            // 
            nudSSSYear.Font = new Font("Segoe UI", 9F);
            nudSSSYear.Location = new Point(154, 11);
            nudSSSYear.Margin = new Padding(2, 2, 2, 2);
            nudSSSYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudSSSYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudSSSYear.Name = "nudSSSYear";
            nudSSSYear.Size = new Size(105, 23);
            nudSSSYear.TabIndex = 1;
            nudSSSYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            nudSSSYear.ValueChanged += nudSSSYear_ValueChanged;
            // 
            // nudSSSRate
            // 
            nudSSSRate.DecimalPlaces = 2;
            nudSSSRate.Font = new Font("Segoe UI", 9F);
            nudSSSRate.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudSSSRate.Location = new Point(154, 35);
            nudSSSRate.Margin = new Padding(2, 2, 2, 2);
            nudSSSRate.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudSSSRate.Name = "nudSSSRate";
            nudSSSRate.Size = new Size(105, 23);
            nudSSSRate.TabIndex = 3;
            nudSSSRate.ValueChanged += nudSSSRate_ValueChanged;
            // 
            // lblSSSRateNote
            // 
            lblSSSRateNote.AutoSize = true;
            lblSSSRateNote.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblSSSRateNote.ForeColor = Color.DimGray;
            lblSSSRateNote.Location = new Point(266, 38);
            lblSSSRateNote.Margin = new Padding(2, 0, 2, 0);
            lblSSSRateNote.Name = "lblSSSRateNote";
            lblSSSRateNote.Size = new Size(79, 13);
            lblSSSRateNote.TabIndex = 4;
            lblSSSRateNote.Text = "e.g. 5.00 for 5%";
            // 
            // lblSSSPreview
            // 
            lblSSSPreview.AutoSize = true;
            lblSSSPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSSSPreview.ForeColor = Color.FromArgb(0, 122, 204);
            lblSSSPreview.Location = new Point(14, 72);
            lblSSSPreview.Margin = new Padding(2, 0, 2, 0);
            lblSSSPreview.Name = "lblSSSPreview";
            lblSSSPreview.Size = new Size(177, 15);
            lblSSSPreview.TabIndex = 5;
            lblSSSPreview.Text = "Sample (₱30,000 salary): ₱0.00";
            // 
            // lblSSSRateLbl
            // 
            lblSSSRateLbl.AutoSize = true;
            lblSSSRateLbl.Font = new Font("Segoe UI", 9F);
            lblSSSRateLbl.Location = new Point(14, 37);
            lblSSSRateLbl.Margin = new Padding(2, 0, 2, 0);
            lblSSSRateLbl.Name = "lblSSSRateLbl";
            lblSSSRateLbl.Size = new Size(112, 15);
            lblSSSRateLbl.TabIndex = 2;
            lblSSSRateLbl.Text = "Employee Rate (%) :";
            // 
            // nudPhilHealthYear
            // 
            nudPhilHealthYear.Font = new Font("Segoe UI", 9F);
            nudPhilHealthYear.Location = new Point(154, 11);
            nudPhilHealthYear.Margin = new Padding(2, 2, 2, 2);
            nudPhilHealthYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudPhilHealthYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudPhilHealthYear.Name = "nudPhilHealthYear";
            nudPhilHealthYear.Size = new Size(105, 23);
            nudPhilHealthYear.TabIndex = 1;
            nudPhilHealthYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // nudPhilHealthRate
            // 
            nudPhilHealthRate.DecimalPlaces = 2;
            nudPhilHealthRate.Font = new Font("Segoe UI", 9F);
            nudPhilHealthRate.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudPhilHealthRate.Location = new Point(154, 35);
            nudPhilHealthRate.Margin = new Padding(2, 2, 2, 2);
            nudPhilHealthRate.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPhilHealthRate.Name = "nudPhilHealthRate";
            nudPhilHealthRate.Size = new Size(105, 23);
            nudPhilHealthRate.TabIndex = 3;
            nudPhilHealthRate.ValueChanged += nudPhilHealthRate_ValueChanged;
            // 
            // nudPhilHealthMin
            // 
            nudPhilHealthMin.DecimalPlaces = 2;
            nudPhilHealthMin.Font = new Font("Segoe UI", 9F);
            nudPhilHealthMin.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudPhilHealthMin.Location = new Point(154, 59);
            nudPhilHealthMin.Margin = new Padding(2, 2, 2, 2);
            nudPhilHealthMin.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPhilHealthMin.Name = "nudPhilHealthMin";
            nudPhilHealthMin.Size = new Size(105, 23);
            nudPhilHealthMin.TabIndex = 6;
            nudPhilHealthMin.ThousandsSeparator = true;
            // 
            // nudPhilHealthMax
            // 
            nudPhilHealthMax.DecimalPlaces = 2;
            nudPhilHealthMax.Font = new Font("Segoe UI", 9F);
            nudPhilHealthMax.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudPhilHealthMax.Location = new Point(154, 83);
            nudPhilHealthMax.Margin = new Padding(2, 2, 2, 2);
            nudPhilHealthMax.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPhilHealthMax.Name = "nudPhilHealthMax";
            nudPhilHealthMax.Size = new Size(105, 23);
            nudPhilHealthMax.TabIndex = 8;
            nudPhilHealthMax.ThousandsSeparator = true;
            // 
            // nudPagIBIGYear
            // 
            nudPagIBIGYear.Font = new Font("Segoe UI", 9F);
            nudPagIBIGYear.Location = new Point(154, 11);
            nudPagIBIGYear.Margin = new Padding(2, 2, 2, 2);
            nudPagIBIGYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudPagIBIGYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudPagIBIGYear.Name = "nudPagIBIGYear";
            nudPagIBIGYear.Size = new Size(105, 23);
            nudPagIBIGYear.TabIndex = 1;
            nudPagIBIGYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // nudPagIBIGRate
            // 
            nudPagIBIGRate.DecimalPlaces = 2;
            nudPagIBIGRate.Font = new Font("Segoe UI", 9F);
            nudPagIBIGRate.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudPagIBIGRate.Location = new Point(154, 35);
            nudPagIBIGRate.Margin = new Padding(2, 2, 2, 2);
            nudPagIBIGRate.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPagIBIGRate.Name = "nudPagIBIGRate";
            nudPagIBIGRate.Size = new Size(105, 23);
            nudPagIBIGRate.TabIndex = 3;
            nudPagIBIGRate.ValueChanged += nudPagIBIGRate_ValueChanged;
            // 
            // nudPagIBIGMax
            // 
            nudPagIBIGMax.DecimalPlaces = 2;
            nudPagIBIGMax.Font = new Font("Segoe UI", 9F);
            nudPagIBIGMax.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudPagIBIGMax.Location = new Point(154, 59);
            nudPagIBIGMax.Margin = new Padding(2, 2, 2, 2);
            nudPagIBIGMax.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPagIBIGMax.Name = "nudPagIBIGMax";
            nudPagIBIGMax.Size = new Size(105, 23);
            nudPagIBIGMax.TabIndex = 6;
            nudPagIBIGMax.ThousandsSeparator = true;
            // 
            // lblPhilHealthPreview
            // 
            lblPhilHealthPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhilHealthPreview.ForeColor = Color.FromArgb(0, 122, 204);
            lblPhilHealthPreview.Location = new Point(14, 111);
            lblPhilHealthPreview.Margin = new Padding(2, 0, 2, 0);
            lblPhilHealthPreview.Name = "lblPhilHealthPreview";
            lblPhilHealthPreview.Size = new Size(280, 14);
            lblPhilHealthPreview.TabIndex = 9;
            // 
            // lblPagIBIGPreview
            // 
            lblPagIBIGPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPagIBIGPreview.ForeColor = Color.FromArgb(0, 122, 204);
            lblPagIBIGPreview.Location = new Point(14, 87);
            lblPagIBIGPreview.Margin = new Padding(2, 0, 2, 0);
            lblPagIBIGPreview.Name = "lblPagIBIGPreview";
            lblPagIBIGPreview.Size = new Size(280, 14);
            lblPagIBIGPreview.TabIndex = 7;
            // 
            // btnSSSSave
            // 
            btnSSSSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSSSSave.FlatAppearance.BorderSize = 0;
            btnSSSSave.FlatStyle = FlatStyle.Flat;
            btnSSSSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSSSSave.ForeColor = Color.White;
            btnSSSSave.Location = new Point(154, 108);
            btnSSSSave.Margin = new Padding(2, 2, 2, 2);
            btnSSSSave.Name = "btnSSSSave";
            btnSSSSave.Size = new Size(126, 24);
            btnSSSSave.TabIndex = 6;
            btnSSSSave.Text = "💾 Save SSS Rate";
            btnSSSSave.UseVisualStyleBackColor = false;
            btnSSSSave.Click += btnSSSSave_Click;
            // 
            // btnPhilHealthSave
            // 
            btnPhilHealthSave.BackColor = Color.FromArgb(40, 167, 69);
            btnPhilHealthSave.FlatAppearance.BorderSize = 0;
            btnPhilHealthSave.FlatStyle = FlatStyle.Flat;
            btnPhilHealthSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPhilHealthSave.ForeColor = Color.White;
            btnPhilHealthSave.Location = new Point(154, 132);
            btnPhilHealthSave.Margin = new Padding(2, 2, 2, 2);
            btnPhilHealthSave.Name = "btnPhilHealthSave";
            btnPhilHealthSave.Size = new Size(126, 26);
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
            btnPagIBIGSave.Location = new Point(154, 108);
            btnPagIBIGSave.Margin = new Padding(2, 2, 2, 2);
            btnPagIBIGSave.Name = "btnPagIBIGSave";
            btnPagIBIGSave.Size = new Size(126, 26);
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
            btnClose.Location = new Point(458, 306);
            btnClose.Margin = new Padding(2, 2, 2, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(108, 23);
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
            tabWithholdingTax.Location = new Point(4, 24);
            tabWithholdingTax.Margin = new Padding(2, 2, 2, 2);
            tabWithholdingTax.Name = "tabWithholdingTax";
            tabWithholdingTax.Padding = new Padding(4, 3, 4, 3);
            tabWithholdingTax.Size = new Size(563, 239);
            tabWithholdingTax.TabIndex = 3;
            tabWithholdingTax.Text = "Withholding Tax";
            // 
            // lblTaxNote
            // 
            lblTaxNote.AutoSize = true;
            lblTaxNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblTaxNote.ForeColor = Color.DimGray;
            lblTaxNote.Location = new Point(4, 5);
            lblTaxNote.Margin = new Padding(2, 0, 2, 0);
            lblTaxNote.Name = "lblTaxNote";
            lblTaxNote.Size = new Size(531, 15);
            lblTaxNote.TabIndex = 0;
            lblTaxNote.Text = "BIR TRAIN Law (RA 10963) — Editable annual brackets. Changes apply on next payroll computation.";
            // 
            // lblTaxYear
            // 
            lblTaxYear.AutoSize = true;
            lblTaxYear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTaxYear.Location = new Point(4, 24);
            lblTaxYear.Margin = new Padding(2, 0, 2, 0);
            lblTaxYear.Name = "lblTaxYear";
            lblTaxYear.Size = new Size(91, 15);
            lblTaxYear.TabIndex = 1;
            lblTaxYear.Text = "Effective Year :";
            // 
            // nudTaxYear
            // 
            nudTaxYear.Font = new Font("Segoe UI", 9F);
            nudTaxYear.Location = new Point(105, 23);
            nudTaxYear.Margin = new Padding(2, 2, 2, 2);
            nudTaxYear.Maximum = new decimal(new int[] { 2099, 0, 0, 0 });
            nudTaxYear.Minimum = new decimal(new int[] { 2023, 0, 0, 0 });
            nudTaxYear.Name = "nudTaxYear";
            nudTaxYear.Size = new Size(56, 23);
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
            btnSaveTax.Location = new Point(420, 22);
            btnSaveTax.Margin = new Padding(2, 2, 2, 2);
            btnSaveTax.Name = "btnSaveTax";
            btnSaveTax.Size = new Size(70, 25);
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
            btnResetTax.Location = new Point(494, 22);
            btnResetTax.Margin = new Padding(2, 2, 2, 2);
            btnResetTax.Name = "btnResetTax";
            btnResetTax.Size = new Size(66, 25);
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
            dgvTax.Location = new Point(4, 51);
            dgvTax.Margin = new Padding(2, 2, 2, 2);
            dgvTax.Name = "dgvTax";
            dgvTax.RowHeadersVisible = false;
            dgvTax.RowHeadersWidth = 62;
            dgvTax.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTax.Size = new Size(556, 166);
            dgvTax.TabIndex = 3;
            // 
            // colTaxMin
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxMin.DefaultCellStyle = dataGridViewCellStyle5;
            colTaxMin.FillWeight = 80F;
            colTaxMin.HeaderText = "Annual Income From (₱)";
            colTaxMin.MinimumWidth = 8;
            colTaxMin.Name = "colTaxMin";
            // 
            // colTaxMax
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxMax.DefaultCellStyle = dataGridViewCellStyle6;
            colTaxMax.HeaderText = "Annual Income To (₱)  (0 = No Limit)";
            colTaxMax.MinimumWidth = 8;
            colTaxMax.Name = "colTaxMax";
            // 
            // colTaxBase
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxBase.DefaultCellStyle = dataGridViewCellStyle7;
            colTaxBase.FillWeight = 80F;
            colTaxBase.HeaderText = "Base Tax (₱)";
            colTaxBase.MinimumWidth = 8;
            colTaxBase.Name = "colTaxBase";
            // 
            // colTaxRate
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTaxRate.DefaultCellStyle = dataGridViewCellStyle8;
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
            pnlHeader.Margin = new Padding(2, 2, 2, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(587, 30);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(11, 6);
            lblHeader.Margin = new Padding(2, 0, 2, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(290, 25);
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
            tabControl.Location = new Point(7, 35);
            tabControl.Margin = new Padding(2, 2, 2, 2);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(571, 267);
            tabControl.TabIndex = 1;
            // 
            // tabSSS
            // 
            tabSSS.Controls.Add(lblSSSYear);
            tabSSS.Controls.Add(nudSSSYear);
            tabSSS.Controls.Add(lblSSSRateLbl);
            tabSSS.Controls.Add(nudSSSRate);
            tabSSS.Controls.Add(lblSSSRateNote);
            tabSSS.Controls.Add(lblSSSPreview);
            tabSSS.Controls.Add(btnSSSSave);
            tabSSS.Location = new Point(4, 24);
            tabSSS.Margin = new Padding(2, 2, 2, 2);
            tabSSS.Name = "tabSSS";
            tabSSS.Padding = new Padding(4, 3, 4, 3);
            tabSSS.Size = new Size(563, 239);
            tabSSS.TabIndex = 0;
            tabSSS.Text = "SSS";
            // 
            // lblSSSYear
            // 
            lblSSSYear.AutoSize = true;
            lblSSSYear.Font = new Font("Segoe UI", 9F);
            lblSSSYear.Location = new Point(14, 13);
            lblSSSYear.Margin = new Padding(2, 0, 2, 0);
            lblSSSYear.Name = "lblSSSYear";
            lblSSSYear.Size = new Size(83, 15);
            lblSSSYear.TabIndex = 0;
            lblSSSYear.Text = "Effective Year :";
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
            tabPhilHealth.Location = new Point(4, 24);
            tabPhilHealth.Margin = new Padding(2, 2, 2, 2);
            tabPhilHealth.Name = "tabPhilHealth";
            tabPhilHealth.Padding = new Padding(4, 3, 4, 3);
            tabPhilHealth.Size = new Size(563, 239);
            tabPhilHealth.TabIndex = 1;
            tabPhilHealth.Text = "PhilHealth";
            // 
            // lblPHYear
            // 
            lblPHYear.Font = new Font("Segoe UI", 9F);
            lblPHYear.Location = new Point(14, 12);
            lblPHYear.Margin = new Padding(2, 0, 2, 0);
            lblPHYear.Name = "lblPHYear";
            lblPHYear.Size = new Size(126, 14);
            lblPHYear.TabIndex = 0;
            lblPHYear.Text = "Effective Year:";
            // 
            // lblPHRate
            // 
            lblPHRate.Font = new Font("Segoe UI", 9F);
            lblPHRate.Location = new Point(14, 36);
            lblPHRate.Margin = new Padding(2, 0, 2, 0);
            lblPHRate.Name = "lblPHRate";
            lblPHRate.Size = new Size(126, 14);
            lblPHRate.TabIndex = 2;
            lblPHRate.Text = "Employee Rate (%):";
            // 
            // lblPHRateNote
            // 
            lblPHRateNote.AutoSize = true;
            lblPHRateNote.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblPHRateNote.ForeColor = Color.DimGray;
            lblPHRateNote.Location = new Point(275, 41);
            lblPHRateNote.Margin = new Padding(2, 0, 2, 0);
            lblPHRateNote.Name = "lblPHRateNote";
            lblPHRateNote.Size = new Size(242, 13);
            lblPHRateNote.TabIndex = 4;
            lblPHRateNote.Text = "e.g. 2.5 = 2.5% of monthly salary (employee share)";
            // 
            // lblPHMin
            // 
            lblPHMin.Font = new Font("Segoe UI", 9F);
            lblPHMin.Location = new Point(14, 60);
            lblPHMin.Margin = new Padding(2, 0, 2, 0);
            lblPHMin.Name = "lblPHMin";
            lblPHMin.Size = new Size(126, 14);
            lblPHMin.TabIndex = 5;
            lblPHMin.Text = "Minimum Contribution (₱):";
            // 
            // lblPHMax
            // 
            lblPHMax.Font = new Font("Segoe UI", 9F);
            lblPHMax.Location = new Point(14, 84);
            lblPHMax.Margin = new Padding(2, 0, 2, 0);
            lblPHMax.Name = "lblPHMax";
            lblPHMax.Size = new Size(126, 14);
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
            tabPagIBIG.Location = new Point(4, 24);
            tabPagIBIG.Margin = new Padding(2, 2, 2, 2);
            tabPagIBIG.Name = "tabPagIBIG";
            tabPagIBIG.Padding = new Padding(4, 3, 4, 3);
            tabPagIBIG.Size = new Size(563, 239);
            tabPagIBIG.TabIndex = 2;
            tabPagIBIG.Text = "Pag-IBIG";
            // 
            // lblPIYear
            // 
            lblPIYear.Font = new Font("Segoe UI", 9F);
            lblPIYear.Location = new Point(14, 12);
            lblPIYear.Margin = new Padding(2, 0, 2, 0);
            lblPIYear.Name = "lblPIYear";
            lblPIYear.Size = new Size(126, 14);
            lblPIYear.TabIndex = 0;
            lblPIYear.Text = "Effective Year:";
            // 
            // lblPIRate
            // 
            lblPIRate.Font = new Font("Segoe UI", 9F);
            lblPIRate.Location = new Point(14, 36);
            lblPIRate.Margin = new Padding(2, 0, 2, 0);
            lblPIRate.Name = "lblPIRate";
            lblPIRate.Size = new Size(126, 14);
            lblPIRate.TabIndex = 2;
            lblPIRate.Text = "Employee Rate (%):";
            // 
            // lblPIRateNote
            // 
            lblPIRateNote.AutoSize = true;
            lblPIRateNote.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblPIRateNote.ForeColor = Color.DimGray;
            lblPIRateNote.Location = new Point(263, 38);
            lblPIRateNote.Margin = new Padding(2, 0, 2, 0);
            lblPIRateNote.Name = "lblPIRateNote";
            lblPIRateNote.Size = new Size(145, 13);
            lblPIRateNote.TabIndex = 4;
            lblPIRateNote.Text = "e.g. 2 = 2% of monthly salary";
            // 
            // lblPIMax
            // 
            lblPIMax.Font = new Font("Segoe UI", 9F);
            lblPIMax.Location = new Point(14, 60);
            lblPIMax.Margin = new Padding(2, 0, 2, 0);
            lblPIMax.Name = "lblPIMax";
            lblPIMax.Size = new Size(126, 14);
            lblPIMax.TabIndex = 5;
            lblPIMax.Text = "Maximum Contribution (₱):";
            // 
            // lblSSSNote
            // 
            lblSSSNote.AutoSize = true;
            lblSSSNote.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblSSSNote.ForeColor = Color.DimGray;
            lblSSSNote.Location = new Point(20, 145);
            lblSSSNote.Name = "lblSSSNote";
            lblSSSNote.Size = new Size(461, 21);
            lblSSSNote.TabIndex = 2;
            lblSSSNote.Text = "SSS = Monthly Salary × Employee Rate (%).";
            // 
            // FrmContributionRates
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(587, 336);
            Controls.Add(pnlHeader);
            Controls.Add(tabControl);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmContributionRates";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Contribution Rates Management";
            ((System.ComponentModel.ISupportInitialize)nudSSSYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSSSRate).EndInit();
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
        private System.Windows.Forms.NumericUpDown nudSSSYear;
        private System.Windows.Forms.NumericUpDown nudSSSRate;
        private System.Windows.Forms.Label lblSSSRateLbl;
        private System.Windows.Forms.Label lblSSSRateNote;
        private System.Windows.Forms.Label lblSSSPreview;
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
        private System.Windows.Forms.Button btnPhilHealthSave;
        private System.Windows.Forms.Button btnPagIBIGSave;
        private System.Windows.Forms.Button btnClose;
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