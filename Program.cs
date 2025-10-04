// Author - Chandler Black
// Version - BETA v2

// Need to make it so that It will check if the user is backup using onedrive or not and chose the right file path depending on which that is



using System;
using System.Windows.Forms;

namespace DataScraperApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var passwordForm = new PasswordForm())
            {
                if (passwordForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new DataScraperGUI());
                }
            }
        }
    }
}
