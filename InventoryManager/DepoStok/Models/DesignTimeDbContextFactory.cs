using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

// ÖNEMLİ: Buradaki namespace'in, AppDbContext.cs dosyanızdaki namespace ile aynı olduğundan emin olun.
namespace DepoStok.Models
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<AppDbContext>();

            // ÖNEMLİ: appsettings.json dosyanızdaki connection string adınız "DefaultConnection" ise bu satırı değiştirmeyin.
            // Farklı bir isim verdiyseniz, "DefaultConnection" yerine onu yazın.
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            builder.UseSqlServer(connectionString);

            return new AppDbContext(builder.Options);
        }
    }
}