using System;
using Constance;
using ConstanceKit.Core;

namespace MapPlus.Explorer;

internal static class ExplorerLauncher
{
    public static bool Begin(IConPlayerEntity player, ExplorerTarget target)
    {
        MapPlusPlugin.Log.Info($"Explorer: {target.Meta.Id} via {target.Meta.Mode} ({target.Checkpoint ?? "no checkpoint"})");
        return target.Meta.Mode switch
        {
            ExplorerMode.Cinematic => StartCinematic(),
            ExplorerMode.VoidGlimpse => StartVoidGlimpse(player),
            _ => StartPlain(player, target)
        };
    }

    private static bool StartPlain(IConPlayerEntity player, ExplorerTarget target)
    {
        if (target.Checkpoint is null)
        {
            return false;
        }
        return player.Level.InitTransition(new ConCheckPointId(target.Checkpoint), null, false, true);
    }

    private static bool StartVoidGlimpse(IConPlayerEntity player)
    {
        if (player.Level.CreateTransitionCommand(ConCheckPoints.VoidGlimpseStart) is not ConTransitionCommand_Default probe)
        {
            return false;
        }
        object info = new ConCheckPoints.VoidGlimpseInfo(ConCheckPoints.JunctionTownShrine);
        player.Level.SetPendingTransition(new ConTransitionCommand_Default(
            probe.ToCheckPoint,
            probe.ToLevel,
            probe.EnterDirection,
            probe.TransitionStartPoint,
            probe.TransitionFadeConfig,
            false,
            false,
            ConRespawnOrigin.Undefined,
            null,
            default,
            info));
        return true;
    }

    private static bool StartCinematic()
    {
        IConSceneRegistry? registry = Game.SceneRegistry;
        if (registry is null || !registry.TryGet(out SConCinematicCatalog catalog))
        {
            return false;
        }
        try
        {
            catalog.StartCinematic(ExplorerCatalog.TrainCinematicId);
            return true;
        }
        catch (InvalidOperationException e)
        {
            MapPlusPlugin.Log.Warning($"Explorer: cinematic {ExplorerCatalog.TrainCinematicId} not found: {e.Message}");
            return false;
        }
    }
}
