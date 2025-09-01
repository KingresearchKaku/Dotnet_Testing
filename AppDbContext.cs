
using Microsoft.EntityFrameworkCore;
using StockMarket2026.Models.MobileUser;



public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    //MobileUser Table
    public DbSet<MobileUser> MobileUser { get; set; } 

 
}
