using MapDataBuilder;

namespace MapDataBuilder.Tests;

public class BuilderTests
{
    private static readonly LevelRect[] Levels =
    {
        new("A01", 0, 0, 100, 50, new[] { "Shrine" }),
        new("A02", 120, 0, 100, 50, new[] { "Boss" }),
        new("A03", 0, 70, 100, 50, Array.Empty<string>())
    };

    [Fact]
    public void Similarity_FlipsY()
    {
        Similarity t = new(2, 10, 100);
        (double x, double y) = t.Apply(5, 20);
        Assert.Equal(20, x);
        Assert.Equal(60, y);
    }

    [Theory]
    [InlineData("Paint Dive (Dash)", "PaintDiveDash")]
    [InlineData("Architect's Blueprint", "ArchitectsBlueprint")]
    [InlineData("Misc.", "Misc")]
    [InlineData("Spin, Spin, Spin", "SpinSpinSpin")]
    public void CategoryKeys_Normalize(string title, string expected)
    {
        Assert.Equal(expected, CategoryKeys.FromTitle(title));
    }

    [Fact]
    public void Assign_InsideUsesNormalizedCoordinates()
    {
        var result = Assigner.Assign(Levels, 25, 10);
        Assert.Equal("A01", result.Level.Id);
        Assert.Equal(0.25, result.U, 6);
        Assert.Equal(0.2, result.V, 6);
        Assert.False(result.Outside);
    }

    [Fact]
    public void Assign_OutsideKeepsExactOffsetFromNearestLevel()
    {
        var result = Assigner.Assign(Levels, 110, 25);
        Assert.True(result.Outside);
        Assert.Equal("A01", result.Level.Id);
        Assert.Equal(1.1, result.U, 6);
    }

    [Fact]
    public void BossAnchor_UsesBossFlag()
    {
        LevelRect level = new("B01", 0, 0, 10, 10, Array.Empty<string>(), true);
        Assert.True(level.HasAnchor("Boss"));
        Assert.False(level.HasAnchor("Shrine"));
    }

    [Fact]
    public void Fit_RecoversKnownTransform()
    {
        Similarity truth = new(0.01, 5, 60);
        Dictionary<string, string> catalog = new() { ["map-1"] = "Shrine", ["map-2"] = "Boss", ["map-3"] = "Glimmer" };
        List<SiteMarker> markers = new();
        (string cat, double x, double y)[] local =
        {
            ("map-1", 50, 25), ("map-1", 10, 5), ("map-2", 170, 25), ("map-2", 130, 10), ("map-3", 60, 90), ("map-3", 5, 110)
        };
        int id = 0;
        foreach ((string cat, double lx, double ly) in local)
        {
            double sx = (lx - truth.Tx) / truth.Scale;
            double sy = (truth.Ty - ly) / truth.Scale;
            markers.Add(new SiteMarker(id++, cat, "t", sx, sy));
        }

        FitResult fit = Fitter.Fit(markers, Levels, catalog, coarseSteps: 10);
        Assert.Equal(fit.AnchorTotal, fit.AnchorHits);
        Assert.Equal(markers.Count, fit.Inside);
    }
}

public class PluginEnumTests
{
    [Fact]
    public void EveryLeafCategoryHasAnEnumMember()
    {
        string root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "MapPlus.slnx")))
        {
            root = Path.GetDirectoryName(root)!;
        }
        string source = File.ReadAllText(Path.Combine(root, "src", "MapPlus", "Markers", "MarkerCategory.cs"));
        IReadOnlyList<SiteCategory> categories = SiteData.ReadCategories(Path.Combine(root, "data", "categories.json"));
        foreach (string key in CategoryKeys.BuildCatalog(categories).Values)
        {
            Assert.Matches("\\b" + key + "\\b", source);
        }
    }
}
