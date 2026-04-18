using Microsoft.EntityFrameworkCore;

namespace firstcode.Models
{
    public class SirketContext : DbContext
    {
        public DbSet<personel> personeller { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Bağlantı dizesini kendi SQL Server'ınıza (örn: localhost\SQLEXPRESS) göre güncelleyin.
            optionsBuilder.UseSqlServer(@"Server=localhost;Database=SirketDB_CodeFirst;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
