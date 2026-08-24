using System.ComponentModel.DataAnnotations;

namespace SalesBuzzExtension.Api.Models;

public class SignUpDto
{
    [Required, StringLength(15)] public string UserName { get; set; } = string.Empty;
    [Required, StringLength(15, MinimumLength = 1)] public string Password { get; set; } = string.Empty;
    [Required, StringLength(15)] public string RoleID { get; set; } = "user";
    [StringLength(200)] public string? FullName { get; set; }
    [EmailAddress, StringLength(200)] public string? Email { get; set; }
    [StringLength(15)] public string BUID { get; set; } = "C100";
    [StringLength(200)] public string? JobTitle { get; set; }
}
