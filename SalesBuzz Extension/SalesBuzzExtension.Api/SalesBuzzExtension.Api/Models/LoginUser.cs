using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesBuzzExtension.Api.Models;

[Table("loginusers")]
public class LoginUser
{
    [Key, Column("userName"), StringLength(15)] public string UserName { get; set; } = string.Empty;
    [Column("role")] public int? Role { get; set; }
    [Column("password"), StringLength(15)] public string? Password { get; set; }
    [Column("userCode"), StringLength(50)] public string? UserCode { get; set; }
    [Column("BUID"), StringLength(15)] public string? BUID { get; set; }
    [Column("branchNo"), StringLength(15)] public string? BranchNo { get; set; }
    [Required, Column("RoleID"), StringLength(15)] public string RoleID { get; set; } = string.Empty;
    [Column("EncPassword"), StringLength(15)] public string? EncPassword { get; set; }
    [Column("FullName"), StringLength(200)] public string? FullName { get; set; }
    [Column("JobTitle"), StringLength(200)] public string? JobTitle { get; set; }
    [Column("InActive")] public byte InActive { get; set; }
    [Column("ADAuthentication")] public byte ADAuthentication { get; set; }
    [Column("WindowsLogin"), StringLength(200)] public string? WindowsLogin { get; set; }
    [Column("Domain"), StringLength(200)] public string? Domain { get; set; }
    [Column("ADUserName"), StringLength(200)] public string? ADUserName { get; set; }
    [Column("ForceLogin")] public byte? ForceLogin { get; set; }
    [Column("AdvancedWFUser")] public byte? AdvancedWFUser { get; set; }
    [Column("Email"), StringLength(200)] public string? Email { get; set; }
    [Column("SupervisorModuleUser")] public byte? SupervisorModuleUser { get; set; }
    [Column("WillNotExpired")] public bool WillNotExpired { get; set; }
    [Column("EnableMFA")] public byte? EnableMFA { get; set; }
    [Column("StartDate")] public DateTime? StartDate { get; set; }
    [Column("EndDate")] public DateTime? EndDate { get; set; }
    [Column("LastPasswordRenew")] public DateTime? LastPasswordRenew { get; set; }
    [Column("CreatedOn")] public DateTime? CreatedOn { get; set; }
    [Column("Createdby"), StringLength(15)] public string? CreatedBy { get; set; }
    [Column("ModifiedOn")] public DateTime? ModifiedOn { get; set; }
    [Column("ModifiedBy"), StringLength(15)] public string? ModifiedBy { get; set; }
}
