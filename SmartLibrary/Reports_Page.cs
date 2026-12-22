using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Reports_Page : Form
    {
        private readonly int ownerID;

        public Reports_Page() : this(0)
        {
        }

        public Reports_Page(int ownerID)
        {
            InitializeComponent();
            this.ownerID = ownerID;
        }

        private void Reports_Page_Load(object sender, EventArgs e)
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.Add("Library Overview");
            cmbReportType.Items.Add("Loans in Period");
            cmbReportType.Items.Add("Overdue Loans (as of today)");
            cmbReportType.Items.Add("Fines in Period");
            cmbReportType.Items.Add("Reservations in Period");
            cmbReportType.Items.Add("Study Room & Digital Bookings in Period");
            cmbReportType.Items.Add("Membership Status");
            cmbReportType.Items.Add("Book Inventory");
            cmbReportType.SelectedIndex = 0;

            DateTime today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;

            LoadSummary();
            GenerateSelectedReport();
        }

        private void LoadSummary()
        {
            try
            {
                DataRow s = new DatabaseManager().GetLibrarySummary();
                lblSummary.Text = string.Format(
                    "Students: {0}     Books (copies): {1}     Available: {2}     Borrowed: {3}\n" +
                    "Active loans: {4}     Overdue loans: {5}     Reservations: {6}     Study room/digital bookings: {7}\n" +
                    "Outstanding fines: {8:0.00} EGP     Paid fines: {9:0.00} EGP\n" +
                    "Active memberships: {10}     Expired memberships: {11}",
                    s["TotalStudents"], s["TotalBooks"], s["AvailableBooks"], s["BorrowedBooks"],
                    s["ActiveLoans"], s["OverdueLoans"], s["ActiveReservations"], s["ActiveBookings"],
                    s["OutstandingFines"], s["PaidFines"], s["ActiveMemberships"], s["ExpiredMemberships"]);
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void GenerateSelectedReport()
        {
            if (cmbReportType.SelectedItem == null)
                return;

            try
            {
                DataTable table = new DatabaseManager().GenerateReport(
                    ownerID, cmbReportType.SelectedItem.ToString(), dtpFrom.Value, dtpTo.Value);
                dgvReport.DataSource = table;
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date must be before or equal to the 'To' date.");
                return;
            }

            GenerateSelectedReport();
            LoadSummary();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Owner_Menu(ownerID).Show();
            this.Close();
        }
    }
}
