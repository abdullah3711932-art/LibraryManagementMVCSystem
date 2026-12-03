using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class ReturnBook
{
    [Key] public int ReturnID { get; set; }
    public int IssueID { get; set; }
    [DataType(DataType.Date)] public DateTime ReturnDate { get; set; }
    public int DaysLate { get; set; }
    public decimal FineAmount { get; set; }
    public IssueBook Issue { get; set; } = null!;
    public Fine? Fine { get; set; }
}
