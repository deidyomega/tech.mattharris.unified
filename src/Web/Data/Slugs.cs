using System.Text.RegularExpressions;

namespace Web.Data;

public static class Slugs
{
    // "My First Challenge!" -> "my-first-challenge"
    public static string From(string text) =>
        Regex.Replace(text.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
}
