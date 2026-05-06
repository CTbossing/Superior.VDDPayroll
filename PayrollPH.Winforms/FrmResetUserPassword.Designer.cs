namespace PayrollPH.Winforms
{
    partial class FrmResetUserPassword
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            lblHeader = new System.Windows.Forms.Label();
            pnlCard = new System.Windows.Forms.Panel();
            lblSelect = new System.Windows.Forms.Label();
            cboUsers = new System.Windows.Forms.ComboBox();
            lblInfo = new System.Windows.Forms.Label();
            btnReset = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 280);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reset User Password";
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            // ── Header ────────────────────────────────────────────────────
            pnlHeader.Left = 0;
            pnlHeader.Top = 0;
            pnlHeader.Width = 420;
            pnlHeader.Height = 52;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);

            lblHeader.Text = "Reset User Password";
            lblHeader.Left = 16;
            lblHeader.Top = 14;
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;

            pnlHeader.Controls.Add(lblHeader);

            // ── Card ──────────────────────────────────────────────────────
            pnlCard.Left = 15;
            pnlCard.Top = 68;
            pnlCard.Width = 390;
            pnlCard.Height = 192;
            pnlCard.BackColor = System.Drawing.Color.White;
            pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Select label
            lblSelect.Text = "Select User Account";
            lblSelect.Left = 16;
            lblSelect.Top = 18;
            lblSelect.AutoSize = true;
            lblSelect.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            lblSelect.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);

            // ComboBox
            cboUsers.Left = 16;
            cboUsers.Top = 38;
            cboUsers.Width = 358;
            cboUsers.Height = 28;
            cboUsers.Font = new System.Drawing.Font("Segoe UI", 10f);
            cboUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboUsers.Name = "cboUsers";
            cboUsers.TabIndex = 0;

            // Info label
            lblInfo.Text = "⚠  The selected account's password will be reset\r\n    to the system default password.";
            lblInfo.Left = 16;
            lblInfo.Top = 82;
            lblInfo.Width = 358;
            lblInfo.Height = 44;
            lblInfo.AutoSize = false;
            lblInfo.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            lblInfo.ForeColor = System.Drawing.Color.FromArgb(160, 100, 0);

            // Buttons
            btnReset.Text = "Reset Password";
            btnReset.Left = 196;
            btnReset.Top = 146;
            btnReset.Width = 120;
            btnReset.Height = 30;
            btnReset.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnReset.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnReset.ForeColor = System.Drawing.Color.White;
            btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.TabIndex = 1;
            btnReset.Click += btnReset_Click;

            btnCancel.Text = "Cancel";
            btnCancel.Left = 289;
            btnCancel.Top = 146;
            btnCancel.Width = 85;
            btnCancel.Height = 30;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnCancel.TabIndex = 2;
            btnCancel.Click += btnCancel_Click;

            pnlCard.Controls.Add(lblSelect);
            pnlCard.Controls.Add(cboUsers);
            pnlCard.Controls.Add(lblInfo);
            pnlCard.Controls.Add(btnReset);
            pnlCard.Controls.Add(btnCancel);

            this.Controls.Add(pnlCard);
            this.Controls.Add(pnlHeader);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblSelect;
        private System.Windows.Forms.ComboBox cboUsers;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCancel;
    }
}