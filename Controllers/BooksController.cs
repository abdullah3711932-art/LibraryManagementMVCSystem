using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class BooksController(LibraryDbContext db, LookupService lookups) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1, string? filter = null)
    {
        IQueryable<Book> query = db.Books.AsNoTracking().Include(x => x.Language).Include(x => x.Subcategory).ThenInclude(x => x.Category).Include(x => x.Branch).Include(x => x.Shelf);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.BookTitle.Contains(q) || (x.AuthorName != null && x.AuthorName.Contains(q)) || (x.ISBN != null && x.ISBN.Contains(q)));
        if (filter == "available") query = query.Where(x => x.IsActive && x.AvailableCopies > 0);
        if (filter == "issued") query = query.Where(x => x.TotalCopies > x.AvailableCopies);
        return View(await PageResult<Book>.CreateAsync(query.OrderByDescending(x => x.BookID), page, q, filter));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var book = new Book();
        await LoadChoices(book);
        return View("Form", book);
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("BookTitle,AuthorName,ISBN,LanguageID,SubcategoryID,BranchID,ShelfID,PublicationYear,TotalCopies,IsActive")] Book model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            model.BookTitle = model.BookTitle.Trim();
            model.AvailableCopies = model.TotalCopies;
            db.Books.Add(model);
            try { await db.SaveChangesAsync(); TempData["Success"] = "Book added."; return RedirectToAction(nameof(Index)); }
            catch (DbUpdateException) { ModelState.AddModelError("", "Could not save. Check the selected language, subcategory, branch and shelf."); }
        }
        await LoadChoices(model);
        return View("Form", model);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await db.Books.AsNoTracking().SingleOrDefaultAsync(x => x.BookID == id);
        if (book is null) return NotFound();
        await LoadChoices(book);
        return View("Form", book);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("BookID,BookTitle,AuthorName,ISBN,LanguageID,SubcategoryID,BranchID,ShelfID,PublicationYear,TotalCopies,IsActive")] Book model, string version)
    {
        if (id != model.BookID) return BadRequest();
        var book = await db.Books.SingleOrDefaultAsync(x => x.BookID == id);
        if (book is null) return NotFound();
        await ValidateReferences(model);
        var onLoan = book.TotalCopies - book.AvailableCopies;
        if (model.TotalCopies < onLoan) ModelState.AddModelError("TotalCopies", $"At least {onLoan} copies are currently on loan.");
        if (onLoan > 0 && model.BranchID != book.BranchID) ModelState.AddModelError("BranchID", "Return all copies before moving this book to another branch.");
        byte[] originalVersion = [];
        try { originalVersion = Convert.FromBase64String(version ?? ""); }
        catch (FormatException) { ModelState.AddModelError("", "Invalid form. Reopen this book."); }
        if (originalVersion.Length != 8) ModelState.AddModelError("", "This form is out of date. Reopen this book.");
        if (ModelState.IsValid)
        {
            db.Entry(book).Property(x => x.RowVersion).OriginalValue = originalVersion;
            book.BookTitle = model.BookTitle.Trim(); book.AuthorName = model.AuthorName; book.ISBN = model.ISBN;
            book.LanguageID = model.LanguageID; book.SubcategoryID = model.SubcategoryID;
            book.BranchID = model.BranchID; book.ShelfID = model.ShelfID; book.PublicationYear = model.PublicationYear;
            book.AvailableCopies += model.TotalCopies - book.TotalCopies;
            book.TotalCopies = model.TotalCopies; book.IsActive = model.IsActive;
            try { await db.SaveChangesAsync(); TempData["Success"] = "Book updated."; return RedirectToAction(nameof(Index)); }
            catch (DbUpdateConcurrencyException) { ModelState.AddModelError("", "A loan, return, purchase or edit changed this book. Reopen the book before saving again."); }
            catch (DbUpdateException) { ModelState.AddModelError("", "Could not save. Check related records and copy totals."); }
        }
        model.RowVersion = originalVersion;
        await LoadChoices(model);
        return View("Form", model);
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await db.Books.FindAsync(id);
        if (book is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = book.BookTitle, Module = "Books" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await db.Books.FindAsync(id);
        if (book is null) return NotFound();
        db.Books.Remove(book);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Book deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This book has transaction history. Edit it and clear Active to retire it."; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Shelves(int branchID) => Json(await lookups.ShelvesAsync(branchID));
    private async Task LoadChoices(Book book)
    {
        ViewBag.Languages = await lookups.LanguagesAsync();
        ViewBag.Subcategories = await lookups.SubcategoriesAsync();
        ViewBag.Branches = await lookups.BranchesAsync();
        ViewBag.Shelves = await lookups.ShelvesAsync(book.BranchID);
    }
    private async Task ValidateReferences(Book book)
    {
        if (!await db.BookLanguages.AnyAsync(x => x.LanguageID == book.LanguageID)) ModelState.AddModelError("LanguageID", "Choose a language.");
        if (!await db.BookSubcategories.AnyAsync(x => x.SubcategoryID == book.SubcategoryID)) ModelState.AddModelError("SubcategoryID", "Choose a subcategory.");
        if (!await db.Branches.AnyAsync(x => x.BranchID == book.BranchID)) ModelState.AddModelError("BranchID", "Choose a branch.");
        if (book.ShelfID.HasValue && !await db.Shelves.AnyAsync(x => x.ShelfID == book.ShelfID && x.BranchID == book.BranchID)) ModelState.AddModelError("ShelfID", "Choose a shelf in the selected branch.");
    }
}
