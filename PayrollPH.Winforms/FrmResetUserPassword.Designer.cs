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
            pnlHeader = new Panel();
            lblHeader = new Label();
            pnlCard = new Panel();
            lblSelect = new Label();
            cboUsers = new ComboBox();
            lblInfo = new Label();
            btnReset = new Button();
            btnCancel = new Button();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();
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
            lblHeader.Size = new Size(187, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Reset User Password";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblSelect);
            pnlCard.Controls.Add(cboUsers);
            pnlCard.Controls.Add(lblInfo);
            pnlCard.Controls.Add(btnReset);
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Location = new Point(15, 68);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(390, 192);
            pnlCard.TabIndex = 0;
            // 
            // lblSelect
            // 
            lblSelect.AutoSize = true;
            lblSelect.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSelect.ForeColor = Color.FromArgb(70, 70, 70);
            lblSelect.Location = new Point(16, 18);
            lblSelect.Name = "lblSelect";
            lblSelect.Size = new Size(120, 15);
            lblSelect.TabIndex = 0;
            lblSelect.Text = "Select User Account";
            // 
            // cboUsers
            // 
            cboUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUsers.Font = new Font("Segoe UI", 11F);
            cboUsers.Location = new Point(16, 38);
            cboUsers.Name = "cboUsers";
            cboUsers.Size = new Size(358, 25);
            cboUsers.TabIndex = 0;
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 8.5F);
            lblInfo.ForeColor = Color.FromArgb(160, 100, 0);
            lblInfo.Location = new Point(16, 82);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(358, 44);
            lblInfo.TabIndex = 1;
            lblInfo.Text = "⚠  The selected account's password will be reset\r\n    to the system default password.";
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(0, 122, 204);
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(163, 146);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(120, 30);
            btnReset.TabIndex = 1;
            btnReset.Text = "Reset Password";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.Location = new Point(289, 146);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 30);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmResetUserPassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(420, 280);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmResetUserPassword";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reset User Password";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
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