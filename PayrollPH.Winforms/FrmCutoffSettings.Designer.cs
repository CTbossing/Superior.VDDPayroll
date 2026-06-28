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
            pnlHeader = new System.Windows.Forms.Panel();
            lblHeader = new System.Windows.Forms.Label();
            lblHint = new System.Windows.Forms.Label();
            grpP1 = new System.Windows.Forms.GroupBox();
            grpP2 = new System.Windows.Forms.GroupBox();
            nudP1Start = new System.Windows.Forms.NumericUpDown();
            nudP1End = new System.Windows.Forms.NumericUpDown();
            nudP2Start = new System.Windows.Forms.NumericUpDown();
            nudP2End = new System.Windows.Forms.NumericUpDown();
            lblPreview = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            pnlHeader.SuspendLayout();
            grpP1.SuspendLayout();
            grpP2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudP1Start).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudP1End).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudP2Start).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudP2End).BeginInit();
            SuspendLayout();

            var f9 = new System.Drawing.Font("Segoe UI", 9F);
            var f9b = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            var blue = System.Drawing.Color.FromArgb(0, 122, 204);

            // Header
            pnlHeader.BackColor = blue;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Size = new System.Drawing.Size(440, 50);
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.White;
            lblHeader.Location = new System.Drawing.Point(14, 12);
            lblHeader.Text = "Pay Period Cutoff Settings";
            pnlHeader.Controls.Add(lblHeader);

            lblHint.Location = new System.Drawing.Point(18, 60);
            lblHint.Size = new System.Drawing.Size(404, 32);
            lblHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            lblHint.ForeColor = System.Drawing.Color.DimGray;
            lblHint.Text = "Day-of-month numbers. If a start day is greater than its end day, "
                + "the period begins in the previous month (e.g. 28 to 12).";

            void ConfigNud(System.Windows.Forms.NumericUpDown n, int x, int y)
            {
                n.Minimum = 1; n.Maximum = 31; n.Font = f9;
                n.Location = new System.Drawing.Point(x, y);
                n.Size = new System.Drawing.Size(70, 27);
                n.ValueChanged += OnValueChanged;
            }
            System.Windows.Forms.Label Lbl(string t, int x, int y, int w)
            {
                var l = new System.Windows.Forms.Label();
                l.Text = t; l.Location = new System.Drawing.Point(x, y);
                l.Size = new System.Drawing.Size(w, 22); l.Font = f9; l.AutoSize = false;
                return l;
            }

            // Period 1 group
            grpP1.Text = "Period 1 (1st Cutoff)"; grpP1.Font = f9b;
            grpP1.Location = new System.Drawing.Point(18, 100);
            grpP1.Size = new System.Drawing.Size(404, 70);
            grpP1.Controls.Add(Lbl("Start Day :", 16, 30, 70));
            ConfigNud(nudP1Start, 92, 28); grpP1.Controls.Add(nudP1Start);
            grpP1.Controls.Add(Lbl("End Day :", 200, 30, 70));
            ConfigNud(nudP1End, 280, 28); grpP1.Controls.Add(nudP1End);

            // Period 2 group
            grpP2.Text = "Period 2 (2nd Cutoff)"; grpP2.Font = f9b;
            grpP2.Location = new System.Drawing.Point(18, 180);
            grpP2.Size = new System.Drawing.Size(404, 70);
            grpP2.Controls.Add(Lbl("Start Day :", 16, 30, 70));
            ConfigNud(nudP2Start, 92, 28); grpP2.Controls.Add(nudP2Start);
            grpP2.Controls.Add(Lbl("End Day :", 200, 30, 70));
            ConfigNud(nudP2End, 280, 28); grpP2.Controls.Add(nudP2End);

            // Preview
            lblPreview.Location = new System.Drawing.Point(18, 260);
            lblPreview.Size = new System.Drawing.Size(404, 44);
            lblPreview.Font = f9b;
            lblPreview.ForeColor = blue;
            lblPreview.Text = "Period 1:\r\nPeriod 2:";

            // Buttons
            btnSave.Text = "💾 Save"; btnSave.Font = f9b;
            btnSave.Location = new System.Drawing.Point(230, 314);
            btnSave.Size = new System.Drawing.Size(90, 34);
            btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Cancel"; btnCancel.Font = f9;
            btnCancel.Location = new System.Drawing.Point(330, 314);
            btnCancel.Size = new System.Drawing.Size(90, 34);
            btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(440, 364);
            Controls.Add(pnlHeader);
            Controls.Add(lblHint);
            Controls.Add(grpP1);
            Controls.Add(grpP2);
            Controls.Add(lblPreview);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Pay Period Cutoff Settings";
            Name = "FrmCutoffSettings";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpP1.ResumeLayout(false);
            grpP2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudP1Start).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudP1End).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudP2Start).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudP2End).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader, lblHint, lblPreview;
        private System.Windows.Forms.GroupBox grpP1, grpP2;
        private System.Windows.Forms.NumericUpDown nudP1Start, nudP1End, nudP2Start, nudP2End;
        private System.Windows.Forms.Button btnSave, btnCancel;
    }
}