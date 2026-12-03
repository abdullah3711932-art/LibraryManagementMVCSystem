using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class LanguagesController(LibraryDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<BookLanguage> query = db.BookLanguages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.LanguageName.Contains(q));
        return View(await PageResult<BookLanguage>.CreateAsync(query.OrderByDescending(x => x.LanguageID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new BookLanguage());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("LanguageName")] BookLanguage model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.BookLanguages.Add(model);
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
        var model = await db.BookLanguages.AsNoTracking().SingleOrDefaultAsync(x => x.LanguageID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("LanguageID,LanguageName")] BookLanguage model)
    {
        if (id != model.LanguageID) return BadRequest();
        if (!await db.BookLanguages.AnyAsync(x => x.LanguageID == id)) return NotFound();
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
        var model = await db.BookLanguages.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.LanguageName, Module = "Languages" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.BookLanguages.FindAsync(id);
        if (model is null) return NotFound();
        db.BookLanguages.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        await Task.CompletedTask;
    }
    private async Task ValidateReferences(BookLanguage model)
    {
        await Task.CompletedTask;
        
    }
    private static void Normalize(BookLanguage model)
    {
        model.LanguageName = model.LanguageName.Trim();
    }
}
