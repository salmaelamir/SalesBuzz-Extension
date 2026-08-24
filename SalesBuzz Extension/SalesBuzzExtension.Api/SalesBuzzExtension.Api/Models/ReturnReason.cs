using System.ComponentModel.DataAnnotations;

namespace SalesBuzzExtension.Api.Models
{
  public class ReturnReason
  {
    [Key] // <-- Add this attribute above your primary key field
    public int Id { get; set; }

    public string ReasonName { get; set; } = string.Empty;
    // ... other properties
  }
}