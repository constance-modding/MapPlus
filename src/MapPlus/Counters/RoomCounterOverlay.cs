using System.Linq;
using Constance;
using ConstanceKit;
using ConstanceKit.Core;
using MapPlus.Markers.Native;
using MapPlus.Teleport;
using TMPro;
using UnityEngine;

namespace MapPlus.Counters;

internal sealed class RoomCounterOverlay : MonoBehaviour
{
    private const float Interval = 0.15f;
    private const float StripOffset = 28f;

    private float _nextUpdate;
    private string _text = string.Empty;
    private MapScreen? _screen;
    private TextMeshProUGUI? _label;

    private void Update()
    {
        if (Time.unscaledTime < _nextUpdate)
        {
            return;
        }
        _nextUpdate = Time.unscaledTime + Interval;
        _text = Compute(out _screen);
    }

    private void LateUpdate()
    {
        if (_text.Length == 0 || _screen is null || !_screen.Page)
        {
            if (_label)
            {
                _label!.gameObject.SetActive(false);
            }
            return;
        }
        CConUiMapLegend? legend = _screen.Micro.legend;
        RectTransform? viewport = legend ? legend!.transform.parent as RectTransform : null;
        TextMeshProUGUI? template = legend ? legend!.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t != legend.txtBlueprint) : null;
        if (viewport == null || template == null)
        {
            return;
        }
        EnsureLabel(_screen.Page.transform, template);
        _label!.text = _text;
        _label.gameObject.SetActive(true);
        _label.transform.SetAsLastSibling();

        Vector3[] corners = new Vector3[4];
        viewport.GetWorldCorners(corners);
        Vector3 bottomCenter = (corners[0] + corners[3]) * 0.5f;
        float scale = viewport.lossyScale.y;
        _label.transform.position = bottomCenter + new Vector3(0f, -StripOffset * scale, 0f);
    }

    private void EnsureLabel(Transform parent, TextMeshProUGUI template)
    {
        if (_label && _label!.transform.parent == parent)
        {
            return;
        }
        if (_label)
        {
            Destroy(_label!.gameObject);
        }
        GameObject go = new("MapPlus_RoomCounter", typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.sizeDelta = new Vector2(700f, 40f);
        _label = go.AddComponent<TextMeshProUGUI>();
        _label.font = template.font;
        _label.fontSharedMaterial = template.fontSharedMaterial;
        _label.color = template.color;
        _label.fontSize = template.fontSize;
        _label.fontStyle = template.fontStyle;
        _label.alignment = TextAlignmentOptions.Center;
        _label.textWrappingMode = TextWrappingModes.NoWrap;
        _label.raycastTarget = false;
    }

    private static string Compute(out MapScreen? screen)
    {
        screen = null;
        if (!MapPlusSettings.ShowCounters || MapPlusSettings.MarkerSource == MarkerSource.Community)
        {
            return string.Empty;
        }
        IConSceneRegistry? registry = Game.SceneRegistry;
        screen = registry is null ? null : MapScreen.TryGet(registry);
        if (screen is null || !TeleportTargeting.TryFindAtCursor(screen, out CConUiMapLevel level))
        {
            return string.Empty;
        }
        if (MapPlusSettings.MarkerVisibility == MarkerVisibility.DiscoveredRooms && !level.IsVisible())
        {
            return string.Empty;
        }
        (int done, int total) = NativeProgress.CountMapLevel(level);
        if (total == 0)
        {
            return string.Empty;
        }
        string key = done == total ? ModStrings.CounterRoomComplete : ModStrings.CounterRoom;
        return string.Format(Localization.Get(MapPlusPlugin.Plugin.Guid, key), done, total);
    }
}
