using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class Purchase
{
    public Guid SubmissionToken { get; set; }
    [Key] public int PurchaseID { get; set; }
    public int SupplierID { get; set; }
    public int BookID { get; set; }
    [DataType(DataType.Date)] public DateTime PurchaseDate { get; set; }
    public int Quantity { get; set; }
    public decimal TotalCost { get; set; }
    [StringLength(250)] public string? Notes { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public Book Book { get; set; } = null!;
}
