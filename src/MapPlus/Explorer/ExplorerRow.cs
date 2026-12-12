using Constance;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MapPlus.Explorer;

internal sealed class ExplorerRow : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IConUiSelectionBlobSupport
{
    public ScrollRect? Scroll;

    public Transform? BlobParent;

    public void OnSelect(BaseEventData eventData)
    {
        if (!Scroll || !Scroll!.content || !Scroll.viewport)
        {
            return;
        }
        RectTransform content = Scroll.content;
        RectTransform row = (RectTransform)transform;
        float top = -row.anchoredPosition.y;
        float bottom = top + row.rect.height;
        float viewTop = content.anchoredPosition.y;
        float viewBottom = viewTop + Scroll.viewport.rect.height;
        float y = viewTop;
        if (top < viewTop)
        {
            y = top;
        }
        else if (bottom > viewBottom)
        {
            y = bottom - Scroll.viewport.rect.height;
        }
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, Mathf.Max(0f, y));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Mouse? mouse = Mouse.current;
        if (mouse is null || mouse.delta.ReadValue().sqrMagnitude < 0.01f)
        {
            return;
        }
        EventSystem.current?.SetSelectedGameObject(gameObject);
    }

    public ConUiSelectionBlobData? GetUiSelectionBlobData()
    {
        return new ConUiSelectionBlobData((RectTransform)transform, ConUiSelectionBlobBehaviour.Rectangle, Vector2.zero, BlobParent);
    }
}

internal sealed class CancelRelay : MonoBehaviour, ICancelHandler
{
    public System.Action? Cancelled;

    public void OnCancel(BaseEventData eventData)
    {
        eventData.Use();
        Cancelled?.Invoke();
    }
}
