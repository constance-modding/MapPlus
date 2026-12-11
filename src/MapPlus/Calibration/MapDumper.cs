using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using Constance;
using MapPlus.Markers;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace MapPlus.Calibration;

internal static class MapDumper
{
    private static bool _requestedFromStart;
    private static bool _requestedFromJournal;

    public static void ResetRequests()
    {
        _requestedFromStart = false;
        _requestedFromJournal = false;
    }

    public static string DumpPath => Path.Combine(Paths.ConfigPath, "MapPlus", "map-dump.json");

    public static void Request(CConUiMapRoot? root, bool fromJournal)
    {
        if (!root || MapPlusPlugin.Instance is null)
        {
            return;
        }
        if (!MapPlusSettings.DumpMapLayout && MarkerData.Count > 0)
        {
            return;
        }
        ref bool flag = ref (fromJournal ? ref _requestedFromJournal : ref _requestedFromStart);
        if (flag)
        {
            return;
        }
        flag = true;
        MapPlusPlugin.Instance.StartCoroutine(DumpAfterFrames(root!, fromJournal ? 3 : 5));
    }

    private static IEnumerator DumpAfterFrames(CConUiMapRoot root, int frames)
    {
        for (int i = 0; i < frames; i++)
        {
            yield return null;
        }
        if (!root)
        {
            yield break;
        }
        Canvas.ForceUpdateCanvases();
        try
        {
            Write(root);
        }
        catch (Exception e)
        {
            MapPlusPlugin.Log.Error($"Map dump failed: {e}");
        }
    }

    private static void Write(CConUiMapRoot root)
    {
        List<object> levels = new();
        HashSet<CConUiMapLevel> seen = new();
        foreach (CConUiMapLevel level in root.GetLevels())
        {
            if (level && seen.Add(level))
            {
                levels.Add(DumpLevel(root, level));
            }
        }

        var dump = new
        {
            format = 1,
            generated = DateTime.UtcNow.ToString("o"),
            mapRootActive = root.gameObject.activeInHierarchy,
            mapRootLocalScale = V3(root.transform.localScale),
            levels
        };

        Directory.CreateDirectory(Path.GetDirectoryName(DumpPath)!);
        File.WriteAllText(DumpPath, JsonConvert.SerializeObject(dump, Formatting.Indented));
        MapPlusPlugin.Log.Info($"Map layout dumped ({levels.Count} levels): {DumpPath}");
    }

    private static object DumpLevel(CConUiMapRoot root, CConUiMapLevel level)
    {
        SConLevelInfo info = level.LevelInfo;
        List<object> transitions = new();
        if (info.TransitionsTo != null)
        {
            foreach (SConLevelInfo.TransitionInfo t in info.TransitionsTo)
            {
                transitions.Add(new
                {
                    checkPoint1 = t.id.checkPoint1.StringValue,
                    checkPoint2 = t.id.checkPoint2.StringValue,
                    position = V2(t.position),
                    direction = t.direction.ToString()
                });
            }
        }

        List<object> uiTransitions = new();
        foreach (CConUiMapTransition transition in level.transitions)
        {
            if (!transition)
            {
                continue;
            }
            uiTransitions.Add(new
            {
                checkPoint1 = transition.Id.checkPoint1.StringValue,
                checkPoint2 = transition.Id.checkPoint2.StringValue,
                left = V3(ToRoot(root, transition.RectTransform, transition.GetSidePos(Leo.DirectionX.Left))),
                right = V3(ToRoot(root, transition.RectTransform, transition.GetSidePos(Leo.DirectionX.Right)))
            });
        }

        List<object> variants = new();
        CConUiMapLevelVariant[]? levelVariants = level.LevelVariants;
        if (levelVariants != null)
        {
            foreach (CConUiMapLevelVariant variant in levelVariants)
            {
                if (variant)
                {
                    variants.Add(DumpVariant(root, level, variant));
                }
            }
        }

        List<string> combined = new();
        foreach (ConLevelId id in level.CombinedLevels)
        {
            combined.Add(id.StringValue);
        }

        List<string> mapIcons = new();
        foreach (ConMapIcon icon in info.MapIcons)
        {
            mapIcons.Add(icon.ToString());
        }

        return new
        {
            id = info.Id.StringValue,
            mapLevelId = info.MapLevelId.StringValue,
            combinedLevels = combined,
            biome = info.BiomeType.ToString(),
            mapBiome = info.MapBiome.ToString(),
            visibleOnMap = info.VisibleOnMap,
            hasBoss = info.BossId.IsValid(),
            rotation = V3(level.RectTransform.localEulerAngles),
            scale = V3(level.RectTransform.localScale),
            visible = level.gameObject.activeSelf,
            mapIcons,
            rect = RectDump(root, level.RectTransform),
            mapRegion = R(info.MapRegion),
            mapBounds = R(info.MapBounds),
            worldRect = R(info.Rect),
            transitions,
            uiTransitions,
            variants
        };
    }

    private static object DumpVariant(CConUiMapRoot root, CConUiMapLevel level, CConUiMapLevelVariant variant)
    {
        RectTransform? iconParent = variant.IconParent;
        List<string> layoutComponents = new();
        List<object> icons = new();
        if (iconParent)
        {
            foreach (Component component in iconParent.GetComponents<Component>())
            {
                if (component)
                {
                    layoutComponents.Add(component.GetType().Name);
                }
            }
            foreach (CConUiMapIcon icon in iconParent.GetComponentsInChildren<CConUiMapIcon>(true))
            {
                icons.Add(new
                {
                    type = icon.Icon.ToString(),
                    active = icon.gameObject.activeInHierarchy,
                    local = V3(root.transform.InverseTransformPoint(icon.RectTransform.position)),
                    localToParent = V3(icon.transform.localPosition),
                    ignoresLayout = icon.GetComponent<LayoutElement>()?.ignoreLayout ?? false
                });
            }
        }

        return new
        {
            name = variant.name,
            active = variant == level.ActiveVariant,
            iconParent = iconParent ? new
            {
                name = iconParent.name,
                parent = iconParent.parent ? iconParent.parent.name : null,
                position = V3(root.transform.InverseTransformPoint(iconParent.position)),
                localScale = V3(iconParent.localScale),
                pivot = V2(iconParent.pivot),
                size = V2(iconParent.rect.size),
                components = layoutComponents
            } : null,
            icons
        };
    }

    private static object RectDump(CConUiMapRoot root, RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
        foreach (Vector3 corner in corners)
        {
            Vector3 local = root.transform.InverseTransformPoint(corner);
            minX = Mathf.Min(minX, local.x);
            minY = Mathf.Min(minY, local.y);
            maxX = Mathf.Max(maxX, local.x);
            maxY = Mathf.Max(maxY, local.y);
        }
        return new { x = minX, y = minY, w = maxX - minX, h = maxY - minY };
    }

    private static Vector3 ToRoot(CConUiMapRoot root, RectTransform rect, Vector2 localPoint)
    {
        return root.transform.InverseTransformPoint(rect.TransformPoint(localPoint));
    }

    private static object R(Rect rect) => new { x = rect.x, y = rect.y, w = rect.width, h = rect.height };

    private static float[] V2(Vector2 v) => new[] { v.x, v.y };

    private static float[] V3(Vector3 v) => new[] { v.x, v.y, v.z };
}
