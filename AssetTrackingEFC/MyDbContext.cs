using Microsoft.EntityFrameworkCore;
namespace AssetTrackingEFC
{
    public class MyDbContext : DbContext
    {
        // Connection string to connect to the local database, change the database name if needed.
        static string databaseName = "assets";
        static string connectionString = $"Server=(localdb)\\mssqllocaldb; Database={databaseName}; Integrated Security=True; TrustServerCertificate=True";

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