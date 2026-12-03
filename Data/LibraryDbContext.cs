using LibraryManagementMvc.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementMvc.Data;
public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : IdentityDbContext(options)
{
    public DbSet<BookLanguage> BookLanguages => Set<BookLanguage>();
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();
    public DbSet<BookSubcategory> BookSubcategories => Set<BookSubcategory>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Shelf> Shelves => Set<Shelf>();
    public DbSet<FinePolicy> FinePolicies => Set<FinePolicy>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<MemberRegistration> MemberRegistrations => Set<MemberRegistration>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<IssueBook> IssueBooks => Set<IssueBook>();
    public DbSet<ReturnBook> ReturnBooks => Set<ReturnBook>();
    public DbSet<Fine> Fines => Set<Fine>();
    public DbSet<FinePayment> FinePayments => Set<FinePayment>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<BookLanguage>().ToTable("BookLanguage");
        b.Entity<BookCategory>().ToTable("BookCategory");
        b.Entity<BookSubcategory>().ToTable("BookSubcategory");
        b.Entity<Branch>().ToTable("Branch");
        b.Entity<Shelf>().ToTable("Shelf");
        b.Entity<FinePolicy>().ToTable("FinePolicy");
        b.Entity<Supplier>().ToTable("Supplier");
        b.Entity<MemberRegistration>().ToTable("MemberRegistration");
        b.Entity<Book>().ToTable("Book");
        b.Entity<IssueBook>().ToTable("IssueBook");
        b.Entity<ReturnBook>().ToTable("ReturnBook");
        b.Entity<Fine>().ToTable("Fine");
        b.Entity<FinePayment>().ToTable("FinePayment");
        b.Entity<Purchase>().ToTable("Purchase");
        b.Entity<BookLanguage>().HasIndex(x => x.LanguageName).IsUnique();
        b.Entity<BookCategory>().HasIndex(x => x.CategoryName).IsUnique();
        b.Entity<BookSubcategory>().HasIndex(x => new { x.CategoryID, x.SubcategoryName }).IsUnique();
        b.Entity<Branch>().HasIndex(x => x.BranchCode).IsUnique();
        b.Entity<Shelf>().HasIndex(x => new { x.BranchID, x.ShelfNumber }).IsUnique();
        b.Entity<MemberRegistration>().HasIndex(x => x.RegistrationID).IsUnique();
        b.Entity<MemberRegistration>().HasIndex(x => x.CNIC).IsUnique().HasFilter("[CNIC] IS NOT NULL");
        b.Entity<FinePolicy>().HasIndex(x => x.FinePolicyName).IsUnique();
        b.Entity<BookSubcategory>().HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryID);
        b.Entity<Shelf>().HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchID);
        b.Entity<Book>().HasOne(x => x.Language).WithMany().HasForeignKey(x => x.LanguageID);
        b.Entity<Book>().HasOne(x => x.Subcategory).WithMany().HasForeignKey(x => x.SubcategoryID);
        b.Entity<Book>().HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchID);
        b.Entity<Book>().HasOne(x => x.Shelf).WithMany().HasForeignKey(x => x.ShelfID);
        b.Entity<IssueBook>().HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberID);
        b.Entity<IssueBook>().HasOne(x => x.Book).WithMany().HasForeignKey(x => x.BookID);
        b.Entity<IssueBook>().HasOne(x => x.FinePolicy).WithMany().HasForeignKey(x => x.FinePolicyID);
        b.Entity<IssueBook>().HasIndex(x => new { x.MemberID, x.BookID }).IsUnique().HasFilter("[IsReturned] = 0");
        b.Entity<IssueBook>().HasIndex(x => new { x.IsReturned, x.DueDate });
        b.Entity<ReturnBook>().HasOne(x => x.Issue).WithOne(x => x.Return).HasForeignKey<ReturnBook>(x => x.IssueID);
        b.Entity<Fine>().HasOne(x => x.Return).WithOne(x => x.Fine).HasForeignKey<Fine>(x => x.ReturnID);
        b.Entity<Fine>().HasOne(x => x.FinePolicy).WithMany().HasForeignKey(x => x.FinePolicyID);
        b.Entity<FinePayment>().HasOne(x => x.Fine).WithMany(x => x.Payments).HasForeignKey(x => x.FineID);
        b.Entity<Purchase>().HasIndex(x => x.SubmissionToken).IsUnique();
        b.Entity<Purchase>().HasOne(x => x.Book).WithMany().HasForeignKey(x => x.BookID);
        b.Entity<Purchase>().HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierID);
        b.Entity<Book>().ToTable(t => t.HasCheckConstraint("CK_Book_Copies", "[TotalCopies] >= 0 AND [TotalCopies] <= 1000000 AND [AvailableCopies] >= 0 AND [AvailableCopies] <= [TotalCopies]"));
        b.Entity<IssueBook>().ToTable(t => t.HasCheckConstraint("CK_Issue_Dates", "[DueDate] >= [IssueDate] AND [FinePerDay] >= 0"));
        b.Entity<Fine>().ToTable(t => t.HasCheckConstraint("CK_Fine_Amounts", "[FineAmount] > 0 AND [PaidAmount] >= 0 AND [PaidAmount] <= [FineAmount]"));
        b.Entity<FinePolicy>().ToTable(t => t.HasCheckConstraint("CK_Policy_Rate", "[FinePerDay] >= 0"));
        b.Entity<ReturnBook>().ToTable(t => t.HasCheckConstraint("CK_Return_Fine", "[DaysLate] >= 0 AND [FineAmount] >= 0"));
        b.Entity<FinePayment>().ToTable(t => t.HasCheckConstraint("CK_Payment_Amount", "[Amount] > 0"));
        b.Entity<Purchase>().ToTable(t => t.HasCheckConstraint("CK_Purchase_Amounts", "[Quantity] > 0 AND [TotalCost] >= 0"));
        // No cascading deletion of circulation or financial history.
        foreach (var entity in b.Model.GetEntityTypes())
        {
            if (entity.ClrType.Namespace == "LibraryManagementMvc.Models")
                foreach (var fk in entity.GetForeignKeys()) fk.DeleteBehavior = DeleteBehavior.Restrict;
            foreach (var p in entity.GetProperties())
                if (p.ClrType == typeof(decimal)) { p.SetPrecision(18); p.SetScale(2); }
        }
    }
}
