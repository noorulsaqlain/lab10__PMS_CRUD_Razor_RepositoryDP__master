using lab_10_PMS.Models;
using Microsoft.EntityFrameworkCore;

namespace lab_10_PMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
