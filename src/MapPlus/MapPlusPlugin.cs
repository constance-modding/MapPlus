using BepInEx;
using ConstanceKit;
using ConstanceKit.Core;
using MapPlus.Calibration;
using MapPlus.Counters;
using MapPlus.Explorer;
using MapPlus.Legend;
using MapPlus.Markers;
using MapPlus.Markers.Native;
using MapPlus.Teleport;
using HarmonyLib;

namespace MapPlus;

[BepInPlugin(Plugin.Guid, Plugin.Name, Plugin.Version)]
[BepInDependency(ConstanceKitPlugin.Guid)]
public sealed class MapPlusPlugin : BaseUnityPlugin
{
    public static class Plugin
    {
        public const string Guid = "net.itsthesky.ConstanceMapPlus";
        public const string Name = "Map+";
        public const string Version = "0.1.1";
    }

    internal static ModLog Log { get; } = ModLog.For(Plugin.Guid);

    internal static MapPlusPlugin? Instance { get; private set; }

    private static readonly LangTable Lang = new(Plugin.Guid);

    private Harmony? _harmony;

    public void Awake()
    {
        Instance = this;

        ModStrings.Register(Lang);
        Localization.Register(Lang);
        Settings.RegisterIconProvider(Plugin.Guid, MarkerIcons.GetPreview);
        Settings.Register(typeof(MapPlusSettings), "mapplus.png");
        Settings.SettingChanged += OnSettingChanged;

        MarkerData.Load();
        NativeData.Load();
        NativeData.CheckFingerprint();

        gameObject.AddComponent<ToastOverlay>();
        gameObject.AddComponent<RoomCounterOverlay>();
        gameObject.AddComponent<TeleportController>();
        gameObject.AddComponent<ExplorerOverlay>();

        _harmony = new Harmony(Plugin.Guid);
        _harmony.PatchAll();

        Log.Info($"{Plugin.Name} {Plugin.Version} initialized with {MarkerData.Count} community markers and {NativeData.Count} native entries.");
    }

    public void OnDestroy()
    {
        Settings.SettingChanged -= OnSettingChanged;
        _harmony?.UnpatchSelf();
        _harmony = null;
        Instance = null;
    }

    private static void OnSettingChanged(SettingChangedEventArgs args)
    {
        if (args.ModId != Plugin.Guid)
        {
            return;
        }
        if (args.PropertyName == nameof(MapPlusSettings.DumpMapLayout) && args.Value is true)
        {
            MapDumper.ResetRequests();
        }
        MarkerService.RefreshAll();
        MapLegendInjector.Refresh();
    }
}
