namespace Web.Data;

// One row per Google account that has signed in. Roles come from config, not from here.
public class User : Timestamped
{
    public int Id { get; set; }
    public required string GoogleSub { get; set; }  // Google's permanent account ID
    public required string Email { get; set; }
    public required string Name { get; set; }

    public List<UserSession> Sessions { get; set; } = [];
}
