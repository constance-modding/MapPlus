using System.Collections.Generic;
using Constance;

namespace MapPlus.Markers;

internal sealed class CategoryInfo
{
    public CategoryInfo(MarkerGroup group, string svgName, ConMapIcon? mapIcon)
    {
        Group = group;
        SvgName = svgName;
        MapIcon = mapIcon;
    }

    public MarkerGroup Group { get; }

    public string SvgName { get; }

    public ConMapIcon? MapIcon { get; }
}

internal static class CategoryCatalog
{
    private static readonly Dictionary<MarkerCategory, CategoryInfo> Infos = new()
    {
        [MarkerCategory.Boss] = new(MarkerGroup.PointsOfInterest, "boss", ConMapIcon.Boss),
        [MarkerCategory.CombatChallenge] = new(MarkerGroup.PointsOfInterest, "combat-challenge", null),
        [MarkerCategory.Elevator] = new(MarkerGroup.PointsOfInterest, "elevator", ConMapIcon.Elevator),
        [MarkerCategory.FinalBoss] = new(MarkerGroup.PointsOfInterest, "final-boss", null),
        [MarkerCategory.LockedDoor] = new(MarkerGroup.PointsOfInterest, "locked-door", null),
        [MarkerCategory.Merchant] = new(MarkerGroup.PointsOfInterest, "merchant", ConMapIcon.Merchant),
        [MarkerCategory.NPC] = new(MarkerGroup.PointsOfInterest, "npc", ConMapIcon.Npc),
        [MarkerCategory.Milkshake] = new(MarkerGroup.PointsOfInterest, "milkshake", ConMapIcon.Milkshake),
        [MarkerCategory.Objective] = new(MarkerGroup.PointsOfInterest, "objective", null),
        [MarkerCategory.Puzzle] = new(MarkerGroup.PointsOfInterest, "puzzle", null),
        [MarkerCategory.Shrine] = new(MarkerGroup.PointsOfInterest, "shrine", ConMapIcon.Shrine),
        [MarkerCategory.Void] = new(MarkerGroup.PointsOfInterest, "void", null),
        [MarkerCategory.Eraser] = new(MarkerGroup.Collectibles, "eraser", null),
        [MarkerCategory.Glimmer] = new(MarkerGroup.Collectibles, "glimmer", null),
        [MarkerCategory.HeartPiece] = new(MarkerGroup.Collectibles, "heart-piece", null),
        [MarkerCategory.Lightstone] = new(MarkerGroup.Collectibles, "lightstone", null),
        [MarkerCategory.PaintFlask] = new(MarkerGroup.Collectibles, "paint-flask", null),
        [MarkerCategory.Snapshot] = new(MarkerGroup.Collectibles, "snapshot", ConMapIcon.Snapshot),
        [MarkerCategory.SnapshotPack] = new(MarkerGroup.Collectibles, "snapshot", ConMapIcon.SnapshotMulti),
        [MarkerCategory.Tear] = new(MarkerGroup.Collectibles, "tear", null),
        [MarkerCategory.ArchitectsBlueprint] = new(MarkerGroup.KeyItems, "key-item", null),
        [MarkerCategory.Camera] = new(MarkerGroup.KeyItems, "key-item", null),
        [MarkerCategory.HealthVial] = new(MarkerGroup.KeyItems, "key-item", null),
        [MarkerCategory.Map] = new(MarkerGroup.KeyItems, "key-item", null),
        [MarkerCategory.MapIcons] = new(MarkerGroup.KeyItems, "key-item", null),
        [MarkerCategory.ThePaintbrush] = new(MarkerGroup.KeyItems, "key-item", null),
        [MarkerCategory.PaintDiveDash] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.PaintStab] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.PaintStroke] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.WallDiveWallJump] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.PaintClone] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.PlungePogoJump] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.SomersaultDoubleJump] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.VisageOfHope] = new(MarkerGroup.BrushTechniques, "brush-technique", null),
        [MarkerCategory.Copycat] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.DarkEmbrace] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.DarkRevival] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.ExtraBeat] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.Lifeline] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.MasterSpear] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.MilkshakeRemix] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.PaintConductor] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.PaintOverload] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.PotentPotion] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.PrecisionBrush] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.RippleEffect] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.SawJump] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.TaxRefund] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.WarriorPose] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.Whiplash] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.Cousin] = new(MarkerGroup.QuestItems, "quest-item", null),
        [MarkerCategory.Ghost] = new(MarkerGroup.QuestItems, "quest-item", null),
        [MarkerCategory.Lupin] = new(MarkerGroup.QuestItems, "quest-item", null),
        [MarkerCategory.PowerLine] = new(MarkerGroup.QuestItems, "quest-item", null),
        [MarkerCategory.UnstableBubble] = new(MarkerGroup.QuestItems, "quest-item", null),
        [MarkerCategory.FamilyBusiness] = new(MarkerGroup.Favours, "favour", null),
        [MarkerCategory.APhoneCallAway] = new(MarkerGroup.Favours, "favour", null),
        [MarkerCategory.BubbleTrouble] = new(MarkerGroup.Favours, "favour", null),
        [MarkerCategory.SpinSpinSpin] = new(MarkerGroup.Favours, "favour", null),
        [MarkerCategory.GhostlyWhispers] = new(MarkerGroup.Favours, "favour", null),
        [MarkerCategory.Pawprints] = new(MarkerGroup.Favours, "favour", null),
        [MarkerCategory.BreakableFloor] = new(MarkerGroup.Traversal, "breakable-floor", null),
        [MarkerCategory.BreakableWall] = new(MarkerGroup.Traversal, "breakable-wall", null),
        [MarkerCategory.CorruptionBarrier] = new(MarkerGroup.Traversal, "corruption-barrier", null),
        [MarkerCategory.DoubleJump] = new(MarkerGroup.Traversal, "double-jump", null),
        [MarkerCategory.HiddenPath] = new(MarkerGroup.Traversal, "hidden-path", null),
        [MarkerCategory.Lever] = new(MarkerGroup.Traversal, "lever", null),
        [MarkerCategory.PaintDiveGap] = new(MarkerGroup.Traversal, "paint-dive-gap", null),
        [MarkerCategory.PogoJump] = new(MarkerGroup.Traversal, "pogo-jump", null),
        [MarkerCategory.HookPoint] = new(MarkerGroup.Traversal, "hook-point", null),
        [MarkerCategory.WallJump] = new(MarkerGroup.Traversal, "wall-jump", null),
        [MarkerCategory.Achievement] = new(MarkerGroup.Misc, "achievement", null),
        [MarkerCategory.StartingLocation] = new(MarkerGroup.Misc, "starting-location", null),
        [MarkerCategory.Inspiration] = new(MarkerGroup.Inspirations, "inspiration", null),
        [MarkerCategory.SecretWall] = new(MarkerGroup.Collectibles, "hidden-path", null),
        [MarkerCategory.Misc] = new(MarkerGroup.Misc, "misc", null),
    };

    public static CategoryInfo Get(MarkerCategory category) => Infos[category];

    public static bool TryParse(string key, out MarkerCategory category)
    {
        return System.Enum.TryParse(key, out category) && Infos.ContainsKey(category);
    }
}
