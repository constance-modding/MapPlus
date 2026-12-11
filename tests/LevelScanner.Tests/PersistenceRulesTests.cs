using LevelScanner;

namespace LevelScanner.Tests;

public class PersistenceRulesTests
{
    [Fact]
    public void ForAsset_PrefixesAssetName()
    {
        Assert.Equal("ps_item_HeartPiece", PersistenceRules.ForAsset("item_HeartPiece"));
    }

    [Fact]
    public void Milkshake_UsesLevelId()
    {
        Assert.Equal("ps_MilkShake_Prod_A07", PersistenceRules.Milkshake("Prod_A07"));
    }

    [Theory]
    [InlineData("CConPersistable", true)]
    [InlineData("CConPersistable_KillEntity", true)]
    [InlineData("CConPersistable_Event", true)]
    [InlineData("CConChestEntity", false)]
    public void IsPersistableClass_MatchesSubclassesByPrefix(string className, bool expected)
    {
        Assert.Equal(expected, PersistenceRules.IsPersistableClass(className));
    }
}
