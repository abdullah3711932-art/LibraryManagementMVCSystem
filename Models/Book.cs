using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class Book
{
    [Key] public int BookID { get; set; }
    [Required, StringLength(200), Display(Name = "Book title")] public string BookTitle { get; set; } = "";
    [StringLength(150), Display(Name = "Author")] public string? AuthorName { get; set; }
    [StringLength(30)] public string? ISBN { get; set; }
    [Display(Name = "Language"), Range(1, int.MaxValue)] public int LanguageID { get; set; }
    [Display(Name = "Subcategory"), Range(1, int.MaxValue)] public int SubcategoryID { get; set; }
    [Display(Name = "Branch"), Range(1, int.MaxValue)] public int BranchID { get; set; }
    [Display(Name = "Shelf")] public int? ShelfID { get; set; }
    [Display(Name = "Publication year"), Range(1000, 2100)] public int? PublicationYear { get; set; }
    [Display(Name = "Total copies"), Range(0, 1000000)] public int TotalCopies { get; set; } = 1;
    public int AvailableCopies { get; set; } = 1;
    [Display(Name = "Active")] public bool IsActive { get; set; } = true;
    [Timestamp, ValidateNever] public byte[] RowVersion { get; set; } = [];
    [ValidateNever] public BookLanguage Language { get; set; } = null!;
    [ValidateNever] public BookSubcategory Subcategory { get; set; } = null!;
    [ValidateNever] public Branch Branch { get; set; } = null!;
    [ValidateNever] public Shelf? Shelf { get; set; }
    [NotMapped] public string BookStatus => !IsActive ? "Inactive" : AvailableCopies > 0 ? "Available" : TotalCopies == 0 ? "Out of stock" : "Issued";
}
