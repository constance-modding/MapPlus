using System;
using System.Collections;
using Constance;
using ConstanceKit;
using ConstanceKit.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MapPlus.Teleport;

internal sealed class TeleportController : MonoBehaviour
{
    private const float CloseTimeoutSeconds = 5f;
    private const string VoidGlimpseLevel = "Prod_Void_Glimpse";

    private bool _busy;

    internal static TeleportController? Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    internal bool TryStart(CConUiPanel_Journal journal, IConPlayerEntity player, Func<IConPlayerEntity, bool> begin)
    {
        if (_busy)
        {
            return false;
        }
        StartCoroutine(Execute(journal, player, begin));
        return true;
    }

    private void Update()
    {
        if (_busy || MapPlusSettings.TeleportMode == TeleportMode.Off || !ReadTrigger(out Vector2? pointer))
        {
            return;
        }

        IConSceneRegistry? registry = Game.SceneRegistry;
        IConPlayerEntity? player = Game.Player;
        if (registry is null || player is null)
        {
            return;
        }
        MapScreen? screen = MapScreen.TryGet(registry);
        if (screen is null)
        {
            return;
        }

        if (!TeleportTargeting.TryFindLevel(screen, pointer, out CConUiMapLevel level, out Vector3 reference))
        {
            ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportNoTarget));
            return;
        }
        if (!TeleportTargeting.IsAllowed(level))
        {
            ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportNotDiscovered));
            return;
        }
        if (!IsPlayerFree(registry, player))
        {
            ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportBlocked));
            return;
        }

        ConCheckPointId destination = TeleportTargeting.ResolveDestination(level, reference, screen.MapRoot, out bool fromMarker);
        if (level.LevelInfo.Id.FlashbackLevel || (destination.TryExtractLevelId(out ConLevelId destinationLevel) && destinationLevel.FlashbackLevel))
        {
            ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportBlocked));
            return;
        }
        if (fromMarker)
        {
            MapPlusPlugin.Log.Warning($"No transition checkpoint found for {level.LevelInfo.Id}, falling back to {destination}");
        }
        else
        {
            MapPlusPlugin.Log.Debug($"Teleport to {destination} ({level.LevelInfo.Id})");
        }
        StartCoroutine(Execute(screen.Journal, player, p => p.Level.InitTransition(destination, null, false, true)));
    }

    private IEnumerator Execute(CConUiPanel_Journal journal, IConPlayerEntity player, Func<IConPlayerEntity, bool> begin)
    {
        _busy = true;
        try
        {
            journal.ClosePanel(player);
            float start = Time.realtimeSinceStartup;
            IConSceneRegistry? registry = Game.SceneRegistry;
            while (registry is not null && !ReadyForTransition(registry, journal, player) && Time.realtimeSinceStartup - start < CloseTimeoutSeconds)
            {
                yield return null;
                registry = Game.SceneRegistry;
            }

            if (registry is null || !ReadyForTransition(registry, journal, player))
            {
                ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportBlocked));
                yield break;
            }
            if (!begin(player))
            {
                ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportFailed));
            }
        }
        finally
        {
            _busy = false;
        }
    }

    private static bool ReadyForTransition(IConSceneRegistry registry, CConUiPanel_Journal journal, IConPlayerEntity player)
    {
        return !registry.UiPanelManager.IsPanelOpened(journal) && registry.GameState.Gameplay && IsPlayerFree(registry, player);
    }

    internal static bool IsPlayerFree(IConSceneRegistry registry, IConPlayerEntity player)
    {
        if (!player.Destruction.Alive || player.Transitioning || player.IsTransitioningOut)
        {
            return false;
        }
        if (player.HasCondition(ConPlayerCondition.TransitioningIn | ConPlayerCondition.Sploosh, or: true))
        {
            return false;
        }
        if (!registry.GameState.Gameplay || player.Level.Current.FlashbackLevel || player.Level.Current.StringValue == VoidGlimpseLevel)
        {
            return false;
        }
        if (registry.BossManager.State != ConBossEncounterState.Ended)
        {
            return false;
        }
        return !registry.DialogueManager.DialogueRunning;
    }

    private static bool ReadTrigger(out Vector2? pointer)
    {
        pointer = null;
        Mouse? mouse = Mouse.current;
        if (mouse is not null && mouse.middleButton.wasPressedThisFrame)
        {
            pointer = mouse.position.ReadValue();
            return true;
        }
        if (Keyboard.current is { } keyboard && keyboard.tKey.wasPressedThisFrame)
        {
            return true;
        }
        return Gamepad.current is { } pad && pad.selectButton.wasPressedThisFrame;
    }
}
