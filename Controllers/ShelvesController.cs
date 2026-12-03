using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class ShelvesController(LibraryDbContext db, LookupService lookups) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<Shelf> query = db.Shelves.AsNoTracking().Include(x => x.Branch);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.ShelfNumber.Contains(q) || x.Branch.BranchName.Contains(q));
        return View(await PageResult<Shelf>.CreateAsync(query.OrderByDescending(x => x.ShelfID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new Shelf());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("BranchID,ShelfNumber,SectionName")] Shelf model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.Shelves.Add(model);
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
        var model = await db.Shelves.AsNoTracking().SingleOrDefaultAsync(x => x.ShelfID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("ShelfID,BranchID,ShelfNumber,SectionName")] Shelf model)
    {
        if (id != model.ShelfID) return BadRequest();
        if (!await db.Shelves.AnyAsync(x => x.ShelfID == id)) return NotFound();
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
        var model = await db.Shelves.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.ShelfNumber, Module = "Shelves" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.Shelves.FindAsync(id);
        if (model is null) return NotFound();
        db.Shelves.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        ViewBag.Branches = await lookups.BranchesAsync();
    }
    private async Task ValidateReferences(Shelf model)
    {
        if (!await db.Branches.AnyAsync(x => x.BranchID == model.BranchID)) ModelState.AddModelError("BranchID", "Choose a valid branch.");
        if (model.ShelfID > 0 && await db.Books.AnyAsync(x => x.ShelfID == model.ShelfID && x.BranchID != model.BranchID))
            ModelState.AddModelError("BranchID", "This shelf has books. Move the books before changing its branch.");
        
    }
    private static void Normalize(Shelf model)
    {
        model.ShelfNumber = model.ShelfNumber.Trim();
        model.SectionName = string.IsNullOrWhiteSpace(model.SectionName) ? null : model.SectionName.Trim();
    }
}
