using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class LogIn_Page : Form
    {
        public LogIn_Page()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Email and Password must be filled.");
                return;
            }

            try
            {
                User user = new DatabaseManager().Login(email, password);
                if (user == null)
                {
                    MessageBox.Show("Invalid Login! Please try again.");
                    return;
                }

                Form nextPage;
                if (user.Role == "Student")
                {
                    Student student = (Student)user;
                    if (student.IsSuspended)
                        MessageBox.Show("Your account is suspended. You can browse, but borrowing and bookings are blocked until the library restores it.");
                    nextPage = new Student_Menu(student.UserID);
                }
                else if (user.Role == "Librarian")
                {
                    nextPage = new Librarian_Menu(user.UserID);
                }
                else
                {
                    nextPage = new Owner_Menu(user.UserID);
                }

                nextPage.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            new Registration_Page().Show();
            this.Hide();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            new ResetPassword_Page().Show();
            this.Hide();
        }
    }
}
