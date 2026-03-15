using MedCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCore.Data.Configurations;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.Property<DateTime>("CreatedAt");
        builder.Property(e => e.Version).IsRowVersion();
        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.ToTable(t => t.HasCheckConstraint("CK_Schedule_Time", "[EndTime] > [StartTime]"));

        builder.HasOne(d => d.Doctor)
            .WithMany(d => d.Schedules)
            .HasForeignKey(d => d.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
