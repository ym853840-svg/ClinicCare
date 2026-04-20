using ClinicCare.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicCare.DAL
{
    public class ClinicCareDbContext : IdentityDbContext<IdentityUser>
    {
        public ClinicCareDbContext(DbContextOptions<ClinicCareDbContext> options)
            : base(options)
        {
        }

        // Define the tables
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorAvailability> DoctorAvailabilities { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Always call the base method first
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // Fluent API Configurations & Performance Tuning
            // 1. Performance: Create Indexes for frequently searched columns
            // This drastically speeds up the queries when filtering by these fields.
            modelBuilder.Entity<Appointment>()
                .HasIndex(a => a.AppointmentDate);

            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.AppointmentDate }); // Composite Index

            // 2. Explicitly define the relationships (Best Practice for accuracy)

            // Doctor -> DoctorAvailability (One-to-Many)
            modelBuilder.Entity<DoctorAvailability>()
                .HasOne(da => da.Doctor)
                .WithMany(d => d.Availabilities)
                .HasForeignKey(da => da.DoctorId)
                .OnDelete(DeleteBehavior.Cascade); // If a doctor is deleted, delete their schedule

            // Doctor -> Appointment (One-to-Many)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a doctor if they have appointments

            // Patient -> Appointment (One-to-Many)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a patient if they have appointments
        }
    }
}