using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementMvc.Models;
public class MemberRegistration
{
    [Key] public int MemberID { get; set; }
    [Required, StringLength(150), Display(Name = "Full name")] public string FullName { get; set; } = "";
    [Required, StringLength(30), Display(Name = "Registration number")] public string RegistrationID { get; set; } = "";
    [RegularExpression(@"\d{13}", ErrorMessage = "CNIC must contain 13 digits without dashes."), StringLength(13)] public string? CNIC { get; set; }
    [DataType(DataType.Date), Display(Name = "Date of birth")] public DateTime? DOB { get; set; }
    [EmailAddress, StringLength(150)] public string? Email { get; set; }
    [RegularExpression(@"\d{11}", ErrorMessage = "Phone must contain 11 digits."), StringLength(11)] public string? Phone { get; set; }
    [StringLength(255)] public string? Address { get; set; }
    [EnumDataType(typeof(MembershipKind)), Display(Name = "Membership type")] public MembershipKind MembershipType { get; set; }
    [EnumDataType(typeof(MemberState)), Display(Name = "Member status")] public MemberState MemberStatus { get; set; } = MemberState.Active;
}
