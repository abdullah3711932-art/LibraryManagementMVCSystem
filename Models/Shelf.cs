using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class Shelf
{
    [Key] public int ShelfID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Branch")] public int BranchID { get; set; }
    [Required, StringLength(50), Display(Name = "Shelf number")] public string ShelfNumber { get; set; } = "";
    [StringLength(100), Display(Name = "Section")] public string? SectionName { get; set; }
    [ValidateNever] public Branch Branch { get; set; } = null!;
}
