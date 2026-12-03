using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class Branch
{
    [Key] public int BranchID { get; set; }
    [Required, StringLength(20), Display(Name = "Branch code")] public string BranchCode { get; set; } = "";
    [Required, StringLength(100), Display(Name = "Branch name")] public string BranchName { get; set; } = "";
    [StringLength(255), Display(Name = "Location")] public string? BranchLocation { get; set; }
}
