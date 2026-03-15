using MedCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCore.Data.Configurations;

public class MedicationConfiguration : IEntityTypeConfiguration<Medication>
{
    public void Configure(EntityTypeBuilder<Medication> builder)
    {
        builder.Property<DateTime>("CreatedAt");
        builder.Property(e => e.Version).IsRowVersion();
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
