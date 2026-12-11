namespace LevelScanner;

internal static class PersistenceRules
{
    public const string Prefix = "ps_";

    public static string ForAsset(string assetName) => Prefix + assetName;

    public static string Milkshake(string levelId) => Prefix + "MilkShake_" + levelId;

    public static bool IsPersistableClass(string className) => className.StartsWith("CConPersistable", StringComparison.Ordinal);
}
