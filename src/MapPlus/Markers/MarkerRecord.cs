using Newtonsoft.Json;

namespace MapPlus.Markers;

internal sealed class MarkerRecord
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("category")]
    public string Category { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("level")]
    public string Level { get; set; } = string.Empty;

    [JsonProperty("u")]
    public float U { get; set; }

    [JsonProperty("v")]
    public float V { get; set; }

    [JsonProperty("outside")]
    public bool Outside { get; set; }

    public MarkerCategory ParsedCategory { get; set; }
}

internal sealed class MarkerFile
{
    [JsonProperty("markers")]
    public MarkerRecord[] Markers { get; set; } = System.Array.Empty<MarkerRecord>();
}
