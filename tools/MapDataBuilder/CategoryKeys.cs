using System.Text.RegularExpressions;

namespace MapDataBuilder;

public static class CategoryKeys
{
    private static readonly Dictionary<string, string> AnchorIcons = new()
    {
        ["Shrine"] = "Shrine",
        ["Elevator"] = "Elevator",
        ["Merchant"] = "Merchant",
        ["Boss"] = "Boss",
        ["FinalBoss"] = "Boss",
        ["NPC"] = "Npc",
        ["Milkshake"] = "Milkshake"
    };

    public static string FromTitle(string title)
    {
        string spaced = Regex.Replace(title.Replace("'", string.Empty), "[^A-Za-z0-9]+", " ");
        return string.Concat(spaced.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => char.ToUpperInvariant(w[0]) + w[1..]));
    }

    public static string? AnchorIcon(string categoryKey) => AnchorIcons.GetValueOrDefault(categoryKey);

    public static Dictionary<string, string> BuildCatalog(IEnumerable<SiteCategory> categories)
    {
        return categories
            .Where(c => c.Parent is not null && c.Title.Length > 0 && c.Count > 0)
            .ToDictionary(c => c.Id, c => FromTitle(c.Title));
    }
}
