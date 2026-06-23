namespace PayrollPH.Winforms
{
    partial class FrmSelectPeriod
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblHeader = new Label();
            cboYear = new ComboBox();
            cboMonth = new ComboBox();
            cboPeriod = new ComboBox();
            cboBranch = new ComboBox();
            btnOK = new Button();
            btnCancel = new Button();
            lblYear = new Label();
            lblMonth = new Label();
            lblPeriod = new Label();
            lblBranch = new Label();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(360, 50);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(14, 13);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(149, 20);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Select Export Period";
            // 
            // cboYear
            // 
            cboYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYear.Font = new Font("Segoe UI", 9F);
            cboYear.Location = new Point(104, 119);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(218, 23);
            cboYear.TabIndex = 2;
            // 
            // cboMonth
            // 
            cboMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonth.Font = new Font("Segoe UI", 9F);
            cboMonth.Location = new Point(104, 148);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(218, 23);
            cboMonth.TabIndex = 4;
            // 
            // cboPeriod
            // 
            cboPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriod.Font = new Font("Segoe UI", 9F);
            cboPeriod.Location = new Point(104, 90);
            cboPeriod.Name = "cboPeriod";
            cboPeriod.Size = new Size(218, 23);
            cboPeriod.TabIndex = 6;
            // 
            // cboBranch
            // 
            cboBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBranch.Font = new Font("Segoe UI", 9F);
            cboBranch.Location = new Point(104, 61);
            cboBranch.Name = "cboBranch";
            cboBranch.Size = new Size(218, 23);
            cboBranch.TabIndex = 8;
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.FromArgb(40, 167, 69);
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOK.ForeColor = Color.White;
            btnOK.Location = new Point(160, 190);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(92, 30);
            btnOK.TabIndex = 9;
            btnOK.Text = "Export";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(258, 190);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblYear
            // 
            lblYear.Font = new Font("Segoe UI", 9F);
            lblYear.Location = new Point(22, 122);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(76, 23);
            lblYear.TabIndex = 1;
            lblYear.Text = "Year :";
            // 
            // lblMonth
            // 
            lblMonth.Font = new Font("Segoe UI", 9F);
            lblMonth.Location = new Point(22, 151);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(76, 23);
            lblMonth.TabIndex = 3;
            lblMonth.Text = "Month :";
            // 
            // lblPeriod
            // 
            lblPeriod.Font = new Font("Segoe UI", 9F);
            lblPeriod.Location = new Point(22, 93);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(76, 23);
            lblPeriod.TabIndex = 5;
            lblPeriod.Text = "Period :";
            // 
            // lblBranch
            // 
            lblBranch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBranch.Location = new Point(22, 64);
            lblBranch.Name = "lblBranch";
            lblBranch.Size = new Size(76, 23);
            lblBranch.TabIndex = 7;
            lblBranch.Text = "Branch :";
            // 
            // FrmSelectPeriod
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 232);
            Controls.Add(pnlHeader);
            Controls.Add(lblYear);
            Controls.Add(cboYear);
            Controls.Add(lblMonth);
            Controls.Add(cboMonth);
            Controls.Add(lblPeriod);
            Controls.Add(cboPeriod);
            Controls.Add(lblBranch);
            Controls.Add(cboBranch);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSelectPeriod";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select Export Period";
            Load += FrmSelectPeriod_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader, lblYear, lblMonth, lblPeriod, lblBranch;
        private System.Windows.Forms.ComboBox cboYear, cboMonth, cboPeriod, cboBranch;
        private System.Windows.Forms.Button btnOK, btnCancel;
    }
}