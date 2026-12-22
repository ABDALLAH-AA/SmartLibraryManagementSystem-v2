using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LogIn_Page());
        }

        // The app stays alive while any window is visible. When the last visible window
        // closes (for example the user presses X on a page), the whole application exits.
        public static void ExitIfNoVisibleWindows(Form closingForm)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form != closingForm && form.Visible)
                    return;
            }
            Application.Exit();
        }

        public static void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show("Database error: " + ex.Message +
                "\n\nCheck the connection string in App.config and make sure SmartLibraryDB was created with SmartLibraryDB.sql.",
                "Smart Library", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) &&
                   System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
