using System.Numerics;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace LevelScanner;

internal sealed record SceneResult(string? LevelId, List<NativeEntry> Entries, List<NativeEntity> Entities, List<string> Dump);

internal sealed class SceneScanner
{
    const int TilemapClass = 1839735485;
    const int GridClass = 156049354;

    static readonly Dictionary<string, string> ProviderCategory = new()
    {
        ["CConChestEntity"] = "Chest",
        ["CConSecretWall"] = "SecretWall",
        ["CConCurrencyDepositEntity"] = "",
        ["CConInspirationTriggerBehaviour"] = "Collectable",
        ["CConUnlockAbilityCanvas"] = "Collectable",
        ["CConEntityDropBehaviour_TouchToCollect"] = "Collectable",
        ["CConEntityDropBehaviour_AutoCollect"] = "Collectable",
        ["CConEntityBehaviour_MilkshakeRemix"] = "Milkshake",
        ["CConCompletionEntryTrigger"] = "ManualTrigger"
    };

    record Tf(Vector3 Pos, Quaternion Rot, Vector3 Scale, long Father);

    readonly BundleSet bundles;
    readonly AssetsManager am;

    const float TransitionRadius = 30f;

    readonly Func<string, LevelInfo?> levelLookup;

    public SceneScanner(BundleSet bundles, Func<string, LevelInfo?> levelLookup)
    {
        this.levelLookup = levelLookup;
        this.bundles = bundles;
        am = bundles.Manager;
    }

    public Dictionary<string, int> Census { get; } = new();

    AssetsFileInstance? currentInst;

    public SceneResult Scan(AssetsFileInstance inst)
    {
        currentInst = inst;
        Dictionary<long, string> goName = new();
        Dictionary<long, bool> goActive = new();
        Dictionary<long, long> goTf = new();
        Dictionary<long, Tf> tfs = new();
        Dictionary<long, long> tfGo = new();
        Dictionary<long, Vector3> grids = new();
        List<(long go, AssetTypeValueField bf)> tilemapFields = new();

        foreach (AssetFileInfo a in inst.file.AssetInfos)
        {
            switch (a.TypeId)
            {
                case (int)AssetClassID.GameObject:
                {
                    AssetTypeValueField bf = am.GetBaseField(inst, a);
                    goName[a.PathId] = bf["m_Name"].AsString;
                    goActive[a.PathId] = bf["m_IsActive"].AsBool;
                    break;
                }
                case (int)AssetClassID.Transform:
                case (int)AssetClassID.RectTransform:
                {
                    AssetTypeValueField bf = am.GetBaseField(inst, a);
                    long go = bf["m_GameObject.m_PathID"].AsLong;
                    AssetTypeValueField p = bf["m_LocalPosition"], r = bf["m_LocalRotation"], s = bf["m_LocalScale"];
                    tfs[a.PathId] = new Tf(
                        new Vector3(p["x"].AsFloat, p["y"].AsFloat, p["z"].AsFloat),
                        new Quaternion(r["x"].AsFloat, r["y"].AsFloat, r["z"].AsFloat, r["w"].AsFloat),
                        new Vector3(s["x"].AsFloat, s["y"].AsFloat, s["z"].AsFloat),
                        bf["m_Father.m_PathID"].AsLong);
                    goTf[go] = a.PathId;
                    tfGo[a.PathId] = go;
                    break;
                }
                case GridClass:
                {
                    AssetTypeValueField bf = am.GetBaseField(inst, a);
                    AssetTypeValueField c = bf["m_CellSize"];
                    grids[bf["m_GameObject.m_PathID"].AsLong] = new Vector3(c["x"].AsFloat, c["y"].AsFloat, c["z"].AsFloat);
                    break;
                }
                case TilemapClass:
                {
                    AssetTypeValueField bf = am.GetBaseField(inst, a);
                    tilemapFields.Add((bf["m_GameObject.m_PathID"].AsLong, bf));
                    break;
                }
            }
        }

        Dictionary<long, (Vector3 cell, List<(int x, int y)> cells)> tilemaps = new();
        foreach (var (go, bf) in tilemapFields)
        {
            List<(int, int)> cells = new();
            foreach (AssetTypeValueField t in bf["m_Tiles.Array"].Children)
            {
                if (t["second.m_TileIndex"].AsInt >= 0)
                {
                    cells.Add((t["first.x"].AsInt, t["first.y"].AsInt));
                }
            }
            Vector3 cell = Vector3.One;
            if (goTf.TryGetValue(go, out long tf0) && tfs[tf0].Father != 0 && tfGo.TryGetValue(tfs[tf0].Father, out long parentGo) && grids.TryGetValue(parentGo, out Vector3 gridCell))
            {
                cell = gridCell;
            }
            tilemaps[go] = (cell, cells);
        }

        string? levelId = null;
        List<(long go, string cls, AssetTypeValueField bf, long id)> behaviours = new();
        List<(long go, string cls, AssetTypeValueField bf, long id)> everything = new();
        foreach (AssetFileInfo a in inst.file.GetAssetsOfType(AssetClassID.MonoBehaviour))
        {
            AssetTypeValueField bf = am.GetBaseField(inst, a);
            string cls = bundles.ScriptName(inst, bf);
            long go = bf["m_GameObject.m_PathID"].AsLong;
            everything.Add((go, cls, bf, a.PathId));
            Census[cls] = Census.GetValueOrDefault(cls) + 1;
            if (PersistenceRules.IsPersistableClass(cls))
            {
                behaviours.Add((go, "CConPersistable", bf, a.PathId));
            }
            else if (cls is "CConLevel_Adventure" or "CConLevel_Flashback")
            {
                var resolved = bundles.Resolve(inst, bf["levelInfo"]);
                if (resolved != null)
                {
                    levelId = am.GetBaseField(resolved.Value.inst, resolved.Value.info)["id"]["stringValue"].AsString;
                }
            }
            else if (ProviderCategory.ContainsKey(cls) || Kinds.EntityKind(cls) != null)
            {
                behaviours.Add((go, cls, bf, a.PathId));
            }
        }

        Matrix4x4 World(long tf)
        {
            Tf t = tfs[tf];
            Matrix4x4 m = Matrix4x4.CreateScale(t.Scale) * Matrix4x4.CreateFromQuaternion(t.Rot) * Matrix4x4.CreateTranslation(t.Pos);
            return t.Father != 0 && tfs.ContainsKey(t.Father) ? m * World(t.Father) : m;
        }

        Vector3 WorldPos(long go) => goTf.TryGetValue(go, out long tf) ? World(tf).Translation : Vector3.Zero;

        string Hierarchy(long go)
        {
            List<string> parts = new();
            while (true)
            {
                parts.Add(goName.GetValueOrDefault(go, "?"));
                if (!goTf.TryGetValue(go, out long tf))
                {
                    break;
                }
                long father = tfs[tf].Father;
                if (father == 0 || !tfGo.TryGetValue(father, out go))
                {
                    break;
                }
            }
            parts.Reverse();
            return string.Join("/", parts);
        }

        string? SiblingPersistence(long go) =>
            behaviours.Where(m => m.go == go && m.cls == "CConPersistable").Select(m => PersistenceId(m.bf)).FirstOrDefault();

        string? Linked(AssetsFileInstance from, AssetTypeValueField bf, long go)
        {
            var resolved = bf["persistable"].IsDummy ? null : bundles.Resolve(from, bf["persistable"]);
            return resolved != null ? PersistenceId(am.GetBaseField(resolved.Value.inst, resolved.Value.info)) : SiblingPersistence(go);
        }

        List<NativeEntry> entries = new();
        List<NativeEntity> entities = new();
        List<string> dump = new();
        string level = levelId ?? "";

        Dictionary<long, List<(long go, string cls, AssetTypeValueField bf)>>? doorReferrers = null;
        foreach (var (go, cls, bf, mbId) in behaviours)
        {
            if (cls == "CConPersistable")
            {
                continue;
            }
            string name = goName.GetValueOrDefault(go, "?");

            string? entityKind = Kinds.EntityKind(cls);
            if (entityKind == "LockedDoor")
            {
                doorReferrers ??= FindDoorReferrers(behaviours, everything, goTf, tfs, tfGo);
                Vector3 doorPos = WorldPos(go);
                DoorVerdict verdict = JudgeDoor(go, mbId, bf, doorReferrers, doorPos, level, SiblingPersistence(go), behaviours);
                dump.Add($"Door\t{level}\t{name}\t{verdict}");
                if (!verdict.Keep)
                {
                    continue;
                }
                entities.Add(new NativeEntity { LevelId = level, Kind = "LockedDoor", Name = name, X = Round(doorPos.X), Y = Round(doorPos.Y), PersistenceId = verdict.PersistenceId });
                continue;
            }
            if (entityKind != null)
            {
                string hierarchy = Hierarchy(go);
                if (cls == "CConInteractable_Dialogue")
                {
                    entityKind = Kinds.RefineDialogueKind(name, hierarchy);
                }
                Vector3 p = WorldPos(go);
                string? pid = cls == "CConLeverEntity_Rotation" ? Linked(inst, bf, go) : SiblingPersistence(go);
                entities.Add(new NativeEntity { LevelId = level, Kind = entityKind, Name = name, X = Round(p.X), Y = Round(p.Y), PersistenceId = string.IsNullOrEmpty(pid) ? null : pid });
                dump.Add($"{entityKind}\t{level}\t{name}\t{hierarchy}");
                continue;
            }

            string? id = null;
            string kind = Kinds.FromCategory(ProviderCategory[cls]);
            string category = ProviderCategory[cls];
            string assetName = "";
            switch (cls)
            {
                case "CConInspirationTriggerBehaviour":
                case "CConUnlockAbilityCanvas":
                {
                    var resolved = bundles.Resolve(inst, bf[cls == "CConUnlockAbilityCanvas" ? "collectable" : "inspiration"]);
                    if (resolved != null)
                    {
                        assetName = am.GetBaseField(resolved.Value.inst, resolved.Value.info)["m_Name"].AsString;
                        id = PersistenceRules.ForAsset(assetName);
                    }
                    break;
                }
                case "CConEntityBehaviour_MilkshakeRemix":
                    id = PersistenceRules.Milkshake(level);
                    break;
                case "CConEntityDropBehaviour_TouchToCollect":
                case "CConEntityDropBehaviour_AutoCollect":
                {
                    id = SiblingPersistence(go);
                    var resolved = bundles.Resolve(inst, bf["collectable"]);
                    if (resolved != null)
                    {
                        assetName = am.GetBaseField(resolved.Value.inst, resolved.Value.info)["m_Name"].AsString;
                    }
                    break;
                }
                default:
                {
                    id = Linked(inst, bf, go);
                    if (cls == "CConCurrencyDepositEntity")
                    {
                        category = Kinds.CategoryName(bf["completionCategory"].AsInt);
                        kind = Kinds.FromCategory(category);
                    }
                    break;
                }
            }
            if (category == "Collectable")
            {
                kind = Kinds.FromCollectable(assetName);
            }
            if (string.IsNullOrEmpty(id) || category is "" or "Undefined")
            {
                continue;
            }

            Vector3 pos = WorldPos(go);
            float[]? bounds = null;
            if (tilemaps.TryGetValue(go, out var tilemap) && goTf.TryGetValue(go, out long tf))
            {
                bounds = TileBounds(tilemap.cell, tilemap.cells, World(tf));
                if (bounds != null)
                {
                    pos = new Vector3((bounds[0] + bounds[2]) / 2, (bounds[1] + bounds[3]) / 2, pos.Z);
                }
            }
            entries.Add(new NativeEntry
            {
                LevelId = level,
                PersistenceId = id,
                Category = category,
                Kind = kind,
                Name = string.IsNullOrEmpty(assetName) ? name : assetName,
                X = Round(pos.X),
                Y = Round(pos.Y),
                Counts = Kinds.CountsTowardsCompletion(category),
                Bounds = bounds?.Select(Round).ToArray()
            });
        }
        return new SceneResult(levelId, entries, entities, dump);
    }

    sealed record DoorVerdict(bool Keep, string? PersistenceId, string Controllers, bool NearTransition, bool HasTeleport)
    {
        public override string ToString() => $"keep={Keep}\tctl={Controllers}\tnear={NearTransition}\ttp={HasTeleport}\tpid={PersistenceId}";
    }

    DoorVerdict JudgeDoor(long go, long id, AssetTypeValueField bf, Dictionary<long, List<(long go, string cls, AssetTypeValueField bf)>> referrers, Vector3 pos, string levelId, string? ownPid, List<(long go, string cls, AssetTypeValueField bf, long id)> behaviours)
    {
        List<(long go, string cls, AssetTypeValueField bf)> controllers = new();
        foreach (long key in new[] { go, id })
        {
            if (referrers.TryGetValue(key, out var list))
            {
                controllers.AddRange(list);
            }
        }
        bool lockable = controllers.Any(c => Kinds.IsLockController(c.cls));
        string? pid = ownPid;
        foreach (var c in controllers.Where(c => Kinds.IsLockController(c.cls)))
        {
            if (pid != null)
            {
                break;
            }
            var resolved = c.bf["persistable"].IsDummy ? null : bundles.Resolve(currentInst!, c.bf["persistable"]);
            if (resolved != null)
            {
                pid = PersistenceId(am.GetBaseField(resolved.Value.inst, resolved.Value.info));
            }
            else
            {
                pid = behaviours.Where(m => m.go == c.go && m.cls == "CConPersistable").Select(m => PersistenceId(m.bf)).FirstOrDefault();
            }
        }
        bool teleport = !bf["teleportPoint"].IsDummy && bf["teleportPoint"]["m_PathID"].AsLong != 0;
        bool near = false;
        LevelInfo? info = levelLookup(levelId);
        if (info != null)
        {
            near = info.TransitionPoints.Any(p => (p.X - pos.X) * (p.X - pos.X) + (p.Y - pos.Y) * (p.Y - pos.Y) <= TransitionRadius * TransitionRadius);
        }
        string names = string.Join("+", controllers.Select(c => c.cls).Distinct());
        return new DoorVerdict(lockable && (near || teleport), string.IsNullOrEmpty(pid) ? null : pid, names, near, teleport);
    }

    Dictionary<long, List<(long go, string cls, AssetTypeValueField bf)>> FindDoorReferrers(
        List<(long go, string cls, AssetTypeValueField bf, long id)> behaviours,
        List<(long go, string cls, AssetTypeValueField bf, long id)> everything,
        Dictionary<long, long> goTf, Dictionary<long, Tf> tfs, Dictionary<long, long> tfGo)
    {
        HashSet<long> doorTargets = new();
        Dictionary<long, long> doorGoOf = new();
        foreach (var m in behaviours.Where(m => Kinds.EntityKind(m.cls) == "LockedDoor"))
        {
            doorTargets.Add(m.go);
            doorTargets.Add(m.id);
            doorGoOf[m.go] = m.go;
            doorGoOf[m.id] = m.go;
        }
        Dictionary<long, List<(long go, string cls, AssetTypeValueField bf)>> result = new();
        List<long> found = new();
        foreach (var m in everything)
        {
            if (Kinds.EntityKind(m.cls) == "LockedDoor")
            {
                continue;
            }
            found.Clear();
            CollectPointers(m.bf, found);
            foreach (long target in found.Distinct())
            {
                if (!doorTargets.Contains(target) || IsUnder(m.go, doorGoOf[target]))
                {
                    continue;
                }
                if (!result.TryGetValue(target, out var list))
                {
                    result[target] = list = new();
                }
                list.Add((m.go, m.cls, m.bf));
            }
        }
        return result;

        bool IsUnder(long child, long ancestor)
        {
            long cur = child;
            while (true)
            {
                if (cur == ancestor)
                {
                    return true;
                }
                if (!goTf.TryGetValue(cur, out long tf))
                {
                    return false;
                }
                long father = tfs[tf].Father;
                if (father == 0 || !tfGo.TryGetValue(father, out cur))
                {
                    return false;
                }
            }
        }
    }

    static void CollectPointers(AssetTypeValueField field, List<long> into)
    {
        string type = field.TemplateField.Type;
        if (type.StartsWith("PPtr<", StringComparison.Ordinal))
        {
            long path = field["m_PathID"].AsLong;
            if (field["m_FileID"].AsInt == 0 && path != 0)
            {
                into.Add(path);
            }
            return;
        }
        var children = field.Children;
        if (children.Count == 0 || (field.TemplateField.IsArray && children[0].Value != null))
        {
            return;
        }
        foreach (AssetTypeValueField child in children)
        {
            CollectPointers(child, into);
        }
    }

    static float[]? TileBounds(Vector3 cell, List<(int x, int y)> cells, Matrix4x4 world)
    {
        if (cells.Count == 0)
        {
            return null;
        }
        float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
        foreach (var (cx, cy) in cells)
        {
            foreach (var (px, py) in new[] { (cx * cell.X, cy * cell.Y), ((cx + 1) * cell.X, (cy + 1) * cell.Y) })
            {
                Vector3 w = Vector3.Transform(new Vector3(px, py, 0), world);
                minX = Math.Min(minX, w.X);
                maxX = Math.Max(maxX, w.X);
                minY = Math.Min(minY, w.Y);
                maxY = Math.Max(maxY, w.Y);
            }
        }
        return new[] { minX, minY, maxX, maxY };
    }

    static string PersistenceId(AssetTypeValueField f) => f["persistenceId"]["stringValue"].AsString;

    static float Round(float v) => MathF.Round(v, 2);
}
