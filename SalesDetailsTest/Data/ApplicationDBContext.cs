using Microsoft.EntityFrameworkCore;
using SalesDetailsTest.Models;

namespace SalesDetailsTest.Data
{
    public class SalesDbContext: DbContext
    {
         public SalesDbContext(DbContextOptions options) : base(options) { }
        public DbSet<Customer > Customer { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Category> Category { get; set; }

        public DbSet<Region> Regions {  get; set; }

        public DbSet<DataRefreshLog> DataRefreshLogs {  get; set; }


    }
}
