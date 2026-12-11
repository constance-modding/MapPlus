using System.Text.Json;
using System.Text.Json.Nodes;
using MapDataBuilder;

string root = FindRoot();
string geojson = Arg("--geojson") ?? Path.Combine(root, "data", "gamerguides-inner-world.geojson");
string categoriesPath = Arg("--categories") ?? Path.Combine(root, "data", "categories.json");
string dumpPath = Arg("--dump") ?? Path.Combine(root, "data", "map-dump.json");
string outPath = Arg("--out") ?? Path.Combine(root, "src", "MapPlus", "Resources", "markers.json");

if (!File.Exists(dumpPath))
{
    Console.Error.WriteLine($"Missing {dumpPath}. Enable the dump setting in game, open the map, copy BepInEx/config/MapPlus/map-dump.json to data/.");
    return 1;
}

IReadOnlyList<SiteCategory> categories = SiteData.ReadCategories(categoriesPath);
IReadOnlyList<SiteMarker> markers = SiteData.ReadMarkers(geojson);
IReadOnlyList<LevelRect> levels = SiteData.ReadLevels(dumpPath);
if (levels.Count == 0 || markers.Count == 0)
{
    Console.Error.WriteLine("No levels or no markers to fit.");
    return 1;
}

Dictionary<string, string> catalog = CategoryKeys.BuildCatalog(categories);
FitResult fit = Fitter.Fit(markers, levels, catalog);
Console.WriteLine($"Fit: scale={fit.Transform.Scale:F5} tx={fit.Transform.Tx:F2} ty={fit.Transform.Ty:F2}");
Console.WriteLine($"Anchor hits: {fit.AnchorHits}/{fit.AnchorTotal}; markers inside a level: {fit.Inside}/{fit.Total}");

List<OutputMarker> output = new();
int outside = 0;
foreach (SiteMarker marker in markers)
{
    if (!catalog.TryGetValue(marker.CatId, out string? key))
    {
        continue;
    }
    (double x, double y) = fit.Transform.Apply(marker.X, marker.Y);
    var assigned = Assigner.Assign(levels, x, y);
    if (assigned.Outside)
    {
        outside++;
    }
    string? icon = CategoryKeys.AnchorIcon(key);
    if (icon is not null && !assigned.Outside && !assigned.Level.HasAnchor(icon))
    {
        Console.WriteLine($"Anchor miss: {key} #{marker.Id} in {assigned.Level.Id} (level icons: {string.Join(",", assigned.Level.MapIcons)})");
    }
    output.Add(new OutputMarker(marker.Id, key, marker.Title, assigned.Level.Id, Math.Round(assigned.U, 4), Math.Round(assigned.V, 4), assigned.Outside, marker.X, marker.Y));
}

output = output.OrderBy(m => m.Level, StringComparer.Ordinal).ThenBy(m => m.Id).ToList();
Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
File.WriteAllText(outPath, JsonSerializer.Serialize(new { markers = output }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Wrote {output.Count} markers ({outside} outside any level) to {outPath}");
return 0;

string? Arg(string name)
{
    int index = Array.IndexOf(args, name);
    return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
}

static string FindRoot()
{
    string? dir = AppContext.BaseDirectory;
    while (dir is not null && !File.Exists(Path.Combine(dir, "MapPlus.slnx")))
    {
        dir = Path.GetDirectoryName(dir);
    }
    return dir ?? Directory.GetCurrentDirectory();
}
