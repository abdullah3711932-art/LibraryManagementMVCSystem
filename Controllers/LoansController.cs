using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;

public class LoansController(LibraryDbContext db, LibraryService service, LookupService lookups, LibraryClock clock) : Controller
{
    public async Task<IActionResult> Index(string? q, string? filter = "active", int page = 1)
    {
        IQueryable<IssueBook> query = db.IssueBooks.AsNoTracking().Include(x => x.Book).Include(x => x.Member).Include(x => x.Return);
        if (filter == "active") query = query.Where(x => !x.IsReturned);
        if (filter == "overdue") query = query.Where(x => !x.IsReturned && x.DueDate < clock.Today);
        if (filter == "returned") query = query.Where(x => x.IsReturned);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Book.BookTitle.Contains(q) || x.Member.FullName.Contains(q) || x.Member.RegistrationID.Contains(q));
        return View(await PageResult<IssueBook>.CreateAsync(query.OrderByDescending(x => x.IssueID), page, q, filter));
    }
    [HttpGet]
    public async Task<IActionResult> Issue()
    {
        await LoadChoices();
        return View(new IssueForm { IssueDate = clock.Today, DueDate = clock.Today.AddDays(14) });
    }
    [HttpPost]
    public async Task<IActionResult> Issue(IssueForm form)
    {
        if (ModelState.IsValid)
        {
            try { var id = await service.IssueAsync(form); TempData["Success"] = $"Book issued. Loan #{id}."; return RedirectToAction(nameof(Index)); }
            catch (LibraryRuleException e) { ModelState.AddModelError("", e.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "This loan already exists or a related record changed. Refresh and check active loans."); }
        }
        await LoadChoices();
        return View(form);
    }
    [HttpGet]
    public async Task<IActionResult> Return(int id)
    {
        var issue = await GetIssue(id);
        if (issue is null) return NotFound();
        if (issue.IsReturned) { TempData["Error"] = "This loan has already been returned."; return RedirectToAction(nameof(Index)); }
        ViewBag.Issue = issue;
        return View(new ReturnForm { IssueID = id, ReturnDate = clock.Today });
    }
    [HttpPost]
    public async Task<IActionResult> Return(int id, ReturnForm form)
    {
        if (id != form.IssueID) return BadRequest();
        if (ModelState.IsValid)
        {
            try
            {
                var fineID = await service.ReturnAsync(form);
                TempData["Success"] = "Book returned and available copies updated.";
                return fineID > 0 ? RedirectToAction("Pay", "Fines", new { id = fineID }) : RedirectToAction(nameof(Index));
            }
            catch (LibraryRuleException e) { ModelState.AddModelError("", e.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "This return could not be saved. Check whether it was already processed."); }
        }
        var issue = await GetIssue(id);
        if (issue is null) return NotFound();
        ViewBag.Issue = issue;
        return View(form);
    }
    [HttpGet]
    public async Task<IActionResult> Renew(int id)
    {
        var issue = await GetIssue(id);
        if (issue is null) return NotFound();
        ViewBag.Issue = issue;
        return View(new RenewForm { IssueID = id, DueDate = issue.DueDate.AddDays(14), RowVersion = Convert.ToBase64String(issue.RowVersion) });
    }
    [HttpPost]
    public async Task<IActionResult> Renew(int id, RenewForm form)
    {
        if (id != form.IssueID) return BadRequest();
        if (ModelState.IsValid)
        {
            try { await service.RenewAsync(form); TempData["Success"] = "Due date extended."; return RedirectToAction(nameof(Index)); }
            catch (LibraryRuleException e) { ModelState.AddModelError("", e.Message); }
        }
        var issue = await GetIssue(id);
        if (issue is null) return NotFound();
        ViewBag.Issue = issue;
        return View(form);
    }
    private Task<IssueBook?> GetIssue(int id) => db.IssueBooks.AsNoTracking().Include(x => x.Book).Include(x => x.Member).SingleOrDefaultAsync(x => x.IssueID == id);
    private async Task LoadChoices()
    {
        ViewBag.Members = await lookups.MembersAsync();
        ViewBag.Books = await lookups.BooksAsync(availableOnly: true);
        ViewBag.Policies = await lookups.PoliciesAsync();
    }
}
