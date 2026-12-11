using System.Numerics;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace LevelScanner;

internal sealed class LevelInfo
{
    public string Id = "";
    public string ScenePath = "";
    public float[] Rect = new float[4];
    public float[] MapBounds = new float[4];
    public float[] MapRegion = new float[4];
    public string? MapLevelId;
    public List<(string id, int category)> Entries = new();
    public List<Vector2> TransitionPoints = new();

    public Vector2 FromNormalized(float nx, float ny)
    {
        float bx = MapBounds[0], by = MapBounds[1], bw = MapBounds[2], bh = MapBounds[3];
        if (bw * bw + bh * bh <= 3f)
        {
            bx = Rect[0]; by = Rect[1]; bw = Rect[2]; bh = Rect[3];
        }
        else
        {
            bx += Rect[0]; by += Rect[1];
        }
        return new Vector2(bx + nx * bw, by + ny * bh);
    }

    public Vector2 CalcMapPos(float worldX, float worldY)
    {
        float bx = MapBounds[0], by = MapBounds[1], bw = MapBounds[2], bh = MapBounds[3];
        if (bw * bw + bh * bh <= 3f)
        {
            bx = Rect[0]; by = Rect[1]; bw = Rect[2]; bh = Rect[3];
        }
        else
        {
            bx += Rect[0]; by += Rect[1];
        }
        float nx = (worldX - bx) / bw, ny = (worldY - by) / bh;
        float vx = 2f / bw, vy = 2f / bh;
        float ax = vx + (1 - vx - vx) * nx, ay = vy + (1 - vy - vy) * ny;
        return new Vector2(MapRegion[0] + ax * MapRegion[2], MapRegion[1] + ay * MapRegion[3]);
    }
}

internal static class LevelInfoReader
{
    public const string CoreBundle = "core-common_assets_all.bundle";

    public static Dictionary<string, LevelInfo> Read(BundleSet bundles)
    {
        Dictionary<string, LevelInfo> levels = new();
        foreach (AssetsFileInstance inst in bundles.SerializedFiles(CoreBundle))
        {
            foreach (AssetFileInfo asset in inst.file.GetAssetsOfType(AssetClassID.MonoBehaviour))
            {
                AssetTypeValueField field = bundles.Field(inst, asset);
                if (bundles.ScriptName(inst, field) != "SConLevelInfo")
                {
                    continue;
                }
                LevelInfo level = new()
                {
                    Id = field["id"]["stringValue"].AsString,
                    ScenePath = field["scenePath"].AsString,
                    Rect = ReadRect(field["rect"]),
                    MapBounds = ReadRect(field["mapBounds"]),
                    MapRegion = ReadRect(field["mapRegion"])
                };
                foreach (string listName in new[] { "completionEntriesGenerated", "completionEntriesManual" })
                {
                    foreach (AssetTypeValueField entry in field[listName]["Array"].Children)
                    {
                        level.Entries.Add((entry["persistenceId"]["stringValue"].AsString, entry["category"].AsInt));
                    }
                }
                foreach (AssetTypeValueField t in field["transitionsTo"]["Array"].Children)
                {
                    float px = t["position"]["x"].AsFloat, py = t["position"]["y"].AsFloat;
                    level.TransitionPoints.Add(level.FromNormalized(px, py));
                    float ex = px, ey = py;
                    switch (t["direction"].AsInt)
                    {
                        case 1: ex = 1; break;
                        case 3: ex = 0; break;
                        case 2: ey = 1; break;
                        case 4: ey = 0; break;
                        default: continue;
                    }
                    level.TransitionPoints.Add(level.FromNormalized(ex, ey));
                }
                var combined = bundles.Resolve(inst, field["mapCombineWithLevel"]);
                if (combined != null)
                {
                    level.MapLevelId = bundles.Field(combined.Value.inst, combined.Value.info)["id"]["stringValue"].AsString;
                }
                levels[level.Id] = level;
            }
        }
        return levels;
    }

    static float[] ReadRect(AssetTypeValueField r) => new[] { r["x"].AsFloat, r["y"].AsFloat, r["width"].AsFloat, r["height"].AsFloat };
}
