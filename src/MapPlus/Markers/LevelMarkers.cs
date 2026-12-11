using System.Collections.Generic;
using Constance;
using ConstanceKit.Core;
using MapPlus.Markers.Native;
using UnityEngine;
using UnityEngine.UI;

namespace MapPlus.Markers;

[DefaultExecutionOrder(100)]
internal sealed class LevelMarkers : MonoBehaviour
{
    private sealed class Item
    {
        public MarkerCategory Category;
        public Vector2 Uv;
        public NativeMarker? Native;
        public RectTransform Rect = null!;
        public Image Image = null!;
        public Color BaseColor;
        public bool Matched;
    }

    private sealed class Placement
    {
        public CConUiMapIcon Icon = null!;
        public RectTransform Mover = null!;
        public Item Item = null!;
    }

    private const float DimAlpha = 0.4f;

    private readonly List<Item> _items = new();
    private readonly List<Placement> _placements = new();
    private readonly Dictionary<CConUiMapIcon, Vector2> _origins = new();
    private readonly Dictionary<RectTransform, Vector3> _saved = new();
    private readonly HashSet<RectTransform> _controlled = new();

    private CConUiMapLevel _level = null!;
    private CConUiMapRoot _root = null!;
    private RectTransform _itemsRoot = null!;
    private bool _dirty;
    private MarkerSource? _builtSource;

    public static LevelMarkers Create(CConUiMapLevel level, CConUiMapRoot root)
    {
        GameObject go = new("MapPlus_" + level.LevelInfo.Id, typeof(RectTransform));
        go.layer = root.iconParentLevel.gameObject.layer;
        go.transform.SetParent(root.iconParentLevel, false);
        go.AddComponent<LayoutElement>().ignoreLayout = true;
        LevelMarkers markers = go.AddComponent<LevelMarkers>();
        markers.Init(level, root);
        return markers;
    }

    private void Init(CConUiMapLevel level, CConUiMapRoot root)
    {
        _level = level;
        _root = root;

        GameObject itemsGo = new("Items", typeof(RectTransform));
        itemsGo.layer = gameObject.layer;
        _itemsRoot = (RectTransform)itemsGo.transform;
        _itemsRoot.SetParent(transform, false);

        RebuildItems();
    }

    public void Refresh()
    {
        if (!_level)
        {
            return;
        }
        if (_builtSource != MapPlusSettings.MarkerSource)
        {
            RebuildItems();
        }
        _dirty = true;
        ApplyFilters();
    }

    private void RebuildItems()
    {
        foreach (Item item in _items)
        {
            if (item.Rect)
            {
                Destroy(item.Rect.gameObject);
            }
        }
        _items.Clear();
        _placements.Clear();

        MarkerSource source = MapPlusSettings.MarkerSource;
        _builtSource = source;
        if (source != MarkerSource.Native)
        {
            foreach (MarkerRecord record in MarkerData.ForLevel(_level.LevelInfo.Id.StringValue))
            {
                if (source == MarkerSource.NativePlusCommunity && NativeCoverage.Covers(record.ParsedCategory))
                {
                    continue;
                }
                AddItem(record.ParsedCategory, new Vector2(record.U, record.V), null, $"Marker_{record.Category}_{record.Id}");
            }
        }
        if (source != MarkerSource.Community)
        {
            AddNativeItems();
        }
        ApplyFilters();
    }

    private void AddItem(MarkerCategory category, Vector2 uv, NativeMarker? native, string name)
    {
        GameObject go = CreateMarkerObject(_root);
        go.name = name;
        Image image = go.GetComponentInChildren<Image>(true);
        image.raycastTarget = false;
        _items.Add(new Item { Category = category, Uv = uv, Native = native, Rect = (RectTransform)go.transform, Image = image, BaseColor = image.color });
    }

    private void AddNativeItems()
    {
        CConMapManager? manager = Game.SceneRegistry?.Map as CConMapManager;
        if (manager == null)
        {
            return;
        }
        foreach (NativeMarker marker in NativeData.ForMapLevel(_level.LevelInfo.Id.StringValue))
        {
            if (!NativeData.TryGetInfo(marker.Record.LevelId, out SConLevelInfo info))
            {
                continue;
            }
            Vector2? mapPos = manager.CalcMapPos(info, marker.World);
            if (!mapPos.HasValue)
            {
                continue;
            }
            AddItem(marker.Category, mapPos.Value, marker, $"Native_{marker.Record.Kind}_{marker.Record.Name}");
        }
    }

    private GameObject CreateMarkerObject(CConUiMapRoot root)
    {
        GameObject? prefab = root.config ? root.config.MapIconImagePrefab : null;
        if (prefab)
        {
            return Instantiate(prefab, _itemsRoot, false);
        }

        GameObject go = new("Marker", typeof(RectTransform), typeof(Image));
        go.layer = gameObject.layer;
        go.transform.SetParent(_itemsRoot, false);
        return go;
    }

    private void ApplyFilters()
    {
        CollectedDisplay display = MapPlusSettings.CollectedDisplay;
        foreach (Item item in _items)
        {
            Sprite? sprite = MarkerIcons.Get(item.Category, _root.config);
            if (sprite != item.Image.sprite)
            {
                item.Image.sprite = sprite;
                if (sprite)
                {
                    item.Image.SetNativeSize();
                }
            }
            bool on = !item.Matched && MapPlusSettings.IsGroupEnabled(CategoryCatalog.Get(item.Category).Group);
            Color color = item.BaseColor;
            if (on && item.Native is not null)
            {
                on = item.Native.Spawn;
                if (on && NativeProgress.IsDone(item.Native))
                {
                    on = display != CollectedDisplay.Hide;
                    if (display == CollectedDisplay.Dim)
                    {
                        color.a *= DimAlpha;
                    }
                }
            }
            item.Image.color = color;
            item.Rect.gameObject.SetActive(on);
        }
    }

    private void LateUpdate()
    {
        if (!_level || !_root)
        {
            Destroy(gameObject);
            return;
        }

        if (_dirty)
        {
            _dirty = false;
            Canvas.ForceUpdateCanvases();
            RebuildVanillaPlacements();
            ApplyFilters();
        }

        Rect space = LevelSpace();
        ApplyVanillaPlacements(space);

        bool show = MapPlusSettings.ShowMarkers && IsLevelShown();
        if (_itemsRoot.gameObject.activeSelf != show)
        {
            _itemsRoot.gameObject.SetActive(show);
        }
        if (!show)
        {
            return;
        }

        float iconScale = float.IsFinite(_root._iconScale) && _root._iconScale > 0f ? _root._iconScale : 1f;
        Vector3 scale = Vector3.one * (iconScale * MapPlusSettings.MarkerScale);
        foreach (Item item in _items)
        {
            if (!item.Rect.gameObject.activeSelf)
            {
                continue;
            }
            item.Rect.position = WorldOf(item, space);
            item.Rect.localScale = scale;
        }
    }

    private bool IsLevelShown()
    {
        if (!_level.LevelInfo || !_level.LevelInfo.VisibleOnMap)
        {
            return false;
        }
        return MapPlusSettings.MarkerVisibility == MarkerVisibility.Everywhere || _level.IsVisible();
    }

    private Rect LevelSpace()
    {
        Vector3[] corners = new Vector3[4];
        _level.RectTransform.GetWorldCorners(corners);
        Vector2 min = new(float.MaxValue, float.MaxValue);
        Vector2 max = new(float.MinValue, float.MinValue);
        foreach (Vector3 corner in corners)
        {
            Vector3 local = _root.transform.InverseTransformPoint(corner);
            min = Vector2.Min(min, local);
            max = Vector2.Max(max, local);
        }
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    private Vector3 WorldOf(Item item, Rect space)
    {
        if (item.Native is null)
        {
            return ToWorld(space, item.Uv.x, item.Uv.y);
        }
        RectTransform rectTransform = _level.RectTransform;
        Rect rect = rectTransform.rect;
        return rectTransform.TransformPoint(new Vector3(rect.xMin + item.Uv.x * rect.width, rect.yMin + item.Uv.y * rect.height, 0f));
    }

    private Vector3 ToWorld(Rect space, float u, float v)
    {
        return _root.transform.TransformPoint(new Vector3(space.xMin + u * space.width, space.yMin + v * space.height, 0f));
    }

    private Vector2 ToUv(Rect space, Vector3 world)
    {
        Vector3 local = _root.transform.InverseTransformPoint(world);
        return new Vector2((local.x - space.xMin) / Mathf.Max(space.width, 0.0001f), (local.y - space.yMin) / Mathf.Max(space.height, 0.0001f));
    }

    private static RectTransform FindMover(CConUiMapIcon icon, RectTransform iconParent)
    {
        Transform current = icon.RectTransform;
        while (current.parent && current.parent != iconParent)
        {
            current = current.parent;
        }
        return current.parent == iconParent ? (RectTransform)current : icon.RectTransform;
    }

    private void RebuildVanillaPlacements()
    {
        _placements.Clear();
        foreach (Item item in _items)
        {
            item.Matched = false;
        }

        HashSet<RectTransform> newControlled = new();
        CConUiMapLevelVariant? variant = _level.ActiveVariant;
        if (MapPlusSettings.RepositionVanillaIcons && variant && variant.IconParent)
        {
            Rect space = LevelSpace();
            List<(float dist, CConUiMapIcon icon, Item item, Vector2 uv)> pairs = new();
            foreach (CConUiMapIcon icon in variant.IconParent.GetComponentsInChildren<CConUiMapIcon>(true))
            {
                if (!TryGetCategories(icon.Icon, out MarkerCategory first, out MarkerCategory? second))
                {
                    continue;
                }
                RectTransform mover = FindMover(icon, variant.IconParent);
                if (!_origins.TryGetValue(icon, out Vector2 origin))
                {
                    origin = ToUv(space, icon.RectTransform.position);
                    _origins[icon] = origin;
                }
                foreach (Item item in _items)
                {
                    if (item.Category != first && item.Category != second)
                    {
                        continue;
                    }
                    Vector2 uv = item.Native is null ? item.Uv : ToUv(space, WorldOf(item, space));
                    pairs.Add((Vector2.Distance(origin, uv), icon, item, uv));
                }
            }

            pairs.Sort((a, b) => a.dist.CompareTo(b.dist));
            HashSet<CConUiMapIcon> usedIcons = new();
            foreach ((float _, CConUiMapIcon icon, Item item, Vector2 uv) in pairs)
            {
                if (item.Matched || !usedIcons.Add(icon))
                {
                    continue;
                }
                RectTransform mover = FindMover(icon, variant.IconParent);
                item.Matched = true;
                _placements.Add(new Placement { Icon = icon, Mover = mover, Item = item });
                if (!_saved.ContainsKey(mover))
                {
                    _saved[mover] = mover.anchoredPosition3D;
                }
                LayoutElement? element = mover.GetComponent<LayoutElement>();
                if (!element)
                {
                    element = mover.gameObject.AddComponent<LayoutElement>();
                }
                element.ignoreLayout = true;
                newControlled.Add(mover);
            }
        }

        ReleaseExcept(newControlled);
    }

    private void ApplyVanillaPlacements(Rect space)
    {
        foreach (Placement placement in _placements)
        {
            if (!placement.Icon || !placement.Mover || !placement.Icon.gameObject.activeInHierarchy)
            {
                continue;
            }
            Vector3 delta = WorldOf(placement.Item, space) - placement.Icon.RectTransform.position;
            placement.Mover.position += delta;
        }
    }

    private void ReleaseExcept(HashSet<RectTransform> keep)
    {
        List<RectTransform> released = new();
        foreach (RectTransform mover in _saved.Keys)
        {
            if (!keep.Contains(mover))
            {
                released.Add(mover);
            }
        }
        foreach (RectTransform mover in released)
        {
            if (mover)
            {
                mover.anchoredPosition3D = _saved[mover];
                LayoutElement? element = mover.GetComponent<LayoutElement>();
                if (element)
                {
                    element.ignoreLayout = false;
                }
                if (mover.parent is RectTransform parent)
                {
                    LayoutRebuilder.MarkLayoutForRebuild(parent);
                }
            }
            _saved.Remove(mover!);
        }
        _controlled.Clear();
        _controlled.UnionWith(keep);
    }

    private static bool TryGetCategories(ConMapIcon icon, out MarkerCategory first, out MarkerCategory? second)
    {
        second = null;
        switch (icon)
        {
            case ConMapIcon.Shrine:
                first = MarkerCategory.Shrine;
                return true;
            case ConMapIcon.Elevator:
                first = MarkerCategory.Elevator;
                return true;
            case ConMapIcon.Merchant:
                first = MarkerCategory.Merchant;
                return true;
            case ConMapIcon.Npc:
                first = MarkerCategory.NPC;
                return true;
            case ConMapIcon.Milkshake:
                first = MarkerCategory.Milkshake;
                return true;
            case ConMapIcon.Boss:
                first = MarkerCategory.Boss;
                second = MarkerCategory.FinalBoss;
                return true;
            default:
                first = default;
                return false;
        }
    }
}
