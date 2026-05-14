using Microsoft.EntityFrameworkCore;

namespace Lab04.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Điện thoại" },
                new Category { Id = 2, Name = "Laptop" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "iPhone", Price = 25000000, CategoryId = 1 },
                new Product { Id = 2, Name = "Dell", Price = 20000000, CategoryId = 2 },
                new Product { Id = 3, Name = "Lenovo", Price = 18000000, CategoryId = 2 },
                new Product { Id = 4, Name = "Mac Book", Price = 35000000, CategoryId = 2 }
            );
        }
    }
}
