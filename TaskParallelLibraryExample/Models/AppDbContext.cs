using Microsoft.EntityFrameworkCore;

namespace TaskParallelLibraryExample.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
{
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        for (var i = 1; i <= 10; i++)
            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = i, Name = $"Product {i}", Price = i * 10
            });

        base.OnModelCreating(modelBuilder);
    }
}
