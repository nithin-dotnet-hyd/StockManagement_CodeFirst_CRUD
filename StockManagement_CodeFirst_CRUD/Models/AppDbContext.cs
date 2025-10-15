using Microsoft.EntityFrameworkCore;

namespace StockManagement_CodeFirst_CRUD.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }
        public DbSet<Peripheral> Peripherals { get; set; }
    }
}
