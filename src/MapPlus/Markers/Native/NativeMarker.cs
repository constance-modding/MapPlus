using UnityEngine;

namespace MapPlus.Markers.Native;

internal sealed class NativeMarker
{
    public NativeMarker(NativeRecord record, MarkerCategory category, bool isEntity)
    {
        Record = record;
        Category = category;
        IsEntity = isEntity;
        Spawn = NativeCoverage.IsSpawned(category, isEntity);
    }

    public NativeRecord Record { get; }

    public MarkerCategory Category { get; }

    public bool IsEntity { get; }

    public bool Spawn { get; }

    public string? PersistenceId => Record.PersistenceId;

    public Vector2 World => new(Record.X, Record.Y);
}
