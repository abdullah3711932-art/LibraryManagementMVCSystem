using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;


public class IssueBook
{
    [Key] public int IssueID { get; set; }
    public int MemberID { get; set; }
    public int BookID { get; set; }
    public int FinePolicyID { get; set; }
    [Required(ErrorMessage = "Issue Date is required")]
    [DataType(DataType.Date)]
    public DateTime IssueDate { get; set; }
    [DataType(DataType.Date)] public DateTime DueDate { get; set; }
    public decimal FinePerDay { get; set; }
    public bool IsReturned { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
    public MemberRegistration Member { get; set; } = null!;
    public Book Book { get; set; } = null!;
    public FinePolicy FinePolicy { get; set; } = null!;
    public ReturnBook? Return { get; set; }
}
