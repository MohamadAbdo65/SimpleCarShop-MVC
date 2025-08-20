using Microsoft.EntityFrameworkCore;

namespace SimpleCarStore.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!;
        public DbSet<Article> Articles { get; set; } = null!;
        public DbSet<Brand> Brands { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer
                ("Server=.;Database=SimpleCarStore;Integrated Security=SSPI;TrustServerCertificate=True;");

            base.OnConfiguring(optionsBuilder);
        }
    }
}
