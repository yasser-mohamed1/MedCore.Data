using MedCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCore.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");
        
        builder.OwnsMany(p => p.Allergies, a => 
        {
            a.ToTable("PatientAllergies");
            a.WithOwner().HasForeignKey("PatientId");
        });

        builder.OwnsMany(p => p.ChronicConditions, c => 
        {
            c.ToTable("PatientChronicConditions");
            c.WithOwner().HasForeignKey("PatientId");
        });
    }
}
