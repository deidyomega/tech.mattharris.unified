using System.ComponentModel.DataAnnotations;

namespace Web.Data;

public class ContactMessage : Timestamped
{
    public int Id { get; set; }
    [MaxLength(200)] public required string Name { get; set; }
    [MaxLength(254)] public required string Email { get; set; }
    [MaxLength(200)] public string? Organization { get; set; }
    [MaxLength(5000)] public required string Message { get; set; }
    public DateTimeOffset? NotifiedAt { get; set; }  // null = not sent yet
}
