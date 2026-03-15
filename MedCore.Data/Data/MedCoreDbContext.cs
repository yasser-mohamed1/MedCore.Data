using MedCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace MedCore.Data.Data;

public class MedCoreDbContext : DbContext
{
    public MedCoreDbContext(DbContextOptions<MedCoreDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<DoctorSchedule> Schedules => Set<DoctorSchedule>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override int SaveChanges()
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditAndSoftDeleteRules()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            var isSoftDeletable = entry.Entity.GetType().GetProperty("IsDeleted") != null;
            var isAuditable = entry.Entity.GetType().GetProperty("LastModified") != null;
            var hasCreatedAt = entry.Metadata.FindProperty("CreatedAt") != null;

            switch (entry.State)
            {
                case EntityState.Added:
                    if (hasCreatedAt)
                    {
                        entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                    }
                    if (isSoftDeletable)
                    {
                        entry.Property("IsDeleted").CurrentValue = false;
                    }
                    break;
                case EntityState.Modified:
                    if (isAuditable)
                    {
                        entry.Property("LastModified").CurrentValue = DateTime.UtcNow;
                    }
                    break;
                case EntityState.Deleted:
                    if (isSoftDeletable)
                    {
                        entry.State = EntityState.Modified;
                        entry.Property("IsDeleted").CurrentValue = true;
                        if (isAuditable)
                        {
                            entry.Property("LastModified").CurrentValue = DateTime.UtcNow;
                        }
                    }
                    break;
            }
        }
    }
}
