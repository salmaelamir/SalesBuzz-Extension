using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesBuzzExtension.Api.Models;

[Table("HH_Item")]
public class Item
{
    [Key, Column("ItemNo"), StringLength(40)] public string ItemNo { get; set; } = string.Empty;
    [Column("ItemNameE"), StringLength(200)] public string? ItemNameE { get; set; }
    [Column("ItemNameA"), StringLength(200)] public string? ItemNameA { get; set; }
    [Required, Column("DefaultUOM"), StringLength(15)] public string DefaultUOM { get; set; } = string.Empty;
    [Column("BrandNo"), StringLength(15)] public string? BrandNo { get; set; }
    [Column("GroupID"), StringLength(15)] public string? GroupID { get; set; }
    [Column("CategoryID"), StringLength(15)] public string? CategoryID { get; set; }
    [Column("buid"), StringLength(15)] public string Buid { get; set; } = "C100";
    [Column("barcode1"), StringLength(50)] public string? Barcode1 { get; set; }
    [Column("barcode2"), StringLength(50)] public string Barcode2 { get; set; } = "1";
    [Column("EnableReturn")] public byte EnableReturn { get; set; } = 1;
    [Column("CreatedOn")] public DateTime? CreatedOn { get; set; }
    [Column("Createdby"), StringLength(15)] public string? CreatedBy { get; set; }
}
