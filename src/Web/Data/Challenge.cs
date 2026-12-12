namespace Web.Data;

public class Challenge : Timestamped
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Category { get; set; }
    public required int Points { get; set; }
    public required bool IsActive { get; set; }
    public required string Body { get; set; }
}
