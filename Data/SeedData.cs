using LibraryManagementMvc.Models;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Data;
public static class SeedData
{
    public static async Task InitializeAsync(LibraryDbContext db)
    {
        // Seed only a freshly created application database. Never invent members or loans.
        if (await db.BookLanguages.AnyAsync() || await db.Branches.AnyAsync()) return;
        db.BookLanguages.AddRange(new BookLanguage { LanguageName = "English" }, new BookLanguage { LanguageName = "Urdu" });
        var category = new BookCategory { CategoryName = "Computer science" };
        db.BookSubcategories.Add(new BookSubcategory { Category = category, SubcategoryName = "Programming" });
        var branch = new Branch { BranchCode = "101", BranchName = "Main Branch", BranchLocation = "Sargodha" };
        db.Shelves.Add(new Shelf { Branch = branch, ShelfNumber = "A-01", SectionName = "Technology" });
        db.FinePolicies.Add(new FinePolicy { FinePolicyName = "Standard overdue fine", FinePerDay = 100m });
        await db.SaveChangesAsync();
    }
}
