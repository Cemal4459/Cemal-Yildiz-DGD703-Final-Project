using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Runtime access to the sprites that were designed in Figma (Assets/Art/UI/Resources/UI_Kit.png)
// and a few helpers that build widgets in the shared Shadow Hop look.
public static class UiKit
{
    public static readonly Color Ink = new Color32(22, 27, 40, 255);
    public static readonly Color Ivory = new Color32(245, 241, 223, 255);
    public static readonly Color Mint = new Color32(118, 232, 194, 255);
    public static readonly Color Muted = new Color32(108, 124, 143, 255);
    public static readonly Color Gold = new Color32(246, 196, 83, 255);
    public static readonly Color Danger = new Color32(255, 118, 118, 255);

    private static Dictionary<string, Sprite> sprites;

    public static Sprite Sprite(string name)
    {
        if (sprites == null)
        {
            sprites = new Dictionary<string, Sprite>();
            foreach (var s in Resources.LoadAll<Sprite>("UI_Kit")) sprites[s.name] = s;
        }
        return sprites.TryGetValue(name, out var found) ? found : null;
    }

    public static RectTransform Box(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.sizeDelta = size;
        r.anchoredPosition = pos;
        return r;
    }

    public static Image Picture(string name, Transform parent, string sprite, Vector2 pos, Vector2 size, Color? tint = null, bool raycast = false)
    {
        var rt = Box(name, parent, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = Sprite(sprite);
        img.type = img.sprite != null && img.sprite.border.sqrMagnitude > 0 ? Image.Type.Sliced : Image.Type.Simple;
        img.color = tint ?? Color.white;
        img.raycastTarget = raycast;
        return img;
    }

    public static TMP_Text Label(string text, Transform parent, Vector2 pos, float width, float size, Color color,
        TMP_FontAsset font, TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false)
    {
        var rt = Box("Label", parent, pos, new Vector2(width, size * 1.6f));
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }
}
