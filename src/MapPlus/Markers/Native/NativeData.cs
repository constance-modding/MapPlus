using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Constance;
using Newtonsoft.Json;
using UnityEngine;

namespace MapPlus.Markers.Native;

internal static class NativeData
{
    private const string ResourceName = "MapPlus.native-content.json";
    private const string DataFile = "data.unity3d";

    private static readonly Dictionary<string, List<NativeMarker>> ByLevel = new();
    private static readonly Dictionary<string, List<NativeMarker>> ByMapLevel = new();
    private static readonly List<NativeMarker> All = new();

    private static long _expectedDataSize;

    public static int Count => All.Count;

    public static HashSet<MarkerCategory> SpawnedCategories { get; } = new();

    public static void Load()
    {
        ByLevel.Clear();
        ByMapLevel.Clear();
        All.Clear();
        SpawnedCategories.Clear();
        try
        {
            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);
            if (stream is null)
            {
                return;
            }
            using StreamReader reader = new(stream);
            NativeFile? file = JsonConvert.DeserializeObject<NativeFile>(reader.ReadToEnd());
            if (file is null)
            {
                return;
            }
            _expectedDataSize = file.Game.DataSize;
            Add(file.Entries, false);
            Add(file.Entities, true);
        }
        catch (Exception e)
        {
            MapPlusPlugin.Log.Error($"Failed to load native-content.json: {e.Message}");
        }
    }

    public static void CheckFingerprint()
    {
        try
        {
            string path = Path.Combine(Application.dataPath, DataFile);
            if (_expectedDataSize <= 0 || !File.Exists(path))
            {
                return;
            }
            long actual = new FileInfo(path).Length;
            if (actual != _expectedDataSize)
            {
                MapPlusPlugin.Log.Warning($"Native content was scanned from a different game build (data size {_expectedDataSize}, installed {actual}); it may be stale.");
            }
        }
        catch (Exception e)
        {
            MapPlusPlugin.Log.Warning($"Could not verify the game fingerprint: {e.Message}");
        }
    }

    public static IReadOnlyList<NativeMarker> ForLevel(string levelId)
    {
        return ByLevel.TryGetValue(levelId, out List<NativeMarker>? list) ? list : Array.Empty<NativeMarker>();
    }

    public static IReadOnlyList<NativeMarker> ForMapLevel(string mapLevelId)
    {
        if (ByMapLevel.Count == 0)
        {
            BuildMapLevelIndex();
        }
        return ByMapLevel.TryGetValue(mapLevelId, out List<NativeMarker>? list) ? list : Array.Empty<NativeMarker>();
    }

    public static bool TryGetInfo(string levelId, out SConLevelInfo info)
    {
        return new ConLevelId(levelId).TryGetInfo(out info) && info;
    }

    private static void BuildMapLevelIndex()
    {
        foreach (KeyValuePair<string, List<NativeMarker>> pair in ByLevel)
        {
            string mapLevel = TryGetInfo(pair.Key, out SConLevelInfo info) ? info.MapLevelId.StringValue : pair.Key;
            if (!ByMapLevel.TryGetValue(mapLevel, out List<NativeMarker>? list))
            {
                list = new List<NativeMarker>();
                ByMapLevel[mapLevel] = list;
            }
            list.AddRange(pair.Value);
        }
        if (ByMapLevel.Count == 0)
        {
            ByMapLevel[string.Empty] = new List<NativeMarker>();
        }
    }

    private static void Add(NativeRecord[] records, bool isEntity)
    {
        foreach (NativeRecord record in records)
        {
            if (string.IsNullOrEmpty(record.LevelId))
            {
                continue;
            }
            if (!CategoryCatalog.TryParse(record.Kind, out MarkerCategory category))
            {
                category = MarkerCategory.Misc;
            }
            NativeMarker marker = new(record, category, isEntity);
            All.Add(marker);
            if (marker.Spawn)
            {
                SpawnedCategories.Add(category);
            }
            if (!ByLevel.TryGetValue(record.LevelId, out List<NativeMarker>? list))
            {
                list = new List<NativeMarker>();
                ByLevel[record.LevelId] = list;
            }
            list.Add(marker);
        }
    }
}
