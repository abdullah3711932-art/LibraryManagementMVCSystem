using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class CategoriesController(LibraryDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<BookCategory> query = db.BookCategories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.CategoryName.Contains(q));
        return View(await PageResult<BookCategory>.CreateAsync(query.OrderByDescending(x => x.CategoryID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new BookCategory());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("CategoryName,IsActive")] BookCategory model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.BookCategories.Add(model);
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
        var model = await db.BookCategories.AsNoTracking().SingleOrDefaultAsync(x => x.CategoryID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("CategoryID,CategoryName,IsActive")] BookCategory model)
    {
        if (id != model.CategoryID) return BadRequest();
        if (!await db.BookCategories.AnyAsync(x => x.CategoryID == id)) return NotFound();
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
        var model = await db.BookCategories.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.CategoryName, Module = "Categories" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.BookCategories.FindAsync(id);
        if (model is null) return NotFound();
        db.BookCategories.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        await Task.CompletedTask;
    }
    private async Task ValidateReferences(BookCategory model)
    {
        await Task.CompletedTask;
        
    }
    private static void Normalize(BookCategory model)
    {
        model.CategoryName = model.CategoryName.Trim();
    }
}
