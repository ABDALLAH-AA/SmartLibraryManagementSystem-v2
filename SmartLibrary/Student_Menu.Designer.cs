namespace SmartLibrary
{
    partial class Student_Menu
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.btnMyLoans = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnPayFine = new System.Windows.Forms.Button();
            this.btnResource = new System.Windows.Forms.Button();
            this.btnMembership = new System.Windows.Forms.Button();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.Location = new System.Drawing.Point(20, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(460, 35);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome";
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(20, 50);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(460, 25);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "";
            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(100, 95);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(300, 38);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search Books";
            this.btnSearch.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnBorrow
            // 
            this.btnBorrow.Location = new System.Drawing.Point(100, 140);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Size = new System.Drawing.Size(300, 38);
            this.btnBorrow.TabIndex = 3;
            this.btnBorrow.Text = "Borrow Book";
            this.btnBorrow.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBorrow.FlatAppearance.BorderSize = 0;
            this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrow.ForeColor = System.Drawing.Color.White;
            this.btnBorrow.UseVisualStyleBackColor = false;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            // 
            // btnMyLoans
            // 
            this.btnMyLoans.Location = new System.Drawing.Point(100, 185);
            this.btnMyLoans.Name = "btnMyLoans";
            this.btnMyLoans.Size = new System.Drawing.Size(300, 38);
            this.btnMyLoans.TabIndex = 4;
            this.btnMyLoans.Text = "My Active Loans (Renew / Return Date)";
            this.btnMyLoans.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMyLoans.FlatAppearance.BorderSize = 0;
            this.btnMyLoans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyLoans.ForeColor = System.Drawing.Color.White;
            this.btnMyLoans.UseVisualStyleBackColor = false;
            this.btnMyLoans.Click += new System.EventHandler(this.btnMyLoans_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Location = new System.Drawing.Point(100, 230);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(300, 38);
            this.btnHistory.TabIndex = 5;
            this.btnHistory.Text = "Borrowing History";
            this.btnHistory.BackColor = System.Drawing.Color.SteelBlue;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnPayFine
            // 
            this.btnPayFine.Location = new System.Drawing.Point(100, 275);
            this.btnPayFine.Name = "btnPayFine";
            this.btnPayFine.Size = new System.Drawing.Size(300, 38);
            this.btnPayFine.TabIndex = 6;
            this.btnPayFine.Text = "Pay Overdue Fine";
            this.btnPayFine.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPayFine.FlatAppearance.BorderSize = 0;
            this.btnPayFine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayFine.ForeColor = System.Drawing.Color.White;
            this.btnPayFine.UseVisualStyleBackColor = false;
            this.btnPayFine.Click += new System.EventHandler(this.btnPayFine_Click);
            // 
            // btnResource
            // 
            this.btnResource.Location = new System.Drawing.Point(100, 320);
            this.btnResource.Name = "btnResource";
            this.btnResource.Size = new System.Drawing.Size(300, 38);
            this.btnResource.TabIndex = 7;
            this.btnResource.Text = "Study Room / Digital Resource";
            this.btnResource.BackColor = System.Drawing.Color.SteelBlue;
            this.btnResource.FlatAppearance.BorderSize = 0;
            this.btnResource.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResource.ForeColor = System.Drawing.Color.White;
            this.btnResource.UseVisualStyleBackColor = false;
            this.btnResource.Click += new System.EventHandler(this.btnResource_Click);
            // 
            // btnMembership
            // 
            this.btnMembership.Location = new System.Drawing.Point(100, 365);
            this.btnMembership.Name = "btnMembership";
            this.btnMembership.Size = new System.Drawing.Size(300, 38);
            this.btnMembership.TabIndex = 8;
            this.btnMembership.Text = "Membership";
            this.btnMembership.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMembership.FlatAppearance.BorderSize = 0;
            this.btnMembership.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMembership.ForeColor = System.Drawing.Color.White;
            this.btnMembership.UseVisualStyleBackColor = false;
            this.btnMembership.Click += new System.EventHandler(this.btnMembership_Click);
            // 
            // btnNotifications
            // 
            this.btnNotifications.Location = new System.Drawing.Point(100, 410);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(300, 38);
            this.btnNotifications.TabIndex = 9;
            this.btnNotifications.Text = "Notifications";
            this.btnNotifications.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNotifications.FlatAppearance.BorderSize = 0;
            this.btnNotifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotifications.ForeColor = System.Drawing.Color.White;
            this.btnNotifications.UseVisualStyleBackColor = false;
            this.btnNotifications.Click += new System.EventHandler(this.btnNotifications_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(100, 455);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(300, 38);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.BackColor = System.Drawing.Color.Brown;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // Student_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 520);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnBorrow);
            this.Controls.Add(this.btnMyLoans);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnPayFine);
            this.Controls.Add(this.btnResource);
            this.Controls.Add(this.btnMembership);
            this.Controls.Add(this.btnNotifications);
            this.Controls.Add(this.btnLogout);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Student_Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Dashboard";
            this.FormClosed += (s, e) => Program.ExitIfNoVisibleWindows((System.Windows.Forms.Form)s);
            this.Load += new System.EventHandler(this.Student_Menu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.Button btnMyLoans;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnPayFine;
        private System.Windows.Forms.Button btnResource;
        private System.Windows.Forms.Button btnMembership;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Button btnLogout;
    }
}
