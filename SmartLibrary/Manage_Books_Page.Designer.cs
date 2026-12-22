namespace SmartLibrary
{
    partial class Manage_Books_Page
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAddHeader = new System.Windows.Forms.Label();
            this.lblNewTitle = new System.Windows.Forms.Label();
            this.txtNewTitle = new System.Windows.Forms.TextBox();
            this.lblNewAuthor = new System.Windows.Forms.Label();
            this.txtNewAuthor = new System.Windows.Forms.TextBox();
            this.lblNewISBN = new System.Windows.Forms.Label();
            this.txtNewISBN = new System.Windows.Forms.TextBox();
            this.lblShelf = new System.Windows.Forms.Label();
            this.txtShelf = new System.Windows.Forms.TextBox();
            this.lblAisle = new System.Windows.Forms.Label();
            this.txtAisle = new System.Windows.Forms.TextBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.lblNewCode = new System.Windows.Forms.Label();
            this.btnPrintLabel = new System.Windows.Forms.Button();
            this.lblSearchHeader = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.lblSetStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSetStatus = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(860, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Books";
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // lblAddHeader
            // 
            this.lblAddHeader.Location = new System.Drawing.Point(20, 55);
            this.lblAddHeader.Name = "lblAddHeader";
            this.lblAddHeader.Size = new System.Drawing.Size(400, 25);
            this.lblAddHeader.TabIndex = 1;
            this.lblAddHeader.Text = "Add New Book";
            this.lblAddHeader.AutoSize = false;
            this.lblAddHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // lblNewTitle
            // 
            this.lblNewTitle.Location = new System.Drawing.Point(20, 88);
            this.lblNewTitle.Name = "lblNewTitle";
            this.lblNewTitle.Size = new System.Drawing.Size(110, 25);
            this.lblNewTitle.TabIndex = 2;
            this.lblNewTitle.Text = "Title:";
            this.lblNewTitle.AutoSize = false;
            // 
            // txtNewTitle
            // 
            this.txtNewTitle.Location = new System.Drawing.Point(130, 85);
            this.txtNewTitle.Name = "txtNewTitle";
            this.txtNewTitle.Size = new System.Drawing.Size(300, 27);
            this.txtNewTitle.TabIndex = 3;
            // 
            // lblNewAuthor
            // 
            this.lblNewAuthor.Location = new System.Drawing.Point(460, 88);
            this.lblNewAuthor.Name = "lblNewAuthor";
            this.lblNewAuthor.Size = new System.Drawing.Size(80, 25);
            this.lblNewAuthor.TabIndex = 4;
            this.lblNewAuthor.Text = "Author:";
            this.lblNewAuthor.AutoSize = false;
            // 
            // txtNewAuthor
            // 
            this.txtNewAuthor.Location = new System.Drawing.Point(545, 85);
            this.txtNewAuthor.Name = "txtNewAuthor";
            this.txtNewAuthor.Size = new System.Drawing.Size(300, 27);
            this.txtNewAuthor.TabIndex = 5;
            // 
            // lblNewISBN
            // 
            this.lblNewISBN.Location = new System.Drawing.Point(20, 128);
            this.lblNewISBN.Name = "lblNewISBN";
            this.lblNewISBN.Size = new System.Drawing.Size(110, 25);
            this.lblNewISBN.TabIndex = 6;
            this.lblNewISBN.Text = "ISBN:";
            this.lblNewISBN.AutoSize = false;
            // 
            // txtNewISBN
            // 
            this.txtNewISBN.Location = new System.Drawing.Point(130, 125);
            this.txtNewISBN.Name = "txtNewISBN";
            this.txtNewISBN.Size = new System.Drawing.Size(300, 27);
            this.txtNewISBN.TabIndex = 7;
            // 
            // lblShelf
            // 
            this.lblShelf.Location = new System.Drawing.Point(460, 128);
            this.lblShelf.Name = "lblShelf";
            this.lblShelf.Size = new System.Drawing.Size(80, 25);
            this.lblShelf.TabIndex = 8;
            this.lblShelf.Text = "Shelf:";
            this.lblShelf.AutoSize = false;
            // 
            // txtShelf
            // 
            this.txtShelf.Location = new System.Drawing.Point(545, 125);
            this.txtShelf.Name = "txtShelf";
            this.txtShelf.Size = new System.Drawing.Size(120, 27);
            this.txtShelf.TabIndex = 9;
            // 
            // lblAisle
            // 
            this.lblAisle.Location = new System.Drawing.Point(680, 128);
            this.lblAisle.Name = "lblAisle";
            this.lblAisle.Size = new System.Drawing.Size(60, 25);
            this.lblAisle.TabIndex = 10;
            this.lblAisle.Text = "Aisle:";
            this.lblAisle.AutoSize = false;
            // 
            // txtAisle
            // 
            this.txtAisle.Location = new System.Drawing.Point(745, 125);
            this.txtAisle.Name = "txtAisle";
            this.txtAisle.Size = new System.Drawing.Size(100, 27);
            this.txtAisle.TabIndex = 11;
            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(130, 165);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(260, 36);
            this.btnAddBook.TabIndex = 12;
            this.btnAddBook.Text = "Add Book and Generate Barcode";
            this.btnAddBook.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAddBook.FlatAppearance.BorderSize = 0;
            this.btnAddBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook.ForeColor = System.Drawing.Color.White;
            this.btnAddBook.UseVisualStyleBackColor = false;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // lblNewCode
            // 
            this.lblNewCode.Location = new System.Drawing.Point(400, 165);
            this.lblNewCode.Name = "lblNewCode";
            this.lblNewCode.Size = new System.Drawing.Size(470, 36);
            this.lblNewCode.TabIndex = 13;
            this.lblNewCode.Text = "";
            this.lblNewCode.AutoSize = false;
            this.lblNewCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // btnPrintLabel
            // 
            this.btnPrintLabel.Location = new System.Drawing.Point(130, 208);
            this.btnPrintLabel.Name = "btnPrintLabel";
            this.btnPrintLabel.Size = new System.Drawing.Size(200, 30);
            this.btnPrintLabel.TabIndex = 14;
            this.btnPrintLabel.Text = "Print Label";
            this.btnPrintLabel.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPrintLabel.FlatAppearance.BorderSize = 0;
            this.btnPrintLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintLabel.ForeColor = System.Drawing.Color.White;
            this.btnPrintLabel.UseVisualStyleBackColor = false;
            this.btnPrintLabel.Click += new System.EventHandler(this.btnPrintLabel_Click);
            // 
            // lblSearchHeader
            // 
            this.lblSearchHeader.Location = new System.Drawing.Point(20, 255);
            this.lblSearchHeader.Name = "lblSearchHeader";
            this.lblSearchHeader.Size = new System.Drawing.Size(400, 25);
            this.lblSearchHeader.TabIndex = 15;
            this.lblSearchHeader.Text = "Find and Update Copies";
            this.lblSearchHeader.AutoSize = false;
            this.lblSearchHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // lblSearch
            // 
            this.lblSearch.Location = new System.Drawing.Point(20, 288);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(80, 25);
            this.lblSearch.TabIndex = 16;
            this.lblSearch.Text = "Search:";
            this.lblSearch.AutoSize = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(100, 285);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(500, 27);
            this.txtSearch.TabIndex = 17;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(620, 283);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 31);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "Search";
            this.btnSearch.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dgvBooks
            // 
            this.dgvBooks.Location = new System.Drawing.Point(20, 320);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.Size = new System.Drawing.Size(860, 230);
            this.dgvBooks.TabIndex = 19;
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.AllowUserToResizeRows = false;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.BackgroundColor = System.Drawing.Color.White;
            this.dgvBooks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.RowHeadersVisible = false;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // lblSetStatus
            // 
            this.lblSetStatus.Location = new System.Drawing.Point(20, 565);
            this.lblSetStatus.Name = "lblSetStatus";
            this.lblSetStatus.Size = new System.Drawing.Size(130, 25);
            this.lblSetStatus.TabIndex = 20;
            this.lblSetStatus.Text = "New status:";
            this.lblSetStatus.AutoSize = false;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Location = new System.Drawing.Point(150, 562);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(180, 27);
            this.cmbStatus.TabIndex = 21;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            // 
            // btnSetStatus
            // 
            this.btnSetStatus.Location = new System.Drawing.Point(350, 560);
            this.btnSetStatus.Name = "btnSetStatus";
            this.btnSetStatus.Size = new System.Drawing.Size(240, 36);
            this.btnSetStatus.TabIndex = 22;
            this.btnSetStatus.Text = "Set Status for Selected Copy";
            this.btnSetStatus.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSetStatus.FlatAppearance.BorderSize = 0;
            this.btnSetStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetStatus.ForeColor = System.Drawing.Color.White;
            this.btnSetStatus.UseVisualStyleBackColor = false;
            this.btnSetStatus.Click += new System.EventHandler(this.btnSetStatus_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(700, 590);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(180, 36);
            this.btnBack.TabIndex = 23;
            this.btnBack.Text = "Back to Menu";
            this.btnBack.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Manage_Books_Page
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 640);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblAddHeader);
            this.Controls.Add(this.lblNewTitle);
            this.Controls.Add(this.txtNewTitle);
            this.Controls.Add(this.lblNewAuthor);
            this.Controls.Add(this.txtNewAuthor);
            this.Controls.Add(this.lblNewISBN);
            this.Controls.Add(this.txtNewISBN);
            this.Controls.Add(this.lblShelf);
            this.Controls.Add(this.txtShelf);
            this.Controls.Add(this.lblAisle);
            this.Controls.Add(this.txtAisle);
            this.Controls.Add(this.btnAddBook);
            this.Controls.Add(this.lblNewCode);
            this.Controls.Add(this.btnPrintLabel);
            this.Controls.Add(this.lblSearchHeader);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.lblSetStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnSetStatus);
            this.Controls.Add(this.btnBack);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Manage_Books_Page";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Books";
            this.FormClosed += (s, e) => Program.ExitIfNoVisibleWindows((System.Windows.Forms.Form)s);
            this.Load += new System.EventHandler(this.Manage_Books_Page_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAddHeader;
        private System.Windows.Forms.Label lblNewTitle;
        private System.Windows.Forms.TextBox txtNewTitle;
        private System.Windows.Forms.Label lblNewAuthor;
        private System.Windows.Forms.TextBox txtNewAuthor;
        private System.Windows.Forms.Label lblNewISBN;
        private System.Windows.Forms.TextBox txtNewISBN;
        private System.Windows.Forms.Label lblShelf;
        private System.Windows.Forms.TextBox txtShelf;
        private System.Windows.Forms.Label lblAisle;
        private System.Windows.Forms.TextBox txtAisle;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Label lblNewCode;
        private System.Windows.Forms.Button btnPrintLabel;
        private System.Windows.Forms.Label lblSearchHeader;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Label lblSetStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSetStatus;
        private System.Windows.Forms.Button btnBack;
    }
}
