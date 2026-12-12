using System.Diagnostics;
using LevelScanner;

if (args.Length >= 2 && args[0] == "--list-levels")
{
    return LevelLister.Run(args[1], args.Length > 2 ? args[2] : "levels.json");
}

if (args.Length == 0 || args[0] is "-h" or "--help")
{
    Console.WriteLine("usage: LevelScanner <gameDir> [outputJson]");
    Console.WriteLine("       LevelScanner --list-levels <gameDir> [outputJson]");
    return args.Length == 0 ? 1 : 0;
}

string gameDir = args[0];
string output = args.Length > 1 ? args[1] : DefaultOutput();
string aaDir = Path.Combine(gameDir, "CONSTANCE_Data", "StreamingAssets", "aa", "StandaloneWindows64");
if (!Directory.Exists(aaDir))
{
    Console.Error.WriteLine("Addressables folder not found: " + aaDir);
    return 1;
}

Stopwatch clock = Stopwatch.StartNew();
BundleSet bundles = BundleSet.Open(aaDir);
Console.WriteLine($"indexed {bundles.Count} serialized files ({clock.ElapsedMilliseconds} ms)");

Dictionary<string, LevelInfo> levels = LevelInfoReader.Read(bundles);
Console.WriteLine($"levels: {levels.Count} ({clock.ElapsedMilliseconds} ms)");

SceneScanner scanner = new(bundles, id => levels.GetValueOrDefault(id));
NativeContent content = new() { Generated = DateTime.UtcNow.ToString("O"), Game = Fingerprint.Read(gameDir) };
List<string> dump = new();
int scenes = 0, skipped = 0;
foreach (string bundleName in bundles.BundleFileNames("scenes-"))
{
    foreach (var inst in bundles.SerializedFiles(bundleName))
    {
        SceneResult result = scanner.Scan(inst);
        scenes++;
        if (result.LevelId is null)
        {
            skipped++;
            continue;
        }
        content.Entries.AddRange(result.Entries);
        content.Entities.AddRange(result.Entities);
        dump.AddRange(result.Dump);
    }
}
Console.WriteLine($"scenes: {scenes} (no level: {skipped}), entries: {content.Entries.Count}, entities: {content.Entities.Count} ({clock.ElapsedMilliseconds} ms)");

content.Entries = content.Entries.DistinctBy(e => (e.LevelId, e.PersistenceId, e.X, e.Y)).OrderBy(e => e.LevelId, StringComparer.Ordinal).ThenBy(e => e.PersistenceId, StringComparer.Ordinal).ToList();
content.Entities = content.Entities.OrderBy(e => e.LevelId, StringComparer.Ordinal).ThenBy(e => e.Kind, StringComparer.Ordinal).ThenBy(e => e.Name, StringComparer.Ordinal).ThenBy(e => e.X).ToList();

CrossCheck.Run(levels, content);

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
File.WriteAllText(output, content.ToJson());
Console.WriteLine($"wrote {output} ({new FileInfo(output).Length} bytes)");

if (Environment.GetEnvironmentVariable("ENTITY_DUMP") is { Length: > 0 } dumpPath)
{
    File.WriteAllLines(dumpPath, dump.OrderBy(d => d, StringComparer.Ordinal));
}
if (Environment.GetEnvironmentVariable("CENSUS") is { Length: > 0 } censusPath)
{
    File.WriteAllLines(censusPath, scanner.Census.OrderByDescending(c => c.Value).Select(c => c.Value + "\t" + c.Key));
}
return 0;

static string DefaultOutput()
{
    DirectoryInfo? dir = new(AppContext.BaseDirectory);
    while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MapPlus.slnx")))
    {
        dir = dir.Parent;
    }
    return dir == null ? "native-content.json" : Path.Combine(dir.FullName, "src", "MapPlus", "Resources", "native-content.json");
}
