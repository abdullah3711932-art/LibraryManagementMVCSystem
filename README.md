# Abdullah's Library Management System — ASP.NET Core MVC

A complete local practice application in **C#**, using **ASP.NET Core MVC on .NET 10**, **Entity Framework Core 10**, **SQL Server**, and **ASP.NET Core Identity**. It includes controllers, Razor views, models, CSS, JavaScript, database configuration and checks. No frontend framework or CDN is required.

**Start with `START-HERE-URDU.md` if you prefer easy Roman Urdu.**

## 1. Open and run in Visual Studio 2026

1. Extract the entire ZIP to a normal folder, for example `D:\Projects\LibraryManagementMvc`. Do not run it from inside the ZIP.
2. In Visual Studio 2026 choose **Open a project or solution** and open `LibraryManagementMvc.sln`.
3. Make sure the **ASP.NET and web development** workload and **.NET 10 SDK** are installed. This project does not target Visual Studio 2013 or .NET Framework.
4. Choose your SQL Server connection below. You need a SQL Server engine, not just SQL Server Management Studio. Use SQL Server / LocalDB 2019 or newer for this project.
5. Save `appsettings.json`. Keep the database name `AbdullahLmsMvc` for your first run.
6. Allow NuGet to restore the two packages. Internet is needed for the first restore. Build with **Ctrl+Shift+B**.
7. Choose the **https** launch profile and press **Ctrl+F5**. If prompted, trust the local development HTTPS certificate. Alternatively run `dotnet dev-certs https --trust` from a terminal.
8. The first development run creates the database, tables and initial reference data. Your SQL login must be allowed to create the new database.
9. The browser opens `https://localhost:7143`. Create your own librarian username, email and password on the first-run screen. There is no default password. Use at least 10 characters with uppercase, lowercase, a number and a symbol.
10. Add a book and a member, then issue your first loan.

### Option A — LocalDB (already configured)

If SQL Server Express LocalDB is installed, keep:

```json
"ConnectionStrings": {
  "LMSConnection": "Server=ABDULLAH-BHATTI\SQLEXPRESS;Database=AbdullahLmsMvc;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

`MSSQLLocalDB` is the modern default instance. The old Visual Studio 2013 `v11.0` instance is not the intended database engine for this project. You can check installed LocalDB instances with `sqllocaldb info`.

### Option B — Your existing SQL Express instance

For a local instance named `SQLEXPRESS`, change only the server part:

```json
"ConnectionStrings": {
  "LMSConnection": "Server=.\\SQLEXPRESS;Database=AbdullahLmsMvc;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

If SSMS uses a machine name, copy that exact server name. For example, `ABDULLAH-BHATTI\SQLEXPRESS` is written as `ABDULLAH-BHATTI\\SQLEXPRESS` inside JSON. Use your actual server name; this is only an example.

**This creates a new database. It does not automatically convert or import your old WinForms database.** Existing tables have different columns and relationships. Importing old data requires a separate mapping step; see `docs/DATABASE-MAP.md`.

### Terminal alternative

Run these commands from the folder containing `LibraryManagementMvc.csproj`:

```powershell
dotnet restore
dotnet build
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Stop the terminal server with Ctrl+C. Both Visual Studio profiles set `ASPNETCORE_ENVIRONMENT=Development`, which enables the local database initialization and first-account setup.

## 2. What is included?

| Module | Implemented behavior |
|---|---|
| Account | Local first-run account creation, login, logout, change password, password hashing and failed-login lockout |
| Overview / statistics | Titles, copies, active members, available stock, active loans, overdue loans, outstanding fines, collected payments and purchase spending |
| Books | Add, search, edit, delete unused records, retire titles, opening stock, language, subcategory, branch, shelf and publication year |
| Members | Add, search, edit, delete unused records, CNIC/phone/email validation, membership and active/inactive status |
| Languages | Add, search, edit and delete unused values |
| Categories / subcategories | Add, search, edit and delete; each subcategory belongs to a category |
| Branches / shelves | Add, search, edit and delete; the book form loads shelves for its chosen branch |
| Issue / return | Available-copy checking, duplicate-loan prevention, return history, automatic copy updates and overdue fine calculation |
| Renewal | Extend an active loan before it becomes overdue |
| Fine policies | Named daily rates; an issued loan keeps a snapshot of its rate |
| Fines / payments | Paid/unpaid/part-paid status, partial payments, balance checks, payment history and printable receipts |
| Suppliers | Add, search, edit and delete unused records |
| Purchases | Record received copies and cost; update stock in the same transaction; reject repeated form submissions |
| Shared UI | Responsive navigation, pagination, searchable lists, validation messages and confirmation pages |

The application is a **single-library staff workspace**. The first account is the librarian; there is no member self-service portal, public registration, separate staff roles, barcode scanner, email delivery, or automatic import from the desktop application.

Master records support editing and deletion when not referenced. Loans, returns, payments and purchases keep their transaction history. Loans can be renewed and returned; posted financial transactions are not edited or deleted through the UI. This version does not implement refunds, purchase reversals or audit logs for manual stock corrections.

## 3. Your first complete workflow

1. The initial seed creates English and Urdu, Computer science → Programming, Main Branch in Sargodha, shelf A-01, and a standard PKR 100/day fine policy. Change the rate before issuing books if needed.
2. **Books → Add a book**: enter a title and author, choose English, Programming, Main Branch, A-01, and enter **2 total copies**.
3. **Members → Add record**: enter a name, a unique registration number such as `MEM-001`, and leave the member Active. CNIC, phone, email, address and DOB are optional; when entered they must be valid.
4. **Issue & return → Issue a book**: choose the member and book, issue today and set a due date. Available copies fall from 2 to 1.
5. Open the same member/book again: a second active loan of the same title is blocked. Another member may borrow the other copy.
6. Return the book. Available copies go back to 2. A return on/before the due date has no fine.
7. For an overdue practice example, create another loan with issue date four days ago and due date two days ago. Return it today. At PKR 100/day, the fine is **PKR 200**.
8. You are sent to the fine page. Record PKR 50, then reopen it and record PKR 150. It becomes Paid. Open either receipt and print if needed.
9. Add a supplier, then record a purchase of **3 additional copies**. Total and available copies both increase by 3.

### Copy-count rules

- One `Book` row represents one title/edition in one branch and its pool of copies.
- `TotalCopies` includes copies currently borrowed; `AvailableCopies` counts copies ready to issue.
- Opening stock is entered on the book form. If all stock will be entered through Purchases, create the title with **0** total copies first.
- Purchases **add** stock. Do not enter the same received copies as both opening stock and a purchase.
- Issuing reduces available copies by one; returning increases them by one.
- Editing total copies adjusts available copies by the difference. It cannot reduce total below the number currently on loan.
- Retiring a title stops new issues. Existing loans can still be returned.

### Fine rules

```text
Late days = max(0, ReturnDate - DueDate), measured in calendar days
Fine = Late days × daily rate saved on the loan
Balance = Fine amount - recorded payments
```

The library calendar uses `Asia/Karachi`. Change `Library:TimeZoneId` if needed. Money is stored as `decimal(18,2)` and displayed in PKR. No holidays, grace days or fine caps are applied. A fine is created on return, not automatically on each overdue day. Therefore the overview's outstanding fines exclude estimates for books still on loan.

## 4. Where to find the code

| Folder/file | Purpose |
|---|---|
| `Program.cs` | Configure MVC, SQL Server, Identity, services, authentication and routes |
| `Models/` | Database entities and validation rules |
| `Data/LibraryDbContext.cs` | Tables, relationships, constraints, indexes and decimal precision |
| `Data/SeedData.cs` | Initial reference values only; no fake members, passwords or loans |
| `Controllers/` | HTTP requests, form handling, searching, editing and page selection |
| `Services/LibraryService.cs` | Transactions for issuing, returning, renewing, paying and purchasing |
| `Services/LoanRules.cs` | Fine calculation rules |
| `Services/LookupService.cs` | Dropdown values |
| `ViewModels/` | Form inputs, dashboard values and pagination |
| `Views/` | The full Razor user interface |
| `wwwroot/css/site.css` | Navy and teal theme |
| `wwwroot/js/site.js` | Mobile menu, printing and submit-button behavior |
| `Database/Schema.sql` | Generated SQL Server schema for an empty database; optional because first-run initialization creates it |
| `checks/` | Runnable model and business-rule checks without a database |

Request example: `/Books/Index` → `BooksController.Index` → `LibraryDbContext.Books` → `Views/Books/Index.cshtml` → browser.

This project uses **`EnsureCreatedAsync` for initial local practice setup**. It intentionally does not ship EF migrations. Changing a model later does not update an existing database. Do not run `Update-Database` expecting migrations to exist. For continued development, back up your data and adopt a proper migrations baseline, or create a newly named practice database after a schema change. Never delete your original LMS database to fix a setup error.

## 5. Validation and limitations

The packaged C# and Razor source was built using .NET 10. The included checks cover date/fine boundaries, input validation, stock labels, partial balances, concurrency metadata, uniqueness constraints, delete rules, currency precision, SQL generation and SQL translation of the payment version predicate.

To repeat them:

```powershell
dotnet run --project checks/LibraryManagementMvc.Checks.csproj
```

To regenerate the optional DDL after intentionally changing the model:

```powershell
dotnet run --project checks/LibraryManagementMvc.Checks.csproj -- --write-schema Database/Schema.sql
```

**A live SQL Server was not available in the build environment. Database initialization and the complete login/issue/return/payment flow must be verified on your SQL Server.** See `docs/MANUAL-TESTS.md` for the sequence. The source is a complete practice application, not a claim of production certification.

The first-account setup endpoint is available only in Development, from a loopback address, while no accounts exist. It is not a public signup page. Passwords are handled by ASP.NET Core Identity; all data pages require authentication and POST forms validate anti-forgery tokens. Before any future public deployment, complete database migrations, hosting configuration, account recovery, backup and application-specific access requirements.

## 6. Common problems

| Problem | What to check |
|---|---|
| `.NET 10` target unavailable / NETSDK1045 | Install the .NET 10 SDK and update Visual Studio 2026, then reopen the solution |
| NuGet restore fails | Restore while online; verify the `nuget.org` package source is enabled |
| SQL connection error 26 / server not found | The SQL Server engine must be installed and running; use the exact SSMS instance name |
| LocalDB not found | Install the SQL Server Express LocalDB component, or use your running SQL Express instance |
| `CREATE DATABASE permission denied` | Use an account with create permission, or have an administrator create a new empty `AbdullahLmsMvc` database and grant access |
| Invalid column/table name | Confirm you are using the new database and not the WinForms database or an older version of this schema |
| Empty dropdown | Add the related master record first; issue screens show only active members, active policies and available books |
| A record cannot be deleted | It has dependent records. Preserve history; deactivate the book/member where supported |
| Book/payment changed while saving | Reopen the item to get its latest version; another operation may have updated stock or balance |
| HTTPS certificate error | Run `dotnet dev-certs https --trust`; the local `http` profile is also available for development |
| Browser did not open | Open the localhost URL printed by Visual Studio or `dotnet run` |

## Microsoft reference material

- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
- [ASP.NET Core MVC introduction](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/start-mvc?view=aspnetcore-10.0&tabs=visual-studio)
- [EF Core SQL Server provider](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/)
- [EF Core SQL Server 10.0.12 package](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer/10.0.12)

Dependency versions are pinned in the project file. The UI assets are included locally; no npm build is required.
