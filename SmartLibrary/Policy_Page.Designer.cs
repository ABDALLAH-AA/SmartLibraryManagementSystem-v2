namespace SmartLibrary
{
    partial class Policy_Page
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
            this.lblPolicyHeader = new System.Windows.Forms.Label();
            this.lblMaxLoans = new System.Windows.Forms.Label();
            this.numMaxLoans = new System.Windows.Forms.NumericUpDown();
            this.lblLoanPeriod = new System.Windows.Forms.Label();
            this.numLoanPeriod = new System.Windows.Forms.NumericUpDown();
            this.lblFinePerDay = new System.Windows.Forms.Label();
            this.numFinePerDay = new System.Windows.Forms.NumericUpDown();
            this.lblMaxRenewals = new System.Windows.Forms.Label();
            this.numMaxRenewals = new System.Windows.Forms.NumericUpDown();
            this.btnSavePolicy = new System.Windows.Forms.Button();
            this.lblRolesHeader = new System.Windows.Forms.Label();
            this.dgvStaff = new System.Windows.Forms.DataGridView();
            this.lblStaffName = new System.Windows.Forms.Label();
            this.txtStaffName = new System.Windows.Forms.TextBox();
            this.lblStaffEmail = new System.Windows.Forms.Label();
            this.txtStaffEmail = new System.Windows.Forms.TextBox();
            this.lblStaffPassword = new System.Windows.Forms.Label();
            this.txtStaffPassword = new System.Windows.Forms.TextBox();
            this.lblEmployeeID = new System.Windows.Forms.Label();
            this.txtEmployeeID = new System.Windows.Forms.TextBox();
            this.btnAddLibrarian = new System.Windows.Forms.Button();
            this.btnRevoke = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(860, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Library Policies and Roles";
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // lblPolicyHeader
            // 
            this.lblPolicyHeader.Location = new System.Drawing.Point(20, 55);
            this.lblPolicyHeader.Name = "lblPolicyHeader";
            this.lblPolicyHeader.Size = new System.Drawing.Size(400, 25);
            this.lblPolicyHeader.TabIndex = 1;
            this.lblPolicyHeader.Text = "Loan and Fine Policy";
            this.lblPolicyHeader.AutoSize = false;
            this.lblPolicyHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // lblMaxLoans
            // 
            this.lblMaxLoans.Location = new System.Drawing.Point(20, 92);
            this.lblMaxLoans.Name = "lblMaxLoans";
            this.lblMaxLoans.Size = new System.Drawing.Size(210, 25);
            this.lblMaxLoans.TabIndex = 2;
            this.lblMaxLoans.Text = "Maximum loans per student:";
            this.lblMaxLoans.AutoSize = false;
            // 
            // numMaxLoans
            // 
            this.numMaxLoans.Location = new System.Drawing.Point(230, 89);
            this.numMaxLoans.Name = "numMaxLoans";
            this.numMaxLoans.Size = new System.Drawing.Size(100, 27);
            this.numMaxLoans.TabIndex = 3;
            this.numMaxLoans.Minimum = 1M;
            this.numMaxLoans.Maximum = 50M;
            this.numMaxLoans.DecimalPlaces = 0;
            // 
            // lblLoanPeriod
            // 
            this.lblLoanPeriod.Location = new System.Drawing.Point(360, 92);
            this.lblLoanPeriod.Name = "lblLoanPeriod";
            this.lblLoanPeriod.Size = new System.Drawing.Size(180, 25);
            this.lblLoanPeriod.TabIndex = 4;
            this.lblLoanPeriod.Text = "Loan period (days):";
            this.lblLoanPeriod.AutoSize = false;
            // 
            // numLoanPeriod
            // 
            this.numLoanPeriod.Location = new System.Drawing.Point(540, 89);
            this.numLoanPeriod.Name = "numLoanPeriod";
            this.numLoanPeriod.Size = new System.Drawing.Size(100, 27);
            this.numLoanPeriod.TabIndex = 5;
            this.numLoanPeriod.Minimum = 1M;
            this.numLoanPeriod.Maximum = 365M;
            this.numLoanPeriod.DecimalPlaces = 0;
            // 
            // lblFinePerDay
            // 
            this.lblFinePerDay.Location = new System.Drawing.Point(20, 130);
            this.lblFinePerDay.Name = "lblFinePerDay";
            this.lblFinePerDay.Size = new System.Drawing.Size(210, 25);
            this.lblFinePerDay.TabIndex = 6;
            this.lblFinePerDay.Text = "Fine per overdue day:";
            this.lblFinePerDay.AutoSize = false;
            // 
            // numFinePerDay
            // 
            this.numFinePerDay.Location = new System.Drawing.Point(230, 127);
            this.numFinePerDay.Name = "numFinePerDay";
            this.numFinePerDay.Size = new System.Drawing.Size(100, 27);
            this.numFinePerDay.TabIndex = 7;
            this.numFinePerDay.Minimum = 0M;
            this.numFinePerDay.Maximum = 1000M;
            this.numFinePerDay.DecimalPlaces = 2;
            this.numFinePerDay.Increment = 0.5M;
            // 
            // lblMaxRenewals
            // 
            this.lblMaxRenewals.Location = new System.Drawing.Point(360, 130);
            this.lblMaxRenewals.Name = "lblMaxRenewals";
            this.lblMaxRenewals.Size = new System.Drawing.Size(180, 25);
            this.lblMaxRenewals.TabIndex = 8;
            this.lblMaxRenewals.Text = "Maximum renewals:";
            this.lblMaxRenewals.AutoSize = false;
            // 
            // numMaxRenewals
            // 
            this.numMaxRenewals.Location = new System.Drawing.Point(540, 127);
            this.numMaxRenewals.Name = "numMaxRenewals";
            this.numMaxRenewals.Size = new System.Drawing.Size(100, 27);
            this.numMaxRenewals.TabIndex = 9;
            this.numMaxRenewals.Minimum = 0M;
            this.numMaxRenewals.Maximum = 10M;
            this.numMaxRenewals.DecimalPlaces = 0;
            // 
            // btnSavePolicy
            // 
            this.btnSavePolicy.Location = new System.Drawing.Point(700, 122);
            this.btnSavePolicy.Name = "btnSavePolicy";
            this.btnSavePolicy.Size = new System.Drawing.Size(180, 36);
            this.btnSavePolicy.TabIndex = 10;
            this.btnSavePolicy.Text = "Save Policy";
            this.btnSavePolicy.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSavePolicy.FlatAppearance.BorderSize = 0;
            this.btnSavePolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePolicy.ForeColor = System.Drawing.Color.White;
            this.btnSavePolicy.UseVisualStyleBackColor = false;
            this.btnSavePolicy.Click += new System.EventHandler(this.btnSavePolicy_Click);
            // 
            // lblRolesHeader
            // 
            this.lblRolesHeader.Location = new System.Drawing.Point(20, 190);
            this.lblRolesHeader.Name = "lblRolesHeader";
            this.lblRolesHeader.Size = new System.Drawing.Size(500, 25);
            this.lblRolesHeader.TabIndex = 11;
            this.lblRolesHeader.Text = "Librarian Accounts (Roles and Privileges)";
            this.lblRolesHeader.AutoSize = false;
            this.lblRolesHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // dgvStaff
            // 
            this.dgvStaff.Location = new System.Drawing.Point(20, 220);
            this.dgvStaff.Name = "dgvStaff";
            this.dgvStaff.Size = new System.Drawing.Size(860, 200);
            this.dgvStaff.TabIndex = 12;
            this.dgvStaff.AllowUserToAddRows = false;
            this.dgvStaff.AllowUserToDeleteRows = false;
            this.dgvStaff.AllowUserToResizeRows = false;
            this.dgvStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStaff.BackgroundColor = System.Drawing.Color.White;
            this.dgvStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStaff.MultiSelect = false;
            this.dgvStaff.ReadOnly = true;
            this.dgvStaff.RowHeadersVisible = false;
            this.dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // lblStaffName
            // 
            this.lblStaffName.Location = new System.Drawing.Point(20, 435);
            this.lblStaffName.Name = "lblStaffName";
            this.lblStaffName.Size = new System.Drawing.Size(80, 25);
            this.lblStaffName.TabIndex = 13;
            this.lblStaffName.Text = "Name:";
            this.lblStaffName.AutoSize = false;
            // 
            // txtStaffName
            // 
            this.txtStaffName.Location = new System.Drawing.Point(100, 432);
            this.txtStaffName.Name = "txtStaffName";
            this.txtStaffName.Size = new System.Drawing.Size(200, 27);
            this.txtStaffName.TabIndex = 14;
            // 
            // lblStaffEmail
            // 
            this.lblStaffEmail.Location = new System.Drawing.Point(310, 435);
            this.lblStaffEmail.Name = "lblStaffEmail";
            this.lblStaffEmail.Size = new System.Drawing.Size(60, 25);
            this.lblStaffEmail.TabIndex = 15;
            this.lblStaffEmail.Text = "Email:";
            this.lblStaffEmail.AutoSize = false;
            // 
            // txtStaffEmail
            // 
            this.txtStaffEmail.Location = new System.Drawing.Point(370, 432);
            this.txtStaffEmail.Name = "txtStaffEmail";
            this.txtStaffEmail.Size = new System.Drawing.Size(240, 27);
            this.txtStaffEmail.TabIndex = 16;
            // 
            // lblStaffPassword
            // 
            this.lblStaffPassword.Location = new System.Drawing.Point(20, 475);
            this.lblStaffPassword.Name = "lblStaffPassword";
            this.lblStaffPassword.Size = new System.Drawing.Size(80, 25);
            this.lblStaffPassword.TabIndex = 17;
            this.lblStaffPassword.Text = "Password:";
            this.lblStaffPassword.AutoSize = false;
            // 
            // txtStaffPassword
            // 
            this.txtStaffPassword.Location = new System.Drawing.Point(100, 472);
            this.txtStaffPassword.Name = "txtStaffPassword";
            this.txtStaffPassword.Size = new System.Drawing.Size(200, 27);
            this.txtStaffPassword.TabIndex = 18;
            this.txtStaffPassword.UseSystemPasswordChar = true;
            // 
            // lblEmployeeID
            // 
            this.lblEmployeeID.Location = new System.Drawing.Point(310, 475);
            this.lblEmployeeID.Name = "lblEmployeeID";
            this.lblEmployeeID.Size = new System.Drawing.Size(90, 25);
            this.lblEmployeeID.TabIndex = 19;
            this.lblEmployeeID.Text = "Employee ID:";
            this.lblEmployeeID.AutoSize = false;
            // 
            // txtEmployeeID
            // 
            this.txtEmployeeID.Location = new System.Drawing.Point(400, 472);
            this.txtEmployeeID.Name = "txtEmployeeID";
            this.txtEmployeeID.Size = new System.Drawing.Size(110, 27);
            this.txtEmployeeID.TabIndex = 20;
            // 
            // btnAddLibrarian
            // 
            this.btnAddLibrarian.Location = new System.Drawing.Point(530, 470);
            this.btnAddLibrarian.Name = "btnAddLibrarian";
            this.btnAddLibrarian.Size = new System.Drawing.Size(150, 36);
            this.btnAddLibrarian.TabIndex = 21;
            this.btnAddLibrarian.Text = "Add Librarian";
            this.btnAddLibrarian.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAddLibrarian.FlatAppearance.BorderSize = 0;
            this.btnAddLibrarian.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddLibrarian.ForeColor = System.Drawing.Color.White;
            this.btnAddLibrarian.UseVisualStyleBackColor = false;
            this.btnAddLibrarian.Click += new System.EventHandler(this.btnAddLibrarian_Click);
            // 
            // btnRevoke
            // 
            this.btnRevoke.Location = new System.Drawing.Point(700, 470);
            this.btnRevoke.Name = "btnRevoke";
            this.btnRevoke.Size = new System.Drawing.Size(180, 36);
            this.btnRevoke.TabIndex = 22;
            this.btnRevoke.Text = "Revoke Selected";
            this.btnRevoke.BackColor = System.Drawing.Color.Brown;
            this.btnRevoke.FlatAppearance.BorderSize = 0;
            this.btnRevoke.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevoke.ForeColor = System.Drawing.Color.White;
            this.btnRevoke.UseVisualStyleBackColor = false;
            this.btnRevoke.Click += new System.EventHandler(this.btnRevokeLibrarian_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(700, 640);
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
            // Policy_Page
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPolicyHeader);
            this.Controls.Add(this.lblMaxLoans);
            this.Controls.Add(this.numMaxLoans);
            this.Controls.Add(this.lblLoanPeriod);
            this.Controls.Add(this.numLoanPeriod);
            this.Controls.Add(this.lblFinePerDay);
            this.Controls.Add(this.numFinePerDay);
            this.Controls.Add(this.lblMaxRenewals);
            this.Controls.Add(this.numMaxRenewals);
            this.Controls.Add(this.btnSavePolicy);
            this.Controls.Add(this.lblRolesHeader);
            this.Controls.Add(this.dgvStaff);
            this.Controls.Add(this.lblStaffName);
            this.Controls.Add(this.txtStaffName);
            this.Controls.Add(this.lblStaffEmail);
            this.Controls.Add(this.txtStaffEmail);
            this.Controls.Add(this.lblStaffPassword);
            this.Controls.Add(this.txtStaffPassword);
            this.Controls.Add(this.lblEmployeeID);
            this.Controls.Add(this.txtEmployeeID);
            this.Controls.Add(this.btnAddLibrarian);
            this.Controls.Add(this.btnRevoke);
            this.Controls.Add(this.btnBack);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Policy_Page";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library Policies and Roles";
            this.FormClosed += (s, e) => Program.ExitIfNoVisibleWindows((System.Windows.Forms.Form)s);
            this.Load += new System.EventHandler(this.Policy_Page_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPolicyHeader;
        private System.Windows.Forms.Label lblMaxLoans;
        private System.Windows.Forms.NumericUpDown numMaxLoans;
        private System.Windows.Forms.Label lblLoanPeriod;
        private System.Windows.Forms.NumericUpDown numLoanPeriod;
        private System.Windows.Forms.Label lblFinePerDay;
        private System.Windows.Forms.NumericUpDown numFinePerDay;
        private System.Windows.Forms.Label lblMaxRenewals;
        private System.Windows.Forms.NumericUpDown numMaxRenewals;
        private System.Windows.Forms.Button btnSavePolicy;
        private System.Windows.Forms.Label lblRolesHeader;
        private System.Windows.Forms.DataGridView dgvStaff;
        private System.Windows.Forms.Label lblStaffName;
        private System.Windows.Forms.TextBox txtStaffName;
        private System.Windows.Forms.Label lblStaffEmail;
        private System.Windows.Forms.TextBox txtStaffEmail;
        private System.Windows.Forms.Label lblStaffPassword;
        private System.Windows.Forms.TextBox txtStaffPassword;
        private System.Windows.Forms.Label lblEmployeeID;
        private System.Windows.Forms.TextBox txtEmployeeID;
        private System.Windows.Forms.Button btnAddLibrarian;
        private System.Windows.Forms.Button btnRevoke;
        private System.Windows.Forms.Button btnBack;
    }
}
