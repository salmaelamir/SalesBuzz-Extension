using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesBuzzExtension.Api.Models;

[Table("HH_SA_UserBUPermissions")]
public class UserBUPermission
{
    [Column("UserID"), StringLength(15)] public string UserID { get; set; } = string.Empty;
    [Column("BUID"), StringLength(15)] public string BUID { get; set; } = string.Empty;
    [Column("CreatedOn")] public DateTime? CreatedOn { get; set; }
    [Column("Createdby"), StringLength(15)] public string? CreatedBy { get; set; }
}
