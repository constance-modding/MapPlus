using Constance;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MapPlus.Explorer;

internal static class ExplorerUi
{
    public static readonly Color Dim = new(0f, 0f, 0f, 0.72f);
    public static readonly Color PanelColor = new(0.169f, 0.11f, 0.176f, 0.97f);
    public static readonly Color Cream = new(0.953f, 0.914f, 0.827f, 1f);
    public static readonly Color RowIdle = new(1f, 1f, 1f, 0.07f);
    public static readonly Color RowLit = new(0.953f, 0.914f, 0.827f, 0.2f);
    public static readonly Color RowSelected = new(0.953f, 0.914f, 0.827f, 0.34f);
    public static readonly Color Safe = new(0.42f, 0.78f, 0.5f, 1f);
    public static readonly Color Caution = new(0.95f, 0.7f, 0.25f, 1f);
    public static readonly Color Danger = new(0.92f, 0.36f, 0.34f, 1f);

    private const int UiLayer = 5;

    private static TMP_FontAsset? _font;

    public static Color RiskColor(ExplorerRisk risk)
    {
        return risk switch
        {
            ExplorerRisk.Safe => Safe,
            ExplorerRisk.Dangerous => Danger,
            _ => Caution
        };
    }

    public static void ResolveFont(CConUiPanel_Journal journal)
    {
        if (_font)
        {
            return;
        }
        foreach (TextMeshProUGUI text in journal.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (text.font)
            {
                _font = text.font;
                return;
            }
        }
    }

    public static RectTransform Rect(string name, Transform parent)
    {
        GameObject go = new(name, typeof(RectTransform)) { layer = UiLayer };
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        return rect;
    }

    public static void Stretch(RectTransform rect, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    public static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    public static Image Fill(RectTransform rect, Color color, bool raycast = true)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = raycast;
        return image;
    }

    public static TextMeshProUGUI Text(Transform parent, string name, string value, float size, Color color, TextAlignmentOptions alignment, FontStyles style = FontStyles.Normal)
    {
        RectTransform rect = Rect(name, parent);
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        if (_font)
        {
            text.font = _font;
        }
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    public static void Tint(Selectable selectable, Image target)
    {
        selectable.targetGraphic = target;
        selectable.transition = Selectable.Transition.ColorTint;
        selectable.colors = new ColorBlock
        {
            normalColor = RowIdle,
            highlightedColor = RowLit,
            pressedColor = RowSelected,
            selectedColor = RowSelected,
            disabledColor = RowIdle,
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
        target.color = Color.white;
    }

    public static string Hex(Color color)
    {
        return ColorUtility.ToHtmlStringRGB(color);
    }

    public static string Localized(string key)
    {
        return ConstanceKit.Localization.Get(MapPlusPlugin.Plugin.Guid, key);
    }

}
