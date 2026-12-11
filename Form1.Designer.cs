namespace WinFormsApp5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblSource = new Label();
            txtSource = new TextBox();
            btnBrowseSource = new Button();
            lblDestination = new Label();
            txtDestination = new TextBox();
            btnBrowseDest = new Button();
            progressBar = new ProgressBar();
            lblPercentage = new Label();
            lblStatus = new Label();
            btnCopy = new Button();
            btnCancel = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(560, 72);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(22, 12);
            lblTitle.Text = "File Copier Pro";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
            lblSubtitle.Location = new Point(24, 41);
            lblSubtitle.Text = "Async TPL file transfer with real-time progress tracking";

            lblSource.AutoSize = true;
            lblSource.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblSource.ForeColor = Color.FromArgb(51, 65, 85);
            lblSource.Location = new Point(24, 92);
            lblSource.Text = "Source File:";

            txtSource.BackColor = Color.White;
            txtSource.BorderStyle = BorderStyle.FixedSingle;
            txtSource.Font = new Font("Segoe UI", 9.5F);
            txtSource.Location = new Point(24, 114);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(405, 24);

            btnBrowseSource.BackColor = Color.FromArgb(226, 232, 240);
            btnBrowseSource.FlatAppearance.BorderSize = 0;
            btnBrowseSource.FlatStyle = FlatStyle.Flat;
            btnBrowseSource.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnBrowseSource.ForeColor = Color.FromArgb(30, 41, 59);
            btnBrowseSource.Location = new Point(439, 113);
            btnBrowseSource.Name = "btnBrowseSource";
            btnBrowseSource.Size = new Size(95, 26);
            btnBrowseSource.Text = "Browse...";
            btnBrowseSource.Cursor = Cursors.Hand;
            btnBrowseSource.Click += btnBrowseSource_Click;

            lblDestination.AutoSize = true;
            lblDestination.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDestination.ForeColor = Color.FromArgb(51, 65, 85);
            lblDestination.Location = new Point(24, 154);
            lblDestination.Text = "Destination Path:";

            txtDestination.BackColor = Color.White;
            txtDestination.BorderStyle = BorderStyle.FixedSingle;
            txtDestination.Font = new Font("Segoe UI", 9.5F);
            txtDestination.Location = new Point(24, 176);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(405, 24);

            btnBrowseDest.BackColor = Color.FromArgb(226, 232, 240);
            btnBrowseDest.FlatAppearance.BorderSize = 0;
            btnBrowseDest.FlatStyle = FlatStyle.Flat;
            btnBrowseDest.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnBrowseDest.ForeColor = Color.FromArgb(30, 41, 59);
            btnBrowseDest.Location = new Point(439, 175);
            btnBrowseDest.Name = "btnBrowseDest";
            btnBrowseDest.Size = new Size(95, 26);
            btnBrowseDest.Text = "Save As...";
            btnBrowseDest.Cursor = Cursors.Hand;
            btnBrowseDest.Click += btnBrowseDest_Click;

            progressBar.Location = new Point(24, 226);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(510, 22);
            progressBar.Style = ProgressBarStyle.Continuous;

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Location = new Point(24, 255);
            lblStatus.Text = "Ready to copy";

            lblPercentage.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPercentage.ForeColor = Color.FromArgb(37, 99, 235);
            lblPercentage.Location = new Point(464, 254);
            lblPercentage.Size = new Size(70, 20);
            lblPercentage.Text = "0%";
            lblPercentage.TextAlign = ContentAlignment.MiddleRight;

            btnCopy.BackColor = Color.FromArgb(37, 99, 235);
            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCopy.ForeColor = Color.White;
            btnCopy.Location = new Point(24, 294);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(390, 38);
            btnCopy.Text = "Start Copying";
            btnCopy.Cursor = Cursors.Hand;
            btnCopy.Click += btnCopy_Click;

            btnCancel.BackColor = Color.FromArgb(239, 68, 68);
            btnCancel.Enabled = false;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(424, 294);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.Text = "Cancel";
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += btnCancel_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(560, 355);
            Controls.Add(btnCancel);
            Controls.Add(btnCopy);
            Controls.Add(lblPercentage);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(btnBrowseDest);
            Controls.Add(txtDestination);
            Controls.Add(lblDestination);
            Controls.Add(btnBrowseSource);
            Controls.Add(txtSource);
            Controls.Add(lblSource);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File Copier - TPL";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSource;
        private TextBox txtSource;
        private Button btnBrowseSource;
        private Label lblDestination;
        private TextBox txtDestination;
        private Button btnBrowseDest;
        private ProgressBar progressBar;
        private Label lblPercentage;
        private Label lblStatus;
        private Button btnCopy;
        private Button btnCancel;
    }
}
