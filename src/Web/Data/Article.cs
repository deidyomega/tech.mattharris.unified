namespace Web.Data;

public class Article : Timestamped
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Body { get; set; }         // Markdown
    public DateTimeOffset? PublishedAt { get; set; }  // null = draft
}
