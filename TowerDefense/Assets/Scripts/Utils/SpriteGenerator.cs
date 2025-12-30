using UnityEngine;

public static class SpriteGenerator
{
    // Generate different shapes for visual variety
    public static Sprite CreateCircle(int size, Color color)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        float radius = size / 2f;
        Vector2 center = new Vector2(radius, radius);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                colors[y * size + x] = dist < radius ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    public static Sprite CreateTriangle(int size, Color color, bool pointUp = true)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float normalY = pointUp ? (float)y / size : 1f - (float)y / size;
                float halfWidth = normalY * size / 2f;
                float center = size / 2f;
                
                bool inside = x >= center - halfWidth && x <= center + halfWidth;
                colors[y * size + x] = inside ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    public static Sprite CreateDiamond(int size, Color color)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        float half = size / 2f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - half);
                float dy = Mathf.Abs(y - half);
                bool inside = (dx / half + dy / half) <= 1f;
                colors[y * size + x] = inside ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    public static Sprite CreateHexagon(int size, Color color)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        float radius = size / 2f * 0.9f;
        Vector2 center = new Vector2(size / 2f, size / 2f);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x, y) - center;
                bool inside = IsInsideHexagon(p, radius);
                colors[y * size + x] = inside ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    static bool IsInsideHexagon(Vector2 p, float radius)
    {
        float q2x = Mathf.Abs(p.x);
        float q2y = Mathf.Abs(p.y);
        return q2x <= radius * 0.866f && q2y <= radius && 
               (radius - q2y) >= q2x * 0.577f;
    }
    
    public static Sprite CreateStar(int size, Color color, int points = 5)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        float outerRadius = size / 2f * 0.9f;
        float innerRadius = outerRadius * 0.4f;
        Vector2 center = new Vector2(size / 2f, size / 2f);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x, y) - center;
                bool inside = IsInsideStar(p, outerRadius, innerRadius, points);
                colors[y * size + x] = inside ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    static bool IsInsideStar(Vector2 p, float outerR, float innerR, int points)
    {
        float angle = Mathf.Atan2(p.y, p.x);
        float dist = p.magnitude;
        
        float segmentAngle = Mathf.PI * 2f / points;
        float halfSegment = segmentAngle / 2f;
        
        // Normalize angle to segment
        float normalizedAngle = Mathf.Repeat(angle + Mathf.PI / 2f, segmentAngle);
        float t = Mathf.Abs(normalizedAngle - halfSegment) / halfSegment;
        
        float maxDist = Mathf.Lerp(outerR, innerR, t);
        return dist <= maxDist;
    }
    
    public static Sprite CreateCross(int size, Color color, float thickness = 0.3f)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        float half = size / 2f;
        float armWidth = size * thickness / 2f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool inVertical = Mathf.Abs(x - half) < armWidth;
                bool inHorizontal = Mathf.Abs(y - half) < armWidth;
                colors[y * size + x] = (inVertical || inHorizontal) ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    public static Sprite CreateOval(int size, Color color, float widthRatio = 1.5f)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        float radiusX = size / 2f * 0.9f;
        float radiusY = radiusX / widthRatio;
        Vector2 center = new Vector2(size / 2f, size / 2f);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center.x) / radiusX;
                float dy = (y - center.y) / radiusY;
                bool inside = dx * dx + dy * dy <= 1f;
                colors[y * size + x] = inside ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    // Bullet shapes
    public static Sprite CreateBullet(int size, Color color)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float normalY = (float)y / size;
                float width = normalY < 0.5f ? normalY * 2f : 1f;
                float halfWidth = width * size / 2f * 0.8f;
                float center = size / 2f;
                
                bool inside = x >= center - halfWidth && x <= center + halfWidth;
                colors[y * size + x] = inside ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    public static Sprite CreateLaser(int width, int height, Color color)
    {
        Texture2D tex = new Texture2D(width, height);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[width * height];
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float centerDist = Mathf.Abs(x - width / 2f) / (width / 2f);
                Color c = Color.Lerp(color, Color.white, 1f - centerDist);
                c.a = 1f - centerDist * 0.5f;
                colors[y * width + x] = c;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), width);
    }
    
    public static Sprite CreateCannonball(int size, Color color)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        float radius = size / 2f * 0.9f;
        Vector2 center = new Vector2(size / 2f, size / 2f);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                if (dist < radius)
                {
                    // Add shading for 3D effect
                    float shade = 1f - (dist / radius) * 0.3f;
                    float highlight = Mathf.Max(0, 1f - Vector2.Distance(new Vector2(x, y), center - new Vector2(radius * 0.3f, -radius * 0.3f)) / (radius * 0.5f));
                    Color c = color * shade + Color.white * highlight * 0.3f;
                    c.a = 1f;
                    colors[y * size + x] = c;
                }
                else
                {
                    colors[y * size + x] = Color.clear;
                }
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    public static Sprite CreateSnowflake(int size, Color color)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float armLength = size / 2f * 0.8f;
        float armWidth = size * 0.08f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x, y) - center;
                bool inside = false;
                
                // 6 arms at 60 degree intervals
                for (int i = 0; i < 6; i++)
                {
                    float angle = i * Mathf.PI / 3f;
                    Vector2 armDir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    float along = Vector2.Dot(p, armDir);
                    float perp = Mathf.Abs(p.x * armDir.y - p.y * armDir.x);
                    
                    if (along >= 0 && along <= armLength && perp < armWidth)
                        inside = true;
                }
                
                // Center circle
                if (p.magnitude < armWidth * 1.5f)
                    inside = true;
                
                colors[y * size + x] = inside ? color : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
