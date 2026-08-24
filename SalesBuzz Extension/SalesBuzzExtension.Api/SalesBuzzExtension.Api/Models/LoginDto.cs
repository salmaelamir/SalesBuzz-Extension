using System.ComponentModel.DataAnnotations;
namespace SalesBuzzExtension.Api.Models;
public class LoginDto
{
    [Required, StringLength(15)] public string UserName { get; set; } = string.Empty;
    [Required, StringLength(15)] public string Password { get; set; } = string.Empty;
}
