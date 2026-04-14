using LearnBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnBlazor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
       
        public DbSet<Users> Users { get; set; } = null!;
        public DbSet<Contacts> Contacts { get; set; }
    }
}
