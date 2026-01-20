using Microsoft.EntityFrameworkCore;
namespace AssetTrackingEFC
{
    internal class MyDbContext : DbContext
    {
        string connectionString = "Server=(localdb)\\mssqllocaldb; Database=assets; Integrated Security=True; TrustServerCertificate=True";

        public DbSet<CompanyAsset> CompanyAssets { get; set; }
        public DbSet<CompanyOffice> CompanyOffices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            // We tell the app to use the connectionstring.
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
    }
}