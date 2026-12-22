using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Notifications_Page : Form
    {
        private readonly int userID;

        public Notifications_Page() : this(0)
        {
        }

        public Notifications_Page(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void Notifications_Page_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable table = new DatabaseManager().GetNotifications(userID);
                dgvNotifications.DataSource = table;
                dgvNotifications.Columns["NotificationID"].Visible = false;
                dgvNotifications.Columns["Message"].HeaderText = "Message";
                dgvNotifications.Columns["SentDate"].HeaderText = "Sent";
                dgvNotifications.Columns["SentDate"].FillWeight = 40;
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Student_Menu(userID).Show();
            this.Close();
        }
    }
}
