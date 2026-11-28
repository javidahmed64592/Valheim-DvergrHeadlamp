using DvergrHeadlamp.Headlamps;

using UnityEngine;
using UnityEngine.Rendering;

namespace DvergrHeadlamp.Prefabs;

/// <summary>
/// Each headlamp's icon is the Dvergr Circlet's, with its teal stone recoloured to the headlamp's light, so the icon
/// matches the model.
/// </summary>
internal static class HeadlampIcons
{
    /// <summary>The circlet's stone in its icon: teal to cyan hues, clearly coloured.</summary>
    private const float GemHueMin = 0.40f;
    private const float GemHueMax = 0.60f;
    private const float GemMinSaturation = 0.25f;

    /// <summary>
    /// The circlet's icon with the stone in the headlamp's colour, or the icon unchanged where there's no graphics
    /// (a dedicated server).
    /// </summary>
    public static Sprite Recolour(Sprite circlet, HeadlampColour colour)
    {
        if (circlet == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
        {
            return circlet;
        }

        Texture2D pixels = ReadSprite(circlet);
        Color.RGBToHSV(colour.Light, out float hue, out float saturation, out _);
        Color[] data = pixels.GetPixels();
        for (int i = 0; i < data.Length; i++)
        {
            Color pixel = data[i];
            Color.RGBToHSV(pixel, out float h, out float s, out float v);
            if (pixel.a <= 0f || s < GemMinSaturation || h < GemHueMin || h > GemHueMax)
            {
                continue;
            }

            Color recoloured = Color.HSVToRGB(hue, s * saturation / 0.8f, v);
            recoloured.a = pixel.a;
            data[i] = recoloured;
        }

        pixels.SetPixels(data);
        pixels.Apply();
        Sprite sprite = Sprite.Create(pixels, new Rect(0f, 0f, pixels.width, pixels.height), new Vector2(0.5f, 0.5f),
            circlet.pixelsPerUnit);
        sprite.name = colour.Prefab;
        return sprite;
    }

    /// <summary>The sprite's pixels as a readable texture; the game's own icons can't be read directly.</summary>
    private static Texture2D ReadSprite(Sprite sprite)
    {
        Rect rect = sprite.textureRect;
        Texture2D source = sprite.texture;
        RenderTexture target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32,
            RenderTextureReadWrite.Default);
        Graphics.Blit(source, target);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        Texture2D pixels = new((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
        pixels.ReadPixels(rect, 0, 0);
        pixels.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(target);
        return pixels;
    }
}
