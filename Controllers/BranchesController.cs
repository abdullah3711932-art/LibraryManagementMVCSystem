using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class BranchesController(LibraryDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<Branch> query = db.Branches.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.BranchName.Contains(q) || x.BranchCode.Contains(q));
        return View(await PageResult<Branch>.CreateAsync(query.OrderByDescending(x => x.BranchID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new Branch());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("BranchCode,BranchName,BranchLocation")] Branch model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.Branches.Add(model);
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
        var model = await db.Branches.AsNoTracking().SingleOrDefaultAsync(x => x.BranchID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("BranchID,BranchCode,BranchName,BranchLocation")] Branch model)
    {
        if (id != model.BranchID) return BadRequest();
        if (!await db.Branches.AnyAsync(x => x.BranchID == id)) return NotFound();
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
        var model = await db.Branches.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.BranchName, Module = "Branches" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.Branches.FindAsync(id);
        if (model is null) return NotFound();
        db.Branches.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        await Task.CompletedTask;
    }
    private async Task ValidateReferences(Branch model)
    {
        await Task.CompletedTask;
        
    }
    private static void Normalize(Branch model)
    {
        model.BranchCode = model.BranchCode.Trim();
        model.BranchName = model.BranchName.Trim();
        model.BranchLocation = string.IsNullOrWhiteSpace(model.BranchLocation) ? null : model.BranchLocation.Trim();
    }
}
