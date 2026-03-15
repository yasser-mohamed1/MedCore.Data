using MedCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCore.Data.Configurations;

public class SpecialtyConfiguration : IEntityTypeConfiguration<Specialty>
{
    public void Configure(EntityTypeBuilder<Specialty> builder)
    {
        builder.Property<DateTime>("CreatedAt");
        builder.Property(e => e.Version).IsRowVersion();
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
