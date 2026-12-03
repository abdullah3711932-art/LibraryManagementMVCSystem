using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class FinePayment
{
    [Key] public int PaymentID { get; set; }
    public int FineID { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    [StringLength(100)] public string? Reference { get; set; }
    public Fine Fine { get; set; } = null!;
    [NotMapped] public string PaymentStatus => "Paid";
}
