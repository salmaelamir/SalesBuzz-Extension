using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesBuzzExtension.Api.Models;

[Table("HH_SA_RolePermissions")]
public class RolePermission
{
    [Column("RoleID"), StringLength(15)] public string RoleID { get; set; } = string.Empty;
    [Column("KeyID"), StringLength(50)] public string KeyID { get; set; } = string.Empty;
    [Column("CanRead")] public byte CanRead { get; set; }
    [Column("CanInsert")] public byte CanInsert { get; set; }
    [Column("CanUpdate")] public byte CanUpdate { get; set; }
    [Column("CanDelete")] public byte CanDelete { get; set; }
    [Column("CanExecute")] public byte CanExecute { get; set; }
}
