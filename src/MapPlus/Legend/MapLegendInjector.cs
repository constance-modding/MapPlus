using System.Collections.Generic;
using System.Linq;
using Constance;
using Leo;
using ConstanceKit;
using MapPlus.Markers;
using MapPlus.Markers.Native;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MapPlus.Legend;

internal static class MapLegendInjector
{
    private static readonly (MarkerGroup group, string icon, string key)[] Groups =
    {
        (MarkerGroup.PointsOfInterest, "boss", ModStrings.GroupPointsOfInterest),
        (MarkerGroup.Collectibles, "heart-piece", ModStrings.GroupCollectibles),
        (MarkerGroup.KeyItems, "key-item", ModStrings.GroupKeyItems),
        (MarkerGroup.BrushTechniques, "brush-technique", ModStrings.GroupBrushTechniques),
        (MarkerGroup.Inspirations, "inspiration", ModStrings.GroupInspirations),
        (MarkerGroup.QuestItems, "quest-item", ModStrings.GroupQuestItems),
        (MarkerGroup.Favours, "favour", ModStrings.GroupFavours),
        (MarkerGroup.Traversal, "hidden-path", ModStrings.GroupTraversal),
        (MarkerGroup.Misc, "misc", ModStrings.GroupMisc)
    };

    private static readonly List<GameObject> Created = new();

    private static CConUiMapLegend? _legend;
    private static bool _dumped;
    private static GameObject? _holder;
    private static (TableLayoutGroup group, float spacing)? _baseSpacing;

    public static void OnLegendInit(CConUiMapLegend legend)
    {
        _legend = legend;
        Rebuild();
    }

    public static void Refresh()
    {
        if (_legend)
        {
            Rebuild();
        }
    }

    private static void Rebuild()
    {
        CConUiMapLegend legend = _legend!;
        try
        {
            Clear();
            RectTransform root = (RectTransform)legend.transform;
            if (MapPlusSettings.DumpMapLayout && !_dumped)
            {
                _dumped = true;
                Dump(root, 0);
            }
            if (!MapPlusSettings.ShowMarkers)
            {
                return;
            }
            List<(MarkerGroup group, string icon, string key)> active = ActiveGroups();
            if (active.Count == 0)
            {
                return;
            }
            FindTemplates(legend, out Transform? imageTemplate, out Transform? textTemplate, out Transform? bottom);
            if (imageTemplate == null || textTemplate == null)
            {
                MapPlusPlugin.Log.Warning("Map legend: no icon/text template found, skipping legend entries.");
                return;
            }

            int index = bottom != null ? bottom.GetSiblingIndex() : root.childCount;
            Transform holder = InactiveHolder();
            foreach ((MarkerGroup _, string icon, string key) in active)
            {
                GameObject image = Object.Instantiate(imageTemplate.gameObject, holder, false);
                image.name = "MapPlus_LegendIcon_" + icon;
                GameObject text = Object.Instantiate(textTemplate.gameObject, holder, false);
                text.name = "MapPlus_LegendText_" + icon;
                foreach (MonoBehaviour behaviour in text.GetComponents<MonoBehaviour>())
                {
                    if (behaviour is not TMP_Text && behaviour.GetType().Name.StartsWith("ConLocalize"))
                    {
                        Object.DestroyImmediate(behaviour);
                    }
                }
                text.GetComponent<TextMeshProUGUI>().text = Localization.Get(MapPlusPlugin.Plugin.Guid, key);
                text.AddComponent<LabelGuard>().Key = key;
                Image picture = image.GetComponent<Image>();
                Sprite? sprite = MarkerIcons.GetPreview(icon);
                if (sprite)
                {
                    picture.sprite = sprite;
                    picture.color = Color.white;
                }
                picture.preserveAspect = true;
                image.transform.SetParent(root, false);
                image.transform.SetSiblingIndex(index++);
                text.transform.SetParent(root, false);
                text.transform.SetSiblingIndex(index++);
                Created.Add(image);
                Created.Add(text);
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(root);
            FitInside(root);
        }
        catch (System.Exception e)
        {
            MapPlusPlugin.Log.Error($"Map legend injection failed: {e.Message}");
        }
    }

    private static Transform InactiveHolder()
    {
        if (!_holder)
        {
            _holder = new GameObject("MapPlus_LegendHolder");
            _holder.SetActive(false);
            Object.DontDestroyOnLoad(_holder);
        }
        return _holder!.transform;
    }

    private sealed class LabelGuard : MonoBehaviour
    {
        public string Key = string.Empty;

        private TextMeshProUGUI? _text;

        private void LateUpdate()
        {
            _text ??= GetComponent<TextMeshProUGUI>();
            string expected = Localization.Get(MapPlusPlugin.Plugin.Guid, Key);
            if (_text && _text!.text != expected)
            {
                _text.text = expected;
            }
        }
    }

    private static void FindTemplates(CConUiMapLegend legend, out Transform? imageTemplate, out Transform? textTemplate, out Transform? bottom)
    {
        imageTemplate = null;
        textTemplate = null;
        bottom = null;
        foreach (Transform child in legend.transform)
        {
            if (Created.Contains(child.gameObject))
            {
                continue;
            }
            if (child.GetComponent<LayoutElement>() is { ignoreLayout: true })
            {
                bottom ??= child;
                continue;
            }
            TextMeshProUGUI? tmp = child.GetComponent<TextMeshProUGUI>();
            Image? image = child.GetComponent<Image>();
            if (tmp != null && tmp != legend.txtBlueprint)
            {
                textTemplate ??= child;
            }
            else if (tmp == null && image != null && image != legend.imgBlueprint)
            {
                imageTemplate ??= child;
            }
        }
    }

    private static void FitInside(RectTransform root)
    {
        TableLayoutGroup? table = root.GetComponent<TableLayoutGroup>();
        RectTransform? area = root.parent as RectTransform;
        if (table == null || area == null)
        {
            return;
        }
        float scale = root.lossyScale.y / Mathf.Max(area.lossyScale.y, 0.0001f);
        float needed = (LayoutUtility.GetPreferredHeight(root) + Mathf.Abs(root.anchoredPosition.y)) * scale;
        float allowed = area.rect.height * 0.97f;
        int rows = Mathf.Max(1, root.Cast<Transform>().Count(c => c.gameObject.activeSelf && c.GetComponent<LayoutElement>() is not { ignoreLayout: true }) / 2);
        if (needed <= allowed || rows < 2)
        {
            return;
        }
        _baseSpacing ??= (table, table.RowSpacing);
        float reduction = (needed - allowed) / scale / (rows - 1);
        table.RowSpacing = Mathf.Max(-20f, table.RowSpacing - reduction);
        LayoutRebuilder.ForceRebuildLayoutImmediate(root);
        MapPlusPlugin.Log.Info("Map legend: row spacing reduced to fit the map frame.");
    }

    private static List<(MarkerGroup group, string icon, string key)> ActiveGroups()
    {
        HashSet<MarkerGroup> present = new();
        MarkerSource source = MapPlusSettings.MarkerSource;
        if (source != MarkerSource.Native)
        {
            foreach (MarkerCategory category in MarkerData.Categories)
            {
                if (source == MarkerSource.NativePlusCommunity && NativeCoverage.Covers(category))
                {
                    continue;
                }
                present.Add(CategoryCatalog.Get(category).Group);
            }
        }
        if (source != MarkerSource.Community)
        {
            foreach (MarkerCategory category in NativeData.SpawnedCategories)
            {
                present.Add(CategoryCatalog.Get(category).Group);
            }
        }
        return Groups.Where(g => present.Contains(g.group) && MapPlusSettings.IsGroupEnabled(g.group)).ToList();
    }

    private static void Clear()
    {
        foreach (GameObject go in Created)
        {
            if (go)
            {
                go.SetActive(false);
                Object.DestroyImmediate(go);
            }
        }
        Created.Clear();
        if (_baseSpacing is { } saved && saved.group)
        {
            saved.group.RowSpacing = saved.spacing;
        }
        _baseSpacing = null;
    }

    private static void Dump(Transform node, int depth)
    {
        string components = string.Join(",", node.GetComponents<Component>().Select(c => c ? c.GetType().Name : "null"));
        RectTransform? rect = node as RectTransform;
        MapPlusPlugin.Log.Info($"Legend {new string(' ', depth * 2)}{node.name} [{components}] {(rect ? rect!.rect.size.ToString() : string.Empty)}");
        foreach (Transform child in node)
        {
            Dump(child, depth + 1);
        }
    }
}
