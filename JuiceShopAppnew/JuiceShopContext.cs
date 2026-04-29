using Microsoft.EntityFrameworkCore;
using System.Configuration;
using JuiceShopAppnew.Models;

public class JuiceShopContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetails> OrderDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = ConfigurationManager
            .ConnectionStrings["JuiceShopDB"]
            .ConnectionString;

        optionsBuilder.UseSqlServer(connectionString);
    }
}