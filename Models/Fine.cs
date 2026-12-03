using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class Fine
{
    [Key] public int FineID { get; set; }
    public int ReturnID { get; set; }
    public int FinePolicyID { get; set; }
    public decimal FineAmount { get; set; }
    public decimal PaidAmount { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
    public ReturnBook Return { get; set; } = null!;
    public FinePolicy FinePolicy { get; set; } = null!;
    public List<FinePayment> Payments { get; set; } = [];
    [NotMapped] public decimal Balance => FineAmount - PaidAmount;
    [NotMapped] public string FineStatus => Balance == 0 ? "Paid" : PaidAmount == 0 ? "Unpaid" : "Part paid";
}
