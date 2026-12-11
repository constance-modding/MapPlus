using System.Collections.Generic;

namespace MapPlus.Markers.Native;

internal static class NativeCoverage
{
    private static readonly HashSet<MarkerCategory> Covered = new()
    {
        MarkerCategory.HeartPiece,
        MarkerCategory.PaintFlask,
        MarkerCategory.Eraser,
        MarkerCategory.Lightstone,
        MarkerCategory.Glimmer,
        MarkerCategory.Milkshake,
        MarkerCategory.SecretWall,
        MarkerCategory.Inspiration,
        MarkerCategory.Lever,
        MarkerCategory.LockedDoor,
        MarkerCategory.Elevator,
        MarkerCategory.Shrine,
        MarkerCategory.Merchant,
        MarkerCategory.NPC,
        MarkerCategory.PaintClone,
        MarkerCategory.PaintDiveDash,
        MarkerCategory.SomersaultDoubleJump,
        MarkerCategory.PlungePogoJump,
        MarkerCategory.PaintStroke,
        MarkerCategory.PaintStab,
        MarkerCategory.WallDiveWallJump
    };

    private static readonly HashSet<MarkerCategory> TargetOnly = new()
    {
        MarkerCategory.Elevator,
        MarkerCategory.Shrine,
        MarkerCategory.Merchant,
        MarkerCategory.NPC
    };

    public static bool Covers(MarkerCategory category)
    {
        return Covered.Contains(category) || CategoryCatalog.Get(category).Group == MarkerGroup.Inspirations;
    }

    public static bool IsSpawned(MarkerCategory category, bool isEntity)
    {
        if (category == MarkerCategory.Misc)
        {
            return false;
        }
        return !(isEntity && TargetOnly.Contains(category));
    }
}
