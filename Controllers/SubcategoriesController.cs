using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class SubcategoriesController(LibraryDbContext db, LookupService lookups) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<BookSubcategory> query = db.BookSubcategories.AsNoTracking().Include(x => x.Category);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.SubcategoryName.Contains(q) || x.Category.CategoryName.Contains(q));
        return View(await PageResult<BookSubcategory>.CreateAsync(query.OrderByDescending(x => x.SubcategoryID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new BookSubcategory());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("CategoryID,SubcategoryName")] BookSubcategory model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.BookSubcategories.Add(model);
            try
            {
                await db.SaveChangesAsync();
                TempData["Success"] = "Record added.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException) { ModelState.AddModelError("", "Could not save. Check for duplicate values or a missing related record."); }
        }
        await LoadChoices();
        return View("Form", model);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await db.BookSubcategories.AsNoTracking().SingleOrDefaultAsync(x => x.SubcategoryID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("SubcategoryID,CategoryID,SubcategoryName")] BookSubcategory model)
    {
        if (id != model.SubcategoryID) return BadRequest();
        if (!await db.BookSubcategories.AnyAsync(x => x.SubcategoryID == id)) return NotFound();
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.Entry(model).State = EntityState.Modified;
            try
            {
                await db.SaveChangesAsync();
                TempData["Success"] = "Changes saved.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException) { ModelState.AddModelError("", "This record was removed. Reopen the list."); }
            catch (DbUpdateException) { ModelState.AddModelError("", "Could not save. Check for duplicate values or a missing related record."); }
        }
        await LoadChoices();
        return View("Form", model);
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await db.BookSubcategories.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.SubcategoryName, Module = "Subcategories" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.BookSubcategories.FindAsync(id);
        if (model is null) return NotFound();
        db.BookSubcategories.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        ViewBag.Categories = await lookups.CategoriesAsync();
    }
    private async Task ValidateReferences(BookSubcategory model)
    {
        if (!await db.BookCategories.AnyAsync(x => x.CategoryID == model.CategoryID)) ModelState.AddModelError("CategoryID", "Choose a valid category.");
        
    }
    private static void Normalize(BookSubcategory model)
    {
        model.SubcategoryName = model.SubcategoryName.Trim();
    }
}
