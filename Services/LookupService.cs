using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Services;
public class LookupService(LibraryDbContext db)
{
    public async Task<List<SelectListItem>> CategoriesAsync() => await db.BookCategories.OrderBy(x => x.CategoryName)
        .Select(x => new SelectListItem(x.CategoryName, x.CategoryID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> BranchesAsync() => await db.Branches.OrderBy(x => x.BranchName)
        .Select(x => new SelectListItem(x.BranchName, x.BranchID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> LanguagesAsync() => await db.BookLanguages.OrderBy(x => x.LanguageName)
        .Select(x => new SelectListItem(x.LanguageName, x.LanguageID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> SubcategoriesAsync() => await db.BookSubcategories.OrderBy(x => x.Category.CategoryName).ThenBy(x => x.SubcategoryName)
        .Select(x => new SelectListItem(x.Category.CategoryName + " / " + x.SubcategoryName, x.SubcategoryID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> ShelvesAsync(int branchID) => await db.Shelves.Where(x => x.BranchID == branchID).OrderBy(x => x.ShelfNumber)
        .Select(x => new SelectListItem(x.ShelfNumber + " - " + x.SectionName, x.ShelfID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> MembersAsync() => await db.MemberRegistrations.Where(x => x.MemberStatus == MemberState.Active).OrderBy(x => x.FullName)
        .Select(x => new SelectListItem(x.RegistrationID + " - " + x.FullName, x.MemberID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> BooksAsync(bool availableOnly = false) => await db.Books.Where(x => x.IsActive && (!availableOnly || x.AvailableCopies > 0)).OrderBy(x => x.BookTitle)
        .Select(x => new SelectListItem(x.BookTitle + " (" + x.Branch.BranchName + ") - available: " + x.AvailableCopies, x.BookID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> PoliciesAsync() => await db.FinePolicies.Where(x => x.IsActive).OrderBy(x => x.FinePolicyName)
        .Select(x => new SelectListItem(x.FinePolicyName + " - PKR " + x.FinePerDay + "/day", x.FinePolicyID.ToString())).ToListAsync();
    public async Task<List<SelectListItem>> SuppliersAsync() => await db.Suppliers.OrderBy(x => x.Name)
        .Select(x => new SelectListItem(x.Name, x.SupplierID.ToString())).ToListAsync();
}
