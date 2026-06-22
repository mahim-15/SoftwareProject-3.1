using Microsoft.EntityFrameworkCore;
using MamaUthen.Models;

namespace MamaUthen.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<BusRoute> BusRoutes { get; set; }
    }
}