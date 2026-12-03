using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class FinePoliciesController(LibraryDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<FinePolicy> query = db.FinePolicies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.FinePolicyName.Contains(q));
        return View(await PageResult<FinePolicy>.CreateAsync(query.OrderByDescending(x => x.FinePolicyID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new FinePolicy());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("FinePolicyName,FinePerDay,IsActive")] FinePolicy model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.FinePolicies.Add(model);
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
        var model = await db.FinePolicies.AsNoTracking().SingleOrDefaultAsync(x => x.FinePolicyID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("FinePolicyID,FinePolicyName,FinePerDay,IsActive")] FinePolicy model)
    {
        if (id != model.FinePolicyID) return BadRequest();
        if (!await db.FinePolicies.AnyAsync(x => x.FinePolicyID == id)) return NotFound();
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
        var model = await db.FinePolicies.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.FinePolicyName, Module = "Fine policies" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.FinePolicies.FindAsync(id);
        if (model is null) return NotFound();
        db.FinePolicies.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        await Task.CompletedTask;
    }
    private async Task ValidateReferences(FinePolicy model)
    {
        if (!LoanRules.HasCentsOnly(model.FinePerDay)) ModelState.AddModelError("FinePerDay", "Use at most two decimal places.");
        await Task.CompletedTask;
    }
    private static void Normalize(FinePolicy model)
    {
        model.FinePolicyName = model.FinePolicyName.Trim();
    }
}
