using Microsoft.EntityFrameworkCore;
using ViewActionWays.Models;

namespace ViewActionWays.Data
{
    public class ViewActionWaysDbContext:DbContext
    {
        public DbSet<Product> Products { get; set; }
        public ViewActionWaysDbContext(DbContextOptions<ViewActionWaysDbContext> options):base(options)
        {
        }
    }
}
