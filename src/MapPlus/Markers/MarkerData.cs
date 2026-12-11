using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace MapPlus.Markers;

internal static class MarkerData
{
    private const string ResourceName = "MapPlus.markers.json";

    private static readonly Dictionary<string, List<MarkerRecord>> ByLevelMap = new();

    public static int Count { get; private set; }

    public static HashSet<MarkerCategory> Categories { get; } = new();

    public static void Load()
    {
        ByLevelMap.Clear();
        Categories.Clear();
        Count = 0;
        try
        {
            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);
            if (stream is null)
            {
                return;
            }
            using StreamReader reader = new(stream);
            MarkerFile? file = JsonConvert.DeserializeObject<MarkerFile>(reader.ReadToEnd());
            if (file is null)
            {
                return;
            }
            foreach (MarkerRecord record in file.Markers)
            {
                if (!CategoryCatalog.TryParse(record.Category, out MarkerCategory category) || string.IsNullOrEmpty(record.Level))
                {
                    continue;
                }
                record.ParsedCategory = category;
                Categories.Add(category);
                if (!ByLevelMap.TryGetValue(record.Level, out List<MarkerRecord>? list))
                {
                    list = new List<MarkerRecord>();
                    ByLevelMap[record.Level] = list;
                }
                list.Add(record);
                Count++;
            }
        }
        catch (Exception e)
        {
            MapPlusPlugin.Log.Error($"Failed to load markers.json: {e.Message}");
        }
    }

    public static IReadOnlyList<MarkerRecord> ForLevel(string levelId)
    {
        return ByLevelMap.TryGetValue(levelId, out List<MarkerRecord>? list) ? list : Array.Empty<MarkerRecord>();
    }
}
