using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Soft delete: hide deleted rows from every query
        b.Entity<Patient>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Doctor>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Appointment>().HasQueryFilter(x => !x.IsDeleted);

        // Many-to-Many: Patient <-> Doctor through Appointment
        b.Entity<Patient>()
            .HasMany(p => p.Doctors).WithMany(d => d.Patients)
            .UsingEntity<Appointment>(
                j => j.HasOne(a => a.Doctor).WithMany(d => d.Appointments).HasForeignKey(a => a.DoctorId),
                j => j.HasOne(a => a.Patient).WithMany(p => p.Appointments).HasForeignKey(a => a.PatientId));
    }
}
