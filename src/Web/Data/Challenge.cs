namespace Web.Data;

public class Challenge
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    // created at
    public DateTimeOffset CreatedAt { get; set; }
    // updated at
    public DateTimeOffset UpdatedAt { get; set; }
}
