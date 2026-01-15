using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using DvDashboard.Database.Entities;
using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Database;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Dioezesanverband> Dioezesanverbands { get; set; }
    public DbSet<CookingGroup> CookingGroups { get; set; }
    public DbSet<PrismaOrder> Orders { get; set; }
    public DbSet<MerchOrder> MerchOrders { get; set; }
    public DbSet<WaitinglistEntry> WaitinglistEntries { get; set; }
    public DbSet<Workshop> Workshops { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CookingGroup>()
            .HasMany(cg => cg.Dioezesanverbands)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "CookingGroupDioezesanverband",
                j => j.HasOne<Dioezesanverband>().WithMany().HasForeignKey("DioezesanverbandId"),
                j => j.HasOne<CookingGroup>().WithMany().HasForeignKey("CookingGroupId")
            );

        modelBuilder.Entity<MerchOrder>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Code).IsRequired();
            entity.Property(m => m.Status).IsRequired();
            entity.Property(m => m.OrderDate).IsRequired();
            entity.Property(m => m.Item).IsRequired();
            entity.Property(m => m.Email).IsRequired();
            entity.Property(m => m.ArticleName).IsRequired();

            entity
                .HasMany(m => m.PackageArticles)
                .WithOne()
                .HasForeignKey("ParentId")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex("ParentId");
        });
    }
}
