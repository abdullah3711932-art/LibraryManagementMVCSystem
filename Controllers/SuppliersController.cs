using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class SuppliersController(LibraryDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<Supplier> query = db.Suppliers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Name.Contains(q));
        return View(await PageResult<Supplier>.CreateAsync(query.OrderByDescending(x => x.SupplierID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new Supplier());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("Name,ContactNo,Address,CNIC")] Supplier model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.Suppliers.Add(model);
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
        var model = await db.Suppliers.AsNoTracking().SingleOrDefaultAsync(x => x.SupplierID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("SupplierID,Name,ContactNo,Address,CNIC")] Supplier model)
    {
        if (id != model.SupplierID) return BadRequest();
        if (!await db.Suppliers.AnyAsync(x => x.SupplierID == id)) return NotFound();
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
        var model = await db.Suppliers.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.Name, Module = "Suppliers" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.Suppliers.FindAsync(id);
        if (model is null) return NotFound();
        db.Suppliers.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        await Task.CompletedTask;
    }
    private async Task ValidateReferences(Supplier model)
    {
        await Task.CompletedTask;
        
    }
    private static void Normalize(Supplier model)
    {
        model.Name = model.Name.Trim();
        model.ContactNo = string.IsNullOrWhiteSpace(model.ContactNo) ? null : model.ContactNo.Trim();
        model.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
        model.CNIC = string.IsNullOrWhiteSpace(model.CNIC) ? null : model.CNIC.Trim();
    }
}
