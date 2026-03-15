namespace MedCore.Data.Models;

public class Doctor : User
{
    public int SpecialtyId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public decimal HourRate { get; set; }

    public Specialty Specialty { get; set; } = null!;
    public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
}
