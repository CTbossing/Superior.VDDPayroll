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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 170);
            this.Text = "Select Payroll Period";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Load += new System.EventHandler(this.FrmSelectPeriod_Load);

            cboYear = new System.Windows.Forms.ComboBox();
            cboMonth = new System.Windows.Forms.ComboBox();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ── Header panel ──────────────────────────────────────────────
            var pnlHeader = new System.Windows.Forms.Panel();
            pnlHeader.Left = 0; pnlHeader.Top = 0;
            pnlHeader.Width = 340; pnlHeader.Height = 48;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);

            var lblHeader = new System.Windows.Forms.Label();
            lblHeader.Text = "Select Payroll Period to Export";
            lblHeader.Left = 12; lblHeader.Top = 12; lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblHeader);

            // ── Year ──────────────────────────────────────────────────────
            var lblYear = new System.Windows.Forms.Label();
            lblYear.Text = "Year:"; lblYear.Left = 20; lblYear.Top = 62;
            lblYear.Width = 60; lblYear.AutoSize = false;
            lblYear.Font = new System.Drawing.Font("Segoe UI", 9f);

            cboYear.Left = 90; cboYear.Top = 60; cboYear.Width = 100;
            cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboYear.Font = new System.Drawing.Font("Segoe UI", 9f);

            // ── Month ─────────────────────────────────────────────────────
            var lblMonth = new System.Windows.Forms.Label();
            lblMonth.Text = "Month:"; lblMonth.Left = 20; lblMonth.Top = 96;
            lblMonth.Width = 60; lblMonth.AutoSize = false;
            lblMonth.Font = new System.Drawing.Font("Segoe UI", 9f);

            cboMonth.Left = 90; cboMonth.Top = 94; cboMonth.Width = 160;
            cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboMonth.Font = new System.Drawing.Font("Segoe UI", 9f);

            // ── Buttons ───────────────────────────────────────────────────
            btnOK.Text = "Export";
            btnOK.Left = 148; btnOK.Top = 128; btnOK.Width = 85; btnOK.Height = 28;
            btnOK.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnOK.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnOK.ForeColor = System.Drawing.Color.White;
            btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += new System.EventHandler(this.btnOK_Click);

            btnCancel.Text = "Cancel";
            btnCancel.Left = 240; btnCancel.Top = 128; btnCancel.Width = 80; btnCancel.Height = 28;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ── Add to Form ───────────────────────────────────────────────
            this.Controls.Add(pnlHeader);
            this.Controls.Add(lblYear);
            this.Controls.Add(cboYear);
            this.Controls.Add(lblMonth);
            this.Controls.Add(cboMonth);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ComboBox cboYear;
        private System.Windows.Forms.ComboBox cboMonth;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}