using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class MembersController(LibraryDbContext db, LibraryClock clock) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        IQueryable<MemberRegistration> query = db.MemberRegistrations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.FullName.Contains(q) || x.RegistrationID.Contains(q));
        return View(await PageResult<MemberRegistration>.CreateAsync(query.OrderByDescending(x => x.MemberID), page, q));
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadChoices();
        return View("Form", new MemberRegistration());
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("FullName,RegistrationID,CNIC,DOB,Email,Phone,Address,MembershipType,MemberStatus")] MemberRegistration model)
    {
        await ValidateReferences(model);
        if (ModelState.IsValid)
        {
            Normalize(model);
            db.MemberRegistrations.Add(model);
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
    public async Task<IActionResult> Details(int id)
    {
        var member = await db.MemberRegistrations
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.MemberID == id);

        return member is null ? NotFound() : View(member);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await db.MemberRegistrations.AsNoTracking().SingleOrDefaultAsync(x => x.MemberID == id);
        if (model is null) return NotFound();
        await LoadChoices();
        return View("Form", model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("MemberID,FullName,RegistrationID,CNIC,DOB,Email,Phone,Address,MembershipType,MemberStatus")] MemberRegistration model)
    {
        if (id != model.MemberID) return BadRequest();
        if (!await db.MemberRegistrations.AnyAsync(x => x.MemberID == id)) return NotFound();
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
        var model = await db.MemberRegistrations.FindAsync(id);
        if (model is null) return NotFound();
        return View("~/Views/Shared/Delete.cshtml", new DeleteViewModel { ID = id, Name = model.FullName, Module = "Members" });
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await db.MemberRegistrations.FindAsync(id);
        if (model is null) return NotFound();
        db.MemberRegistrations.Remove(model);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Record deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "This record is used elsewhere and cannot be deleted. Keep it for the transaction history."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadChoices()
    {
        await Task.CompletedTask;
    }
    private async Task ValidateReferences(MemberRegistration model)
    {
        if (model.DOB.HasValue && (model.DOB.Value.Date > clock.Today || model.DOB.Value.Year < 1900)) ModelState.AddModelError("DOB", "Enter a birth date from 1900 through today.");
        await Task.CompletedTask;
    }
    private static void Normalize(MemberRegistration model)
    {
        model.FullName = model.FullName.Trim();
        model.RegistrationID = model.RegistrationID.Trim();
        model.CNIC = string.IsNullOrWhiteSpace(model.CNIC) ? null : model.CNIC.Trim();
        model.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        model.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        model.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
    }
}
