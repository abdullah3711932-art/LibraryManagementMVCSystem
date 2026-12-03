using LibraryManagementMvc.Data;
using LibraryManagementMvc.Models;
using LibraryManagementMvc.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Services;

// Each operation owns one database transaction. Conditional updates make stock,
// returns and payments safe when two browser requests arrive at the same time.
public class LibraryService(LibraryDbContext db, LibraryClock clock)
{
    public async Task<int> IssueAsync(IssueForm form)
    {
        var today = clock.Today;
        if (form.IssueDate.Date > today || form.IssueDate.Year < 2000)
            throw new LibraryRuleException("Issue date must be between 2000-01-01 and today.");
        if (form.DueDate.Date < form.IssueDate.Date || form.DueDate.Date > form.IssueDate.Date.AddYears(1))
            throw new LibraryRuleException("Due date must be on or after issue date and within one year.");
        await using var tx = await db.Database.BeginTransactionAsync();
        if (!await db.MemberRegistrations.AnyAsync(x => x.MemberID == form.MemberID && x.MemberStatus == MemberState.Active))
            throw new LibraryRuleException("Choose an active member.");
        var policy = await db.FinePolicies.AsNoTracking().SingleOrDefaultAsync(x => x.FinePolicyID == form.FinePolicyID && x.IsActive)
            ?? throw new LibraryRuleException("Choose an active fine policy.");
        if (await db.IssueBooks.AnyAsync(x => x.MemberID == form.MemberID && x.BookID == form.BookID && !x.IsReturned))
            throw new LibraryRuleException("This member already has an active loan for this book.");
        var changed = await db.Books.Where(x => x.BookID == form.BookID && x.IsActive && x.AvailableCopies > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.AvailableCopies, x => x.AvailableCopies - 1));
        if (changed != 1) throw new LibraryRuleException("No available copy remains. Refresh the page and choose another book.");
        var issue = new IssueBook { BookID = form.BookID, MemberID = form.MemberID, FinePolicyID = policy.FinePolicyID,
            FinePerDay = policy.FinePerDay, IssueDate = form.IssueDate.Date, DueDate = form.DueDate.Date };
        db.IssueBooks.Add(issue);
        await db.SaveChangesAsync(); // unique filtered index also prevents a duplicate issue
        await tx.CommitAsync();
        return issue.IssueID;
    }

    public async Task<int> ReturnAsync(ReturnForm form)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var issue = await db.IssueBooks.AsNoTracking().SingleOrDefaultAsync(x => x.IssueID == form.IssueID)
            ?? throw new LibraryRuleException("Loan not found.");
        if (issue.IsReturned) throw new LibraryRuleException("This loan has already been returned.");
        if (form.ReturnDate.Date < issue.IssueDate || form.ReturnDate.Date > clock.Today)
            throw new LibraryRuleException("Return date must be between the issue date and today.");
        // The version check also prevents a return from racing with a renewal.
        var changed = await db.IssueBooks.Where(x => x.IssueID == form.IssueID && !x.IsReturned && x.RowVersion == issue.RowVersion)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsReturned, true));
        if (changed != 1) throw new LibraryRuleException("This loan changed. Refresh the page and try again.");
        var amount = LoanRules.FineAmount(issue.DueDate, form.ReturnDate, issue.FinePerDay);
        var returned = new ReturnBook { IssueID = issue.IssueID, ReturnDate = form.ReturnDate.Date,
            DaysLate = LoanRules.DaysLate(issue.DueDate, form.ReturnDate), FineAmount = amount };
        if (amount > 0) returned.Fine = new Fine { FinePolicyID = issue.FinePolicyID, FineAmount = amount };
        db.ReturnBooks.Add(returned);
        var restored = await db.Books.Where(x => x.BookID == issue.BookID && x.AvailableCopies < x.TotalCopies)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.AvailableCopies, x => x.AvailableCopies + 1));
        if (restored != 1) throw new LibraryRuleException("Copy totals are inconsistent. Check this book before returning it.");
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return returned.Fine?.FineID ?? 0;
    }

    public async Task RenewAsync(RenewForm form)
    {
        var issue = await db.IssueBooks.AsNoTracking().SingleOrDefaultAsync(x => x.IssueID == form.IssueID)
            ?? throw new LibraryRuleException("Loan not found.");
        if (issue.IsReturned || issue.DueDate < clock.Today)
            throw new LibraryRuleException("Only an active loan that is not overdue can be renewed.");
        if (form.DueDate.Date <= issue.DueDate || form.DueDate.Date > clock.Today.AddYears(1))
            throw new LibraryRuleException("New due date must be later than the current due date and within one year of today.");
        byte[] version;
        try { version = Convert.FromBase64String(form.RowVersion); }
        catch (FormatException) { throw new LibraryRuleException("Invalid form. Reopen this loan."); }
        var changed = await db.IssueBooks.Where(x => x.IssueID == form.IssueID && !x.IsReturned && x.RowVersion == version)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.DueDate, form.DueDate.Date));
        if (changed != 1) throw new LibraryRuleException("This loan changed. Reopen it before renewing.");
    }

    public async Task<int> PayAsync(PaymentForm form)
    {
        if (form.Amount <= 0 || !LoanRules.HasCentsOnly(form.Amount) || !Enum.IsDefined(form.PaymentMethod))
            throw new LibraryRuleException("Enter a positive amount with at most two decimal places and a valid payment method.");
        byte[] version;
        try { version = Convert.FromBase64String(form.RowVersion); }
        catch (FormatException) { throw new LibraryRuleException("Invalid form. Reopen the fine."); }
        await using var tx = await db.Database.BeginTransactionAsync();
        // Version prevents a double click from recording the same partial payment twice.
        var changed = await db.Fines.Where(x => x.FineID == form.FineID && x.RowVersion == version && x.FineAmount - x.PaidAmount >= form.Amount)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.PaidAmount, x => x.PaidAmount + form.Amount));
        if (changed != 1) throw new LibraryRuleException("Payment exceeds the balance or this fine changed. Reopen the payment page.");
        var payment = new FinePayment { FineID = form.FineID, Amount = form.Amount, PaymentDate = clock.Today,
            PaymentMethod = form.PaymentMethod, Reference = form.Reference?.Trim() };
        db.FinePayments.Add(payment);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return payment.PaymentID;
    }

    public async Task PurchaseAsync(PurchaseForm form)
    {
        if (form.SubmissionToken == Guid.Empty) throw new LibraryRuleException("Reopen the purchase form and try again.");
        if (form.PurchaseDate.Date > clock.Today || form.PurchaseDate.Year < 2000)
            throw new LibraryRuleException("Purchase date must be between 2000-01-01 and today.");
        if (form.Quantity < 1 || form.Quantity > 100000 || form.TotalCost < 0 || !LoanRules.HasCentsOnly(form.TotalCost))
            throw new LibraryRuleException("Enter a valid quantity and cost with at most two decimal places.");
        await using var tx = await db.Database.BeginTransactionAsync();
        if (!await db.Suppliers.AnyAsync(x => x.SupplierID == form.SupplierID))
            throw new LibraryRuleException("Choose an existing supplier.");
        var changed = await db.Books.Where(x => x.BookID == form.BookID && x.IsActive && x.TotalCopies <= 1000000 - form.Quantity)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.TotalCopies, x => x.TotalCopies + form.Quantity)
                                     .SetProperty(x => x.AvailableCopies, x => x.AvailableCopies + form.Quantity));
        if (changed != 1) throw new LibraryRuleException("Choose an active book. Total copies cannot exceed 1,000,000.");
        db.Purchases.Add(new Purchase { SubmissionToken = form.SubmissionToken, SupplierID = form.SupplierID, BookID = form.BookID, Quantity = form.Quantity,
            PurchaseDate = form.PurchaseDate.Date, TotalCost = form.TotalCost, Notes = form.Notes?.Trim() });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
