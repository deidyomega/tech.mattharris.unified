namespace Web.Yorke;

// Plain C#: no Blazor, no database. Runs the same on the server or in the browser.
public static class PointsConverter
{
    public const int RatePoints = 100;
    public const decimal RateDollars = 35m;

    public static decimal ToDollars(decimal points) =>
        Math.Round(points * RateDollars / RatePoints, 2, MidpointRounding.AwayFromZero);

    public static decimal ToPoints(decimal dollars) =>
        Math.Round(dollars * RatePoints / RateDollars, 0, MidpointRounding.AwayFromZero);
}
