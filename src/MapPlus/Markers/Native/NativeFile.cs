using System;
using Newtonsoft.Json;

namespace MapPlus.Markers.Native;

internal sealed class NativeFile
{
    [JsonProperty("format")]
    public int Format { get; set; }

    [JsonProperty("game")]
    public NativeGame Game { get; set; } = new();

    [JsonProperty("entries")]
    public NativeRecord[] Entries { get; set; } = Array.Empty<NativeRecord>();

    [JsonProperty("entities")]
    public NativeRecord[] Entities { get; set; } = Array.Empty<NativeRecord>();
}

internal sealed class NativeGame
{
    [JsonProperty("dataSize")]
    public long DataSize { get; set; }
}

internal sealed class NativeRecord
{
    [JsonProperty("levelId")]
    public string LevelId { get; set; } = string.Empty;

    [JsonProperty("persistenceId")]
    public string? PersistenceId { get; set; }

    [JsonProperty("category")]
    public string Category { get; set; } = string.Empty;

    [JsonProperty("kind")]
    public string Kind { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("x")]
    public float X { get; set; }

    [JsonProperty("y")]
    public float Y { get; set; }

    [JsonProperty("counts")]
    public bool Counts { get; set; }
}
