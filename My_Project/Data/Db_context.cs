using Microsoft.EntityFrameworkCore;
using My_Project.Entiti_s;

namespace My_Project.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<SupplyProduct> SupplyProducts => Set<SupplyProduct>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SupplyProduct>()
            .HasKey(sp => new { sp.SupplyId, sp.ProductId });

        modelBuilder.Entity<SupplyProduct>()
            .HasOne(sp => sp.Supply)
            .WithMany(s => s.SupplyProducts)
            .HasForeignKey(sp => sp.SupplyId);

        modelBuilder.Entity<SupplyProduct>()
            .HasOne(sp => sp.Product)
            .WithMany(p => p.SupplyProducts)
            .HasForeignKey(sp => sp.ProductId);

        base.OnModelCreating(modelBuilder);
    }
}