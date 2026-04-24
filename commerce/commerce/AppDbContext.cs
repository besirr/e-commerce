using commerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace commerce
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :
            base(options)
        { 
        }
            public DbSet<Users> Users { get; set; }
            public DbSet<Product> Product { get; set; }
            public DbSet<Category> Category { get; set; }
            public DbSet<CartItem> CartItem { get; set; }
    }

}

