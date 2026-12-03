using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class BookCategory
{
    [Key] public int CategoryID { get; set; }
    [Required, StringLength(100), Display(Name = "Category name")] public string CategoryName { get; set; } = "";
    [Display(Name = "Active")] public bool IsActive { get; set; } = true;
}
