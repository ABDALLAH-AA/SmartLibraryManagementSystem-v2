using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Manage_Books_Page : Form
    {
        private readonly int librarianID;
        private readonly PrintDocument printDocument = new PrintDocument();
        private string lastBarcode;
        private string lastTitle;
        private string lastLocation;

        public Manage_Books_Page() : this(0)
        {
        }

        public Manage_Books_Page(int librarianID)
        {
            InitializeComponent();
            this.librarianID = librarianID;
            printDocument.PrintPage += printDocument_PrintPage;
        }

        private void Manage_Books_Page_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Available");
            cmbStatus.Items.Add("Damaged");
            cmbStatus.Items.Add("Lost");
            cmbStatus.SelectedIndex = 0;
            LoadBooks(string.Empty);
        }

        private void LoadBooks(string keyword)
        {
            try
            {
                DataTable table = new DatabaseManager().SearchBooks(keyword);
                dgvBooks.DataSource = table;
                dgvBooks.Columns["BookID"].Visible = false;
                dgvBooks.Columns["BarcodeCode"].HeaderText = "Barcode";
                dgvBooks.Columns["ISBN"].HeaderText = "ISBN";
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            string title = txtNewTitle.Text.Trim();
            string author = txtNewAuthor.Text.Trim();
            string isbn = txtNewISBN.Text.Trim();
            string shelf = txtShelf.Text.Trim();
            string aisle = txtAisle.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author) ||
                string.IsNullOrEmpty(shelf) || string.IsNullOrEmpty(aisle))
            {
                MessageBox.Show("Title, Author, Shelf and Aisle are required. ISBN is optional.");
                return;
            }

            try
            {
                OperationResult result = new DatabaseManager().AddBook(title, author, isbn, shelf, aisle);
                if (!result.Success)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                lastBarcode = result.Value;
                lastTitle = title;
                lastLocation = "Shelf " + shelf + ", Aisle " + aisle;
                lblNewCode.Text = "New barcode: " + lastBarcode;

                txtNewTitle.Clear();
                txtNewAuthor.Clear();
                txtNewISBN.Clear();
                txtShelf.Clear();
                txtAisle.Clear();

                LoadBooks(string.Empty);
                MessageBox.Show(result.Message);
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        // Prints a simple label: title, location and the unique barcode code (type it or scan it).
        private void btnPrintLabel_Click(object sender, EventArgs e)
        {
            if (lastBarcode == null)
            {
                MessageBox.Show("Add a book first, then print its label.");
                return;
            }

            PrintDialog dialog = new PrintDialog();
            dialog.Document = printDocument;
            if (dialog.ShowDialog() == DialogResult.OK)
                printDocument.Print();
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            using (Font titleFont = new Font("Arial", 12, FontStyle.Bold))
            using (Font codeFont = new Font("Courier New", 20, FontStyle.Bold))
            using (Font textFont = new Font("Arial", 10))
            {
                e.Graphics.DrawRectangle(Pens.Black, 20, 20, 320, 160);
                e.Graphics.DrawString("Smart Library", titleFont, Brushes.Black, 30, 30);
                e.Graphics.DrawString(lastTitle, textFont, Brushes.Black, 30, 60);
                e.Graphics.DrawString(lastLocation, textFont, Brushes.Black, 30, 80);
                e.Graphics.DrawString(lastBarcode, codeFont, Brushes.Black, 30, 110);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks(txtSearch.Text.Trim());
        }

        private void btnSetStatus_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }

            try
            {
                string code = dgvBooks.CurrentRow.Cells["BarcodeCode"].Value.ToString();
                string newStatus = cmbStatus.SelectedItem.ToString();
                OperationResult result = new DatabaseManager().UpdateBookStatus(code, newStatus);
                MessageBox.Show(result.Message);
                LoadBooks(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Librarian_Menu(librarianID).Show();
            this.Close();
        }
    }
}
