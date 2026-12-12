using System;
using System.Collections.Generic;
using Constance;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MapPlus.Explorer;

internal sealed class ExplorerWindow
{
    private const bool UseSelectionBlob = true;

    private readonly Transform _canvas;
    private readonly IConUiEventSystem _events;
    private readonly List<ExplorerTarget> _targets;
    private readonly Action<ExplorerTarget> _confirmed;
    private readonly Action _closed;

    private RectTransform? _listRoot;
    private CConSelectionLayer_Event? _listLayer;
    private RectTransform? _confirmRoot;
    private CConSelectionLayer_Event? _confirmLayer;
    private Button? _firstRow;
    private bool _finished;

    public ExplorerWindow(Transform canvas, IConUiEventSystem events, List<ExplorerTarget> targets, Action<ExplorerTarget> confirmed, Action closed)
    {
        _canvas = canvas;
        _events = events;
        _targets = targets;
        _confirmed = confirmed;
        _closed = closed;
    }

    public void Open()
    {
        BuildList();
        _listLayer = CConSelectionLayer_Event.Init(_listRoot!, () => _firstRow);
        _events.PushSelectionLayer(_listLayer);
    }

    public void Close()
    {
        if (_finished)
        {
            return;
        }
        _finished = true;
        if (_confirmLayer)
        {
            _events.RemoveSelectionLayer(_confirmLayer);
        }
        if (_listLayer)
        {
            _events.RemoveSelectionLayer(_listLayer);
        }
        if (_confirmRoot)
        {
            UnityEngine.Object.Destroy(_confirmRoot!.gameObject);
        }
        if (_listRoot)
        {
            UnityEngine.Object.Destroy(_listRoot!.gameObject);
        }
    }

    private void BuildList()
    {
        RectTransform root = ExplorerUi.Rect("MapPlus_Explorer", _canvas);
        ExplorerUi.Stretch(root);
        ExplorerUi.Fill(root, ExplorerUi.Dim);
        root.gameObject.AddComponent<CancelRelay>().Cancelled = Dismiss;
        _listRoot = root;

        RectTransform panel = ExplorerUi.Rect("Panel", root);
        ExplorerUi.Anchor(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100f, 820f));
        ExplorerUi.Fill(panel, ExplorerUi.PanelColor);

        TextMeshProUGUI title = ExplorerUi.Text(panel, "Title", ExplorerUi.Localized(ExplorerStrings.Title), 44f, ExplorerUi.Cream, TextAlignmentOptions.Left, FontStyles.Bold);
        ExplorerUi.Anchor(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(-64f, 60f));
        TextMeshProUGUI subtitle = ExplorerUi.Text(panel, "Subtitle", ExplorerUi.Localized(ExplorerStrings.Subtitle), 24f, ExplorerUi.Caution, TextAlignmentOptions.TopLeft);
        ExplorerUi.Anchor(subtitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(-64f, 64f));
        TextMeshProUGUI footer = ExplorerUi.Text(panel, "Footer", ExplorerUi.Localized(ExplorerStrings.ListFooter), 22f, ExplorerUi.Cream, TextAlignmentOptions.Left);
        ExplorerUi.Anchor(footer.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(-64f, 36f));

        RectTransform viewport = ExplorerUi.Rect("Viewport", panel);
        ExplorerUi.Stretch(viewport, 32f, 64f, 32f, 150f);
        viewport.gameObject.AddComponent<RectMask2D>();
        RectTransform content = ExplorerUi.Rect("Content", viewport);
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = panel.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 50f;

        List<Button> rows = new();
        foreach (ExplorerTarget target in _targets)
        {
            rows.Add(BuildRow(content, scroll, panel, target));
        }
        for (int i = 0; i < rows.Count; i++)
        {
            Navigation navigation = new()
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = rows[(i + rows.Count - 1) % rows.Count],
                selectOnDown = rows[(i + 1) % rows.Count]
            };
            rows[i].navigation = navigation;
        }
        _firstRow = rows.Count > 0 ? rows[0] : null;
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    private Button BuildRow(RectTransform content, ScrollRect scroll, RectTransform blobParent, ExplorerTarget target)
    {
        ExplorerLevelMeta meta = target.Meta;
        RectTransform row = ExplorerUi.Rect("Row_" + meta.Id, content);
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
        Image background = ExplorerUi.Fill(row, Color.white);
        Button button = row.gameObject.AddComponent<Button>();
        ExplorerUi.Tint(button, background);
        button.onClick.AddListener(() => ShowConfirm(target));

        ExplorerRow marker = row.gameObject.AddComponent<ExplorerRow>();
        marker.Scroll = scroll;
        marker.BlobParent = UseSelectionBlob ? blobParent : null;

        TextMeshProUGUI tag = ExplorerUi.Text(row, "Risk", ExplorerUi.Localized(ExplorerStrings.Risk(meta.Risk)), 26f, ExplorerUi.RiskColor(meta.Risk), TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
        ExplorerUi.Anchor(tag.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(150f, 0f));
        string label = ExplorerUi.Localized(ExplorerStrings.Kind(meta.Kind)) + ": " + NameOf(meta);
        TextMeshProUGUI text = ExplorerUi.Text(row, "Label", label, 28f, ExplorerUi.Cream, TextAlignmentOptions.MidlineLeft);
        ExplorerUi.Stretch(text.rectTransform, 180f, 0f, 16f, 0f);
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return button;
    }

    private static string NameOf(ExplorerLevelMeta meta)
    {
        return meta.Kind == ExplorerKind.Unknown ? meta.Id : ExplorerUi.Localized(ExplorerStrings.Name(meta.Id));
    }

    private void ShowConfirm(ExplorerTarget target)
    {
        if (_finished || _confirmRoot)
        {
            return;
        }
        ExplorerLevelMeta meta = target.Meta;
        RectTransform root = ExplorerUi.Rect("MapPlus_ExplorerConfirm", _canvas);
        ExplorerUi.Stretch(root);
        ExplorerUi.Fill(root, ExplorerUi.Dim);
        root.gameObject.AddComponent<CancelRelay>().Cancelled = HideConfirm;
        _confirmRoot = root;

        RectTransform panel = ExplorerUi.Rect("Panel", root);
        ExplorerUi.Anchor(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960f, 640f));
        ExplorerUi.Fill(panel, ExplorerUi.PanelColor);

        Color risk = ExplorerUi.RiskColor(meta.Risk);
        TextMeshProUGUI title = ExplorerUi.Text(panel, "Title", ExplorerUi.Localized(ExplorerStrings.Kind(meta.Kind)) + ": " + NameOf(meta), 38f, ExplorerUi.Cream, TextAlignmentOptions.Left, FontStyles.Bold);
        ExplorerUi.Anchor(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(-64f, 56f));
        TextMeshProUGUI tag = ExplorerUi.Text(panel, "Risk", ExplorerUi.Localized(ExplorerStrings.Risk(meta.Risk)), 28f, risk, TextAlignmentOptions.Left, FontStyles.Bold);
        ExplorerUi.Anchor(tag.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(-64f, 40f));

        string note = ExplorerUi.Localized(ExplorerStrings.Note(meta.Kind == ExplorerKind.Unknown ? "unknown" : meta.Id));
        string body = note + "\n\n" + ExplorerUi.Localized(ExplorerStrings.ConfirmGeneral);
        if (meta.Risk == ExplorerRisk.Dangerous)
        {
            body += "\n\n<color=#" + ExplorerUi.Hex(ExplorerUi.Danger) + ">" + ExplorerUi.Localized(ExplorerStrings.ConfirmDangerous) + "</color>";
        }
        body += "\n\n" + ExplorerUi.Localized(ExplorerStrings.ConfirmSave);
        TextMeshProUGUI text = ExplorerUi.Text(panel, "Body", body, 26f, ExplorerUi.Cream, TextAlignmentOptions.TopLeft);
        text.enableAutoSizing = true;
        text.fontSizeMax = 26f;
        text.fontSizeMin = 16f;
        ExplorerUi.Stretch(text.rectTransform, 32f, 150f, 32f, 130f);

        Button yes = BuildButton(panel, ExplorerStrings.ConfirmYes, new Vector2(-170f, 70f), risk);
        Button no = BuildButton(panel, ExplorerStrings.ConfirmNo, new Vector2(170f, 70f), ExplorerUi.Cream);
        yes.onClick.AddListener(() => Choose(target));
        no.onClick.AddListener(HideConfirm);
        yes.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = no, selectOnRight = no };
        no.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = yes, selectOnRight = yes };

        TextMeshProUGUI footer = ExplorerUi.Text(panel, "Footer", ExplorerUi.Localized(ExplorerStrings.ConfirmFooter), 22f, ExplorerUi.Cream, TextAlignmentOptions.Center);
        ExplorerUi.Anchor(footer.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(-64f, 36f));

        _confirmLayer = CConSelectionLayer_Event.Init(root, () => no);
        _events.PushSelectionLayer(_confirmLayer);
    }

    private static Button BuildButton(RectTransform parent, string labelKey, Vector2 position, Color labelColor)
    {
        RectTransform rect = ExplorerUi.Rect("Button_" + labelKey, parent);
        ExplorerUi.Anchor(rect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), position, new Vector2(300f, 64f));
        Image background = ExplorerUi.Fill(rect, Color.white);
        Button button = rect.gameObject.AddComponent<Button>();
        ExplorerUi.Tint(button, background);
        TextMeshProUGUI label = ExplorerUi.Text(rect, "Label", ExplorerUi.Localized(labelKey), 30f, labelColor, TextAlignmentOptions.Center, FontStyles.Bold);
        ExplorerUi.Stretch(label.rectTransform);
        rect.gameObject.AddComponent<ExplorerRow>().BlobParent = UseSelectionBlob ? parent : null;
        return button;
    }

    private void HideConfirm()
    {
        if (_finished || !_confirmRoot)
        {
            return;
        }
        _events.RemoveSelectionLayer(_confirmLayer!);
        UnityEngine.Object.Destroy(_confirmRoot!.gameObject);
        _confirmRoot = null;
        _confirmLayer = null;
    }

    private void Choose(ExplorerTarget target)
    {
        Close();
        _confirmed(target);
    }

    private void Dismiss()
    {
        if (_finished || _confirmRoot)
        {
            return;
        }
        Close();
        _closed();
    }
}
