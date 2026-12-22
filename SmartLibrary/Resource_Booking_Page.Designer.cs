namespace SmartLibrary
{
    partial class Resource_Booking_Page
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
            this.dgvResources = new System.Windows.Forms.DataGridView();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(720, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Study Rooms and Digital Resources";
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // dgvResources
            // 
            this.dgvResources.Location = new System.Drawing.Point(20, 60);
            this.dgvResources.Name = "dgvResources";
            this.dgvResources.Size = new System.Drawing.Size(720, 220);
            this.dgvResources.TabIndex = 1;
            this.dgvResources.AllowUserToAddRows = false;
            this.dgvResources.AllowUserToDeleteRows = false;
            this.dgvResources.AllowUserToResizeRows = false;
            this.dgvResources.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResources.BackgroundColor = System.Drawing.Color.White;
            this.dgvResources.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvResources.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResources.MultiSelect = false;
            this.dgvResources.ReadOnly = true;
            this.dgvResources.RowHeadersVisible = false;
            this.dgvResources.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // lblStart
            // 
            this.lblStart.Location = new System.Drawing.Point(20, 300);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(120, 25);
            this.lblStart.TabIndex = 2;
            this.lblStart.Text = "Start:";
            this.lblStart.AutoSize = false;
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(150, 297);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(300, 27);
            this.dtpStart.TabIndex = 3;
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.CustomFormat = "dd/MM/yyyy HH:mm";
            // 
            // lblEnd
            // 
            this.lblEnd.Location = new System.Drawing.Point(20, 340);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(120, 25);
            this.lblEnd.TabIndex = 4;
            this.lblEnd.Text = "End:";
            this.lblEnd.AutoSize = false;
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new System.Drawing.Point(150, 337);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(300, 27);
            this.dtpEnd.TabIndex = 5;
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.CustomFormat = "dd/MM/yyyy HH:mm";
            // 
            // lblInfo
            // 
            this.lblInfo.Location = new System.Drawing.Point(20, 380);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(720, 60);
            this.lblInfo.TabIndex = 6;
            this.lblInfo.Text = "Select a resource and a time, then press Book.";
            this.lblInfo.AutoSize = false;
            // 
            // btnBook
            // 
            this.btnBook.Location = new System.Drawing.Point(20, 450);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(300, 38);
            this.btnBook.TabIndex = 7;
            this.btnBook.Text = "Book Selected Resource";
            this.btnBook.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBook.FlatAppearance.BorderSize = 0;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(560, 450);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(180, 38);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back to Menu";
            this.btnBack.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Resource_Booking_Page
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 510);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvResources);
            this.Controls.Add(this.lblStart);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.lblEnd);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnBook);
            this.Controls.Add(this.btnBack);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Resource_Booking_Page";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Study Rooms and Digital Resources";
            this.FormClosed += (s, e) => Program.ExitIfNoVisibleWindows((System.Windows.Forms.Form)s);
            this.Load += new System.EventHandler(this.Resource_Booking_Page_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvResources;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnBack;
    }
}
