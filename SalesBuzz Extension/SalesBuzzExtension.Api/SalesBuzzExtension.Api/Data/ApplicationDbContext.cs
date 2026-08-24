using Microsoft.EntityFrameworkCore;
using SalesBuzzExtension.Api.Models;

namespace SalesBuzzExtension.Api.Data;

// Extension-specific context. Shared SalesBuzz security is handled by AppDbContext/SDK.
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<LoginUser> LoginUsers => Set<LoginUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserBUPermission> UserBUPermissions => Set<UserBUPermission>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LoginUser>().ToTable("loginusers").HasKey(x => x.UserName);
        modelBuilder.Entity<Role>().ToTable("HH_SA_Roles").HasKey(x => x.RoleID);
        modelBuilder.Entity<RolePermission>().ToTable("HH_SA_RolePermissions")
            .HasKey(x => new { x.RoleID, x.KeyID });
        modelBuilder.Entity<UserBUPermission>().ToTable("HH_SA_UserBUPermissions")
            .HasKey(x => new { x.UserID, x.BUID });
        modelBuilder.Entity<Item>().ToTable("HH_Item").HasKey(x => x.ItemNo);
    }
}
