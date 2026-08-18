using Microsoft.EntityFrameworkCore;

namespace PatientRegistrationAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Department> Departments { get; set; }
        public DbSet<Models.Patient> Patients { get; set; }
        public DbSet<Models.Registration> Registrations { get; set; }
    }
}
