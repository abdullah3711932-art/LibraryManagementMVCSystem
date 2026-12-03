using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.Services;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;
public class HomeController(LibraryDbContext db, LibraryClock clock) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = clock.Today;
        return View(new DashboardViewModel
        {
            Titles = await db.Books.CountAsync(),
            TotalCopies = await db.Books.SumAsync(x => (int?)x.TotalCopies) ?? 0,
            AvailableCopies = await db.Books.Where(x => x.IsActive).SumAsync(x => (int?)x.AvailableCopies) ?? 0,
            ActiveMembers = await db.MemberRegistrations.CountAsync(x => x.MemberStatus == MemberState.Active),
            ActiveLoans = await db.IssueBooks.CountAsync(x => !x.IsReturned),
            OverdueLoans = await db.IssueBooks.CountAsync(x => !x.IsReturned && x.DueDate < today),
            OutstandingFines = await db.Fines.SumAsync(x => (decimal?)(x.FineAmount - x.PaidAmount)) ?? 0,
            CollectedFines = await db.FinePayments.SumAsync(x => (decimal?)x.Amount) ?? 0,
            PurchaseCost = await db.Purchases.SumAsync(x => (decimal?)x.TotalCost) ?? 0,
            RecentLoans = await db.IssueBooks.AsNoTracking().Include(x => x.Book).Include(x => x.Member).OrderByDescending(x => x.IssueID).Take(8).ToListAsync()
        });
    }
    [AllowAnonymous, ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
