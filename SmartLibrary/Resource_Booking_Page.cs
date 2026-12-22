using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Resource_Booking_Page : Form
    {
        private readonly int studentID;

        public Resource_Booking_Page() : this(0)
        {
        }

        public Resource_Booking_Page(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void Resource_Booking_Page_Load(object sender, EventArgs e)
        {
            DateTime nextHour = DateTime.Now.AddHours(1);
            dtpStart.Value = new DateTime(nextHour.Year, nextHour.Month, nextHour.Day, nextHour.Hour, 0, 0);
            dtpEnd.Value = dtpStart.Value.AddHours(1);

            try
            {
                DataTable table = new DatabaseManager().GetResources();
                dgvResources.DataSource = table;
                dgvResources.Columns["ResourceID"].Visible = false;
                dgvResources.Columns["AccessInfo"].HeaderText = "Access / Notes";
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (dgvResources.CurrentRow == null)
            {
                MessageBox.Show("Please select a study room or digital resource.");
                return;
            }

            try
            {
                int resourceID = Convert.ToInt32(dgvResources.CurrentRow.Cells["ResourceID"].Value);
                OperationResult result = new DatabaseManager().BookResource(studentID, resourceID, dtpStart.Value, dtpEnd.Value);
                lblInfo.Text = result.Message;
                MessageBox.Show(result.Message, result.Success ? "Booking Confirmed" : "Booking Failed");
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Student_Menu(studentID).Show();
            this.Close();
        }
    }
}
