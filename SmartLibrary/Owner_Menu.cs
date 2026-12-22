using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Owner_Menu : Form
    {
        private readonly int ownerID;

        public Owner_Menu() : this(0)
        {
        }

        public Owner_Menu(int ownerID)
        {
            InitializeComponent();
            this.ownerID = ownerID;
        }

        private void Owner_Menu_Load(object sender, EventArgs e)
        {
            try
            {
                User user = new DatabaseManager().GetUser(ownerID);
                if (user == null)
                {
                    MessageBox.Show("Owner account was not found.");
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

        private void btnMembers_Click(object sender, EventArgs e)
        {
            OpenPage(new Member_Management_Page(ownerID, "LibraryOwner"));
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenPage(new Reports_Page(ownerID));
        }

        private void btnPolicies_Click(object sender, EventArgs e)
        {
            OpenPage(new Policy_Page(ownerID));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LogIn_Page().Show();
            this.Close();
        }
    }
}
