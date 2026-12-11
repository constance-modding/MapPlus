using LevelScanner;

namespace LevelScanner.Tests;

public class NativeContentTests
{
    static NativeContent Sample() => new()
    {
        Generated = "2026-01-01T00:00:00.0000000Z",
        Game = new GameFingerprint { DataSize = 6313424, DataModifiedUtc = "2026-11-28T13:25:22.0000000Z" },
        Entries =
        {
            new NativeEntry { LevelId = "Prod_A07", PersistenceId = "ps_item_HeartPiece", Category = "Collectable", Kind = "HeartPiece", Name = "item_HeartPiece", X = 12.5f, Y = -3f, Counts = true },
            new NativeEntry { LevelId = "Prod_A12", PersistenceId = "ps_wall", Category = "SecretWall", Kind = "SecretWall", Name = "wall", X = 1f, Y = 2f, Counts = true, Bounds = new[] { 0f, 1f, 2f, 3f } }
        },
        Entities =
        {
            new NativeEntity { LevelId = "Prod_A07", Kind = "Lever", Name = "lever", X = 4f, Y = 5f, PersistenceId = "ps_lever" },
            new NativeEntity { LevelId = "Prod_A07", Kind = "Shrine", Name = "shrine", X = 6f, Y = 7f }
        }
    };

    [Fact]
    public void Json_RoundTrips()
    {
        NativeContent? back = NativeContent.FromJson(Sample().ToJson());

        Assert.NotNull(back);
        Assert.Equal(1, back!.Format);
        Assert.Equal(6313424, back.Game.DataSize);
        Assert.Equal(2, back.Entries.Count);
        Assert.Equal("HeartPiece", back.Entries[0].Kind);
        Assert.Equal(12.5f, back.Entries[0].X);
        Assert.Equal(new[] { 0f, 1f, 2f, 3f }, back.Entries[1].Bounds);
        Assert.Equal("ps_lever", back.Entities[0].PersistenceId);
        Assert.Null(back.Entities[1].PersistenceId);
    }

    [Fact]
    public void Json_UsesCamelCaseAndOmitsNulls()
    {
        string json = Sample().ToJson();

        Assert.Contains("\"persistenceId\":\"ps_item_HeartPiece\"", json);
        Assert.Contains("\"levelId\":\"Prod_A07\"", json);
        Assert.DoesNotContain("\"PersistenceId\"", json);
        Assert.DoesNotContain("\"persistenceId\":null", json);
        Assert.DoesNotContain("\"bounds\":null", json);
    }

    [Fact]
    public void LevelInfo_CalcMapPos_InsetsTheBoundsAndAppliesTheRegion()
    {
        LevelInfo level = new()
        {
            Rect = new[] { 100f, 200f, 50f, 40f },
            MapBounds = new float[4],
            MapRegion = new[] { 0.5f, 0f, 0.5f, 1f }
        };

        System.Numerics.Vector2 minCorner = level.CalcMapPos(100f, 200f);
        System.Numerics.Vector2 center = level.CalcMapPos(125f, 220f);

        Assert.Equal(0.5f + 0.5f * (2f / 50f), minCorner.X, 3);
        Assert.Equal(2f / 40f, minCorner.Y, 3);
        Assert.Equal(0.75f, center.X, 3);
        Assert.Equal(0.5f, center.Y, 3);
    }
}
