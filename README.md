# Smart Library Management System

A Windows Forms application (C#, .NET Framework 4.8, SQL Server, ADO.NET) that follows the same
project organization as the SmartDine reference project: one `DatabaseManager.cs` for all SQL,
separate model classes, WinForms partial classes (`.cs`, `.Designer.cs`, `.resx`), and navigation
with `Show()`, `Hide()` and `Close()` while passing the logged-in user's ID through constructors.

## 1. Required software

- Windows 10 or 11
- Visual Studio 2022 (any edition) with the **.NET desktop development** workload and the
  **.NET Framework 4.8 development tools** component
- SQL Server LocalDB (installed with Visual Studio), or SQL Server Express / Developer edition
- SQL Server Management Studio (optional, to run the script; `sqlcmd` also works)

## 2. Create the database

1. Open `Database/SmartLibraryDB.sql` in SQL Server Management Studio, or run:
   ```
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i Database\SmartLibraryDB.sql
   ```
2. The script creates `SmartLibraryDB`, all 16 tables, constraints, the default library policy,
   demo data and the demo accounts. **If SmartLibraryDB already exists it is dropped first.**

If your SQL Server instance is not LocalDB, check the instance name in SSMS (or `sqlcmd -L`).

## 3. Configure the connection string

Open `SmartLibrary/App.config` and edit the `SmartLibraryDB` connection string:

```xml
<add name="SmartLibraryDB"
     connectionString="Server=(localdb)\MSSQLLocalDB;Database=SmartLibraryDB;Trusted_Connection=True;TrustServerCertificate=True"
     providerName="System.Data.SqlClient" />
```

Examples: `Server=.\SQLEXPRESS` or `Server=localhost` for a local SQL Server instance.
This is the only place the connection string is stored.

## 4. Open and run the solution

1. Open `SmartLibraryManagementSystem.slnx` (or `SmartLibrary/SmartLibrary.csproj`) in Visual Studio.
2. Press **F5** (or Ctrl+F5) to build and run. The login window opens first.

## 5. Demo logins

| Role          | Email                     | Password       | Notes                                              |
|---------------|---------------------------|----------------|----------------------------------------------------|
| Student       | student@smartlib.com      | student123     | Has an active loan, a reservation and a booking    |
| Student       | omar@smartlib.com         | student123     | Has an **overdue loan** and an **unpaid fine**: borrowing is blocked until the fine is paid |
| Student       | sara@smartlib.com         | student123     | **Suspended** account: a librarian can restore it  |
| Librarian     | librarian@smartlib.com    | librarian123   | Employee ID 1001                                   |
| Library Owner | owner@smartlib.com        | owner123       | Owner ID 1                                         |

Students can also register with any University ID from the roster that has no account yet:
**ST1004, ST1005, ST1006 and ST1007** (ST1001 to ST1003 already have accounts).

## 6. What each role can do

**Student** (after login): search books (title, author, ISBN or barcode, with shelf and aisle);
borrow a book by typing or scanning its barcode; see active loans and renew them; see the full
borrowing history; reserve a borrowed copy (queue position is shown); pay overdue fines (simulated);
book a study room or open a digital resource (conflicting times are refused); view and renew
membership (simulated payment); read notifications.

**Librarian**: process returns (normal, damaged or lost), with overdue fine calculation and a
reservation-queue hand-off to the next student; add a new book copy, which creates its unique
barcode, and print a label; set a copy to Available, Damaged or Lost; search members, edit their
details, suspend or restore privileges; send automated overdue and due-soon reminders.

**Library Owner**: manage members (same screen as the librarian); generate analytical reports
(overview, loans, overdue loans, fines, reservations, room and digital bookings, membership status,
book inventory) with date-range filters, each saved in the `Report` table; configure library policies
(maximum loans, loan period, fine per overdue day, maximum renewals); create and revoke librarian accounts.

## 7. Business rules

- **Borrowing** is refused when the account is suspended, the membership has expired, the student has
  unpaid fines, the loan limit is reached, or the copy is not available. A copy that is held for the
  first student in the reservation queue can only be borrowed by that student.
- **Renewal** is refused when the loan is overdue, the renewal limit is reached, or another student is
  waiting for the book.
- **Returns** close the loan, create a fine (days late x fine per day) when applicable, update the
  book status, and notify the next student in the reservation queue.
- **Bookings** are limited to 4 hours and cannot overlap another confirmed booking of the same resource.
- **Registration** requires a University ID that is on the roster and not already registered.
- All of the above read the values from `LibraryPolicy`, so changes made by the owner take effect immediately.

## 8. Project structure

```
SmartLibraryManagementSystem.slnx
Database/
    SmartLibraryDB.sql               database script (tables, constraints, demo data)
SmartLibrary/
    SmartLibrary.csproj
    App.config                       connection string (edit here)
    Program.cs                       entry point and small shared helpers
    DatabaseManager.cs               ALL SQL queries and transactions
    Models/                          one class per UML entity (User, Student, Librarian, LibraryOwner,
                                     Book, QRBarcode, Loan, Reservation, Fine, Membership, Resource,
                                     Booking, Notification, LibraryPolicy, Report) plus OperationResult
    *.cs / *.Designer.cs / *.resx    one Windows Form per screen (19 forms)
    Properties/AssemblyInfo.cs
```

Mapping from the UML model to the database:
- `User` is the base table. `Student`, `Librarian` and `LibraryOwner` are subtype tables that share
  the `UserID` primary key (the UML generalization).
- `Book` holds one row per physical copy. `QRBarcode` has exactly one code per copy (UML 1..1).
- `Loan` has at most one active row per copy (a filtered unique index). `Fine` has at most one row per loan.
- `LibraryPolicy` has exactly one row (`PolicyID = 1`).

## 9. Design decisions and limitations (please read before the discussion)

- **Passwords are plain text.** This is intentional for the academic demo, as requested. A real system
  would store salted hashes.
- **Password reset** uses a local check: the student enters the registered email and University ID, then
  sets a new password. No email is sent.
- **Barcodes:** each copy gets a unique code (for example `LIB000012`) saved in `QRBarcode`, and a
  printable label. The code is typed or scanned as text: a USB barcode scanner works because it types
  the code into the box. The application does not draw a barcode image.
- **Payments are simulated.** Paying a fine or renewing membership only records the payment in the database.
- **Membership fee** (150 EGP per year) is a constant in `DatabaseManager`, not a policy setting.
- **Lost books** close the loan and charge only the overdue fine. The UML has no replacement-cost attribute,
  so no replacement fee is charged.
- **Fines and money use `decimal`** instead of the UML's `double`, which is the correct type for currency.
- **Digital resources** are booked for a time window; the booking shows the access information.
  The application does not control access to external databases.
- **Roles:** students are created by registration; librarians are created by the Library Owner (or the
  script); the owner account is created by the script. Staff cannot self-register.
- **Account privileges:** suspension is the privilege that is changed at run time. Revoking a librarian
  removes the librarian role and keeps the user record so past loans still show who processed them.
- **Overdue reminders** are created on demand from the librarian menu, at most once per student per day
  for the same message.

## 10. Testing

What was verified while building this project:
- All source files compile with zero errors against the .NET Framework WinForms, ADO.NET and
  configuration assemblies (checked with the Mono C# compiler; Visual Studio 2022 should build it unchanged).
- Every one of the 19 forms can be created, and its designer code runs, without errors.
- Business rules were tested in code: fine calculation, barcode code format, email validation,
  overdue days, membership and location text.
- The SQL script was checked for syntax with a T-SQL parser.

What still needs to be tested by running the application against SQL Server:
- Registration (duplicate account, University ID not on roster), login (valid and invalid), password reset.
- Borrowing an available book; borrowing an unavailable or reserved book; the loan limit; blocked borrowing
  for Omar (unpaid fine) and Sara (suspended).
- Renewal, including the renewal limit and the reservation-queue block.
- Reserving a borrowed copy and the queue position; returning a reserved copy and the hand-off notification.
- Returns: normal, damaged, lost and overdue (fine calculated and stored).
- Adding a book and getting its barcode; status changes; suspension and restore.
- Booking a study room and a conflicting booking; paying a fine; renewing membership.
- Each report, with and without date filters; policy changes taking effect; librarian add and revoke.
