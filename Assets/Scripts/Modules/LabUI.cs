using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal static class LabUI
{
    public static readonly Color Navy = new Color32(9, 15, 36, 255);
    public static readonly Color Cyan = new Color32(83, 237, 241, 255);
    public static readonly Color Lilac = new Color32(185, 164, 255, 255);
    public static RectTransform Element(Transform parent, string name, float width, float height, float y = 0)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = Vector2.up * y;
        return rect;
    }

    public static TMP_Text Label(Transform parent, string text, float y, float size, Color color, float width = 680)
    {
        var label = Element(parent, "Label", width, size * 1.45f, y)
            .gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = size;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    public static void ActionButton(Transform parent, string title, float y, bool primary,
        UnityEngine.Events.UnityAction action)
    {
        var rect = Element(parent, title, 480, 88, y);
        var background = rect.gameObject.AddComponent<Image>();
        background.color = primary ? Cyan : new Color32(42, 42, 81, 255);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        button.onClick.AddListener(action);
        Label(rect, "<b>" + title + "</b>", 0, 32, primary ? Navy : Color.white, 460);
    }

    public static void Fit(RectTransform content)
    {
        var root = (RectTransform)content.parent;
        Rect safe = Screen.safeArea;
        Vector2 pixelsToCanvas = root.rect.size / new Vector2(Screen.width, Screen.height);
        content.anchoredPosition = (safe.center - new Vector2(Screen.width, Screen.height) * .5f) * pixelsToCanvas;
        Vector2 available = safe.size * pixelsToCanvas;
        content.localScale = Vector3.one * Mathf.Min(available.x / content.sizeDelta.x, available.y / content.sizeDelta.y);
    }
}
