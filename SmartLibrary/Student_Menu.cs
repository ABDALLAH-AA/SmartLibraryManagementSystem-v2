using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Student_Menu : Form
    {
        private readonly int studentID;

        public Student_Menu() : this(0)
        {
        }

        public Student_Menu(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void Student_Menu_Load(object sender, EventArgs e)
        {
            try
            {
                Student student = new DatabaseManager().GetStudent(studentID);
                if (student == null)
                {
                    MessageBox.Show("Student account was not found.");
                    this.Close();
                    return;
                }

                lblWelcome.Text = "Welcome, " + student.Name;
                lblStatus.Text = student.IsSuspended
                    ? "Account status: SUSPENDED (borrowing and bookings are blocked)"
                    : "Account status: Active";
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            OpenPage(new Search_Books_Page(studentID));
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            OpenPage(new Borrow_Book_Page(studentID));
        }

        private void btnMyLoans_Click(object sender, EventArgs e)
        {
            OpenPage(new My_Loans_Page(studentID));
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenPage(new History_Page(studentID));
        }

        private void btnPayFine_Click(object sender, EventArgs e)
        {
            OpenPage(new Pay_Fine_Page(studentID));
        }

        private void btnResource_Click(object sender, EventArgs e)
        {
            OpenPage(new Resource_Booking_Page(studentID));
        }

        private void btnMembership_Click(object sender, EventArgs e)
        {
            OpenPage(new Membership_Page(studentID));
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            OpenPage(new Notifications_Page(studentID));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LogIn_Page().Show();
            this.Close();
        }
    }
}
