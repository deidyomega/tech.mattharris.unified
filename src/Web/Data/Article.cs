namespace Web.Data;

public class Article
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }         // Markdown
    public DateTimeOffset? PublishedAt { get; set; }  // null = draft
    // created at
    public DateTimeOffset CreatedAt { get; set; }
    // updated at
    public DateTimeOffset UpdatedAt { get; set; }
}
