// Author - Chandler Black
// Version - BETA v2

using System;
using System.Windows.Forms;

namespace DataScraperApp
{
    public partial class PasswordForm : Form
    {
        public string Password { get; private set; }
        private const string CorrectPassword = "H3lloTHereD@ta589"; // Set your password here

        public PasswordForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Password Required";
            this.Size = new System.Drawing.Size(300, 150);

            Label passwordLabel = new Label
            {
                Text = "Enter password:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(passwordLabel);

            TextBox passwordTextBox = new TextBox
            {
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(240, 20),
                UseSystemPasswordChar = true
            };
            this.Controls.Add(passwordTextBox);

            Button okButton = new Button
            {
                Text = "OK",
                Location = new System.Drawing.Point(185, 80),
                Size = new System.Drawing.Size(75, 30)
            };
            this.Controls.Add(okButton);

            okButton.Click += (sender, e) =>
            {
                if (passwordTextBox.Text == CorrectPassword)
                {
                    Password = passwordTextBox.Text;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Incorrect password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    passwordTextBox.Clear();
                }
            };
        }
    }
}
