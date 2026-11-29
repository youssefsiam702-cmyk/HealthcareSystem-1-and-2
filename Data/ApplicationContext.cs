using HealthcareSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace HealthcareSystem.Data;
public class ApplicationContext(DbContextOptions<ApplicationContext> options):IdentityDbContext<ApplicationUser>(options)
{
 public DbSet<Patient> Patients=>Set<Patient>();
 public DbSet<Doctor> Doctors=>Set<Doctor>();
 public DbSet<Appointment> Appointments=>Set<Appointment>();
 protected override void OnModelCreating(ModelBuilder b)
 {
  base.OnModelCreating(b);
  b.Entity<Patient>().HasQueryFilter(x=>!x.IsDeleted);
  b.Entity<Doctor>().HasQueryFilter(x=>!x.IsDeleted);
  b.Entity<Appointment>().HasQueryFilter(x=>!x.IsDeleted);
  b.Entity<Appointment>().HasOne(x=>x.Patient).WithMany(x=>x.Appointments).HasForeignKey(x=>x.PatientId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Appointment>().HasOne(x=>x.Doctor).WithMany(x=>x.Appointments).HasForeignKey(x=>x.DoctorId).OnDelete(DeleteBehavior.Restrict);
 }
}
