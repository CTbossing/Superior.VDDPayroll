namespace PayrollPH.Winforms
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            mnuAdmin = new ToolStripMenuItem();
            mnuUsers = new ToolStripMenuItem();
            mnuPayroll = new ToolStripMenuItem();
            mnuHR = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            mnuEmployees = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 84);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 0;
            label1.Text = "Payroll System";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuAdmin, mnuEmployees, mnuPayroll, mnuHR, mnuLogout, toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuAdmin
            // 
            mnuAdmin.DropDownItems.AddRange(new ToolStripItem[] { mnuUsers });
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Size = new Size(55, 20);
            mnuAdmin.Text = "Admin";
            // 
            // mnuUsers
            // 
            mnuUsers.Name = "mnuUsers";
            mnuUsers.Size = new Size(102, 22);
            mnuUsers.Text = "Users";
            // 
            // mnuPayroll
            // 
            mnuPayroll.Name = "mnuPayroll";
            mnuPayroll.Size = new Size(55, 20);
            mnuPayroll.Text = "Payroll";
            // 
            // mnuHR
            // 
            mnuHR.Name = "mnuHR";
            mnuHR.Size = new Size(35, 20);
            mnuHR.Text = "HR";
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(57, 20);
            mnuLogout.Text = "Logout";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(12, 20);
            // 
            // mnuEmployees
            // 
            mnuEmployees.Name = "mnuEmployees";
            mnuEmployees.Size = new Size(76, 20);
            mnuEmployees.Text = "Employees";
            mnuEmployees.Click += mnuEmployees_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Payroll System";
            WindowState = FormWindowState.Maximized;
            Load += FrmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuAdmin;
        private ToolStripMenuItem mnuUsers;
        private ToolStripMenuItem mnuPayroll;
        private ToolStripMenuItem mnuHR;
        private ToolStripMenuItem mnuLogout;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem mnuEmployees;
    }
}