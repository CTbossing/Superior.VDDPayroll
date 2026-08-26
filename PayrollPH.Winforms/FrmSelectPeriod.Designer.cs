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
            pnlHeader = new System.Windows.Forms.Panel();
            lblHeader = new System.Windows.Forms.Label();
            cboYear = new System.Windows.Forms.ComboBox();
            cboMonth = new System.Windows.Forms.ComboBox();
            cboPeriod = new System.Windows.Forms.ComboBox();
            cboBranch = new System.Windows.Forms.ComboBox();
            cboDepartment = new System.Windows.Forms.ComboBox();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblYear = new System.Windows.Forms.Label();
            lblMonth = new System.Windows.Forms.Label();
            lblPeriod = new System.Windows.Forms.Label();
            lblBranch = new System.Windows.Forms.Label();
            lblDepartment = new System.Windows.Forms.Label();

            pnlHeader.SuspendLayout();
            SuspendLayout();

            var f9 = new System.Drawing.Font("Segoe UI", 11F);
            var f9b = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            var blue = System.Drawing.Color.FromArgb(0, 122, 204);
            int lx = 20, lw = 76, cx = 104, cw = 218, rh = 34;

            pnlHeader.BackColor = blue;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Size = new System.Drawing.Size(360, 50);
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            lblHeader.Location = new System.Drawing.Point(14, 13);
            lblHeader.Text = "Select Export Period";
            pnlHeader.Controls.Add(lblHeader);

            lblYear.Text = "Year :"; lblYear.Left = lx; lblYear.Top = 65; lblYear.Width = lw; lblYear.Font = f9; lblYear.AutoSize = false;
            cboYear.Left = cx; cboYear.Top = 62; cboYear.Width = cw; cboYear.Font = f9;
            cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblMonth.Text = "Month :"; lblMonth.Left = lx; lblMonth.Top = 65 + rh; lblMonth.Width = lw; lblMonth.Font = f9; lblMonth.AutoSize = false;
            cboMonth.Left = cx; cboMonth.Top = 62 + rh; cboMonth.Width = cw; cboMonth.Font = f9;
            cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblPeriod.Text = "Period :"; lblPeriod.Left = lx; lblPeriod.Top = 65 + rh * 2; lblPeriod.Width = lw; lblPeriod.Font = f9; lblPeriod.AutoSize = false;
            cboPeriod.Left = cx; cboPeriod.Top = 62 + rh * 2; cboPeriod.Width = cw; cboPeriod.Font = f9;
            cboPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; cboPeriod.Name = "cboPeriod";

            lblBranch.Text = "Branch :"; lblBranch.Left = lx; lblBranch.Top = 65 + rh * 3; lblBranch.Width = lw; lblBranch.Font = f9b; lblBranch.AutoSize = false;
            cboBranch.Left = cx; cboBranch.Top = 62 + rh * 3; cboBranch.Width = cw; cboBranch.Font = f9;
            cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; cboBranch.Name = "cboBranch";

            lblDepartment.Text = "Dept :"; lblDepartment.Left = lx; lblDepartment.Top = 65 + rh * 4; lblDepartment.Width = lw; lblDepartment.Font = f9b; lblDepartment.AutoSize = false;
            cboDepartment.Left = cx; cboDepartment.Top = 62 + rh * 4; cboDepartment.Width = cw; cboDepartment.Font = f9;
            cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; cboDepartment.Name = "cboDepartment";

            int btnY = 62 + rh * 5 + 8;
            btnOK.Text = "Export"; btnOK.Left = 150; btnOK.Top = btnY; btnOK.Width = 92; btnOK.Height = 30; btnOK.Font = f9b;
            btnOK.BackColor = System.Drawing.Color.FromArgb(40, 167, 69); btnOK.ForeColor = System.Drawing.Color.White;
            btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += new System.EventHandler(this.btnOK_Click);

            btnCancel.Text = "Cancel"; btnCancel.Left = 250; btnCancel.Top = btnY; btnCancel.Width = 90; btnCancel.Height = 30; btnCancel.Font = f9;
            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69); btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(360, btnY + 54);
            Controls.Add(pnlHeader);
            Controls.Add(lblYear); Controls.Add(cboYear);
            Controls.Add(lblMonth); Controls.Add(cboMonth);
            Controls.Add(lblPeriod); Controls.Add(cboPeriod);
            Controls.Add(lblBranch); Controls.Add(cboBranch);
            Controls.Add(lblDepartment); Controls.Add(cboDepartment);
            Controls.Add(btnOK); Controls.Add(btnCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Select Export Period";
            Name = "FrmSelectPeriod";
            Load += new System.EventHandler(this.FrmSelectPeriod_Load);

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader, lblYear, lblMonth, lblPeriod, lblBranch, lblDepartment;
        private System.Windows.Forms.ComboBox cboYear, cboMonth, cboPeriod, cboBranch, cboDepartment;
        private System.Windows.Forms.Button btnOK, btnCancel;
    }
}