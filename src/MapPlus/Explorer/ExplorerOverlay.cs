using System.Collections.Generic;
using Constance;
using ConstanceKit;
using ConstanceKit.Core;
using MapPlus.Teleport;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MapPlus.Explorer;

internal sealed class ExplorerOverlay : MonoBehaviour
{
    private Canvas? _canvas;
    private Button? _hint;
    private ExplorerWindow? _window;
    private MapScreen? _screen;
    private bool _clicked;

    private void Awake()
    {
        GameObject root = new("MapPlus_ExplorerCanvas", typeof(RectTransform)) { layer = 5 };
        root.transform.SetParent(transform, false);
        _canvas = root.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 4000;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();
    }

    private void OnDestroy()
    {
        _window?.Close();
        if (_canvas)
        {
            Destroy(_canvas!.gameObject);
        }
    }

    private void Update()
    {
        IConSceneRegistry? registry = Game.SceneRegistry;
        MapScreen? screen = MapPlusSettings.Explorer && registry is not null ? MapScreen.TryGet(registry) : null;

        if (_window is not null)
        {
            if (screen is null)
            {
                _window.Close();
                _window = null;
            }
            SetHint(false);
            return;
        }

        SetHint(screen is not null, screen);
        bool clicked = _clicked;
        _clicked = false;
        if (screen is null || registry is null || !(clicked || ReadTrigger()))
        {
            return;
        }
        Open(registry, screen);
    }

    private void Open(IConSceneRegistry registry, MapScreen screen)
    {
        IConPlayerEntity? player = Game.Player;
        if (player is null || !TeleportController.IsPlayerFree(registry, player))
        {
            ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportBlocked));
            return;
        }
        List<ExplorerTarget> targets = ExplorerTarget.Build(registry, screen);
        if (targets.Count == 0)
        {
            ToastOverlay.Show(ExplorerUi.Localized(ExplorerStrings.Unavailable));
            return;
        }

        ExplorerUi.ResolveFont(screen.Journal);
        _screen = screen;
        _window = new ExplorerWindow(_canvas!.transform, registry.UiEventSystem, targets, OnConfirmed, OnClosed);
        _window.Open();
    }

    private void OnClosed()
    {
        _window = null;
        _screen = null;
    }

    private void OnConfirmed(ExplorerTarget target)
    {
        MapScreen? screen = _screen;
        _window = null;
        _screen = null;
        IConSceneRegistry? registry = Game.SceneRegistry;
        IConPlayerEntity? player = Game.Player;
        TeleportController? controller = TeleportController.Instance;
        if (screen is null || registry is null || player is null || controller is null || !TeleportController.IsPlayerFree(registry, player))
        {
            ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportBlocked));
            return;
        }
        if (target.Checkpoint is null && target.Meta.Mode == ExplorerMode.Plain)
        {
            ToastOverlay.Show(ExplorerUi.Localized(ExplorerStrings.NoCheckpoint));
            return;
        }
        if (!controller.TryStart(screen.Journal, player, p => ExplorerLauncher.Begin(p, target)))
        {
            ToastOverlay.Show(Localization.Get(MapPlusPlugin.Plugin.Guid, ModStrings.TeleportBlocked));
        }
    }

    private void SetHint(bool visible, MapScreen? screen = null)
    {
        if (visible && !_hint && screen is not null)
        {
            ExplorerUi.ResolveFont(screen.Journal);
            _hint = BuildHint();
        }
        if (_hint && _hint!.gameObject.activeSelf != visible)
        {
            _hint.gameObject.SetActive(visible);
        }
        if (visible && _hint)
        {
            TextMeshProUGUI? label = _hint!.GetComponentInChildren<TextMeshProUGUI>();
            string text = ExplorerUi.Localized(ExplorerStrings.Hint);
            if (label && label!.text != text)
            {
                label.text = text;
            }
        }
    }

    private Button BuildHint()
    {
        RectTransform rect = ExplorerUi.Rect("Hint", _canvas!.transform);
        ExplorerUi.Anchor(rect, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(32f, 96f), new Vector2(360f, 52f));
        Image background = ExplorerUi.Fill(rect, Color.white);
        Button button = rect.gameObject.AddComponent<Button>();
        ExplorerUi.Tint(button, background);
        button.colors = new ColorBlock
        {
            normalColor = new Color(0.169f, 0.11f, 0.176f, 0.85f),
            highlightedColor = new Color(0.3f, 0.2f, 0.32f, 0.95f),
            pressedColor = new Color(0.4f, 0.28f, 0.42f, 1f),
            selectedColor = new Color(0.169f, 0.11f, 0.176f, 0.85f),
            disabledColor = new Color(0.169f, 0.11f, 0.176f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => _clicked = true);
        TextMeshProUGUI label = ExplorerUi.Text(rect, "Label", string.Empty, 24f, ExplorerUi.Cream, TextAlignmentOptions.Center);
        ExplorerUi.Stretch(label.rectTransform, 8f, 0f, 8f, 0f);
        return button;
    }

    private static bool ReadTrigger()
    {
        if (Keyboard.current is { } keyboard && keyboard.lKey.wasPressedThisFrame)
        {
            return true;
        }
        return Gamepad.current is { } pad && pad.rightStickButton.wasPressedThisFrame;
    }
}
