using Lab7_EFNew.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab7_EFNew
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
