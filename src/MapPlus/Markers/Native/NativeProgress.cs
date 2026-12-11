using System.Collections.Generic;
using Constance;
using ConstanceKit.Core;

namespace MapPlus.Markers.Native;

internal static class NativeProgress
{
    public static bool IsDone(NativeMarker marker)
    {
        return marker.Category == MarkerCategory.Lightstone ? IsDepleted(marker.PersistenceId) : IsDone(marker.PersistenceId);
    }

    public static bool IsDepleted(string? persistenceId)
    {
        return TryGetEntry(persistenceId, out PersistenceEntry entry) && entry.Value is IPersistenceValue.Int health && health.Value == 0;
    }

    public static bool IsDone(string? persistenceId)
    {
        if (!TryGetEntry(persistenceId, out PersistenceEntry entry))
        {
            return false;
        }
        return entry.Value switch
        {
            IPersistenceValue.Int number => number.Value > 0,
            IPersistenceValue.Bool flag => flag.Value,
            _ => false
        };
    }

    private static bool TryGetEntry(string? persistenceId, out PersistenceEntry entry)
    {
        entry = default;
        if (string.IsNullOrEmpty(persistenceId))
        {
            return false;
        }
        IConSceneRegistry? registry = Game.SceneRegistry;
        return registry is not null && registry.Save.Data.TryGetEntry(new ConPersistenceId(persistenceId), out entry);
    }

    public static void CountLevel(string levelId, ref int done, ref int total)
    {
        if (!NativeData.TryGetInfo(levelId, out SConLevelInfo info))
        {
            return;
        }
        HashSet<string> expected = new();
        foreach (ConCompletionEntry entry in info.GetLevelCompletionEntries(includeLightStones: false))
        {
            if (entry.Category != ConCompletionEntry.CompletionCategory.VisitedLevel)
            {
                expected.Add(entry.PersistenceId.StringValue);
            }
        }
        HashSet<string> seen = new();
        foreach (NativeMarker marker in NativeData.ForLevel(levelId))
        {
            if (marker.IsEntity || marker.PersistenceId is null || !expected.Contains(marker.PersistenceId) || !seen.Add(marker.PersistenceId))
            {
                continue;
            }
            total++;
            if (IsDone(marker.PersistenceId))
            {
                done++;
            }
        }
    }

    public static (int done, int total) CountMapLevel(CConUiMapLevel level)
    {
        int done = 0;
        int total = 0;
        CountLevel(level.LevelInfo.Id.StringValue, ref done, ref total);
        foreach (ConLevelId combined in level.CombinedLevels)
        {
            CountLevel(combined.StringValue, ref done, ref total);
        }
        return (done, total);
    }

    public static (int done, int total) CountBiome(ConBiomeType biome)
    {
        int done = 0;
        int total = 0;
        IConSceneRegistry? registry = Game.SceneRegistry;
        if (registry is null || !registry.TryGet(out SConLevelInfoHolder holder) || !holder.GetBiome2LevelInfo().TryGetValue(biome, out SConLevelInfo[] infos))
        {
            return (0, 0);
        }
        foreach (SConLevelInfo info in infos)
        {
            if (info)
            {
                CountLevel(info.Id.StringValue, ref done, ref total);
            }
        }
        return (done, total);
    }
}
