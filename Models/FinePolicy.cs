using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class FinePolicy
{
    [Key] public int FinePolicyID { get; set; }
    [Required, StringLength(100), Display(Name = "Policy name")] public string FinePolicyName { get; set; } = "";
    [Range(typeof(decimal), "0", "10000"), Display(Name = "Fine per day (PKR)")] public decimal FinePerDay { get; set; }
    [Display(Name = "Active")] public bool IsActive { get; set; } = true;
}
