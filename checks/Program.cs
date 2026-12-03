using System.ComponentModel.DataAnnotations;
using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

int passed = 0;
void Check(bool result, string description)
{
    if (!result) throw new Exception("FAILED: " + description);
    passed++;
    Console.WriteLine("PASS: " + description);
}
var due = new DateTime(2026, 9, 20);
Check(LoanRules.FineAmount(due, due.AddDays(-1), 100) == 0, "Early return has no fine");
Check(LoanRules.FineAmount(due, due, 100) == 0, "Due-day return has no fine");
Check(LoanRules.FineAmount(due, due.AddDays(3), 100) == 300, "Three late days cost PKR 300");
Check(LoanRules.FineAmount(new DateTime(2028, 2, 28), new DateTime(2028, 3, 1), 50) == 100, "Leap-day fine counts both late days");
Check(LoanRules.FineAmount(due, due.AddDays(3), 0) == 0, "Zero daily rate is allowed");
Check(LoanRules.FineAmount(due.AddHours(20), due.AddDays(1).AddHours(2), 100) == 100, "Fine uses calendar dates");
Check(LoanRules.HasCentsOnly(99.99m) && !LoanRules.HasCentsOnly(99.999m), "Amounts reject fractions smaller than a paisa");
bool negativeRejected = false;
try { LoanRules.FineAmount(due, due, -1); } catch (ArgumentOutOfRangeException) { negativeRejected = true; }
Check(negativeRejected, "Negative fine rate rejected");
var member = new MemberRegistration { FullName = "Test Member", RegistrationID = "T-001", CNIC = "123", Phone = "123" };
var validation = new List<ValidationResult>();
Check(!Validator.TryValidateObject(member, new ValidationContext(member), validation, true), "Short CNIC and phone rejected");
member.CNIC = "1234512345671"; member.Phone = "03001234567";
Check(Validator.TryValidateObject(member, new ValidationContext(member), new List<ValidationResult>(), true), "Valid member input accepted");
var book = new Book { IsActive = true, AvailableCopies = 1, TotalCopies = 1 };
Check(book.BookStatus == "Available", "Book availability label");
book.AvailableCopies = 0;
Check(book.BookStatus == "Issued", "No remaining copies label");
book.IsActive = false;
Check(book.BookStatus == "Inactive", "Retired title label");
book.IsActive = true; book.TotalCopies = 0;
Check(book.BookStatus == "Out of stock", "Unstocked title can receive its first purchase");
var fine = new Fine { FineAmount = 300, PaidAmount = 100 };
Check(fine.Balance == 200 && fine.FineStatus == "Part paid", "Partial payment balance");
fine.PaidAmount = 300;
Check(fine.Balance == 0 && fine.FineStatus == "Paid", "Settled fine status");

// EF's SQL Server model and DDL can be validated without contacting a database.
var options = new DbContextOptionsBuilder<LibraryDbContext>()
    .UseSqlServer("Server=localhost;Database=LmsModelValidation;Integrated Security=True;TrustServerCertificate=True;")
    .Options;
using var db = new LibraryDbContext(options);
var model = db.Model;
Check(model.FindEntityType(typeof(Book))!.FindProperty(nameof(Book.RowVersion))!.IsConcurrencyToken, "Stock edits have a concurrency token");
Check(model.FindEntityType(typeof(IssueBook))!.GetIndexes().Any(x => x.IsUnique && x.GetFilter() == "[IsReturned] = 0"), "Active member/book loan is unique");
Check(model.FindEntityType(typeof(ReturnBook))!.GetIndexes().Any(x => x.IsUnique), "Only one return per loan");
Check(model.FindEntityType(typeof(Fine))!.GetIndexes().Any(x => x.IsUnique), "Only one fine per return");
Check(model.FindEntityType(typeof(Purchase))!.GetIndexes().Any(x => x.IsUnique && x.Properties.Any(p => p.Name == "SubmissionToken")), "Duplicate purchase submissions are constrained");
Check(model.GetEntityTypes().Where(x => x.ClrType.Namespace == "LibraryManagementMvc.Models").SelectMany(x => x.GetForeignKeys()).All(x => x.DeleteBehavior == DeleteBehavior.Restrict), "Business history cannot cascade-delete");
Check(model.FindEntityType(typeof(Fine))!.FindProperty(nameof(Fine.FineAmount))!.GetScale() == 2, "Currency stored with two decimal places");
var sql = db.Database.GenerateCreateScript();
Check(sql.Contains("CK_Book_Copies") && sql.Contains("CK_Fine_Amounts"), "DDL includes stock and balance constraints");
Check(sql.Contains("AspNetUsers") && sql.Contains("PasswordHash"), "Identity schema stores password hashes");
// Verify SQL translation of the byte-array comparison used by conditional updates.
var version = new byte[8];
var concurrencySql = db.Fines.Where(x => x.FineID == 1 && x.RowVersion == version && x.FineAmount - x.PaidAmount >= 100m).ToQueryString();
Check(concurrencySql.Contains("[RowVersion] =") && concurrencySql.Contains("[PaidAmount]"), "Payment concurrency predicate translates to SQL");
var clock = new LibraryClock(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Library:TimeZoneId"] = "Asia/Karachi" }).Build());
Check(clock.Today.Kind == DateTimeKind.Unspecified && clock.Today.TimeOfDay == TimeSpan.Zero, "Library clock supplies a local calendar date");
if (args.Length == 2 && args[0] == "--write-schema")
{
    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1]))!);
    await File.WriteAllTextAsync(args[1], "-- Generated from the EF Core model. Run only in a NEW EMPTY database.\n-- Database creation, login setup and sample reference data are handled by the application.\n" + sql);
    Console.WriteLine("Wrote schema: " + args[1]);
}
Console.WriteLine($"Completed {passed} checks. No live database connection was used.");
