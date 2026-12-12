using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace LevelScanner;

internal static class LevelLister
{
    static readonly Regex RefPattern = new(@"cp_[A-Za-z0-9_\-]+|(?<![A-Za-z0-9_])Prod_[A-Za-z0-9_]+", RegexOptions.Compiled);

    public static int Run(string gameDir, string output)
    {
        string aaDir = Path.Combine(gameDir, "CONSTANCE_Data", "StreamingAssets", "aa", "StandaloneWindows64");
        BundleSet bundles = BundleSet.Open(aaDir);
        var am = bundles.Manager;

        Dictionary<string, Dictionary<string, object?>> levels = new();
        foreach (AssetsFileInstance inst in bundles.SerializedFiles(LevelInfoReader.CoreBundle))
        {
            foreach (AssetFileInfo asset in inst.file.GetAssetsOfType(AssetClassID.MonoBehaviour))
            {
                AssetTypeValueField f = bundles.Field(inst, asset);
                if (bundles.ScriptName(inst, f) != "SConLevelInfo")
                {
                    continue;
                }
                string id = f["id"]["stringValue"].AsString;
                var combined = bundles.Resolve(inst, f["mapCombineWithLevel"]);
                List<object> transitions = new();
                foreach (AssetTypeValueField t in f["transitionsTo"]["Array"].Children)
                {
                    transitions.Add(new
                    {
                        cp1 = t["id"]["checkPoint1"]["stringValue"].AsString,
                        cp2 = t["id"]["checkPoint2"]["stringValue"].AsString,
                        direction = t["direction"].AsInt,
                        oneWay = t["oneWayCondition"].AsString,
                        discoverable = t["discoverableCondition"].AsString
                    });
                }
                levels[id] = new()
                {
                    ["id"] = id,
                    ["numId"] = f["numId"].AsInt,
                    ["scenePath"] = f["scenePath"].AsString,
                    ["biomeOld"] = f["biomeType"].AsInt,
                    ["mapBiome"] = f["mapBiome"].AsInt,
                    ["visibleOnMap"] = f["visibleOnMap"].AsBool,
                    ["countTowardsCompletion"] = f["countTowardsCompletion"].AsBool,
                    ["showTransitions"] = f["showTransitions"].AsBool,
                    ["tags"] = f["tags"]["Array"].Children.Select(c => c.AsString).ToList(),
                    ["mapCombineWithLevel"] = combined == null ? null : bundles.Field(combined.Value.inst, combined.Value.info)["id"]["stringValue"].AsString,
                    ["bossId"] = f["bossId"]["stringValue"].AsString,
                    ["completionEntries"] = f["completionEntriesGenerated"]["Array"].Children.Count + f["completionEntriesManual"]["Array"].Children.Count,
                    ["transitions"] = transitions
                };
            }
        }

        HashSet<string> refSeen = new();
        List<object> refs = new();
        void CollectRefs(string source, string cls, AssetTypeValueField root)
        {
            void Walk(AssetTypeValueField f, string path)
            {
                if (f.IsDummy)
                {
                    return;
                }
                var vt = f.TemplateField.ValueType;
                string? text = null;
                if (vt == AssetValueType.String)
                {
                    text = f.AsString;
                }
                else if (vt == AssetValueType.ByteArray)
                {
                    text = Encoding.Latin1.GetString(f.AsByteArray);
                }
                if (!string.IsNullOrEmpty(text) && text.Contains("Prod_", StringComparison.Ordinal))
                {
                    foreach (Match m in RefPattern.Matches(text))
                    {
                        string token = m.Value;
                        string target = token.StartsWith("cp_", StringComparison.Ordinal) && token.LastIndexOf('_') > 3 ? token.Substring(3, token.LastIndexOf('_') - 3) : token;
                        if (!levels.ContainsKey(target) || (target == source && cls == "CConCheckPoint"))
                        {
                            continue;
                        }
                        if (refSeen.Add(source + "|" + cls + "|" + token))
                        {
                            refs.Add(new { source, cls, path, token, target, yarn = text.Contains("teleport", StringComparison.Ordinal) });
                        }
                    }
                }
                foreach (AssetTypeValueField c in f.Children)
                {
                    Walk(c, path + "/" + c.FieldName);
                }
            }
            Walk(root, "");
        }

        foreach (string bundleName in Directory.GetFiles(aaDir, "core-*").Select(Path.GetFileName).OfType<string>().Order())
        {
            foreach (AssetsFileInstance inst in bundles.SerializedFiles(bundleName))
            {
                foreach (AssetFileInfo asset in inst.file.GetAssetsOfType(AssetClassID.MonoBehaviour))
                {
                    AssetTypeValueField f = am.GetBaseField(inst, asset);
                    string cls = bundles.ScriptName(inst, f);
                    if (cls == "SConLevelInfo")
                    {
                        continue;
                    }
                    CollectRefs("asset:" + bundleName + ":" + f["m_Name"].AsString, cls, f);
                }
            }
        }

        List<object> buildFiles = new();
        string dataBundle = Path.Combine(gameDir, "CONSTANCE_Data", "data.unity3d");
        if (File.Exists(dataBundle))
        {
            BundleFileInstance data = am.LoadBundleFile(dataBundle, true);
            var dirs = data.file.BlockAndDirInfo.DirectoryInfos;
            for (int i = 0; i < dirs.Count; i++)
            {
                if (!dirs[i].IsSerialized)
                {
                    continue;
                }
                var entry = new Dictionary<string, object?> { ["name"] = dirs[i].Name, ["size"] = dirs[i].DecompressedSize };
                try
                {
                    AssetsFileInstance inst = am.LoadAssetsFileFromBundle(data, i, false);
                    entry["objects"] = inst.file.AssetInfos.Count;
                    var types = inst.file.AssetInfos.GroupBy(a => a.TypeId).ToDictionary(g => g.Key.ToString(), g => g.Count());
                    entry["types"] = types;
                    List<string> roots = new();
                    foreach (AssetFileInfo go in inst.file.GetAssetsOfType(AssetClassID.GameObject).Take(40))
                    {
                        roots.Add(am.GetBaseField(inst, go)["m_Name"].AsString);
                    }
                    entry["gameObjects"] = roots;
                }
                catch (Exception e)
                {
                    entry["error"] = e.Message;
                }
                buildFiles.Add(entry);
            }
        }

        List<object> scenes = new();
        foreach (string bundleName in bundles.BundleFileNames("scenes-"))
        {
            foreach (AssetsFileInstance inst in bundles.SerializedFiles(bundleName))
            {
                int gameObjects = inst.file.GetAssetsOfType(AssetClassID.GameObject).Count;
                string? levelId = null;
                string? levelClass = null;
                Dictionary<string, int> census = new();
                List<(string cls, AssetTypeValueField f)> scenePending = new();
                List<string> checkpoints = new();
                foreach (AssetFileInfo asset in inst.file.GetAssetsOfType(AssetClassID.MonoBehaviour))
                {
                    AssetTypeValueField f = am.GetBaseField(inst, asset);
                    string cls = bundles.ScriptName(inst, f);
                    census[cls] = census.GetValueOrDefault(cls) + 1;
                    scenePending.Add((cls, f));
                    if (cls == "CConCheckPoint")
                    {
                        checkpoints.Add(f["checkPointId"]["stringValue"].AsString);
                    }
                    else if (cls is "CConLevel_Adventure" or "CConLevel_Flashback")
                    {
                        levelClass = cls;
                        var r = bundles.Resolve(inst, f["levelInfo"]);
                        if (r != null)
                        {
                            levelId = am.GetBaseField(r.Value.inst, r.Value.info)["id"]["stringValue"].AsString;
                        }
                    }
                }
                foreach (var (cls, f) in scenePending)
                {
                    CollectRefs(levelId ?? "scene:" + inst.name, cls, f);
                }
                scenes.Add(new
                {
                    bundle = bundleName,
                    cab = inst.name,
                    levelId,
                    levelClass,
                    gameObjects,
                    monoBehaviours = census.Values.Sum(),
                    checkpoints,
                    teleportPoints = census.GetValueOrDefault("CConTeleportPoint"),
                    census = census.OrderByDescending(c => c.Value).ToDictionary(c => c.Key, c => c.Value)
                });
            }
        }

        File.WriteAllText(output, JsonSerializer.Serialize(new { levels = levels.Values, scenes, refs, buildFiles }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"levels: {levels.Count}, scenes: {scenes.Count}, wrote {output}");
        return 0;
    }
}
