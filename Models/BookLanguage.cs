using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class BookLanguage
{
    [Key] public int LanguageID { get; set; }
    [Required, StringLength(100), Display(Name = "Language name")] public string LanguageName { get; set; } = "";
}
