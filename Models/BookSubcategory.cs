using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class BookSubcategory
{
    [Key] public int SubcategoryID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Category")] public int CategoryID { get; set; }
    [Required, StringLength(100), Display(Name = "Subcategory name")] public string SubcategoryName { get; set; } = "";
    [ValidateNever] public BookCategory Category { get; set; } = null!;
}
