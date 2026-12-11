using System.Collections.Generic;
using Constance;
using UnityEngine;

namespace MapPlus.Markers;

internal static class MarkerService
{
    private static readonly Dictionary<CConUiMapLevel, LevelMarkers> Containers = new();

    public static void OnLevelUpdated(CConUiMapLevel level, CConUiMapRoot root)
    {
        if (!level || !root || !level.LevelInfo || !root.iconParentLevel)
        {
            return;
        }
        if (!Containers.TryGetValue(level, out LevelMarkers? markers) || !markers)
        {
            markers = LevelMarkers.Create(level, root);
            Containers[level] = markers;
        }
        markers.Refresh();
    }

    public static void OnMapOpened()
    {
        MarkerIcons.Invalidate();
        RefreshAll();
    }

    public static void RefreshAll()
    {
        List<CConUiMapLevel>? stale = null;
        foreach (KeyValuePair<CConUiMapLevel, LevelMarkers> pair in Containers)
        {
            if (!pair.Key || !pair.Value)
            {
                (stale ??= new List<CConUiMapLevel>()).Add(pair.Key!);
                continue;
            }
            pair.Value.Refresh();
        }
        if (stale is null)
        {
            return;
        }
        foreach (CConUiMapLevel key in stale)
        {
            Containers.Remove(key);
        }
    }
}
