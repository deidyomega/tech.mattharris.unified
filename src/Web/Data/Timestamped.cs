namespace Web.Data;

// Every model inherits this; AppDb.StampTimes() fills both on save.
public abstract class Timestamped
{
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
