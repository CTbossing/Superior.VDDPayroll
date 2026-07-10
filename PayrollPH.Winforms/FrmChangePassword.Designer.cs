namespace PayrollPH.Winforms
{
    partial class FrmChangePassword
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
            this.components = new System.ComponentModel.Container();

            lblUsername = new System.Windows.Forms.Label();
            lblCurrent = new System.Windows.Forms.Label();
            txtCurrentPassword = new System.Windows.Forms.TextBox();
            lblNew = new System.Windows.Forms.Label();
            txtNewPassword = new System.Windows.Forms.TextBox();
            lblConfirm = new System.Windows.Forms.Label();
            txtConfirmPassword = new System.Windows.Forms.TextBox();
            chkShowPassword = new System.Windows.Forms.CheckBox();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            pnlHeader = new System.Windows.Forms.Panel();
            lblHeader = new System.Windows.Forms.Label();
            pnlCard = new System.Windows.Forms.Panel();

            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────────────
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 390);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Change Password";
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            // ── Header panel ──────────────────────────────────────────────
            pnlHeader.Left = 0;
            pnlHeader.Top = 0;
            pnlHeader.Width = 420;
            pnlHeader.Height = 52;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);

            lblHeader.Text = "Change Password";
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
            pnlCard.Height = 300;
            pnlCard.BackColor = System.Drawing.Color.White;
            pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Username label
            lblUsername.Left = 16;
            lblUsername.Top = 14;
            lblUsername.Width = 360;
            lblUsername.Height = 20;
            lblUsername.AutoSize = false;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            lblUsername.ForeColor = System.Drawing.Color.FromArgb(0, 122, 204);

            // Current password
            lblCurrent.Text = "Current Password";
            lblCurrent.Left = 16;
            lblCurrent.Top = 44;
            lblCurrent.AutoSize = true;
            lblCurrent.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            lblCurrent.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);

            txtCurrentPassword.Left = 16;
            txtCurrentPassword.Top = 62;
            txtCurrentPassword.Width = 358;
            txtCurrentPassword.Height = 28;
            txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 11f);
            txtCurrentPassword.PasswordChar = '*';
            txtCurrentPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.TabIndex = 0;

            // New password
            lblNew.Text = "New Password  (min. 8 characters)";
            lblNew.Left = 16;
            lblNew.Top = 102;
            lblNew.AutoSize = true;
            lblNew.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            lblNew.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);

            txtNewPassword.Left = 16;
            txtNewPassword.Top = 120;
            txtNewPassword.Width = 358;
            txtNewPassword.Height = 28;
            txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 11f);
            txtNewPassword.PasswordChar = '*';
            txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.TabIndex = 1;

            // Confirm password
            lblConfirm.Text = "Confirm New Password";
            lblConfirm.Left = 16;
            lblConfirm.Top = 160;
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            lblConfirm.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);

            txtConfirmPassword.Left = 16;
            txtConfirmPassword.Top = 178;
            txtConfirmPassword.Width = 358;
            txtConfirmPassword.Height = 28;
            txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11f);
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.TabIndex = 2;

            // Show password checkbox
            chkShowPassword.Text = "Show password";
            chkShowPassword.Left = 16;
            chkShowPassword.Top = 218;
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // Buttons
            btnSave.Text = "Save";
            btnSave.Left = 196;
            btnSave.Top = 254;
            btnSave.Width = 85;
            btnSave.Height = 30;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.TabIndex = 4;
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Cancel";
            btnCancel.Left = 289;
            btnCancel.Top = 254;
            btnCancel.Width = 85;
            btnCancel.Height = 30;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9f);
            btnCancel.TabIndex = 5;
            btnCancel.Click += btnCancel_Click;

            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(lblCurrent);
            pnlCard.Controls.Add(txtCurrentPassword);
            pnlCard.Controls.Add(lblNew);
            pnlCard.Controls.Add(txtNewPassword);
            pnlCard.Controls.Add(lblConfirm);
            pnlCard.Controls.Add(txtConfirmPassword);
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(btnSave);
            pnlCard.Controls.Add(btnCancel);

            this.Controls.Add(pnlCard);
            this.Controls.Add(pnlHeader);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlCard;
    }
}