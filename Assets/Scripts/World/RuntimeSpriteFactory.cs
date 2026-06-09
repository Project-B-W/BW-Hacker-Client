using UnityEngine;

public static class RuntimeSpriteFactory
{
    private static Sprite circleSprite;
    private static Sprite squareSprite;
    private static Sprite folderSprite;
    private static Sprite fileSprite;
    private static Sprite darkWebSprite;
    private static Sprite securitySprite;
    private static Sprite hackingSprite;
    private static Sprite lockSprite;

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
        circleSprite.name = "RuntimeCircle";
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
        squareSprite.name = "RuntimeSquare";
        return squareSprite;
    }

    public static Sprite GetFolderSprite()
    {
        if (folderSprite != null)
        {
            return folderSprite;
        }

        folderSprite = BuildSprite(64, "RuntimeFolder", IsFolderPixel);
        return folderSprite;
    }

    // 임시 "파일"(문서 페이지) 스프라이트. 추후 지정 스프라이트 풀로 교체 예정.
    public static Sprite GetFileSprite()
    {
        if (fileSprite != null)
        {
            return fileSprite;
        }

        fileSprite = BuildSprite(64, "RuntimeFile", IsFilePixel);
        return fileSprite;
    }

    public static Sprite GetDarkWebSprite()
    {
        if (darkWebSprite != null)
        {
            return darkWebSprite;
        }

        darkWebSprite = BuildSprite(64, "RuntimeDarkWeb", IsSkullPixel);
        return darkWebSprite;
    }

    public static Sprite GetSecuritySprite()
    {
        if (securitySprite != null)
        {
            return securitySprite;
        }

        securitySprite = BuildSprite(64, "RuntimeSecurity", (x, y) => PointInPolygon(x, y, ShieldPolygon));
        return securitySprite;
    }

    public static Sprite GetHackingSprite()
    {
        if (hackingSprite != null)
        {
            return hackingSprite;
        }

        hackingSprite = BuildSprite(64, "RuntimeHacking", (x, y) => PointInPolygon(x, y, BoltPolygon));
        return hackingSprite;
    }

    // 개인정보 배지용 자물쇠 스프라이트(본체 + 윗부분 고리).
    public static Sprite GetLockSprite()
    {
        if (lockSprite != null)
        {
            return lockSprite;
        }

        lockSprite = BuildSprite(64, "RuntimeLock", IsLockPixel);
        return lockSprite;
    }

    private static bool IsLockPixel(int x, int y)
    {
        bool body = x >= 16 && x <= 48 && y >= 8 && y <= 38;
        if (body)
        {
            // 열쇠 구멍 노치 제거
            bool keyhole = Vector2.Distance(new Vector2(x, y), new Vector2(32f, 26f)) <= 4f
                           || (x >= 30 && x <= 34 && y >= 14 && y <= 26);
            return !keyhole;
        }

        // 고리(shackle): 위쪽 반원 링.
        float d = Vector2.Distance(new Vector2(x, y), new Vector2(32f, 38f));
        bool shackle = y >= 38 && d <= 14f && d >= 8.5f;
        return shackle;
    }

    private static Sprite BuildSprite(int size, string name, System.Func<int, int, bool> mask)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                texture.SetPixel(x, y, mask(x, y) ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        Sprite sprite = CreateSprite(texture, size);
        sprite.name = name;
        return sprite;
    }

    private static bool IsFolderPixel(int x, int y)
    {
        bool tab = x >= 8 && x <= 29 && y >= 41 && y <= 52;
        bool tabTopSlope = x >= 29 && x <= 38 && y >= 37 && y <= 46;
        bool body = x >= 6 && x <= 58 && y >= 10 && y <= 42;
        bool lowerBodyTrim = x >= 9 && x <= 55 && y >= 7 && y <= 12;

        return tab || tabTopSlope || body || lowerBodyTrim;
    }

    // 문서 페이지: 본체 사각형에서 우상단 모서리를 접은 형태.
    private static bool IsFilePixel(int x, int y)
    {
        bool body = x >= 14 && x <= 50 && y >= 6 && y <= 58;
        if (!body)
        {
            return false;
        }

        // 우상단 접힌 모서리 노치 제거
        bool cornerNotch = x >= 42 && y >= 50 && (x - 42) + (y - 50) > 8;
        return !cornerNotch;
    }

    // 해골(다크웹): 머리 + 눈/코 구멍 + 턱.
    private static bool IsSkullPixel(int x, int y)
    {
        Vector2 headCenter = new Vector2(32f, 36f);
        bool head = Vector2.Distance(new Vector2(x, y), headCenter) <= 20f;
        bool jaw = x >= 24 && x <= 40 && y >= 12 && y <= 20;

        if (!head && !jaw)
        {
            return false;
        }

        bool leftEye = Vector2.Distance(new Vector2(x, y), new Vector2(24f, 38f)) <= 5.5f;
        bool rightEye = Vector2.Distance(new Vector2(x, y), new Vector2(40f, 38f)) <= 5.5f;
        bool nose = x >= 30 && x <= 34 && y >= 26 && y <= 32;
        bool teeth = y >= 20 && y <= 22 && (x == 28 || x == 32 || x == 36);

        if (leftEye || rightEye || nose || teeth)
        {
            return false;
        }

        return true;
    }

    private static readonly Vector2[] ShieldPolygon =
    {
        new Vector2(14f, 52f),
        new Vector2(50f, 52f),
        new Vector2(50f, 30f),
        new Vector2(32f, 8f),
        new Vector2(14f, 30f)
    };

    private static readonly Vector2[] BoltPolygon =
    {
        new Vector2(38f, 58f),
        new Vector2(20f, 32f),
        new Vector2(31f, 32f),
        new Vector2(26f, 6f),
        new Vector2(46f, 34f),
        new Vector2(34f, 34f)
    };

    private static bool PointInPolygon(int px, int py, Vector2[] polygon)
    {
        bool inside = false;
        int j = polygon.Length - 1;

        for (int i = 0; i < polygon.Length; j = i++)
        {
            Vector2 a = polygon[i];
            Vector2 b = polygon[j];

            if (((a.y > py) != (b.y > py)) &&
                (px < (b.x - a.x) * (py - a.y) / (b.y - a.y) + a.x))
            {
                inside = !inside;
            }
        }

        return inside;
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
