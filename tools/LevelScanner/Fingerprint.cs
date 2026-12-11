namespace LevelScanner;

internal static class Fingerprint
{
    public const string DataFile = "CONSTANCE_Data/data.unity3d";

    public static GameFingerprint Read(string gameDir)
    {
        FileInfo info = new(Path.Combine(gameDir, DataFile));
        if (!info.Exists)
        {
            throw new FileNotFoundException("Game data bundle not found", info.FullName);
        }
        return new GameFingerprint { DataSize = info.Length, DataModifiedUtc = info.LastWriteTimeUtc.ToString("O") };
    }
}
