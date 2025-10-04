// // Author - Chandler Black
// // Version - BETA v2


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace DataScraperApp
{
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public partial class DataScraperGUI : Form
    {
        private BackgroundWorker backgroundWorker = new BackgroundWorker();
        private List<string> errorMessages = new List<string>();

        public DataScraperGUI()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "DataScraper";
            this.Size = new System.Drawing.Size(400, 200);

            Label userNameLabel = new Label
            {
                Text = "Enter username (first.last):",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };
            TextBox userNameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(200, 20),
                Width = 150
            };
            Button startButton = new Button
            {
                Text = "Start",
                Location = new System.Drawing.Point(150, 100)
            };
            ProgressBar progressBar = new ProgressBar
            {
                Location = new System.Drawing.Point(20, 60),
                Width = 330
            };
            Button viewErrorsButton = new Button
            {
                Text = "View Errors",
                Location = new System.Drawing.Point(150, 130)
            };

            this.Controls.Add(userNameLabel);
            this.Controls.Add(userNameTextBox);
            this.Controls.Add(startButton);
            this.Controls.Add(progressBar);
            this.Controls.Add(viewErrorsButton);

            startButton.Click += (sender, e) =>
            {
                startButton.Enabled = false;
                backgroundWorker.RunWorkerAsync(userNameTextBox.Text);
            };

            viewErrorsButton.Click += (sender, e) =>
            {
                if (errorMessages.Count > 0)
                {
                    MessageBox.Show(string.Join(Environment.NewLine, errorMessages), "Errors Encountered");
                }
                else
                {
                    MessageBox.Show("No errors encountered.");
                }
            };

            backgroundWorker.DoWork += (sender, e) =>
            {
                Copy.ProgressReportDelegate reportProgress = percentage =>
                {
                    progressBar.Invoke(new Action(() => progressBar.Value = percentage));
                };

                Copy.ErrorReportDelegate reportError = errorMessage =>
                {
                    errorMessages.Add(errorMessage);
                };

                string userName = e.Argument.ToString();
                Copy.CopyFiles(userName, reportProgress, reportError);
            };

            backgroundWorker.RunWorkerCompleted += (sender, e) =>
            {
                startButton.Enabled = true;
                progressBar.Value = 0;
            };
        }

        private string GetDebuggerDisplay()
        {
            return ToString();
        }
    }
}