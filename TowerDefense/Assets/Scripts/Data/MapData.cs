using UnityEngine;

public enum MapType
{
    Grassland,  // 草原マップ（基本）
    Desert,     // 砂漠マップ（敵が速くなるエリアあり）
    Snow,       // 雪山マップ（敵が遅くなるエリアあり）
    Volcano     // 溶岩マップ（ダメージゾーンあり）
}

[System.Serializable]
public class MapInfo
{
    public MapType type;
    public string displayName;
    public string description;
    public Color backgroundColor;
    public Color pathColor;
    public Vector3[] waypoints;
    public Vector3[] nodePositions;
    public int starRequirement;  // Stars needed to unlock
    public bool isUnlocked;
}

public static class MapDatabase
{
    public static MapInfo[] Maps = new MapInfo[]
    {
        new MapInfo {
            type = MapType.Grassland,
            displayName = "Grassland",
            description = "Basic training grounds. Master the basics here.",
            backgroundColor = new Color(0.2f, 0.35f, 0.2f),
            pathColor = new Color(0.4f, 0.3f, 0.2f),
            waypoints = new Vector3[] {
                new Vector3(-8, 0, 0),
                new Vector3(-4, 0, 0),
                new Vector3(-4, 4, 0),
                new Vector3(4, 4, 0),
                new Vector3(4, -4, 0),
                new Vector3(8, -4, 0)
            },
            nodePositions = new Vector3[] {
                new Vector3(-6, 2, 0),
                new Vector3(-6, -2, 0),
                new Vector3(-2, 2, 0),
                new Vector3(-2, 6, 0),
                new Vector3(2, 2, 0),
                new Vector3(2, 6, 0),
                new Vector3(6, -2, 0),
                new Vector3(6, -6, 0),
                new Vector3(0, -2, 0),
                new Vector3(0, 0, 0)
            },
            starRequirement = 0,
            isUnlocked = true
        },
        new MapInfo {
            type = MapType.Desert,
            displayName = "Desert",
            description = "Hot sands make enemies faster in certain areas!",
            backgroundColor = new Color(0.6f, 0.5f, 0.3f),
            pathColor = new Color(0.5f, 0.4f, 0.2f),
            waypoints = new Vector3[] {
                new Vector3(-8, 3, 0),
                new Vector3(-3, 3, 0),
                new Vector3(-3, -3, 0),
                new Vector3(3, -3, 0),
                new Vector3(3, 3, 0),
                new Vector3(8, 3, 0)
            },
            nodePositions = new Vector3[] {
                new Vector3(-6, 0, 0),
                new Vector3(-6, 5, 0),
                new Vector3(-1, 0, 0),
                new Vector3(-1, -5, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 5, 0),
                new Vector3(5, 0, 0),
                new Vector3(5, 5, 0),
                new Vector3(0, 2, 0),
                new Vector3(-4, -1, 0)
            },
            starRequirement = 5,
            isUnlocked = false
        },
        new MapInfo {
            type = MapType.Snow,
            displayName = "Snow Mountain",
            description = "Cold winds slow down enemies naturally.",
            backgroundColor = new Color(0.7f, 0.8f, 0.9f),
            pathColor = new Color(0.5f, 0.5f, 0.6f),
            waypoints = new Vector3[] {
                new Vector3(-8, -3, 0),
                new Vector3(-5, -3, 0),
                new Vector3(-5, 4, 0),
                new Vector3(0, 4, 0),
                new Vector3(0, -4, 0),
                new Vector3(5, -4, 0),
                new Vector3(5, 2, 0),
                new Vector3(8, 2, 0)
            },
            nodePositions = new Vector3[] {
                new Vector3(-7, 0, 0),
                new Vector3(-7, -5, 0),
                new Vector3(-3, 1, 0),
                new Vector3(-3, 6, 0),
                new Vector3(-2, -2, 0),
                new Vector3(2, 2, 0),
                new Vector3(2, -6, 0),
                new Vector3(3, -1, 0),
                new Vector3(7, -2, 0),
                new Vector3(7, 4, 0)
            },
            starRequirement = 10,
            isUnlocked = false
        },
        new MapInfo {
            type = MapType.Volcano,
            displayName = "Volcano",
            description = "Lava zones deal damage to enemies... and towers!",
            backgroundColor = new Color(0.3f, 0.15f, 0.1f),
            pathColor = new Color(0.4f, 0.2f, 0.1f),
            waypoints = new Vector3[] {
                new Vector3(-8, 0, 0),
                new Vector3(-4, 0, 0),
                new Vector3(-4, -4, 0),
                new Vector3(0, -4, 0),
                new Vector3(0, 4, 0),
                new Vector3(4, 4, 0),
                new Vector3(4, 0, 0),
                new Vector3(8, 0, 0)
            },
            nodePositions = new Vector3[] {
                new Vector3(-6, 2, 0),
                new Vector3(-6, -2, 0),
                new Vector3(-2, 2, 0),
                new Vector3(-2, -6, 0),
                new Vector3(2, -2, 0),
                new Vector3(2, 6, 0),
                new Vector3(6, 2, 0),
                new Vector3(6, -2, 0),
                new Vector3(-1, 0, 0),
                new Vector3(1, 2, 0)
            },
            starRequirement = 20,
            isUnlocked = false
        }
    };
}
