using MedCore.Data.Enums;

namespace MedCore.Data.Models;

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int ScheduleId { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? CancellationReason { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? LastModified { get; set; }
    public byte[] Version { get; set; } = [];

    public Patient Patient { get; set; } = null!;
    public DoctorSchedule DoctorSchedule { get; set; } = null!;
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
