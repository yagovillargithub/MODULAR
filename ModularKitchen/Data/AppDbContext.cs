using Microsoft.EntityFrameworkCore;

namespace ModularKitchen.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(10,2)");
        b.Entity<Category>().HasIndex(c => c.Slug).IsUnique();
        b.Entity<Tag>().HasIndex(t => t.Label).IsUnique();
    }
}
