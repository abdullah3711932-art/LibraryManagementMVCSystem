using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class Supplier
{
    [Key] public int SupplierID { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [RegularExpression(@"[0-9+() -]{7,20}", ErrorMessage = "Enter a valid contact number."), StringLength(20), Display(Name = "Contact number")] public string? ContactNo { get; set; }
    [StringLength(255)] public string? Address { get; set; }
    [RegularExpression(@"\d{13}", ErrorMessage = "CNIC must contain 13 digits without dashes."), StringLength(13)] public string? CNIC { get; set; }
}
