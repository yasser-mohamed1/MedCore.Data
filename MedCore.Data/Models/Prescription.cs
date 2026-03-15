namespace MedCore.Data.Models;

public class Prescription
{
    public int AppointmentId { get; set; }
    public int MedicationId { get; set; }
    
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }
    public DateTime? LastModified { get; set; }
    public byte[] Version { get; set; } = [];

    public Appointment Appointment { get; set; } = null!;
    public Medication Medication { get; set; } = null!;
}
