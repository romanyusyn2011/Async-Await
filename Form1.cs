using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource _cts;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowseSource_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Title = "Select a file to copy";
                openDialog.Filter = "All files (*.*)|*.*";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    txtSource.Text = openDialog.FileName;

                    if (string.IsNullOrWhiteSpace(txtDestination.Text))
                    {
                        string dir = Path.GetDirectoryName(openDialog.FileName);
                        string name = Path.GetFileNameWithoutExtension(openDialog.FileName);
                        string ext = Path.GetExtension(openDialog.FileName);
                        txtDestination.Text = Path.Combine(dir, $"{name}_copy{ext}");
                    }
                }
            }
        }

        private void btnBrowseDest_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Select destination path";
                saveDialog.Filter = "All files (*.*)|*.*";

                if (File.Exists(txtSource.Text))
                {
                    saveDialog.FileName = Path.GetFileName(txtSource.Text);
                }

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    txtDestination.Text = saveDialog.FileName;
                }
            }
        }

        private bool ValidateInputs(out string errorMessage)
        {
            string source = txtSource.Text.Trim();
            string dest = txtDestination.Text.Trim();

            if (string.IsNullOrWhiteSpace(source))
            {
                errorMessage = "Please select a source file.";
                return false;
            }

            if (!File.Exists(source))
            {
                errorMessage = "The specified source file does not exist.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dest))
            {
                errorMessage = "Please specify a destination path.";
                return false;
            }

            if (string.Equals(Path.GetFullPath(source), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Source and destination paths cannot be the same.";
                return false;
            }

            string destDirectory = Path.GetDirectoryName(dest);
            if (string.IsNullOrWhiteSpace(destDirectory) || !Directory.Exists(destDirectory))
            {
                errorMessage = "Destination directory does not exist.";
                return false;
            }

            if (File.Exists(dest))
            {
                var overwriteResult = MessageBox.Show(
                    "Destination file already exists. Do you want to overwrite it?",
                    "Confirm Overwrite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (overwriteResult != DialogResult.Yes)
                {
                    errorMessage = "Operation cancelled by user.";
                    return false;
                }
            }

            errorMessage = string.Empty;
            return true;
        }

        private async void btnCopy_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out string errorMessage))
            {
                if (errorMessage != "Operation cancelled by user.")
                {
                    MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            string sourcePath = txtSource.Text.Trim();
            string destPath = txtDestination.Text.Trim();

            ToggleControlsState(isCopying: true);
            progressBar.Value = 0;
            lblPercentage.Text = "0%";
            lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
            lblStatus.Text = "Copying in progress...";

            _cts = new CancellationTokenSource();

            var progress = new Progress<int>(percent =>
            {
                progressBar.Value = percent;
                lblPercentage.Text = $"{percent}%";
            });

            try
            {
                await Task.Run(() => CopyFileWithProgress(sourcePath, destPath, progress, _cts.Token));

                lblStatus.ForeColor = Color.FromArgb(22, 163, 74);
                lblStatus.Text = "File copied successfully!";
                MessageBox.Show("File copied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                if (File.Exists(destPath))
                {
                    File.Delete(destPath);
                }
                progressBar.Value = 0;
                lblPercentage.Text = "0%";
                lblStatus.ForeColor = Color.FromArgb(234, 88, 12);
                lblStatus.Text = "Copying cancelled.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                lblStatus.Text = "Error occurred during copying.";
                MessageBox.Show($"Error: {ex.Message}", "Copy Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                ToggleControlsState(isCopying: false);
            }
        }

        private void CopyFileWithProgress(string sourcePath, string destPath, IProgress<int> progress, CancellationToken token)
        {
            const int bufferSize = 81920;
            byte[] buffer = new byte[bufferSize];

            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize))
            using (FileStream destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize))
            {
                long totalBytes = sourceStream.Length;
                long totalBytesRead = 0;
                int lastReportedPercent = -1;
                int bytesRead;

                if (totalBytes == 0)
                {
                    progress.Report(100);
                    return;
                }

                while ((bytesRead = sourceStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    token.ThrowIfCancellationRequested();

                    destStream.Write(buffer, 0, bytesRead);
                    totalBytesRead += bytesRead;

                    int percent = (int)((totalBytesRead * 100L) / totalBytes);
                    if (percent != lastReportedPercent)
                    {
                        progress.Report(percent);
                        lastReportedPercent = percent;
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            btnCancel.Enabled = false;
            lblStatus.Text = "Cancelling...";
        }

        private void ToggleControlsState(bool isCopying)
        {
            btnCopy.Enabled = !isCopying;
            btnBrowseSource.Enabled = !isCopying;
            btnBrowseDest.Enabled = !isCopying;
            txtSource.Enabled = !isCopying;
            txtDestination.Enabled = !isCopying;
            btnCancel.Enabled = isCopying;
        }
    }
}
