using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Librarian_Menu : Form
    {
        private readonly int librarianID;

        public Librarian_Menu() : this(0)
        {
        }

        public Librarian_Menu(int librarianID)
        {
            InitializeComponent();
            this.librarianID = librarianID;
        }

        private void Librarian_Menu_Load(object sender, EventArgs e)
        {
            try
            {
                User user = new DatabaseManager().GetUser(librarianID);
                if (user == null)
                {
                    MessageBox.Show("Librarian account was not found or its access was revoked.");
                    new LogIn_Page().Show();
                    this.Close();
                    return;
                }
                lblWelcome.Text = "Welcome, " + user.Name;
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void OpenPage(Form page)
        {
            page.Show();
            this.Hide();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            OpenPage(new Return_Book_Page(librarianID));
        }

        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            OpenPage(new Manage_Books_Page(librarianID));
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            OpenPage(new Member_Management_Page(librarianID, "Librarian"));
        }

        private void btnReminders_Click(object sender, EventArgs e)
        {
            try
            {
                OperationResult result = new DatabaseManager().SendOverdueReminders();
                MessageBox.Show(result.Message, "Automated Notifications");
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LogIn_Page().Show();
            this.Close();
        }
    }
}
