using System.Collections.Generic;
using Constance;
using Leo;
using UnityEngine;

namespace MapPlus.Teleport;

internal static class TeleportTargeting
{
    public static bool TryFindLevel(MapScreen screen, Vector2? pointer, out CConUiMapLevel level, out Vector3 reference)
    {
        HashSet<CConUiMapLevel> levels = new();
        foreach (CConUiMapLevel candidate in screen.MapRoot.GetLevels())
        {
            if (candidate && candidate.LevelInfo && candidate.LevelInfo.VisibleOnMap)
            {
                levels.Add(candidate);
            }
        }

        if (pointer.HasValue && TryFindContaining(levels, l => PointerWorld(l, pointer.Value), out level, out reference))
        {
            return true;
        }

        Vector3 cursor = screen.Micro.mapDefaultCursor.position;
        if (TryFindContaining(levels, _ => cursor, out level, out reference))
        {
            return true;
        }

        CConUiMapLevel? closest = screen.Micro.FindClosestLevelDot();
        level = closest!;
        reference = cursor;
        return closest && closest.LevelInfo && closest.LevelInfo.VisibleOnMap;
    }

    public static bool TryFindAtCursor(MapScreen screen, out CConUiMapLevel level)
    {
        HashSet<CConUiMapLevel> levels = new();
        foreach (CConUiMapLevel candidate in screen.MapRoot.GetLevels())
        {
            if (candidate && candidate.LevelInfo && candidate.LevelInfo.VisibleOnMap)
            {
                levels.Add(candidate);
            }
        }
        Vector3 cursor = screen.Micro.mapDefaultCursor.position;
        return TryFindContaining(levels, _ => cursor, out level, out _);
    }

    public static bool IsAllowed(CConUiMapLevel level)
    {
        return MapPlusSettings.TeleportMode switch
        {
            TeleportMode.Anywhere => true,
            TeleportMode.DiscoveredRooms => level.IsVisible(),
            _ => false
        };
    }

    public static ConCheckPointId ResolveDestination(CConUiMapLevel level, Vector3 reference, CConUiMapRoot root, out bool fromMarker)
    {
        HashSet<ConLevelId> ids = new() { level.LevelInfo.Id };
        foreach (ConLevelId combined in level.CombinedLevels)
        {
            ids.Add(combined);
        }

        bool strict = true;
        ConCheckPointId best = default;
        float bestDistance = float.MaxValue;
        Scan();
        if (!best.IsValid() && MapPlusSettings.TeleportMode == TeleportMode.Anywhere)
        {
            strict = false;
            Scan();
        }

        fromMarker = !best.IsValid();
        return fromMarker ? ConCheckPointId.GetMarkerCheckPointId(level.LevelInfo.Id) : best;

        void Scan()
        {
            foreach (CConUiMapTransition transition in level.transitions)
            {
                if (!transition)
                {
                    continue;
                }
                ConLevelTransitionId link = transition.Id;
                if (IsCandidate(link.checkPoint1, link) && (!strict || IsUsable(transition, DirectionX.Left, root)))
                {
                    Offer(link.checkPoint1, transition.RectTransform.TransformPoint(transition.GetSidePos(DirectionX.Left)));
                }
                if (IsCandidate(link.checkPoint2, link) && (!strict || IsUsable(transition, DirectionX.Right, root)))
                {
                    Offer(link.checkPoint2, transition.RectTransform.TransformPoint(transition.GetSidePos(DirectionX.Right)));
                }
            }

            foreach (ConLevelId id in ids)
            {
                if (!id.TryGetInfo(out SConLevelInfo info) || info.TransitionsTo == null)
                {
                    continue;
                }
                foreach (SConLevelInfo.TransitionInfo transition in info.TransitionsTo)
                {
                    ConLevelTransitionId link = transition.id;
                    foreach (ConCheckPointId checkPoint in new[] { link.checkPoint1, link.checkPoint2 })
                    {
                        if (IsCandidate(checkPoint, link) && checkPoint.TryExtractLevelId(out ConLevelId owner) && owner == info.Id)
                        {
                            Offer(checkPoint, InfoWorld(level, info, transition.position));
                        }
                    }
                }
            }
        }

        bool IsCandidate(ConCheckPointId checkPoint, ConLevelTransitionId link)
        {
            if (!checkPoint.IsValid() || checkPoint.IsMarkerCheckPoint || !checkPoint.TryExtractLevelId(out ConLevelId owner) || !ids.Contains(owner))
            {
                return false;
            }
            ConCheckPointId other = checkPoint == link.checkPoint1 ? link.checkPoint2 : link.checkPoint1;
            bool sameLevel = other.IsValid() && other.TryExtractLevelId(out ConLevelId otherOwner) && ids.Contains(otherOwner);
            return !sameLevel || !IsOutside(other) || IsOutside(checkPoint);
        }

        void Offer(ConCheckPointId checkPoint, Vector3 world)
        {
            float distance = (world - reference).sqrMagnitude;
            if (distance < bestDistance || (Mathf.Approximately(distance, bestDistance) && IsOutside(checkPoint)))
            {
                bestDistance = distance;
                best = checkPoint;
            }
        }
    }

    private static bool IsOutside(ConCheckPointId checkPoint)
    {
        return checkPoint.StringValue.Contains("Outside");
    }

    private static Vector3 InfoWorld(CConUiMapLevel level, SConLevelInfo info, Vector2 position)
    {
        Rect bounds = info.MapBounds;
        Rect region = info.MapRegion;
        Vector2 inset = new(2f / Mathf.Max(bounds.width, 0.0001f), 2f / Mathf.Max(bounds.height, 0.0001f));
        Vector2 normalized = new(Mathf.Lerp(inset.x, 1f - inset.x, position.x), Mathf.Lerp(inset.y, 1f - inset.y, position.y));
        Vector2 uv = region.min + Vector2.Scale(normalized, region.size);
        RectTransform rectTransform = level.RectTransform;
        Rect rect = rectTransform.rect;
        return rectTransform.TransformPoint(new Vector3(rect.xMin + uv.x * rect.width, rect.yMin + uv.y * rect.height, 0f));
    }

    private static bool IsUsable(CConUiMapTransition transition, DirectionX side, CConUiMapRoot root)
    {
        if (!transition.gameObject.activeSelf || transition.linkVisibility == ConLevelTransitionId.DiscoveryState.Hidden)
        {
            return false;
        }
        if (transition.Img && transition.Img.sprite && transition.Img.sprite == root.config.sprTransitionLineOneWay)
        {
            return false;
        }
        if (MapPlusSettings.TeleportMode == TeleportMode.Anywhere)
        {
            return true;
        }
        ConLevelTransitionId.DiscoveryState state = transition.linkVisibility;
        ConLevelTransitionId.DiscoveryState seen = side == DirectionX.Left ? ConLevelTransitionId.DiscoveryState.SeenLevel1 : ConLevelTransitionId.DiscoveryState.SeenLevel2;
        return state == ConLevelTransitionId.DiscoveryState.Discovered || state == seen;
    }

    private static bool TryFindContaining(HashSet<CConUiMapLevel> levels, System.Func<CConUiMapLevel, Vector3?> worldPoint, out CConUiMapLevel level, out Vector3 reference)
    {
        level = null!;
        reference = default;
        float bestArea = float.MaxValue;
        foreach (CConUiMapLevel candidate in levels)
        {
            Vector3? world = worldPoint(candidate);
            if (!world.HasValue)
            {
                continue;
            }
            RectTransform rect = candidate.RectTransform;
            Vector3 local = rect.InverseTransformPoint(world.Value);
            if (!rect.rect.Contains(new Vector2(local.x, local.y)))
            {
                continue;
            }
            float area = rect.rect.width * rect.rect.height;
            if (area < bestArea)
            {
                bestArea = area;
                level = candidate;
                reference = world.Value;
            }
        }
        return level != null;
    }

    private static Vector3? PointerWorld(CConUiMapLevel level, Vector2 screenPoint)
    {
        Canvas? canvas = level.GetComponentInParent<Canvas>();
        Camera? camera = canvas && canvas!.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.rootCanvas.worldCamera : null;
        return RectTransformUtility.ScreenPointToWorldPointInRectangle(level.RectTransform, screenPoint, camera, out Vector3 world) ? world : null;
    }
}
