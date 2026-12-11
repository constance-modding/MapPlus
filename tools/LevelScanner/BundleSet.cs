using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace LevelScanner;

internal sealed class BundleSet
{
    readonly AssetsManager manager = new();
    readonly Dictionary<string, (BundleFileInstance bundle, int index)> cabIndex = new();
    readonly Dictionary<string, AssetsFileInstance> cabCache = new();
    readonly Dictionary<(string, long), string> scriptNames = new();

    public AssetsManager Manager => manager;

    public int Count => cabIndex.Count;

    public static BundleSet Open(string aaDir)
    {
        BundleSet set = new();
        IEnumerable<string> files = Directory.GetFiles(aaDir, "*_monoscripts.bundle")
            .Concat(Directory.GetFiles(aaDir, "core-*"))
            .Concat(Directory.GetFiles(aaDir, "scenes-*"));
        foreach (string file in files)
        {
            set.Index(file);
        }
        return set;
    }

    void Index(string path)
    {
        BundleFileInstance bundle = manager.LoadBundleFile(path, true);
        var dirs = bundle.file.BlockAndDirInfo.DirectoryInfos;
        for (int i = 0; i < dirs.Count; i++)
        {
            if (dirs[i].IsSerialized)
            {
                cabIndex[dirs[i].Name] = (bundle, i);
            }
        }
    }

    public AssetsFileInstance Cab(string name)
    {
        if (cabCache.TryGetValue(name, out AssetsFileInstance? instance))
        {
            return instance;
        }
        var (bundle, index) = cabIndex[name];
        return cabCache[name] = manager.LoadAssetsFileFromBundle(bundle, index, false);
    }

    public IEnumerable<AssetsFileInstance> SerializedFiles(string bundleFileName, bool includeShared = false)
    {
        foreach (var pair in cabIndex.Where(p => Path.GetFileName(p.Value.bundle.path) == bundleFileName).ToList())
        {
            if (includeShared || !pair.Key.EndsWith(".sharedAssets", StringComparison.Ordinal))
            {
                yield return Cab(pair.Key);
            }
        }
    }

    public IEnumerable<string> BundleFileNames(string prefix) =>
        cabIndex.Values.Select(v => Path.GetFileName(v.bundle.path)).Where(n => n.StartsWith(prefix, StringComparison.Ordinal)).Distinct().OrderBy(n => n);

    static string LastSegment(string path) => path.Split('/').Last();

    public string ScriptName(AssetsFileInstance inst, AssetTypeValueField behaviour)
    {
        AssetTypeValueField script = behaviour["m_Script"];
        int fileId = script["m_FileID"].AsInt;
        long pathId = script["m_PathID"].AsLong;
        if (fileId == 0)
        {
            return "?local";
        }
        string key = LastSegment(inst.file.Metadata.Externals[fileId - 1].PathName);
        if (scriptNames.TryGetValue((key, pathId), out string? cached))
        {
            return cached;
        }
        if (!cabIndex.ContainsKey(key))
        {
            return "?ext:" + key;
        }
        AssetsFileInstance scriptFile = Cab(key);
        string name = manager.GetBaseField(scriptFile, scriptFile.file.GetAssetInfo(pathId))["m_ClassName"].AsString;
        scriptNames[(key, pathId)] = name;
        return name;
    }

    public (AssetsFileInstance inst, AssetFileInfo info)? Resolve(AssetsFileInstance from, AssetTypeValueField pptr)
    {
        if (pptr.IsDummy)
        {
            return null;
        }
        int fileId = pptr["m_FileID"].AsInt;
        long pathId = pptr["m_PathID"].AsLong;
        if (pathId == 0)
        {
            return null;
        }
        string? external = fileId == 0 ? null : LastSegment(from.file.Metadata.Externals[fileId - 1].PathName);
        if (external != null && !cabIndex.ContainsKey(external))
        {
            return null;
        }
        AssetsFileInstance inst = external == null ? from : Cab(external);
        AssetFileInfo? info = inst.file.GetAssetInfo(pathId);
        return info == null ? null : (inst, info);
    }

    public AssetTypeValueField Field(AssetsFileInstance inst, AssetFileInfo info) => manager.GetBaseField(inst, info);
}
