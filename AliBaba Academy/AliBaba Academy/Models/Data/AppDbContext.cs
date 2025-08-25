using Microsoft.EntityFrameworkCore;

namespace AliBaba_Academy.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<CrsResult> CoursesResults { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Trainee> Trainees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer
                ("Server=.;Database=AliBabaAcademyDB;Integrated Security=SSPI;TrustServerCertificate=True;");

            base.OnConfiguring(optionsBuilder);
        }

    }
}
