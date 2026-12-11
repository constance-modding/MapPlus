using System.Text.Json.Nodes;

namespace MapDataBuilder;

public static class SiteData
{
    public static IReadOnlyList<SiteCategory> ReadCategories(string path)
    {
        JsonArray array = JsonNode.Parse(File.ReadAllText(path))!.AsArray();
        return array.Select(n => new SiteCategory(
            n!["id"]!.GetValue<string>(),
            n["parent"]?.GetValue<string>(),
            n["title"]!.GetValue<string>(),
            n["count"]?.GetValue<int>() ?? 0)).ToList();
    }

    public static IReadOnlyList<SiteMarker> ReadMarkers(string path)
    {
        JsonNode root = JsonNode.Parse(File.ReadAllText(path))!;
        List<SiteMarker> result = new();
        foreach (JsonNode? feature in root["markers"]!["features"]!.AsArray())
        {
            JsonNode props = feature!["properties"]!;
            JsonArray? points = props["origPoints"]?.AsArray();
            if (points is null || points.Count == 0)
            {
                continue;
            }
            result.Add(new SiteMarker(
                props["id"]!.GetValue<int>(),
                props["catId"]!.GetValue<string>(),
                props["title"]?.GetValue<string>() ?? string.Empty,
                points[0]![0]!.GetValue<double>(),
                points[0]![1]!.GetValue<double>()));
        }
        return result;
    }

    public static IReadOnlyList<LevelRect> ReadLevels(string path)
    {
        JsonNode root = JsonNode.Parse(File.ReadAllText(path))!;
        List<LevelRect> result = new();
        foreach (JsonNode? level in root["levels"]!.AsArray())
        {
            if (level!["visibleOnMap"]?.GetValue<bool>() == false)
            {
                continue;
            }
            JsonNode rect = level["rect"]!;
            double w = rect["w"]!.GetValue<double>();
            double h = rect["h"]!.GetValue<double>();
            if (w <= 0 || h <= 0)
            {
                continue;
            }
            List<string> icons = level["mapIcons"]?.AsArray().Select(i => i!.GetValue<string>()).ToList() ?? new();
            result.Add(new LevelRect(level["id"]!.GetValue<string>(), rect["x"]!.GetValue<double>(), rect["y"]!.GetValue<double>(), w, h, icons, level["hasBoss"]?.GetValue<bool>() ?? false));
        }
        return result;
    }
}
