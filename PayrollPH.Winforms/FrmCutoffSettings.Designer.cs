namespace PayrollPH.Winforms
{
    partial class FrmCutoffSettings
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.grpP1 = new System.Windows.Forms.GroupBox();
            this.lblP1Start = new System.Windows.Forms.Label();
            this.nudP1Start = new System.Windows.Forms.NumericUpDown();
            this.lblP1End = new System.Windows.Forms.Label();
            this.nudP1End = new System.Windows.Forms.NumericUpDown();
            this.grpP2 = new System.Windows.Forms.GroupBox();
            this.lblP2Start = new System.Windows.Forms.Label();
            this.nudP2Start = new System.Windows.Forms.NumericUpDown();
            this.lblP2End = new System.Windows.Forms.Label();
            this.nudP2End = new System.Windows.Forms.NumericUpDown();
            this.lblPreview = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpP1.SuspendLayout();
            this.grpP2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudP1Start)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP1End)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP2Start)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP2End)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(440, 50);
            this.pnlHeader.TabIndex = 0;
            //
            // lblHeader
            //
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(14, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(210, 21);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Pay Period Cutoff Settings";
            //
            // lblHint
            //
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(18, 60);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(404, 32);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "Day-of-month numbers. If a start day is greater than its end day, the period begins in the previous month (e.g. 28 to 12).";
            //
            // grpP1
            //
            this.grpP1.Controls.Add(this.lblP1Start);
            this.grpP1.Controls.Add(this.nudP1Start);
            this.grpP1.Controls.Add(this.lblP1End);
            this.grpP1.Controls.Add(this.nudP1End);
            this.grpP1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpP1.Location = new System.Drawing.Point(18, 100);
            this.grpP1.Name = "grpP1";
            this.grpP1.Size = new System.Drawing.Size(404, 70);
            this.grpP1.TabIndex = 2;
            this.grpP1.TabStop = false;
            this.grpP1.Text = "Period 1 (1st Cutoff)";
            //
            // lblP1Start
            //
            this.lblP1Start.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblP1Start.Location = new System.Drawing.Point(16, 30);
            this.lblP1Start.Name = "lblP1Start";
            this.lblP1Start.Size = new System.Drawing.Size(70, 24);
            this.lblP1Start.TabIndex = 0;
            this.lblP1Start.Text = "Start Day :";
            //
            // nudP1Start
            //
            this.nudP1Start.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudP1Start.Location = new System.Drawing.Point(92, 28);
            this.nudP1Start.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            this.nudP1Start.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP1Start.Name = "nudP1Start";
            this.nudP1Start.Size = new System.Drawing.Size(70, 27);
            this.nudP1Start.TabIndex = 1;
            this.nudP1Start.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP1Start.ValueChanged += new System.EventHandler(this.OnValueChanged);
            //
            // lblP1End
            //
            this.lblP1End.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblP1End.Location = new System.Drawing.Point(200, 30);
            this.lblP1End.Name = "lblP1End";
            this.lblP1End.Size = new System.Drawing.Size(70, 24);
            this.lblP1End.TabIndex = 2;
            this.lblP1End.Text = "End Day :";
            //
            // nudP1End
            //
            this.nudP1End.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudP1End.Location = new System.Drawing.Point(280, 28);
            this.nudP1End.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            this.nudP1End.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP1End.Name = "nudP1End";
            this.nudP1End.Size = new System.Drawing.Size(70, 27);
            this.nudP1End.TabIndex = 3;
            this.nudP1End.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP1End.ValueChanged += new System.EventHandler(this.OnValueChanged);
            //
            // grpP2
            //
            this.grpP2.Controls.Add(this.lblP2Start);
            this.grpP2.Controls.Add(this.nudP2Start);
            this.grpP2.Controls.Add(this.lblP2End);
            this.grpP2.Controls.Add(this.nudP2End);
            this.grpP2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpP2.Location = new System.Drawing.Point(18, 180);
            this.grpP2.Name = "grpP2";
            this.grpP2.Size = new System.Drawing.Size(404, 70);
            this.grpP2.TabIndex = 3;
            this.grpP2.TabStop = false;
            this.grpP2.Text = "Period 2 (2nd Cutoff)";
            //
            // lblP2Start
            //
            this.lblP2Start.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblP2Start.Location = new System.Drawing.Point(16, 30);
            this.lblP2Start.Name = "lblP2Start";
            this.lblP2Start.Size = new System.Drawing.Size(70, 24);
            this.lblP2Start.TabIndex = 0;
            this.lblP2Start.Text = "Start Day :";
            //
            // nudP2Start
            //
            this.nudP2Start.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudP2Start.Location = new System.Drawing.Point(92, 28);
            this.nudP2Start.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            this.nudP2Start.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP2Start.Name = "nudP2Start";
            this.nudP2Start.Size = new System.Drawing.Size(70, 27);
            this.nudP2Start.TabIndex = 1;
            this.nudP2Start.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP2Start.ValueChanged += new System.EventHandler(this.OnValueChanged);
            //
            // lblP2End
            //
            this.lblP2End.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblP2End.Location = new System.Drawing.Point(200, 30);
            this.lblP2End.Name = "lblP2End";
            this.lblP2End.Size = new System.Drawing.Size(70, 24);
            this.lblP2End.TabIndex = 2;
            this.lblP2End.Text = "End Day :";
            //
            // nudP2End
            //
            this.nudP2End.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudP2End.Location = new System.Drawing.Point(280, 28);
            this.nudP2End.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            this.nudP2End.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP2End.Name = "nudP2End";
            this.nudP2End.Size = new System.Drawing.Size(70, 27);
            this.nudP2End.TabIndex = 3;
            this.nudP2End.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudP2End.ValueChanged += new System.EventHandler(this.OnValueChanged);
            //
            // lblPreview
            //
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreview.ForeColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.lblPreview.Location = new System.Drawing.Point(18, 260);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(404, 44);
            this.lblPreview.TabIndex = 4;
            this.lblPreview.Text = "Period 1:\r\nPeriod 2:";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(230, 314);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 34);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "💾 Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(330, 314);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 34);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // FrmCutoffSettings
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 364);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.grpP1);
            this.Controls.Add(this.grpP2);
            this.Controls.Add(this.lblPreview);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmCutoffSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pay Period Cutoff Settings";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpP1.ResumeLayout(false);
            this.grpP2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudP1Start)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP1End)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP2Start)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP2End)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox grpP1;
        private System.Windows.Forms.Label lblP1Start;
        private System.Windows.Forms.NumericUpDown nudP1Start;
        private System.Windows.Forms.Label lblP1End;
        private System.Windows.Forms.NumericUpDown nudP1End;
        private System.Windows.Forms.GroupBox grpP2;
        private System.Windows.Forms.Label lblP2Start;
        private System.Windows.Forms.NumericUpDown nudP2Start;
        private System.Windows.Forms.Label lblP2End;
        private System.Windows.Forms.NumericUpDown nudP2End;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
