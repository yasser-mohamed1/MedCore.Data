using MedCore.Data.Enums;

namespace MedCore.Data.Models;

public abstract class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? ProfileImage { get; set; }
    
    public bool IsDeleted { get; set; }
    public DateTime? LastModified { get; set; }
    public byte[] Version { get; set; } = [];
}
