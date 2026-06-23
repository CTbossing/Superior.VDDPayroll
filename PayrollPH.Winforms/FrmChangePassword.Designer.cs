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
            lblUsername = new Label();
            lblCurrent = new Label();
            txtCurrentPassword = new TextBox();
            lblNew = new Label();
            txtNewPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirmPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            pnlHeader = new Panel();
            lblHeader = new Label();
            pnlCard = new Panel();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(0, 122, 204);
            lblUsername.Location = new Point(16, 11);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(360, 33);
            lblUsername.TabIndex = 0;
            // 
            // lblCurrent
            // 
            lblCurrent.AutoSize = true;
            lblCurrent.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCurrent.ForeColor = Color.FromArgb(70, 70, 70);
            lblCurrent.Location = new Point(16, 44);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(105, 15);
            lblCurrent.TabIndex = 1;
            lblCurrent.Text = "Current Password";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
            txtCurrentPassword.Font = new Font("Segoe UI", 10F);
            txtCurrentPassword.Location = new Point(16, 62);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.PasswordChar = '*';
            txtCurrentPassword.Size = new Size(358, 25);
            txtCurrentPassword.TabIndex = 0;
            // 
            // lblNew
            // 
            lblNew.AutoSize = true;
            lblNew.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNew.ForeColor = Color.FromArgb(70, 70, 70);
            lblNew.Location = new Point(16, 102);
            lblNew.Name = "lblNew";
            lblNew.Size = new Size(197, 15);
            lblNew.TabIndex = 2;
            lblNew.Text = "New Password  (min. 8 characters)";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Font = new Font("Segoe UI", 10F);
            txtNewPassword.Location = new Point(16, 120);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '*';
            txtNewPassword.Size = new Size(358, 25);
            txtNewPassword.TabIndex = 1;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblConfirm.ForeColor = Color.FromArgb(70, 70, 70);
            lblConfirm.Location = new Point(16, 160);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(136, 15);
            lblConfirm.TabIndex = 3;
            lblConfirm.Text = "Confirm New Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(16, 178);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(358, 25);
            txtConfirmPassword.TabIndex = 2;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 8.5F);
            chkShowPassword.ForeColor = Color.FromArgb(70, 70, 70);
            chkShowPassword.Location = new Point(16, 218);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(108, 19);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "Show password";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 122, 204);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(196, 254);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 30);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.Location = new Point(289, 254);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 30);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(420, 52);
            pnlHeader.TabIndex = 1;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(16, 14);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(161, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Change Password";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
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
            pnlCard.Location = new Point(15, 68);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(390, 300);
            pnlCard.TabIndex = 0;
            // 
            // FrmChangePassword
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            CancelButton = btnCancel;
            ClientSize = new Size(420, 390);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmChangePassword";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Change Password";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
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