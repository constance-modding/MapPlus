using ConstanceKit;

namespace MapPlus;

public static class ModStrings
{
    public const string CategoryMarkers = "category.markers";
    public const string CategoryGroups = "category.groups";
    public const string CategoryTeleport = "category.teleport";
    public const string CategoryDeveloper = "category.developer";
    public const string CategoryExplorer = "category.explorer";

    public const string ShowMarkers = "setting.showMarkers";
    public const string MarkerVisibility = "setting.markerVisibility";
    public const string MarkerSource = "setting.markerSource";
    public const string CollectedDisplay = "setting.collectedDisplay";
    public const string ShowCounters = "setting.showCounters";
    public const string MarkerScale = "setting.markerScale";
    public const string RepositionVanillaIcons = "setting.repositionVanillaIcons";
    public const string VisibleGroups = "setting.visibleGroups";
    public const string GroupPointsOfInterest = "setting.group.pointsOfInterest";
    public const string GroupCollectibles = "setting.group.collectibles";
    public const string GroupKeyItems = "setting.group.keyItems";
    public const string GroupBrushTechniques = "setting.group.brushTechniques";
    public const string GroupInspirations = "setting.group.inspirations";
    public const string GroupQuestItems = "setting.group.questItems";
    public const string GroupFavours = "setting.group.favours";
    public const string GroupTraversal = "setting.group.traversal";
    public const string GroupMisc = "setting.group.misc";
    public const string TeleportMode = "setting.teleportMode";
    public const string DumpMapLayout = "setting.dumpMapLayout";
    public const string ExplorerEnabled = "setting.explorer";

    public const string EnumDiscoveredRooms = "enum.discoveredRooms";
    public const string EnumEverywhere = "enum.everywhere";
    public const string EnumOff = "enum.off";
    public const string EnumAnywhere = "enum.anywhere";
    public const string EnumCommunity = "enum.community";
    public const string EnumNative = "enum.native";
    public const string EnumNativePlusCommunity = "enum.nativePlusCommunity";
    public const string EnumHide = "enum.hide";
    public const string EnumDim = "enum.dim";
    public const string EnumShow = "enum.show";

    public const string CounterRoom = "counter.room";
    public const string CounterRoomComplete = "counter.roomComplete";
    public const string CounterBiome = "counter.biome";

    public const string TeleportNotDiscovered = "teleport.notDiscovered";
    public const string TeleportNoTarget = "teleport.noTarget";
    public const string TeleportBlocked = "teleport.blocked";
    public const string TeleportFailed = "teleport.failed";

    public static void Register(LangTable lang)
    {
        lang.Add(CategoryMarkers, "Marqueurs", "Markers");
        lang.Add(CategoryGroups, "Groupes de marqueurs", "Marker groups");
        lang.Add(CategoryTeleport, "Téléportation", "Teleport");
        lang.Add(CategoryDeveloper, "Développeur", "Developer");
        lang.Add(CategoryExplorer, "Explorateur", "Explorer");

        lang.Add(ShowMarkers, "Afficher les marqueurs", "Show markers");
        lang.Add(MarkerVisibility, "Visibilité des marqueurs", "Marker visibility");
        lang.Add(MarkerSource, "Source des marqueurs", "Marker source");
        lang.Add(CollectedDisplay, "Objets déjà obtenus", "Collected items");
        lang.Add(ShowCounters, "Afficher les compteurs d'objets", "Show item counters");
        lang.Add(MarkerScale, "Taille des marqueurs", "Marker scale");
        lang.Add(RepositionVanillaIcons, "Replacer les icônes du jeu", "Reposition vanilla icons");
        lang.Add(VisibleGroups, "Groupes visibles", "Visible groups");
        lang.Add(GroupPointsOfInterest, "Points d'intérêt", "Points of interest");
        lang.Add(GroupCollectibles, "Objets à collectionner", "Collectibles");
        lang.Add(GroupKeyItems, "Objets clés", "Key items");
        lang.Add(GroupBrushTechniques, "Techniques de pinceau", "Brush techniques");
        lang.Add(GroupInspirations, "Inspirations", "Inspirations");
        lang.Add(GroupQuestItems, "Objets de quête", "Quest items");
        lang.Add(GroupFavours, "Services", "Favours");
        lang.Add(GroupTraversal, "Traversée", "Traversal");
        lang.Add(GroupMisc, "Divers", "Misc");
        lang.Add(TeleportMode, "Téléportation depuis la carte", "Teleport from the map");
        lang.Add(ExplorerEnabled, "Explorateur de niveaux hors carte (curiosité, peut affecter la sauvegarde)", "Off-map level explorer (curiosity only, may affect your save)");
        lang.Add(DumpMapLayout, "Dév : exporter la disposition de la carte", "Developer: dump map layout");

        lang.Add(EnumDiscoveredRooms, "salles découvertes", "discovered rooms");
        lang.Add(EnumEverywhere, "partout", "everywhere");
        lang.Add(EnumOff, "désactivée", "off");
        lang.Add(EnumAnywhere, "n'importe où", "anywhere");
        lang.Add(EnumCommunity, "communauté", "community");
        lang.Add(EnumNative, "natif (contenu du jeu)", "native (game content)");
        lang.Add(EnumNativePlusCommunity, "natif + communauté", "native + community");
        lang.Add(EnumHide, "masqués", "hidden");
        lang.Add(EnumDim, "atténués", "dimmed");
        lang.Add(EnumShow, "affichés", "shown");

        lang.Add(CounterRoom, "Objets de la salle : {0}/{1}", "Room items: {0}/{1}");
        lang.Add(CounterRoomComplete, "Objets de la salle : {0}/{1} (complet)", "Room items: {0}/{1} (complete)");
        lang.Add(CounterBiome, "{0}/{1} objets", "{0}/{1} items");

        lang.Add(TeleportNotDiscovered, "Cette salle n'est pas encore découverte.", "This room is not discovered yet.");
        lang.Add(TeleportNoTarget, "Aucune salle à cet endroit.", "No room at this position.");
        lang.Add(TeleportBlocked, "Téléportation impossible pour le moment.", "Teleport is not possible right now.");
        lang.Add(TeleportFailed, "Destination introuvable pour cette salle.", "No destination found for this room.");

        Explorer.ExplorerStrings.Register(lang);
    }
}
