# Database map and desktop-project differences

The web version keeps the main business table names from the earlier LMS. It creates a new schema rather than attaching itself to the old database.

| Table | Key and relationships | Notes |
|---|---|---|
| MemberRegistration | MemberID | Unique RegistrationID; optional unique CNIC; DOB, email, phone, address; membership and status enums stored as integers |
| BookLanguage | LanguageID | Unique LanguageName |
| BookCategory | CategoryID | Unique CategoryName, IsActive flag |
| BookSubcategory | SubcategoryID → CategoryID | Unique subcategory name within a category |
| Branch | BranchID | Unique BranchCode stored as text |
| Shelf | ShelfID → BranchID | Unique shelf number within a branch |
| Book | BookID → LanguageID, SubcategoryID, BranchID, optional ShelfID | Title/edition stock pool; TotalCopies, AvailableCopies, IsActive and SQL rowversion |
| FinePolicy | FinePolicyID | Policy name, daily rate, active flag |
| IssueBook | IssueID → MemberID, BookID, FinePolicyID | Dates, daily-rate snapshot, IsReturned, rowversion; unique active member/book pair |
| ReturnBook | ReturnID → IssueID | One return per loan; return date, late days and assessed amount |
| Fine | FineID → ReturnID, FinePolicyID | One fine per overdue return; assessed amount, paid amount and rowversion |
| FinePayment | PaymentID → FineID | Amount, payment date, payment method and optional reference |
| Supplier | SupplierID | Name, contact, address and optional CNIC |
| Purchase | PurchaseID → SupplierID, BookID | Quantity, total cost, date, notes and unique submission token |
| AspNetUsers and related Identity tables | Identity-generated keys | Secure account store, password hashes and login lockout |

All business foreign keys use restricted deletion. Financial values use decimal(18,2). The generated DDL is in `Database/Schema.sql`.

## Changes to understand before importing existing data

- The old custom Login table is replaced by ASP.NET Core Identity. Do not copy plaintext passwords into the Identity tables.
- `Membership Type` is represented by `MembershipType`; `MemberStatus` and payment methods use enums. Convert old text values deliberately.
- BookStatus is calculated from IsActive and copy counts, not stored as a mutable status string.
- A Book row is a title/edition at one branch. It can contain several copies. Individual barcoded-copy tracking would require an additional BookCopy table.
- Loans retain the policy and daily rate used when they were issued. Renewals change the due date; closed loans are retained.
- `Fine.PaidAmount` is updated atomically with each `FinePayment` insertion. Partial payments are supported.
- One member cannot borrow another copy of the same Book row until the first loan is returned. Different members may borrow different copies.
- Fines are created only for positive overdue amounts. On-time returns still have a ReturnBook record.
- Purchase quantity adds physical stock. Posted purchase/payment records are retained; reversal workflows are not implemented.
- SQL rowversion is a concurrency token, not a date/time column. It prevents stale book edits, renewals and payment submissions from overwriting newer state.
- Category IsActive is descriptive in this version; circulation eligibility is controlled by Book.IsActive, MemberStatus and FinePolicy.IsActive.

An old-data import should resolve lookup IDs first, map members/books next, and reconcile active issues, returns, fines and stock counts. Do that against a backup/copy with explicit mapping rather than pointing this app at the desktop database.
