namespace LevelScanner;

internal static class Kinds
{
    public static readonly string[] CompletionCategoryNames = { "Undefined", "Chest", "?2", "Milkshake", "Collectable", "SecretWall", "ManualTrigger", "VisitedLevel", "LightStone" };

    static readonly Dictionary<string, string> Abilities = new()
    {
        ["BombClone"] = "PaintClone",
        ["Dash"] = "PaintDiveDash",
        ["DoubleJump"] = "SomersaultDoubleJump",
        ["Pogo"] = "PlungePogoJump",
        ["Slice"] = "PaintStroke",
        ["Stab"] = "PaintStab",
        ["WallDive"] = "WallDiveWallJump"
    };

    static readonly Dictionary<string, string> Items = new()
    {
        ["HeartPiece"] = "HeartPiece",
        ["PaintPiece"] = "PaintFlask",
        ["Eraser"] = "Eraser",
        ["Tear"] = "Tear",
        ["Glimmer"] = "Glimmer"
    };

    public static string CategoryName(int category) =>
        category > 0 && category < CompletionCategoryNames.Length ? CompletionCategoryNames[category] : "Undefined";

    public static bool CountsTowardsCompletion(string category) => category != "LightStone" && category != "Undefined";

    public static string FromCategory(string category) => category switch
    {
        "Chest" => "Glimmer",
        "LightStone" => "Lightstone",
        "SecretWall" => "SecretWall",
        "Milkshake" => "Milkshake",
        _ => "Misc"
    };

    public static string FromCollectable(string assetName)
    {
        const string ability = "unlock_Ability_";
        const string item = "item_";
        const string inspiration = "inspDrawing_";
        if (assetName.StartsWith(inspiration, StringComparison.Ordinal))
        {
            return "Inspiration";
        }
        if (assetName.StartsWith(ability, StringComparison.Ordinal))
        {
            return Abilities.GetValueOrDefault(assetName[ability.Length..], "Misc");
        }
        if (assetName.StartsWith(item, StringComparison.Ordinal))
        {
            return Items.GetValueOrDefault(assetName[item.Length..], "Misc");
        }
        return "Misc";
    }

    public static bool IsLockController(string className) =>
        className == "CConPressurePlatePuzzle" || className == "CConLeverEntity_Rotation" || className.StartsWith("CConWorldEvent", StringComparison.Ordinal);

    public static string? EntityKind(string className) => className switch
    {
        "CConLeverEntity_Rotation" => "Lever",
        "CConDoorEntity_Tween" or "CConDoorEntity_Animator" or "CConDoor_Animator" => "LockedDoor",
        "CConElevatorBehaviour" => "Elevator",
        "CConInteractable_Dialogue" => "NPC",
        "CConMeditationPointEntity" => "Shrine",
        _ => null
    };

    public static string RefineDialogueKind(string name, string hierarchy)
    {
        string text = name + "/" + hierarchy;
        if (text.Contains("shop", StringComparison.OrdinalIgnoreCase) || text.Contains("merchant", StringComparison.OrdinalIgnoreCase) || text.Contains("vendor", StringComparison.OrdinalIgnoreCase))
        {
            return "Merchant";
        }
        return "NPC";
    }
}
