using Microsoft.EntityFrameworkCore;
using HospitalPatientRegistrationSystem.Models;

namespace HospitalPatientRegistrationSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department -> Patient Relationship
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Department)
                .WithMany(d => d.Patients)
                .HasForeignKey(p => p.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict);

            // Patient -> Registration Relationship
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Patient)
                .WithMany(p => p.Registrations)
                .HasForeignKey(r => r.PatientID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Registration>()
                .Property(r => r.ConsultationFee)
                .HasColumnType("decimal(10,2)");
                
            modelBuilder.Entity<Patient>()
                .Property(p => p.TotalFee)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Patient>()
                .Property(p => p.AverageFee)
                .HasColumnType("decimal(10,2)");
        }
    }
}
