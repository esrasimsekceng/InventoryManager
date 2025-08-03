using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Bu satır eklendi
using Microsoft.EntityFrameworkCore;

namespace DepoStok.Models
{
    // DbContext, IdentityDbContext olarak değiştirildi
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Material> Materials { get; set; }
        public DbSet<MaterialLog> MaterialLogs { get; set; }
        public DbSet<LoginLog> LoginLogs { get; set; } // <-- BU SATIRI EKLEYİN
    }
}