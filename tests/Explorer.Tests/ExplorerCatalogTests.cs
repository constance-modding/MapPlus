using MapPlus.Explorer;

namespace Explorer.Tests;

public class ExplorerCatalogTests
{
    [Theory]
    [InlineData(true, false, true, false)]
    [InlineData(false, false, true, true)]
    [InlineData(true, true, false, true)]
    [InlineData(true, false, false, true)]
    public void OffMapFilter(bool visible, bool combined, bool hasMapLevel, bool expected)
    {
        Assert.Equal(expected, ExplorerCatalog.IsOffMap(visible, combined, hasMapLevel));
    }

    [Theory]
    [InlineData("Prod_Flashback_Cinematic")]
    [InlineData("Prod_Flashback_IntroCutscene")]
    [InlineData("Prod_Flashback_Credits")]
    [InlineData("Prod_Void_Glimpse")]
    public void DangerousLevels(string id)
    {
        Assert.Equal(ExplorerRisk.Dangerous, ExplorerCatalog.Get(id).Risk);
    }

    [Fact]
    public void UnknownLevelDefaultsToCaution()
    {
        ExplorerLevelMeta meta = ExplorerCatalog.Get("Prod_Z99");
        Assert.Equal(ExplorerRisk.Caution, meta.Risk);
        Assert.Equal(ExplorerKind.Unknown, meta.Kind);
        Assert.False(ExplorerCatalog.TryGet("Prod_Z99", out _));
    }

    [Fact]
    public void TableHasUniqueIdsAndNoEmDash()
    {
        Assert.Equal(ExplorerCatalog.All.Count, ExplorerCatalog.All.Select(m => m.Id).Distinct().Count());
        foreach (ExplorerLevelMeta meta in ExplorerCatalog.All)
        {
            Assert.DoesNotContain((char)0x2014, meta.NameFr + meta.NameEn + meta.NoteFr + meta.NoteEn);
        }
    }

    [Fact]
    public void ExplicitCheckpointWins()
    {
        Assert.Equal("cp_Prod_C93_LeftInside", ExplorerCatalog.PickCheckpoint("Prod_C93", new[] { "cp_Prod_C93_ExitLeft" }));
    }

    [Fact]
    public void OwnedCheckpointPreferredOverExit()
    {
        string[] owned = { "cp_Prod_C90_ExitSomething", "cp_Prod_C90_aaaa" };
        Assert.Equal("cp_Prod_C90_aaaa", ExplorerCatalog.PickCheckpoint("Prod_C90", owned));
    }

    [Fact]
    public void FlashbackFallsBackToConventionalCheckpoint()
    {
        Assert.Equal("cp_Prod_Flashback_New_Checkpoint", ExplorerCatalog.PickCheckpoint("Prod_Flashback_New", Array.Empty<string>()));
        Assert.Null(ExplorerCatalog.PickCheckpoint("Prod_Z99", Array.Empty<string>()));
    }

    [Fact]
    public void OrderPutsUnknownLast()
    {
        Assert.True(ExplorerCatalog.Order("Prod_Flashback_Violin") < ExplorerCatalog.Order("Prod_Z99"));
    }
}
