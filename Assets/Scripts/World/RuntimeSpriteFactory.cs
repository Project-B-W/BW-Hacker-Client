using UnityEngine;

public static class RuntimeSpriteFactory
{
    private static Sprite circleSprite;
    private static Sprite squareSprite;
    private static Sprite folderSprite;

    public static Sprite GetCircleSprite()
    {
        if (circleSprite != null)
        {
            return circleSprite;
        }

        const int textureSize = 64;
        var texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;

        float radius = (textureSize - 1) * 0.5f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                texture.SetPixel(x, y, distance <= radius ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        circleSprite = CreateSprite(texture, textureSize);
        return circleSprite;
    }

    public static Sprite GetSquareSprite()
    {
        if (squareSprite != null)
        {
            return squareSprite;
        }

        const int textureSize = 32;
        var texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                texture.SetPixel(x, y, Color.white);
            }
        }

        texture.Apply();
        squareSprite = CreateSprite(texture, textureSize);
        return squareSprite;
    }

    public static Sprite GetFolderSprite()
    {
        if (folderSprite != null)
        {
            return folderSprite;
        }

        const int textureSize = 64;
        var texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                texture.SetPixel(x, y, IsFolderPixel(x, y) ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        folderSprite = CreateSprite(texture, textureSize);
        return folderSprite;
    }

    private static bool IsFolderPixel(int x, int y)
    {
        bool tab = x >= 8 && x <= 29 && y >= 41 && y <= 52;
        bool tabTopSlope = x >= 29 && x <= 38 && y >= 37 && y <= 46;
        bool body = x >= 6 && x <= 58 && y >= 10 && y <= 42;
        bool lowerBodyTrim = x >= 9 && x <= 55 && y >= 7 && y <= 12;

        return tab || tabTopSlope || body || lowerBodyTrim;
    }

    private static Sprite CreateSprite(Texture2D texture, int textureSize)
    {
        return Sprite.Create(
            texture,
            new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f),
            textureSize);
    }
}
