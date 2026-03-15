using MedCore.Data.Enums;
using MedCore.Data.Models.OwnedTypes;

namespace MedCore.Data.Models;

public class Patient : User
{
    public BloodType BloodType { get; set; }
    public ICollection<AllergyInfo> Allergies { get; set; } = new List<AllergyInfo>();
    public ICollection<ChronicConditionInfo> ChronicConditions { get; set; } = new List<ChronicConditionInfo>();
    
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
