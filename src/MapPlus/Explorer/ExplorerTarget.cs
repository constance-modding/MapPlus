using System.Collections.Generic;
using System.Linq;
using Constance;
using MapPlus.Teleport;

namespace MapPlus.Explorer;

internal sealed class ExplorerTarget
{
    public ExplorerTarget(ExplorerLevelMeta meta, string? checkpoint)
    {
        Meta = meta;
        Checkpoint = checkpoint;
    }

    public ExplorerLevelMeta Meta { get; }

    public string? Checkpoint { get; }

    public static List<ExplorerTarget> Build(IConSceneRegistry registry, MapScreen screen)
    {
        List<ExplorerTarget> result = new();
        if (!registry.TryGet(out SConLevelInfoHolder holder) || holder.SavedLevelInfos is null)
        {
            return result;
        }

        HashSet<string> mapLevels = new();
        foreach (CConUiMapLevel level in screen.MapRoot.GetLevels())
        {
            if (level && level.LevelInfo)
            {
                mapLevels.Add(level.LevelInfo.Id.StringValue);
            }
        }

        foreach (SConLevelInfo info in holder.SavedLevelInfos)
        {
            if (!info)
            {
                continue;
            }
            string id = info.Id.StringValue;
            bool hasMapLevel = mapLevels.Count == 0 || mapLevels.Contains(id);
            if (!ExplorerCatalog.IsOffMap(info.VisibleOnMap, (bool)info.MapCombineWithLevel, hasMapLevel))
            {
                continue;
            }
            result.Add(new ExplorerTarget(ExplorerCatalog.Get(id), ExplorerCatalog.PickCheckpoint(id, OwnedCheckpoints(info))));
        }

        return result
            .OrderBy(t => ExplorerCatalog.Order(t.Meta.Id))
            .ThenBy(t => t.Meta.Id, System.StringComparer.Ordinal)
            .ToList();
    }

    private static IEnumerable<string> OwnedCheckpoints(SConLevelInfo info)
    {
        if (info.TransitionsTo is null)
        {
            yield break;
        }
        foreach (SConLevelInfo.TransitionInfo transition in info.TransitionsTo)
        {
            foreach (ConCheckPointId checkPoint in new[] { transition.id.checkPoint1, transition.id.checkPoint2 })
            {
                if (checkPoint.IsValid() && !checkPoint.IsMarkerCheckPoint && checkPoint.TryExtractLevelId(out ConLevelId owner) && owner == info.Id)
                {
                    yield return checkPoint.StringValue;
                }
            }
        }
    }
}
