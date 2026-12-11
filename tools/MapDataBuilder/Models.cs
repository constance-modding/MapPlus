using System.Text.Json.Serialization;

namespace MapDataBuilder;

public sealed record SiteMarker(int Id, string CatId, string Title, double X, double Y);

public sealed record SiteCategory(string Id, string? Parent, string Title, int Count);

public sealed record LevelRect(string Id, double X, double Y, double W, double H, IReadOnlyCollection<string> MapIcons, bool HasBoss = false)
{
    public bool HasAnchor(string icon) => icon == "Boss" ? HasBoss || MapIcons.Contains(icon) : MapIcons.Contains(icon);

    public double Right => X + W;

    public double Top => Y + H;

    public bool Contains(double x, double y) => x >= X && x <= Right && y >= Y && y <= Top;
}

public sealed record OutputMarker(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("level")] string Level,
    [property: JsonPropertyName("u")] double U,
    [property: JsonPropertyName("v")] double V,
    [property: JsonPropertyName("outside")] bool Outside,
    [property: JsonPropertyName("x")] double X,
    [property: JsonPropertyName("y")] double Y);
