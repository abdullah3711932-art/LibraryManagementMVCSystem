using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class FinesController(LibraryDbContext db, LibraryService service) : Controller
{
    public async Task<IActionResult> Index(string? q, string? filter = "unpaid", int page = 1)
    {
        IQueryable<Fine> query = db.Fines.AsNoTracking().Include(x => x.Return).ThenInclude(x => x.Issue).ThenInclude(x => x.Member)
            .Include(x => x.Return).ThenInclude(x => x.Issue).ThenInclude(x => x.Book);
        if (filter == "unpaid") query = query.Where(x => x.PaidAmount < x.FineAmount);
        if (filter == "paid") query = query.Where(x => x.PaidAmount == x.FineAmount);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Return.Issue.Member.FullName.Contains(q) || x.Return.Issue.Member.RegistrationID.Contains(q) || x.Return.Issue.Book.BookTitle.Contains(q));
        return View(await PageResult<Fine>.CreateAsync(query.OrderByDescending(x => x.FineID), page, q, filter));
    }
    [HttpGet]
    public async Task<IActionResult> Pay(int id)
    {
        var fine = await GetFine(id);
        if (fine is null) return NotFound();
        ViewBag.Fine = fine;
        return View(new PaymentForm { FineID = id, Amount = fine.Balance, RowVersion = Convert.ToBase64String(fine.RowVersion) });
    }
    [HttpPost]
    public async Task<IActionResult> Pay(int id, PaymentForm form)
    {
        if (id != form.FineID) return BadRequest();
        if (ModelState.IsValid)
        {
            try { var receipt = await service.PayAsync(form); TempData["Success"] = "Payment recorded."; return RedirectToAction(nameof(Receipt), new { id = receipt }); }
            catch (LibraryRuleException e) { ModelState.AddModelError("", e.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "Payment could not be saved. Reopen the fine and check its balance."); }
        }
        var fine = await GetFine(id);
        if (fine is null) return NotFound();
        ViewBag.Fine = fine;
        return View(form);
    }
    public async Task<IActionResult> Receipt(int id)
    {
        var payment = await db.FinePayments.AsNoTracking().Include(x => x.Fine).ThenInclude(x => x.Return).ThenInclude(x => x.Issue).ThenInclude(x => x.Member)
            .Include(x => x.Fine).ThenInclude(x => x.Return).ThenInclude(x => x.Issue).ThenInclude(x => x.Book).SingleOrDefaultAsync(x => x.PaymentID == id);
        return payment is null ? NotFound() : View(payment);
    }
    private Task<Fine?> GetFine(int id) => db.Fines.AsNoTracking().Include(x => x.Return).ThenInclude(x => x.Issue).ThenInclude(x => x.Member)
        .Include(x => x.Return).ThenInclude(x => x.Issue).ThenInclude(x => x.Book).Include(x => x.Payments).SingleOrDefaultAsync(x => x.FineID == id);
}
