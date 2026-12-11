using System.Text.Json;
using System.Text.Json.Serialization;

namespace LevelScanner;

internal sealed class NativeContent
{
    public int Format { get; set; } = 1;

    public string Generated { get; set; } = "";

    public GameFingerprint Game { get; set; } = new();

    public List<NativeEntry> Entries { get; set; } = new();

    public List<NativeEntity> Entities { get; set; } = new();

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    public static NativeContent? FromJson(string json) => JsonSerializer.Deserialize<NativeContent>(json, JsonOptions);
}

internal sealed class GameFingerprint
{
    public long DataSize { get; set; }

    public string DataModifiedUtc { get; set; } = "";
}

internal sealed class NativeEntry
{
    public string LevelId { get; set; } = "";

    public string PersistenceId { get; set; } = "";

    public string Category { get; set; } = "";

    public string Kind { get; set; } = "";

    public string Name { get; set; } = "";

    public float X { get; set; }

    public float Y { get; set; }

    public bool Counts { get; set; }

    public float[]? Bounds { get; set; }
}

internal sealed class NativeEntity
{
    public string LevelId { get; set; } = "";

    public string Kind { get; set; } = "";

    public string Name { get; set; } = "";

    public float X { get; set; }

    public float Y { get; set; }

    public string? PersistenceId { get; set; }
}
