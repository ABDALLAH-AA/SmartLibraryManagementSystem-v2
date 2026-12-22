using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Pay_Fine_Page : Form
    {
        private readonly int studentID;

        public Pay_Fine_Page() : this(0)
        {
        }

        public Pay_Fine_Page(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void Pay_Fine_Page_Load(object sender, EventArgs e)
        {
            LoadFines();
        }

        private void LoadFines()
        {
            try
            {
                DataTable table = new DatabaseManager().GetOutstandingFines(studentID);
                dgvFines.DataSource = table;
                dgvFines.Columns["FineID"].Visible = false;
                dgvFines.Columns["LoanID"].Visible = false;
                dgvFines.Columns["BookTitle"].HeaderText = "Book";
                dgvFines.Columns["Amount"].HeaderText = "Amount (EGP)";
                dgvFines.Columns["FineDate"].HeaderText = "Fine Date";

                decimal total = 0;
                foreach (DataRow row in table.Rows)
                    total += (decimal)row["Amount"];
                lblTotal.Text = string.Format("Total unpaid: {0:0.00} EGP", total);
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvFines.CurrentRow == null)
            {
                MessageBox.Show("Please select a fine to pay.");
                return;
            }

            int fineID = Convert.ToInt32(dgvFines.CurrentRow.Cells["FineID"].Value);
            string amount = Convert.ToDecimal(dgvFines.CurrentRow.Cells["Amount"].Value).ToString("0.00");

            DialogResult confirm = MessageBox.Show(
                "Simulate a payment of " + amount + " EGP for this fine?", "Confirm Payment",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                OperationResult result = new DatabaseManager().PayFine(studentID, fineID);
                MessageBox.Show(result.Message, result.Success ? "Payment Confirmed" : "Payment Failed");
                LoadFines();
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
