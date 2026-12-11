using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Constance;
using UnityEngine;

namespace MapPlus.Markers;

internal static class MarkerIcons
{
    private const string ResourcePrefix = "MapPlus.icons.";

    private static readonly Dictionary<MarkerCategory, Sprite?> Resolved = new();
    private static readonly Dictionary<string, Sprite?> Embedded = new();
    private static readonly Dictionary<string, Sprite?> Previews = new();

    public static void Invalidate()
    {
        Resolved.Clear();
    }

    public static Sprite? Get(MarkerCategory category, SConConfig_UiMap? config)
    {
        if (Resolved.TryGetValue(category, out Sprite? cached) && cached)
        {
            return cached;
        }

        CategoryInfo info = CategoryCatalog.Get(category);
        Sprite? sprite = FromConfig(info, config) ?? FromEmbedded(info.SvgName, config) ?? FromEmbedded("misc", config);
        Resolved[category] = sprite;
        return sprite;
    }

    private static Sprite? FromConfig(CategoryInfo info, SConConfig_UiMap? config)
    {
        if (info.MapIcon is null || config == null)
        {
            return null;
        }
        Sprite sprite = config.GetMapIconSprite(info.MapIcon.Value);
        return sprite ? sprite : null;
    }

    private static float TexturePixelsPerUnit(SConConfig_UiMap? config)
    {
        Sprite? reference = config == null ? null : config.GetMapIconSprite(ConMapIcon.Shrine);
        return (reference ? reference!.pixelsPerUnit : 100f) * 2f;
    }

    public static Sprite? GetPreview(string name)
    {
        if (Previews.TryGetValue(name, out Sprite? cached) && cached)
        {
            return cached;
        }
        Sprite? sprite = CreateEmbedded(name, 200f);
        Previews[name] = sprite;
        return sprite;
    }

    private static Sprite? FromEmbedded(string name, SConConfig_UiMap? config)
    {
        if (Embedded.TryGetValue(name, out Sprite? cached) && cached)
        {
            return cached;
        }

        Sprite? sprite = CreateEmbedded(name, TexturePixelsPerUnit(config));
        Embedded[name] = sprite;
        return sprite;
    }

    private static Sprite? CreateEmbedded(string name, float pixelsPerUnit)
    {
        Sprite? sprite = null;
        using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourcePrefix + name + ".png");
        if (stream is not null)
        {
            using MemoryStream buffer = new();
            stream.CopyTo(buffer);
            Texture2D texture = new(2, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            if (texture.LoadImage(buffer.ToArray()))
            {
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            }
            else
            {
                Object.Destroy(texture);
            }
        }

        return sprite;
    }
}
