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
            txtUserName.Font = new Font("Segoe UI", 10F);
            txtUserName.Location = new Point(31, 120);
            txtUserName.Margin = new Padding(4, 5, 4, 5);
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "Enter your username";
            txtUserName.Size = new Size(451, 34);
            txtUserName.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(31, 217);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(451, 34);
            txtPassword.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(31, 300);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(451, 67);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(0, 122, 204);
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Margin = new Padding(4, 5, 4, 5);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(579, 833);
            pnlAccent.TabIndex = 4;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblAppName);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Location = new Point(7, 0);
            pnlHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(565, 183);
            pnlHeader.TabIndex = 3;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(24, 33);
            lblAppName.Margin = new Padding(4, 0, 4, 0);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(493, 70);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Payroll System";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 228, 255);
            lblSubtitle.Location = new Point(34, 110);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(493, 33);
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
            pnlCard.Location = new Point(33, 210);
            pnlCard.Margin = new Padding(4, 5, 4, 5);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(513, 399);
            pnlCard.TabIndex = 2;
            // 
            // lblSignIn
            // 
            lblSignIn.AutoSize = true;
            lblSignIn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSignIn.ForeColor = Color.FromArgb(25, 25, 25);
            lblSignIn.Location = new Point(31, 27);
            lblSignIn.Margin = new Padding(4, 0, 4, 0);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(94, 32);
            lblSignIn.TabIndex = 0;
            lblSignIn.Text = "Sign In";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(70, 70, 70);
            lblUserName.Location = new Point(31, 90);
            lblUserName.Margin = new Padding(4, 0, 4, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(89, 23);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(70, 70, 70);
            lblPassword.Location = new Point(31, 187);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(85, 23);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(205, 210, 215);
            pnlDivider.Location = new Point(33, 642);
            pnlDivider.Margin = new Padding(4, 5, 4, 5);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(513, 2);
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
            pnlCredit.Location = new Point(7, 653);
            pnlCredit.Margin = new Padding(4, 5, 4, 5);
            pnlCredit.Name = "pnlCredit";
            pnlCredit.Size = new Size(565, 173);
            pnlCredit.TabIndex = 0;
            // 
            // lblDevTitle
            // 
            lblDevTitle.AutoSize = true;
            lblDevTitle.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblDevTitle.ForeColor = Color.FromArgb(140, 140, 140);
            lblDevTitle.Location = new Point(21, 10);
            lblDevTitle.Margin = new Padding(4, 0, 4, 0);
            lblDevTitle.Name = "lblDevTitle";
            lblDevTitle.Size = new Size(108, 19);
            lblDevTitle.TabIndex = 0;
            lblDevTitle.Text = "DEVELOPED BY";
            // 
            // lblDevName
            // 
            lblDevName.AutoSize = true;
            lblDevName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDevName.ForeColor = Color.FromArgb(25, 25, 25);
            lblDevName.Location = new Point(21, 37);
            lblDevName.Margin = new Padding(4, 0, 4, 0);
            lblDevName.Name = "lblDevName";
            lblDevName.Size = new Size(152, 30);
            lblDevName.TabIndex = 1;
            lblDevName.Text = "Vic Fel Fresco";
            // 
            // lblSupportTitle
            // 
            lblSupportTitle.AutoSize = true;
            lblSupportTitle.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblSupportTitle.ForeColor = Color.FromArgb(140, 140, 140);
            lblSupportTitle.Location = new Point(21, 90);
            lblSupportTitle.Margin = new Padding(4, 0, 4, 0);
            lblSupportTitle.Name = "lblSupportTitle";
            lblSupportTitle.Size = new Size(153, 19);
            lblSupportTitle.TabIndex = 2;
            lblSupportTitle.Text = "TECHNICAL SUPPORT";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI", 9.5F);
            lblContact.ForeColor = Color.FromArgb(0, 122, 204);
            lblContact.Location = new Point(21, 117);
            lblContact.Margin = new Padding(4, 0, 4, 0);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(153, 25);
            lblContact.TabIndex = 3;
            lblContact.Text = "📞  09391040836";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 7.5F);
            lblVersion.ForeColor = Color.FromArgb(170, 170, 170);
            lblVersion.Location = new Point(444, 147);
            lblVersion.Margin = new Padding(4, 0, 4, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(100, 20);
            lblVersion.TabIndex = 4;
            lblVersion.Text = "v1.0.0  •  2026";
            // 
            // FrmLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(235, 240, 245);
            ClientSize = new Size(579, 833);
            Controls.Add(pnlCredit);
            Controls.Add(pnlDivider);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            Controls.Add(pnlAccent);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PayrollPH — Login";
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