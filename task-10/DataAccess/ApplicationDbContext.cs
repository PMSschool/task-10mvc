using Microsoft.EntityFrameworkCore;
using system_management_doctor.Models;

namespace system_management_doctor.DataAccess
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Specialty> specialties { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.\\coursenet;Initial Catalog = systemManagemnetServices;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.doctor)
                .WithMany( p => p.appointments)
                .HasForeignKey(a => a.DoctorID);
            modelBuilder.Entity<Doctor>()
                .HasOne(a => a.specialty)
                .WithMany( p => p.doctors)
                .HasForeignKey(a => a.SpecialtyID);
        }



    }
}
