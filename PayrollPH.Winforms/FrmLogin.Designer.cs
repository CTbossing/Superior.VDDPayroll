namespace PayrollPH.Winforms
{
    partial class FrmLogin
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
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            pnlAccent = new Panel();
            pnlHeader = new Panel();
            lblAppName = new Label();
            lblSubtitle = new Label();
            pnlCard = new Panel();
            lblSignIn = new Label();
            lblUserName = new Label();
            lblPassword = new Label();
            pnlDivider = new Panel();
            pnlCredit = new Panel();
            lblDevTitle = new Label();
            lblDevName = new Label();
            lblSupportTitle = new Label();
            lblContact = new Label();
            lblVersion = new Label();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            pnlCredit.SuspendLayout();
            SuspendLayout();
            // 
            // txtUserName
            // 
            txtUserName.BorderStyle = BorderStyle.FixedSingle;
            txtUserName.Font = new Font("Segoe UI", 11F);
            txtUserName.Location = new Point(22, 72);
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "Enter your username";
            txtUserName.Size = new Size(316, 27);
            txtUserName.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(22, 130);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(316, 27);
            txtPassword.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(22, 180);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(316, 40);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(0, 122, 204);
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(405, 504);
            pnlAccent.TabIndex = 4;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblAppName);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Location = new Point(5, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(396, 110);
            pnlHeader.TabIndex = 3;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(17, 20);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(345, 42);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Payroll System";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 228, 255);
            lblSubtitle.Location = new Point(24, 66);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(345, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Superior Stock Farm in Millenium Inc.";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblSignIn);
            pnlCard.Controls.Add(lblUserName);
            pnlCard.Controls.Add(txtUserName);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Location = new Point(23, 116);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(360, 240);
            pnlCard.TabIndex = 2;
            // 
            // lblSignIn
            // 
            lblSignIn.AutoSize = true;
            lblSignIn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSignIn.ForeColor = Color.FromArgb(25, 25, 25);
            lblSignIn.Location = new Point(22, 16);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(63, 21);
            lblSignIn.TabIndex = 0;
            lblSignIn.Text = "Sign In";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(70, 70, 70);
            lblUserName.Location = new Point(22, 54);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(64, 15);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(70, 70, 70);
            lblPassword.Location = new Point(22, 112);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(59, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(205, 210, 215);
            pnlDivider.Location = new Point(23, 385);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(359, 1);
            pnlDivider.TabIndex = 1;
            // 
            // pnlCredit
            // 
            pnlCredit.BackColor = Color.FromArgb(224, 224, 224);
            pnlCredit.Controls.Add(lblDevTitle);
            pnlCredit.Controls.Add(lblDevName);
            pnlCredit.Controls.Add(lblSupportTitle);
            pnlCredit.Controls.Add(lblContact);
            pnlCredit.Controls.Add(lblVersion);
            pnlCredit.Location = new Point(5, 362);
            pnlCredit.Name = "pnlCredit";
            pnlCredit.Size = new Size(396, 134);
            pnlCredit.TabIndex = 0;
            // 
            // lblDevTitle
            // 
            lblDevTitle.AutoSize = true;
            lblDevTitle.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblDevTitle.ForeColor = Color.FromArgb(140, 140, 140);
            lblDevTitle.Location = new Point(15, 6);
            lblDevTitle.Name = "lblDevTitle";
            lblDevTitle.Size = new Size(75, 12);
            lblDevTitle.TabIndex = 0;
            lblDevTitle.Text = "DEVELOPED BY";
            // 
            // lblDevName
            // 
            lblDevName.AutoSize = true;
            lblDevName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDevName.ForeColor = Color.FromArgb(25, 25, 25);
            lblDevName.Location = new Point(15, 22);
            lblDevName.Name = "lblDevName";
            lblDevName.Size = new Size(103, 20);
            lblDevName.TabIndex = 1;
            lblDevName.Text = "Vic Fel Fresco";
            // 
            // lblSupportTitle
            // 
            lblSupportTitle.AutoSize = true;
            lblSupportTitle.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblSupportTitle.ForeColor = Color.FromArgb(140, 140, 140);
            lblSupportTitle.Location = new Point(270, 6);
            lblSupportTitle.Name = "lblSupportTitle";
            lblSupportTitle.Size = new Size(108, 12);
            lblSupportTitle.TabIndex = 2;
            lblSupportTitle.Text = "TECHNICAL SUPPORT";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI", 9.5F);
            lblContact.ForeColor = Color.FromArgb(0, 122, 204);
            lblContact.Location = new Point(270, 22);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(111, 17);
            lblContact.TabIndex = 3;
            lblContact.Text = "📞  09391040836";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 7.5F);
            lblVersion.ForeColor = Color.FromArgb(170, 170, 170);
            lblVersion.Location = new Point(312, 105);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(65, 12);
            lblVersion.TabIndex = 4;
            lblVersion.Text = "v1.0.0  •  2026";
            // 
            // FrmLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(235, 240, 245);
            ClientSize = new Size(405, 502);
            Controls.Add(pnlCredit);
            Controls.Add(pnlDivider);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            Controls.Add(pnlAccent);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Payroll — Login";
            Load += FrmLogin_Load;
            pnlHeader.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlCredit.ResumeLayout(false);
            pnlCredit.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private Panel pnlAccent;
        private Panel pnlHeader;
        private Label lblAppName;
        private Label lblSubtitle;
        private Panel pnlCard;
        private Label lblSignIn;
        private Label lblUserName;
        private Label lblPassword;
        private Panel pnlDivider;
        private Panel pnlCredit;
        private Label lblDevTitle;
        private Label lblDevName;
        private Label lblSupportTitle;
        private Label lblContact;
        private Label lblVersion;
    }
}