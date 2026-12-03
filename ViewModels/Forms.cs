using System.ComponentModel.DataAnnotations;
using LibraryManagementMvc.Models;
namespace LibraryManagementMvc.ViewModels;

public class LoginForm
{
    [Required, Display(Name = "Username")] public string UserName { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Display(Name = "Remember me")] public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}
public class SetupForm
{
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(@"[A-Za-z0-9._-]+"), Display(Name = "Username")] public string UserName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 10), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = "";
}
public class ChangePasswordForm
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")] public string CurrentPassword { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 10), DataType(DataType.Password), Display(Name = "New password")] public string NewPassword { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(NewPassword)), Display(Name = "Confirm new password")] public string ConfirmPassword { get; set; } = "";
}
public class IssueForm
{
    [Range(1, int.MaxValue), Display(Name = "Member")] public int MemberID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Book")] public int BookID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Fine policy")] public int FinePolicyID { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "Issue date")] public DateTime IssueDate { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "Due date")] public DateTime DueDate { get; set; }
}
public class ReturnForm
{
    public int IssueID { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "Return date")] public DateTime ReturnDate { get; set; }
}
public class RenewForm
{
    public int IssueID { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "New due date")] public DateTime DueDate { get; set; }
    [Required] public string RowVersion { get; set; } = "";
}
public class PaymentForm
{
    public int FineID { get; set; }
    [Range(typeof(decimal), "0.01", "999999999999.99"), Display(Name = "Amount (PKR)")] public decimal Amount { get; set; }
    [EnumDataType(typeof(PaymentMethod)), Display(Name = "Payment method")] public PaymentMethod PaymentMethod { get; set; }
    [StringLength(100), Display(Name = "Receipt / reference (optional)")] public string? Reference { get; set; }
    [Required] public string RowVersion { get; set; } = "";
}
public class PurchaseForm
{
    public Guid SubmissionToken { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Supplier")] public int SupplierID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Book")] public int BookID { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "Purchase date")] public DateTime PurchaseDate { get; set; }
    [Range(1, 100000), Display(Name = "Copies added")] public int Quantity { get; set; } = 1;
    [Range(typeof(decimal), "0", "999999999999.99"), Display(Name = "Total cost (PKR)")] public decimal TotalCost { get; set; }
    [StringLength(250)] public string? Notes { get; set; }
}
public class DashboardViewModel
{
    public int Titles { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int ActiveMembers { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
    public decimal OutstandingFines { get; set; }
    public decimal CollectedFines { get; set; }
    public decimal PurchaseCost { get; set; }
    public List<IssueBook> RecentLoans { get; set; } = [];
}
public class PageResult<T>
{
    public List<T> Items { get; set; } = [];
    public int Page { get; set; }
    public int Total { get; set; }
    public int PageSize { get; set; } = 20;
    public int Pages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public string? Search { get; set; }
    public string? Filter { get; set; }
    public static async Task<PageResult<T>> CreateAsync(IQueryable<T> query, int page, string? search, string? filter = null)
    {
        var count = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.CountAsync(query);
        page = Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(count / 20d)));
        return new PageResult<T> { Items = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(query.Skip((page - 1) * 20).Take(20)), Page = page, Total = count, Search = search, Filter = filter };
    }
}
