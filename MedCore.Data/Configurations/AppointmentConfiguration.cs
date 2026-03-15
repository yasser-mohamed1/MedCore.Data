using MedCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCore.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.Property<DateTime>("CreatedAt");
        builder.Property(e => e.Version).IsRowVersion();
        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.HasOne(a => a.DoctorSchedule)
            .WithOne(s => s.Appointment)
            .HasForeignKey<Appointment>(a => a.ScheduleId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
