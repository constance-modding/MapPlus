using Constance;
using ConstanceKit;
using MapPlus.Calibration;
using MapPlus.Legend;
using MapPlus.Markers.Native;
using HarmonyLib;

namespace MapPlus.Markers;

[HarmonyPatch]
internal static class MapPatches
{
    [HarmonyPatch(typeof(CConUiMapLevel), nameof(CConUiMapLevel.UpdateVisible))]
    [HarmonyPostfix]
    private static void UpdateVisible_Postfix(CConUiMapLevel __instance, CConUiMapRoot mapRoot)
    {
        MarkerService.OnLevelUpdated(__instance, mapRoot);
    }

    [HarmonyPatch(typeof(CConUiJournalPage_Map), nameof(CConUiJournalPage_Map.OnPageOpened))]
    [HarmonyPostfix]
    private static void PageOpened_Postfix(CConUiJournalPage_Map __instance)
    {
        MarkerService.OnMapOpened();
        MapDumper.Request(__instance.MapRoot, fromJournal: true);
    }

    [HarmonyPatch(typeof(CConUiJournalPage_MapMacro_BiomeButton), nameof(CConUiJournalPage_MapMacro_BiomeButton.Init))]
    [HarmonyPostfix]
    private static void BiomeButtonInit_Postfix(CConUiJournalPage_MapMacro_BiomeButton __instance)
    {
        if (!MapPlusSettings.ShowCounters || MapPlusSettings.MarkerSource == MarkerSource.Community)
        {
            return;
        }
        if (!__instance.txtCompletion || !__instance.txtCompletion.gameObject.activeSelf)
        {
            return;
        }
        (int done, int total) = NativeProgress.CountBiome(__instance.Biome);
        if (total == 0)
        {
            return;
        }
        string label = string.Format(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.CounterBiome), done, total);
        __instance.txtCompletion.text += "\n<size=70%>" + label + "</size>";
    }

    [HarmonyPatch(typeof(CConUiMapLegend), nameof(CConUiMapLegend.Init))]
    [HarmonyPostfix]
    private static void LegendInit_Postfix(CConUiMapLegend __instance)
    {
        MapLegendInjector.OnLegendInit(__instance);
    }

    [HarmonyPatch(typeof(CConMapManager), "Start")]
    [HarmonyPostfix]
    private static void MapManagerStart_Postfix(CConMapManager __instance)
    {
        MapDumper.Request(__instance.MapRoot, fromJournal: false);
    }
}
