namespace LevelScanner;

internal static class CrossCheck
{
    public static void Run(Dictionary<string, LevelInfo> levels, NativeContent content)
    {
        HashSet<string> expected = levels.Values
            .SelectMany(l => l.Entries)
            .Where(e => !string.IsNullOrEmpty(e.id) && e.category is not (0 or 7))
            .Select(e => e.id)
            .ToHashSet();
        HashSet<string> found = content.Entries.Select(e => e.PersistenceId).ToHashSet();
        string[] missing = expected.Except(found).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        string[] extra = found.Except(expected).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Console.WriteLine($"cross-check vs SConLevelInfo: expected {expected.Count}, found {found.Count}, missing {missing.Length}, extra {extra.Length}");
        foreach (string id in missing.Take(20))
        {
            Console.WriteLine("  missing " + id);
        }
        foreach (string id in extra.Take(20))
        {
            Console.WriteLine("  extra " + id);
        }

        Dictionary<string, int> levelsByEntry = new();
        foreach (NativeEntry entry in content.Entries.Where(e => !levels.ContainsKey(e.LevelId)))
        {
            levelsByEntry[entry.LevelId] = levelsByEntry.GetValueOrDefault(entry.LevelId) + 1;
        }
        foreach (var pair in levelsByEntry)
        {
            Console.WriteLine($"  unknown level {pair.Key}: {pair.Value} entries");
        }
    }
}
