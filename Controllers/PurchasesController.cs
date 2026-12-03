using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class PurchasesController(LibraryDbContext db, LibraryService service, LookupService lookups, LibraryClock clock) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<Purchase> query = db.Purchases.AsNoTracking().Include(x => x.Supplier).Include(x => x.Book);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Book.BookTitle.Contains(q) || x.Supplier.Name.Contains(q));
        return View(await PageResult<Purchase>.CreateAsync(query.OrderByDescending(x => x.PurchaseID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View(new PurchaseForm { PurchaseDate = clock.Today, SubmissionToken = Guid.NewGuid() });
    }
    [HttpPost]
    public async Task<IActionResult> Create(PurchaseForm form)
    {
        if (ModelState.IsValid)
        {
            try { await service.PurchaseAsync(form); TempData["Success"] = "Purchase recorded and copies added to stock."; return RedirectToAction(nameof(Index)); }
            catch (LibraryRuleException e) { ModelState.AddModelError("", e.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "This purchase was already submitted or a related record changed. Check the purchase list before trying again."); }
        }
        await LoadChoices();
        return View(form);
    }
    private async Task LoadChoices()
    {
        ViewBag.Suppliers = await lookups.SuppliersAsync();
        ViewBag.Books = await lookups.BooksAsync();
    }
}
