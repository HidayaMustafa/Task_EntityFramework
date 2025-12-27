using Microsoft.EntityFrameworkCore;

namespace EF
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer(
             "Server=MSI;Database=TaslEF;Trusted_Connection=True;TrustServerCertificate=True"

                );
        }

    }
}
