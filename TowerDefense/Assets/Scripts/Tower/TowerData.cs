using UnityEngine;

[CreateAssetMenu(fileName = "NewTower", menuName = "Tower Defense/Tower Data")]
public class TowerData : ScriptableObject
{
    public string towerName;
    public int cost = 100;
    public GameObject prefab;
    public Sprite icon;
    
    [Header("Stats")]
    public float range = 5f;
    public float fireRate = 1f;
    public int damage = 2;
    
    [Header("Special")]
    public bool isSlowTower = false;
    public float slowAmount = 0.5f;
    public bool isAreaDamage = false;
    public float areaRadius = 2f;
}
