using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesBuzzExtension.Api.Models;

[Table("HH_SA_Roles")]
public class Role
{
    [Key, Column("RoleID"), StringLength(15)] public string RoleID { get; set; } = string.Empty;
    [Column("Description"), StringLength(200)] public string? Description { get; set; }
    [Column("DescriptionA"), StringLength(200)] public string? DescriptionA { get; set; }
}
