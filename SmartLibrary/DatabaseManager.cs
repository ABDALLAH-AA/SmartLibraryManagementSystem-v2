using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SmartLibrary
{
    // All database work for the application is in this class (same approach as SmartDine).
    // Forms collect input, validate it, call one method here, and show the result.
    // Every query uses parameters (@name), never string concatenation of user input.
    public class DatabaseManager
    {
        public const decimal MembershipFee = 150m;   // EGP per year (demo value)
        public const int MembershipDays = 365;
        public const int MaxBookingHours = 4;

        // ---------- connection and helper methods ----------

        private SqlConnection OpenConnection()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SmartLibraryDB"].ConnectionString;
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            return conn;
        }

        // Builds a command. Parameters are passed as name, value, name, value, ...
        private static SqlCommand NewCommand(string query, SqlConnection conn, SqlTransaction tx, params object[] nameValuePairs)
        {
            SqlCommand cmd = new SqlCommand(query, conn, tx);
            for (int i = 0; i < nameValuePairs.Length; i += 2)
            {
                object value = nameValuePairs[i + 1] ?? DBNull.Value;
                cmd.Parameters.AddWithValue((string)nameValuePairs[i], value);
            }
            return cmd;
        }

        private static DataTable ReadTable(SqlConnection conn, SqlTransaction tx, string query, params object[] nameValuePairs)
        {
            DataTable table = new DataTable();
            using (SqlCommand cmd = NewCommand(query, conn, tx, nameValuePairs))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }
            return table;
        }

        private DataTable GetTable(string query, params object[] nameValuePairs)
        {
            using (SqlConnection conn = OpenConnection())
            {
                return ReadTable(conn, null, query, nameValuePairs);
            }
        }

        private static int Execute(SqlConnection conn, SqlTransaction tx, string query, params object[] nameValuePairs)
        {
            using (SqlCommand cmd = NewCommand(query, conn, tx, nameValuePairs))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        private static object Scalar(SqlConnection conn, SqlTransaction tx, string query, params object[] nameValuePairs)
        {
            using (SqlCommand cmd = NewCommand(query, conn, tx, nameValuePairs))
            {
                return cmd.ExecuteScalar();
            }
        }

        private static int Count(SqlConnection conn, SqlTransaction tx, string query, params object[] nameValuePairs)
        {
            return Convert.ToInt32(Scalar(conn, tx, query, nameValuePairs));
        }

        private static OperationResult Fail(string message)
        {
            return new OperationResult(false, message);
        }

        private static OperationResult Ok(string message, string value = null)
        {
            return new OperationResult(true, message, value);
        }

        private static void AddNotification(SqlConnection conn, SqlTransaction tx, int studentUserID, string message)
        {
            Execute(conn, tx,
                "INSERT INTO Notification (StudentUserID, Message, SentDate, IsRead) VALUES (@student, @message, GETDATE(), 0)",
                "@student", studentUserID, "@message", message);
        }

        private static LibraryPolicy ReadPolicy(SqlConnection conn, SqlTransaction tx)
        {
            DataTable t = ReadTable(conn, tx,
                "SELECT PolicyID, MaxLoans, LoanPeriodDays, FinePerDay, MaxRenewals FROM LibraryPolicy WHERE PolicyID = 1");
            DataRow r = t.Rows[0];
            return new LibraryPolicy
            {
                PolicyID = (int)r["PolicyID"],
                MaxLoans = (int)r["MaxLoans"],
                LoanPeriodDays = (int)r["LoanPeriodDays"],
                FinePerDay = (decimal)r["FinePerDay"],
                MaxRenewals = (int)r["MaxRenewals"]
            };
        }

        private static OperationResult CheckNotSuspended(SqlConnection conn, SqlTransaction tx, int studentID)
        {
            DataTable t = ReadTable(conn, tx, "SELECT IsSuspended FROM Student WHERE UserID = @id", "@id", studentID);
            if (t.Rows.Count == 0)
                return Fail("Student account was not found.");
            if (Convert.ToBoolean(t.Rows[0]["IsSuspended"]))
                return Fail("Your account is suspended. Please contact the library.");
            return Ok(string.Empty);
        }

        private static bool HasActiveMembership(SqlConnection conn, SqlTransaction tx, int studentID)
        {
            object end = Scalar(conn, tx, "SELECT EndDate FROM Membership WHERE StudentUserID = @id", "@id", studentID);
            return end != null && end != DBNull.Value && Convert.ToDateTime(end).Date >= DateTime.Today;
        }

        // ---------- authentication and accounts ----------

        public User Login(string email, string password)
        {
            DataTable t = GetTable(
                "SELECT UserID FROM Users WHERE Email = @email AND Password = @password",
                "@email", email, "@password", password);
            if (t.Rows.Count == 0)
                return null;
            return GetUser((int)t.Rows[0]["UserID"]);
        }

        // Returns the user with the correct subtype (Student, Librarian or LibraryOwner).
        public User GetUser(int userID)
        {
            DataTable t = GetTable(@"
                SELECT u.UserID, u.Name, u.Email,
                       CASE WHEN s.UserID IS NOT NULL THEN 'Student'
                            WHEN l.UserID IS NOT NULL THEN 'Librarian'
                            WHEN o.UserID IS NOT NULL THEN 'LibraryOwner' END AS Role,
                       l.EmployeeID, o.OwnerID
                FROM Users AS u
                LEFT JOIN Student AS s ON s.UserID = u.UserID
                LEFT JOIN Librarian AS l ON l.UserID = u.UserID
                LEFT JOIN LibraryOwner AS o ON o.UserID = u.UserID
                WHERE u.UserID = @id", "@id", userID);

            if (t.Rows.Count == 0 || t.Rows[0]["Role"] == DBNull.Value)
                return null;

            DataRow r = t.Rows[0];
            string role = r["Role"].ToString();
            if (role == "Student")
                return GetStudent(userID);

            User user;
            if (role == "Librarian")
                user = new Librarian { EmployeeID = Convert.ToInt32(r["EmployeeID"]) };
            else
                user = new LibraryOwner { OwnerID = Convert.ToInt32(r["OwnerID"]) };

            user.UserID = (int)r["UserID"];
            user.Name = r["Name"].ToString();
            user.Email = r["Email"].ToString();
            user.Role = role;
            return user;
        }

        public Student GetStudent(int userID)
        {
            DataTable t = GetTable(@"
                SELECT u.UserID, u.Name, u.Email, s.UniversityID, s.IsVerified, s.IsSuspended
                FROM Users AS u JOIN Student AS s ON s.UserID = u.UserID
                WHERE u.UserID = @id", "@id", userID);
            if (t.Rows.Count == 0)
                return null;

            DataRow r = t.Rows[0];
            return new Student
            {
                UserID = (int)r["UserID"],
                Name = r["Name"].ToString(),
                Email = r["Email"].ToString(),
                Role = "Student",
                UniversityID = r["UniversityID"].ToString(),
                IsVerified = Convert.ToBoolean(r["IsVerified"]),
                IsSuspended = Convert.ToBoolean(r["IsSuspended"])
            };
        }

        public OperationResult RegisterStudent(string name, string email, string password, string universityID)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                // Verify University ID against the roster (UML: Register Account extends Verify University ID).
                if (Count(conn, tx, "SELECT COUNT(*) FROM UniversityRoster WHERE UniversityID = @uid", "@uid", universityID) == 0)
                    return Fail("This University ID is not on the university roster. Check the number or contact the registrar.");

                if (Count(conn, tx, "SELECT COUNT(*) FROM Student WHERE UniversityID = @uid", "@uid", universityID) > 0)
                    return Fail("An account already exists for this University ID.");

                if (Count(conn, tx, "SELECT COUNT(*) FROM Users WHERE Email = @email", "@email", email) > 0)
                    return Fail("An account with this email already exists.");

                int userID = Convert.ToInt32(Scalar(conn, tx,
                    "INSERT INTO Users (Name, Email, Password) VALUES (@name, @email, @password); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    "@name", name, "@email", email, "@password", password));

                Execute(conn, tx,
                    "INSERT INTO Student (UserID, UniversityID, IsVerified, IsSuspended) VALUES (@id, @uid, 1, 0)",
                    "@id", userID, "@uid", universityID);

                Execute(conn, tx,
                    "INSERT INTO Membership (StudentUserID, StartDate, EndDate, Fee) VALUES (@id, @start, @end, @fee)",
                    "@id", userID, "@start", DateTime.Today, "@end", DateTime.Today.AddDays(MembershipDays), "@fee", MembershipFee);

                AddNotification(conn, tx, userID, "Welcome to the Smart Library! Your membership is active for one year.");

                tx.Commit();
                return Ok("Account created successfully. You can now log in.");
            }
        }

        // Simple local reset (no email service): the student proves identity with email + University ID.
        public OperationResult ResetPassword(string email, string universityID, string newPassword)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                int rows = Execute(conn, tx, @"
                    UPDATE u SET u.Password = @password
                    FROM Users AS u JOIN Student AS s ON s.UserID = u.UserID
                    WHERE u.Email = @email AND s.UniversityID = @uid",
                    "@password", newPassword, "@email", email, "@uid", universityID);

                if (rows == 0)
                    return Fail("No student account matches this email and University ID.");

                tx.Commit();
                return Ok("Your password has been reset. You can now log in with the new password.");
            }
        }

        // ---------- books and search (Student and Librarian) ----------

        // One row per copy, with its barcode, status and location. Empty keyword returns all copies.
        public DataTable SearchBooks(string keyword)
        {
            string pattern = "%" + keyword + "%";
            return GetTable(@"
                SELECT b.BookID, q.Code AS BarcodeCode, b.Title, b.Author, b.ISBN, b.Status,
                       b.Shelf, b.Aisle, 'Shelf ' + b.Shelf + ', Aisle ' + b.Aisle AS Location
                FROM Book AS b
                LEFT JOIN QRBarcode AS q ON q.BookID = b.BookID
                WHERE b.Title LIKE @kw OR b.Author LIKE @kw OR b.ISBN LIKE @kw OR q.Code LIKE @kw
                ORDER BY b.Title, b.BookID",
                "@kw", pattern);
        }

        public Book GetBookByBarcode(string code)
        {
            DataTable t = GetTable(@"
                SELECT b.BookID, b.Title, b.Author, b.ISBN, b.Shelf, b.Aisle, b.Status, q.Code AS BarcodeCode
                FROM Book AS b JOIN QRBarcode AS q ON q.BookID = b.BookID
                WHERE q.Code = @code", "@code", code);
            if (t.Rows.Count == 0)
                return null;
            return ToBook(t.Rows[0]);
        }

        private static Book ToBook(DataRow r)
        {
            return new Book
            {
                BookID = (int)r["BookID"],
                Title = r["Title"].ToString(),
                Author = r["Author"].ToString(),
                ISBN = r["ISBN"].ToString(),
                Shelf = r["Shelf"].ToString(),
                Aisle = r["Aisle"].ToString(),
                Status = r["Status"].ToString(),
                BarcodeCode = r["BarcodeCode"].ToString()
            };
        }

        // ---------- Student: borrowing, renewing, reserving ----------

        public OperationResult BorrowBook(int studentID, string barcodeCode)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                // Lock the copy so two students cannot borrow it at the same time.
                DataTable bookRows = ReadTable(conn, tx, @"
                    SELECT b.BookID, b.Title, b.Status
                    FROM Book AS b WITH (UPDLOCK, ROWLOCK)
                    JOIN QRBarcode AS q ON q.BookID = b.BookID
                    WHERE q.Code = @code", "@code", barcodeCode);
                if (bookRows.Rows.Count == 0)
                    return Fail("No book matches this barcode. Check the code and try again.");

                int bookID = (int)bookRows.Rows[0]["BookID"];
                string title = bookRows.Rows[0]["Title"].ToString();
                string status = bookRows.Rows[0]["Status"].ToString();

                // Eligibility checks
                OperationResult notSuspended = CheckNotSuspended(conn, tx, studentID);
                if (!notSuspended.Success)
                    return notSuspended;

                if (!HasActiveMembership(conn, tx, studentID))
                    return Fail("Your membership has expired. Please renew it before borrowing.");

                if (Count(conn, tx, "SELECT COUNT(*) FROM Fine WHERE StudentUserID = @id AND IsPaid = 0", "@id", studentID) > 0)
                    return Fail("You have unpaid fines. Please pay them before borrowing.");

                LibraryPolicy policy = ReadPolicy(conn, tx);
                int activeLoans = Count(conn, tx,
                    "SELECT COUNT(*) FROM Loan WHERE StudentUserID = @id AND ReturnDate IS NULL", "@id", studentID);
                if (activeLoans >= policy.MaxLoans)
                    return Fail(string.Format("You have reached the loan limit of {0} books.", policy.MaxLoans));

                // Availability: a Reserved copy can only be borrowed by the first student in the queue.
                int? fulfilledReservationID = null;
                if (status == "Reserved")
                {
                    DataTable first = ReadTable(conn, tx, @"
                        SELECT TOP 1 ReservationID, StudentUserID FROM Reservation
                        WHERE BookID = @b AND Status IN ('Waiting', 'Notified')
                        ORDER BY QueuePosition", "@b", bookID);
                    if (first.Rows.Count == 0 || (int)first.Rows[0]["StudentUserID"] != studentID)
                        return Fail("This book is reserved for another student.");
                    fulfilledReservationID = (int)first.Rows[0]["ReservationID"];
                }
                else if (status != "Available")
                {
                    return Fail(string.Format("'{0}' is currently {1} and cannot be borrowed.", title, status));
                }

                if (fulfilledReservationID.HasValue)
                {
                    Execute(conn, tx, "UPDATE Reservation SET Status = 'Fulfilled' WHERE ReservationID = @r",
                        "@r", fulfilledReservationID.Value);
                    Execute(conn, tx,
                        "UPDATE Reservation SET QueuePosition = QueuePosition - 1 WHERE BookID = @b AND Status = 'Waiting'",
                        "@b", bookID);
                }

                DateTime borrowDate = DateTime.Today;
                DateTime dueDate = borrowDate.AddDays(policy.LoanPeriodDays);

                Execute(conn, tx,
                    @"INSERT INTO Loan (StudentUserID, BookID, BorrowDate, DueDate, RenewCount, IsOverdue)
                      VALUES (@student, @book, @borrow, @due, 0, 0)",
                    "@student", studentID, "@book", bookID, "@borrow", borrowDate, "@due", dueDate);

                Execute(conn, tx, "UPDATE Book SET Status = 'Borrowed' WHERE BookID = @b", "@b", bookID);

                AddNotification(conn, tx, studentID,
                    string.Format("You borrowed '{0}'. Please return it by {1:dd MMM yyyy}.", title, dueDate));

                tx.Commit();
                return Ok(string.Format("'{0}' borrowed successfully. Due date: {1:dd MMM yyyy}.", title, dueDate));
            }
        }

        public DataTable GetActiveLoans(int studentID)
        {
            return GetTable(@"
                SELECT l.LoanID, b.BookID, b.Title AS BookTitle, l.BorrowDate, l.DueDate, l.RenewCount,
                       CASE WHEN l.DueDate < CAST(GETDATE() AS DATE) THEN 'Yes' ELSE 'No' END AS Overdue
                FROM Loan AS l JOIN Book AS b ON b.BookID = l.BookID
                WHERE l.StudentUserID = @id AND l.ReturnDate IS NULL
                ORDER BY l.DueDate", "@id", studentID);
        }

        public OperationResult RenewLoan(int studentID, int loanID)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                OperationResult notSuspended = CheckNotSuspended(conn, tx, studentID);
                if (!notSuspended.Success)
                    return notSuspended;

                DataTable t = ReadTable(conn, tx, @"
                    SELECT l.LoanID, l.BookID, l.DueDate, l.RenewCount, b.Title
                    FROM Loan AS l WITH (UPDLOCK, ROWLOCK)
                    JOIN Book AS b ON b.BookID = l.BookID
                    WHERE l.LoanID = @loan AND l.StudentUserID = @student AND l.ReturnDate IS NULL",
                    "@loan", loanID, "@student", studentID);
                if (t.Rows.Count == 0)
                    return Fail("This loan was not found or has already been returned.");

                DataRow r = t.Rows[0];
                DateTime dueDate = Convert.ToDateTime(r["DueDate"]);
                int renewCount = (int)r["RenewCount"];
                int bookID = (int)r["BookID"];
                string title = r["Title"].ToString();

                if (dueDate.Date < DateTime.Today)
                    return Fail("This loan is overdue and cannot be renewed. Please return the book.");

                LibraryPolicy policy = ReadPolicy(conn, tx);
                if (renewCount >= policy.MaxRenewals)
                    return Fail(string.Format("This loan has reached the maximum of {0} renewals.", policy.MaxRenewals));

                // Reservation queue check: no renewal while another student is waiting for the book.
                if (Count(conn, tx,
                    "SELECT COUNT(*) FROM Reservation WHERE BookID = @b AND Status IN ('Waiting', 'Notified')", "@b", bookID) > 0)
                    return Fail("Another student is waiting for this book, so it cannot be renewed.");

                DateTime newDue = dueDate.AddDays(policy.LoanPeriodDays);
                Execute(conn, tx, "UPDATE Loan SET DueDate = @due, RenewCount = RenewCount + 1 WHERE LoanID = @loan",
                    "@due", newDue, "@loan", loanID);

                AddNotification(conn, tx, studentID,
                    string.Format("Renewed '{0}'. New due date: {1:dd MMM yyyy}.", title, newDue));

                tx.Commit();
                return Ok(string.Format("Loan renewed. New due date: {0:dd MMM yyyy}.", newDue));
            }
        }

        public OperationResult ReserveBook(int studentID, int bookID)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                OperationResult notSuspended = CheckNotSuspended(conn, tx, studentID);
                if (!notSuspended.Success)
                    return notSuspended;

                DataTable t = ReadTable(conn, tx,
                    "SELECT Title, Status FROM Book WITH (UPDLOCK, ROWLOCK) WHERE BookID = @b", "@b", bookID);
                if (t.Rows.Count == 0)
                    return Fail("Book copy was not found.");

                string title = t.Rows[0]["Title"].ToString();
                string status = t.Rows[0]["Status"].ToString();
                if (status != "Borrowed")
                    return Fail(string.Format("Only borrowed copies can be reserved. This copy is currently {0}.", status));

                if (Count(conn, tx,
                    "SELECT COUNT(*) FROM Loan WHERE StudentUserID = @s AND BookID = @b AND ReturnDate IS NULL", "@s", studentID, "@b", bookID) > 0)
                    return Fail("You already have this copy on loan.");

                if (Count(conn, tx,
                    "SELECT COUNT(*) FROM Reservation WHERE StudentUserID = @s AND BookID = @b AND Status IN ('Waiting', 'Notified')", "@s", studentID, "@b", bookID) > 0)
                    return Fail("You already have an active reservation for this book.");

                int position = Count(conn, tx,
                    "SELECT COUNT(*) FROM Reservation WHERE BookID = @b AND Status IN ('Waiting', 'Notified')", "@b", bookID) + 1;

                Execute(conn, tx,
                    @"INSERT INTO Reservation (StudentUserID, BookID, ReservationDate, QueuePosition, Status)
                      VALUES (@s, @b, @date, @pos, 'Waiting')",
                    "@s", studentID, "@b", bookID, "@date", DateTime.Today, "@pos", position);

                AddNotification(conn, tx, studentID,
                    string.Format("Reservation placed for '{0}'. You are number {1} in the queue.", title, position));

                tx.Commit();
                return Ok(string.Format("Reserved. You are number {0} in the queue for '{1}'.", position, title));
            }
        }

        public DataTable GetBorrowingHistory(int studentID)
        {
            return GetTable(@"
                SELECT l.LoanID, b.Title AS BookTitle, l.BorrowDate, l.DueDate, l.ReturnDate,
                       CASE WHEN l.ReturnDate IS NOT NULL THEN 'Returned'
                            WHEN l.DueDate < CAST(GETDATE() AS DATE) THEN 'Overdue'
                            ELSE 'Active' END AS Status
                FROM Loan AS l JOIN Book AS b ON b.BookID = l.BookID
                WHERE l.StudentUserID = @id
                ORDER BY l.BorrowDate DESC", "@id", studentID);
        }

        // ---------- Student: fines, resources, membership, notifications ----------

        public DataTable GetOutstandingFines(int studentID)
        {
            return GetTable(@"
                SELECT f.FineID, l.LoanID, b.Title AS BookTitle, f.Amount, f.FineDate
                FROM Fine AS f
                JOIN Loan AS l ON l.LoanID = f.LoanID
                JOIN Book AS b ON b.BookID = l.BookID
                WHERE f.StudentUserID = @id AND f.IsPaid = 0
                ORDER BY f.FineDate", "@id", studentID);
        }

        // Simulated payment: marks the fine as paid and records a notification.
        public OperationResult PayFine(int studentID, int fineID)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                DataTable t = ReadTable(conn, tx,
                    "SELECT Amount FROM Fine WITH (UPDLOCK, ROWLOCK) WHERE FineID = @f AND StudentUserID = @s AND IsPaid = 0",
                    "@f", fineID, "@s", studentID);
                if (t.Rows.Count == 0)
                    return Fail("This fine was not found or is already paid.");

                decimal amount = (decimal)t.Rows[0]["Amount"];
                Execute(conn, tx, "UPDATE Fine SET IsPaid = 1 WHERE FineID = @f", "@f", fineID);

                AddNotification(conn, tx, studentID,
                    string.Format("Payment of {0:0.00} EGP received for fine #{1}. Thank you.", amount, fineID));

                tx.Commit();
                return Ok(string.Format("Payment of {0:0.00} EGP completed. Thank you.", amount));
            }
        }

        public DataTable GetResources()
        {
            return GetTable("SELECT ResourceID, Name, Type, AccessInfo FROM Resource ORDER BY Type, Name");
        }

        // Books a study room or digital resource. Conflicting time slots are refused.
        public OperationResult BookResource(int studentID, int resourceID, DateTime start, DateTime end)
        {
            if (end <= start)
                return Fail("The end time must be after the start time.");
            if (start < DateTime.Now)
                return Fail("The start time cannot be in the past.");
            if ((end - start).TotalHours > MaxBookingHours)
                return Fail(string.Format("A booking can be at most {0} hours.", MaxBookingHours));

            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                OperationResult notSuspended = CheckNotSuspended(conn, tx, studentID);
                if (!notSuspended.Success)
                    return notSuspended;

                if (!HasActiveMembership(conn, tx, studentID))
                    return Fail("Your membership has expired. Please renew it before booking.");

                // Lock the resource row so two bookings for the same resource cannot be saved together.
                DataTable res = ReadTable(conn, tx,
                    "SELECT Name, Type, AccessInfo FROM Resource WITH (UPDLOCK, ROWLOCK) WHERE ResourceID = @r",
                    "@r", resourceID);
                if (res.Rows.Count == 0)
                    return Fail("Resource was not found.");

                int conflicts = Count(conn, tx, @"
                    SELECT COUNT(*) FROM Booking
                    WHERE ResourceID = @r AND Status = 'Confirmed'
                      AND StartTime < @end AND EndTime > @start",
                    "@r", resourceID, "@start", start, "@end", end);
                if (conflicts > 0)
                    return Fail("This resource is already booked for part of the selected time. Choose another time.");

                Execute(conn, tx,
                    @"INSERT INTO Booking (StudentUserID, ResourceID, StartTime, EndTime, Status)
                      VALUES (@s, @r, @start, @end, 'Confirmed')",
                    "@s", studentID, "@r", resourceID, "@start", start, "@end", end);

                string name = res.Rows[0]["Name"].ToString();
                string type = res.Rows[0]["Type"].ToString();
                string message;
                if (type == "DigitalResource")
                    message = string.Format("Access granted to '{0}' from {1:dd MMM HH:mm} to {2:HH:mm}. {3}",
                        name, start, end, res.Rows[0]["AccessInfo"]);
                else
                    message = string.Format("'{0}' booked from {1:dd MMM HH:mm} to {2:HH:mm}.", name, start, end);

                AddNotification(conn, tx, studentID, message);

                tx.Commit();
                return Ok(message);
            }
        }

        public Membership GetMembership(int studentID)
        {
            DataTable t = GetTable(
                "SELECT MembershipID, StudentUserID, StartDate, EndDate, Fee FROM Membership WHERE StudentUserID = @id",
                "@id", studentID);
            if (t.Rows.Count == 0)
                return null;

            DataRow r = t.Rows[0];
            return new Membership
            {
                MembershipID = (int)r["MembershipID"],
                StudentUserID = (int)r["StudentUserID"],
                StartDate = Convert.ToDateTime(r["StartDate"]),
                EndDate = Convert.ToDateTime(r["EndDate"]),
                Fee = (decimal)r["Fee"]
            };
        }

        // Simulated payment. Extends the membership by one year from its end date (or from today if expired).
        public OperationResult RenewMembership(int studentID)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                DataTable t = ReadTable(conn, tx,
                    "SELECT StartDate, EndDate FROM Membership WITH (UPDLOCK, ROWLOCK) WHERE StudentUserID = @id", "@id", studentID);
                if (t.Rows.Count == 0)
                    return Fail("No membership record was found for this account.");

                DateTime start = Convert.ToDateTime(t.Rows[0]["StartDate"]);
                DateTime end = Convert.ToDateTime(t.Rows[0]["EndDate"]);
                DateTime newStart = end.Date < DateTime.Today ? DateTime.Today : start;
                DateTime baseDate = end.Date < DateTime.Today ? DateTime.Today : end;
                DateTime newEnd = baseDate.AddDays(MembershipDays);

                Execute(conn, tx,
                    "UPDATE Membership SET StartDate = @start, EndDate = @end, Fee = @fee WHERE StudentUserID = @id",
                    "@start", newStart, "@end", newEnd, "@fee", MembershipFee, "@id", studentID);

                AddNotification(conn, tx, studentID,
                    string.Format("Membership renewed. It is now valid until {0:dd MMM yyyy}.", newEnd));

                tx.Commit();
                return Ok(string.Format("Membership renewed until {0:dd MMM yyyy}.", newEnd));
            }
        }

        public DataTable GetNotifications(int userID)
        {
            return GetTable(
                "SELECT NotificationID, Message, SentDate FROM Notification WHERE StudentUserID = @id ORDER BY SentDate DESC",
                "@id", userID);
        }

        // ---------- Librarian: returns, books, members, reminders ----------

        public Loan GetActiveLoanByBarcode(string code)
        {
            DataTable t = GetTable(@"
                SELECT l.LoanID, l.StudentUserID, l.BookID, l.BorrowDate, l.DueDate, l.RenewCount,
                       b.Title AS BookTitle, u.Name AS StudentName, q.Code AS BarcodeCode
                FROM Loan AS l
                JOIN Book AS b ON b.BookID = l.BookID
                JOIN QRBarcode AS q ON q.BookID = b.BookID
                JOIN Users AS u ON u.UserID = l.StudentUserID
                WHERE q.Code = @code AND l.ReturnDate IS NULL", "@code", code);
            if (t.Rows.Count == 0)
                return null;

            DataRow r = t.Rows[0];
            return new Loan
            {
                LoanID = (int)r["LoanID"],
                StudentUserID = (int)r["StudentUserID"],
                BookID = (int)r["BookID"],
                BorrowDate = Convert.ToDateTime(r["BorrowDate"]),
                DueDate = Convert.ToDateTime(r["DueDate"]),
                RenewCount = (int)r["RenewCount"],
                BookTitle = r["BookTitle"].ToString(),
                StudentName = r["StudentName"].ToString(),
                BarcodeCode = r["BarcodeCode"].ToString()
            };
        }

        // condition: "Normal", "Damaged" or "Lost".
        public OperationResult ProcessReturn(int librarianID, string barcodeCode, string condition)
        {
            if (condition != "Normal" && condition != "Damaged" && condition != "Lost")
                return Fail("Unknown book condition.");

            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                DataTable t = ReadTable(conn, tx, @"
                    SELECT l.LoanID, l.StudentUserID, l.BookID, l.DueDate, b.Title
                    FROM Loan AS l WITH (UPDLOCK, ROWLOCK)
                    JOIN Book AS b ON b.BookID = l.BookID
                    JOIN QRBarcode AS q ON q.BookID = b.BookID
                    WHERE q.Code = @code AND l.ReturnDate IS NULL", "@code", barcodeCode);
                if (t.Rows.Count == 0)
                    return Fail("No active loan was found for this barcode. The book may not be on loan.");

                DataRow r = t.Rows[0];
                int loanID = (int)r["LoanID"];
                int studentID = (int)r["StudentUserID"];
                int bookID = (int)r["BookID"];
                DateTime dueDate = Convert.ToDateTime(r["DueDate"]);
                string title = r["Title"].ToString();

                DateTime today = DateTime.Today;
                LibraryPolicy policy = ReadPolicy(conn, tx);
                int daysLate = Math.Max(0, (today - dueDate.Date).Days);
                decimal fine = Fine.CalculateFine(dueDate, today, policy.FinePerDay);

                // Close the loan.
                Execute(conn, tx,
                    "UPDATE Loan SET ReturnDate = @today, IsOverdue = @late, LibrarianUserID = @lib WHERE LoanID = @loan",
                    "@today", today, "@late", daysLate > 0, "@lib", librarianID, "@loan", loanID);

                // Overdue fine.
                if (fine > 0)
                {
                    Execute(conn, tx,
                        "INSERT INTO Fine (LoanID, StudentUserID, Amount, IsPaid, FineDate) VALUES (@loan, @student, @amount, 0, @today)",
                        "@loan", loanID, "@student", studentID, "@amount", fine, "@today", today);
                    AddNotification(conn, tx, studentID,
                        string.Format("Overdue fine of {0:0.00} EGP for '{1}' ({2} days late). Please pay it in the app.", fine, title, daysLate));
                }

                AddNotification(conn, tx, studentID, string.Format("'{0}' has been returned. Thank you.", title));

                // Book status and reservation queue.
                string newStatus;
                string queueNote = string.Empty;
                if (condition == "Damaged")
                {
                    newStatus = "Damaged";
                }
                else if (condition == "Lost")
                {
                    newStatus = "Lost";
                }
                else
                {
                    newStatus = "Available";
                    DataTable queue = ReadTable(conn, tx, @"
                        SELECT TOP 1 ReservationID, StudentUserID, Status FROM Reservation
                        WHERE BookID = @b AND Status IN ('Waiting', 'Notified')
                        ORDER BY QueuePosition", "@b", bookID);
                    if (queue.Rows.Count > 0)
                    {
                        newStatus = "Reserved";
                        DataRow next = queue.Rows[0];
                        if (next["Status"].ToString() == "Waiting")
                        {
                            Execute(conn, tx, "UPDATE Reservation SET Status = 'Notified' WHERE ReservationID = @r",
                                "@r", (int)next["ReservationID"]);
                            AddNotification(conn, tx, (int)next["StudentUserID"],
                                string.Format("'{0}' is now available for you. Please borrow it soon.", title));
                        }
                        queueNote = " The book is held for the next student in the reservation queue.";
                    }
                }

                Execute(conn, tx, "UPDATE Book SET Status = @status WHERE BookID = @b", "@status", newStatus, "@b", bookID);

                tx.Commit();

                string fineText = fine > 0 ? string.Format(" Overdue fine: {0:0.00} EGP ({1} days).", fine, daysLate) : " No overdue fine.";
                return Ok(string.Format("Return processed. Condition: {0}. New book status: {1}.{2}{3}", condition, newStatus, fineText, queueNote));
            }
        }

        // Adds a book copy and creates its unique barcode in one transaction. Value = the barcode code.
        public OperationResult AddBook(string title, string author, string isbn, string shelf, string aisle)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                int bookID = Convert.ToInt32(Scalar(conn, tx, @"
                    INSERT INTO Book (Title, Author, ISBN, Shelf, Aisle, Status)
                    VALUES (@title, @author, @isbn, @shelf, @aisle, 'Available');
                    SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    "@title", title, "@author", author, "@isbn", isbn, "@shelf", shelf, "@aisle", aisle));

                string code = QRBarcode.GenerateCode(bookID);
                Execute(conn, tx, "INSERT INTO QRBarcode (BookID, Code) VALUES (@b, @code)", "@b", bookID, "@code", code);

                tx.Commit();
                return Ok("Book added. Barcode: " + code, code);
            }
        }

        // Librarians can set Available, Damaged or Lost. Borrowed and Reserved copies are managed by loans and reservations.
        public OperationResult UpdateBookStatus(string barcodeCode, string newStatus)
        {
            if (newStatus != "Available" && newStatus != "Damaged" && newStatus != "Lost")
                return Fail("You can only set a copy to Available, Damaged or Lost.");

            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                DataTable t = ReadTable(conn, tx, @"
                    SELECT b.BookID, b.Title, b.Status
                    FROM Book AS b WITH (UPDLOCK, ROWLOCK)
                    JOIN QRBarcode AS q ON q.BookID = b.BookID
                    WHERE q.Code = @code", "@code", barcodeCode);
                if (t.Rows.Count == 0)
                    return Fail("No book matches this barcode.");

                string title = t.Rows[0]["Title"].ToString();
                string current = t.Rows[0]["Status"].ToString();
                if (current == "Borrowed")
                    return Fail("This copy is on loan. Its status is updated when it is returned.");
                if (current == "Reserved")
                    return Fail("This copy is being held for a reserved student.");

                Execute(conn, tx, "UPDATE Book SET Status = @status WHERE BookID = @b",
                    "@status", newStatus, "@b", (int)t.Rows[0]["BookID"]);

                tx.Commit();
                return Ok(string.Format("'{0}' status changed to {1}.", title, newStatus));
            }
        }

        public DataTable SearchMembers(string keyword)
        {
            return GetTable(@"
                SELECT u.UserID, u.Name, u.Email, s.UniversityID,
                       CASE WHEN s.IsSuspended = 1 THEN 'Suspended' ELSE 'Active' END AS AccountStatus
                FROM Users AS u JOIN Student AS s ON s.UserID = u.UserID
                WHERE u.Name LIKE @kw OR u.Email LIKE @kw OR s.UniversityID LIKE @kw
                ORDER BY u.Name", "@kw", "%" + keyword + "%");
        }

        public OperationResult UpdateMember(int userID, string name, string email)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                if (Count(conn, tx, "SELECT COUNT(*) FROM Users WHERE Email = @e AND UserID <> @id", "@e", email, "@id", userID) > 0)
                    return Fail("Another account already uses this email.");

                Execute(conn, tx, "UPDATE Users SET Name = @name, Email = @email WHERE UserID = @id",
                    "@name", name, "@email", email, "@id", userID);

                tx.Commit();
                return Ok("Member details saved.");
            }
        }

        // Suspending blocks borrowing, renewing and bookings. Restoring removes the block.
        public OperationResult SetMemberSuspension(int userID, bool suspended)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                int rows = Execute(conn, tx, "UPDATE Student SET IsSuspended = @s WHERE UserID = @id",
                    "@s", suspended, "@id", userID);
                if (rows == 0)
                    return Fail("Student account was not found.");

                AddNotification(conn, tx, userID, suspended
                    ? "Your library privileges have been suspended. Please contact the library."
                    : "Your library privileges have been restored.");

                tx.Commit();
                return Ok(suspended ? "Privileges suspended." : "Privileges restored.");
            }
        }

        // Automated notifications: overdue loans and loans due within two days. No duplicates on the same day.
        public OperationResult SendOverdueReminders()
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                DataTable due = ReadTable(conn, tx, @"
                    SELECT l.StudentUserID, b.Title, l.DueDate
                    FROM Loan AS l JOIN Book AS b ON b.BookID = l.BookID
                    WHERE l.ReturnDate IS NULL AND l.DueDate <= @limit",
                    "@limit", DateTime.Today.AddDays(2));

                int sent = 0;
                foreach (DataRow row in due.Rows)
                {
                    int studentID = (int)row["StudentUserID"];
                    string title = row["Title"].ToString();
                    DateTime dueDate = Convert.ToDateTime(row["DueDate"]);
                    string message = dueDate.Date < DateTime.Today
                        ? string.Format("OVERDUE: '{0}' was due on {1:dd MMM yyyy}. Please return it to avoid further fines.", title, dueDate)
                        : string.Format("Reminder: '{0}' is due on {1:dd MMM yyyy}.", title, dueDate);

                    int duplicates = Count(conn, tx,
                        "SELECT COUNT(*) FROM Notification WHERE StudentUserID = @s AND Message = @m AND CAST(SentDate AS DATE) = CAST(GETDATE() AS DATE)",
                        "@s", studentID, "@m", message);
                    if (duplicates == 0)
                    {
                        AddNotification(conn, tx, studentID, message);
                        sent++;
                    }
                }

                tx.Commit();
                return Ok(string.Format("{0} reminder(s) sent.", sent), sent.ToString());
            }
        }

        // ---------- Library Owner: policies, roles, reports ----------

        public LibraryPolicy GetPolicy()
        {
            using (SqlConnection conn = OpenConnection())
            {
                return ReadPolicy(conn, null);
            }
        }

        public OperationResult UpdateLibraryPolicy(LibraryPolicy policy)
        {
            if (policy.MaxLoans < 1 || policy.LoanPeriodDays < 1 || policy.FinePerDay < 0 || policy.MaxRenewals < 0)
                return Fail("Policy values must be positive (fine and renewals can be zero).");

            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                Execute(conn, tx, @"
                    UPDATE LibraryPolicy
                    SET MaxLoans = @maxLoans, LoanPeriodDays = @period, FinePerDay = @fine,
                        MaxRenewals = @renewals, UpdatedDate = GETDATE()
                    WHERE PolicyID = 1",
                    "@maxLoans", policy.MaxLoans, "@period", policy.LoanPeriodDays,
                    "@fine", policy.FinePerDay, "@renewals", policy.MaxRenewals);

                tx.Commit();
                return Ok("Library policies saved. New loans, renewals and fines use these values.");
            }
        }

        public DataTable GetLibrarians()
        {
            return GetTable(@"
                SELECT u.UserID, l.EmployeeID, u.Name, u.Email
                FROM Librarian AS l JOIN Users AS u ON u.UserID = l.UserID
                ORDER BY l.EmployeeID");
        }

        public OperationResult CreateLibrarianAccount(string name, string email, string password, int employeeID)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                if (Count(conn, tx, "SELECT COUNT(*) FROM Users WHERE Email = @e", "@e", email) > 0)
                    return Fail("An account with this email already exists.");
                if (Count(conn, tx, "SELECT COUNT(*) FROM Librarian WHERE EmployeeID = @id", "@id", employeeID) > 0)
                    return Fail("This Employee ID is already used by another librarian.");

                int userID = Convert.ToInt32(Scalar(conn, tx,
                    "INSERT INTO Users (Name, Email, Password) VALUES (@n, @e, @p); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    "@n", name, "@e", email, "@p", password));

                Execute(conn, tx, "INSERT INTO Librarian (UserID, EmployeeID) VALUES (@u, @emp)",
                    "@u", userID, "@emp", employeeID);

                tx.Commit();
                return Ok("Librarian account created.");
            }
        }

        // Removes librarian privileges. The Users row is kept so past loan records still show who processed them.
        public OperationResult RevokeLibrarianAccess(int userID)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                int rows = Execute(conn, tx, "DELETE FROM Librarian WHERE UserID = @id", "@id", userID);
                if (rows == 0)
                    return Fail("This user is not a librarian.");

                tx.Commit();
                return Ok("Librarian access revoked. The account can no longer log in.");
            }
        }

        public DataRow GetLibrarySummary()
        {
            DataTable t = GetTable(@"
                SELECT
                  (SELECT COUNT(*) FROM Student) AS TotalStudents,
                  (SELECT COUNT(*) FROM Book) AS TotalBooks,
                  (SELECT COUNT(*) FROM Book WHERE Status = 'Available') AS AvailableBooks,
                  (SELECT COUNT(*) FROM Book WHERE Status = 'Borrowed') AS BorrowedBooks,
                  (SELECT COUNT(*) FROM Loan WHERE ReturnDate IS NULL) AS ActiveLoans,
                  (SELECT COUNT(*) FROM Loan WHERE ReturnDate IS NULL AND DueDate < CAST(GETDATE() AS DATE)) AS OverdueLoans,
                  (SELECT ISNULL(SUM(Amount), 0) FROM Fine WHERE IsPaid = 0) AS OutstandingFines,
                  (SELECT ISNULL(SUM(Amount), 0) FROM Fine WHERE IsPaid = 1) AS PaidFines,
                  (SELECT COUNT(*) FROM Reservation WHERE Status IN ('Waiting', 'Notified')) AS ActiveReservations,
                  (SELECT COUNT(*) FROM Booking WHERE Status = 'Confirmed') AS ActiveBookings,
                  (SELECT COUNT(*) FROM Membership WHERE EndDate >= CAST(GETDATE() AS DATE)) AS ActiveMemberships,
                  (SELECT COUNT(*) FROM Membership WHERE EndDate < CAST(GETDATE() AS DATE)) AS ExpiredMemberships");
            return t.Rows[0];
        }

        // Builds one of the report types for a date range and records it in the Report table.
        public DataTable GenerateReport(int ownerID, string reportType, DateTime from, DateTime to)
        {
            DateTime toExclusive = to.Date.AddDays(1);
            string sql;
            switch (reportType)
            {
                case "Library Overview":
                    sql = @"SELECT
                      (SELECT COUNT(*) FROM Student) AS TotalStudents,
                      (SELECT COUNT(*) FROM Book) AS TotalBooks,
                      (SELECT COUNT(*) FROM Book WHERE Status = 'Available') AS AvailableBooks,
                      (SELECT COUNT(*) FROM Book WHERE Status = 'Borrowed') AS BorrowedBooks,
                      (SELECT COUNT(*) FROM Loan WHERE ReturnDate IS NULL) AS ActiveLoans,
                      (SELECT COUNT(*) FROM Loan WHERE ReturnDate IS NULL AND DueDate < CAST(GETDATE() AS DATE)) AS OverdueLoans,
                      (SELECT ISNULL(SUM(Amount), 0) FROM Fine WHERE IsPaid = 0) AS OutstandingFines,
                      (SELECT ISNULL(SUM(Amount), 0) FROM Fine WHERE IsPaid = 1) AS PaidFines,
                      (SELECT COUNT(*) FROM Reservation WHERE Status IN ('Waiting', 'Notified')) AS ActiveReservations,
                      (SELECT COUNT(*) FROM Booking WHERE Status = 'Confirmed') AS ActiveBookings,
                      (SELECT COUNT(*) FROM Membership WHERE EndDate >= CAST(GETDATE() AS DATE)) AS ActiveMemberships,
                      (SELECT COUNT(*) FROM Membership WHERE EndDate < CAST(GETDATE() AS DATE)) AS ExpiredMemberships";
                    break;
                case "Loans in Period":
                    sql = @"SELECT l.LoanID, u.Name AS Student, b.Title AS BookTitle, l.BorrowDate, l.DueDate, l.ReturnDate,
                                   CASE WHEN l.IsOverdue = 1 THEN 'Yes' ELSE 'No' END AS ReturnedLate
                            FROM Loan AS l
                            JOIN Users AS u ON u.UserID = l.StudentUserID
                            JOIN Book AS b ON b.BookID = l.BookID
                            WHERE l.BorrowDate >= @from AND l.BorrowDate < @to
                            ORDER BY l.BorrowDate";
                    break;
                case "Overdue Loans (as of today)":
                    sql = @"SELECT l.LoanID, u.Name AS Student, b.Title AS BookTitle, l.DueDate,
                                   DATEDIFF(DAY, l.DueDate, GETDATE()) AS DaysOverdue
                            FROM Loan AS l
                            JOIN Users AS u ON u.UserID = l.StudentUserID
                            JOIN Book AS b ON b.BookID = l.BookID
                            WHERE l.ReturnDate IS NULL AND l.DueDate < CAST(GETDATE() AS DATE)
                            ORDER BY l.DueDate";
                    break;
                case "Fines in Period":
                    sql = @"SELECT f.FineID, u.Name AS Student, b.Title AS BookTitle, f.Amount, f.FineDate,
                                   CASE WHEN f.IsPaid = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                            FROM Fine AS f
                            JOIN Loan AS l ON l.LoanID = f.LoanID
                            JOIN Book AS b ON b.BookID = l.BookID
                            JOIN Users AS u ON u.UserID = f.StudentUserID
                            WHERE f.FineDate >= @from AND f.FineDate < @to
                            ORDER BY f.FineDate";
                    break;
                case "Reservations in Period":
                    sql = @"SELECT r.ReservationID, u.Name AS Student, b.Title AS BookTitle, r.ReservationDate,
                                   r.QueuePosition, r.Status
                            FROM Reservation AS r
                            JOIN Users AS u ON u.UserID = r.StudentUserID
                            JOIN Book AS b ON b.BookID = r.BookID
                            WHERE r.ReservationDate >= @from AND r.ReservationDate < @to
                            ORDER BY r.ReservationDate";
                    break;
                case "Study Room & Digital Bookings in Period":
                    sql = @"SELECT bk.BookingID, u.Name AS Student, res.Name AS Resource, res.Type,
                                   bk.StartTime, bk.EndTime, bk.Status
                            FROM Booking AS bk
                            JOIN Users AS u ON u.UserID = bk.StudentUserID
                            JOIN Resource AS res ON res.ResourceID = bk.ResourceID
                            WHERE bk.StartTime >= @from AND bk.StartTime < @to
                            ORDER BY bk.StartTime";
                    break;
                case "Membership Status":
                    sql = @"SELECT u.Name AS Student, m.StartDate, m.EndDate, m.Fee,
                                   CASE WHEN m.EndDate >= CAST(GETDATE() AS DATE) THEN 'Active' ELSE 'Expired' END AS Status
                            FROM Membership AS m
                            JOIN Users AS u ON u.UserID = m.StudentUserID
                            ORDER BY u.Name";
                    break;
                case "Book Inventory":
                    sql = @"SELECT b.Title, b.Author, q.Code AS BarcodeCode, b.Shelf, b.Aisle, b.Status
                            FROM Book AS b LEFT JOIN QRBarcode AS q ON q.BookID = b.BookID
                            ORDER BY b.Title";
                    break;
                default:
                    throw new ArgumentException("Unknown report type: " + reportType);
            }

            DataTable table = GetTable(sql, "@from", from.Date, "@to", toExclusive);

            using (SqlConnection conn = OpenConnection())
            {
                Execute(conn, null, "INSERT INTO Report (OwnerID, ReportType, GeneratedDate) VALUES (@o, @type, GETDATE())",
                    "@o", ownerID, "@type", reportType);
            }
            return table;
        }
    }
}
