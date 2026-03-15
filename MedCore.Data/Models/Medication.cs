namespace MedCore.Data.Models;

public class Medication
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string GenericName { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }
    public DateTime? LastModified { get; set; }
    public byte[] Version { get; set; } = [];
}
