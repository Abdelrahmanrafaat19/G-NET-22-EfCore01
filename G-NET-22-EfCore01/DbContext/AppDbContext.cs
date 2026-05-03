

using G_NET_22_EfCore01.Model;
using Microsoft.EntityFrameworkCore;

namespace G_NET_22_EfCore01
{
    public class AppDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=TRONICA-DEV-05\MSSQLSERVERN;Database=EfCoreDbAss01;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Author> Authors { get; set; } 
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
    }
}
