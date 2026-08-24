using Microsoft.EntityFrameworkCore;
using SalesBuzz.Shared.Data;

namespace SalesBuzzExtension.Api.Data;

// This context must inherit from the SalesBuzz SDK base so the SDK can
// provide current-BU, permissions and audit functionality.
public class AppDbContext : SalesBuzzDbContextBase
{
    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentBUContext currentBU)
        : base(options, currentBU)
    {
    }
}
