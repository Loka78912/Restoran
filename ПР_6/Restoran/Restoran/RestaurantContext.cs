using Microsoft.EntityFrameworkCore;
using Restoran.Models;

namespace Restoran
{
    public class RestaurantContext : DbContext
    {
        public DbSet<Category> Visitors { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<OrderItem> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=restaurant.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().ToTable("Visitor");
            modelBuilder.Entity<Dish>().ToTable("Dish");
            modelBuilder.Entity<Employee>().ToTable("Employee");
            modelBuilder.Entity<OrderItem>().HasKey(o => new { o.CategoryId, o.DishId });
        }
    }
}
