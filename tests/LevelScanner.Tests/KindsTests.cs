using LevelScanner;

namespace LevelScanner.Tests;

public class KindsTests
{
    [Theory]
    [InlineData("item_HeartPiece", "HeartPiece")]
    [InlineData("item_PaintPiece", "PaintFlask")]
    [InlineData("item_Eraser", "Eraser")]
    [InlineData("item_Unknown", "Misc")]
    [InlineData("inspDrawing_Copycat", "Inspiration")]
    [InlineData("unlock_Ability_Dash", "PaintDiveDash")]
    [InlineData("unlock_Ability_WallDive", "WallDiveWallJump")]
    [InlineData("unlock_Ability_Nope", "Misc")]
    [InlineData("something_else", "Misc")]
    public void FromCollectable_MapsAssetNames(string asset, string expected)
    {
        Assert.Equal(expected, Kinds.FromCollectable(asset));
    }

    [Theory]
    [InlineData("Chest", "Glimmer")]
    [InlineData("LightStone", "Lightstone")]
    [InlineData("SecretWall", "SecretWall")]
    [InlineData("Milkshake", "Milkshake")]
    [InlineData("ManualTrigger", "Misc")]
    public void FromCategory_MapsCompletionCategories(string category, string expected)
    {
        Assert.Equal(expected, Kinds.FromCategory(category));
    }

    [Fact]
    public void CountsTowardsCompletion_ExcludesLightStonesAndUndefined()
    {
        Assert.True(Kinds.CountsTowardsCompletion("Chest"));
        Assert.True(Kinds.CountsTowardsCompletion("SecretWall"));
        Assert.False(Kinds.CountsTowardsCompletion("LightStone"));
        Assert.False(Kinds.CountsTowardsCompletion("Undefined"));
    }

    [Theory]
    [InlineData(1, "Chest")]
    [InlineData(8, "LightStone")]
    [InlineData(0, "Undefined")]
    [InlineData(99, "Undefined")]
    public void CategoryName_MapsGameEnumValues(int value, string expected)
    {
        Assert.Equal(expected, Kinds.CategoryName(value));
    }

    [Theory]
    [InlineData("CConLeverEntity_Rotation", "Lever")]
    [InlineData("CConDoor_Animator", "LockedDoor")]
    [InlineData("CConElevatorBehaviour", "Elevator")]
    [InlineData("CConMeditationPointEntity", "Shrine")]
    [InlineData("CConInteractable_Dialogue", "NPC")]
    [InlineData("CConChestEntity", null)]
    public void EntityKind_MapsClassNames(string className, string? expected)
    {
        Assert.Equal(expected, Kinds.EntityKind(className));
    }

    [Theory]
    [InlineData("CConLeverEntity_Rotation", true)]
    [InlineData("CConPressurePlatePuzzle", true)]
    [InlineData("CConArenaEvent_Boss", false)]
    [InlineData("CConArenaEvent_Feedback", false)]
    public void IsLockController_ExcludesArenaEvents(string className, bool expected)
    {
        Assert.Equal(expected, Kinds.IsLockController(className));
    }

    [Theory]
    [InlineData("pre_ent_ShopKeeper1", "ShopEnv/pre_ent_ShopKeeper1", "Merchant")]
    [InlineData("ent_Frida", "Events/ent_Frida", "NPC")]
    public void RefineDialogueKind_DetectsMerchants(string name, string hierarchy, string expected)
    {
        Assert.Equal(expected, Kinds.RefineDialogueKind(name, hierarchy));
    }
}
