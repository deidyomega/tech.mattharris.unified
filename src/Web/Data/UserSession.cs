using System.Net;

namespace Web.Data;

// One row per sign-in. The login cookie holds only Id; the cookie's SessionStore
// (an ITicketStore) reads and writes Ticket here. CreatedAt = when they signed in,
// UpdatedAt = when the login was last renewed.
public class UserSession : Timestamped
{
    public Guid Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public required byte[] Ticket { get; set; }        // the serialized login
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }     // set this to end the login

    public IPAddress? Ip { get; set; }                 // Postgres inet
    public string? UserAgent { get; set; }
}
