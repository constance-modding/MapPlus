using System;
using ConstanceKit;
using MapPlus.Markers;

namespace MapPlus;

[ModSettings(MapPlusPlugin.Plugin.Guid)]
public static class MapPlusSettings
{
    [Setting(ModStrings.CategoryMarkers, ModStrings.ShowMarkers)]
    public static bool ShowMarkers { get; set; } = true;

    [Setting(ModStrings.CategoryMarkers, ModStrings.MarkerSource)]
    public static MarkerSource MarkerSource { get; set; } = MarkerSource.Native;

    [Setting(ModStrings.CategoryMarkers, ModStrings.CollectedDisplay)]
    public static CollectedDisplay CollectedDisplay { get; set; } = CollectedDisplay.Hide;

    [Setting(ModStrings.CategoryMarkers, ModStrings.ShowCounters)]
    public static bool ShowCounters { get; set; } = true;

    [Setting(ModStrings.CategoryMarkers, ModStrings.MarkerVisibility)]
    public static MarkerVisibility MarkerVisibility { get; set; } = MarkerVisibility.DiscoveredRooms;

    [Setting(ModStrings.CategoryMarkers, ModStrings.MarkerScale)]
    [Slider(0.5, 2.0, 0.25)]
    public static float MarkerScale { get; set; } = 1f;

    [Setting(ModStrings.CategoryMarkers, ModStrings.RepositionVanillaIcons)]
    public static bool RepositionVanillaIcons { get; set; } = true;

    [Setting(ModStrings.CategoryGroups, ModStrings.VisibleGroups)]
    [ToggleGrid(Columns = 2)]
    public static MarkerGroups VisibleGroups { get; set; } = MarkerGroups.All;

    [Setting(ModStrings.CategoryTeleport, ModStrings.TeleportMode)]
    public static TeleportMode TeleportMode { get; set; } = TeleportMode.DiscoveredRooms;

    [Setting(ModStrings.CategoryExplorer, ModStrings.ExplorerEnabled)]
    public static bool Explorer { get; set; } = false;

    [Setting(ModStrings.CategoryDeveloper, ModStrings.DumpMapLayout)]
    public static bool DumpMapLayout { get; set; } = false;

    public static bool IsGroupEnabled(MarkerGroup group)
    {
        return (VisibleGroups & (MarkerGroups)(1 << (int)group)) != 0;
    }
}

[Flags]
public enum MarkerGroups
{
    None = 0,

    [EnumValue(ModStrings.GroupPointsOfInterest)]
    [EnumIcon("boss")]
    PointsOfInterest = 1 << 0,

    [EnumValue(ModStrings.GroupCollectibles)]
    [EnumIcon("heart-piece")]
    Collectibles = 1 << 1,

    [EnumValue(ModStrings.GroupKeyItems)]
    [EnumIcon("key-item")]
    KeyItems = 1 << 2,

    [EnumValue(ModStrings.GroupBrushTechniques)]
    [EnumIcon("brush-technique")]
    BrushTechniques = 1 << 3,

    [EnumValue(ModStrings.GroupInspirations)]
    [EnumIcon("inspiration")]
    Inspirations = 1 << 4,

    [EnumValue(ModStrings.GroupQuestItems)]
    [EnumIcon("quest-item")]
    QuestItems = 1 << 5,

    [EnumValue(ModStrings.GroupFavours)]
    [EnumIcon("favour")]
    Favours = 1 << 6,

    [EnumValue(ModStrings.GroupTraversal)]
    [EnumIcon("hidden-path")]
    Traversal = 1 << 7,

    [EnumValue(ModStrings.GroupMisc)]
    [EnumIcon("misc")]
    Misc = 1 << 8,

    All = (1 << 9) - 1
}

public enum MarkerSource
{
    [EnumValue(ModStrings.EnumCommunity)]
    Community,

    [EnumValue(ModStrings.EnumNative)]
    Native,

    [EnumValue(ModStrings.EnumNativePlusCommunity)]
    NativePlusCommunity
}

public enum CollectedDisplay
{
    [EnumValue(ModStrings.EnumHide)]
    Hide,

    [EnumValue(ModStrings.EnumDim)]
    Dim,

    [EnumValue(ModStrings.EnumShow)]
    Show
}

public enum MarkerVisibility
{
    [EnumValue(ModStrings.EnumDiscoveredRooms)]
    DiscoveredRooms,

    [EnumValue(ModStrings.EnumEverywhere)]
    Everywhere
}

public enum TeleportMode
{
    [EnumValue(ModStrings.EnumOff)]
    Off,

    [EnumValue(ModStrings.EnumDiscoveredRooms)]
    DiscoveredRooms,

    [EnumValue(ModStrings.EnumAnywhere)]
    Anywhere
}
